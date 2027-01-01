#if UNIT_TESTS
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionAnimalRulesTests
    {
        [Fact]
        public void OnlyPairedLiveBearersAreEligible()
        {
            var traits = new List<string> { "reproduction_strategy_viviparity" };
            Assert.False(DimensionAnimalRules.PairedBirth(traits));
            traits.Add("reproduction_sexual");
            Assert.True(DimensionAnimalRules.PairedBirth(traits));
            traits.Add("reproduction_strategy_oviparity");
            Assert.False(DimensionAnimalRules.PairedBirth(traits));
        }

        [Fact]
        public void MaturityAndCooldownUseOnlyMapTime()
        {
            int adult = DimensionAnimalRules.Maturity(20);
            Assert.Equal(6, adult);
            bool Ready(double time, int age, double latest) =>
                DimensionAnimalRules.CanBreed(time, 10, age, 20, 5, 1, latest, 3, false);
            Assert.False(Ready(369, 0, 0));
            Assert.True(Ready(370, 0, 0));
            Assert.False(Ready(100, adult, 90));
            Assert.True(Ready(105, adult, 90));
            Assert.False(Ready(5, adult, 0));
        }

        [Fact]
        public void SurvivingChildrenAndAgingReduceRemainingOffspring()
        {
            bool Ready(int age, int children, bool immortal = false) =>
                DimensionAnimalRules.CanBreed(100, 100, age, 20, 5, children, double.NegativeInfinity, 3, immortal);
            Assert.True(Ready(6, 4));
            Assert.False(Ready(6, 5));
            Assert.False(Ready(15, 1));
            Assert.True(Ready(15, 1, true));
        }

        [Fact]
        public void MissingParentsAreNotSharedAncestors()
        {
            Assert.False(DimensionAnimalRules.Related(1, -1, -1, 2, -1, -1));
            Assert.True(DimensionAnimalRules.Related(1, -1, -1, 2, 1, 3));
            Assert.True(DimensionAnimalRules.Related(2, 1, 3, 1, -1, -1));
            Assert.True(DimensionAnimalRules.Related(1, 4, 3, 2, 3, 5));
        }

        [Fact]
        public void PairingAndBirthStayOnOrthogonalNeighborTiles()
        {
            Assert.Equal(new[] { 1, 4 }, DimensionAnimalRules.Neighbors(0, 0, 4, 3));
            Assert.Equal(new[] { 2, 7 }, DimensionAnimalRules.Neighbors(3, 0, 4, 3));
            Assert.Equal(new[] { 4, 6, 1, 9 }, DimensionAnimalRules.Neighbors(1, 1, 4, 3));
            Assert.Equal(new[] { 10, 7 }, DimensionAnimalRules.Neighbors(3, 2, 4, 3));
        }
    }
}
#endif
