#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 超能品质层自检（自进化口径）：品质是条目自带的静态属性（F~SSS/九律/主宰，显式落在条目上），
    /// 不再由同 ChainId 链顶派生；封顶阶位 = 品质对应阶位（F=1..SSS=9、九律=10、主宰=11）；同源分组标签只作归类。
    /// </summary>
    public class AbilityQualityTests
    {
        private static AbilityCodexEntry Make(string id, int tier, string quality = null, string chain = null)
        {
            return new AbilityCodexEntry(id, id, id, AbilitySeries.Element, tier,
                AbilityCostKind.None, 0f, AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "a", "b", 0xFF0000, 1f, 1f, 1f, "", 0f, false,
                "", "", "", "", "", null, quality, chain);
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
            Assert.Equal(11, AbilityQuality.MaxTier);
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
                Assert.Equal("九律", e.Quality); // 品质显式落在条目上
                Assert.Equal("九律", AbilityQuality.GradeOf(e));
                Assert.Equal("九律", AbilityQuality.GradeOf(e, null));
                // 九律品质封顶 10 阶：自身可自进化升阶，但绝不换条目/不变成别的律。
                Assert.Equal(10, AbilityQuality.CeilingTier(e));
                Assert.Equal(10, AbilityQuality.CeilingTierOfGrade("九律", e.Tier));
                Assert.Equal("九律", AbilityQuality.ChainDisplayName(e.ChainId));
                Assert.Equal("品质：九律", AbilityQuality.QualityLabel(e));
                Assert.DoesNotContain("品级", AbilityQuality.QualityLabel(e));
                Assert.True(AbilityQuality.EvolutionChanceMul(e) > 0f);
            }
        }

        [Fact]
        public void AllEntries_CarryExplicitQuality_AndCeilingFollowsQuality()
        {
            var all = AbilityCodexDb.BySeries(AbilitySeries.Element);
            foreach (var e in all)
            {
                // 每条超能都显式自带合法品质（不再留空、不再由链顶派生）。
                Assert.True(AbilityQuality.GradeIndexOf(e.Quality) >= 1, e.Id + " 缺显式品质");
                Assert.Equal(e.Quality, AbilityQuality.GradeOf(e));

                int expectedCeiling = AbilityQuality.GradeIndexOf(e.Quality);
                if (expectedCeiling < e.Tier) expectedCeiling = e.Tier;
                Assert.Equal(expectedCeiling, AbilityQuality.CeilingTier(e));
                Assert.Equal(expectedCeiling, AbilityQuality.CeilingTier(e, null));
                // 初始阶位不高于封顶。
                Assert.True(e.Tier <= AbilityQuality.CeilingTier(e), e.Id);
                // 旧档迁移：无持久化阶位（0）时当前阶位 = 条目初始阶位。
                Assert.Equal(e.Tier, AbilityQuality.CurrentTier(e, 0));
                Assert.Equal(expectedCeiling - e.Tier, AbilityQuality.RemainingSteps(e, 0));
            }
        }

        [Fact]
        public void FireAndWaterQuality_DistributionUnchanged_FromOldDerivation()
        {
            var counts = new Dictionary<string, int>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string g = AbilityQuality.GradeOf(e);
                counts[g] = (counts.TryGetValue(g, out int n) ? n : 0) + 1;
            }
            // 火/水/雷三系各 145，同分布：F18/E17/D16/C15/B14/A13/S12/SS11/SSS19/九律9/主宰1
            // （SSS19 = 原有火/水 SSS10 + 驭火/驭雷/驭水链 9；雷系同源 SSS10 补齐）。
            // 合计 435：F54/E51/D48/C45/B42/A39/S36/SS33/SSS57/九律27/主宰3。
            string[] order = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
            int[] expectTotal = { 54, 51, 48, 45, 42, 39, 36, 33, 57, 27, 3 };
            for (int i = 0; i < order.Length; i++)
                Assert.Equal(expectTotal[i], counts.TryGetValue(order[i], out int c) ? c : 0);

            // 火系 145：F..SS 严格递减；SSS19（含驭火链 9 条）高于 SS11，这是驭水链同构设计的预期。
            var fire = new Dictionary<string, int>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string bid = AbilityCodexBranches.BranchIdOf(e);
                if (bid == "water" || bid == "thunder") continue;
                string g = AbilityQuality.GradeOf(e);
                fire[g] = (fire.TryGetValue(g, out int n) ? n : 0) + 1;
            }
            int[] expectFire = { 18, 17, 16, 15, 14, 13, 12, 11, 19, 9, 1 };
            for (int i = 0; i < order.Length; i++)
            {
                Assert.Equal(expectFire[i], fire.TryGetValue(order[i], out int c) ? c : 0);
                if (i > 0 && i < 8) Assert.True(expectFire[i] < expectFire[i - 1], "F..SS 分布应严格递减");
            }
        }

        [Fact]
        public void NonOneStartChains_HaveExpectedExplicitQuality()
        {
            Assert.Equal("E", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("e_e_residual")[0]));
            Assert.Equal("D", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("d_remnant")[0]));
            Assert.Equal("C", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("c_skin")[0]));
            Assert.Equal("B", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("b_roar")[0]));
            Assert.Equal("B", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("b_sun")[0]));
            Assert.Equal("A", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("a_zenith")[0]));
            Assert.Equal("S", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("s_dragon")[0]));
            Assert.Equal("SS", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("ss_kalpa")[0]));
            Assert.Equal("SSS", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("sss_lone")[0]));
            Assert.Equal("SSS", AbilityQuality.GradeOf(AbilityCodexDb.ByChain("sss_prime")[0]));
            // 燧火同源组（燧石/引薪/燎薪）三条各自独立、品质同为 D（封顶 3）。
            var flint = AbilityCodexDb.ByChain("fire_flint");
            Assert.Equal(3, flint.Count);
            foreach (var e in flint)
            {
                Assert.Equal("D", e.Quality);
                Assert.Equal("D", AbilityQuality.GradeOf(e));
                Assert.Equal(3, AbilityQuality.CeilingTier(e));
            }
            Assert.Equal("品质：S", AbilityQuality.QualityLabel(AbilityCodexDb.ByChain("s_dragon")[0]));
        }

        [Fact]
        public void Quality_ComesFromEntry_NotFromSiblingInSameChain()
        {
            // 同一 ChainId 只是同源分组标签：品质完全由各自条目自带，互不影响。
            var low = Make("q_low", 1, "F", "same_chain");
            var high = Make("q_high", 5, "SSS", "same_chain");
            var list = new List<AbilityCodexEntry> { low, high };
            Assert.Equal("F", AbilityQuality.GradeOf(low));
            Assert.Equal(1, AbilityQuality.CeilingTier(low));
            Assert.Equal("SSS", AbilityQuality.GradeOf(high));
            Assert.Equal(9, AbilityQuality.CeilingTier(high));
            // 即使删掉同源邻居，品质/封顶也不变（无链顶派生）。
            var solo = new List<AbilityCodexEntry> { low };
            Assert.Single(solo);
            Assert.Equal("F", AbilityQuality.GradeOf(low));
            Assert.Equal(1, AbilityQuality.CeilingTier(low));
            Assert.Equal(9, AbilityQuality.CeilingTier(high));
            Assert.Equal(2, list.Count);

            // 条目自带品质可为九律/主宰（封顶 10/11）。
            var nine = Make("q_nine", 1, "九律", "solo_nine");
            Assert.Equal(10, AbilityQuality.CeilingTier(nine));
            var lord = Make("q_overlord", 9, "主宰", "x_lord_01");
            Assert.Equal(11, AbilityQuality.CeilingTier(lord));
            Assert.Equal(11, AbilityQuality.CeilingTierOfGrade("主宰", 9));
        }

        [Fact]
        public void MissingQuality_FallsBackToBaseTierGrade()
        {
            var e1 = Make("noq1", 3, null, "c1");
            Assert.Equal("D", AbilityQuality.GradeOf(e1));
            Assert.Equal(3, AbilityQuality.CeilingTier(e1));
            Assert.Equal("A", AbilityQuality.GradeOf(Make("noq2", 1, "A", "c2")));
            Assert.Equal("SSS", AbilityQuality.GradeOf(Make("noq3", 1, "9", "c3")));
            Assert.Equal("主宰", AbilityQuality.GradeOf(Make("noq4", 1, "11", "c4")));
        }

        [Fact]
        public void LordStoredQuality_OverridesEntryQuality_CeilingFollowsStored()
        {
            // 主超能：觉醒随机落定的持久化品质覆盖条目静态品质，封顶随持久化品质（且不低于初始阶位 9）。
            var lord = Make("sprite_999", 9, "主宰", "fire_lord_01");
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord));
            Assert.Equal(11, AbilityQuality.CeilingTier(lord));
            Assert.Equal(9, AbilityQuality.CeilingTier(lord, "F")); // max(初始9, F=1) = 9，无升阶空间
            Assert.Equal(9, AbilityQuality.CeilingTier(lord, "SSS"));
            Assert.Equal(10, AbilityQuality.CeilingTier(lord, "九律"));
            Assert.Equal(11, AbilityQuality.CeilingTier(lord, "主宰"));
            Assert.Equal("S", AbilityQuality.GradeOf(lord, "s"));
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, null));
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, "乱写"));
            Assert.True(AbilityQuality.GrowthFactor(lord, "主宰") > AbilityQuality.GrowthFactor(lord, "九律"));
            Assert.True(AbilityQuality.GrowthFactor(lord, "九律") > AbilityQuality.GrowthFactor(lord, "S"));

            // 普通超能忽略持久化品质，恒取条目自带品质。
            AbilityCodexEntry normal = AbilityCodexDb.ByChain("fire_lampwick")[0];
            Assert.Equal("E", AbilityQuality.GradeOf(normal, "主宰"));
            Assert.Equal("E", AbilityQuality.GradeOf(normal, "S"));
            Assert.Equal(2, AbilityQuality.CeilingTier(normal, "主宰"));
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
            var law = AbilityCodexDb.ByChain("fire_law_01")[0];
            var wick = AbilityCodexDb.ByChain("fire_lampwick")[0];
            Assert.Equal(0.003f, AbilityQuality.RarityWeight(law), 3);
            Assert.Equal(0.5f, AbilityQuality.RarityWeight(wick), 3);
        }

        [Fact]
        public void GrowthAndEvolutionBonus_RiseWithGrade()
        {
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
            float prevG = 0f, prevM = 0f;
            for (int i = 0; i < grades.Length; i++)
            {
                float g = AbilityQuality.GrowthFactorForGrade(grades[i]);
                float m = AbilityQuality.EvolutionChanceMul(Make("x", 1, grades[i], "s" + i));
                Assert.True(g > prevG); Assert.True(m > prevM);
                prevG = g; prevM = m;
            }
            Assert.True(AbilityQuality.GateDiscountFactor("九律") <= AbilityQuality.GateDiscountFactor("SSS"));
            Assert.True(AbilityQuality.GateDiscountFactor("九律") >= 0.5f);
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") <= AbilityQuality.GateDiscountFactor("九律"));
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") >= 0.5f);
        }

        [Fact]
        public void LegacyConstruction_DefaultsToOwnTierGrade_LegacyChainLabel()
        {
            var a = Make("old_a", 1);
            var b = Make("old_b", 2);
            Assert.Equal("legacy_Element", a.ChainId);
            Assert.Equal("F", AbilityQuality.GradeOf(a));   // 无显式品质 → 按自身初始阶位兜底
            Assert.Equal("E", AbilityQuality.GradeOf(b));
            Assert.Equal(1, AbilityQuality.CeilingTier(a)); // 与同源邻居 b 无关，不再沿链顶派生
            Assert.Equal(2, AbilityQuality.CeilingTier(b));
            var c = Make("new_c", 1, "A", "f_f_b_cook");
            Assert.Equal("A", AbilityQuality.GradeOf(c));
            Assert.Equal("九律", AbilityQuality.ChainDisplayName("fire_law_09"));
            Assert.Equal("火主", AbilityQuality.ChainDisplayName("fire_lord_01"));
            Assert.Equal("泉脉", AbilityQuality.ChainDisplayName("water_spring"));
            Assert.Equal("Element系·通用", AbilityQuality.ChainDisplayName("legacy_Element"));
            Assert.Equal("whatever", AbilityQuality.ChainDisplayName("whatever"));
        }
    }
}
#endif
