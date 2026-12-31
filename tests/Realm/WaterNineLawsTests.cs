#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 元素系第二支「水系」九律自检：水之九律 9 条（sprite_137..145 / water_law_01..09）。
    /// 九律彼此并列独立、各为独立单条目链、互不进化（品质皆为「九律」，Tier 1~9 只是初始强度档位，不代表承用先后）；
    /// 每条九律自身可在「九律」品质封顶（10 阶）内自进化升阶，但绝不变成另一条律。
    /// 覆盖：分支登记与归口、数据完整性与原创性、上下位（九律直接上位只为本支主超能水主，彼此无同链上下位）、本源基因映射、
    /// 亲和度/觉醒可抽、元素按分支解析（water）、55 条技巧行与特效表（8/7/8/6/6/6/5/5/4）、9 条领域规格与色族。
    /// </summary>
    public class WaterNineLawsTests
    {
        private static readonly string[] FireLawNames =
        {
            "引火", "薪火", "焚风", "熔骨", "燎原", "心火", "焚天", "余烬不熄", "涅槃"
        };

        private static readonly AbilityCostKind[] ExpectedCostKinds =
        {
            AbilityCostKind.None, AbilityCostKind.BodyHeat, AbilityCostKind.Environment,
            AbilityCostKind.Blood, AbilityCostKind.Environment, AbilityCostKind.Lifespan,
            AbilityCostKind.Health, AbilityCostKind.Soul, AbilityCostKind.Lifespan
        };

        [Fact]
        public void Branch_Registered_AndAllNineLawsBelongToWater()
        {
            var branches = AbilityCodexBranches.For(AbilitySeries.Element);
            Assert.Equal(3, branches.Count);
            Assert.Equal("fire", branches[0].Id);
            Assert.Equal("water", branches[1].Id);
            Assert.Equal("水系", branches[1].NameZh);
            Assert.Equal("Water", branches[1].NameEn);
            Assert.Equal("thunder", branches[2].Id);
            Assert.Equal("雷系", branches[2].NameZh);
            Assert.Equal("Thunder", branches[2].NameEn);
            Assert.NotNull(AbilityCodexBranches.Find(AbilitySeries.Element, "water"));
            Assert.Equal(145, AbilityCodexBranches.InBranch(AbilityCodexBranches.Find(AbilitySeries.Element, "water")).Count); // 九律 9 + 水主 1 + 同源超能 126 + 驭水链 9
            for (int i = 1; i <= 9; i++)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get("sprite_" + (136 + i).ToString("000"));
                Assert.NotNull(e);
                Assert.Equal("water", AbilityCodexBranches.BranchIdOf(e));
                Assert.Equal("water_law_" + i.ToString("00"), e.ChainId);
                Assert.Equal(i, e.Tier);
                Assert.Equal("九律", e.Quality);
                Assert.Equal("九律", AbilityQuality.GradeOf(e));
                Assert.Equal(10, AbilityQuality.CeilingTier(e)); // 九律品质封顶 10 阶，可自身升阶
                Assert.Equal(ExpectedCostKinds[i - 1], e.CostKind);
            }
            Assert.Equal(145, AbilityCodexBranches.InBranch(branches[0]).Count); // 火系 145（含驭火链 9）
        }

        [Fact]
        public void Data_IsComplete_Original_AndWaterHued()
        {
            var fireNames = new HashSet<string>(FireLawNames);
            string[] waterNames = { "引露", "汇流", "渗蚀", "潜针", "漫潮", "沉渊", "倾天", "回澜", "归墟" };
            for (int i = 0; i < waterNames.Length; i++)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get("sprite_" + (137 + i).ToString("000"));
                Assert.Equal(waterNames[i], e.Name);
                Assert.False(fireNames.Contains(e.Name), "水律不得复用火律名：" + e.Name);
                Assert.Equal(AbilitySeries.Element, e.Series);
                // 水色：蓝分量 > 红分量
                int r = (int)((e.Rgb >> 16) & 255u), b = (int)(e.Rgb & 255u);
                Assert.True(b > r, e.Id + " Rgb 应为冷色");
                // 文案原创：机制/场景/评语不含「火」字，且不与火律完全重复
                Assert.DoesNotContain("火", e.Mechanism);
                Assert.DoesNotContain("火", e.Scene);
                Assert.DoesNotContain("火", e.Note);
                Assert.StartsWith("Water", e.Art);
                Assert.StartsWith("Water", e.SecondaryArt);
            }
            Assert.Equal(145, AbilityCodexBranches.InBranch(AbilityCodexBranches.Find(AbilitySeries.Element, "water")).Count);
            Assert.Equal(435, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
        }

        [Fact]
        public void Hierarchy_WaterNineLaws_AreParallelIndependentChains_OnlySuperiorIsWaterLord()
        {
            AbilityCodexEntry waterLord = AbilityCodexDb.Get("sprite_146");
            Assert.NotNull(waterLord);
            Assert.Equal("sprite_146", AbilityHierarchy.RootOf(AbilitySeries.Element, "water").Id);
            AbilityCodexEntry fireLord = AbilityCodexDb.Get("sprite_136");
            for (int i = 137; i <= 145; i++)
            {
                string id = "sprite_" + i.ToString("000");
                // 九律彼此并列独立、各为单条目链：唯一上级只有水主，无同源统辖，不能从一条律进化到另一条。
                var directSup = AbilityHierarchy.DirectSuperiors(id);
                Assert.Single(directSup);
                Assert.Equal("sprite_146", directSup[0].Id);
                var superiors = AbilityHierarchy.Superiors(id);
                Assert.Single(superiors);
                Assert.Equal("sprite_146", superiors[0].Id);
                Assert.Empty(AbilityHierarchy.DirectSubordinates(id));
                Assert.Empty(AbilityHierarchy.Subordinates(id));
                foreach (int j in new[] { 137, 145 })
                    if (j != i) Assert.False(AbilityHierarchy.IsSuperior("sprite_" + j.ToString("000"), id), "九律之间不得互为上下位");
                Assert.False(AbilityHierarchy.IsSubordinate(fireLord.Id, id), id + " 不应归火主统辖");
            }
        }

        [Fact]
        public void Genes_AndAffinity_WaterLawsDrawableViaWaterEssence()
        {
            var waterGenes = new List<string> { "gene_cell_division", "gene_ess_water_1" };
            var fireGenes = new List<string> { "gene_cell_division", "gene_ess_fire_1" };
            for (int i = 1; i <= 9; i++)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get("sprite_" + (136 + i).ToString("000"));
                string gene = AbilityCodexGenes.PrimaryGeneOf(e);
                Assert.StartsWith("gene_ess_water_", gene);
                Assert.True(AbilityAffinityRules.HasSeriesAffinity(waterGenes, gene));
                Assert.False(AbilityAffinityRules.HasSeriesAffinity(fireGenes, gene));
                float wWater = AbilityAffinityRules.WeightOf(e, waterGenes, 1);
                float wNeutral = AbilityAffinityRules.WeightOf(e, new List<string> { "gene_cell_division" }, 1);
                Assert.True(wNeutral > 0f, e.Id + " 无亲和也应可被抽到");
                Assert.Equal(wNeutral * 2.2f, wWater, 4);
            }
        }

        [Fact]
        public void ElementResolution_IsBranchAware_AndKeepsSeriesDefaultFire()
        {
            Assert.Equal("fire", AbilityResolutionPlan.ElementOf(AbilitySeries.Element));
            Assert.Equal("fire", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_001")));
            Assert.Equal("water", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_137")));
            Assert.Equal("water", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_145")));
            Assert.Equal("water", AbilityResolutionPlan.Build(AbilityCodexDb.Get("sprite_137")).Element);
            Assert.Equal("water", AbilityResolutionPlan.Build(AbilityCodexDb.Get("sprite_143")).TerrainElement);
            Assert.Equal("water", AbilityResolutionPlan.ForRow(TechniqueRoster.Find("tq_yinlu")).Element);
            Assert.Equal("fire", AbilityResolutionPlan.ForRow(TechniqueRoster.Find("tq_liaoren")).Element);
        }

        [Fact]
        public void Techniques_FiftyFiveRows_MatchFireDensity_WithKindsAndRealmLayers()
        {
            // 水系九律技巧密度对齐火系九律（9/7/8/6/6/6/5/5/4=56）：水系因每律另挂 1 条合成领域占格，引露取 8 条 → 8/7/8/6/6/6/5/5/4=55。
            int[] expected = { 8, 7, 8, 6, 6, 6, 5, 5, 4 };
            string[] tqIds =
            {
                "tq_yinlu", "tq_huiliu", "tq_shenshi", "tq_qianzhen", "tq_manchao",
                "tq_chenyuan", "tq_qingtian", "tq_huilan", "tq_guiyu"
            };
            string[] paletteKeys = { "O", "P", "Q", "R", "S", "T", "U", "V", "W" };
            int total = 0;
            for (int i = 0; i < 9; i++)
            {
                string entryId = "sprite_" + (137 + i).ToString("000");
                var rows = new List<TechniqueRow>();
                var kinds = new HashSet<TechniqueId>();
                var realms = new HashSet<int>();
                foreach (TechniqueRow r in TechniqueRoster.All)
                {
                    if (r.RequireEntryId != entryId) continue;
                    rows.Add(r);
                    kinds.Add(r.Kind);
                    realms.Add(r.RequireRealmTier);
                    Assert.False(r.IsDomain, r.Id + " 水系技巧不应占用真域技行");
                    Assert.NotEqual(AbilityEffectKind.Terrain, r.EffectKind);
                }
                total += rows.Count;
                Assert.Equal(expected[i], rows.Count);
                Assert.True(kinds.Count >= 3, entryId + " 类型不足 3 种：" + kinds.Count);
                Assert.True(realms.Count >= 2, entryId + " 缺 requireRealmTier 分层");

                // 每律首条为定名技巧，其余同律技巧 id 全表唯一（由 TechniqueRosterTests 守）
                TechniqueRow head = TechniqueRoster.Find(tqIds[i]);
                Assert.True(!string.IsNullOrEmpty(head.Id), "缺技巧行 " + tqIds[i]);
                Assert.Equal(entryId, head.RequireEntryId);
                Assert.Contains(head, rows);

                foreach (TechniqueRow r in rows)
                {
                    string fxId = "px-tech-" + r.Id.Substring(3);
                    PxLayerSpec[] layers;
                    Assert.True(PxTechniqueTable.TryGet(r.Id, out layers), r.Id + " 不在技巧演出表");
                    Assert.Single(layers);
                    Assert.Equal(fxId, layers[0].Fx);
                    Assert.NotNull(PxEffects.MetaOf(fxId));
                    Assert.Equal("water", AbilityResolutionPlan.ForRow(r).Element);
                }

                AbilityDomainSpec spec = AbilityDomainRegistry.Get(entryId);
                Assert.NotNull(spec);
                Assert.Equal("dm_" + entryId, spec.TechniqueId);
                Assert.Equal("px-tech-dm_" + entryId, spec.FxId);
                Assert.Equal(6, spec.Gate);
                Assert.Equal(paletteKeys[i], spec.PaletteKey);
                Assert.NotNull(TechniqueDomainRule.ResolveSpec(entryId, 6));
                Assert.NotNull(PxEffects.MetaOf(spec.FxId));
            }
            Assert.Equal(55, total);
        }

        [Fact]
        public void Icons_Registered_ForAllNineWaterLaws()
        {
            for (int i = 137; i <= 145; i++)
            {
                string id = "sprite_" + i.ToString("000");
                Assert.True(AbilityIconDb.Has(id), "缺图标登记 " + id);
                Assert.Equal("ui/ability_icons/" + id, AbilityIconDb.GetPath(id));
            }
            Assert.True(AbilityIconDb.Has("sprite_146"));
            Assert.True(AbilityIconDb.Has("sprite_152"));
            Assert.True(AbilityIconDb.Has("sprite_153"));
            Assert.True(AbilityIconDb.Has("sprite_272"));
            Assert.True(AbilityIconDb.Has("sprite_273"));
            Assert.True(AbilityIconDb.Has("sprite_281"));
            Assert.True(AbilityIconDb.Has("sprite_291"));
        }
    }
}
#endif