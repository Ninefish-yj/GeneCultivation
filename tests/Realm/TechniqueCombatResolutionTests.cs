using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 505 条技巧（火篇 450 + 水系九律 55）的结算/地形/系列/AI 选招接线审计（纯逻辑无头）：
    /// 每条技巧必须产出非空结算计划（伤害/恢复/状态/地形/净化至少一项），系列/元素按 RequireEntryId 所属分支带入（火→fire，水→water），
    /// 9 条火系 Terrain 真的带火元素与自身半径，AI 选招与领域额度合起来覆盖全部 505 条。
    /// </summary>
    public class TechniqueCombatResolutionTests
    {
        [Fact]
        public void All505_ProduceNonEmptyResolutionPayload()
        {
            Assert.Equal(505, TechniqueRoster.All.Length);
            int damage = 0, heal = 0, status = 0, terrain = 0, cleanse = 0;
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                AbilityResolutionPlan plan = AbilityResolutionPlan.ForRow(row);
                Assert.NotNull(plan);
                Assert.True(plan.HasPayload, row.Id + " 结算计划为空");
                Assert.True(plan.Radius >= 1.2f && plan.Radius <= 7f, row.Id + " 半径越界");
                Assert.True(plan.Damage >= 0f && !float.IsNaN(plan.Damage));
                if (row.StatusId != null && row.EffectKind != AbilityEffectKind.Heal)
                    Assert.False(string.IsNullOrEmpty(plan.StatusId), row.Id + " 状态丢失 " + row.StatusId);
                if (plan.Damage > 0f) damage++;
                if (plan.Heal > 0f) heal++;
                if (!string.IsNullOrEmpty(plan.StatusId)) status++;
                if (plan.Terrain) terrain++;
                if (plan.Cleanse) cleanse++;
            }
            Assert.True(damage > 300);
            Assert.True(status > 300);
            Assert.Equal(9, terrain);
            Assert.True(heal >= 8);
            Assert.True(cleanse >= 1);
        }

        [Fact]
        public void All505_SeriesResolvedFromRequireEntry_NotHardcoded()
        {
            var seenSeries = new HashSet<AbilitySeries>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                AbilityCodexEntry entry = AbilityCodexDb.Get(row.RequireEntryId);
                Assert.NotNull(entry);
                Assert.Equal(entry.Series, AbilityResolutionPlan.ResolveSeries(row.RequireEntryId));
                TechniqueDef def = new TechniqueDef(row.Id, row.NameZh, row.NameEn, row.DescZh, row.Kind,
                    row.RequireEntryId, row.RequireRealmTier, row.CostKind, row.CostValue, row.EffectKind,
                    row.Pattern, row.Art, row.SecondaryArt, row.Rgb, row.Power, row.Radius, row.Duration,
                    row.StatusId, row.StatusDuration, row.Cooldown, row.Tier);
                Assert.Equal(entry.Series, def.Series);
                Assert.Equal(row.RequireEntryId, def.RequireEntryId);
                Assert.Equal(entry.Series, def.ToEntry().Series);
                seenSeries.Add(def.Series);
            }
            // 火系 450 条 → fire；水系九律 55 条 → water（同属元素系，按分支归口）。
            Assert.Contains(AbilitySeries.Element, seenSeries);
            Assert.Equal("fire", AbilityResolutionPlan.ElementOf(AbilitySeries.Element));
            Assert.Equal("fire", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_001")));
            Assert.Equal("water", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_137")));
            int waterRows = 0;
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                bool water = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(row.RequireEntryId)) == "water";
                Assert.Equal(water ? "water" : "fire", AbilityResolutionPlan.ForRow(row).Element);
                if (water) waterRows++;
            }
            Assert.Equal(55, waterRows);
        }

        [Fact]
        public void NineTerrainTechniques_ReallyCarryFireRadiusAndCooldown()
        {
            int count = 0;
            var ids = new HashSet<string>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                if (row.EffectKind != AbilityEffectKind.Terrain) continue;
                count++;
                ids.Add(row.Id);
                AbilityResolutionPlan plan = AbilityResolutionPlan.ForRow(row);
                Assert.True(plan.Terrain, row.Id);
                Assert.Equal("fire", plan.TerrainElement);
                Assert.Equal(Math.Max(1.2f, Math.Min(7f, row.Radius)), plan.TerrainRadius, 3);
                Assert.True(plan.TerrainRadius >= 1.2f, row.Id + " 地形半径过小");
                Assert.True(plan.TerrainChance > 0.5f, row.Id);
                Assert.True(plan.Damage > 0f, row.Id + " 地形技应附范围伤害");
                Assert.True(row.Cooldown >= 8f, row.Id + " 地形技冷却异常");
                Assert.True(row.RequireRealmTier >= 1 && row.RequireRealmTier <= 6, row.Id);
            }
            Assert.Equal(9, count);
            Assert.Equal(9, ids.Count);
            string[] expect =
            {
                "tq_huozhao", "tq_liaoxin_caiwang", "tq_ronghe_diechang", "tq_yumen_repu", "tq_chimu_hengyanmu",
                "tq_songming_sanzhao", "tq_huopen_wei", "tq_jiehui_diechang", "tq_yanhe_gunlun"
            };
            foreach (string id in expect) Assert.Contains(id, ids);
        }

        [Fact]
        public void DamageFormula_UsesTierPowerAndCasterBonus()
        {
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                float expectedBase = Math.Max(1f, (72f + row.Tier * 34f) * Math.Max(0.2f, row.Power));
                float expectedWithBonus = Math.Max(1f, (72f + row.Tier * 34f + 40f * 0.9f) * Math.Max(0.2f, row.Power));
                AbilityResolutionPlan p0 = AbilityResolutionPlan.ForRow(row, 0f);
                AbilityResolutionPlan p1 = AbilityResolutionPlan.ForRow(row, 40f);
                float scale0 = p0.Kind == AbilityEffectKind.Dot ? 0.35f
                    : p0.Kind == AbilityEffectKind.Debuff ? 0.25f
                    : p0.Kind == AbilityEffectKind.Control ? 0.2f
                    : p0.Kind == AbilityEffectKind.Move ? 0.2f
                    : p0.Kind == AbilityEffectKind.Terrain ? 0.4f
                    : p0.Kind == AbilityEffectKind.Summon ? 0.6f
                    : (p0.Kind == AbilityEffectKind.Damage ? 1f : 0f);
                Assert.Equal(expectedBase * scale0, p0.Damage, 3);
                Assert.Equal(expectedWithBonus * scale0, p1.Damage, 3);
            }
        }

        [Fact]
        public void AiSelection_GeneralAndDomainTogetherCoverAll505()
        {
            var all = new List<string>();
            var general = new List<TechniqueRow>();
            var domains = new List<string>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                if (TechniqueCombatRule.IsCombatCandidate(row))
                {
                    general.Add(row);
                    all.Add(row.Id);
                }
                else
                {
                    Assert.True(row.IsDomain, row.Id + " 非领域却被排除");
                    Assert.NotNull(AbilityDomainRegistry.ByTechniqueId(row.Id));
                    domains.Add(row.Id);
                    all.Add(row.Id);
                }
            }
            Assert.Equal(488, general.Count);
            Assert.Equal(17, domains.Count);
            Assert.Equal(505, new HashSet<string>(all).Count);
            // 火主（sprite_136）持有全部 450 条火系前置条目；水系 55 条不归火主（另有水系条目自身持有）。
            AbilityCodexEntry fireLord = AbilityCodexDb.Get("sprite_136");
            Assert.NotNull(fireLord);
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                bool water = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(row.RequireEntryId)) == "water";
                Assert.True(!water == TechniqueLibrary.EntryAllowsTechnique(fireLord, row.RequireEntryId), "火主对 " + row.Id);
                if (water) Assert.True(TechniqueLibrary.EntryAllowsTechnique(AbilityCodexDb.Get(row.RequireEntryId), row.RequireEntryId), row.Id);
            }

            // 每条一般候选在境界/冷却/气血/敌距都满足时都能被 AI 单选命中。
            foreach (TechniqueRow row in general)
            {
                bool ok = TechniqueCombatRule.CanCast(row, true, 13, true, true, true, 1f);
                Assert.True(ok, row.Id + " 满条件仍不可选");
                int idx = TechniqueCombatRule.SelectIndex(new[] { row }, 13, _ => true, _ => true, true, 1f, 0);
                Assert.Equal(0, idx);
            }
            // 全量轮转覆盖 488 条一般技巧（不重复）。
            var picked = new HashSet<string>();
            for (int i = 0; i < general.Count; i++)
            {
                int idx = TechniqueCombatRule.SelectIndex(general, 13, _ => true, _ => true, true, 1f, i);
                Assert.InRange(idx, 0, general.Count - 1);
                picked.Add(general[idx].Id);
            }
            Assert.Equal(488, picked.Count);
            // 边界：境界不足 / 冷却中 / 气血不足 / 无敌人（对目标技）都拒绝。
            TechniqueRow sample = TechniqueRoster.Find("tq_liaoren");
            Assert.False(TechniqueCombatRule.CanCast(sample, true, sample.RequireRealmTier - 1, true, true, true, 1f));
            Assert.False(TechniqueCombatRule.CanCast(sample, true, 13, false, true, true, 1f));
            Assert.False(TechniqueCombatRule.CanCast(sample, true, 13, true, false, true, 1f));
            Assert.False(TechniqueCombatRule.CanCast(sample, true, 13, true, true, false, 1f));
        }

        [Fact]
        public void OldAbilityCastVisuals_RemovedFromSource()
        {
            string root = AppContext.BaseDirectory;
            while (root != null && !File.Exists(Path.Combine(root, "Code", "Combat", "Fx", "PxTechniqueFx.cs")))
                root = Path.GetDirectoryName(root);
            Assert.NotNull(root);
            Assert.False(File.Exists(Path.Combine(root, "Code", "Combat", "Fx", "AbilityCodexShow.cs")));
            Assert.False(File.Exists(Path.Combine(root, "Code", "Combat", "Fx", "TechniqueShow.cs")));
            string mgr = File.ReadAllText(Path.Combine(root, "Code", "Realm", "AbilityCodex", "Runtime", "AbilitySystemManager.cs"));
            Assert.DoesNotContain("AbilityCodexShow", mgr);
            string caster = File.ReadAllText(Path.Combine(root, "Code", "Realm", "AbilityCodex", "Technique", "TechniqueCaster.cs"));
            Assert.DoesNotContain("AbilityCodexShow", caster);
            Assert.DoesNotContain("TechniqueShow", caster);
            Assert.DoesNotContain("AbilityKit.Terrain(", caster);
            string ai = File.ReadAllText(Path.Combine(root, "Code", "Combat", "AI", "CombatBrain.cs"));
            Assert.Contains("TechniqueCombatCast.Tick", ai);
            Assert.Contains("TechniqueDomainCast.Tick", ai);
        }
    }
}
