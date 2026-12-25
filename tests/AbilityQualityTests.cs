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
        public void GradeOfTier_MapsElevenTiers()
        {
            string[] expected = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
            for (int t = 1; t <= 11; t++) Assert.Equal(expected[t - 1], AbilityQuality.GradeOfTier(t));
            Assert.Equal("—", AbilityQuality.GradeOfTier(0));
            Assert.Equal("—", AbilityQuality.GradeOfTier(12));
            Assert.Equal(9, AbilityQuality.GradeIndexOf("SSS"));
            Assert.Equal(10, AbilityQuality.GradeIndexOf("九律"));
            Assert.Equal(11, AbilityQuality.GradeIndexOf("主宰"));
            Assert.Equal("proto_tier_9", AbilityQuality.LocalizationKey("SSS"));
            Assert.Equal("proto_quality_10", AbilityQuality.LocalizationKey("九律"));
            Assert.Equal("proto_quality_11", AbilityQuality.LocalizationKey("主宰"));
            Assert.Equal("九律", AbilityQuality.QualityName("九律"));
            Assert.Equal("主宰", AbilityQuality.QualityName("主宰"));
        }

        [Fact]
        public void FireNineLaws_AreNineIndependentChains_AllNinefoldGrade()
        {
            var all = AbilityCodexDb.BySeries(AbilitySeries.Element);
            for (int i = 1; i <= 9; i++)
            {
                string chain = "fire_law_" + i.ToString("00");
                var list = AbilityCodexDb.ByChain(chain);
                Assert.Single(list);
                var e = list[0];
                Assert.Equal("sprite_" + i.ToString("000"), e.Id);
                Assert.Equal(i, e.Tier);
                Assert.Equal("九律", e.Potential);
                Assert.Null(AbilityQuality.NextInChain(e, all));
                Assert.Null(AbilityQuality.NextInChain(e, list));
                Assert.Equal(e.Tier, AbilityQuality.CeilingTier(e, all));
                Assert.Equal("九律", AbilityQuality.GradeOf(e, list));
                Assert.Equal("九律", AbilityQuality.GradeOf(e, all));
                Assert.Equal("九律", AbilityQuality.ChainDisplayName(e.ChainId));
                Assert.Equal("品质：九律", AbilityQuality.QualityLabel(e, list));
                Assert.DoesNotContain("品级", AbilityQuality.QualityLabel(e, list));
            }
        }

        [Fact]
        public void AllChains_GradeDerivedFromCeiling_AndCeilingIsMaxTier()
        {
            var all = AbilityCodexDb.BySeries(AbilitySeries.Element);
            var seenChains = new HashSet<string>();
            foreach (var e in all)
            {
                if (e.ChainId.StartsWith("fire_law_") || e.ChainId.StartsWith("water_law_")) continue;
                if (AbilityHierarchy.IsLordEntry(e)) continue; // 主超能（火主）品质按单位随机覆写，不走链顶派生
                if (!seenChains.Add(e.ChainId)) continue;
                var list = AbilityCodexDb.ByChain(e.ChainId);
                int maxTier = 0;
                foreach (var x in list) if (x.Tier > maxTier) maxTier = x.Tier;
                string expectedGrade = AbilityQuality.GradeOfTier(maxTier);
                foreach (var x in list)
                {
                    Assert.Equal(maxTier, AbilityQuality.CeilingTier(x, list));
                    Assert.Equal(maxTier, AbilityQuality.CeilingTier(x, all));
                    Assert.Equal(expectedGrade, AbilityQuality.GradeOf(x, list));
                    Assert.Equal(expectedGrade, AbilityQuality.GradeOf(x, all));
                    Assert.Equal(maxTier - x.Tier, AbilityQuality.RemainingSteps(x, list));
                }
                // 链内下一阶连续，链顶无后继；不串到其他链
                for (int i = 0; i < list.Count - 1; i++)
                {
                    var n = AbilityQuality.NextInChain(list[i], all);
                    Assert.NotNull(n);
                    Assert.Equal(list[i].ChainId, n.ChainId);
                    Assert.Equal(list[i].Tier + 1, n.Tier);
                }
                Assert.Null(AbilityQuality.NextInChain(list[list.Count - 1], all));
            }
        }

        [Fact]
        public void NonOneStartChains_HaveExpectedGrade()
        {
            Assert.Equal("E", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("e_e_residual")[0], AbilityCodexDb.ByChain("e_e_residual")));
            Assert.Equal("D", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("d_remnant")[0], AbilityCodexDb.ByChain("d_remnant")));
            Assert.Equal("C", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("c_skin")[0], AbilityCodexDb.ByChain("c_skin")));
            Assert.Equal("B", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("b_roar")[0], AbilityCodexDb.ByChain("b_roar")));
            Assert.Equal("B", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("b_sun")[0], AbilityCodexDb.ByChain("b_sun")));
            Assert.Equal("A", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("a_zenith")[0], AbilityCodexDb.ByChain("a_zenith")));
            Assert.Equal("S", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("s_dragon")[0], AbilityCodexDb.ByChain("s_dragon")));
            Assert.Equal("SS", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("ss_kalpa")[0], AbilityCodexDb.ByChain("ss_kalpa")));
            Assert.Equal("SSS", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("sss_lone")[0], AbilityCodexDb.ByChain("sss_lone")));
            Assert.Equal("SSS", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("sss_prime")[0], AbilityCodexDb.ByChain("sss_prime")));
            Assert.Equal("品质：S", AbilityQuality.QualityLabel(AbilityCodexDb.ByChain("s_dragon")[0], AbilityCodexDb.ByChain("s_dragon")));
        }

        [Fact]
        public void FireSeries_DistributionIsStrictPyramid_18To9_AndWaterLawsAreNinefold()
        {
            var counts = new Dictionary<string, int>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                if (AbilityCodexBranches.BranchIdOf(e) == "water") continue; // 水系九律样板另计（9 条皆九律）
                string g = AbilityQuality.GradeOf(e, AbilityCodexDb.ByChain(e.ChainKey));
                counts[g] = (counts.TryGetValue(g, out int n) ? n : 0) + 1;
            }
            string[] order = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
            int[] expect = { 18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 1 };
            for (int i = 0; i < order.Length; i++)
            {
                int actual = counts.TryGetValue(order[i], out int c) ? c : 0;
                Assert.Equal(expect[i], actual);
                if (i > 0) Assert.True(expect[i] < expect[i - 1], "分布应严格递减");
            }
            // 水系九律样板 9 条：单链九律档，逐条品质=九律
            for (int i = 1; i <= 9; i++)
            {
                var chain = AbilityCodexDb.ByChain("water_law_" + i.ToString("00"));
                Assert.Single(chain);
                Assert.Equal("九律", AbilityQuality.GradeOf(chain[0], chain));
                Assert.Equal("九律", AbilityQuality.ChainDisplayName(chain[0].ChainId));
            }
            Assert.Equal(145, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
        }

        [Fact]
        public void ParallelChains_DoNotCrossLink()
        {
            // 同为 Tier1 开头的多条链：下一阶只能在自己链里
            var all = AbilityCodexDb.BySeries(AbilitySeries.Element);
            var fChains = new List<AbilityCodexEntry>();
            foreach (var e in all)
                if (e.Tier == 1 && e.ChainId.StartsWith("f_")) fChains.Add(e);
            Assert.True(fChains.Count >= 17);
            foreach (var e in fChains) Assert.Null(AbilityQuality.NextInChain(e, all));
            // 两条 Fire Tier1 链的 Tier2 不会互配：灯芯链 tier1 下一阶必须是灯芯 tier2
            var lamp = AbilityCodexDb.ByChain("fire_lampwick");
            var n = AbilityQuality.NextInChain(lamp[0], all);
            Assert.NotNull(n); Assert.Equal("fire_lampwick", n.ChainId); Assert.Equal(lamp[1].Id, n.Id);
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
        }

        [Fact]
        public void CeilingTier_SingleEntryAndCycleGuard()
        {
            var solo = Make("solo", 3, null, "solo_chain");
            Assert.Equal(3, AbilityQuality.CeilingTier(solo, new List<AbilityCodexEntry> { solo }));
            Assert.Equal("D", AbilityQuality.GradeOf(solo, new List<AbilityCodexEntry> { solo }));
            var a = Make("loop", 1, null, "cyc"); var dup = Make("loop", 2, null, "cyc");
            var series = new List<AbilityCodexEntry> { a, dup };
            Assert.Equal(1, AbilityQuality.CeilingTier(a, series));
            Assert.Equal(2, AbilityQuality.CeilingTier(dup, series));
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
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
            for (int i = 0; i < grades.Length; i++)
            {
                float w = AbilityQuality.RarityWeightForGrade(grades[i]);
                Assert.True(w < prev, grades[i] + " weight should be lower than previous");
                prev = w;
            }
            Assert.Equal(1f, AbilityQuality.RarityWeightForGrade("F"));
            Assert.Equal(0.005f, AbilityQuality.RarityWeightForGrade("SSS"), 3);
            Assert.Equal(0.003f, AbilityQuality.RarityWeightForGrade("九律"), 3);
            Assert.Equal(0.001f, AbilityQuality.RarityWeightForGrade("主宰"), 3);
            var law = AbilityCodexDb.ByChain("fire_law_01");
            var wick = AbilityCodexDb.ByChain("fire_lampwick");
            Assert.Equal(0.003f, AbilityQuality.RarityWeight(law[0], law), 3);
            Assert.Equal(0.5f, AbilityQuality.RarityWeight(wick[0], wick), 3);
        }

        [Fact]
        public void GrowthAndEvolutionBonus_RiseWithGrade()
        {
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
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
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") <= AbilityQuality.GateDiscountFactor("九律"));
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") >= 0.5f);
        }

        [Fact]
        public void LegacyEntries_WithoutChainFallbackToLegacySeriesKey()
        {
            var a = Make("old_a", 1); var b = Make("old_b", 2);
            var list = new List<AbilityCodexEntry> { a, b };
            Assert.Equal("legacy_Element", a.ChainId);
            Assert.Equal(2, AbilityQuality.CeilingTier(a, list));
            Assert.Equal(b, AbilityQuality.NextInChain(a, list));
            var c = Make("new_c", 1, null, "f_f_b_cook");
            Assert.Null(AbilityQuality.NextInChain(c, list));
            Assert.Equal("九律", AbilityQuality.ChainDisplayName("fire_law_09"));
            Assert.Equal("火主", AbilityQuality.ChainDisplayName("fire_lord_01"));
            Assert.Equal("Element系·通用", AbilityQuality.ChainDisplayName("legacy_Element"));
            Assert.Equal("whatever", AbilityQuality.ChainDisplayName("whatever"));
        }
    }
}
