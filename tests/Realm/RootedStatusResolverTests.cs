#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 束缚状态按系别派生 id 的纯逻辑：通用 ds_rooted 派生为 ds_rooted_&lt;系别&gt;，
    /// 非束缚状态原样返回；前缀识别与反解系别必须闭环。
    /// </summary>
    public class RootedStatusResolverTests
    {
        [Theory]
        [InlineData(AbilitySeries.Life, "ds_rooted_life")]
        [InlineData(AbilitySeries.Beast, "ds_rooted_beast")]
        [InlineData(AbilitySeries.Body, "ds_rooted_body")]
        [InlineData(AbilitySeries.Concept, "ds_rooted_concept")]
        public void Derive_BindsSeriesSuffix(AbilitySeries series, string expected)
        {
            Assert.Equal(expected, RootedStatusResolver.Derive(series, "ds_rooted"));
        }

        [Fact]
        public void Derive_LeavesNonRootedUntouched()
        {
            Assert.Equal("stunned", RootedStatusResolver.Derive(AbilitySeries.Life, "stunned"));
            Assert.Null(RootedStatusResolver.Derive(AbilitySeries.Life, null));
        }

        [Fact]
        public void IsRooted_MatchesGenericAndDerivedOnly()
        {
            Assert.True(RootedStatusResolver.IsRooted("ds_rooted"));
            Assert.True(RootedStatusResolver.IsRooted("ds_rooted_life"));
            Assert.False(RootedStatusResolver.IsRooted("stunned"));
            Assert.False(RootedStatusResolver.IsRooted(null));
            Assert.False(RootedStatusResolver.IsRooted("ds_cost_flesh"));
        }

        [Fact]
        public void RoundTrip_ParseSeriesMatchesSuffix()
        {
            foreach (AbilitySeries s in Enum.GetValues(typeof(AbilitySeries)))
            {
                string id = RootedStatusResolver.Derive(s, "ds_rooted");
                Assert.True(RootedStatusResolver.TryParseSeries(id, out AbilitySeries parsed));
                Assert.Equal(s, parsed);
            }
        }

        [Fact]
        public void GenericRooted_HasNoSeries()
        {
            Assert.False(RootedStatusResolver.TryParseSeries("ds_rooted", out _));
        }

        [Fact]
        public void DerivedIds_AreDistinctAcrossSeries()
        {
            var set = new HashSet<string>();
            foreach (AbilitySeries s in Enum.GetValues(typeof(AbilitySeries)))
            {
                Assert.True(set.Add(RootedStatusResolver.Derive(s, "ds_rooted")));
            }
            Assert.Equal(Enum.GetValues(typeof(AbilitySeries)).Length, set.Count);
        }
    }
}
#endif
