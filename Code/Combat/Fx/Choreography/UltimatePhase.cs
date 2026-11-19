// ============================================================
// 文件: Code/Combat/Fx/Choreography/UltimatePhase.cs
// 归属: CombatFx（大招相位时间轴）
// 职责: 大招演出的阶段枚举——把一套大招拆成可编排、可复用的时间相位。
// ============================================================
namespace Code.Combat.Fx
{
    /// <summary>大招演出相位顺序：蓄力 → 临界 → 爆发 → 收束。</summary>
    public enum UltimatePhase
    {
        /// <summary>蓄力：暗幕收拢、聚光、符文亮起、粒子向锚点汇聚。</summary>
        Charge,

        /// <summary>临界：慢动作 / 停帧，亮斑膨胀，万物屏息。</summary>
        Critical,

        /// <summary>爆发：光柱 / 法阵 / 环扩散、全屏闪、地形响应。</summary>
        Burst,

        /// <summary>收束：粒子回流、暗幕褪去、残留余韵。</summary>
        Release,
    }
}
