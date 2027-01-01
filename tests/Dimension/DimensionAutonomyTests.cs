#if UNIT_TESTS
using Newtonsoft.Json;
using Code.Dimension;
using Xunit;
using Step = Code.Dimension.DimensionAutonomy.Development;

namespace GeneCultivation.Tests
{
    public class DimensionAutonomyTests
    {
        private static T Reload<T>(T value) =>
            JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(value));

        private static int Charges(UnitDimensionSpace s, float energy = 10000000, int tier = 11,
            int income = 60, float upkeep = 50, float threshold = 1500000000) =>
            DimensionAutonomy.ChargeCount(s, tier, energy, threshold, income, upkeep, 100);

        [Fact]
        public void FirstYearIncludesZeroAndReloadDoesNotBillTwice()
        {
            var world = JsonConvert.DeserializeObject<WorldDimensionMeta>("{}");
            Assert.True(DimensionAutonomy.BeginYear(world, 0));
            Assert.False(DimensionAutonomy.BeginYear(world, 0));
            world = Reload(world);
            Assert.False(DimensionAutonomy.BeginYear(world, 0));
            Assert.True(DimensionAutonomy.BeginYear(world, 1));
        }

        [Fact]
        public void NewAndLegacySpacesSaveBeforeTheyCanPromoteThenStop()
        {
            var space = JsonConvert.DeserializeObject<UnitDimensionSpace>("{}");
            Assert.Equal(10, Charges(space));
            space.Energy = 10091;
            Assert.Equal(1, Charges(space));
            space.Energy = 10190;
            Assert.Equal(0, Charges(space));
            Assert.Equal(Step.None, DimensionAutonomy.Develop(space, 11, 1, 60, 100));
        }

        [Fact]
        public void CanPayLargeDeficitBeforeInstabilityButNeverWasteAnInsufficientBudget()
        {
            var s = new UnitDimensionSpace { Level = 10, BaseBonus = 3, Stable = false };
            float upkeep = DimensionRealmRules.AnnualUpkeep(10, 3, s.StageEnum);
            int count = Charges(s, 20000000, upkeep: upkeep);
            Assert.Equal(15, count);
            Assert.True(DimensionRealmRules.IsStableAfterSettle(count * DimensionRealmRules.ChargeYield, 60, upkeep, 1));
            Assert.Equal(0, Charges(s, 14000000, upkeep: upkeep));
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 13, 1, 60, 100));
        }

        [Fact]
        public void KeepsBreakthroughThresholdAndRespectsOnePercentBudget()
        {
            var s = new UnitDimensionSpace();
            Assert.Equal(0, Charges(s, 99999));
            Assert.Equal(1, Charges(s, 100000));
            Assert.Equal(0, Charges(s, 1500000000));
            Assert.Equal(2, Charges(s, 1500002048));
            Assert.Equal(10, Charges(s, 5000000000, tier: 13, threshold: 5000000000));
        }

        [Fact]
        public void ManualModeRuinAndMissingOwnerDoNotSpend()
        {
            var s = Reload(new UnitDimensionSpace { ManualManagement = true, LastAutoChargeCount = 4 });
            Assert.Equal(4, s.LastAutoChargeCount);
            Assert.Equal(0, Charges(s));
            s.Energy = 50000;
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 13, 1, 60, 100));
            s.ManualManagement = false;
            s.Energy = 0;
            Assert.Equal(0, Charges(s, tier: 0));
            s.HeirlessYears = 2;
            Assert.Equal(0, Charges(s));
        }

        [Fact]
        public void AutomatedPromotionReservesCostsOnceAndUsesTheExistingRitualAfterReload()
        {
            var s = new UnitDimensionSpace { Energy = 10199 };
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 12, 5, 60, 100));
            s.Energy++;
            Assert.Equal(Step.Prepared, DimensionAutonomy.Develop(s, 12, 5, 60, 100));
            Assert.Equal(10000, s.PromotionLockedEnergy);
            Assert.Equal(200f, s.Energy);
            Assert.Equal(0, Charges(s, tier: 12));
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 12, 5, 60, 100));
            s = Reload(s);
            s.ManualManagement = true;
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 12, 6, 60, 100));
            s.ManualManagement = false;
            Assert.Equal(Step.Ritual, DimensionAutonomy.Develop(s, 12, 6, 60, 100));
            Assert.True(DimensionPromotionRules.PerformRitual(s, 12, 6, 0, out bool ok));
            Assert.True(ok);
            Assert.False(s.AutoPromotionPrepared);
            Assert.Equal(DimensionSpaceStage.Projection, s.StageEnum);
        }

        [Fact]
        public void PlayerPreparationIsNeverConsumedEvenAfterCancellingAnAutomaticOne()
        {
            var s = new UnitDimensionSpace { Energy = 50000 };
            Assert.Equal(Step.Prepared, DimensionAutonomy.Develop(s, 13, 2, 60, 100));
            Assert.True(DimensionPromotionRules.CancelPrepare(s));
            Assert.False(s.AutoPromotionPrepared);
            Assert.True(DimensionPromotionRules.BeginPrepare(s, 13, 3, out int cost));
            s = Reload(s);
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 13, 4, 60, 100));
            Assert.Equal(cost, s.PromotionLockedEnergy);
        }

        [Fact]
        public void FailureAndCooldownBlockCompetingUpgrades()
        {
            var s = new UnitDimensionSpace { StageEnum = DimensionSpaceStage.Projection, Energy = 50000 };
            Assert.Equal(Step.Prepared, DimensionAutonomy.Develop(s, 13, 2, 260, 100));
            Assert.Equal(20000, s.PromotionLockedEnergy);
            Assert.True(DimensionPromotionRules.PerformRitual(s, 13, 3, 1, out bool ok));
            Assert.False(ok);
            Assert.False(s.Stable);
            Assert.False(s.AutoPromotionPrepared);
            s.Stable = true;
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 13, 3, 260, 100));
            Assert.Equal(Step.Prepared, DimensionAutonomy.Develop(s, 13, 4, 260, 100));
        }

        [Fact]
        public void NextLevelMustCoverNewUpkeepIncludingVeilAndReserve()
        {
            var s = new UnitDimensionSpace { StageEnum = DimensionSpaceStage.Solidified, Energy = 10600 };
            Assert.Equal(Step.Upgrade, DimensionAutonomy.Develop(s, 13, 1, 510, 100));
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 13, 1, 510, 0));
            s.Energy = 50000;
            s.Level = 3;
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 13, 1, 510, 100));
            Assert.Equal(Step.Upgrade, DimensionAutonomy.Develop(s, 13, 1, 610, 100));
            Assert.Equal(Step.None, DimensionAutonomy.Develop(s, 13, 1, 610, 0));
        }

        [Theory]
        [InlineData(1000f)]
        [InlineData(450000000f)]
        [InlineData(5000000000f)]
        [InlineData(50000000000f)]
        public void ChargeDebitsExactlyIncludingCreditAtLargeBalances(float start)
        {
            float credit = 0;
            float energy = start;
            for (int i = 1; i <= (start == 1000 ? 1 : 200); i++)
            {
                energy = DimensionAutonomy.Pay(energy, ref credit, 1, 1);
                Assert.True(credit >= 0);
                Assert.Equal((double)start - 1000 * i, (double)energy + credit);
            }
        }
    }
}
#endif
