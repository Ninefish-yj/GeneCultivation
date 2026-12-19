#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 《火本源论篇章》数据自检：九律结构、编号连续性、本源基因归属、阶位唯一性、
    /// 状态 id 合法性。数据被后续篇章改动时，这些断言会第一时间报警。
    /// </summary>
    public class FireSourceChapterTests
    {
        // 镜像 AbilityKit.SafeStatus 白名单（该方法依赖 Unity，测不了，只能镜像）。
        private static readonly HashSet<string> LegalStatus = new HashSet<string>
        {
            "burning", "poisoned", "frozen", "stunned", "slowness",
            "shield", "rage", "dodge", "weakened", "slow", "ds_rooted"
        };

        [Fact]
        public void Element_HasNineLaws()
        {
            Assert.Equal(9, AbilityCodexDb.ByChain("fire_nine_laws").Count);
            Assert.Equal(2, AbilityCodexDb.ByChain("fire_lampwick").Count);
            Assert.Equal(1, AbilityCodexDb.ByChain("fire_ash").Count);
            Assert.Equal(3, AbilityCodexDb.ByChain("fire_flint").Count);
            Assert.Equal(4, AbilityCodexDb.ByChain("fire_molten").Count);
            Assert.Equal(5, AbilityCodexDb.ByChain("fire_hell").Count);
            Assert.Equal(24, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
        }

        [Fact]
        public void Ids_AreSequentialFromSprite001()
        {
            IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries(AbilitySeries.Element);
            for (int i = 0; i < list.Count; i++)
                Assert.Equal("sprite_" + (i + 1).ToString("000"), list[i].Id);
        }

        [Fact]
        public void Tiers_AreOneToNineUnique()
        {
            var seen = new HashSet<int>();
            foreach (AbilityCodexEntry e in AbilityCodexDb.ByChain("fire_nine_laws"))
            {
                Assert.InRange(e.Tier, 1, 9);
                Assert.True(seen.Add(e.Tier), "阶位重复：" + e.Id);
            }
            Assert.Equal(9, seen.Count);
            var wickSeen = new HashSet<int>();
            foreach (AbilityCodexEntry e in AbilityCodexDb.ByChain("fire_lampwick"))
            {
                Assert.InRange(e.Tier, 1, 2);
                Assert.True(wickSeen.Add(e.Tier), "阶位重复：" + e.Id);
            }
            Assert.Equal(2, wickSeen.Count);
        }

        [Fact]
        public void EveryLaw_MapsToFireEssenceGene()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string gene = AbilityCodexGenes.EssenceGeneOf(e);
                Assert.StartsWith("gene_ess_fire_", gene);
            }
        }

        [Fact]
        public void EveryLaw_HasLegalStatusAndPositiveNumbers()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.ByChain("fire_nine_laws"))
            {
                Assert.True(LegalStatus.Contains(e.StatusId), "非法状态：" + e.Id + " " + e.StatusId);
                Assert.True(e.Power > 0f);
                Assert.InRange(e.Radius, 1.2f, 7f);
                Assert.True(e.StatusDuration > 0f);
                Assert.False(string.IsNullOrEmpty(e.Art));
            }
        }

        [Fact]
        public void EveryLaw_DeclaresMechanismCostAndCounter()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                Assert.False(string.IsNullOrEmpty(e.Mechanism));
                Assert.False(string.IsNullOrEmpty(e.CostText));
                Assert.False(string.IsNullOrEmpty(e.Counter));
            }
        }

        [Fact]
        public void Db_TotalCountMatchesRegisteredLaws()
        {
            Assert.Equal(24, AbilityCodexDb.Count);
            Assert.NotNull(AbilityCodexDb.Get("sprite_009"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_010"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_011"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_012"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_024"));
            Assert.Null(AbilityCodexDb.Get("sprite_025"));
        }

        [Fact]
        public void LampwickChain_HasCompleteFieldsAndDistinctAppraisal()
        {
            var wick = AbilityCodexDb.BySeries(AbilitySeries.Element);
            Assert.Equal(24, wick.Count);
            foreach (AbilityCodexEntry e in wick)
            {
                Assert.StartsWith("gene_ess_fire_", AbilityCodexGenes.EssenceGeneOf(e));
                Assert.True(LegalStatus.Contains(e.StatusId), "非法状态：" + e.Id + " " + e.StatusId);
                Assert.True(e.Power > 0f);
                Assert.InRange(e.Radius, 1.2f, 7f);
                Assert.True(e.StatusDuration > 0f);
                Assert.False(string.IsNullOrEmpty(e.Art));
                Assert.False(string.IsNullOrEmpty(e.SecondaryArt));
                Assert.False(string.IsNullOrEmpty(e.Mechanism));
                Assert.False(string.IsNullOrEmpty(e.Scene));
                Assert.False(string.IsNullOrEmpty(e.CostText));
                Assert.False(string.IsNullOrEmpty(e.Counter));
                Assert.False(string.IsNullOrEmpty(e.Note));
                Assert.False(string.IsNullOrWhiteSpace(e.Appraisal));
            }
            Assert.NotEqual(wick[0].Appraisal, wick[1].Appraisal);
        }

        [Fact]
        public void NewFireChains_AreContinuousAndDistinctFromOldOnes()
        {
            string[] chains = { "fire_ash", "fire_flint", "fire_molten", "fire_hell" };
            int[] lens = { 1, 3, 4, 5 };
            var seenIds = new HashSet<string>();
            for (int c = 0; c < chains.Length; c++)
            {
                var list = AbilityCodexDb.ByChain(chains[c]);
                Assert.Equal(lens[c], list.Count);
                for (int i = 0; i < list.Count; i++)
                {
                    Assert.Equal(i + 1, list[i].Tier);
                    Assert.Equal(chains[c], list[i].ChainId);
                    Assert.True(seenIds.Add(list[i].Id), "Id 重复：" + list[i].Id);
                    Assert.StartsWith("gene_ess_fire_", AbilityCodexGenes.EssenceGeneOf(list[i]));
                }
            }
            Assert.Equal("残烬", AbilityQuality.ChainDisplayName("fire_ash"));
            Assert.Equal("燧火", AbilityQuality.ChainDisplayName("fire_flint"));
            Assert.Equal("熔流", AbilityQuality.ChainDisplayName("fire_molten"));
            Assert.Equal("炎狱", AbilityQuality.ChainDisplayName("fire_hell"));
        }
    }
}
#endif
