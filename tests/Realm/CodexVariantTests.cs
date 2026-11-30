#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>演法变体·纯逻辑核：无变体回退、覆盖优先级、段位门槛夹取、情境筛选。</summary>
    public class CodexVariantTests
    {
        private static AbilityCodexEntry Entry(
            AbilityFxPattern pPattern = AbilityFxPattern.Burst,
            AbilityEffectKind pKind = AbilityEffectKind.Damage)
        {
            return new AbilityCodexEntry(
                "sprite_999", "测试", "Test", AbilitySeries.Element, 3,
                AbilityCostKind.None, 0f,
                pKind, pPattern,
                "AtomBeam", null, 0xFF0000u,
                1f, 3f, 1f,
                null, 0f, false,
                "", "", "", "", "");
        }

        private static CodexVariant Variant(
            string pId, CodexVariantRoute pRoute = CodexVariantRoute.Inherit,
            AbilityFxPattern? pPattern = null,
            CodexVariantCondition pCondition = CodexVariantCondition.None,
            int pTier = 0)
        {
            return new CodexVariant(
                "sprite_999", pId, pId, "",
                CodexVariantRole.Strike, pRoute, null,
                pCondition, pPattern, null,
                CodexVariantBallistic.Inherit,
                CodexVariantLink.None, CodexVariantLink.None, pTier);
        }

        [Fact]
        public void Resolve_NoVariants_FallsBackToPrimaryForm()
        {
            AbilityCodexEntry e = Entry(AbilityFxPattern.Beam, AbilityEffectKind.Control);

            CodexVariantPlan plan = VariantResolver.Resolve(
                e, 2, new List<CodexVariant>(), CodexVariantCondition.Melee);

            Assert.False(plan.HasVariant);
            Assert.Equal(AbilityFxPattern.Beam, plan.Pattern);
            Assert.Equal(AbilityEffectKind.Control, plan.EffectKind);
            Assert.Equal(CodexVariantRoute.Inherit, plan.Route);
            Assert.Null(plan.VariantId);
        }

        [Fact]
        public void Resolve_RegisteredTableIsEmpty_StillPrimary()
        {
            AbilityCodexEntry e = Entry();

            CodexVariantPlan plan = VariantResolver.Resolve(e, 1, CodexVariantCondition.None);

            Assert.False(plan.HasVariant);
            Assert.Equal(0, CodexVariants.Count);
            Assert.Equal(AbilityFxPattern.Burst, plan.Pattern);
        }

        [Fact]
        public void Resolve_VariantOverridesPatternAndKind()
        {
            AbilityCodexEntry e = Entry(AbilityFxPattern.Burst, AbilityEffectKind.Damage);
            CodexVariant v = new CodexVariant(
                "sprite_999", "guard", "守势", "",
                CodexVariantRole.Guard, CodexVariantRoute.None, "ember",
                CodexVariantCondition.LowHealth,
                AbilityFxPattern.Field, AbilityEffectKind.Shield);

            CodexVariantPlan plan = VariantResolver.Resolve(
                e, 1, new List<CodexVariant> { v }, CodexVariantCondition.LowHealth);

            Assert.True(plan.HasVariant);
            Assert.Equal("guard", plan.VariantId);
            Assert.Equal(AbilityFxPattern.Field, plan.Pattern);
            Assert.Equal(AbilityEffectKind.Shield, plan.EffectKind);
            Assert.Equal(CodexVariantRoute.None, plan.Route);
            Assert.Equal("ember", plan.FxFamily);
        }

        [Fact]
        public void Resolve_VariantWithoutOverrides_InheritsEntryFields()
        {
            AbilityCodexEntry e = Entry(AbilityFxPattern.Chain, AbilityEffectKind.Debuff);
            CodexVariant v = Variant("move", CodexVariantRoute.Blink);

            CodexVariantPlan plan = VariantResolver.Resolve(
                e, 1, new List<CodexVariant> { v }, CodexVariantCondition.None);

            Assert.True(plan.HasVariant);
            Assert.Equal(AbilityFxPattern.Chain, plan.Pattern);
            Assert.Equal(AbilityEffectKind.Debuff, plan.EffectKind);
            Assert.Equal(CodexVariantRoute.Blink, plan.Route);
        }

        [Fact]
        public void Resolve_TargetTierGate_SkipsBelowStage()
        {
            AbilityCodexEntry e = Entry();
            List<CodexVariant> list = new List<CodexVariant> { Variant("ultimate", pTier: 3) };

            CodexVariantPlan atTwo = VariantResolver.Resolve(e, 2, list, CodexVariantCondition.None);
            CodexVariantPlan atThree = VariantResolver.Resolve(e, 3, list, CodexVariantCondition.None);

            Assert.False(atTwo.HasVariant);
            Assert.True(atThree.HasVariant);
            Assert.Equal("ultimate", atThree.VariantId);
        }

        [Fact]
        public void Resolve_StageIsClampedToOneToThree()
        {
            AbilityCodexEntry e = Entry();
            List<CodexVariant> list = new List<CodexVariant> { Variant("base") };

            Assert.True(VariantResolver.Resolve(e, 0, list, CodexVariantCondition.None).HasVariant);
            Assert.True(VariantResolver.Resolve(e, 9, list, CodexVariantCondition.None).HasVariant);
            Assert.False(VariantResolver.Resolve(e, 0,
                new List<CodexVariant> { Variant("gate", pTier: 2) }, CodexVariantCondition.None).HasVariant);
        }

        [Fact]
        public void Resolve_ConditionMismatch_IsNotSelected()
        {
            AbilityCodexEntry e = Entry();
            List<CodexVariant> list = new List<CodexVariant>
            {
                Variant("melee", pCondition: CodexVariantCondition.Melee),
            };

            Assert.False(VariantResolver.Resolve(e, 1, list, CodexVariantCondition.Ranged).HasVariant);
            Assert.True(VariantResolver.Resolve(e, 1, list, CodexVariantCondition.Melee).HasVariant);
        }

        [Fact]
        public void Resolve_ConditionalBeatsAlwaysAvailable()
        {
            AbilityCodexEntry e = Entry();
            List<CodexVariant> list = new List<CodexVariant>
            {
                Variant("always"),
                Variant("combo", pCondition: CodexVariantCondition.Combo),
            };

            Assert.Equal("always",
                VariantResolver.Resolve(e, 1, list, CodexVariantCondition.Melee).VariantId);
            Assert.Equal("combo",
                VariantResolver.Resolve(e, 1, list, CodexVariantCondition.Combo).VariantId);
        }

        [Fact]
        public void Resolve_NullEntryOrEmptySet_ReturnsDefaultPlan()
        {
            CodexVariantPlan nullEntry = VariantResolver.Resolve(
                null, 1, CodexVariantCondition.None);

            Assert.False(nullEntry.HasVariant);
            Assert.Null(nullEntry.VariantId);
        }
    }
}
#endif
