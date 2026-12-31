namespace Code.Combat.Moves
{
    /// <summary>
    /// 终极技的交付方式：决定这一招的伤害与状态从哪个点、以什么形状扩散出去，
    /// 是十二招彼此区分的第一维（存档 §2.1）。
    /// </summary>
    public enum UltimateDeliver
    {
        /// <summary>无专属机制，走单体重击。</summary>
        None = 0,

        /// <summary>在目标点上一次性范围结算（落点型）。</summary>
        Area = 1,

        /// <summary>沿施法者→目标采样若干点，形成贯穿（射线型）。</summary>
        Path = 2,

        /// <summary>以施法者自身为圆心爆发（周身型）。</summary>
        Burst = 3,

        /// <summary>沿路径多段连锁，段半径更小但覆盖更长（连锁型）。</summary>
        Chain = 4,

        /// <summary>只作用于自身：治疗与自身增益，不产生敌方范围伤害。</summary>
        Rally = 5,
    }
}
