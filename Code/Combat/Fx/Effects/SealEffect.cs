// ============================================================
// 文件: Effects/SealEffect.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 六芒封印与空间撕裂。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        /// <summary>
        /// v0.35.5: deep-awakening seal - a single hexagon glyph, no white bars, no spark spam.
        /// One-shot, follows the actor for a short fade, size is body-scaled.
        /// </summary>
        public static void HexSeal(Vector2 pPos, Color pColor, int pTier, float pScaleMul = 1f)
        {
            try
            {
                var glyph = CombatFxGlyphs.Get("art_glyph_hexseal");
                if (glyph == null) return;
                float s = (0.85f + Mathf.Clamp(pTier, 1, 13) * 0.05f) * Mathf.Max(0.5f, pScaleMul);
                var p = CombatFxCore.Spawn(glyph, pPos + new Vector2(0f, 0.18f), 1f / 64f, 1.15f, FxLayer.Top, 32);
                if (p == null) return;
                p.Sized(s, s);
                p.Color(new Color(pColor.r, pColor.g, pColor.b, 0.85f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                p.Spin = 18f;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void SpaceTear(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                var glyph = CombatFxGlyphs.Get("art_glyph_spacetear");
                if (glyph == null) return;
                float s = 1.1f + Mathf.Clamp(pTier, 1, 13) * 0.07f;
                var p = CombatFxCore.Spawn(glyph, pPos + new Vector2(0f, 0.2f), 1f / 64f, 0.9f, FxLayer.Cine, 40);
                if (p != null)
                {
                    p.Sized(s * 0.85f, s * 1.35f);          // 竖长：像被撕开的缝
                    p.Color(new Color(pColor.r, pColor.g, pColor.b, 0.9f), new Color(pColor.r, pColor.g, pColor.b, 0f));
                    p.Spin = 0f;
                }
                // 碎屑向缝里吸（不是向外炸）
                for (int i = 0; i < 10; i++)
                {
                    var sh = FxEase.SpawnEased(CombatFxArt.Sparks[i % CombatFxArt.Sparks.Length],
                        pPos + new Vector2(UnityEngine.Random.Range(-1.1f, 1.1f), UnityEngine.Random.Range(-1.3f, 1.3f)),
                        0.05f, 0.5f, FxLayer.Cine, 26, pColor, 0.05f, 0.01f, 0.2f);
                    if (sh == null) continue;
                    Vector2 toSeam = (pPos - sh.Pos) * 0.9f;
                    sh.Moving(toSeam, 0f, 0.45f, 0f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
