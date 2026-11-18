// ============================================================
// 文件: AnnualTickManager.UnitSettle.cs
// 职责: AnnualTickManager 的 单位年度结算（v0.48.0 机械拆分）
// ============================================================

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
using Code.Combat.Fx;

namespace Code.Core
{
    public static partial class AnnualTickManager
    {
        // ============================================================
        // v0.26.111：年度单位结算分帧摊还（按《性能优化架构》模板）
        // 全局步骤立即执行（组织/灾变/维度/境界事件等），单位级结算入队，
        // 由 AnnualTickDriver 每帧按 PerfGovernor.ProcessBudget 消费——
        // 1000+ 单位不会再把一帧卡死，高倍速只是队列消费更快。
        // ============================================================
        internal static void ExecuteUnitAnnualSettlement(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            try
            {
                if (CultivationData.IsAscended(actor))
                {
                    // 超能者：执行超能能量/失控指数/深度觉醒/进阶/境界跌落/失控惩罚
                    SettleSingleCultivator(actor);
                }
                else
                {
                    // 凡人：单独检查觉醒（全局AwakenMortals已抽样，这里补漏）
                    TryAwakenSingleMortal(actor);
                }
            }
            catch (Exception e)
            {
                DSDebug.Error("[GeneCultivation] 单位年度结算异常: " + e.Message + "\n" + e.StackTrace);
            }
        }

