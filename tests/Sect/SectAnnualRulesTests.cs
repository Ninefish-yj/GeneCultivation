#if UNIT_TESTS
using System.Collections.Generic;
using Code.Sect;
using Xunit;

namespace GeneCultivation.Tests.Sect
{
    public class SectAnnualRulesTests
    {
        [Theory]
        [InlineData(0, 10)]
        [InlineData(9, 1)]
        [InlineData(10, 0)]
        [InlineData(14, 0)]
        public void FoundingLimitNeverBlocksTheNextAnnualTick(int count, int slots)
        {
            Assert.Equal(slots, SectAnnualRules.AutoFoundSlots(count));
            Assert.True(SectAnnualRules.IsNewYear(12, 11));
            Assert.False(SectAnnualRules.IsNewYear(12, 12));
            Assert.True(SectAnnualRules.IsNewYear(1, 0));
        }

        [Fact]
        public void ReciprocalCooperationCountsOncePerYearOnBothSides()
        {
            var a = new SectRelationEntry();
            var b = new SectRelationEntry();
            foreach (var entry in new[] { a, b })
            {
                SectAnnualRules.RecordCooperation(entry, 7);
                SectAnnualRules.RecordCooperation(entry, 7);
                Assert.Equal(1, entry.CooperationYears);
                SectAnnualRules.RecordCooperation(entry, 8);
                Assert.Equal(2, entry.CooperationYears);
            }
        }

        [Fact]
        public void LegacyActionsMigrateOnceWithoutScalingDurationsOrCooperation()
        {
            var old = new SectOrgState
            {
                SchemaVersion = 1, Route = (int)SectRoute.MutualAid,
                LastActionYear = 12, ResearchData = 6, Reputation = 23,
                Relations = new List<SectRelationEntry> { new SectRelationEntry { OtherId = "A", CooperationYears = 3 } },
                RecentActions = new List<SectActionRecord>
                {
                    new SectActionRecord { Year = 0, DurationYears = 1 },
                    new SectActionRecord { Year = 12, DurationYears = 2 }
                }
            };
            var snapshot = new SectLegacySnapshot();
            var migrated = SectOrgMigration.Migrate(snapshot, old, SectRoute.Analysis);
            Assert.Same(migrated, SectOrgMigration.Migrate(snapshot, migrated, SectRoute.Analysis));
            Assert.Equal(74, migrated.LastActionYear);
            Assert.Equal(1, migrated.RecentActions[0].Year);
            Assert.Equal(74, migrated.RecentActions[1].Year);
            Assert.Equal(2, migrated.RecentActions[1].DurationYears);
            Assert.Equal(3, Assert.Single(migrated.Relations).CooperationYears);
            Assert.Equal((int)SectRoute.MutualAid, migrated.Route);
            Assert.Equal(6f, migrated.ResearchData);
            Assert.Equal(23f, migrated.Reputation);
        }

        [Fact]
        public void EmptyHistoryRetainsUnsetLastActionYear()
        {
            var old = new SectOrgState { SchemaVersion = 1 };
            var migrated = SectOrgMigration.Migrate(new SectLegacySnapshot(), old, SectRoute.Analysis);
            Assert.Equal(0, migrated.LastActionYear);
        }
    }
}
#endif
