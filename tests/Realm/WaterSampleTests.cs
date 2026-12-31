#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 《水本源论篇章》最小样板自检：水主 1 条（sprite_146 / water_lord_01，主宰档）
    /// + 第一组同源超能「泉脉」（water_spring，sprite_147..152，六条并列独立，各自自带品质 A 级、封顶 6 阶）。
    /// 口径（自进化）：每条超能永久独立（泉眼/细涧/深潭/暗涌/江潮/沧海 各自独立，不互为进化阶段）；
    /// 进化 = 同一条超能自身当前阶位 +1，上限 = 条目自带品质对应封顶阶位；
    /// 水之九律彼此并列独立、各为独立单条目链、互不进化；水主统辖全体水系（九律 9 + 泉脉 6），不跨支统辖火系。
    /// </summary>
    public class WaterSampleTests
    {
        private const string LordId = "sprite_146";
        private const string FireLordId = "sprite_136";
        private static readonly string[] SpringChain =
        {
            "sprite_147", "sprite_148", "sprite_149", "sprite_150", "sprite_151", "sprite_152"
        };
        private static readonly string[] SpringNames = { "泉眼", "细涧", "深潭", "暗涌", "江潮", "沧海" };

        private static string RepoRoot()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "GameResources")) && Directory.Exists(Path.Combine(dir, "Code"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            return null;
        }

        // ---------------- 水主 ----------------
        [Fact]
        public void WaterLord_Data_IsComplete_AndLordMarked()
        {
            AbilityCodexEntry e = AbilityCodexDb.Get(LordId);
            Assert.NotNull(e);
            Assert.Equal("水主", e.Name);
            Assert.Equal("Water Lord", e.NameEn);
            Assert.Equal(AbilitySeries.Element, e.Series);
            Assert.Equal("water", AbilityCodexBranches.BranchIdOf(e));
            Assert.Equal("water_lord_01", e.ChainId);
            Assert.Equal("主宰", e.Quality);
            Assert.Equal(9, e.Tier);
            Assert.True(AbilityHierarchy.IsLordEntry(e));
            Assert.True(AbilityHierarchy.IsLordEntry(LordId));
            var chain = AbilityCodexDb.ByChain("water_lord_01");
            Assert.Single(chain);
            Assert.Equal("主宰", AbilityQuality.GradeOf(e));
            Assert.Equal("主宰", AbilityQuality.GradeOf(e, null));
            Assert.Equal("水主", AbilityQuality.ChainDisplayName("water_lord_01"));
            Assert.True(AbilityIconDb.Has(LordId));
            Assert.Equal("gene_ess_water_6", AbilityCodexGenes.PrimaryGeneOf(e));
            Assert.StartsWith("Water", e.Art);
            Assert.StartsWith("Water", e.SecondaryArt);
            Assert.True(Blue(e) > Red(e), "水主 Rgb 应为冷色");
            Assert.False(AbilityResolutionPlan.Build(e).Terrain);

            // 主超能觉醒品质可落任意 11 档，缺省回落静态「主宰」；封顶随持久化品质（不低于初始 9 阶）。
            foreach (string g in AbilityQuality.AllGradeCodes) Assert.Equal(g, AbilityQuality.GradeOf(e, g));
            Assert.Equal("主宰", AbilityQuality.GradeOf(e, null));
            Assert.Equal("主宰", AbilityQuality.GradeOf(e, "乱写"));
            Assert.Equal(11, AbilityQuality.CeilingTier(e, "主宰"));
            Assert.Equal(9, AbilityQuality.CeilingTier(e, "F"));
        }

        private static int Red(AbilityCodexEntry e) { return (int)(((uint)e.Rgb >> 16) & 255u); }
        private static int Blue(AbilityCodexEntry e) { return (int)((uint)e.Rgb & 255u); }

        // ---------------- 泉脉同源组（六条并列独立，各自品质 A） ----------------
        [Fact]
        public void SpringEntries_AreComplete_SixIndependentEntries_EachOwnQualityA()
        {
            var chain = AbilityCodexDb.ByChain("water_spring");
            Assert.Equal(6, chain.Count);
            Assert.Equal("泉脉", AbilityQuality.ChainDisplayName("water_spring"));
            for (int i = 0; i < 6; i++)
            {
                AbilityCodexEntry e = chain[i];
                Assert.Equal(SpringChain[i], e.Id);
                Assert.Equal(SpringNames[i], e.Name);
                Assert.Equal("water_spring", e.ChainId); // 同源分组标签
                Assert.Equal(i + 1, e.Tier);
                Assert.Equal(AbilitySeries.Element, e.Series);
                Assert.Equal("water", AbilityCodexBranches.BranchIdOf(e));
                Assert.Equal("A", e.Quality); // 品质显式落在每条条目上（沿用原链顶 Tier6 的 A 级分布）
                Assert.Equal("A", AbilityQuality.GradeOf(e));
                Assert.Equal(6, AbilityQuality.CeilingTier(e)); // A 级封顶 6 阶
                Assert.Equal(i + 1, AbilityQuality.CurrentTier(e, 0)); // 旧档缺省取条目初始阶位
                Assert.Equal(AbilityQuality.CurrentTier(e, 0), e.Tier);
                Assert.StartsWith("Water", e.Art);
                Assert.StartsWith("Water", e.SecondaryArt);
                Assert.True(Blue(e) > Red(e), e.Id + " Rgb 应为冷色");
                Assert.False(string.IsNullOrEmpty(e.Mechanism));
                Assert.False(string.IsNullOrEmpty(e.Scene));
                Assert.False(string.IsNullOrEmpty(e.CostText));
                Assert.False(string.IsNullOrEmpty(e.Counter));
                Assert.False(string.IsNullOrEmpty(e.Note));
                Assert.InRange(e.Appraisal.Length, 15, 45);
                Assert.Equal("gene_ess_water_" + (i + 1), AbilityCodexGenes.PrimaryGeneOf(e)); // Tier1~6 按阶映射本源基因 1→6
                Assert.True(AbilityIconDb.Has(e.Id));
            }
            // 水系 145 条（九律 9 + 水主 1 + 同源超能 135）与火系 145 条、雷系 145 条合为 435 条。
            Assert.Equal(435, AbilityCodexDb.Count);
            Assert.Equal(435, AbilityCodexDb.BySeries(AbilitySeries.Element).Count);
        }

        // ---------------- 统辖：水主统辖全水系，同源并列无上下位 ----------------
        [Fact]
        public void Hierarchy_WaterLordGovernsAll144WaterEntries()
        {
            AbilityCodexEntry waterLord = AbilityHierarchy.RootOf(AbilitySeries.Element, "water");
            Assert.NotNull(waterLord);
            Assert.Equal(LordId, waterLord.Id);
            Assert.Empty(AbilityHierarchy.DirectSuperiors(LordId));
            Assert.Empty(AbilityHierarchy.Superiors(LordId));
            Assert.Equal(FireLordId, AbilityHierarchy.RootOf(AbilitySeries.Element, "fire").Id);

            var subs = AbilityHierarchy.Subordinates(LordId);
            Assert.Equal(144, subs.Count); // 九律 9 + 水主以外的水系同源 135（120 铺量 + 驭水链 9）
            foreach (AbilityCodexEntry s in subs) Assert.Equal("water", AbilityCodexBranches.BranchIdOf(s));
            foreach (int i in new[] { 137, 138, 139, 140, 141, 142, 143, 144, 145, 147, 148, 149, 150, 151, 152 })
                Assert.Contains(AbilityHierarchy.Subordinates(LordId), x => x.Id == "sprite_" + i.ToString("000"));

            // 不跨支：火系 144 条下位不受影响，火主统辖集合不含任何水系条目。
            var fireSubs = AbilityHierarchy.Subordinates(FireLordId);
            Assert.Equal(144, fireSubs.Count);
            foreach (AbilityCodexEntry s in fireSubs) Assert.Equal("fire", AbilityCodexBranches.BranchIdOf(s));
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                if (AbilityCodexBranches.BranchIdOf(e) == "water")
                {
                    Assert.False(AbilityHierarchy.IsSubordinate(FireLordId, e.Id), e.Id);
                    Assert.False(AbilityHierarchy.IsSubordinate(e.Id, FireLordId), e.Id);
                }
                else if (e.Id != FireLordId)
                    Assert.False(AbilityHierarchy.IsSubordinate(LordId, e.Id), e.Id);
            }
        }

        [Fact]
        public void SpringEntries_AreIndependent_NotEvolutionStages_AllGovernedByWaterLord()
        {
            for (int i = 0; i < 6; i++)
            {
                string id = SpringChain[i];
                // 六条各自独立：唯一上级 = 水主；自身不统辖任何条目（泉眼不再“进化成”细涧）。
                var directSup = AbilityHierarchy.DirectSuperiors(id);
                Assert.Single(directSup);
                Assert.Equal(LordId, directSup[0].Id);
                var sup = AbilityHierarchy.Superiors(id);
                Assert.Single(sup);
                Assert.Equal(LordId, sup[0].Id);
                Assert.Empty(AbilityHierarchy.DirectSubordinates(id));
                Assert.Empty(AbilityHierarchy.Subordinates(id));
                foreach (string sibling in SpringChain)
                {
                    if (sibling == id) continue;
                    Assert.False(AbilityHierarchy.IsSuperior(sibling, id), sibling + " 不应统辖 " + id);
                    Assert.False(AbilityHierarchy.IsSubordinate(sibling, id), sibling + " 不应为 " + id + " 的下级");
                }
            }
            Assert.Equal("所属：水主", AbilityHierarchy.SummaryLine("sprite_152"));
            Assert.Equal("所属：水主", AbilityHierarchy.SummaryLine("sprite_151"));
            Assert.Equal("所属：水主", AbilityHierarchy.SummaryLine("sprite_147"));
            Assert.Equal("统辖：144 条本系超能", AbilityHierarchy.SummaryLine(LordId));
        }

        [Fact]
        public void WaterNineLaws_AreParallel_NotEvolvableIntoEachOther_AndNotSubordinateToSpringChain()
        {
            // 九律彼此并列：两两之间无上下位关系、链 Id 各不相同、互不属同链。
            var lawIds = new HashSet<string>();
            for (int i = 137; i <= 145; i++) lawIds.Add("sprite_" + i.ToString("000"));
            foreach (string a in lawIds)
            {
                AbilityCodexEntry ea = AbilityCodexDb.Get(a);
                Assert.StartsWith("water_law_", ea.ChainId);
                foreach (string b in lawIds)
                {
                    if (a == b) continue;
                    Assert.False(AbilityHierarchy.IsSuperior(a, b), a + " 不应为 " + b + " 的上级");
                    Assert.False(AbilityHierarchy.IsSubordinate(a, b), a + " 不应为 " + b + " 的下级");
                }
                // 九律与泉脉传承链互不隶属、互不进化。
                foreach (string s in SpringChain)
                {
                    Assert.False(AbilityHierarchy.IsSuperior(a, s), a + " 不应为传承链 " + s + " 的上级");
                    Assert.False(AbilityHierarchy.IsSubordinate(a, s), a + " 不应为传承链 " + s + " 的下级");
                    Assert.False(AbilityHierarchy.IsSuperior(s, a));
                    Assert.False(AbilityHierarchy.IsSubordinate(s, a));
                }
                // 九律是单条目链：无同链统辖，唯一上级 = 水主（Tier 只是初始强度档位，不代表承用先后）。
                Assert.Single(AbilityHierarchy.DirectSuperiors(a));
                Assert.Equal(LordId, AbilityHierarchy.DirectSuperiors(a)[0].Id);
                Assert.Empty(AbilityHierarchy.DirectSubordinates(a));
            }
        }

        // ---------------- 觉醒池/亲和 ----------------
        [Fact]
        public void Affinity_WaterLordEntersOnlyViaWaterAffinity_AndIsRarerThanSSS()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var water = new List<string> { "gene_cell_division", "gene_ess_water_1" };
            var fire = new List<string> { "gene_cell_division", "gene_ess_fire_1" };
            Assert.Equal(0f, AbilityAffinityRules.WeightOf(lord, fire, 11));
            Assert.Equal(0f, AbilityAffinityRules.WeightOf(lord, new List<string>(), 11));
            Assert.True(AbilityAffinityRules.HasSeriesAffinity(water, AbilityCodexGenes.PrimaryGeneOf(lord)));
            Assert.False(AbilityAffinityRules.HasSeriesAffinity(fire, AbilityCodexGenes.PrimaryGeneOf(lord)));
            float wLord = AbilityAffinityRules.WeightOf(lord, water, 1);
            Assert.Equal(AbilityQuality.RarityWeightForGrade("主宰") * 2.2f, wLord, 4);
            AbilityCodexEntry sea = AbilityCodexDb.Get("sprite_152"); // 水篇样板 A 级
            float wA = AbilityAffinityRules.WeightOf(sea, water, 1);
            Assert.True(wLord < wA, "水主应比 A 级同源条目更稀有");
        }

        // ---------------- 技巧库/技巧行 ----------------
        [Fact]
        public void TechniqueLibrary_WaterLordGetsAll499WaterTechniques_AndNoFire()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var list = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(lord, TechniqueRoster.All, list);
            Assert.Equal(499, list.Count); // 水之九律 55 + 泉脉链 24 + 同源超能 415 + 水主御水 5
            Assert.Equal(1444, TechniqueRoster.All.Length); // 火 483 + 水 499 + 雷 462
            var entries = new HashSet<string>();
            int lordOwn = 0;
            foreach (TechniqueRow d in list)
            {
                AbilityCodexEntry src = AbilityCodexDb.Get(d.RequireEntryId);
                Assert.NotNull(src);
                Assert.Equal("water", AbilityCodexBranches.BranchIdOf(src));
                if (d.RequireEntryId == LordId) lordOwn++;
                Assert.Equal("water", AbilityResolutionPlan.ForRow(d).Element);
                entries.Add(d.RequireEntryId);
            }
            Assert.Equal(145, entries.Count); // 9 九律 + 135 同源超能 + 水主自身
            Assert.Equal(5, lordOwn); // 水主·御水直控技巧组 5 条（只挂水主自身）
            foreach (int i in new[] { 137, 138, 139, 140, 141, 142, 143, 144, 145, 147, 148, 149, 150, 151, 152 })
                Assert.Contains("sprite_" + i.ToString("000"), entries);
            Assert.False(TechniqueLibrary.EntryAllowsTechnique(lord, "sprite_001"));
            Assert.False(TechniqueLibrary.EntryAllowsTechnique(AbilityCodexDb.Get(FireLordId), "sprite_147"));

            // 水主御水直控行恰 5 条、全部 RequireEntryId = 水主自身，且全是御水组 id
            var ownRows = new List<TechniqueRow>();
            foreach (TechniqueRow row in TechniqueRoster.All) if (row.RequireEntryId == LordId) ownRows.Add(row);
            Assert.Equal(5, ownRows.Count);
            foreach (TechniqueRow row in ownRows)
            {
                Assert.StartsWith("tq_shuizhu_", row.Id);
                Assert.Equal("water", AbilityResolutionPlan.ForRow(row).Element);
                Assert.False(row.IsDomain, row.Id + " 御水组不应占用真域技行");
            }
        }

        [Fact]
        public void SpringChain_Techniques_24Rows_4PerEntry_DensityAndVariety()
        {
            int total = 0;
            for (int i = 0; i < 6; i++)
            {
                string entryId = SpringChain[i];
                var rows = new List<TechniqueRow>();
                foreach (TechniqueRow r in TechniqueRoster.All) if (r.RequireEntryId == entryId) rows.Add(r);
                Assert.Equal(4, rows.Count); // A 级配招密度 4 条/超能（与火系 126 条同口径）
                total += rows.Count;
                var kinds = new HashSet<TechniqueId>();
                var realms = new HashSet<int>();
                foreach (TechniqueRow r in rows)
                {
                    Assert.StartsWith("tq_", r.Id);
                    Assert.False(r.IsDomain, r.Id + " 水系技巧不应占用真域技行");
                    Assert.NotEqual(AbilityEffectKind.Terrain, r.EffectKind);
                    Assert.Equal(i + 1, r.Tier);
                    Assert.True(r.RequireRealmTier >= i + 1);
                    Assert.Equal("water", AbilityResolutionPlan.ForRow(r).Element);
                    kinds.Add(r.Kind);
                    realms.Add(r.RequireRealmTier);

                    PxLayerSpec[] layers;
                    Assert.True(PxTechniqueTable.TryGet(r.Id, out layers), r.Id + " 不在技巧演出表");
                    Assert.Single(layers);
                    Assert.Equal("px-tech-" + r.Id.Substring(3), layers[0].Fx);
                    Assert.NotNull(PxEffects.MetaOf(layers[0].Fx));
                    Assert.True(Blue((int)r.Rgb) > Red((int)r.Rgb), r.Id + " Rgb 应为冷色");
                }
                Assert.True(kinds.Count >= 3, entryId + " 技巧类型不足 3 种：" + kinds.Count);
                Assert.True(realms.Count >= 2, entryId + " 缺 requireRealmTier 分层");
            }
            Assert.Equal(24, total);

            // 全名册技巧 id 唯一。
            var ids = new HashSet<string>();
            foreach (TechniqueRow r in TechniqueRoster.All) Assert.True(ids.Add(r.Id), "重复技巧 id：" + r.Id);
            Assert.Equal(1444, ids.Count);
        }

        private static int Red(int rgb) { return (rgb >> 16) & 255; }
        private static int Blue(int rgb) { return rgb & 255; }

        // ---------------- 领域规格 ----------------
        [Fact]
        public void Domains_SevenNewSpecs_SyntheticGate6_ColdPalette_AndResolved()
        {
            string[] expect = { "sprite_146", "sprite_147", "sprite_148", "sprite_149", "sprite_150", "sprite_151", "sprite_152" };
            string[] palettes = { "W", "O", "P", "Q", "R", "S", "U" };
            foreach (string id in expect)
            {
                AbilityDomainSpec spec = AbilityDomainRegistry.Get(id);
                Assert.NotNull(spec);
                Assert.Equal(id, spec.EntryId);
                Assert.Equal("dm_" + id, spec.TechniqueId);
                Assert.Equal("px-tech-dm_" + id, spec.FxId);
                Assert.Equal(6, spec.Gate);
                Assert.InRange(spec.RadiusTiles, 4.5f, 7f);
                Assert.False(string.IsNullOrEmpty(spec.DomainNameZh));
                Assert.False(string.IsNullOrEmpty(spec.ThemeNote));
                Assert.Equal(palettes[Array.IndexOf(expect, id)], spec.PaletteKey); // 复用 O~W 冷色族
                Assert.NotNull(TechniqueDomainRule.ResolveSpec(id, 6));
                Assert.Null(TechniqueDomainRule.ResolveSpec(id, 5));
                Assert.NotNull(PxEffects.MetaOf(spec.FxId));
            }
            // 水主优先自身领域（不是下位九律的领域）。
            AbilityDomainSpec lordSpec = TechniqueDomainRule.ResolveSpec(LordId, 9);
            Assert.NotNull(lordSpec);
            Assert.Equal("dm_sprite_146", lordSpec.TechniqueId);
        }

        // ---------------- 图标 ----------------
        [Fact]
        public void Icons_Registered_ForWaterLordAndSpringChain()
        {
            for (int i = 146; i <= 152; i++)
            {
                string id = "sprite_" + i.ToString("000");
                Assert.True(AbilityIconDb.Has(id), "缺图标登记 " + id);
                Assert.Equal("ui/ability_icons/" + id, AbilityIconDb.GetPath(id));
                string file = Path.Combine(RepoRoot(), "GameResources", "ui", "ability_icons", id + ".png");
                Assert.True(File.Exists(file), "缺图标 PNG：" + file);
            }
            Assert.True(AbilityIconDb.Has("sprite_153"));
            Assert.True(AbilityIconDb.Has("sprite_272"));
            Assert.True(AbilityIconDb.Has("sprite_273"));
            Assert.True(AbilityIconDb.Has("sprite_281"));
            Assert.True(AbilityIconDb.Has("sprite_291"));
        }

        // ---------------- 篇章/注释口径守卫 ----------------
        [Fact]
        public void Doctrine_NineLawsAreParallel_CommentsAndChapterSaySo()
        {
            string root = RepoRoot();
            Assert.False(string.IsNullOrEmpty(root));
            string doc = File.ReadAllText(Path.Combine(root, "docs", "水本源论篇章.md"));
            Assert.Contains("并列", doc);
            Assert.Contains("互不隶属", doc);
            Assert.DoesNotContain("一阶一律", doc);
            Assert.DoesNotContain("由浅入深", doc);
            Assert.DoesNotContain("低阶可进化到高阶", doc);
            // 自进化口径：每条超能皆可自身在品质上限内逐阶进化；同源条目只是并列独立超能。
            Assert.Contains("自进化", doc);
            Assert.Contains("品质", doc);
            Assert.DoesNotContain("同链 Tier+1 进阶", doc);
            Assert.DoesNotContain("同链 Tier+1 进化", doc);

            string data = File.ReadAllText(Path.Combine(root, "Code", "Realm", "AbilityCodex", "AbilityCodexData.Element.Water.cs"));
            Assert.DoesNotContain("一阶一律", data);
            Assert.DoesNotContain("完整的承用链", data);
            Assert.Contains("彼此并列", data);
        }
    }
}
#endif