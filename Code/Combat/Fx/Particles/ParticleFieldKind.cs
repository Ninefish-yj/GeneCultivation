// ============================================================
// 文件: Code/Combat/Fx/Particles/ParticleFieldKind.cs
// 归属: CombatFx（通用持续粒子场）
// 职责: 粒子形态枚举——决定单个粒子的出生方向、漂移轨迹与受力倾向。
// 纯数据语义，不直接生成图元；具体出图由 ParticleField 按形态填充初速/重力/拖拽。
// ============================================================
namespace Code.Combat.Fx
{
    /// <summary>
    /// 持续粒子场形态。每种形态对应一类环境异象观感，参数默认值见 ParticleFieldProfile.For。
    /// </summary>
    public enum ParticleFieldKind
    {
        /// <summary>灵气上浮：慢速垂直上浮，轻柔淡出（领域/常驻灵光雏形）。</summary>
        RiseMote,

        /// <summary>灰烬飘落：自上而下降落，左右摆动，低透明。</summary>
        FallingAsh,

        /// <summary>火星上升：快速上抛后轻微回落，短促高亮。</summary>
        RisingSpark,

        /// <summary>符文环绕：绕锚点圆周切向悬浮，缓慢公转。</summary>
        OrbitRune,

        /// <summary>光点游走：锚点附近随机游走漂移，轨迹散漫。</summary>
        DriftWisp,

        /// <summary>云雾流动：水平缓流，大尺寸、低透明、长寿命。</summary>
        FlowMist,
    }
}
