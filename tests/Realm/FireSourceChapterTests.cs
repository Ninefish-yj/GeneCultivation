#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 《火本源论篇章》数据自检：九律独立单链、八条链式传承结构、编号连续性、本源基因归属、
    /// 阶位连续、状态 id 合法性、全字段与评语唯一。
    /// </summary>
    public class FireSourceChapterTests
    {
        // 镜像 AbilityKit.SafeStatus 白名单（该方法依赖 Unity，测不了，只能镜像）。
        private static readonly HashSet<string> LegalStatus = new HashSet<string>
        {
            "burning", "poisoned", "frozen", "stunned", "slowness",
            "shield", "rage", "dodge", "weakened", "slow", "ds_rooted"
        };

        // 镜像 AbilityCodexArt 已登记图元名（含安全回退 RuneRing）。
        private static readonly HashSet<string> LegalArt = new HashSet<string>
        {
            "RuneRing", "HandDivineCircle", "HandRuneGlow", "HandAsh", "HandEmber",
            "HandScorch", "HandEmbersFloat", "DetailedFireVortex", "AtomBeam"
        };

        [Fact]
        public void Element_HasFortyFiveEntries_LawsIndependent_EightChains()
        {
            Assert.Equal(45, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
            for (int i = 1; i <= 9; i++)
                Assert.Equal(1, AbilityCodexDb.ByChain("fire_law_" + i.ToString("00")).Count);
            string[] chains = { "fire_ash", "fire_lampwick", "fire_flint", "fire_molten", "fire_hell", "fire_blaze", "fire_pyre", "fire_crucible" };
            int[] lens = { 1, 2, 3, 4, 5, 6, 7, 8 };
            for (int c = 0; c < chains.Length; c++) Assert.Equal(lens[c], AbilityCodexDb.ByChain(chains[c]).Count);
        }

        [Fact]
        public void Ids_AreSequentialFromSprite001()
        {
            IReadOnlyList<AbilityCodexEntry> list = AbilityCodexDb.BySeries(AbilitySeries.Element);
            for (int i = 0; i < list.Count; i++)
                Assert.Equal("sprite_" + (i + 1).ToString("000"), list[i].Id);
        }

        [Fact]
        public void Chains_HaveContinuousTiersFromOne()
        {
            string[] chains = { "fire_ash", "fire_lampwick", "fire_flint", "fire_molten", "fire_hell", "fire_blaze", "fire_pyre", "fire_crucible" };
            foreach (string chain in chains)
            {
                var list = AbilityCodexDb.ByChain(chain);
                for (int i = 0; i < list.Count; i++)
                {
                    Assert.Equal(i + 1, list[i].Tier);
                    Assert.Equal(chain, list[i].ChainId);
                }
            }
            for (int i = 1; i <= 9; i++)
            {
                var e = AbilityCodexDb.ByChain("fire_law_" + i.ToString("00"))[0];
                Assert.Equal(i, e.Tier);
                Assert.Equal("九律", e.Potential);
            }
        }

        [Fact]
        public void EveryLaw_MapsToFireEssenceGene()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string gene = AbilityCodexGenes.EssenceGeneOf(e);
                Assert.StartsWith("gene_ess_fire_", gene);
                int num;
                Assert.True(int.TryParse(gene.Substring("gene_ess_fire_".Length), out num) && num >= 1 && num <= 6, e.Id + " " + gene);
            }
        }

        [Fact]
        public void EveryEntry_HasLegalStatusArtAndPositiveNumbers()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                Assert.True(LegalStatus.Contains(e.StatusId), "非法状态：" + e.Id + " " + e.StatusId);
                Assert.True(LegalArt.Contains(e.Art), "非法图元：" + e.Id + " " + e.Art);
                Assert.True(LegalArt.Contains(e.SecondaryArt), "非法副图元：" + e.Id + " " + e.SecondaryArt);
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
            Assert.Equal(45, seen.Count);
        }

        [Fact]
        public void Db_TotalCountMatchesRegisteredEntries()
        {
            Assert.Equal(45, AbilityCodexDb.Count);
            Assert.NotNull(AbilityCodexDb.Get("sprite_009"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_010"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_024"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_045"));
            Assert.Null(AbilityCodexDb.Get("sprite_046"));
        }
    }
}
#endif
