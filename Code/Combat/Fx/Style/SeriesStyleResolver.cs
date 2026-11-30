// ============================================================
// 文件: SeriesStyleResolver.cs
// 职责: 表现风格解析：变体显式族 > 系别档 > 全局默认（方案 11.4）。
// 说明: 纯函数，不持状态；阶段 1 只产出解析结果，不接 AbilityCodexFx 消费。
//       条目三段规格的显式图元优先级高于本层，由消费方在取件时先判空。
// ============================================================

using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    /// <summary>一次取件用的风格视图：系别兜底档 + 变体族覆盖标记。</summary>
    public struct SeriesStyleResolved
    {
        public AbilitySeries Series;
        public SeriesStyleSlot Slot;

        /// <summary>变体给了显式族取向时为 true，消费方优先用它而不是 Slot 的族。</summary>
        public bool HasVariantFamily;

        /// <summary>变体族键（与族枚举同名）；空表示沿用 Slot。</summary>
        public string VariantFamily;
    }

    public static class SeriesStyleResolver
    {
        /// <summary>解析某系在本次出手下的风格。<paramref name="pVariantFamily"/> 为空即走系别兜底。</summary>
        public static SeriesStyleResolved Resolve(AbilitySeries pSeries, string pVariantFamily)
        {
            SeriesStyleResolved r = new SeriesStyleResolved();
            r.Series = pSeries;
            r.Slot = SeriesStyles.Of(pSeries);
            r.HasVariantFamily = !string.IsNullOrEmpty(pVariantFamily);
            r.VariantFamily = r.HasVariantFamily ? pVariantFamily : null;
            return r;
        }

        /// <summary>直接按变体计划解析；无变体时等价于系别兜底。</summary>
        public static SeriesStyleResolved Resolve(AbilitySeries pSeries, CodexVariantPlan pPlan)
        {
            return Resolve(pSeries, pPlan.HasVariant ? pPlan.FxFamily : null);
        }
    }
}
