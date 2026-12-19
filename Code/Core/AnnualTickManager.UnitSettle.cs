
using System;
using Code;
using Code.UI;
using Code.Core;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;
using HarmonyLib;
using Code.Dimension;
using Code.Sect;

namespace Code.Core
{
    public static partial class AnnualTickManager
    {
        internal static void ExecuteUnitAnnualSettlement(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            try
            {
                if (CultivationData.IsAscended(actor))
                {
                    SettleSingleCultivator(actor);
                }
                else
                {
                    TryAwakenSingleMortal(actor);
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTick", e); }
        }

        private static void SettleSingleCultivator(Actor actor)
        {
            Code.Core.Safe.Run("AnnualTick", () => { Code.Realm.HighTierFlight.ClearEnvironmentStatuses(actor); });
            try
            {
                if (Code.Data.CultivationData.GetRealmTier(actor) >= 11)
                {
                    bool needLand = Code.Dimension.DimensionRealmManager.IsInDimension(actor);
                    try
                    {
                        var tile = World.world != null ? World.world.GetTileSimple((int)actor.current_position.x, (int)actor.current_position.y) : null;
                        if (tile != null && tile.Type != null && tile.Type.liquid) needLand = true;
                    }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); }
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); }

            Code.Core.Safe.Run("AnnualTick", () => { CultivationData.AddCultivationYear(actor); });
            Code.Core.Safe.Run("AnnualTick", () => { CultivationData.UpdateMaxTurbulence(actor); });

            if (Code.Core.GeneCultivationConfig.EnableAutoCultivation)
            {
                long qiT0 = PerfMeter.Begin();
                try { EnergyTurbulenceCalculator.SettleAnnualQi(actor); }
                finally { PerfMeter.End(PerfMeter.Section.SettleQi, qiT0); }

                long genesT0 = PerfMeter.Begin();
                try
                {
                    Code.Core.Safe.Run("AnnualTick", () => { GeneEnergyCalculator.CalculateAndCacheGeneEnergy(actor); });
                    Code.Core.Safe.Run("AnnualTick", () => { GeneLinkageSystem.RefreshLinkageCaches(actor); });
                }
                finally { PerfMeter.End(PerfMeter.Section.SettleGenes, genesT0); }


                try
                {
                    if (Realm.RealmFeatures.HasTrueGodInWorld())
                    {
                        float currentQi = CultivationData.GetEnergy(actor);
                        float bonus = currentQi * 0.20f;
                        if (bonus > 1f)
                        {
                            CultivationData.SetEnergy(actor, currentQi + bonus);
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("AnnualTick", dsEx); }

                try
                {
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier >= 12 && World.world != null)
                    {
                        int cx = (int)actor.current_position.x;
                        int cy = (int)actor.current_position.y;
                        System.Random rng = new System.Random((int)(actor.id + World.world.map_stats.year));

                        int radius = tier >= 13 ? 6 : 4;
                        int transformCount = tier >= 13 ? 5 : 3;

                        for (int i = 0; i < transformCount; i++)
                        {
                            int dx = rng.Next(-radius, radius + 1);
                            int dy = rng.Next(-radius, radius + 1);
                            WorldTile tile = World.world.GetTileSimple(cx + dx, cy + dy);
                            if (tile == null || tile.Type == null) continue;
                            if (tile.Type.liquid) continue;

                            int action = rng.Next(0, 3);
                            try
                            {
                                if (action == 0)
                                {
                                    MapAction.increaseTile(tile, false, "flash");
                                }
                                else if (action == 1)
                                {
                                    TopTileType forest = AssetManager.top_tiles.get("forest");
                                    if (forest != null)
                                    {
                                        MapAction.growGreens(tile, forest);
                                    }
                                }
                                else
                                {
                                    MapAction.setOcean(tile);
                                }
                            }
                            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); }
                        }

                        if (tier >= 13)
                        {
                            int spawnCount = rng.Next(1, 3);
                            for (int i = 0; i < spawnCount; i++)
                            {
                                int dx = rng.Next(-2, 3);
                                int dy = rng.Next(-2, 3);
                                WorldTile tile = World.world.GetTileSimple(cx + dx, cy + dy);
                                if (tile == null || tile.Type == null) continue;
                                if (tile.Type.liquid) continue;

                                try
                                {
                                    World.world.units.spawnNewUnitByPlayer("human", tile, pSpawnSound: false);
                                }
                                catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); }
                            }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("AnnualTick", dsEx); }

                float externalGain = EnergyTurbulenceCalculator.ConsumeAnnualTurbulenceGain(actor);
                EnergyTurbulenceCalculator.SettleAnnualTurbulence(actor, externalGain);

                try
                {
                    int tier = CultivationData.GetRealmTier(actor);
                    bool isInDimension = CultivationData.IsInDimensionSpace(actor);

                    if (tier >= 11 && !isInDimension)
                    {
                        Code.Dimension.DimensionRealmManager.RegisterAsInhabitant(actor);
                    }
                    else if (tier < 11 && isInDimension)
                    {
                        Code.Dimension.DimensionRealmManager.UnregisterInhabitant(actor);
                        try
                        {
                            var hpData = Code.Data.ActorDataAccessor.GetData(actor);
                            if (hpData != null) hpData.health = (int)(hpData.health * 0.9f);
                        }
                        catch (System.Exception __safeEx) { Code.Core.Safe.Report("AnnualTick", __safeEx); }
                        DSDebug.Verbose($"[GeneCultivation] 非11阶单位 {actor.name} 被排斥出维度空间，扣10%血");
                    }
                }
                catch (Exception e)
                { Code.Core.Safe.Report("AnnualTick", e); }

                try
                {
                    if (CultivationData.IsInDimensionSpace(actor))
                    {
                        float currentQi = CultivationData.GetEnergy(actor);
                        float spaceBonus = currentQi * 1.0f;
                        if (spaceBonus > 1f)
                        {
                            CultivationData.SetEnergy(actor, currentQi + spaceBonus);
                        }

                        float turb = CultivationData.GetTurbulence(actor);
                        if (turb > 0f)
                        {
                            CultivationData.SetTurbulence(actor, Mathf.Max(0f, turb - 5f));
                        }

                        float spaceEnergy = CultivationData.GetDimensionSpaceEnergy(actor);
                        CultivationData.SetDimensionSpaceEnergy(actor, spaceEnergy + 10f);
                    }
                }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("AnnualTick", dsEx); }

