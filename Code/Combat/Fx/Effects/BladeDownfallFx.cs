// ============================================================
// 文件: Effects/BladeDownfallFx.cs
// 归属: CombatFx（元素/形态演出门面，partial）
// 职责: 空中肘击（mv_blade_downfall）专属外部帧演出。
// 说明: 外部序列帧优先；素材未入库/帧不足时门面返回 null，不叠加专属层，
//       通用 Slam/SpeedLines/GroundSlam 已在 CombatMoveDirector 的 Strike 分支跑过，此处不重复补程序化。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFx
    {
        /// <summary>空中肘击：在目标位置播放气环上冲·斜向锥击·接触爆白·尘环淡出帧书（素材自带青白调色，不染招式色）。</summary>
        public static void BladeDownfall(Vector2 pPos, Color pColor, int pTier)
        {
            try
            {
                if (ExternalFxPlayer.Play("gc_blade_downfall", pPos, 3.5f) != null) return;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
