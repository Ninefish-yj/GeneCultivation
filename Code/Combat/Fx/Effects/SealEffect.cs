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
        public static void SpaceTear(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                // 外部手绘序列帧优先：帧书承担主体裂缝与碎片（素材自带紫黑调色，不再染色）；
                // 素材未入库/帧不足时门面返回 null，回退下方程序化碎屑。
                if (ExternalFxPlayer.Play("gc_space_tear", pPos, 3f) != null) return;

                // 回退：碎屑向缝里吸（不是向外炸）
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
