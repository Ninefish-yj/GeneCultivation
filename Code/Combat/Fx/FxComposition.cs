using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxComposition
    {
        public static void HitImpact(Vector2 pPos, Color pColor, int pTier, float pDamage)
        {
            try
            {
                float s = 0.55f + Mathf.Clamp(pTier, 1, 13) * 0.05f;
                bool heavy = pDamage >= 800f;

                try
                {
                    var gnd = FxEase.SpawnEased(CombatFxArt.Rings[heavy ? 2 : 1], pPos,
                        0.30f * s, 0.34f, FxLayer.Ground, 8,
                        new Color(pColor.r, pColor.g, pColor.b, 0.34f),
                        0.12f * s, (heavy ? 1.5f : 1.0f) * s, 0.22f);
                    if (gnd != null) gnd.YRatio = 0.38f;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                try
                {
                    CombatFxParticle coreF = null;
                    if (heavy)
                    {
                        var bb = CombatFxArt.Flipbook(FxFlipKind.BlastBurst);
                        if (bb.Ready)
                        {
                            coreF = CombatFxCore.Spawn(bb.Frames, pPos, 0.05f, 0.24f, FxLayer.Top, 34);
                            if (coreF != null)
                            {
                                coreF.Fps = 0f;
                                coreF.Sized(0.12f * s, 0.55f * s);
                                coreF.Color(pColor, new Color(pColor.r, pColor.g, pColor.b, 0f));
                            }
                        }
                    }
                    if (coreF == null)
                    {
                        var core = FxEase.SpawnEased(CombatFxArt.HitStars[0], pPos, 0.05f, 0.18f, FxLayer.Top, 34,
                            pColor, 0.12f * s, 0.45f * s, 0.1f);
                        if (core != null) core.Spin = 25f;
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[heavy ? 1 : 0], pPos, 0.06f, 0.28f, FxLayer.Top, 20,
                        new Color(pColor.r, pColor.g, pColor.b, 0.5f), 0.25f * s, (heavy ? 1.9f : 1.3f) * s);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                int n = heavy ? 4 : 2;
                for (int i = 0; i < n; i++)
                {
                    try
                    {
                        float ang = Mathf.PI * 2f * i / n + UnityEngine.Random.Range(-0.3f, 0.3f);
                        var d = FxEase.SpawnEased(CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length], pPos,
                            0.05f, 0.22f, FxLayer.Top, 28, pColor, 0.03f, 0.015f, 0.12f);
                        if (d != null) d.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.2f + s), 0f, 0.2f, 0f);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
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