        /// <summary>对单个超能者执行步骤2~7的完整结算</summary>
        private static void SettleSingleCultivator(Actor actor)
        {
            // v0.26.116：11 阶+ 年度兜底——保持飞行、清掉溺水/燃烧状态
            // v0.28.6：不再每年强制起飞（会造成"永远在飞"）；飞行只在突破时设置
            try { Code.Realm.HighTierFlight.ClearEnvironmentStatuses(actor); } catch (Exception) { }
            // v0.26.129：11 阶+ 年度主动造陆（站在水/岩浆上，或身处维度空间时）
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
                    catch (Exception) { }
                    // v0.27.4：改由 TickLandReshape 每秒处理，这里不再重复
                }
            }
            catch (Exception) { }
            // 神创基因旧存档适配：10阶以上单位自动解锁神创基因
            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier >= 10 && !CultivationData.IsDivineGeneUnlocked(actor))
                {
                    CultivationData.UnlockDivineGene(actor);
                }
            }
            catch { }
            
            //  年度统计钩子：修炼年数+1，更新历史失控峰值
            try { CultivationData.AddCultivationYear(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }
            try { CultivationData.UpdateMaxTurbulence(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

            if (Code.Core.GeneCultivationConfig.EnableAutoCultivation)
            {
                // 步骤2：超能能量结算（v0.47.10：细分归因，定位实测中 40ms 的慢单位）
                long qiT0 = PerfMeter.Begin();
                try { EnergyTurbulenceCalculator.SettleAnnualQi(actor); }
                finally { PerfMeter.End(PerfMeter.Section.SettleQi, qiT0); }

                long genesT0 = PerfMeter.Begin();
                try
                {
                    // 步骤2.1：更新基因能量缓存（年度Tick时计算，战斗时直接读取，减轻性能负担）
                    try { GeneEnergyCalculator.CalculateAndCacheGeneEnergy(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }
                    // 步骤2.1.1：更新基因连锁加成缓存（年度Tick时计算，战斗时直接读取，减轻性能负担）
                    try { GeneLinkageSystem.RefreshLinkageCaches(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }
                }
                finally { PerfMeter.End(PerfMeter.Section.SettleGenes, genesT0); }

                // 注：GE 攻速/射程/速度加成已改由 Actor.updateStats Postfix 应用（stats 每次重建自动带上），
                // 不在年度结算重复调用，避免双倍叠加（GeneEnergyAttributeApplier.ApplyAttributes）

                //  13阶超神级全局影响：全球超能者能量恢复+20%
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
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

                //  v0.45.18：真神/超神创造世界能力
                // 真神（12阶）：每年在周围随机造山、种树、造水
                // 超神（13阶）：每年在周围随机造山、种树、造水，还能创造生物
                try
                {
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier >= 12 && World.world != null)
                    {
                        int cx = (int)actor.current_position.x;
                        int cy = (int)actor.current_position.y;
                        System.Random rng = new System.Random((int)(actor.id + World.world.map_stats.year));

                        // 真神/超神：在周围5格范围内随机改造地形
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
                                    // 造山（升高地形）
                                    MapAction.increaseTile(tile, false, "flash");
                                }
                                else if (action == 1)
                                {
                                    // 种树（种植物）
                                    TopTileType forest = AssetManager.top_tiles.get("forest");
                                    if (forest != null)
                                    {
                                        MapAction.growGreens(tile, forest);
                                    }
                                }
                                else
                                {
                                    // 造水（变成液体）
                                    MapAction.setOcean(tile);
                                }
                            }
                            catch { }
                        }

                        // 超神（13阶）：还能创造生物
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
                                    // 在旁边创造一个普通人类
                                    World.world.units.spawnNewUnitByPlayer("human", tile, pSpawnSound: false);
                                }
                                catch { }
                            }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 创造世界能力异常: " + dsEx.Message); }

                // 步骤3：失控指数结算
                float externalGain = EnergyTurbulenceCalculator.ConsumeAnnualTurbulenceGain(actor);
                EnergyTurbulenceCalculator.SettleAnnualTurbulence(actor, externalGain);

                //  自动进入/排斥维度空间
                try
                {
                    int tier = CultivationData.GetRealmTier(actor);
                    bool isInDimension = CultivationData.IsInDimensionSpace(actor);

                    // 11阶以上自动登记为空间居民（v0.13.0 世界级：登记不切图，进入空间时随行）
                    if (tier >= 11 && !isInDimension)
                    {
                        Code.Dimension.DimensionRealmManager.RegisterAsInhabitant(actor);
                    }
                    // 非11阶单位已登记 → 取消登记
                    else if (tier < 11 && isInDimension)
                    {
                        Code.Dimension.DimensionRealmManager.UnregisterInhabitant(actor);
                        // 扣血惩罚
                        // 扣血惩罚：当前血量存在 actor.data.health（int类型）
                        try
                        {
                            var hpData = Code.Data.ActorDataAccessor.GetData(actor);
                            if (hpData != null) hpData.health = (int)(hpData.health * 0.9f);
                        }
                        catch { }
                        DSDebug.Verbose($"[GeneCultivation] 非11阶单位 {actor.name} 被排斥出维度空间，扣10%血");
                    }
                }
                catch (Exception e)
                {
                    DSDebug.Verbose($"[GeneCultivation] 自动进入维度空间失败: {e.Message}");
                }

                //  维度空间效果：修炼加速+失控消解
                try
                {
                    if (CultivationData.IsInDimensionSpace(actor))
                    {
                        // 修炼加速：额外获得100%超能能量
                        float currentQi = CultivationData.GetEnergy(actor);
                        float spaceBonus = currentQi * 1.0f;
                        if (spaceBonus > 1f)
                        {
                            CultivationData.SetEnergy(actor, currentQi + spaceBonus);
                        }

                        // 失控消解：额外降低5点失控指数
                        float turb = CultivationData.GetTurbulence(actor);
                        if (turb > 0f)
                        {
                            CultivationData.SetTurbulence(actor, Mathf.Max(0f, turb - 5f));
                        }

                        // 空间能量自动恢复（每年+10）
                        float spaceEnergy = CultivationData.GetDimensionSpaceEnergy(actor);
                        CultivationData.SetDimensionSpaceEnergy(actor, spaceEnergy + 10f);
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

                // 步骤4：深度觉醒经验积累
                EnergyTurbulenceCalculator.SettleEnlightenment(actor);
            // v0.35.3 (P2/P4)：按表达层级重算基因属性差 + 单属性上限
            try { Code.Realm.Genome.GeneStatBonus.ApplyAnnual(actor); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

                // 步骤4.5：能力掌控度提升（现代超能体系，替代印记系统）
                //  掌控度通过年度修炼自动提升，达到100才能突破
                SettleAnnualMastery(actor);

                // 步骤4.6：《超能协定》年度结算（v0.25.86）
                //  控制力亚线性累积（C2：年增 1+0.5·ln(1+C)）；失衡缺口推高既有失控指数（S1）
                Code.Realm.SuperpowerPact.SettleAnnual(actor);

                // 步骤4.8：基因图谱解锁检查（检查当前境界的基因节点是否满足解锁条件）
                long graphT0 = PerfMeter.Begin();
                try { SettleGeneGraph(actor); }
                finally { PerfMeter.End(PerfMeter.Section.SettleGraph, graphT0); }
            }

            if (Code.Core.GeneCultivationConfig.EnableAutoBreakthrough)
            {
                // 步骤5：进阶判定（v0.47.13：只入队——实测单次突破链 12ms，
                // 由驱动每帧做 1~2 个，避免它把某一帧的单位结算撑到 30ms）
                QueueBreakthrough(actor);
            }

            // 步骤6：失控惩罚应用
            EnergyTurbulenceCalculator.ApplyTurbulencePenalties(actor);

            // 步骤8：战斗位格防护（跨阶伤害衰减回溯）
            // v0.18.3：即时境界压制接管后，回溯式只在关闭即时压制时兜底，避免双重结算
            if (!DSConfigManager.EnableRealmSuppression)
            {
                Combat.CombatRank.ApplyCombatRankProtection(actor);
            }

            // 步骤9：状态持续时间递减（深度觉醒等）
            SettleStatusDurations(actor);

            // 步骤10：境界特色机制（每个境界独特的年度效果）
            long featT0 = PerfMeter.Begin();
            try { Realm.RealmFeatures.ApplyAnnualRealmFeatures(actor); }
            finally { PerfMeter.End(PerfMeter.Section.SettleFeatures, featT0); }

            // 步骤11：年度刷新称号（组织职位/基因变化自动反映；基因称号已缓存不会变）
            try { Code.Realm.TitleSuffixManager.UpdateTitleSuffix(actor); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 异常: " + dsEx.Message); }

            // 步骤12：组织贡献年度累积（按职位，供组织贡献榜/单位窗口显示）
            try
            {
                int sectRank = CultivationData.GetSectRank(actor);
                if (sectRank > 0)
                {
                    float contrib = Code.Sect.SectManager.GetAnnualContribution(sectRank);
                    if (contrib > 0f) CultivationData.AddSectContribution(actor, contrib);
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleSingleCultivator 组织贡献异常: " + dsEx.Message); }
        }

        /// <summary>年度能力掌控度提升（现代超能体系，替代印记系统）</summary>
        private static void SettleAnnualMastery(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return;

            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0 || tier >= 13) return; // 真神不需要再提升掌控度

                float currentMastery = CultivationData.GetMastery(actor);
                if (currentMastery >= 100f) return; // 已经完全掌控

                // 基础掌控度提升：低阶快，高阶慢
                // 1-3阶：每年15点，4-6阶：每年10点，7-9阶：每年7点，10-12阶：每年5点
                float baseGain = 15f;
                if (tier >= 4) baseGain = 10f;
                if (tier >= 7) baseGain = 7f;
                if (tier >= 10) baseGain = 5f;

                // 深度觉醒状态：×2.0
                float enlightMultiplier = CultivationData.GetEnlightenmentDuration(actor) > 0f ? 2.0f : 1.0f;

                // 修炼配置倍率
                float configMultiplier = CultivationConfig.CultivationRateMultiplier;

                // 基因节点修炼效率加成
                var geneEffects = GeneGraphManager.CalculateEffects(actor);
                float geneCultBonus = 1f + geneEffects.CultivationBonus / 100f;

                //  原版智力属性加成：smart/genius/blessed/scholar/mage等特质提升修炼速度
                float vanillaIntBonus = VanillaInteractionManager.GetCultivationSpeedMultiplier(actor);

                //  真神/超神纪元修炼加成：纪元主宰的基因染色体决定全局掌控度提升速度
                float eraCultBonus = 1f + GeneEnergyCalculator.GetEraCultivationBonus();

                // 计算最终提升
                float finalGain = baseGain * 1.0f * enlightMultiplier * configMultiplier * geneCultBonus * vanillaIntBonus * eraCultBonus;
                // v0.45.8：高倍速下掌控度增长×10，不然200年都攒不够100掌控度
                if (IsHighSpeed) finalGain *= 10f;

                // 随机波动（±20%）
                finalGain *= UnityEngine.Random.Range(0.8f, 1.2f);

                CultivationData.AddMastery(actor, finalGain);

                // P2 桥接：修炼产出同时喂入基因填点进度（§4.3，复用同一次产出，不另造数值）
                try { Code.Realm.Genome.GenomeCultivationProgress.AddProgress(actor, finalGain); }
                catch (Exception ge) { DSDebug.Warning($"基因填点异常: {ge.Message}"); }

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 能力掌控度提升 {finalGain:F1}  {CultivationData.GetMastery(actor):F1}/100");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"SettleAnnualMastery异常: {actor.getName()}, {e.Message}");
            }
        }

        /// <summary>基因图谱解锁检查（检查当前境界的基因节点是否满足解锁条件）</summary>
        private static void SettleGeneGraph(Actor actor)
        {
            if (actor == null || !CultivationData.IsAscended(actor)) return;

            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0 || tier > 13) return;

                // 更新进度数据
                CultivationData.AddGeneContinuousYear(actor);

                float corruption = CultivationData.GetTurbulence(actor);
                if (corruption < 40f)
                {
                    CultivationData.AddGeneLowCorrYear(actor);
                }
                else
                {
                    CultivationData.ResetGeneLowCorrYears(actor);
                    CultivationData.ResetGeneContinuousYears(actor); // 修炼失衡，连续修炼中断
                }

                // 如果有场域，增加场域维持天数（简化处理，每年365天）
                if (tier >= 6)
                {
                    CultivationData.AddGeneDomainDay(actor);
                }

                // 如果深度觉醒状态激活，增加深度觉醒次数
                if (CultivationData.GetEnlightenmentDuration(actor) > 0f)
                {
                    CultivationData.AddGeneDeepEnlight(actor);
                }

                // 检查当前境界的所有基因节点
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
                            // 顶点基因（第6表达层级·离终极最近）：同染色体链式递进解锁
                            // 必须走完本染色体前5表达层级递进链（15）才能触及本染色体顶点（6）
                            unlocked = CanUnlockRitualElement(actor, node.Id);
                            break;

                                                case Realm.GeneUnlockType.Special:
                            // 特殊条件：达到境界自动解锁
                            unlocked = true;
                            break;

                        case Realm.GeneUnlockType.SourceUnknown:
                            // 未知：本源未展开，当前无法主动获得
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

                //  基因突变机制：完成基因任务后按概率获得，未获得可重复尝试（下一年度）
                try { GeneMutationSystem.AnnualMutationCheck(actor); } catch (Exception e) { DSDebug.Warning($"基因突变异常: {e.Message}"); }
                //  P2 桥接：突变激活的新基因位点有空立即挂载（位点满则留待填点队列）
                try { Code.Realm.Genome.GenomeMutation.SyncAfterMutation(actor); } catch (Exception e) { DSDebug.Warning($"基因挂载异常: {e.Message}"); }
                // 修炼时缓慢提升基因表达层级
                try { Code.Realm.GeneExpressionSystem.CultivationExpressionUpgrade(actor); } catch (Exception e) { DSDebug.Warning($"基因表达提升异常: {e.Message}"); }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"SettleGeneGraph异常: {actor.getName()}, {e.Message}");
            }
        }

        /// <summary>
        /// 顶点基因（第6表达层级·各染色体终点）解锁判定 = 同染色体链式递进 + 各基因差异化条件：
        /// 同染色体前5表达层级全部解锁走完本染色体递进链（15）才能触及本染色体顶点（6）。
        /// 在此基础上，每个第6表达层级基因有各自的额外解锁条件（利用UnlockParam作为阈值参数）：
        ///   超越=金色染色体/登神种族达成；暗物质=基因接近全解锁；
        ///   辐射=累计击杀达标；核力=连续修炼年数达标；折叠=低失控指数；
        ///   量子=深度觉醒经验达标；共鸣=组织高层；真理=全基因图鉴接近完成。
        /// 真理（48号·宇宙终极法则）成神判定在 TraitManager.CanAscendToGod 中单独把关。
        /// </summary>
        private static bool CanUnlockRitualElement(Actor actor, string elementId)
        {
            var elem = ElementDef.GetById(elementId);
            if (elem == null) return false;

            var unlocked = CultivationData.GetUnlockedElements(actor);
            if (unlocked == null || unlocked.Count == 0) return false;

            // 深度：同染色体前5表达层级全部解锁（所有第6表达层级基因的共同基础条件）
            for (int p = 1; p <= 5; p++)
            {
                var prev = ElementDef.GetByGroupPeriod(elem.Group, p);
                if (prev == null) continue;
                if (!unlocked.Contains(prev.Id)) return false;
            }

            // 差异化：各基因额外解锁条件（UnlockParam作为阈值参数，40~54）
            float param = elem.UnlockParam;
            switch (elementId)
            {
                case "gene_organ_function": // 超越（生命染色体顶点）：金色染色体/登神种族达成
                    if (!Code.Realm.TranscendentSpeciesSystem.IsTranscendent(actor))
                    {
                        // 未达登神种族则检查完美生命基因特质
                        if (!actor.hasTrait("ds_perfect_life")) return false;
                    }
                    break;

                case "gene_energy_supply": // 能量供给（超能染色体顶点）：解锁至少20个基因
                    if (unlocked.Count < 20) return false;
                    break;

                case "gene_reaction_speed": // 辐射（能量染色体顶点）：累计击杀数达标
                    if (CultivationData.GetGeneCombatKills(actor) < (int)param) return false;
                    break;

                case "gene_creativity": // 核力（力场染色体顶点）：连续修炼年数达标
                    if (CultivationData.GetGeneContinuousYears(actor) < (int)param) return false;
                    break;

                case "gene_proprioception": // 折叠（时空染色体顶点）：低失控指数（空间折叠需要精密控制）
                    if (CultivationData.GetTurbulence(actor) > param) return false;
                    break;

                case "gene_energy_manipulation": // 量子（信息染色体顶点）：深度觉醒经验达标（param×100）
                    if (CultivationData.GetEnlightenmentExp(actor) < param * 100f) return false;
                    break;

                case "gene_willpower": // 共鸣（意识染色体顶点）：组织高层（职位3，共鸣需要组织连接）
                    if (CultivationData.GetSectRank(actor) < 3) return false;
                    break;

                case "gene_life_sublimation": // 真理（概念染色体顶点）：全基因图鉴接近完成（40/48已知基因）
                    if (unlocked.Count < 40) return false;
                    break;

                default:
                    // 未知第6表达层级基因：仅需同染色体前5表达层级（向后兼容）
                    break;
            }

            return true;
        }

        /// <summary>状态持续时间递减（深度觉醒等有持续时间的状态）</summary>
        private static void SettleStatusDurations(Actor actor)
        {
            // 深度觉醒状态递减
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

            //  技能状态效果能量维持消耗
            // 活跃技能状态（ds_ability_*）每年消耗能量维持，能量不足则状态效果提前消失
            try
            {
                if (actor != null && actor.isAlive() && CultivationData.IsAscended(actor))
                {
                    var allAbilities = Realm.RealmAbilities.GetAllAbilities();
                    if (allAbilities != null)
                    {
                        float totalUpkeepCost = 0f;
                        // v0.47.0：复用静态列表，避免每单位每年 new 一个 List
                        var activeAbilities = _statusUpkeepBuffer;
                        activeAbilities.Clear();

                        foreach (var kvp in allAbilities)
                        {
                            var ability = kvp.Value;
                            if (ability == null) continue;
                            // 只对增益型/持续型技能收取维持消耗（伤害型是瞬时的，不维持）
                            if (ability.Type != Realm.AbilityType.Buff &&
                                ability.Type != Realm.AbilityType.Ultimate &&
                                ability.Type != Realm.AbilityType.Heal)
                                continue;

                            // 直接调用hasStatus方法
                            bool hasStatus = false;
                            try
                            {
                                hasStatus = actor.hasStatus(ability.Id);
                            } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleStatusDurations 异常: " + dsEx.Message); }
                            
                            if (hasStatus)
                            {
                                activeAbilities.Add(ability);
                                // 维持消耗 = 技能释放消耗的10%/年
                                totalUpkeepCost += ability.EnergyCost * 0.10f;
                            }
                        }

                        if (activeAbilities.Count > 0 && totalUpkeepCost > 0f)
                        {
                            float currentEnergy = CultivationData.GetEnergy(actor);
                            if (currentEnergy >= totalUpkeepCost)
                            {
                                // 能量足够，扣除维持消耗
                                CultivationData.SetEnergy(actor, currentEnergy - totalUpkeepCost);
                            }
                            else
                            {
                                // 能量不足，移除所有活跃技能状态效果
                                foreach (var ability in activeAbilities)
                                {
                                    try { Code.Core.DSStatusManager.RemoveStatus(actor, ability.Id); } catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] SettleStatusDurations 异常: " + dsEx.Message); }
                                }
                                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 超能能量不足，{activeAbilities.Count}个技能状态效果提前消散");
                            }
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"技能维持消耗结算异常: {e.Message}");
            }
        }

    }
}
