#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 元素系第二支「水系」样板自检：水之九律 9 条（sprite_137..145 / water_law_01..09）。
    /// 覆盖：分支登记与归口、数据完整性与原创性、上下位（暂无水主 → 无上位）、本源基因映射、
    /// 亲和度/觉醒可抽、元素按分支解析（water）、9 条技巧行与特效表、9 条领域规格与色族。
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
            Assert.Equal(2, branches.Count);
            Assert.Equal("fire", branches[0].Id);
            Assert.Equal("water", branches[1].Id);
            Assert.Equal("水系", branches[1].NameZh);
            Assert.Equal("Water", branches[1].NameEn);
            Assert.NotNull(AbilityCodexBranches.Find(AbilitySeries.Element, "water"));
            Assert.Equal(9, AbilityCodexBranches.InBranch(branches[1]).Count);
            for (int i = 1; i <= 9; i++)
            {
                AbilityCodexEntry e = AbilityCodexDb.Get("sprite_" + (136 + i).ToString("000"));
                Assert.NotNull(e);
                Assert.Equal("water", AbilityCodexBranches.BranchIdOf(e));
                Assert.Equal("water_law_" + i.ToString("00"), e.ChainId);
                Assert.Equal(i, e.Tier);
                Assert.Equal("九律", e.Potential);
                Assert.Equal(ExpectedCostKinds[i - 1], e.CostKind);
            }
            Assert.Equal(136, AbilityCodexBranches.InBranch(branches[0]).Count);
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
            Assert.Equal(9, AbilityCodexDb.BySeries(AbilitySeries.Element).Count - 136);
        }

        [Fact]
        public void Hierarchy_WaterHasNoLordYet_NoSuperiorsNoSubordinates()
        {
            Assert.Null(AbilityHierarchy.RootOf(AbilitySeries.Element, "water"));
            AbilityCodexEntry fireLord = AbilityCodexDb.Get("sprite_136");
            for (int i = 137; i <= 145; i++)
            {
                string id = "sprite_" + i.ToString("000");
                Assert.Empty(AbilityHierarchy.DirectSuperiors(id));
                Assert.Empty(AbilityHierarchy.Superiors(id));
                Assert.Empty(AbilityHierarchy.DirectSubordinates(id));
                Assert.Empty(AbilityHierarchy.Subordinates(id));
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
                string gene = AbilityCodexGenes.EssenceGeneOf(e);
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
        public void Techniques_NineRows_OnePerLaw_WithWaterFxAndDomainSpec()
        {
            string[] tqIds =
            {
                "tq_yinlu", "tq_huiliu", "tq_shenshi", "tq_qianzhen", "tq_manchao",
                "tq_chenyuan", "tq_qingtian", "tq_huilan", "tq_guiyu"
            };
            string[] fxIds =
            {
                "px-tech-yinlu", "px-tech-huiliu", "px-tech-shenshi", "px-tech-qianzhen", "px-tech-manchao",
                "px-tech-chenyuan", "px-tech-qingtian", "px-tech-huilan", "px-tech-guiyu"
            };
            string[] paletteKeys = { "O", "P", "Q", "R", "S", "T", "U", "V", "W" };
            for (int i = 0; i < 9; i++)
            {
                string entryId = "sprite_" + (137 + i).ToString("000");
                TechniqueRow row = TechniqueRoster.Find(tqIds[i]);
                Assert.True(!string.IsNullOrEmpty(row.Id), "缺技巧行 " + tqIds[i]);
                Assert.Equal(entryId, row.RequireEntryId);
                Assert.False(row.IsDomain, "水系样板技巧不应占用真域技行");

                PxLayerSpec[] layers;
                Assert.True(PxTechniqueTable.TryGet(tqIds[i], out layers), tqIds[i] + " 不在技巧演出表");
                Assert.Single(layers);
                Assert.Equal(fxIds[i], layers[0].Fx);
                PxEffectMeta meta = PxEffects.MetaOf(fxIds[i]);
                Assert.NotNull(meta);

                AbilityDomainSpec spec = AbilityDomainRegistry.Get(entryId);
                Assert.NotNull(spec);
                Assert.False(spec.FromRoster);
                Assert.Equal("dm_" + entryId, spec.TechniqueId);
                Assert.Equal("px-tech-dm_" + entryId, spec.FxId);
                Assert.Equal(6, spec.Gate);
                Assert.Equal(paletteKeys[i], spec.PaletteKey);
                Assert.NotNull(TechniqueDomainRule.ResolveSpec(entryId, 6));
                Assert.NotNull(PxEffects.MetaOf(spec.FxId));
            }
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
            Assert.False(AbilityIconDb.Has("sprite_146"));
        }
    }
}
#endif