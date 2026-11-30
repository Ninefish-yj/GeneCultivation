using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        public static void Shatter(Vector2 pPos, Color pColor, int pTier, string pElement, float pRadius)
        {
            try
            {
                var p = CombatFxCore.Spawn(ElementFxArt.Shatter(pElement), pPos, 1f / 128f,
                    0.3f + Mathf.Min(0.25f, pTier * 0.015f), FxLayer.Ground, 60);
                if (p == null) return;
                p.Sized(pRadius * 0.8f, pRadius * 1.1f);
                p.Color(pColor, new Color(pColor.r, pColor.g, pColor.b, 0f));
                p.Rot = UnityEngine.Random.Range(0f, 360f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Shockwave(Vector2 pPos, Color pColor, int pTier, float pScale = 1.6f)
        {
            try
            {
                float s0 = Mathf.Clamp(pScale, 0.4f, 3.2f);
                FxEase.Ring(CombatFxArt.Shocks[1], pPos, 0.06f, 0.45f, FxLayer.Top, 18,
                    new Color(pColor.r, pColor.g, pColor.b, 0.55f), s0 * 0.22f, s0);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
