#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 元素系本源论篇章数据自检：火系 136 条（九律 9 + 50 条传承链 126 + 火主 1）
    /// + 水系样板 9 条（水之九律 water_law_01..09，独立单链皆九律）= 145 条。
    /// </summary>
    public class FireSourceChapterTests
    {
        private static readonly HashSet<string> LegalStatus = new HashSet<string>
        {
            "burning", "poisoned", "frozen", "stunned", "slowness",
            "shield", "rage", "dodge", "weakened", "slow", "ds_rooted"
        };
        private static readonly HashSet<string> LegalArt = new HashSet<string>
        {
            "RuneRing", "HandDivineCircle", "HandRuneGlow", "HandAsh", "HandEmber",
            "HandScorch", "HandEmbersFloat", "DetailedFireVortex", "AtomBeam"
        };
        private static readonly HashSet<string> LegalWaterArt = new HashSet<string>
        {
            "WaterDew", "WaterRipple", "WaterStream", "WaterMist", "WaterCurrent",
            "WaterNeedle", "WaterTide", "WaterAbyss", "WaterDeluge", "WaterUndertow", "WaterVoidsea"
        };

        private static bool IsWater(AbilityCodexEntry e)
        {
            return AbilityCodexBranches.BranchIdOf(e) == "water";
        }

        [Fact]
        public void Element_Has145Entries_69Chains()
        {
            Assert.Equal(145, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
            var chains = new HashSet<string>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element)) chains.Add(e.ChainId);
            Assert.Equal(69, chains.Count);
            Assert.Single(AbilityCodexDb.ByChain("fire_lord_01"));
            for (int i = 1; i <= 9; i++) Assert.Single(AbilityCodexDb.ByChain("fire_law_" + i.ToString("00")));
            for (int i = 1; i <= 9; i++) Assert.Single(AbilityCodexDb.ByChain("water_law_" + i.ToString("00")));
        }

        [Fact]
        public void Ids_AreSequentialFromSprite001To145()
        {
            var list = AbilityCodexDb.BySeries(AbilitySeries.Element);
            for (int i = 0; i < list.Count; i++)
                Assert.Equal("sprite_" + (i + 1).ToString("000"), list[i].Id);
        }

        [Fact]
        public void Chains_HaveContinuousTiers_FromTierOneOrAllowedStart()
        {
            var seen = new HashSet<string>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                if (!seen.Add(e.ChainId)) continue;
                var list = AbilityCodexDb.ByChain(e.ChainId);
                int start = list[0].Tier;
                for (int i = 0; i < list.Count; i++)
                {
                    Assert.Equal(start + i, list[i].Tier);
                    Assert.Equal(e.ChainId, list[i].ChainId);
                }
                if (e.ChainId.StartsWith("fire_law_") || e.ChainId.StartsWith("water_law_"))
                {
                    Assert.Single(list);
                    Assert.Equal("九律", list[0].Potential);
                }
                else if (AbilityHierarchy.IsLordEntry(e)) { Assert.Single(list); Assert.Equal("主宰", list[0].Potential); } // 主超能专属最高档
                else Assert.Equal(string.Empty, list[0].Potential); // 非九律/主超能按链顶派生，不显式覆写
            }
        }

        [Fact]
        public void EveryEntry_MapsToOwnBranchEssenceGene1To6()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string gene = AbilityCodexGenes.EssenceGeneOf(e);
                string prefix = IsWater(e) ? "gene_ess_water_" : "gene_ess_fire_";
                Assert.True(gene.StartsWith(prefix), e.Id + " 期望前缀 " + prefix + " 实际 " + gene);
                int num;
                Assert.True(int.TryParse(gene.Substring(prefix.Length), out num) && num >= 1 && num <= 6, e.Id + " " + gene);
            }
        }

        [Fact]
        public void EveryEntry_HasLegalStatusArtAndPositiveNumbers()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                Assert.True(LegalStatus.Contains(e.StatusId), "非法状态：" + e.Id + " " + e.StatusId);
                HashSet<string> arts = IsWater(e) ? LegalWaterArt : LegalArt;
                Assert.True(arts.Contains(e.Art), "非法图元：" + e.Id + " " + e.Art);
                Assert.True(arts.Contains(e.SecondaryArt), "非法副图元：" + e.Id + " " + e.SecondaryArt);
                Assert.True(e.Power > 0f);
                Assert.InRange(e.Radius, 1.2f, 7f);
                Assert.True(e.Duration > 0f);
                Assert.True(e.StatusDuration > 0f);
                Assert.True(e.CostValue >= 0f && e.CostValue <= 1f);
            }
        }

        [Fact]
        public void EveryEntry_HasCompleteFieldsAndUniqueAppraisal()
        {
            var seen = new HashSet<string>();
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                Assert.False(string.IsNullOrEmpty(e.NameEn));
                Assert.False(string.IsNullOrEmpty(e.Mechanism));
                Assert.False(string.IsNullOrEmpty(e.Scene));
                Assert.False(string.IsNullOrEmpty(e.CostText));
                Assert.False(string.IsNullOrEmpty(e.Counter));
                Assert.False(string.IsNullOrEmpty(e.Note));
                Assert.False(string.IsNullOrWhiteSpace(e.Appraisal));
                Assert.InRange(e.Appraisal.Length, 15, 45);
                Assert.True(seen.Add(e.Appraisal), "评语重复：" + e.Appraisal);
            }
            Assert.Equal(145, seen.Count);
        }

        [Fact]
        public void Db_TotalCountMatchesRegisteredEntries()
        {
            Assert.Equal(145, AbilityCodexDb.Count);
            Assert.NotNull(AbilityCodexDb.Get("sprite_001"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_045"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_046"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_135"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_136"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_137"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_145"));
            Assert.Null(AbilityCodexDb.Get("sprite_146"));
        }
    }
}
#endif