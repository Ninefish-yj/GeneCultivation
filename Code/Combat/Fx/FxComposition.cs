// ============================================================
// v0.37.2: FX compositions
//   A composition is NOT a pile of sprites. Each one has four
//   semantic layers, and the layers must read as ONE image:
//
//     ground  : where it happened      (crack / seal, flat on floor)
//     core    : what hit               (single bright focal shape)
//     wave    : how it pushed          (expanding ring(s), outward)
//     debris  : what flew off          (few short-lived specks)
//
//   If a layer has no meaning for the situation, it is omitted -
//   no layer is added "for richness".
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxComposition
    {
        /// <summary>Impact: crack on the ground + focal star + one shockwave + 4 specks. Reads as "撞".</summary>
        public static void HitImpact(Vector2 pPos, Color pColor, int pTier, float pDamage)
        {
            try
            {
                float s = 0.55f + Mathf.Clamp(pTier, 1, 13) * 0.05f;
                bool heavy = pDamage >= 800f;

                // ground: short crack, stays on the floor
                try
                {
                    FxEase.SpawnEased(CombatFxArt.Crack, pPos, 0.05f, heavy ? 0.45f : 0.3f, FxLayer.Ground, 4,
                        new Color(0.30f, 0.26f, 0.24f, heavy ? 0.7f : 0.5f), 0.35f, (heavy ? 1.1f : 0.8f) * s, 0f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // core: one focal shape (never two competing cores)
                try
                {
                    var core = FxEase.SpawnEased(CombatFxArt.HitStars[0], pPos, 0.05f, 0.18f, FxLayer.Top, 34,
                        pColor, 0.12f * s, 0.45f * s, 0.1f);
                    if (core != null) core.Spin = 25f;
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // wave: one outward ring, thicker when heavy
                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[heavy ? 1 : 0], pPos, 0.06f, 0.28f, FxLayer.Top, 20,
                        new Color(pColor.r, pColor.g, pColor.b, 0.5f), 0.25f * s, (heavy ? 1.9f : 1.3f) * s);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // debris: 4 specks max, outward, short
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

        /// <summary>Cast: seal on the floor + rising column + closing ring. Reads as "施法".</summary>
        public static void Cast(Vector2 pPos, Color pColor, int pTier, string pElement, bool withSeal)
        {
            try
            {
                float s = 0.8f + Mathf.Clamp(pTier, 1, 13) * 0.06f;

                // ground: domain seal (only when the realm deserves it)
                if (withSeal)
                {
                    try { CombatFx.SigilDomain(pPos, pElement, pColor, pTier, 1.2f + pTier * 0.16f, 0.9f); }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }

                // core: single focal burst at the body
                try
                {
                    var core = FxEase.SpawnEased(CombatFxArt.HitStars[0], pPos + new Vector2(0f, 0.2f),
                        0.05f, 0.30f, FxLayer.Top, 30, pColor, 0.15f * s, 0.55f * s, 0.15f);
                    if (core != null) core.Color(new Color(pColor.r, pColor.g, pColor.b, 0.8f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // wave: one closing ring (inward feel = gathering, not exploding)
                try
                {
                    FxEase.Ring(CombatFxArt.Shocks[0], pPos, 0.06f, 0.40f, FxLayer.Top, 16,
                        new Color(pColor.r, pColor.g, pColor.b, 0.45f), 1.2f * s, 0.35f * s);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // embers: ONLY for fire-family casts (moved here from terrain decals)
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

                // column: short vertical light, keeps the "upward" reading of casting
                try
                {
                    FxEase.SpawnEased(CombatFxArt.HolyLight, pPos + new Vector2(0f, 0.55f), 0.02f, 0.32f,
                        FxLayer.Top, 12, new Color(pColor.r, pColor.g, pColor.b, 0.45f), 0.10f, 0.9f * s, 0f);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
