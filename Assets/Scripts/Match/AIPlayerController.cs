using UnityEngine;
using PitchRise.Models;
using PitchRise.Systems;

namespace PitchRise.Match
{
    public enum AIRole { Goalkeeper, Defender, Midfielder, Forward }
    public enum AIState { Idle, ChaseBall, Attack, Defend, ReturnToPosition }

    public class AIPlayerController : MonoBehaviour
    {
        public bool IsPlayerTeam { get; private set; }
        public AIRole Role { get; private set; }

        private int teamRating;
        private Vector2 homePosition;
        private Rigidbody2D rb;
        private BallController ball;
        private AIState currentState;
        private float moveSpeed;
        private float decisionTimer;
        private float decisionInterval = 0.5f;
        private bool hasBall;

        private const float PitchMinX = -8f;
        private const float PitchMaxX = 8f;
        private const float PitchMinY = -5f;
        private const float PitchMaxY = 5f;

        public void Initialize(int rating, bool isPlayerTeam, Vector2 startPos, AIRole role)
        {
            teamRating = rating;
            IsPlayerTeam = isPlayerTeam;
            homePosition = startPos;
            Role = role;

            rb = GetComponent<Rigidbody2D>();
            moveSpeed = 2.5f + (rating / 99f) * 3.5f;
            currentState = AIState.ReturnToPosition;
        }

        private void Update()
        {
            if (MatchManager.Instance == null || !MatchManager.Instance.IsPlaying || MatchManager.Instance.IsPaused)
            {
                if (rb != null) rb.linearVelocity = Vector2.zero;
                return;
            }

            if (ball == null) ball = MatchManager.Instance?.Ball;
            if (ball == null) return;

            hasBall = ball.OwnerId == gameObject.name;

            decisionTimer -= Time.deltaTime;
            if (decisionTimer <= 0f)
            {
                decisionTimer = decisionInterval + Random.Range(0f, 0.2f);
                Decide();
            }

            Execute();
            ClampToField();
        }

        private void Decide()
        {
            float distToBall = Vector2.Distance(transform.position, ball.transform.position);

            if (hasBall)
            {
                currentState = AIState.Attack;
                return;
            }

            // Goalkeeper stays home mostly
            if (Role == AIRole.Goalkeeper)
            {
                if (distToBall < 3f && ball.IsLoose)
                    currentState = AIState.ChaseBall;
                else
                    currentState = AIState.ReturnToPosition;
                return;
            }

            if (ball.IsLoose && distToBall < 5f)
            {
                currentState = AIState.ChaseBall;
                return;
            }

            // If opponent has ball and we're a defender/midfielder, defend
            bool opponentHasBall = !ball.IsLoose && !IsOwnerOnMyTeam();
            if (opponentHasBall)
            {
                if (Role == AIRole.Defender || (Role == AIRole.Midfielder && distToBall < 6f))
                {
                    currentState = AIState.Defend;
                    return;
                }
            }

            // If teammate has ball, position for attack or support
            bool teamHasBall = !ball.IsLoose && IsOwnerOnMyTeam();
            if (teamHasBall && (Role == AIRole.Forward || Role == AIRole.Midfielder))
            {
                currentState = AIState.Attack;
                return;
            }

            currentState = AIState.ReturnToPosition;
        }

        private void Execute()
        {
            switch (currentState)
            {
                case AIState.ChaseBall:
                    MoveToward(ball.transform.position, moveSpeed);
                    TryPickupBall();
                    break;

                case AIState.Attack:
                    if (hasBall)
                        AttackWithBall();
                    else
                        MoveToAttackPosition();
                    break;

                case AIState.Defend:
                    Defend();
                    break;

                case AIState.ReturnToPosition:
                    MoveToward(homePosition, moveSpeed * 0.7f);
                    TryPickupBall();
                    break;

                case AIState.Idle:
                    rb.linearVelocity = Vector2.zero;
                    break;
            }
        }

        private void AttackWithBall()
        {
            // Determine attack direction
            Vector2 goalPos = GetTargetGoal();
            float distToGoal = Vector2.Distance(transform.position, goalPos);

            // If close to goal, shoot
            if (distToGoal < 4f)
            {
                float shootChance = (teamRating / 99f) * 0.5f;
                if (Random.value < shootChance * Time.deltaTime * 2f)
                {
                    Vector2 dir = (goalPos - (Vector2)transform.position).normalized;
                    float scatter = (1f - teamRating / 99f) * 0.4f;
                    dir += new Vector2(Random.Range(-scatter, scatter), Random.Range(-scatter, scatter));
                    ball.Shoot(dir, 8f + (teamRating / 99f) * 6f);

                    string eventActor = IsPlayerTeam ? $"Teammate_{gameObject.name}" : $"Opponent_{gameObject.name}";
                    MatchManager.Instance.RecordEvent(MatchEventType.ShotOnTarget, eventActor);
                    return;
                }
            }

            // Pass to teammate if pressured
            if (IsUnderPressure())
            {
                var target = FindBestPassTarget();
                if (target != null)
                {
                    ball.Pass(target.position, 6f + (teamRating / 99f) * 4f);
                    return;
                }
            }

            // Dribble toward goal
            MoveToward(goalPos, moveSpeed * 0.9f);
        }

