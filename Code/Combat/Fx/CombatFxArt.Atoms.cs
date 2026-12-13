using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite MakeAtomBeam(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float gate = Mathf.Clamp01(1f - Mathf.Abs(dy) / 0.92f);
                float width = 0.055f + 0.075f * (1f - Mathf.Abs(dy));
                float a = Mathf.Clamp01(1f - Mathf.Abs(dx) / width) * gate;
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(dx) / 0.02f) * gate * 0.7f);
                float fy = Mathf.Abs(dy) - 0.88f;
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + fy * fy) / 0.14f) * 0.8f);
                return a;
            });
        }
    }
}
