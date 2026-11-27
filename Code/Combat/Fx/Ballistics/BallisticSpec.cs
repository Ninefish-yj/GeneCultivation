// ============================================================
// 文件: Code/Combat/Fx/Ballistics/BallisticSpec.cs
// 职责: 弹道模型规格（值对象）。描述一枚投射图元从出生到命中的轨迹类型与参数。
// 说明: 纯数据，不做积分；积分在 BallisticIntegrator。null 规格 = 现状直线匀速。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>弹道轨迹类型。</summary>
    public enum BallisticKind
    {
        /// <summary>现状：匀速直线飞向固定目标点。</summary>
        Straight,
        /// <summary>追踪：每帧转向追踪目标 Actor，目标丢失后保持当前方向飞完剩余寿命。</summary>
        Homing,
        /// <summary>抛物线：平面直线推进，Z 高度按抛物线先升后落。</summary>
        Arc,
        /// <summary>曲线：平面直线推进的同时横向正弦偏移。</summary>
        Curve
    }

    /// <summary>弹道规格。默认值对应 Straight 直线，与现状一致。</summary>
    public sealed class BallisticSpec
    {
        public readonly BallisticKind Kind;
        public readonly Actor Target;
        /// <summary>Homing 转向率（弧度/秒），限制速度方向逼近目标的角速度。</summary>
        public readonly float TurnRate;
        /// <summary>Arc 抛物线顶点抬高（格，作用于 Z）。</summary>
        public readonly float ArcHeight;
        /// <summary>Curve 横向偏移幅值（格），正负定左右弯。</summary>
        public readonly float CurveBend;
        /// <summary>弹道时长（秒），用于抛物线/曲线相位归一化。</summary>
        public readonly float Duration;

        public BallisticSpec(BallisticKind pKind, Actor pTarget = null,
            float pTurnRate = 0f, float pArcHeight = 0f, float pCurveBend = 0f, float pDuration = 0f)
        {
            Kind = pKind;
            Target = pTarget;
            TurnRate = pTurnRate;
            ArcHeight = pArcHeight;
            CurveBend = pCurveBend;
            Duration = pDuration;
        }

        /// <summary>直线匀速（现状默认）。</summary>
        public static BallisticSpec StraightSpec => new BallisticSpec(BallisticKind.Straight);
    }
}
