// ============================================================
// 文件: Effects/ElementDoomFx.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 元素终焉（mv_element_doom）专属外部帧演出。
// 说明: 外部序列帧优先；素材未入库/帧不足时门面返回 null，不叠加专属层，
//       通用 BeamVisual 已在 CombatMoveDirector 的 Beam 分支跑过，此处不重复补程序化。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        /// <summary>元素终焉：在目标位置播放四球公转·坍缩螺旋·光束爆裂帧书（素材自带火冰雷土调色，不染招式色）。</summary>
        public static void ElementDoom(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                // 手绘帧书已隔离出模组：暂用程序化冲击波兜底，避免该招式完全无演出。
                Shockwave(pPos, pColor, pTier, 1.8f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
