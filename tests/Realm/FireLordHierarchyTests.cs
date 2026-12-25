#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 主超能「火主」(sprite_136) 与通用上下位模型自检：
    /// 品质第 11 档「主宰」、主超能觉醒品质随机（F..SSS/九律/主宰）、上下位（火主为火系分支最高上位，不跨支挂到水系九律）、
    /// 技能库走上下位（火主=全部 450 条火系技巧，普通条目只列自身；水系 9 条技巧不归火主）。
    /// </summary>
    public class FireLordHierarchyTests
    {
        private const string LordId = "sprite_136";

        [Fact]
        public void FireLord_Data_IsComplete_AndLordMarked()
        {
            AbilityCodexEntry e = AbilityCodexDb.Get(LordId);
            Assert.NotNull(e);
            Assert.Equal("火主", e.Name);
            Assert.Equal("Fire Lord", e.NameEn);
            Assert.Equal(AbilitySeries.Element, e.Series);
            Assert.Equal("fire_lord_01", e.ChainId);
            Assert.Equal("主宰", e.Potential);
            Assert.True(AbilityHierarchy.IsLordEntry(e));
            Assert.True(AbilityHierarchy.IsLordChain("fire_lord_01"));
            Assert.True(AbilityHierarchy.IsLordEntry(LordId));
            Assert.False(AbilityHierarchy.IsLordEntry("fire_law_01"));
            Assert.False(AbilityHierarchy.IsLordEntry("fire_law_01"));
            var chain = AbilityCodexDb.ByChain("fire_lord_01");
            Assert.Single(chain);
            Assert.Equal("主宰", AbilityQuality.GradeOf(e, chain));
            Assert.Equal("主宰", AbilityQuality.QualityLabel(e, chain).Substring(3));
            Assert.Equal("火主", AbilityQuality.ChainDisplayName("fire_lord_01"));
            Assert.True(AbilityIconDb.Has(LordId));
            Assert.Equal(AbilityIconDb.RelDir + LordId, AbilityIconDb.GetPath(LordId));
            Assert.StartsWith("gene_ess_fire_", AbilityCodexGenes.EssenceGeneOf(e));
        }

        [Fact]
        public void OverlordGrade_IsEleventhTier_WithMaxGrowthAndLocalization()
        {
            Assert.Equal(11, AbilityQuality.MaxGradeIndex);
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
            Assert.True(AbilityQuality.EvolutionChanceMul(Make("x", "主宰"), new List<AbilityCodexEntry>())
                > AbilityQuality.EvolutionChanceMul(Make("x", "九律"), new List<AbilityCodexEntry>()));
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") <= AbilityQuality.GateDiscountFactor("九律"));
            Assert.True(AbilityQuality.GateDiscountFactor("主宰") >= 0.5f);
            Assert.True(AbilityQuality.RarityWeightForGrade("主宰") < AbilityQuality.RarityWeightForGrade("九律"));
        }

        [Fact]
        public void LordQualityStored_PerUnitOverride_AndNormalEntriesUnaffected()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var chain = AbilityCodexDb.ByChain(lord.ChainKey);
            // 单位觉醒落定的品质覆盖静态「主宰」；缺省/非法回落静态值（旧存档兼容）。
            foreach (string g in new[] { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" })
            {
                Assert.Equal(g, AbilityQuality.GradeOf(lord, chain, g));
                Assert.Equal("品质：" + g, AbilityQuality.QualityLabel(lord, chain, g));
            }
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, chain, null));
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, chain, ""));
            Assert.Equal("主宰", AbilityQuality.GradeOf(lord, chain, "乱写"));
            Assert.Equal("S", AbilityQuality.GradeOf(lord, chain, "s")); // 大小写规范化
            Assert.True(AbilityQuality.GrowthFactor(lord, chain, "主宰") > AbilityQuality.GrowthFactor(lord, chain, "九律"));
            Assert.True(AbilityQuality.GrowthFactor(lord, chain, "九律") > AbilityQuality.GrowthFactor(lord, chain, "S"));

            // 普通超能忽略持久化品质，仍按链顶派生。
            AbilityCodexEntry normal = AbilityCodexDb.ByChain("fire_lampwick")[0];
            var nchain = AbilityCodexDb.ByChain(normal.ChainKey);
            string derived = AbilityQuality.GradeOf(normal, nchain);
            Assert.Equal(derived, AbilityQuality.GradeOf(normal, nchain, "主宰"));
            Assert.Equal(derived, AbilityQuality.GradeOf(normal, nchain, "S"));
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
            Assert.Equal(AbilityQuality.RarityWeightForGrade("主宰") / total, P( "主宰" ), 4);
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
            // 用密集采样验证实际落入 [lo,hi) 的比例与理论段宽一致。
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
        public void Hierarchy_FireLordIsRoot_All135FireEntriesAreTransitiveSubordinates()
        {
            AbilityCodexEntry root = AbilityHierarchy.RootOf(AbilitySeries.Element);
            Assert.NotNull(root);
            Assert.Equal(LordId, root.Id);
            Assert.Empty(AbilityHierarchy.DirectSuperiors(LordId));
            Assert.Empty(AbilityHierarchy.Superiors(LordId));

            var subs = AbilityHierarchy.Subordinates(LordId);
            Assert.Equal(135, subs.Count);
            var set = new HashSet<string>();
            foreach (AbilityCodexEntry s in subs) set.Add(s.Id);
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                bool fire = AbilityCodexBranches.BranchIdOf(e) == "fire";
                if (!fire)
                {
                    // 水系九律为无主超能的独立分支：不归火主统辖、自身无上位。
                    Assert.DoesNotContain(e.Id, set);
                    Assert.False(AbilityHierarchy.IsSubordinate(LordId, e.Id), e.Id);
                    Assert.Empty(AbilityHierarchy.Superiors(e.Id));
                    Assert.Empty(AbilityHierarchy.DirectSuperiors(e.Id));
                    continue;
                }
                if (e.Id == LordId) { Assert.DoesNotContain(LordId, set); continue; }
                Assert.Contains(e.Id, set);
                Assert.True(AbilityHierarchy.IsSubordinate(LordId, e.Id), e.Id);
                Assert.False(AbilityHierarchy.IsSubordinate(e.Id, LordId));
                Assert.False(AbilityHierarchy.IsDirectSubordinate(e.Id, LordId));
                // 火系 136 条都有归属：非主超能均以火主为传递上位。
                Assert.Contains(AbilityHierarchy.Superiors(e.Id), s => s.Id == LordId);
            }
            for (int i = 1; i <= 9; i++)
                Assert.Contains("sprite_" + i.ToString("000"), set);
            Assert.Null(AbilityHierarchy.RootOf(AbilitySeries.Element, "water"));
            Assert.Equal(LordId, AbilityHierarchy.RootOf(AbilitySeries.Element, "fire").Id);
            Assert.Equal(145, AbilityHierarchy.EntryCount);
            Assert.Equal(145, AbilityCodexDb.All.Count);
        }

        [Fact]
        public void Hierarchy_SameChain_TierHigherIsSuperior_DirectIsAdjacentTier()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.BySeries(AbilitySeries.Element))
            {
                if (AbilityHierarchy.IsLordEntry(e)) continue;
                if (AbilityCodexBranches.BranchIdOf(e) == "water") continue; // 水系九律暂无主超能，单链无上位，另在下方专项覆盖
                var chain = AbilityCodexDb.ByChain(e.ChainKey);
                int maxTier = 0;
                foreach (AbilityCodexEntry x in chain) if (x.Tier > maxTier) maxTier = x.Tier;

                var directSup = AbilityHierarchy.DirectSuperiors(e.Id);
                Assert.Single(directSup);
                if (e.Tier < maxTier)
                {
                    Assert.Equal(e.ChainId, directSup[0].ChainId);
                    Assert.Equal(e.Tier + 1, directSup[0].Tier);
                }
                else
                {
                    // 链顶直接上位 = 本系主超能
                    Assert.Equal(LordId, directSup[0].Id);
                }

                // 直接下位 = 同链 Tier-1
                var directSub = AbilityHierarchy.DirectSubordinates(e.Id);
                if (e.Tier > chain[0].Tier)
                {
                    Assert.Single(directSub);
                    Assert.Equal(e.ChainId, directSub[0].ChainId);
                    Assert.Equal(e.Tier - 1, directSub[0].Tier);
                }
                else
                {
                    Assert.Empty(directSub);
                }

                // 传递上位：同链更高 Tier 全部 + 火主；同链更低 Tier 全部为传递下位。
                foreach (AbilityCodexEntry other in chain)
                {
                    if (other.Id == e.Id) continue;
                    if (other.Tier > e.Tier)
                    {
                        Assert.True(AbilityHierarchy.IsSuperior(other.Id, e.Id));
                        Assert.False(AbilityHierarchy.IsSuperior(e.Id, other.Id));
                    }
                    else if (other.Tier < e.Tier)
                    {
                        Assert.True(AbilityHierarchy.IsSubordinate(e.Id, other.Id));
                        Assert.False(AbilityHierarchy.IsSubordinate(other.Id, e.Id));
                    }
                }
            }

            // 九律 9 条单链自成一体：无同链下位，直接上位为火主，且属火主下位集合。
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
        }

        [Fact]
        public void Hierarchy_IsAcyclic_Irreflexive_AndTransitivelyConsistent()
        {
            foreach (AbilityCodexEntry e in AbilityCodexDb.All)
            {
                Assert.DoesNotContain(AbilityHierarchy.DirectSuperiors(e.Id), x => x.Id == e.Id);
                Assert.DoesNotContain(AbilityHierarchy.DirectSubordinates(e.Id), x => x.Id == e.Id);
                Assert.DoesNotContain(AbilityHierarchy.Superiors(e.Id), x => x.Id == e.Id);
                Assert.DoesNotContain(AbilityHierarchy.Subordinates(e.Id), x => x.Id == e.Id);
                Assert.False(AbilityHierarchy.IsSuperior(e.Id, e.Id));
                Assert.False(AbilityHierarchy.IsSubordinate(e.Id, e.Id));

                // 直接边一致：s 是 e 的直接上位 ⇔ e 是 s 的直接下位，且 e ∈ Superiors(s) 的... 反向包含。
                foreach (AbilityCodexEntry s in AbilityHierarchy.DirectSuperiors(e.Id))
                {
                    Assert.Contains(AbilityHierarchy.DirectSubordinates(s.Id), x => x.Id == e.Id);
                    Assert.Contains(AbilityHierarchy.Subordinates(s.Id), x => x.Id == e.Id);
                    Assert.Contains(AbilityHierarchy.Superiors(e.Id), x => x.Id == s.Id);
                }
                // 传递闭包一致：任一传递上位/下位都互相反向包含，且每条直接边的源也在传递闭包里。
                foreach (AbilityCodexEntry s in AbilityHierarchy.Superiors(e.Id))
                {
                    Assert.Contains(AbilityHierarchy.Subordinates(s.Id), x => x.Id == e.Id);
                    Assert.True(AbilityHierarchy.IsSuperior(s.Id, e.Id));
                    Assert.False(AbilityHierarchy.IsSuperior(e.Id, s.Id));
                    // 无环：上级不能反过来成为下级。
                    Assert.DoesNotContain(AbilityHierarchy.Superiors(s.Id), x => x.Id == e.Id);
                }
                foreach (AbilityCodexEntry s in AbilityHierarchy.DirectSuperiors(e.Id))
                    Assert.Contains(AbilityHierarchy.Superiors(e.Id), x => x.Id == s.Id);
                foreach (AbilityCodexEntry s in AbilityHierarchy.DirectSubordinates(e.Id))
                    Assert.Contains(AbilityHierarchy.Subordinates(e.Id), x => x.Id == s.Id);

                // 火主以外的条目都沿一条严格递增的 Tier 链（或直接链顶→火主）向上到火主。
                if (e.Id != LordId)
                {
                    foreach (AbilityCodexEntry s in AbilityHierarchy.DirectSuperiors(e.Id))
                        Assert.True(s.Id == LordId || s.ChainId == e.ChainId && s.Tier == e.Tier + 1);
                }
            }
            Assert.Contains("上位：无", AbilityHierarchy.SummaryLine(LordId));
            Assert.Contains("下位：135 条", AbilityHierarchy.SummaryLine(LordId));
            Assert.Contains("上位：火主", AbilityHierarchy.SummaryLine("sprite_135"));
            // 水系九律（sprite_137..145）：单链、无同链下位、无上位（水主尚未加入）。
            for (int i = 137; i <= 145; i++)
            {
                string wId = "sprite_" + i.ToString("000");
                Assert.Empty(AbilityHierarchy.DirectSuperiors(wId));
                Assert.Empty(AbilityHierarchy.Superiors(wId));
                Assert.Empty(AbilityHierarchy.Subordinates(wId));
                Assert.Contains("上位：无", AbilityHierarchy.SummaryLine(wId));
            }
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
            Assert.False(AbilityAffinityRules.HasSeriesAffinity(none, AbilityCodexGenes.EssenceGeneOf(lord)));
            // 火系路径可命中：权重 = 主宰档最稀有值 × 本源亲和 2.2。
            Assert.True(AbilityAffinityRules.HasSeriesAffinity(fire, AbilityCodexGenes.EssenceGeneOf(lord)));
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
        public void TechniqueLibrary_LordGetsAll450FireTechniques_NormalEntriesUnchanged()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var list = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(lord, TechniqueRoster.All, list);
            Assert.Equal(450, list.Count);
            Assert.Equal(459, TechniqueRoster.All.Length); // 450 火系 + 水系九律 9 条样板
            var ids = new HashSet<string>();
            var entries = new HashSet<string>();
            foreach (TechniqueRow d in list)
            {
                Assert.True(ids.Add(d.Id), "重复技巧：" + d.Id);
                entries.Add(d.RequireEntryId);
                AbilityCodexEntry src = AbilityCodexDb.Get(d.RequireEntryId);
                Assert.NotNull(src);
                Assert.Equal(AbilitySeries.Element, src.Series);
                Assert.NotEqual(LordId, d.RequireEntryId); // 火主不新增技巧，全部沿用既有 135 条火系技巧
            }
            Assert.Equal(135, entries.Count);
            // 九律 56 条在内。
            for (int i = 1; i <= 9; i++)
                Assert.Contains("sprite_" + i.ToString("000"), entries);

            // 普通超能只列自身技巧：焚世 sprite_135 5 条，且全是它自己的。
            AbilityCodexEntry fenshi = AbilityCodexDb.Get("sprite_135");
            var own = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(fenshi, TechniqueRoster.All, own);
            Assert.Equal(5, own.Count);
            foreach (TechniqueRow d in own) Assert.Equal("sprite_135", d.RequireEntryId);

            // 九律（单链）只列自己的技巧，不是全库。
            AbilityCodexEntry law = AbilityCodexDb.Get("sprite_001");
            var lawList = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(law, TechniqueRoster.All, lawList);
            Assert.Equal(9, lawList.Count);
            foreach (TechniqueRow d in lawList) Assert.Equal("sprite_001", d.RequireEntryId);

            // 上下位准入 + 既有 RequireEntryId 直配兼容。
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(lord, "sprite_001"));
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(lord, "sprite_135"));
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(lord, LordId));
            Assert.False(TechniqueLibrary.EntryAllowsTechnique(lord, "sprite_137")); // 水系不归火主
            Assert.False(TechniqueLibrary.EntryAllowsTechnique(fenshi, "sprite_001"));
            Assert.True(TechniqueLibrary.EntryAllowsTechnique(fenshi, "sprite_135"));
            TechniqueLibrary.FilterRows(null, null, null); // 空参不抛
            var empty = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(lord, TechniqueRoster.All, empty);
            Assert.Equal(450, empty.Count);
        }

        [Fact]
        public void TechniqueLibrary_RealmGateStillFiltersUsability()
        {
            AbilityCodexEntry lord = AbilityCodexDb.Get(LordId);
            var list = new List<TechniqueRow>();
            TechniqueLibrary.FilterRows(lord, TechniqueRoster.All, list);
            Assert.Equal(450, list.Count);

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
