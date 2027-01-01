#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 1444 条一般技巧（火篇 483：旧 438 + 驭火链 45；水篇 499；雷篇 462：样板 16 + 雷主 5 + 雷九律 27 + 同源 369 + 驭雷链 45）的结算/地形/系列/AI 选招接线审计（纯逻辑无头）：
    /// 每条技巧必须产出非空结算计划（伤害/恢复/状态/地形/净化至少一项），系列/元素按 RequireEntryId 所属分支带入（火→fire，水→water），
    /// 火/雷 Terrain 行真的带本系元素与自身半径；435 条领域技不在名册，由 TechniqueDomainCast 另行择机施放。
    /// </summary>
    public class TechniqueCombatResolutionTests
    {
        [Fact]
        public void AllRoster_ProduceNonEmptyResolutionPayload()
        {
            Assert.Equal(1444, TechniqueRoster.All.Length);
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
            Assert.True(terrain >= 8);
            Assert.True(heal >= 8);
            Assert.True(cleanse >= 1);
        }

        [Fact]
        public void AllRoster_CastEntryPreservesSourceBranchAndTerrainElement()
        {
            var seenSeries = new HashSet<AbilitySeries>();
            int waterRows = 0, thunderRows = 0;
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
                AbilityCodexEntry cast = def.ToEntry();
                Assert.Equal(row.Id, cast.Id);
                Assert.Equal(entry.Series, cast.Series);
                Assert.Equal(entry.ChainId, cast.ChainId);
                AbilityResolutionPlan actual = AbilityResolutionPlan.BuildAtTier(cast, row.Tier);
                Assert.Equal(AbilityCodexBranches.BranchIdOf(entry), actual.Element);
                AbilityResolutionPlan expected = AbilityResolutionPlan.ForRow(row);
                Assert.Equal(expected.Element, actual.Element);
                Assert.Equal(expected.TerrainElement, actual.TerrainElement);
                if (actual.Element == "water") waterRows++;
                if (actual.Element == "thunder") thunderRows++;
                seenSeries.Add(def.Series);
            }
            Assert.Contains(AbilitySeries.Element, seenSeries);
            Assert.Equal("fire", AbilityResolutionPlan.ElementOf(AbilitySeries.Element));
            Assert.Equal("fire", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_001")));
            Assert.Equal("water", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_137")));
            Assert.Equal("thunder", AbilityResolutionPlan.ElementOf(AbilityCodexDb.Get("sprite_282")));
            Assert.Equal(499, waterRows);
            Assert.Equal(462, thunderRows);
        }

        [Fact]
        public void CastEffects_WaterAndThunderDoNotReuseFireMainLayers()
        {
            var fire = new HashSet<string>();
            var water = new HashSet<string>();
            var thunder = new HashSet<string>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                string branch = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(row.RequireEntryId));
                Assert.True(PxTechniqueTable.TryGet(row.Id, out PxLayerSpec[] layers), row.Id);
                foreach (PxLayerSpec layer in layers)
                {
                    if (!layer.Main) continue;
                    if (branch == "fire") fire.Add(layer.Fx);
                    if (branch == "water") water.Add(layer.Fx);
                    if (branch == "thunder") thunder.Add(layer.Fx);
                }
            }
            Assert.NotEmpty(fire);
            Assert.NotEmpty(water);
            Assert.NotEmpty(thunder);
            Assert.False(water.Overlaps(fire));
            Assert.False(thunder.Overlaps(fire));
            Assert.False(thunder.Overlaps(water));
        }

        [Fact]
        public void AllDomains_OnlyFireBranchIgnitesGround()
        {
            TechniqueDef[] domains = AbilityDomainDefs.BuildSyntheticDefs();
            Assert.Equal(435, domains.Length);
            int igniting = 0;
            foreach (TechniqueDef def in domains)
            {
                AbilityCodexEntry source = AbilityCodexDb.Get(def.RequireEntryId);
                AbilityCodexEntry cast = def.ToEntry();
                string branch = AbilityCodexBranches.BranchIdOf(source);
                Assert.Equal(source.ChainId, cast.ChainId);
                Assert.Equal(branch, AbilityResolutionPlan.Build(cast).Element);
                Assert.Equal(branch == "fire", AbilityResolutionPlan.IgnitesField(cast));
                if (AbilityResolutionPlan.IgnitesField(cast)) igniting++;
                if (branch == "water") Assert.Equal("slowness", cast.StatusId);
                if (branch == "thunder") Assert.Equal("stunned", cast.StatusId);
            }
            Assert.Equal(145, igniting);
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
                string terrainBid = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(row.RequireEntryId));
                Assert.Equal(terrainBid == "thunder" ? "thunder" : "fire", plan.TerrainElement);
                Assert.Equal(Math.Max(1.2f, Math.Min(7f, row.Radius)), plan.TerrainRadius, 3);
                Assert.True(plan.TerrainRadius >= 1.2f, row.Id + " 地形半径过小");
                Assert.True(plan.TerrainChance > 0.5f, row.Id);
                Assert.True(plan.Damage > 0f, row.Id + " 地形技应附范围伤害");
                Assert.True(row.Cooldown >= 8f, row.Id + " 地形技冷却异常");
                Assert.True(row.RequireRealmTier >= 1 && row.RequireRealmTier <= 6, row.Id);
            }
            Assert.True(count >= 8, "terrain count=" + count);
            Assert.Equal(count, ids.Count);
            foreach (string id in ids) Assert.NotEqual("tq_jiehui_diechang", id); // 已迁出名册的旧域技行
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
        public void AiSelection_CoversAllRoster_Techniques()
        {
            var all = new List<string>();
            var general = new List<TechniqueRow>();
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                Assert.True(TechniqueCombatRule.IsCombatCandidate(row), row.Id + " 名册行不应被排除");
                Assert.False(row.IsDomain, row.Id + " 名册行不应为领域技");
                general.Add(row);
                all.Add(row.Id);
            }
            // 领域技不进名册：435 条全部由注册表合成，走 TechniqueDomainCast 择机施放。
            Assert.Equal(1444, general.Count);
            Assert.Equal(1444, new HashSet<string>(all).Count);
            Assert.Equal(435, AbilityDomainRegistry.All.Length);
            // 火主（sprite_136）持有全部 478 条火系前置条目（483 含自身御火 5）；水篇与雷篇不归火主（由各自本支主超能持有）。
            AbilityCodexEntry fireLord = AbilityCodexDb.Get("sprite_136");
            Assert.NotNull(fireLord);
            AbilityCodexEntry thunderLord = AbilityCodexDb.Get("sprite_290");
            Assert.NotNull(thunderLord);
            foreach (TechniqueRow row in TechniqueRoster.All)
            {
                string bid = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(row.RequireEntryId));
                bool water = bid == "water";
                bool thunder = bid == "thunder";
                Assert.True((!water && !thunder) == TechniqueLibrary.EntryAllowsTechnique(fireLord, row.RequireEntryId), "火主对 " + row.Id);
                if (water) Assert.True(TechniqueLibrary.EntryAllowsTechnique(AbilityCodexDb.Get(row.RequireEntryId), row.RequireEntryId), row.Id);
                if (thunder) Assert.True(TechniqueLibrary.EntryAllowsTechnique(thunderLord, row.RequireEntryId), "雷主对 " + row.Id);
            }

            // 每条一般候选在境界/冷却/气血/敌距都满足时都能被 AI 单选命中。
            foreach (TechniqueRow row in general)
            {
                bool ok = TechniqueCombatRule.CanCast(row, true, 13, true, true, true, 1f);
                Assert.True(ok, row.Id + " 满条件仍不可选");
                int idx = TechniqueCombatRule.SelectIndex(new[] { row }, 13, _ => true, _ => true, true, 1f, 0);
                Assert.Equal(0, idx);
            }
            // 全量轮转覆盖 1444 条一般技巧（不重复）。
            var picked = new HashSet<string>();
            for (int i = 0; i < general.Count; i++)
            {
                int idx = TechniqueCombatRule.SelectIndex(general, 13, _ => true, _ => true, true, 1f, i);
                Assert.InRange(idx, 0, general.Count - 1);
                picked.Add(general[idx].Id);
            }
            Assert.Equal(1444, picked.Count);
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
#endif
