// ============================================================
// 文件: Code/Combat/Fx/Interaction/FxInteractionKind.cs
// 职责: 命中帧交互表现类型枚举。纯表现层，不绑定伤害结算。
// ============================================================
namespace Code.Combat.Fx
{
    /// <summary>命中交互表现类型。</summary>
    public enum FxInteractionKind
    {
        /// <summary>反射：命中处向外对称两段弧光短线。</summary>
        Reflect,
        /// <summary>吸收：向内收拢的旋涡环。</summary>
        Absorb,
        /// <summary>融合：双色光斑叠合渐隐。</summary>
        Fuse,
        /// <summary>切割：一条快速淡出的直线光痕。</summary>
        Cut,
        /// <summary>传导：沿连线的短链电弧。</summary>
        Conduct
    }
}
