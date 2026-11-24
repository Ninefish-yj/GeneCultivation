#if UNIT_TESTS
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>《万物有价》代价账本·纯逻辑核：账户划分、衰减、档位、状态 id。</summary>
    public class AbilityCostLedgerCoreTests
    {
        [Fact]
        public void BucketOf_HealthBloodSoulLifespanTime_AreFlesh()
        {
            Assert.Equal(CostBucket.Flesh, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Health));
            Assert.Equal(CostBucket.Flesh, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Blood));
            Assert.Equal(CostBucket.Flesh, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Soul));
            Assert.Equal(CostBucket.Flesh, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Lifespan));
            Assert.Equal(CostBucket.Flesh, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Time));
        }

        [Fact]
        public void BucketOf_MemoryEmotionSanityFreedomIdentity_AreMind()
        {
            Assert.Equal(CostBucket.Mind, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Memory));
            Assert.Equal(CostBucket.Mind, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Emotion));
            Assert.Equal(CostBucket.Mind, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Sanity));
            Assert.Equal(CostBucket.Mind, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Freedom));
            Assert.Equal(CostBucket.Mind, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Identity));
        }

        [Fact]
        public void BucketOf_SenseBodyHeatEnvironmentFate_AreSense()
        {
            Assert.Equal(CostBucket.Sense, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Sense));
            Assert.Equal(CostBucket.Sense, AbilityCostLedgerCore.BucketOf(AbilityCostKind.BodyHeat));
            Assert.Equal(CostBucket.Sense, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Environment));
            Assert.Equal(CostBucket.Sense, AbilityCostLedgerCore.BucketOf(AbilityCostKind.Fate));
        }

        [Fact]
        public void BucketOf_None_IsNone()
        {
            Assert.Equal(CostBucket.None, AbilityCostLedgerCore.BucketOf(AbilityCostKind.None));
        }

        [Fact]
        public void TierOf_Thresholds()
        {
            Assert.Equal(0, AbilityCostLedgerCore.TierOf(0f));
            Assert.Equal(0, AbilityCostLedgerCore.TierOf(0.49f));
            Assert.Equal(1, AbilityCostLedgerCore.TierOf(0.5f));
            Assert.Equal(1, AbilityCostLedgerCore.TierOf(1.49f));
            Assert.Equal(2, AbilityCostLedgerCore.TierOf(1.5f));
            Assert.Equal(2, AbilityCostLedgerCore.TierOf(2.99f));
            Assert.Equal(3, AbilityCostLedgerCore.TierOf(3.0f));
            Assert.Equal(3, AbilityCostLedgerCore.TierOf(99f));
        }

        [Fact]
        public void Cap_ClampsBothSides()
        {
            Assert.Equal(6f, AbilityCostLedgerCore.Cap(42f), 4);
            Assert.Equal(0f, AbilityCostLedgerCore.Cap(-1f), 4);
            Assert.Equal(2.5f, AbilityCostLedgerCore.Cap(2.5f), 4);
        }

        [Fact]
        public void ApplyDecay_MindNeverDecays()
        {
            Assert.Equal(3f, AbilityCostLedgerCore.ApplyDecay(3f, CostBucket.Mind, 600f), 4);
        }

        [Fact]
        public void ApplyDecay_FleshAndSense_DecayLinearly()
        {
            float flesh = AbilityCostLedgerCore.ApplyDecay(1f, CostBucket.Flesh, 10f);
            Assert.Equal(1f - 0.12f, flesh, 4);
            float sense = AbilityCostLedgerCore.ApplyDecay(1f, CostBucket.Sense, 10f);
            Assert.Equal(1f - 0.16f, sense, 4);
            Assert.True(sense < flesh, "感官账户偿还应快于血肉账户");
        }

        [Fact]
        public void ApplyDecay_FloorsAtZero()
        {
            Assert.Equal(0f, AbilityCostLedgerCore.ApplyDecay(0.1f, CostBucket.Flesh, 1000f), 4);
            // 时间差为 0 时不衰减，欠账原样返回
            Assert.Equal(1f, AbilityCostLedgerCore.ApplyDecay(1f, CostBucket.Flesh, 0f), 4);
        }

        [Theory]
        [InlineData(CostBucket.Flesh, 1, "ds_cost_flesh")]
        [InlineData(CostBucket.Flesh, 2, "ds_cost_flesh_deep")]
        [InlineData(CostBucket.Flesh, 3, "ds_cost_flesh_deep")]
        [InlineData(CostBucket.Mind, 1, "ds_cost_mind")]
        [InlineData(CostBucket.Mind, 3, "ds_cost_mind_deep")]
        [InlineData(CostBucket.Sense, 1, "ds_cost_sense")]
        [InlineData(CostBucket.Sense, 2, "ds_cost_sense_deep")]
        public void StatusIdOf_LightAtTier1_DeepAbove(CostBucket bucket, int tier, string expected)
        {
            Assert.Equal(expected, AbilityCostLedgerCore.StatusIdOf(bucket, tier));
        }

        [Fact]
        public void StatusIdOf_None_IsNull()
        {
            Assert.Null(AbilityCostLedgerCore.StatusIdOf(CostBucket.None, 2));
        }
    }
}
#endif
