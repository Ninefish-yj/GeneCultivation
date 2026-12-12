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
            Assert.Equal(9, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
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
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                Assert.InRange(e.Tier, 1, 9);
                Assert.True(seen.Add(e.Tier), "阶位重复：" + e.Id);
            }
            Assert.Equal(9, seen.Count);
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
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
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
            Assert.Equal(9, AbilityCodexDb.Count);
            Assert.NotNull(AbilityCodexDb.Get("sprite_009"));
            Assert.Null(AbilityCodexDb.Get("sprite_010"));
        }
    }
}
#endif
