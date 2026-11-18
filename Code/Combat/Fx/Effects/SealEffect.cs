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
            // 六芒封印图元已随旧线描图元移除
        }

        public static void SpaceTear(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                // 空间撕裂图元已随旧线描图元移除，保留吸向裂缝的碎屑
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
