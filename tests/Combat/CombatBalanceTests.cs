#if UNIT_TESTS
using Code.Combat;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    public class CombatBalanceTests
    {
        [Fact]
        public void Tiers_HasThirteenEntries()
        {
            Assert.Equal(13, CombatBalance.Tiers.Length);
        }

        [Fact]
        public void VisualRadius_ClampsTier()
        {
            Assert.Equal(1.032f, CombatBalance.VisualRadius(1), 4);
            Assert.Equal(CombatBalance.VisualRadius(1), CombatBalance.VisualRadius(0), 4);
            Assert.Equal(1.896f, CombatBalance.VisualRadius(13), 4);
            Assert.Equal(CombatBalance.VisualRadius(13), CombatBalance.VisualRadius(99), 4);
        }

        [Fact]
        public void VisualRadiusHeavy_ClampsTier()
        {
            Assert.Equal(1.14f, CombatBalance.VisualRadiusHeavy(1), 4);
            Assert.Equal(2.28f, CombatBalance.VisualRadiusHeavy(13), 4);
            Assert.Equal(CombatBalance.VisualRadiusHeavy(13), CombatBalance.VisualRadiusHeavy(99), 4);
        }

        [Fact]
        public void Of_ReturnsDerivedRadii()
        {
            var tier1 = CombatBalance.Of(1);
            Assert.Equal(0.85f, tier1.FxScale, 4);
            Assert.Equal(1.9608f, tier1.DamageRadius, 3);
            Assert.Equal(1.3932f, tier1.TerrainRadius, 3);

            var tier13 = CombatBalance.Of(13);
            Assert.Equal(1.35f, tier13.FxScale, 4);
            Assert.Equal(3.6024f, tier13.DamageRadius, 3);
        }

        [Fact]
        public void Of_ClampsOutOfRangeTier()
        {
            var low = CombatBalance.Of(0);
            var high = CombatBalance.Of(99);

            Assert.Equal(CombatBalance.Of(1).FxScale, low.FxScale, 4);
            Assert.Equal(CombatBalance.Of(13).FxScale, high.FxScale, 4);
        }
    }
}
#endif
