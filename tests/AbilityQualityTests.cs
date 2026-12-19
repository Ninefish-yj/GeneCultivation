using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    public class AbilityQualityTests
    {
        private static AbilityCodexEntry Make(string id, int tier, string potential = null, string chain = null)
        {
            return new AbilityCodexEntry(id, id, id, AbilitySeries.Element, tier,
                AbilityCostKind.None, 0f, AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "a", "b", 0xFF0000, 1f, 1f, 1f, "", 0f, false,
                "", "", "", "", "", null, potential, chain);
        }

        [Fact]
        public void GradeOfTier_MapsTenTiers()
        {
            string[] expected = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律" };
            for (int t = 1; t <= 10; t++) Assert.Equal(expected[t - 1], AbilityQuality.GradeOfTier(t));
            Assert.Equal("—", AbilityQuality.GradeOfTier(0));
            Assert.Equal("—", AbilityQuality.GradeOfTier(11));
            Assert.Equal(9, AbilityQuality.GradeIndexOf("SSS"));
            Assert.Equal(10, AbilityQuality.GradeIndexOf("九律"));
            Assert.Equal(10, AbilityQuality.GradeIndexOf("10"));
            Assert.Equal("proto_tier_9", AbilityQuality.LocalizationKey("SSS"));
            Assert.Equal("proto_quality_10", AbilityQuality.LocalizationKey("九律"));
            Assert.Equal("九律", AbilityQuality.QualityName("九律"));
            Assert.Equal("SSS级", AbilityQuality.QualityName("SSS"));
        }

        [Fact]
        public void FireNineLaws_AreNineIndependentChains_AllNinefoldGrade()
        {
            var laws = new List<AbilityCodexEntry>();
            for (int i = 1; i <= 9; i++)
            {
                string chain = "fire_law_" + i.ToString("00");
                var list = AbilityCodexDb.ByChain(chain);
                Assert.Equal(1, list.Count);
                var e = list[0];
                Assert.Equal("sprite_" + i.ToString("000"), e.Id);
                Assert.Equal(i, e.Tier);
                laws.Add(e);
                // 各自独立：无后继、无前驱、链顶=自身阶位、不会互相进化
                Assert.Null(AbilityQuality.NextInChain(e, AbilityCodexDb.BySeries(AbilitySeries.Element)));
                Assert.Null(AbilityQuality.NextInChain(e, AbilityCodexDb.ByChain(chain)));
                Assert.Equal(e.Tier, AbilityQuality.CeilingTier(e, AbilityCodexDb.BySeries(AbilitySeries.Element)));
                Assert.Equal(0, AbilityQuality.RemainingSteps(e, list));
                // 品质显式覆写为九律（最高档）
                Assert.Equal("九律", AbilityQuality.GradeOf(e, list));
                Assert.Equal("九律", AbilityQuality.GradeOf(e, AbilityCodexDb.BySeries(AbilitySeries.Element)));
                Assert.Equal("九律", AbilityQuality.ChainDisplayName(e.ChainId));
                Assert.Equal("品质：九律", AbilityQuality.QualityLabel(e, list));
                Assert.DoesNotContain("品级", AbilityQuality.QualityLabel(e, list));
            }
            Assert.Equal(9, laws.Count);
        }

        [Fact]
        public void EightChainChains_HaveExpectedCeilingAndGrade()
        {
            string[] chains = { "fire_ash", "fire_lampwick", "fire_flint", "fire_molten", "fire_hell", "fire_blaze", "fire_pyre", "fire_crucible" };
            int[] ceils = { 1, 2, 3, 4, 5, 6, 7, 8 };
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS" };
            for (int c = 0; c < chains.Length; c++)
            {
                var list = AbilityCodexDb.ByChain(chains[c]);
                Assert.Equal(ceils[c], list.Count);
                for (int i = 0; i < list.Count; i++)
                {
                    Assert.Equal(i + 1, list[i].Tier);
                    Assert.Equal(ceils[c], AbilityQuality.CeilingTier(list[i], list));
                    Assert.Equal(grades[c], AbilityQuality.GradeOf(list[i], list));
                    Assert.Equal(ceils[c] - list[i].Tier, AbilityQuality.RemainingSteps(list[i], list));
                    Assert.Equal("品质：" + grades[c], AbilityQuality.QualityLabel(list[i], list));
                    // 用整系列表算仍按链过滤，不串链
                    var all = AbilityCodexDb.BySeries(AbilitySeries.Element);
                    Assert.Equal(ceils[c], AbilityQuality.CeilingTier(list[i], all));
                    Assert.Equal(grades[c], AbilityQuality.GradeOf(list[i], all));
                }
                // 链内下一阶正确，链顶无后继
                var allEntries = AbilityCodexDb.BySeries(AbilitySeries.Element);
                for (int i = 0; i < list.Count - 1; i++)
                {
                    var n = AbilityQuality.NextInChain(list[i], allEntries);
                    Assert.NotNull(n); Assert.Equal(list[i + 1].Id, n.Id); Assert.Equal(chains[c], n.ChainId);
                }
                Assert.Null(AbilityQuality.NextInChain(list[list.Count - 1], allEntries));
            }
        }

        [Fact]
        public void FireSeries_DistributionIsStrictPyramid()
        {
            var counts = new Dictionary<string, int>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string g = AbilityQuality.GradeOf(e, AbilityCodexDb.ByChain(e.ChainKey));
                counts[g] = (counts.TryGetValue(g, out int n) ? n : 0) + 1;
            }
            string[] order = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律" };
            int[] expect = { 1, 2, 3, 4, 5, 6, 7, 8, 0, 9 };
            for (int i = 0; i < order.Length; i++)
            {
                int actual = counts.TryGetValue(order[i], out int c) ? c : 0;
                Assert.Equal(expect[i], actual);
            }
            Assert.Equal(45, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
        }

        [Fact]
        public void CeilingTier_BrokenChainStopsAtLastReachable()
        {
            var a = Make("a1", 1, null, "c1"); var b = Make("a2", 2, null, "c1"); var d = Make("a4", 4, null, "c1");
            var series = new List<AbilityCodexEntry> { a, b, d };
            Assert.Equal(2, AbilityQuality.CeilingTier(a, series));
            Assert.Equal("E", AbilityQuality.GradeOf(a, series));
            Assert.Equal(4, AbilityQuality.CeilingTier(d, series));
            Assert.Equal("C", AbilityQuality.GradeOf(d, series));
            Assert.Equal(0, AbilityQuality.RemainingSteps(d, series));
        }

        [Fact]
        public void CeilingTier_SingleEntryIsOwnTier()
        {
            var a = Make("solo", 3, null, "solo_chain");
            Assert.Equal(3, AbilityQuality.CeilingTier(a, new List<AbilityCodexEntry> { a }));
            Assert.Equal("D", AbilityQuality.GradeOf(a, new List<AbilityCodexEntry> { a }));
            Assert.True(AbilityQuality.IsPotentialRealized(a, new List<AbilityCodexEntry> { a }));
        }

        [Fact]
        public void CeilingTier_CycleIsGuarded()
        {
            var a = Make("loop", 1, null, "cyc");
            var dup = Make("loop", 2, null, "cyc");
            var series = new List<AbilityCodexEntry> { a, dup };
            Assert.Equal(1, AbilityQuality.CeilingTier(a, series));
            Assert.Equal(2, AbilityQuality.CeilingTier(dup, series));
            Assert.Equal("F", AbilityQuality.GradeOf(a, series));
        }

        [Fact]
        public void PotentialOverride_BeatsDerivedCeiling()
        {
            var a = Make("o1", 1, null, "oc"); var b = Make("o2", 2, null, "oc");
            var series = new List<AbilityCodexEntry> { a, b };
            var capped = Make("o3", 3, "A", "oc");
            Assert.Equal("A", AbilityQuality.GradeOf(capped, series));
            Assert.Equal(1.20f, AbilityQuality.GrowthFactor(capped, series), 3);
            var top = Make("o4", 1, "九律", "single");
            Assert.Equal("九律", AbilityQuality.GradeOf(top, new List<AbilityCodexEntry> { top }));
            Assert.Equal("九律", AbilityQuality.GradeOf(Make("o5", 1, "10", "single"), new List<AbilityCodexEntry>()));
        }

        [Fact]
        public void RarityWeight_IsReverseByGrade_NinefoldRarest()
        {
            float prev = float.MaxValue;
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律" };
            for (int i = 0; i < grades.Length; i++)
            {
                float w = AbilityQuality.RarityWeightForGrade(grades[i]);
                Assert.True(w < prev, grades[i] + " weight should be lower than previous");
                prev = w;
            }
            Assert.Equal(1f, AbilityQuality.RarityWeightForGrade("F"));
            Assert.Equal(0.005f, AbilityQuality.RarityWeightForGrade("SSS"), 3);
            Assert.Equal(0.003f, AbilityQuality.RarityWeightForGrade("九律"), 3);
            var laws = AbilityCodexDb.ByChain("fire_law_01");
            var wick = AbilityCodexDb.ByChain("fire_lampwick");
            Assert.Equal(0.003f, AbilityQuality.RarityWeight(laws[0], laws), 3);
            Assert.Equal(0.5f, AbilityQuality.RarityWeight(wick[0], wick), 3);
            Assert.True(AbilityQuality.RarityWeight(wick[0], wick) > AbilityQuality.RarityWeight(laws[0], laws) * 100f);
        }

        [Fact]
        public void GrowthAndEvolutionBonus_RiseWithGrade()
        {
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律" };
            float prevG = 0f, prevM = 0f;
            for (int i = 0; i < grades.Length; i++)
            {
                float g = AbilityQuality.GrowthFactorForGrade(grades[i]);
                float m = AbilityQuality.EvolutionChanceMul(Make("x", 1, grades[i], "s" + i), new List<AbilityCodexEntry>());
                Assert.True(g > prevG); Assert.True(m > prevM);
                prevG = g; prevM = m;
            }
            Assert.True(AbilityQuality.GateDiscountFactor("九律") <= AbilityQuality.GateDiscountFactor("SSS"));
            Assert.True(AbilityQuality.GateDiscountFactor("九律") >= 0.5f);
        }

        [Fact]
        public void LegacyEntries_WithoutChainFallbackToLegacySeriesKey()
        {
            var a = Make("old_a", 1);
            Assert.Equal("legacy_Element", a.ChainId);
            var b = Make("old_b", 2);
            var list = new List<AbilityCodexEntry> { a, b };
            Assert.Equal(2, AbilityQuality.CeilingTier(a, list));
            Assert.Equal("E", AbilityQuality.GradeOf(a, list));
            Assert.Equal(b, AbilityQuality.NextInChain(a, list));
            var c = Make("new_c", 1, null, "fire_ash");
            Assert.Null(AbilityQuality.NextInChain(c, list));
            Assert.Equal("九律", AbilityQuality.ChainDisplayName("fire_law_09"));
            Assert.Equal("炽焰", AbilityQuality.ChainDisplayName("fire_blaze"));
            Assert.Equal("焚轮", AbilityQuality.ChainDisplayName("fire_pyre"));
            Assert.Equal("天炉", AbilityQuality.ChainDisplayName("fire_crucible"));
            Assert.Equal("Element系·通用", AbilityQuality.ChainDisplayName("legacy_Element"));
            Assert.Equal("whatever", AbilityQuality.ChainDisplayName("whatever"));
        }
    }
}
