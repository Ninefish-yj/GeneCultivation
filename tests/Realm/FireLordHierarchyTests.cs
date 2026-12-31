#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 主超能「火主」(sprite_136)/「水主」(sprite_146) 与统辖模型自检（自进化口径）：
    /// 品质第 11 档「主宰」、主超能觉醒品质随机（F..SSS/九律/主宰）、
    /// 统辖只有一层：火/水/雷三主各统辖本系 144 条，互不跨支；
    /// 同源条目彼此并列独立、不再互为上下位；技巧库走统辖关系（火主=全部 483 条火系技巧；水主=全部 499 条水系技巧；雷主=全部 462 条雷系技巧；普通条目只列自身）。
    /// </summary>
    public class FireLordHierarchyTests
    {
        private const string LordId = "sprite_136";
        private const string WaterLordId = "sprite_146";
        private const string ThunderLordId = "sprite_290";

        [Fact]
        public void FireLord_Data_IsComplete_AndLordMarked()
        {
            AbilityCodexEntry e = AbilityCodexDb.Get(LordId);
            Assert.NotNull(e);
            Assert.Equal("火主", e.Name);
            Assert.Equal("Fire Lord", e.NameEn);
            Assert.Equal(AbilitySeries.Element, e.Series);
            Assert.Equal("fire_lord_01", e.ChainId);
            Assert.Equal("主宰", e.Quality);
            Assert.True(AbilityHierarchy.IsLordEntry(e));
            Assert.True(AbilityHierarchy.IsLordChain("fire_lord_01"));
            Assert.True(AbilityHierarchy.IsLordEntry(LordId));
            Assert.False(AbilityHierarchy.IsLordEntry("fire_law_01"));
            var chain = AbilityCodexDb.ByChain("fire_lord_01");
            Assert.Single(chain);
            Assert.Equal("主宰", AbilityQuality.GradeOf(e));
            Assert.Equal("主宰", AbilityQuality.QualityLabel(e).Substring(3));
            Assert.Equal("火主", AbilityQuality.ChainDisplayName("fire_lord_01"));
            Assert.True(AbilityIconDb.Has(LordId));
            Assert.Equal(AbilityIconDb.RelDir + LordId, AbilityIconDb.GetPath(LordId));
            Assert.StartsWith("gene_ess_fire_", AbilityCodexGenes.PrimaryGeneOf(e));
        }

        [Fact]
        public void OverlordGrade_IsEleventhTier_WithMaxGrowthAndLocalization()
        {
            Assert.Equal(11, AbilityQuality.MaxGradeIndex);
            Assert.Equal(11, AbilityQuality.MaxTier);
            Assert.Equal("主宰", AbilityQuality.GradeOfTier(11));
            Assert.Equal("—", AbilityQuality.GradeOfTier(12));
            Assert.Equal(11, AbilityQuality.GradeIndexOf("主宰"));
            Assert.Equal(11, AbilityQuality.GradeIndexOf("11"));
            Assert.Equal(11, AbilityQuality.GradeIndexOf("主宰级"));
            Assert.Equal("proto_quality_11", AbilityQuality.LocalizationKey("主宰"));
            Assert.Equal("主宰", AbilityQuality.QualityName("主宰"));
            Assert.Equal("主宰", AbilityQuality.NormalizeGrade("主宰"));
            Assert.Null(AbilityQuality.NormalizeGrade("不存在"));

            // 成长/进化加成按最高档：严格高于九律与 SSS。
            Assert.True(AbilityQuality.GrowthFactorForGrade("主宰") > AbilityQuality.GrowthFactorForGrade("九律"));
            Assert.True(AbilityQuality.GrowthFactorForGrade("九律") > AbilityQuality.GrowthFactorForGrade("SSS"));
            Assert.True(AbilityQuality.EvolutionChanceBonus("主宰") > AbilityQuality.EvolutionChanceBonus("九律"));
            Assert.True(AbilityQuality.EvolutionChanceMul(Make("x", "主宰")) > AbilityQuality.EvolutionChanceMul(Make("x", "九律")));
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") <= AbilityQuality.GateDiscountFactor("九律"));
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") >= 0.5f);
            Assert.True(AbilityQuality.RarityWeightForGrade("主宰") < AbilityQuality.RarityWeightForGrade("九律"));
        }

        [Fact]
        public void LordQualityStored_PerUnitOverride_AndNormalEntriesUseOwnQuality()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            // 单位觉醒落定的品质覆盖条目静态「主宰」；缺省/非法回落静态值（旧存档兼容）。
            foreach (string g in new[] { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" })
            {
                Assert.Equal(g, AbilityQuality.GradeOf(lord, g));
                Assert.Equal("品质：" + g, AbilityQuality.QualityLabel(lord, g));
            }
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, null));
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, ""));
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, "乱写"));
            Assert.Equal("S", AbilityQuality.GradeOf(lord, "s")); // 大小写规范化
            Assert.True(AbilityQuality.GrowthFactor(lord, "主宰") > AbilityQuality.GrowthFactor(lord, "九律"));
            Assert.True(AbilityQuality.GrowthFactor(lord, "九律") > AbilityQuality.GrowthFactor(lord, "S"));

            // 主超能封顶随持久化品质（不低于初始 9 阶）：F/SSS→9、九律→10、主宰→11。
            Assert.Equal(9, AbilityQuality.CeilingTier(lord, "F"));
            Assert.Equal(9, AbilityQuality.CeilingTier(lord, "SSS"));
            Assert.Equal(10, AbilityQuality.CeilingTier(lord, "九律"));
            Assert.Equal(11, AbilityQuality.CeilingTier(lord, "主宰"));

            // 普通超能品质恒取条目自带（忽略持久化品质）。
            AbilityCodexEntry normal = AbilityCodexDb.ByChain("fire_lampwick")[0];
            Assert.Equal("E", AbilityQuality.GradeOf(normal));
            Assert.Equal("E", AbilityQuality.GradeOf(normal, "主宰"));
            Assert.Equal("E", AbilityQuality.GradeOf(normal, "S"));
        }

        [Fact]
        public void RollAwakenGrade_CanHitAllElevenGrades_IncludingNinefoldAndOverlord()
        {
            var seen = new HashSet<string>();
            const int N = 200000;
            for (int i = 0; i < N; i++)
            {
                string g = AbilityQuality.RollAwakenGrade((i + 0.5f) / N);
                Assert.True(AbilityQuality.GradeIndexOf(g) >= 1 && AbilityQuality.GradeIndexOf(g) <= 11);
                Assert.NotEqual("—", g);
                seen.Add(g);
            }
            foreach (string g in AbilityQuality.AllGradeCodes) Assert.Contains(g, seen);
            Assert.Contains("九律", seen);
            Assert.Contains("主宰", seen);

            // 边界：0 → F，接近 1 → 主宰。
            Assert.Equal("F", AbilityQuality.RollAwakenGrade(0f));
            Assert.Equal("主宰", AbilityQuality.RollAwakenGrade(0.9999999f));

            // 分布权重：落段宽度与 RarityByGrade 成比例（九律/主宰极稀有）。
            float total = AbilityQuality.AwakenGradeTotalWeight();
            Assert.Equal(AbilityQuality.RarityWeightForGrade("主宰") / total, P("主宰"), 4);
            Assert.Equal(AbilityQuality.RarityWeightForGrade("九律") / total, P("九律"), 4);
            Assert.Equal(AbilityQuality.RarityWeightForGrade("F") / total, P("F"), 4);
            Assert.True(P("主宰") < P("九律"));
            Assert.True(P("九律") < P("SSS"));
        }

        /// <summary>某档位在 [0,1) 均匀 roll 下的概率（按 RollAwakenGrade 的累积段精确计）。</summary>
        private static float P(string pGrade)
        {
            int want = AbilityQuality.GradeIndexOf(pGrade);
            float total = AbilityQuality.AwakenGradeTotalWeight();
            float acc = 0f;
            float before = 0f;
            for (int i = 1; i <= AbilityQuality.MaxGradeIndex; i++)
            {
                string code = AbilityQuality.GradeOfTier(i);
                float w = AbilityQuality.AwakenGradeWeight(code);
                if (i == want) { before = acc; acc += w; break; }
                acc += w;
            }
            float lo = before / total, hi = acc / total;
            int n = 50000, hit = 0;
            for (int k = 0; k < n; k++)
            {
                float r = (k + 0.5f) / n;
                if (r >= lo && r < hi) hit++;
            }
            Assert.Equal((hi - lo), (float)hit / n, 4);
            return hi - lo;
        }

        private static AbilityCodexEntry Make(string pId, string pGrade)
        {
            return new AbilityCodexEntry(pId, pId, pId, AbilitySeries.Element, 1,
                AbilityCostKind.None, 0f, AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "a", "b", 0xFF0000, 1f, 1f, 1f, "", 0f, false,
                "", "", "", "", "", null, pGrade, "single_" + pGrade);
        }

        [Fact]
        public void Hierarchy_FireLordGovernsAll135FireEntries_WaterLordGovernsAll144WaterEntries()
        {
            AbilityCodexEntry root = AbilityHierarchy.RootOf(AbilitySeries.Element);
            Assert.NotNull(root);
            Assert.Equal(LordId, root.Id);
            Assert.Empty(AbilityHierarchy.DirectSuperiors(LordId));
            Assert.Empty(AbilityHierarchy.Superiors(LordId));

            var subs = AbilityHierarchy.Subordinates(LordId);
            Assert.Equal(144, subs.Count);
            Assert.Equal(144, AbilityHierarchy.DirectSubordinates(LordId).Count);
            var set = new HashSet<string>();
            foreach (AbilityCodexEntry s in subs) set.Add(s.Id);
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                bool fire = AbilityCodexBranches.BranchIdOf(e) == "fire";
                bool thunder = AbilityCodexBranches.BranchIdOf(e) == "thunder";
                if (!fire)
                {
                    // 水系由水主、雷系由雷主统辖：不归火主统辖；除主超能自身外每条都归属本支主超能。
                    Assert.DoesNotContain(e.Id, set);
                    Assert.False(AbilityHierarchy.IsSubordinate(LordId, e.Id), e.Id);
                    Assert.False(AbilityHierarchy.IsSubordinate(e.Id, LordId));
                    string lord = thunder ? ThunderLordId : WaterLordId;
                    if (e.Id == lord)
                    {
                        Assert.Empty(AbilityHierarchy.DirectSuperiors(lord));
                        Assert.Empty(AbilityHierarchy.Superiors(lord));
                        continue;
                    }
                    Assert.Equal(lord, AbilityHierarchy.DirectSuperiors(e.Id)[0].Id);
                    Assert.Contains(AbilityHierarchy.Superiors(e.Id), x => x.Id == lord);
                    continue;
                }
                if (e.Id == LordId) { Assert.DoesNotContain(LordId, set); continue; }
                Assert.Contains(e.Id, set);
                Assert.True(AbilityHierarchy.IsSubordinate(LordId, e.Id), e.Id);
                Assert.False(AbilityHierarchy.IsSubordinate(e.Id, LordId));
                Assert.False(AbilityHierarchy.IsDirectSubordinate(e.Id, LordId));
                // 火系 136 条都有归属：非主超能均以火主为唯一上级。
                Assert.Single(AbilityHierarchy.Superiors(e.Id));
                Assert.Equal(LordId, AbilityHierarchy.Superiors(e.Id)[0].Id);
            }
            for (int i = 1; i <= 9; i++)
                Assert.Contains("sprite_" + i.ToString("000"), set);
            Assert.Equal(WaterLordId, AbilityHierarchy.RootOf(AbilitySeries.Element, "water").Id);
            Assert.Equal(ThunderLordId, AbilityHierarchy.RootOf(AbilitySeries.Element, "thunder").Id);
            Assert.Equal(LordId, AbilityHierarchy.RootOf(AbilitySeries.Element, "fire").Id);
            Assert.Equal(144, AbilityHierarchy.Subordinates(WaterLordId).Count); // 水之九律 9 + 同源超能 135
            Assert.Equal(144, AbilityHierarchy.Subordinates(ThunderLordId).Count); // 雷系 145 条含雷主，统辖 144 条
            Assert.Equal(435, AbilityHierarchy.EntryCount);
            Assert.Equal(435, AbilityCodexDb.All.Count);
        }

        [Fact]
        public void Hierarchy_OnlyLordGoverns_SameOriginEntriesAreParallel_NoTierRanking()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                if (AbilityHierarchy.IsLordEntry(e)) continue;
                string branchLord = AbilityCodexBranches.BranchIdOf(e) == "water" ? WaterLordId
                    : AbilityCodexBranches.BranchIdOf(e) == "thunder" ? ThunderLordId : LordId;

                // 普通超能：唯一上级 = 本支主超能（不再看同源组 Tier 高低）；自身不统辖任何条目。
                var directSup = AbilityHierarchy.DirectSuperiors(e.Id);
                Assert.Single(directSup);
                Assert.Equal(branchLord, directSup[0].Id);
                var sup = AbilityHierarchy.Superiors(e.Id);
                Assert.Single(sup);
                Assert.Equal(branchLord, sup[0].Id);
                Assert.Empty(AbilityHierarchy.DirectSubordinates(e.Id));
                Assert.Empty(AbilityHierarchy.Subordinates(e.Id));

                // 同源组内的其他条目与它无任何统辖关系（同源并列独立，不再互为进化阶段）。
                foreach (AbilityCodexEntry other in AbilityCodexDb.ByChain(e.ChainKey))
                {
                    if (other.Id == e.Id) continue;
                    Assert.False(AbilityHierarchy.IsSuperior(other.Id, e.Id), other.Id + " 不应统辖 " + e.Id);
                    Assert.False(AbilityHierarchy.IsSuperior(e.Id, other.Id), e.Id + " 不应统辖 " + other.Id);
                    Assert.False(AbilityHierarchy.IsSubordinate(other.Id, e.Id));
                    Assert.False(AbilityHierarchy.IsSubordinate(e.Id, other.Id));
                }
            }

            // 两系九律各 9 条：彼此并列独立、单链自成一体，唯一上级只为本支主超能。
            for (int i = 1; i <= 9; i++)
            {
                string lid = "sprite_" + i.ToString("000");
                Assert.Empty(AbilityHierarchy.DirectSubordinates(lid));
                Assert.Empty(AbilityHierarchy.Subordinates(lid));
                var sup = AbilityHierarchy.DirectSuperiors(lid);
                Assert.Single(sup);
                Assert.Equal(LordId, sup[0].Id);
                Assert.True(AbilityHierarchy.IsSubordinate(LordId, lid));
            }
            for (int i = 137; i <= 145; i++)
            {
                string lid = "sprite_" + i.ToString("000");
                Assert.Empty(AbilityHierarchy.DirectSubordinates(lid));
                Assert.Empty(AbilityHierarchy.Subordinates(lid));
                var sup = AbilityHierarchy.DirectSuperiors(lid);
                Assert.Single(sup);
                Assert.Equal(WaterLordId, sup[0].Id);
                Assert.True(AbilityHierarchy.IsSubordinate(WaterLordId, lid));
            }
        }

        [Fact]
        public void Hierarchy_IsAcyclic_Irreflexive_AndConsistent()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.All)
            {
                Assert.DoesNotContain(AbilityHierarchy.DirectSuperiors(e.Id), x => x.Id == e.Id);
                Assert.DoesNotContain(AbilityHierarchy.DirectSubordinates(e.Id), x => x.Id == e.Id);
                Assert.DoesNotContain(AbilityHierarchy.Superiors(e.Id), x => x.Id == e.Id);
                Assert.DoesNotContain(AbilityHierarchy.Subordinates(e.Id), x => x.Id == e.Id);
                Assert.False(AbilityHierarchy.IsSuperior(e.Id, e.Id));
                Assert.False(AbilityHierarchy.IsSubordinate(e.Id, e.Id));

                foreach (AbilityCodexEntry s in AbilityHierarchy.DirectSuperiors(e.Id))
                {
                    Assert.Contains(AbilityHierarchy.DirectSubordinates(s.Id), x => x.Id == e.Id);
                    Assert.Contains(AbilityHierarchy.Subordinates(s.Id), x => x.Id == e.Id);
                    Assert.Contains(AbilityHierarchy.Superiors(e.Id), x => x.Id == s.Id);
                }
                foreach (AbilityCodexEntry s in AbilityHierarchy.Superiors(e.Id))
                {
                    Assert.Contains(AbilityHierarchy.Subordinates(s.Id), x => x.Id == e.Id);
                    Assert.True(AbilityHierarchy.IsSuperior(s.Id, e.Id));
                    Assert.False(AbilityHierarchy.IsSuperior(e.Id, s.Id));
                    Assert.DoesNotContain(AbilityHierarchy.Superiors(s.Id), x => x.Id == e.Id);
                }
                foreach (AbilityCodexEntry s in AbilityHierarchy.DirectSuperiors(e.Id))
                    Assert.Contains(AbilityHierarchy.Superiors(e.Id), x => x.Id == s.Id);
                foreach (AbilityCodexEntry s in AbilityHierarchy.DirectSubordinates(e.Id))
                    Assert.Contains(AbilityHierarchy.Subordinates(e.Id), x => x.Id == s.Id);

                // 除主超能外，唯一直接上级必为本支主超能。
                if (!AbilityHierarchy.IsLordEntry(e))
                {
                    string branchLord = AbilityCodexBranches.BranchIdOf(e) == "water" ? WaterLordId
                    : AbilityCodexBranches.BranchIdOf(e) == "thunder" ? ThunderLordId : LordId;
                    foreach (AbilityCodexEntry sup in AbilityHierarchy.DirectSuperiors(e.Id))
                        Assert.Equal(branchLord, sup.Id);
                }
            }
            // 文案按新口径：统辖/所属（不再是上位/下位）。
            Assert.Equal("统辖：144 条本系超能", AbilityHierarchy.SummaryLine(LordId));
            Assert.Equal("统辖：144 条本系超能", AbilityHierarchy.SummaryLine(WaterLordId));
            Assert.Equal("统辖：144 条本系超能", AbilityHierarchy.SummaryLine(ThunderLordId));
            Assert.Equal("所属：火主", AbilityHierarchy.SummaryLine("sprite_135"));
            Assert.Equal("所属：水主", AbilityHierarchy.SummaryLine("sprite_152"));
            Assert.Equal("所属：水主", AbilityHierarchy.SummaryLine("sprite_151"));
            Assert.Equal("所属：火主", AbilityHierarchy.SummaryLine("sprite_014"));
        }

        [Fact]
        public void AwakeningPool_FireLordEntersOnlyViaFireAffinity_AndIsRarerThanSSS()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var none = new List<string> { "gene_cell_division" };
            var fire = new List<string> { "gene_cell_division", "gene_ess_fire_1" };
            // 非火系路径（未解锁任何火本源基因）抽不到火主。
            Assert.Equal(0f, AbilityAffinityRules.WeightOf(lord, none, 1));
            Assert.Equal(0f, AbilityAffinityRules.WeightOf(lord, new List<string>(), 11));
            Assert.False(AbilityAffinityRules.HasSeriesAffinity(none, AbilityCodexGenes.PrimaryGeneOf(lord)));
            // 火系路径可命中：权重 = 主宰档最稀有值 × 本源亲和 2.2。
            Assert.True(AbilityAffinityRules.HasSeriesAffinity(fire, AbilityCodexGenes.PrimaryGeneOf(lord)));
            float wLord = AbilityAffinityRules.WeightOf(lord, fire, 1);
            Assert.Equal(AbilityQuality.RarityWeightForGrade("主宰") * 2.2f, wLord, 4);
            Assert.True(wLord > 0f);
            // 比 SSS 条目还稀有（同路径下）。
            AbilityCodexEntry sssEntry = AbilityCodexDb.Get("sprite_135");
            float wSss = AbilityAffinityRules.WeightOf(sssEntry, fire, 1);
            Assert.True(wLord < wSss);
            // 普通条目照旧：本源亲和权重翻 2.2 倍。
            Assert.Equal(2.2f, AbilityAffinityRules.WeightOf(sssEntry, fire, 9) / AbilityAffinityRules.WeightOf(sssEntry, none, 9), 3);
        }

        [Fact]
        public void TechniqueLibrary_LordGetsAll483FireTechniques_NormalEntriesUnchanged()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var list = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(lord, TechniqueRoster.All, list);
            Assert.Equal(483, list.Count);
            Assert.Equal(1444, TechniqueRoster.All.Length); // 火 483（旧 438 + 驭火链 45）+ 水 499 + 雷 462
            var ids = new HashSet<string>();
            var entries = new HashSet<string>();
            int lordOwn = 0;
            foreach (TechniqueRow d in list)
            {
                Assert.True(ids.Add(d.Id), "重复技巧：" + d.Id);
                entries.Add(d.RequireEntryId);
                AbilityCodexEntry src = AbilityCodexDb.Get(d.RequireEntryId);
                Assert.NotNull(src);
                Assert.Equal(AbilitySeries.Element, src.Series);
                if (d.RequireEntryId == LordId) lordOwn++;
            }
            Assert.Equal(145, entries.Count); // 144 条普通火系 + 火主自身
            Assert.Equal(5, lordOwn); // 火主·御火直控技巧组 5 条（只挂火主自身）
            // 九律 9 个条目在内。
            for (int i = 1; i <= 9; i++)
                Assert.Contains("sprite_" + i.ToString("000"), entries);

            // 普通超能只列自身技巧：焚世 sprite_135 4 条名册技巧（另 1 条合成领域技不在名册）。
            AbilityCodexEntry fenshi = AbilityCodexDb.Get("sprite_135");
            var own = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(fenshi, TechniqueRoster.All, own);
            Assert.Equal(4, own.Count);
            foreach (TechniqueRow d in own) Assert.Equal("sprite_135", d.RequireEntryId);

            // 九律（单链）只列自己的名册技巧，不是全库。
            AbilityCodexEntry law = AbilityCodexDb.Get("sprite_001");
            var lawList = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(law, TechniqueRoster.All, lawList);
            Assert.Equal(8, lawList.Count);
            foreach (TechniqueRow d in lawList) Assert.Equal("sprite_001", d.RequireEntryId);

            // 统辖准入 + 既有 RequireEntryId 直配兼容。
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(lord, "sprite_001"));
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(lord, "sprite_135"));
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(lord, LordId));
            Assert.False(TechniqueLibrary.EntryAllowsTechnique(lord, "sprite_137")); // 水系不归火主
            Assert.False(TechniqueLibrary.EntryAllowsTechnique(fenshi, "sprite_001"));
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(fenshi, "sprite_135"));
            TechniqueLibrary.FilterRows(null, null, null); // 空参不抛
            var empty = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(lord, TechniqueRoster.All, empty);
            Assert.Equal(483, empty.Count);
        }

        [Fact]
        public void TechniqueLibrary_RealmGateStillFiltersUsability()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var list = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(lord, TechniqueRoster.All, list);
            Assert.Equal(483, list.Count);

            // 低境界：仍全部列出，但只有门槛够的可用（不可用仍列出，与既有逻辑一致）。
            int lowTier = 1;
            int usableLow = 0, lockedLow = 0;
            foreach (TechniqueRow d in list)
            {
                bool ok = TechniqueLibrary.CanUseEntry(lord, lowTier, d.RequireEntryId, d.RequireRealmTier);
                if (ok) usableLow++; else lockedLow++;
                Assert.Equal(d.RequireRealmTier <= lowTier, ok);
            }
            Assert.True(usableLow > 0);
            Assert.True(lockedLow > 0);

            // 满境界 13：全部可用；普通超能对别人门下的技巧永远不可用。
            foreach (TechniqueRow d in list)
                Assert.True(TechniqueLibrary.CanUseEntry(lord, 13, d.RequireEntryId, d.RequireRealmTier));
            AbilityCodexEntry fenshi = AbilityCodexDb.Get("sprite_135");
            foreach (TechniqueRow d in list)
                Assert.Equal(d.RequireEntryId == "sprite_135", TechniqueLibrary.CanUseEntry(fenshi, 13, d.RequireEntryId, d.RequireRealmTier));
        }
    }
}
#endif