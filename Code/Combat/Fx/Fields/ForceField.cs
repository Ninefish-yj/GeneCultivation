// ============================================================
// 文件: Code/Combat/Fx/Fields/ForceField.cs
// 职责: Fx 物理场定义。只作用于带 RespondToForce 标记的 Fx 粒子；
//       原版单位的移动/寻路/AI 一律不读本场，不做伤害结算。
// 说明: 本文件只放类型与运行时状态；注册表与施力调度在 ForceFieldDirector。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>力场类型：吸引 / 排斥 / 引力井（径向向内 + 竖直下落）。</summary>
    public enum ForceFieldKind
    {
        Attract,
        Repel,
        GravityWell
    }

    /// <summary>一枚运行中的 Fx 物理场。</summary>
    internal sealed class ForceField
    {
        public int Id;
        public ForceFieldKind Kind;
        /// <summary>挂跟随单位（非空时中心每帧取该单位位置）；null 用固定锚点。</summary>
        public Actor AnchorActor;
        public Vector2 AnchorPoint;
        /// <summary>作用半径（格）。</summary>
        public float Radius;
        /// <summary>场强；Attract/Repel 为径向加速度（格/秒²），GravityWell 为向内径向强度。</summary>
        public float Strength;
        /// <summary>距离衰减：0 = 半径内恒强，1 = 线性到边缘衰减为 0。</summary>
        public float Falloff;
        /// <summary>剩余寿命（秒）；到期回收。</summary>
        public float Life;
        public bool Active = true;

        /// <summary>当前场中心（挂单位时跟随单位）。</summary>
        public Vector2 Center => AnchorActor != null
            ? FxAnchors.Of(AnchorActor, AnchorActor.current_position)
            : AnchorPoint;
    }
}
