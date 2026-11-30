// ============================================================
// 文件: VariantResolver.cs
// 职责: 按「段位门槛 + 情境」从条目变体里选出本次演法；无变体回退条目主形态。
// 说明: 纯函数、无副作用、不读世界状态；选招归属仍在玩法/AI 层（方案 12.4）。
//       阶段 1 只产出计划值，不接 Cast、不接表现分派。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>一次出手的演法计划：变体覆盖后的有效取值（未覆盖项沿用条目主形态）。</summary>
    public struct CodexVariantPlan
    {
        public bool HasVariant;
        public string VariantId;

        public AbilityFxPattern Pattern;
        public AbilityEffectKind EffectKind;

        public CodexVariantRoute Route;
        public string FxFamily;
        public CodexVariantBallistic Ballistic;
        public CodexVariantLink LinkIn;
        public CodexVariantLink LinkOut;
    }

    public static class VariantResolver
    {
        /// <summary>按登记表解析；空表直接回退主形态。</summary>
        public static CodexVariantPlan Resolve(
            AbilityCodexEntry pEntry, int pStage, CodexVariantCondition pContext)
        {
            if (pEntry == null) return default(CodexVariantPlan);
            return Resolve(pEntry, pStage, CodexVariants.Of(pEntry.Id), pContext);
        }

        /// <summary>按显式变体集解析（便于单测与后续按系试点）。</summary>
        public static CodexVariantPlan Resolve(
            AbilityCodexEntry pEntry, int pStage,
            IReadOnlyList<CodexVariant> pVariants, CodexVariantCondition pContext)
        {
            CodexVariantPlan plan = Primary(pEntry);
            if (pEntry == null || pVariants == null || pVariants.Count == 0) return plan;

            CodexVariant picked = Pick(pStage, pVariants, pContext);
            if (picked == null) return plan;

            plan.HasVariant = true;
            plan.VariantId = picked.VariantId;
            if (picked.Pattern.HasValue) plan.Pattern = picked.Pattern.Value;
            if (picked.EffectKind.HasValue) plan.EffectKind = picked.EffectKind.Value;
            plan.Route = picked.Route;
            plan.FxFamily = picked.FxFamily;
            plan.Ballistic = picked.Ballistic;
            plan.LinkIn = picked.LinkIn;
            plan.LinkOut = picked.LinkOut;
            return plan;
        }

        /// <summary>条目主形态：变体缺失时的唯一兜底，也是覆盖率统计的基线。</summary>
        private static CodexVariantPlan Primary(AbilityCodexEntry pEntry)
        {
            CodexVariantPlan plan = default(CodexVariantPlan);
            plan.HasVariant = false;
            plan.Route = CodexVariantRoute.Inherit;
            plan.Ballistic = CodexVariantBallistic.Inherit;
            if (pEntry != null)
            {
                plan.Pattern = pEntry.Pattern;
                plan.EffectKind = pEntry.EffectKind;
            }
            return plan;
        }

        /// <summary>
        /// 选择顺序：情境明确命中的变体优先于常驻变体；同档按登记顺序取第一条。
        /// 段位门槛用 TargetTier 判定（0 与 1 等价，均表示一段可用）。
        /// </summary>
        private static CodexVariant Pick(
            int pStage, IReadOnlyList<CodexVariant> pVariants, CodexVariantCondition pContext)
        {
            CodexVariant conditional = null;
            for (int i = 0; i < pVariants.Count; i++)
            {
                CodexVariant v = pVariants[i];
                if (v == null || !v.UsableAt(pStage) || !v.Matches(pContext)) continue;

                if (v.Condition != CodexVariantCondition.None) return v;
                if (conditional == null) conditional = v;
            }
            return conditional;
        }
    }
}