                EnergyTurbulenceCalculator.SettleEnlightenment(actor);
            Code.Core.Safe.Run("AnnualTick", () => { Code.Realm.Genome.GeneStatBonus.ApplyAnnual(actor); });

                SettleAnnualMastery(actor);

                Code.Realm.SuperpowerPact.SettleAnnual(actor);

                long graphT0 = PerfMeter.Begin();
                try { SettleGeneGraph(actor); }
                finally { PerfMeter.End(PerfMeter.Section.SettleGraph, graphT0); }
            }

            if (Code.Core.GeneCultivationConfig.EnableAutoBreakthrough)
            {
                QueueBreakthrough(actor);
            }

            EnergyTurbulenceCalculator.ApplyTurbulencePenalties(actor);

            if (!DSConfigManager.EnableRealmSuppression)
            {
                Combat.CombatRank.ApplyCombatRankProtection(actor);
            }

            SettleStatusDurations(actor);

            long featT0 = PerfMeter.Begin();
            try { Realm.RealmFeatures.ApplyAnnualRealmFeatures(actor); }
            finally { PerfMeter.End(PerfMeter.Section.SettleFeatures, featT0); }

            Code.Core.Safe.Run("AnnualTick", () => { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); });

            try
            {
                int sectRank = CultivationData.GetSectRank(actor);
                if (sectRank > 0)
                {
                    float contrib = Code.Sect.SectManager.GetAnnualContribution(sectRank);
                    if (contrib > 0f) CultivationData.AddSectContribution(actor, contrib);
                }
            }
            catch (System.Exception dsEx) { Code.Core.Safe.Report("AnnualTick", dsEx); }
        }

        private static void SettleAnnualMastery(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return;

            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0 || tier >= 13) return;

                float currentMastery = CultivationData.GetMastery(actor);
                if (currentMastery >= 100f) return;

                float baseGain = 15f;
                if (tier >= 4) baseGain = 10f;
                if (tier >= 7) baseGain = 7f;
                if (tier >= 10) baseGain = 5f;

                float enlightMultiplier = CultivationData.GetEnlightenmentDuration(actor) > 0f ? 2.0f : 1.0f;

                float configMultiplier = CultivationConfig.CultivationRateMultiplier;

                var geneEffects = GeneGraphManager.CalculateEffects(actor);
                float geneCultBonus = 1f + geneEffects.CultivationBonus / 100f;

                float vanillaIntBonus = VanillaInteractionManager.GetCultivationSpeedMultiplier(actor);

                float eraCultBonus = 1f + GeneEnergyCalculator.GetEraCultivationBonus();

                float finalGain = baseGain * 1.0f * enlightMultiplier * configMultiplier * geneCultBonus * vanillaIntBonus * eraCultBonus;
                if (IsHighSpeed) finalGain *= 10f;

                finalGain *= UnityEngine.Random.Range(0.8f, 1.2f);

                CultivationData.AddMastery(actor, finalGain);

                try { Code.Realm.Genome.GenomeCultivationProgress.AddProgress(actor, finalGain); }
                catch (Exception ge) { Code.Core.Safe.Report("AnnualTick", ge); }

                try { Code.Realm.Genome.GeneRegulationSystem.AddProgress(actor, finalGain); }
                catch (Exception ge) { Code.Core.Safe.Report("AnnualTick", ge); }

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 能力掌控度提升 {finalGain:F1}  {CultivationData.GetMastery(actor):F1}/100");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTick", e); }
        }

        private static void SettleGeneGraph(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return;

            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0 || tier > 13) return;

                CultivationData.AddGeneContinuousYear(actor);

                float corruption = CultivationData.GetTurbulence(actor);
                if (corruption < 40f)
                {
                    CultivationData.AddGeneLowCorrYear(actor);
                }
                else
                {
                    CultivationData.ResetGeneLowCorrYears(actor);
                    CultivationData.ResetGeneContinuousYears(actor);
                }

                if (tier >= 6)
                {
                    CultivationData.AddGeneDomainDay(actor);
                }

                if (CultivationData.GetEnlightenmentDuration(actor) > 0f)
                {
                    CultivationData.AddGeneDeepEnlight(actor);
                }

                var nodes = Realm.GeneGraphManager.GetNodesByTier(tier);
                int newlyUnlocked = 0;

                foreach (var node in nodes)
                {
                    if (CultivationData.IsGeneUnlocked(actor, node.Id)) continue;

                    bool unlocked = false;

                    switch (node.UnlockType)
                    {
                        case Realm.GeneUnlockType.EnergyThreshold:
                            float energy = CultivationData.GetEnergy(actor);
                            unlocked = energy >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.ContinuousCultivation:
                            unlocked = CultivationData.GetGeneContinuousYears(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.CombatKills:
                            unlocked = CultivationData.GetGeneCombatKills(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.CombatDefense:
                            unlocked = CultivationData.GetGeneCombatDefense(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.AbilityUses:
                            unlocked = CultivationData.GetGeneAbilityUses(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.LowCorruption:
                            unlocked = CultivationData.GetGeneLowCorrYears(actor) >= node.UnlockParam2 &&
                                       corruption < node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.AgeRequirement:
                            unlocked = actor.getAge() >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.DeepEnlightenment:
                            unlocked = CultivationData.GetGeneDeepEnlightCount(actor) >= node.UnlockParam1;
                            break;

                        case Realm.GeneUnlockType.DomainMaintain:
                            unlocked = CultivationData.GetGeneDomainDays(actor) >= node.UnlockParam1;
                            break;

                                                case Realm.GeneUnlockType.Ritual:
                            unlocked = CanUnlockRitualElement(actor, node.Id);
                            break;

                                                case Realm.GeneUnlockType.Special:
                            unlocked = true;
                            break;

                        case Realm.GeneUnlockType.SourceUnknown:
                            unlocked = false;
                            break;
                    }

                    if (unlocked)
                    {
                        CultivationData.UnlockGene(actor, node.Id);
                        newlyUnlocked++;
                        DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 解锁基因节点: {node.NameZh} ({node.Id})");
                    }
                }

                if (newlyUnlocked > 0)
                {
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 年度基因图谱解锁: {newlyUnlocked}个新节点");
                }

                try { GeneMutationSystem.AnnualMutationCheck(actor); } catch (Exception e) { Code.Core.Safe.Report("AnnualTick", e); }
                try { Code.Realm.Genome.GenomeMutation.SyncAfterMutation(actor); } catch (Exception e) { Code.Core.Safe.Report("AnnualTick", e); }
                try { Code.Realm.GeneExpressionSystem.CultivationExpressionUpgrade(actor); } catch (Exception e) { Code.Core.Safe.Report("AnnualTick", e); }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTick", e); }
        }

        private static bool CanUnlockRitualElement(Actor actor, string elementId)
        {
            var elem = ElementDef.GetById(elementId);
            if (elem == null) return false;

            var unlocked = CultivationData.GetUnlockedElements(actor);
            if (unlocked == null || unlocked.Count == 0) return false;

            for (int p = 1; p <= 5; p++)
            {
                var prev = ElementDef.GetByGroupPeriod(elem.Group, p);
                if (prev == null) continue;
                if (!unlocked.Contains(prev.Id)) return false;
            }

            float param = elem.UnlockParam;
            switch (elementId)
            {
                case "gene_organ_function":
                    if (!Code.Realm.TranscendentSpeciesSystem.IsTranscendent(actor))
                    {
                        if (!actor.hasTrait("ds_perfect_life")) return false;
                    }
                    break;

                case "gene_energy_supply":
                    if (unlocked.Count < 20) return false;
                    break;

                case "gene_reaction_speed":
                    if (CultivationData.GetGeneCombatKills(actor) < (int)param) return false;
                    break;

                case "gene_creativity":
                    if (CultivationData.GetGeneContinuousYears(actor) < (int)param) return false;
                    break;

                case "gene_proprioception":
                    if (CultivationData.GetTurbulence(actor) > param) return false;
                    break;

                case "gene_energy_manipulation":
                    if (CultivationData.GetEnlightenmentExp(actor) < param * 100f) return false;
                    break;

                case "gene_willpower":
                    if (CultivationData.GetSectRank(actor) < 3) return false;
                    break;

                case "gene_life_sublimation":
                    if (unlocked.Count < 40) return false;
                    break;

                default:
                    break;
            }

            return true;
        }

        private static void SettleStatusDurations(Actor actor)
        {
            float enlightDur = CultivationData.GetEnlightenmentDuration(actor);
            if (enlightDur > 0f)
            {
                enlightDur -= 1f;
                if (enlightDur <= 0f)
                {
                    enlightDur = 0f;
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 深度觉醒状态结束");
                }
                CultivationData.SetEnlightenmentDuration(actor, enlightDur);
            }
        }

    }
}
