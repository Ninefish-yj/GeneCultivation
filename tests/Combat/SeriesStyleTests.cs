#if UNIT_TESTS
using Code.Combat.Fx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>系别风格档·纯逻辑核：十二系齐全、缺系回退、变体族覆盖优先级。</summary>
    public class SeriesStyleTests
    {
        [Fact]
        public void Of_AllTwelveSeries_ReturnNonNullSlot()
        {
            foreach (AbilitySeries s in new[]
            {
                AbilitySeries.Element, AbilitySeries.Beast, AbilitySeries.Body,
                AbilitySeries.Perception, AbilitySeries.Mind, AbilitySeries.Space,
                AbilitySeries.Time, AbilitySeries.Life, AbilitySeries.Death,
                AbilitySeries.Fate, AbilitySeries.Machine, AbilitySeries.Concept,
            })
            {
                Assert.NotNull(SeriesStyles.Of(s));
            }
        }

        [Fact]
        public void Of_UnknownSeriesValue_ReturnsDefault()
        {
            Assert.Same(SeriesStyles.Default, SeriesStyles.Of((AbilitySeries)99));
        }

        [Fact]
        public void Default_KeepsColorNeutral()
        {
            Assert.Equal(0f, SeriesStyles.Default.HueShift, 4);
            Assert.Equal(1f, SeriesStyles.Default.Saturation, 4);
            Assert.Equal(FxAuraKind.None, SeriesStyles.Default.Aura);
        }

        [Fact]
        public void SpaceAndDeath_UseExistingAmbientPieces()
        {
            Assert.Equal(FxAuraKind.VoidWarp, SeriesStyles.Of(AbilitySeries.Space).Aura);
            Assert.Equal(FxAuraKind.SoulWisp, SeriesStyles.Of(AbilitySeries.Death).Aura);
        }

        [Fact]
        public void Resolve_NoVariantFamily_FallsBackToSeriesSlot()
        {
            SeriesStyleResolved r = SeriesStyleResolver.Resolve(AbilitySeries.Space, (string)null);

            Assert.False(r.HasVariantFamily);
            Assert.Null(r.VariantFamily);
            Assert.Equal(FxAuraKind.VoidWarp, r.Slot.Aura);
            Assert.Equal(ResidueKind.SigilEcho, r.Slot.Residue);
        }

        [Fact]
        public void Resolve_VariantFamily_MarksOverrideButKeepsSeriesBase()
        {
            SeriesStyleResolved r = SeriesStyleResolver.Resolve(AbilitySeries.Element, "ember");

            Assert.True(r.HasVariantFamily);
            Assert.Equal("ember", r.VariantFamily);
            Assert.Equal(ResidueKind.ScorchedEarth, r.Slot.Residue);
        }

        [Fact]
        public void Resolve_ByPlan_NoVariantHasNoOverride()
        {
            CodexVariantPlan plan = default(CodexVariantPlan);
            plan.HasVariant = false;

            SeriesStyleResolved r = SeriesStyleResolver.Resolve(AbilitySeries.Time, plan);

            Assert.False(r.HasVariantFamily);
            Assert.Equal(ResidueKind.SigilEcho, r.Slot.Residue);
        }

        [Fact]
        public void Resolve_ByPlan_WithVariantExposesFamily()
        {
            CodexVariantPlan plan = default(CodexVariantPlan);
            plan.HasVariant = true;
            plan.FxFamily = "thread";

            SeriesStyleResolved r = SeriesStyleResolver.Resolve(AbilitySeries.Fate, plan);

            Assert.True(r.HasVariantFamily);
            Assert.Equal("thread", r.VariantFamily);
        }
    }
}
#endif
