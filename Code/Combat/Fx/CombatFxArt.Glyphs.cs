using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static float SegDist(float x, float y, float x1, float y1, float x2, float y2)
        {
            float dx = x2 - x1, dy = y2 - y1;
            float len2 = dx * dx + dy * dy;
            float t = len2 < 0.0001f ? 0f : Mathf.Clamp01(((x - x1) * dx + (y - y1) * dy) / len2);
            float px = x1 + dx * t, py = y1 + dy * t;
            return Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
        }

        private static float SegGlow(float x, float y, float x1, float y1, float x2, float y2, float thick)
        {
            float d = SegDist(x, y, x1, y1, x2, y2);
            if (d > thick) return 0f;
            return Mathf.Clamp01(1f - d / thick);
        }
    }
}
