
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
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
        public static CodexVariantPlan Resolve(
            AbilityCodexEntry pEntry, int pStage, CodexVariantCondition pContext)
        {
            if (pEntry == null) return default(CodexVariantPlan);
            return Resolve(pEntry, pStage, CodexVariants.Of(pEntry.Id), pContext);
        }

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
