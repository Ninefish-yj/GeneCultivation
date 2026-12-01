using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxComposition
    {
        public static void HitImpact(Vector2 pPos, Color pColor, int pTier, float pDamage)
        {
            try
            {
                // 受击反馈口径（#406）：普通命中只留少量火花飞溅；冲击环、碎屑、核心帧书、爆发帧书等招式级图元全部摘除。
                try
                {
                    if (CombatFxArt.Sparks == null || CombatFxArt.Sparks.Length == 0) return;
                    int n = 2;
                    for (int i = 0; i < n; i++)
                    {
                        float ang = Mathf.PI * 2f * i / n + UnityEngine.Random.Range(-0.3f, 0.3f);
                        var d = FxEase.SpawnEased(CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length], pPos,
                            0.05f, 0.22f, FxLayer.Top, 28, pColor, 0.03f, 0.015f, 0.12f);
                        if (d != null) d.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.2f + pTier * 0.05f), 0f, 0.2f, 0f);
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Cast(Vector2 pPos, Color pColor, int pTier, string pElement, bool withSeal)
        {
            try
            {
                float s = 0.8f + Mathf.Clamp(pTier, 1, 13) * 0.06f;

                if (withSeal)
                {
                    try { CombatFx.SigilDomain(pPos, pElement, pColor, pTier, 1.2f + pTier * 0.16f, 0.9f); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }

                try
                {
                    FxEase.SpawnThrow(CombatFxArt.HitStars[0], pPos + new Vector2(0f, 0.2f),
                        0.05f, 0.30f, FxLayer.Top, 30, new Color(pColor.r, pColor.g, pColor.b, 0.8f),
                        0.15f * s, 0.55f * s, Vector2.zero, 1.1f, 2.4f, 0f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[0], pPos, 0.06f, 0.40f, FxLayer.Top, 16,
                        new Color(pColor.r, pColor.g, pColor.b, 0.45f), 1.2f * s, 0.35f * s);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                bool fire = !string.IsNullOrEmpty(pElement) &&
                            (pElement.Contains("fire") || pElement.Contains("lava") || pElement.Contains("burn"));
                if (fire)
                {
                    int n = 3 + Mathf.Clamp(pTier / 4, 0, 3);
                    for (int i = 0; i < n; i++)
                    {
                        try
                        {
                            var e = FxEase.SpawnEased(CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length],
                                pPos + new Vector2(UnityEngine.Random.Range(-0.35f, 0.35f), UnityEngine.Random.Range(-0.1f, 0.35f)),
                                0.05f, 0.55f, FxLayer.Top, 26,
                                new Color(1f, 0.58f, 0.16f, 0.85f), 0.05f, 0.015f, 0.2f);
                            if (e != null) e.Moving(new Vector2(UnityEngine.Random.Range(-0.15f, 0.15f), 0.55f), 0f, 0.55f, 0f);
                        }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                }

            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
