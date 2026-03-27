using UnityEngine;

namespace PitchRise.Match
{
    public class BallController : MonoBehaviour
    {
        public string OwnerId { get; private set; } // who has the ball
        public bool IsLoose => string.IsNullOrEmpty(OwnerId);
        public Transform OwnerTransform { get; private set; }

        private Rigidbody2D rb;
        private const float PitchMinX = -8.5f;
        private const float PitchMaxX = 8.5f;
        private const float PitchMinY = -5.5f;
        private const float PitchMaxY = 5.5f;

        // Goal boundaries
        public const float GoalY_Min = -1.2f;
        public const float GoalY_Max = 1.2f;
        public const float GoalX_Left = -8.5f;
        public const float GoalX_Right = 8.5f;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (OwnerTransform != null && !IsLoose)
            {
                // Ball follows owner with slight offset in front
                Vector2 dir = OwnerTransform.right;
                transform.position = (Vector2)OwnerTransform.position + dir * 0.4f;
                rb.linearVelocity = Vector2.zero;
            }

            // Keep ball in bounds
            ClampToPitch();

            // Check for goals
            CheckGoal();
        }

        public void SetOwner(string ownerId, Transform ownerTransform)
        {
            OwnerId = ownerId;
            OwnerTransform = ownerTransform;
            rb.linearVelocity = Vector2.zero;
        }

        public void Release()
        {
            OwnerId = null;
            OwnerTransform = null;
        }

        public void Kick(Vector2 direction, float power)
        {
            Release();
            rb.linearVelocity = direction.normalized * power;
        }

        public void Pass(Vector2 target, float power)
        {
            Release();
            Vector2 dir = (target - (Vector2)transform.position).normalized;
            rb.linearVelocity = dir * power;
        }

        public void Shoot(Vector2 direction, float power)
        {
            Release();
            rb.linearVelocity = direction.normalized * power;
        }

        public void Stop()
        {
            rb.linearVelocity = Vector2.zero;
            Release();
        }

        private void ClampToPitch()
        {
            Vector3 pos = transform.position;
            bool clamped = false;

            if (pos.x < PitchMinX) { pos.x = PitchMinX; clamped = true; }
            if (pos.x > PitchMaxX) { pos.x = PitchMaxX; clamped = true; }
            if (pos.y < PitchMinY) { pos.y = PitchMinY; clamped = true; }
            if (pos.y > PitchMaxY) { pos.y = PitchMaxY; clamped = true; }

            if (clamped)
            {
                transform.position = pos;
                rb.linearVelocity = Vector2.zero;
            }
        }

        private void CheckGoal()
        {
            Vector3 pos = transform.position;

            // Left goal (away team scores)
            if (pos.x <= GoalX_Left + 0.1f && pos.y >= GoalY_Min && pos.y <= GoalY_Max)
            {
                if (rb.linearVelocity.x < -1f) // ball moving towards goal
                {
                    // Goal scored on left side
                    var mm = MatchManager.Instance;
                    if (mm != null && mm.IsPlaying)
                    {
                        string scorer = IsLoose ? "unknown" : OwnerId;
                        // Left goal = away team scored if home attacks right
                        mm.RecordEvent(MatchEventType.Goal, scorer, "Goal!");
                        Stop();
                    }
                }
            }

            // Right goal (home team scores)
            if (pos.x >= GoalX_Right - 0.1f && pos.y >= GoalY_Min && pos.y <= GoalY_Max)
            {
                if (rb.linearVelocity.x > 1f)
                {
                    var mm = MatchManager.Instance;
                    if (mm != null && mm.IsPlaying)
                    {
                        string scorer = IsLoose ? "unknown" : OwnerId;
                        mm.RecordEvent(MatchEventType.Goal, scorer, "Goal!");
                        Stop();
                    }
                }
            }
        }

        public float DistanceTo(Vector2 point)
        {
            return Vector2.Distance(transform.position, point);
        }
    }
}
