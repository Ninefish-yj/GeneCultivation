// ============================================================
// 文件: Effects/ConceptNullFx.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 概念湮灭（mv_concept_null）专属外部帧演出。
// 说明: 外部序列帧优先；素材未入库/帧不足时门面返回 null，不叠加专属层，
//       通用 GroundSlam/SpeedLines 已在 CombatMoveDirector 的 Strike 分支跑过，此处不重复补程序化。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        /// <summary>概念湮灭：在目标位置播放线框选中·抽色错位·缩黑点白闪·湮灭噪点帧书（素材自带灰度调色，不染招式色）。</summary>
        public static void ConceptNull(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                if (ExternalFxPlayer.Play("gc_concept_null", pPos, 3.5f) != null) return;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
