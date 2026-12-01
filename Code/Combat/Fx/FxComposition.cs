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

                // 贴地法阵环已下线：受击瞬间改为低位瞬时扩散环（Over 层）+ 碎屑，短促寿命、随档位/伤害分级，非常驻底盘
                try
                {
                    if (CombatFxArt.Shocks != null && CombatFxArt.Shocks.Length > 0)
                    {
                        int shockIdx = heavy ? Mathf.Min(1, CombatFxArt.Shocks.Length - 1) : 0;
                        FxEase.Ring(CombatFxArt.Shocks[shockIdx], pPos, 0.05f, 0.22f, FxLayer.Over, 18,
                            new Color(pColor.r, pColor.g, pColor.b, 0.4f),
                            0.15f * s, (heavy ? 1.6f : 1.1f) * s);
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                try
                {
                    if (CombatFxArt.Debris != null && CombatFxArt.Debris.Length > 0)
                    {
                        int debrisN = heavy ? 2 : 1;
                        for (int i = 0; i < debrisN; i++)
                        {
                            float ang = Mathf.PI * 2f * i / debrisN + UnityEngine.Random.Range(-0.4f, 0.4f);
                            var d = CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                                pPos, 0.05f, UnityEngine.Random.Range(0.22f, 0.34f), FxLayer.Top, 26);
                            if (d != null)
                                d.Color(new Color(0.75f, 0.7f, 0.55f))
                                 .Sized(0.08f * s, 0.03f)
                                 .Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (1.6f + s),
                                     UnityEngine.Random.Range(1.5f, 2.5f), 1f, 5f);
                        }
                    }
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
