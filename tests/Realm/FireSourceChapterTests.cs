#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 元素系本源论篇章数据自检：火系 145 条（九律 9 + 同源 126 + 火主 1 + 驭火链 9）
    /// + 水系 145 条（九律 9 + 水主 1 + 泉脉 6 + 同源 120 + 驭水链 9）
    /// + 雷系 145 条（样板 9 + 九律 9 + 同源 118 + 驭雷链 9 + 雷主 1）
    /// = 435 条。
    /// 自进化口径：每条超能永久独立，品质显式落在条目上（F~SSS/九律/主宰），同 ChainId 仅作同源分组标签。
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
        // 雷系样板图元（Art / SecondaryArt 白名单；运行时 Art 未解析到则回落默认手形，见 AbilityCodexArt）
        private static readonly HashSet<string> LegalThunderArt = new HashSet<string>
        {
            "HandThunder", "HandArc", "HandSpark", "HandCage", "HandCloud", "HandPillar"
        };

        private static bool IsWater(AbilityCodexEntry e)
        {
            return AbilityCodexBranches.BranchIdOf(e) == "water";
        }

        private static bool IsThunder(AbilityCodexEntry e)
        {
            return AbilityCodexBranches.BranchIdOf(e) == "thunder";
        }

        [Fact]
        public void Element_Has435Entries_202Chains()
        {
            Assert.Equal(435, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
            var chains = new HashSet<string>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element)) chains.Add(e.ChainId);
            Assert.Equal(202, chains.Count);
            Assert.Single(AbilityCodexDb.ByChain("fire_lord_01"));
            Assert.Single(AbilityCodexDb.ByChain("water_lord_01"));
            Assert.Single(AbilityCodexDb.ByChain("thunder_lord_01"));
            for (int i = 1; i <= 9; i++) Assert.Single(AbilityCodexDb.ByChain("fire_law_" + i.ToString("00")));
            for (int i = 1; i <= 9; i++) Assert.Single(AbilityCodexDb.ByChain("water_law_" + i.ToString("00")));
            for (int i = 1; i <= 9; i++) Assert.Single(AbilityCodexDb.ByChain("thunder_law_" + i.ToString("00")));
            Assert.Equal(6, AbilityCodexDb.ByChain("water_spring").Count);
            Assert.Equal(9, AbilityCodexDb.ByChain("water_drive").Count); // 驭水链 9 条（SSS 九阶长链）
            Assert.Equal(9, AbilityCodexDb.ByChain("thunder_drive").Count); // 驭雷链 9 条
            Assert.Equal(9, AbilityCodexDb.ByChain("fire_drive").Count); // 驭火链 9 条
        }

        [Fact]
        public void Ids_AreSequentialFromSprite001To152()
        {
            var list = AbilityCodexDb.BySeries(AbilitySeries.Element);
            for (int i = 0; i < list.Count; i++)
                Assert.Equal("sprite_" + (i + 1).ToString("000"), list[i].Id);
        }

        [Fact]
        public void Chains_HaveContinuousTiers_FromTierOneOrAllowedStart_AndExplicitQuality()
        {
            var seen = new HashSet<string>();
            foreach (var e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                if (!seen.Add(e.ChainId)) continue;
                var list = AbilityCodexDb.ByChain(e.ChainId);
                int start = list[0].Tier;
                int maxTier = start + list.Count - 1;
                bool thunderSameOrigin = e.ChainId.StartsWith("thunder_") && !e.ChainId.StartsWith("thunder_law_")
                    && !e.ChainId.StartsWith("thunder_drive") && !e.ChainId.StartsWith("thunder_lord");
                if (!thunderSameOrigin)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        Assert.Equal(start + i, list[i].Tier);
                        Assert.Equal(e.ChainId, list[i].ChainId);
                    }
                }
                if (e.ChainId.StartsWith("fire_law_") || e.ChainId.StartsWith("water_law_") || e.ChainId.StartsWith("thunder_law_"))
                {
                    Assert.Single(list);
                    Assert.Equal("九律", list[0].Quality);
                }
                else if (AbilityHierarchy.IsLordEntry(e)) { Assert.Single(list); Assert.Equal("主宰", list[0].Quality); } // 主超能专属最高档
                else if (e.ChainId == "water_drive" || e.ChainId == "thunder_drive" || e.ChainId == "fire_drive")
                {
                    // 驭水/驭雷/驭火三条九阶长链：Tier 1..9 连续、全 SSS。
                    Assert.Equal(9, list.Count);
                    for (int i = 0; i < list.Count; i++)
                    {
                        Assert.Equal(i + 1, list[i].Tier);
                        Assert.Equal("SSS", list[i].Quality);
                    }
                }
                else if (e.ChainId.StartsWith("thunder_"))
                {
                    // 雷系同源组（300..417）：照目录表并列同源——同组同 Tier、同品质，各条独立成条不互为进化阶段。
                    int tier = list[0].Tier;
                    string q = list[0].Quality;
                    foreach (var x in list)
                    {
                        Assert.Equal(tier, x.Tier);
                        Assert.Equal(q, x.Quality);
                        Assert.Equal(q, AbilityQuality.GradeOf(x));
                    }
                }
                else
                {
                    // 同源组：各条各自显式带品质（沿用原派生分布 = 该组最高初始阶位对应的档位），不再留空。
                    string expect = AbilityQuality.GradeOfTier(maxTier > 9 ? 9 : maxTier);
                    foreach (var x in list)
                    {
                        Assert.Equal(expect, x.Quality);
                        Assert.Equal(expect, AbilityQuality.GradeOf(x));
                        Assert.Equal(maxTier, AbilityQuality.CeilingTier(x));
                    }
                }
            }
        }

        [Fact]
        public void EveryEntry_MapsToOwnBranchEssenceGene1To6()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                string gene = AbilityCodexGenes.PrimaryGeneOf(e);
                string prefix = IsWater(e) ? "gene_ess_water_" : IsThunder(e) ? "gene_ess_thunder_" : "gene_ess_fire_";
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
                if (string.IsNullOrEmpty(e.StatusId))
                {
                    // 无状态条目（如 潮信 sprite_216 这类纯感知型）：不得挂状态时长。
                    Assert.Equal(0f, e.StatusDuration);
                }
                else
                {
                    Assert.True(LegalStatus.Contains(e.StatusId), "非法状态：" + e.Id + " " + e.StatusId);
                    Assert.True(e.StatusDuration > 0f, "有状态却无时长：" + e.Id);
                }
                HashSet<string> arts = IsWater(e) ? LegalWaterArt : IsThunder(e) ? LegalThunderArt : LegalArt;
                Assert.True(arts.Contains(e.Art), "非法图元：" + e.Id + " " + e.Art);
                Assert.True(arts.Contains(e.SecondaryArt), "非法副图元：" + e.Id + " " + e.SecondaryArt);
                Assert.True(e.Power > 0f);
                Assert.InRange(e.Radius, 1.2f, 7f);
                Assert.True(e.Duration > 0f);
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
            Assert.Equal(435, seen.Count);
        }

        [Fact]
        public void Db_TotalCountMatchesRegisteredEntries()
        {
            Assert.Equal(435, AbilityCodexDb.Count);
            Assert.NotNull(AbilityCodexDb.Get("sprite_001"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_045"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_046"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_135"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_136"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_137"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_145"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_146"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_147"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_152"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_153"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_272"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_273"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_281"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_282"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_290"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_291"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_299"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_300"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_417"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_426"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_427"));
            Assert.NotNull(AbilityCodexDb.Get("sprite_435"));
        }
    }
}
#endif