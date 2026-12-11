#if UNIT_TESTS
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 领域视觉规格按境界区间选段（<see cref="DomainBandStage.Of"/>）：
    /// 分界复用 UltimateMechanic.BandOf（6/9/11/13）。六阶以下不构成领域，返回 0（无规格段）；
    /// 档1 6–8→段1，档2 9–10→段2，档3 11–12→段3，档4 13 超神→段3 封顶。
    /// </summary>
    public class DomainBandStageTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(5)]
        public void BelowDomainTier_NoDomain_ReturnsZero(int tier)
        {
            Assert.Equal(0, DomainBandStage.Of(tier));
        }

        [Theory]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(8)]
        public void Band1_EarlyDomain_FallsToStage1(int tier)
        {
            Assert.Equal(1, DomainBandStage.Of(tier));
        }

        [Theory]
        [InlineData(9)]
        [InlineData(10)]
        public void Band2_Advanced_FallsToStage2(int tier)
        {
            Assert.Equal(2, DomainBandStage.Of(tier));
        }

        [Theory]
        [InlineData(11)]
        [InlineData(12)]
        [InlineData(13)]
        public void Band3AndAbove_GodhoodOrOvergod_Stage3Capped(int tier)
        {
            Assert.Equal(3, DomainBandStage.Of(tier));
        }
    }
}
#endif
