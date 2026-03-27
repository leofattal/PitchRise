using UnityEngine;
using PitchRise.Models;

namespace PitchRise.Match
{
    public class PlayerMatchController : MonoBehaviour
    {
        private PlayerData playerData;
        private Rigidbody2D rb;
        private BallController ball;
        private bool hasBall;

        private float moveSpeed;
        private float sprintMultiplier = 1.5f;
        private float shootPower;
        private float passPower;
        private float tackleRange = 1.5f;
        private float tackleCooldown = 0.5f;
        private float lastTackleTime;
        private float stamina = 100f;

        // Pitch bounds
        private const float PitchMinX = -8f;
        private const float PitchMaxX = 8f;
        private const float PitchMinY = -5f;
        private const float PitchMaxY = 5f;

        public void Initialize(PlayerData data)
        {
            playerData = data;
            rb = GetComponent<Rigidbody2D>();

            // Convert stats to gameplay values
            float perfMult = data.PerformanceMultiplier;
            moveSpeed = 3f + (data.pace / 99f) * 4f * perfMult;
            shootPower = 8f + (data.shooting / 99f) * 8f * perfMult;
            passPower = 6f + (data.passing / 99f) * 6f * perfMult;
        }

        private void Start()
        {
            ball = MatchManager.Instance?.Ball;
        }

        private void Update()
        {
            if (MatchManager.Instance == null || !MatchManager.Instance.IsPlaying || MatchManager.Instance.IsPaused)
                return;

            if (ball == null) ball = MatchManager.Instance?.Ball;

            HandleMovement();
            HandleActions();
            CheckBallPickup();
            ClampToField();
        }

        private void HandleMovement()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector2 input = new Vector2(h, v).normalized;

            bool sprinting = Input.GetKey(KeyCode.Space);
            float speed = moveSpeed;
            if (sprinting && stamina > 0)
            {
                speed *= sprintMultiplier;
                stamina -= Time.deltaTime * 15f;
            }
            else
            {
                stamina = Mathf.Min(100f, stamina + Time.deltaTime * 3f);
            }

            rb.linearVelocity = input * speed;

            // Face movement direction
            if (input.sqrMagnitude > 0.01f)
            {
                float angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle);
            }
        }

        private void HandleActions()
        {
            hasBall = ball != null && ball.OwnerId == "player";

            if (hasBall)
            {
                // Pass (left click or Z)
                if (Input.GetKeyDown(KeyCode.Z) || Input.GetMouseButtonDown(0))
                {
                    PerformPass();
                }

                // Shoot (right click or X)
                if (Input.GetKeyDown(KeyCode.X) || Input.GetMouseButtonDown(1))
                {
                    PerformShoot();
                }

                // Skill move (C)
                if (Input.GetKeyDown(KeyCode.C))
                {
                    PerformSkillMove();
                }
            }
            else
            {
                // Press / Call for pass (left click or Z)
                if (Input.GetKeyDown(KeyCode.Z) || Input.GetMouseButtonDown(0))
                {
                    CallForPass();
                }

                // Tackle (right click or X)
                if (Input.GetKeyDown(KeyCode.X) || Input.GetMouseButtonDown(1))
                {
                    PerformTackle();
                }
            }
        }

        private void PerformPass()
        {
            // Find nearest teammate
            var nearest = FindNearestTeammate();
            if (nearest != null)
            {
                ball.Pass(nearest.position, passPower);
                MatchManager.Instance.RecordEvent(MatchEventType.KeyPass, "player", "Pass");
            }
            else
            {
                // Just kick forward
                ball.Kick(transform.right, passPower * 0.7f);
            }
        }

        private void PerformShoot()
        {
            // Determine goal direction (shoot towards right goal if attacking right, left if attacking left)
            bool attackingRight = IsAttackingRight();
            Vector2 goalPos = attackingRight ? new Vector2(8.5f, 0) : new Vector2(-8.5f, 0);
            Vector2 shootDir = (goalPos - (Vector2)transform.position).normalized;

            // Add some randomness based on shooting stat
            float accuracy = playerData.shooting / 99f;
            float scatter = (1f - accuracy) * 0.5f;
            shootDir += new Vector2(Random.Range(-scatter, scatter), Random.Range(-scatter, scatter));

            ball.Shoot(shootDir, shootPower);
            MatchManager.Instance.RecordEvent(MatchEventType.ShotOnTarget, "player", "Shot");
        }

        private void PerformSkillMove()
        {
            // Quick burst of speed in movement direction
            float skillChance = playerData.dribbling / 99f;
            if (Random.value < skillChance)
            {
                rb.linearVelocity = transform.right * moveSpeed * 2f;
            }
        }

        private void PerformTackle()
        {
            if (Time.time - lastTackleTime < tackleCooldown) return;
            lastTackleTime = Time.time;

            // Check if ball carrier is in range
            if (ball != null && !ball.IsLoose && ball.OwnerId != "player")
            {
                float dist = Vector2.Distance(transform.position, ball.transform.position);
                if (dist <= tackleRange)
                {
                    float tackleChance = playerData.defending / 99f * 0.7f;
                    if (Random.value < tackleChance)
                    {
                        ball.SetOwner("player", transform);
                        MatchManager.Instance.RecordEvent(MatchEventType.Tackle, "player", "Tackle won");
                    }
                    else
                    {
                        // Foul chance on failed tackle
                        if (Random.value < 0.3f)
                        {
                            MatchManager.Instance.RecordEvent(MatchEventType.Foul, "player", "Foul");
                        }
                    }
                }
            }

            // Lunge forward
            rb.linearVelocity = transform.right * moveSpeed * 1.5f;
        }

        private void CallForPass()
        {
            // Signal to AI teammates that player wants the ball
            // AI will check this and pass if they have the ball
            // Simple implementation: just move toward ball
        }

        private void CheckBallPickup()
        {
            if (ball == null || !ball.IsLoose) return;

            float dist = Vector2.Distance(transform.position, ball.transform.position);
            if (dist < 0.8f)
            {
                float controlChance = 0.5f + (playerData.dribbling / 99f) * 0.5f;
                if (Random.value < controlChance)
                {
                    ball.SetOwner("player", transform);
                }
            }
        }

        private Transform FindNearestTeammate()
        {
            float closest = float.MaxValue;
            Transform nearestT = null;

            foreach (var ai in FindObjectsByType<AIPlayerController>(FindObjectsSortMode.None))
            {
                if (!ai.IsPlayerTeam) continue;
                float dist = Vector2.Distance(transform.position, ai.transform.position);
                if (dist < closest)
                {
                    closest = dist;
                    nearestT = ai.transform;
                }
            }
            return nearestT;
        }

        private bool IsAttackingRight()
        {
            var career = GameManager.Instance?.CurrentCareer;
            if (career == null) return true;
            var match = MatchManager.Instance.CurrentMatch;
            bool isHome = match.homeTeamId == career.player.clubId;
            // Home team attacks right in first half
            return isHome == MatchManager.Instance.IsFirstHalf;
        }

        private void ClampToField()
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, PitchMinX, PitchMaxX);
            pos.y = Mathf.Clamp(pos.y, PitchMinY, PitchMaxY);
            transform.position = pos;
        }

        public bool HasBall => hasBall;
    }
}
