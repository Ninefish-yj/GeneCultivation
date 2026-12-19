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
        public void GradeOfTier_MapsOneToNine()
        {
            string[] expected = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS" };
            for (int t = 1; t <= 9; t++) Assert.Equal(expected[t - 1], AbilityQuality.GradeOfTier(t));
            Assert.Equal("—", AbilityQuality.GradeOfTier(0));
            Assert.Equal("—", AbilityQuality.GradeOfTier(10));
        }

        [Fact]
        public void CeilingTier_FullChainReachesNine()
        {
            var db = AbilityCodexDb.ByChain("fire_nine_laws");
            Assert.Equal(9, db.Count);
            for (int i = 0; i < db.Count; i++)
            {
                Assert.Equal(9, AbilityQuality.CeilingTier(db[i], db));
                Assert.Equal("SSS", AbilityQuality.GradeOf(db[i], db));
                Assert.Equal(9 - db[i].Tier, AbilityQuality.RemainingSteps(db[i], db));
            }
            Assert.False(AbilityQuality.IsPotentialRealized(db[0], db));
            Assert.True(AbilityQuality.IsPotentialRealized(db[8], db));
        }

        [Fact]
        public void CeilingTier_BrokenChainStopsAtLastReachable()
        {
            var a = Make("a1", 1); var b = Make("a2", 2); var d = Make("a4", 4);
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
            var a = Make("solo", 3);
            Assert.Equal(3, AbilityQuality.CeilingTier(a, new List<AbilityCodexEntry> { a }));
            Assert.Equal("D", AbilityQuality.GradeOf(a, new List<AbilityCodexEntry> { a }));
            Assert.Equal(0, AbilityQuality.RemainingSteps(a, new List<AbilityCodexEntry> { a }));
            Assert.True(AbilityQuality.IsPotentialRealized(a, new List<AbilityCodexEntry> { a }));
        }

        [Fact]
        public void CeilingTier_CycleIsGuarded()
        {
            // 构造同 Id 自环与非法回环：Tier 只能递增，且 visited 防重入。
            var a = Make("loop", 1);
            var dup = Make("loop", 2);
            var series = new List<AbilityCodexEntry> { a, dup };
            // 重复 Id 视为已访问节点被跳过：a 的链顶停在自身（防环生效），不无限循环。
            Assert.Equal(1, AbilityQuality.CeilingTier(a, series));
            Assert.Equal(2, AbilityQuality.CeilingTier(dup, series));
            Assert.Equal("F", AbilityQuality.GradeOf(a, series));
        }

        [Fact]
        public void PotentialOverride_BeatsDerivedCeiling()
        {
            var a = Make("o1", 1); var b = Make("o2", 2);
            var series = new List<AbilityCodexEntry> { a, b };
            var capped = Make("o3", 3, "A");
            Assert.Equal("A", AbilityQuality.GradeOf(capped, series));
            Assert.Equal(1.20f, AbilityQuality.GrowthFactor(capped, series), 3);
        }

        [Fact]
        public void RarityWeight_IsReverseByPotential()
        {
            float prev = float.MaxValue;
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS" };
            for (int i = 0; i < grades.Length; i++)
            {
                float w = AbilityQuality.RarityWeightForGrade(grades[i]);
                Assert.True(w < prev, grades[i] + " weight should be lower than previous");
                prev = w;
            }
            Assert.Equal(1f, AbilityQuality.RarityWeightForGrade("F"));
            Assert.Equal(0.005f, AbilityQuality.RarityWeightForGrade("SSS"), 3);
            // 低潜力死条目（1阶 solo）远比 SSS 链条目常见
            var sss = AbilityCodexDb.ByChain("fire_nine_laws")[0];
            var deadF = Make("dead", 1);
            float wSss = AbilityQuality.RarityWeight(sss, AbilityCodexDb.ByChain("fire_nine_laws"));
            float wF = AbilityQuality.RarityWeight(deadF, new List<AbilityCodexEntry> { deadF });
            Assert.True(wF > wSss * 10f);
        }

        [Fact]
        public void GrowthAndEvolutionBonus_RiseWithGrade()
        {
            string[] grades = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS" };
            float prevG = 0f, prevM = 0f;
            for (int i = 0; i < grades.Length; i++)
            {
                float g = AbilityQuality.GrowthFactorForGrade(grades[i]);
                float m = AbilityQuality.EvolutionChanceMul(Make("x", 1, grades[i]), new List<AbilityCodexEntry>());
                Assert.True(g > prevG); Assert.True(m > prevM);
                prevG = g; prevM = m;
            }
            Assert.True(AbilityQuality.GateDiscountFactor("SSS") < AbilityQuality.GateDiscountFactor("F"));
            Assert.True(AbilityQuality.GateDiscountFactor("SSS") >= 0.5f);
        }

        [Fact]
        public void QualityNamesAndKeys_MapToProtoTier()
        {
            Assert.Equal("F级", AbilityQuality.QualityName("F"));
            Assert.Equal("SSS级", AbilityQuality.QualityName("SSS"));
            Assert.Equal("proto_tier_1", AbilityQuality.LocalizationKey("F"));
            Assert.Equal("proto_tier_9", AbilityQuality.LocalizationKey("SSS"));
            Assert.Equal("—", AbilityQuality.QualityName("Z"));
            Assert.Equal(9, AbilityQuality.GradeIndexOf("SSS级"));
        }

        [Fact]
        public void FireNineLaws_AllHaveUniqueAppraisal()
        {
            var db = AbilityCodexDb.All;
            Assert.Equal(24, db.Count);
            var seen = new HashSet<string>();
            for (int i = 0; i < db.Count; i++)
            {
                Assert.False(string.IsNullOrWhiteSpace(db[i].Appraisal), db[i].Name + " missing appraisal");
                Assert.True(db[i].Appraisal.Length >= 15 && db[i].Appraisal.Length <= 45, db[i].Name + " appraisal length " + db[i].Appraisal.Length);
                Assert.True(seen.Add(db[i].Appraisal), "duplicate appraisal " + db[i].Appraisal);
                Assert.NotEqual(db[i].Mechanism, db[i].Appraisal);
            }
        }

        [Fact]
        public void TwoFireChains_DoNotCrossLink()
        {
            var laws = AbilityCodexDb.ByChain("fire_nine_laws");
            var wick = AbilityCodexDb.ByChain("fire_lampwick");
            Assert.Equal(9, laws.Count);
            Assert.Equal(2, wick.Count);
            Assert.Equal(24, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
            // 新链 Tier1 的下一阶必须是自己链的 Tier2，不能串到九律的薪火
            var nextOfLamp = AbilityQuality.NextInChain(wick[0], AbilityCodexDb.BySeries(AbilitySeries.Element));
            Assert.NotNull(nextOfLamp);
            Assert.Equal("sprite_011", nextOfLamp.Id);
            Assert.Equal("fire_lampwick", nextOfLamp.ChainId);
            // 九律每条下一阶都在九律内
            for (int i = 0; i < laws.Count - 1; i++)
            {
                var n = AbilityQuality.NextInChain(laws[i], AbilityCodexDb.BySeries(AbilitySeries.Element));
                Assert.NotNull(n); Assert.Equal(laws[i + 1].Id, n.Id);
            }
            Assert.Null(AbilityQuality.NextInChain(laws[8], AbilityCodexDb.BySeries(AbilitySeries.Element)));
            Assert.Null(AbilityQuality.NextInChain(wick[1], AbilityCodexDb.BySeries(AbilitySeries.Element)));
        }

        [Fact]
        public void TwoFireChains_HaveDifferentCeilingAndGrade()
        {
            var laws = AbilityCodexDb.ByChain("fire_nine_laws");
            var wick = AbilityCodexDb.ByChain("fire_lampwick");
            Assert.Equal(9, AbilityQuality.CeilingTier(laws[0], laws));
            Assert.Equal("SSS", AbilityQuality.GradeOf(laws[0], laws));
            Assert.Equal(2, AbilityQuality.CeilingTier(wick[0], wick));
            Assert.Equal("E", AbilityQuality.GradeOf(wick[0], wick));
            Assert.Equal(1, AbilityQuality.RemainingSteps(wick[0], wick));
            Assert.False(AbilityQuality.IsPotentialRealized(wick[0], wick));
            Assert.Equal("E", AbilityQuality.GradeOf(wick[1], wick));
            Assert.Equal(0, AbilityQuality.RemainingSteps(wick[1], wick));
            Assert.True(AbilityQuality.IsPotentialRealized(wick[1], wick));
            // 用整系列表算，按链过滤仍各自得到 9 / 2
            var element = AbilityCodexDb.BySeries(AbilitySeries.Element);
            Assert.Equal(9, AbilityQuality.CeilingTier(laws[0], element));
            Assert.Equal(2, AbilityQuality.CeilingTier(wick[0], element));
        }

        [Fact]
        public void LegacyEntries_WithoutChainFallbackToLegacySeriesKey()
        {
            var a = Make("old_a", 1);
            Assert.Equal("legacy_Element", a.ChainId);
            Assert.Equal("legacy_Element", a.ChainKey);
            var b = Make("old_b", 2);
            var list = new List<AbilityCodexEntry> { a, b };
            Assert.Equal(2, AbilityQuality.CeilingTier(a, list));
            Assert.Equal("E", AbilityQuality.GradeOf(a, list));
            Assert.Equal(b, AbilityQuality.NextInChain(a, list));
            // 显式链不会与旧链互通
            var c = Make("new_c", 1, null, "fire_lampwick");
            Assert.Equal("fire_lampwick", c.ChainId);
            Assert.Null(AbilityQuality.NextInChain(c, list));
            Assert.Equal("九律", AbilityQuality.ChainDisplayName("fire_nine_laws"));
            Assert.Equal("灯芯", AbilityQuality.ChainDisplayName("fire_lampwick"));
            Assert.False(AbilityQuality.ChainDisplayName("fire_nine_laws").Contains("火"));
            Assert.False(AbilityQuality.ChainDisplayName("fire_lampwick").Contains("火"));
            // 未知链回落逻辑保持
            Assert.Equal("Element系·通用", AbilityQuality.ChainDisplayName("legacy_Element"));
            Assert.Equal("whatever", AbilityQuality.ChainDisplayName("whatever"));
        }

        [Fact]
        public void FourNewFireChains_HaveExpectedCeilingAndGrade()
        {
            string[] chains = { "fire_ash", "fire_flint", "fire_molten", "fire_hell" };
            int[] ceils = { 1, 3, 4, 5 };
            string[] grades = { "F", "D", "C", "B" };
            for (int c = 0; c < chains.Length; c++)
            {
                var list = AbilityCodexDb.ByChain(chains[c]);
                for (int i = 0; i < list.Count; i++)
                {
                    Assert.Equal(ceils[c], AbilityQuality.CeilingTier(list[i], list));
                    Assert.Equal(grades[c], AbilityQuality.GradeOf(list[i], list));
                    Assert.Equal(ceils[c] - list[i].Tier, AbilityQuality.RemainingSteps(list[i], list));
                }
                // 用整系列表算仍按链过滤，不与其他链串链
                var all = AbilityCodexDb.BySeries(AbilitySeries.Element);
                Assert.Equal(ceils[c], AbilityQuality.CeilingTier(list[0], all));
                if (list.Count > 1) Assert.Null(AbilityQuality.NextInChain(list[list.Count - 1], all));
            }
            // 各链首条互相不可跨链连接（同 Tier1 多条并存）
            var ash = AbilityCodexDb.ByChain("fire_ash")[0];
            Assert.Null(AbilityQuality.NextInChain(ash, AbilityCodexDb.BySeries(AbilitySeries.Element)));
            var flint = AbilityCodexDb.ByChain("fire_flint")[0];
            var next = AbilityQuality.NextInChain(flint, AbilityCodexDb.BySeries(AbilitySeries.Element));
            Assert.NotNull(next); Assert.Equal("fire_flint", next.ChainId);
        }

        [Fact]
        public void QualityLabel_TwoLayer_ChainThenGrade()
        {
            var laws = AbilityCodexDb.ByChain("fire_nine_laws");
            var s = AbilityQuality.QualityLabel(laws[0], laws);
            Assert.Equal("品质：九律", s);
            var wick = AbilityCodexDb.ByChain("fire_lampwick");
            Assert.Equal("品质：灯芯", AbilityQuality.QualityLabel(wick[0], wick));
        }
    }
}
