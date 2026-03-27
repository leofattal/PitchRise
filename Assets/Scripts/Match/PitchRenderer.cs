using UnityEngine;

namespace PitchRise.Match
{
    /// <summary>
    /// Generates the 2D football pitch at runtime using line renderers and sprites.
    /// No external assets needed — everything is procedurally created.
    /// </summary>
    public class PitchRenderer : MonoBehaviour
    {
        [Header("Pitch Dimensions")]
        public float pitchWidth = 17f;   // total width (X axis)
        public float pitchHeight = 11f;  // total height (Y axis)

        [Header("Colors")]
        public Color grassColor = new Color(0.18f, 0.55f, 0.2f);
        public Color grassStripeColor = new Color(0.15f, 0.50f, 0.17f);
        public Color lineColor = Color.white;
        public Color goalColor = Color.white;

        private void Start()
        {
            CreatePitch();
        }

        public void CreatePitch()
        {
            float hw = pitchWidth / 2f;
            float hh = pitchHeight / 2f;

            // Background grass
            CreateGrassBackground(hw, hh);

            // Pitch boundary lines
            DrawRect(-hw, -hh, hw, hh, "Boundary");

            // Center line
            DrawLine(0, -hh, 0, hh, "CenterLine");

            // Center circle
            DrawCircle(Vector2.zero, 1.8f, 32, "CenterCircle");

            // Center spot
            CreateSpot(Vector2.zero, "CenterSpot");

            // Penalty areas
            float penaltyW = 3.5f;
            float penaltyH = 4f;

            // Left penalty area
            DrawRect(-hw, -penaltyH / 2f, -hw + penaltyW, penaltyH / 2f, "LeftPenaltyArea");
            // Left goal area
            DrawRect(-hw, -1.5f, -hw + 1.5f, 1.5f, "LeftGoalArea");
            // Left penalty spot
            CreateSpot(new Vector2(-hw + 2.5f, 0), "LeftPenaltySpot");

            // Right penalty area
            DrawRect(hw - penaltyW, -penaltyH / 2f, hw, penaltyH / 2f, "RightPenaltyArea");
            // Right goal area
            DrawRect(hw - 1.5f, -1.5f, hw, 1.5f, "RightGoalArea");
            // Right penalty spot
            CreateSpot(new Vector2(hw - 2.5f, 0), "RightPenaltySpot");

            // Goals (thicker lines)
            float goalH = 1.2f;
            DrawGoal(-hw, goalH, true, "LeftGoal");
            DrawGoal(hw, goalH, false, "RightGoal");
        }

        private void CreateGrassBackground(float hw, float hh)
        {
            // Main grass
            var grass = CreateQuad("Grass", new Vector2(0, 0), pitchWidth + 2f, pitchHeight + 2f, grassColor, -10);

            // Alternating stripes
            float stripeWidth = pitchWidth / 8f;
            for (int i = 0; i < 8; i++)
            {
                if (i % 2 == 0) continue;
                float x = -hw + stripeWidth * i + stripeWidth / 2f;
                CreateQuad($"Stripe_{i}", new Vector2(x, 0), stripeWidth, pitchHeight, grassStripeColor, -9);
            }
        }

        private GameObject CreateQuad(string name, Vector2 pos, float width, float height, Color color, int sortOrder)
        {
            var obj = new GameObject(name);
            obj.transform.parent = transform;
            obj.transform.position = new Vector3(pos.x, pos.y, 0);

            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = CreateRectSprite();
            sr.color = color;
            sr.sortingOrder = sortOrder;
            obj.transform.localScale = new Vector3(width, height, 1);

            return obj;
        }

        private void DrawRect(float x1, float y1, float x2, float y2, string name)
        {
            var obj = new GameObject(name);
            obj.transform.parent = transform;
            var lr = obj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = lineColor;
            lr.endColor = lineColor;
            lr.startWidth = 0.05f;
            lr.endWidth = 0.05f;
            lr.positionCount = 5;
            lr.sortingOrder = -5;
            lr.useWorldSpace = true;
            lr.SetPosition(0, new Vector3(x1, y1, 0));
            lr.SetPosition(1, new Vector3(x2, y1, 0));
            lr.SetPosition(2, new Vector3(x2, y2, 0));
            lr.SetPosition(3, new Vector3(x1, y2, 0));
            lr.SetPosition(4, new Vector3(x1, y1, 0));
        }

        private void DrawLine(float x1, float y1, float x2, float y2, string name)
        {
            var obj = new GameObject(name);
            obj.transform.parent = transform;
            var lr = obj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = lineColor;
            lr.endColor = lineColor;
            lr.startWidth = 0.05f;
            lr.endWidth = 0.05f;
            lr.positionCount = 2;
            lr.sortingOrder = -5;
            lr.useWorldSpace = true;
            lr.SetPosition(0, new Vector3(x1, y1, 0));
            lr.SetPosition(1, new Vector3(x2, y2, 0));
        }

        private void DrawCircle(Vector2 center, float radius, int segments, string name)
        {
            var obj = new GameObject(name);
            obj.transform.parent = transform;
            var lr = obj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = lineColor;
            lr.endColor = lineColor;
            lr.startWidth = 0.05f;
            lr.endWidth = 0.05f;
            lr.positionCount = segments + 1;
            lr.sortingOrder = -5;
            lr.useWorldSpace = true;
            lr.loop = true;

            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                float x = center.x + Mathf.Cos(angle) * radius;
                float y = center.y + Mathf.Sin(angle) * radius;
                lr.SetPosition(i, new Vector3(x, y, 0));
            }
        }

        private void CreateSpot(Vector2 pos, string name)
        {
            var obj = new GameObject(name);
            obj.transform.parent = transform;
            obj.transform.position = new Vector3(pos.x, pos.y, 0);
            obj.transform.localScale = Vector3.one * 0.1f;

            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = CreateRectSprite();
            sr.color = lineColor;
            sr.sortingOrder = -4;
        }

        private void DrawGoal(float x, float halfHeight, bool isLeft, string name)
        {
            var obj = new GameObject(name);
            obj.transform.parent = transform;
            var lr = obj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = goalColor;
            lr.endColor = goalColor;
            lr.startWidth = 0.1f;
            lr.endWidth = 0.1f;
            lr.positionCount = 4;
            lr.sortingOrder = -3;
            lr.useWorldSpace = true;

            float depth = isLeft ? -0.5f : 0.5f;
            lr.SetPosition(0, new Vector3(x, halfHeight, 0));
            lr.SetPosition(1, new Vector3(x + depth, halfHeight, 0));
            lr.SetPosition(2, new Vector3(x + depth, -halfHeight, 0));
            lr.SetPosition(3, new Vector3(x, -halfHeight, 0));
        }

        private static Sprite cachedRectSprite;
        public static Sprite CreateRectSprite()
        {
            if (cachedRectSprite != null) return cachedRectSprite;

            Texture2D tex = new Texture2D(4, 4);
            Color[] colors = new Color[16];
            for (int i = 0; i < 16; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();

            cachedRectSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), Vector2.one * 0.5f, 4f);
            return cachedRectSprite;
        }
    }
}