        private void MoveToAttackPosition()
        {
            // Move to a forward position to support attack
            Vector2 targetGoal = GetTargetGoal();
            Vector2 offset = new Vector2(
                Random.Range(-2f, 2f),
                Random.Range(-3f, 3f)
            );
            Vector2 supportPos = Vector2.Lerp(homePosition, targetGoal, 0.4f) + offset;
            MoveToward(supportPos, moveSpeed * 0.6f);
        }

        private void Defend()
        {
            if (ball == null) return;

            float distToBall = Vector2.Distance(transform.position, ball.transform.position);

            // Try tackle if close
            if (distToBall < 1.5f && !ball.IsLoose)
            {
                float tackleChance = (teamRating / 99f) * 0.3f * Time.deltaTime;
                if (Random.value < tackleChance)
                {
                    ball.SetOwner(gameObject.name, transform);
                    string actor = IsPlayerTeam ? $"Teammate_{gameObject.name}" : $"Opponent_{gameObject.name}";
                    MatchManager.Instance.RecordEvent(MatchEventType.Tackle, actor);
                    return;
                }
            }

            // Move toward ball carrier
            if (!ball.IsLoose)
                MoveToward(ball.transform.position, moveSpeed * 0.85f);
            else
                MoveToward(homePosition, moveSpeed * 0.7f);
        }

        private void TryPickupBall()
        {
            if (ball == null || !ball.IsLoose) return;
            float dist = Vector2.Distance(transform.position, ball.transform.position);
            if (dist < 0.8f)
            {
                float controlChance = 0.4f + (teamRating / 99f) * 0.4f;
                if (Random.value < controlChance)
                {
                    ball.SetOwner(gameObject.name, transform);
                }
            }
        }

        private void MoveToward(Vector2 target, float speed)
        {
            Vector2 dir = (target - (Vector2)transform.position).normalized;
            float dist = Vector2.Distance(transform.position, target);

            if (dist < 0.3f)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            rb.linearVelocity = dir * speed;

            // Face movement direction
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        private Vector2 GetTargetGoal()
        {
            bool isHome = MatchManager.Instance.CurrentMatch.homeTeamId ==
                          GameManager.Instance.CurrentCareer.player.clubId;

            // Determine which way this AI's team attacks
            bool teamAttacksRight;
            if (IsPlayerTeam)
                teamAttacksRight = isHome == MatchManager.Instance.IsFirstHalf;
            else
                teamAttacksRight = !(isHome == MatchManager.Instance.IsFirstHalf);

            return teamAttacksRight ? new Vector2(8.5f, 0) : new Vector2(-8.5f, 0);
        }

        private bool IsOwnerOnMyTeam()
        {
            if (ball.OwnerId == "player") return IsPlayerTeam;
            // Check if owner name contains team indicator
            if (IsPlayerTeam)
                return ball.OwnerId != null && ball.OwnerId.Contains("Teammate");
            else
                return ball.OwnerId != null && ball.OwnerId.Contains("Opponent");
        }

        private bool IsUnderPressure()
        {
            var allAI = FindObjectsByType<AIPlayerController>(FindObjectsSortMode.None);
            foreach (var ai in allAI)
            {
                if (ai.IsPlayerTeam == IsPlayerTeam) continue; // skip teammates
                float dist = Vector2.Distance(transform.position, ai.transform.position);
                if (dist < 2f) return true;
            }
            return false;
        }

        private Transform FindBestPassTarget()
        {
            Transform best = null;
            float bestScore = float.MinValue;
            Vector2 goalPos = GetTargetGoal();

            var allAI = FindObjectsByType<AIPlayerController>(FindObjectsSortMode.None);
            foreach (var ai in allAI)
            {
                if (ai == this) continue;
                if (ai.IsPlayerTeam != IsPlayerTeam) continue;

                float distToGoal = Vector2.Distance(ai.transform.position, goalPos);
                float distToMe = Vector2.Distance(ai.transform.position, transform.position);
                float score = -distToGoal + distToMe * 0.3f; // prefer teammates closer to goal

                if (score > bestScore)
                {
                    bestScore = score;
                    best = ai.transform;
                }
            }

            // Also consider the human player if on same team
            if (IsPlayerTeam)
            {
                var userPlayer = MatchManager.Instance.UserPlayer;
                if (userPlayer != null && userPlayer.gameObject.activeSelf)
                {
                    float distToGoal = Vector2.Distance(userPlayer.transform.position, goalPos);
                    float distToMe = Vector2.Distance(userPlayer.transform.position, transform.position);
                    float score = -distToGoal + distToMe * 0.3f;
                    if (score > bestScore)
                    {
                        best = userPlayer.transform;
                    }
                }
            }

            return best;
        }

        private void ClampToField()
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, PitchMinX, PitchMaxX);
            pos.y = Mathf.Clamp(pos.y, PitchMinY, PitchMaxY);
            transform.position = pos;
        }

        // Expose for use by GameManager
        private void OnDestroy()
        {
            // nothing to do
        }
    }

}
