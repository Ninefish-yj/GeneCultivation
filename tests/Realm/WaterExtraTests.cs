#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 水系同源超能回归守卫（sprite_153..272，49 组 120 条铺量 + sprite_273..281 驭水链 9 条，规格源头 verification/ability/water_spec/batch_*.json）：
    /// 条数与品质分布对等火系、同源组规模、技巧密度与命名、冷色、领域 Gate6、图标与本源基因接线。
    /// </summary>
    public class WaterExtraTests
    {
        private static readonly string[] Ids = BuildIds();

        private static string[] BuildIds()
        {
            var ids = new string[129];
            for (int i = 0; i < ids.Length; i++) ids[i] = "sprite_" + (153 + i).ToString("000");
            return ids;
        }

        /// <summary>品质 → 条目数（与火系同款金字塔）。</summary>
        private static readonly Dictionary<string, int> EntryByQuality = new Dictionary<string, int>
        {
            { "F", 18 }, { "E", 17 }, { "D", 16 }, { "C", 15 }, { "B", 14 },
            { "A", 7 }, { "S", 12 }, { "SS", 11 }, { "SSS", 19 }, // SSS 10（铺量）+ 9（驭水链 water_drive）
        };

        /// <summary>品质 → 每条超能技巧数（配招密度）。</summary>
        private static readonly Dictionary<string, int> DensityByQuality = new Dictionary<string, int>
        {
            { "F", 2 }, { "E", 2 }, { "D", 2 }, { "C", 3 }, { "B", 3 },
            { "A", 4 }, { "S", 4 }, { "SS", 5 }, { "SSS", 5 },
        };

        [Fact]
        public void Extra_Are129Entries_SequentialAndWaterBranch()
        {
            foreach (string id in Ids)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(id);
                Assert.NotNull(e);
                Assert.Equal("water", AbilityCodexBranches.BranchIdOf(e));
                Assert.Equal(AbilitySeries.Element, e.Series);
            }
            Assert.NotNull(AbilityCodexDb.Get("sprite_291"));
        }

        [Fact]
        public void Extra_QualityDistribution_MatchesFirePyramid()
        {
            var counts = new Dictionary<string, int>();
            foreach (string id in Ids)
            {
                string g = AbilityQuality.GradeOf(AbilityCodexDb.Get(id));
                int n;
                counts.TryGetValue(g, out n);
                counts[g] = n + 1;
            }
            foreach (var kv in EntryByQuality) Assert.Equal(kv.Value, counts.TryGetValue(kv.Key, out int c) ? c : 0);
            int total = 0;
            foreach (var kv in counts) total += kv.Value;
            Assert.Equal(129, total);
        }

        [Fact]
        public void Extra_Chains_Are50Groups_WithExpectedSizeMultiset()
        {
            var seen = new HashSet<string>();
            var sizeCounts = new Dictionary<int, int>();
            foreach (string id in Ids)
            {
                string chain = AbilityCodexDb.Get(id).ChainId;
                if (!seen.Add(chain)) continue;
                int n = AbilityCodexDb.ByChain(chain).Count;
                int c;
                sizeCounts.TryGetValue(n, out c);
                sizeCounts[n] = c + 1;
            }
            Assert.Equal(50, seen.Count);
            int[] wantSizes = { 23, 8, 8, 3, 3, 1, 1, 1, 2 }; // size1 = 23、size2 = 8、size3 = 8、size4 = 3、size5 = 3、size6..8 各 1、size9 = 2（太一 + 驭水）
            for (int size = 1; size <= 9; size++)
                Assert.Equal(wantSizes[size - 1], sizeCounts.TryGetValue(size, out int c) ? c : 0);
            // 名组抽查（同源组规模跨 1..9 全部形状）。
            Assert.Single(AbilityCodexDb.ByChain("water_dew"));
            Assert.Equal(2, AbilityCodexDb.ByChain("water_brook").Count);
            Assert.Equal(3, AbilityCodexDb.ByChain("water_rapid").Count);
            Assert.Equal(4, AbilityCodexDb.ByChain("water_river").Count);
            Assert.Equal(5, AbilityCodexDb.ByChain("water_wave").Count);
            Assert.Equal(6, AbilityCodexDb.ByChain("water_abyss").Count);
            Assert.Equal(7, AbilityCodexDb.ByChain("water_tsunami").Count);
            Assert.Equal(8, AbilityCodexDb.ByChain("water_skyabyss").Count);
            Assert.Equal(9, AbilityCodexDb.ByChain("water_primordial").Count);
            Assert.Single(AbilityCodexDb.ByChain("water_endless"));
            Assert.Equal(9, AbilityCodexDb.ByChain("water_drive").Count); // 驭水链：单链 9 条 SSS 封顶九阶
        }

        [Fact]
        public void DriveChain_IsTailSssChain_WithTechniqueFxReusedNotNew()
        {
            var chain = AbilityCodexDb.ByChain("water_drive");
            Assert.Equal(9, chain.Count);
            for (int i = 0; i < chain.Count; i++)
            {
                AbilityCodexEntry e = chain[i];
                Assert.Equal("sprite_" + (273 + i).ToString("000"), e.Id);
                Assert.Equal(i + 1, e.Tier);
                Assert.Equal("SSS", e.Quality);
                Assert.Equal("SSS", AbilityQuality.GradeOf(e));
                Assert.Equal(9, AbilityQuality.CeilingTier(e));
                Assert.Equal("water", AbilityCodexBranches.BranchIdOf(e));
                var rows = new List<TechniqueRow>();
                foreach (TechniqueRow r in TechniqueRoster.All) if (r.RequireEntryId == e.Id) rows.Add(r);
                Assert.Equal(5, rows.Count);
                foreach (TechniqueRow r in rows)
                {
                    PxLayerSpec[] layers;
                    Assert.True(PxTechniqueTable.TryGet(r.Id, out layers), r.Id + " 不在技巧演出表");
                    Assert.Single(layers);
                    Assert.StartsWith("px-tech-", layers[0].Fx);
                    Assert.NotNull(PxEffects.MetaOf(layers[0].Fx));
                    // 驭水链口径：不新建特效类 —— 复用既有已注册特效，名册里不存在以本技巧 suffix 命名的新特效
                    Assert.Null(PxEffects.MetaOf("px-tech-" + r.Id.Substring(3)));
                }
            }
        }

        [Fact]
        public void Extra_Techniques_DensityNameColdColor_NoFieldNoTerrain()
        {
            var names = new HashSet<string>();
            foreach (string id in Ids)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get(id);
                string grade = AbilityQuality.GradeOf(e);
                var rows = new List<TechniqueRow>();
                foreach (TechniqueRow r in TechniqueRoster.All) if (r.RequireEntryId == id) rows.Add(r);
                Assert.Equal(DensityByQuality[grade], rows.Count);

                int minRealm = int.MaxValue;
                foreach (TechniqueRow r in rows)
                {
                    Assert.StartsWith(e.Name + "·", r.NameZh);
                    Assert.True(names.Add(r.NameZh), "技巧名重复：" + r.NameZh);
                    Assert.True(r.Pattern != AbilityFxPattern.Field, r.Id + " 新水系行不得占 Pattern=Field");
                    Assert.True(r.EffectKind != AbilityEffectKind.Terrain, r.Id + " 不得用 Terrain");
                    AssertCold(r);
                    if (r.RequireRealmTier < minRealm) minRealm = r.RequireRealmTier;
                }
                // 首条技巧的境界门槛即条目初始阶位（低阶可用，高阶逐层展开）。
                Assert.Equal(e.Tier, minRealm);
            }
        }

        private static void AssertCold(TechniqueRow r)
        {
            int red = (int)((r.Rgb >> 16) & 255u);
            int blue = (int)(r.Rgb & 255u);
            Assert.True(blue >= red + 8, r.Id + " 应为冷色（B>=R+8）：" + r.Rgb.ToString("X6"));
        }

        [Fact]
        public void Extra_Domains_AreSyntheticGate6_AndIconsAndGenesWired()
        {
            foreach (string id in Ids)
            {
                AbilityDomainSpec s = AbilityDomainRegistry.Get(id);
                Assert.NotNull(s);
                Assert.Equal(6, s.Gate);
                Assert.Equal("dm_" + id, s.TechniqueId);
                Assert.Equal("px-tech-dm_" + id, s.FxId);
                Assert.False(string.IsNullOrEmpty(s.DomainNameZh));
                Assert.True(AbilityDomainRegistry.IsDomainFx(s.FxId));
                Assert.True(AbilityIconDb.Has(id), "缺图标登记 " + id);
                AbilityCodexEntry e = AbilityCodexDb.Get(id);
                int wantGene = e.Tier < 6 ? e.Tier : 6;
                Assert.Equal("gene_ess_water_" + wantGene, AbilityCodexGenes.PrimaryGeneOf(e));
            }
        }
    }
}
#endif