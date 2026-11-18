// ============================================================
// 文件: AnnualTickManager.World.cs
// 职责: AnnualTickManager 的 组织/清理/统计与队列门面（v0.48.0 机械拆分）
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
        /// <summary>
        /// 自动创立组织（年度Tick调用）
        /// 高阶无组织超能者有概率自动创立组织，不需要玩家手动操作
        /// </summary>
        private static void AutoFoundSects()
        {
            // v0.26.28：异能组织系统关闭时不做任何自动创立/招募
            try
            {
                int foundedCount = 0;
                // 组织数量上限：全局最多10个，满了不再自动创立（防组织爆炸）
                if (Sect.SectManager.GetAllSects().Count >= 10) return;
                var snapshot = new List<long>(_activeCultivatorIds);

                foreach (long id in snapshot)
                {
                    Actor actor = FindActorById(id);
                    if (actor == null || !actor.isAlive()) continue;
                    if (!CultivationData.IsAscended(actor)) continue;

                    int tier = CultivationData.GetRealmTier(actor);
                    string sectId = CultivationData.GetSectId(actor);

                    // 只有3阶以上、无组织的超能者才可能自动创立组织
                    if (tier < 3 || !string.IsNullOrEmpty(sectId)) continue;

                    // 创立概率：境界越高概率越大
                    // 3阶: 2%, 4阶: 3%, 5阶: 5%, 6阶: 8%, 7阶: 12%, 8阶+: 15%
                    float foundChance = tier switch
                    {
                        3 => 0.02f,
                        4 => 0.03f,
                        5 => 0.05f,
                        6 => 0.08f,
                        7 => 0.12f,
                        _ => 0.15f
                    };

                    if (UnityEngine.Random.value <= foundChance)
                    {
                        // 自动生成组织名称
                        string sectName = Sect.SectManager.GenerateRandomSectName();

                        // 创立组织
                        var sect = Sect.SectManager.FoundSect(actor, sectName);
                        if (sect != null)
                        {
                            foundedCount++;
                            DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 自动创立组织 [{sectName}]");

                            // 记录到事件管理器（个人史诗风格）
                            DSEventManager.RecordEvent(
                                DSEventType.Faction,
                                string.Format(UILocalization.Get("sect_founded_notify"), TitleSuffixManager.ExtractBaseName(actor.getName()), tier, sectName),
                                "",
                                Code.Realm.TitleSuffixManager.GetBaseName(actor),
                                actor.getID(), 0, actor);
                        }
                    }
                }

                if (foundedCount > 0)
                {
                    DSDebug.Verbose($"自动创立组织: {foundedCount}个");
                }
            }
            catch (Exception e)
            {
                DSDebug.Error("自动创立组织异常: " + e.Message);
            }
        }

        // ============================================================
        //  工具方法
        // ============================================================

        private static void CleanupInactiveCultivators()
        {
            // v0.47.0：倒序 + O(1) 摘除，同时把 set 里的失联 id 一起清掉
            // （旧实现只清 List 不清 Set，id 一旦被动过，之后 RegisterCultivator 会因为 set 里还有而拒绝重新登记）
            for (int i = _activeCultivatorIds.Count - 1; i >= 0; i--)
            {
                long id = _activeCultivatorIds[i];
                Actor actor = FindActorById(id);
                if (actor == null || !actor.isAlive())
                {
                    _activeCultivatorSet.Remove(id);
                    int last = _activeCultivatorIds.Count - 1;
                    if (i != last)
                    {
                        long moved = _activeCultivatorIds[last];
                        _activeCultivatorIds[i] = moved;
                        _activeIndex[moved] = i;
                    }
                    _activeCultivatorIds.RemoveAt(last);
                    _activeIndex.Remove(id);
                }
            }
        }

        /// <summary>判断是否为智慧生物（凡人觉醒前置）</summary>
        /// <remarks>
        /// 判定标准（严格接轨原版游戏）：
        /// 1. 种族 brain 属性为 true（原版智慧种族：人类/精灵/矮人/兽人等）
        /// 2. 拥有 civilized（文明化）特质（非智慧种族通过超能/进化开智后）
        /// 注意：动物天生不是智慧生物，必须通过超能觉醒达到3阶后获得 civilized 特质才能修炼
        /// </remarks>
        // v0.47.7：brain 字段按 asset 类型缓存。IsHumanoidCivilized 在「每单位每年」的结算里被调用
        // （EnergyTurbulenceCalculator.SettleAnnualQi 也会问一次），原来每次 GetField 两次反射。
        private static readonly Dictionary<Type, System.Reflection.FieldInfo> _brainFieldCache =
            new Dictionary<Type, System.Reflection.FieldInfo>();

        private static bool HasBrainFlag(object asset)
        {
            if (asset == null) return false;
            Type t = asset.GetType();
            System.Reflection.FieldInfo f;
            if (!_brainFieldCache.TryGetValue(t, out f))
            {
                f = t.GetField("brain",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                _brainFieldCache[t] = f;
            }
            if (f == null) return false;
            object v = f.GetValue(asset);
            return v is bool b && b;
        }

        public static bool IsHumanoidCivilized(Actor actor)
        {
            if (actor == null) return false;

            // 判断标准1：种族脑属性（原版智慧种族天生具有脑属性）
            try
            {
                // 有王国时通过 kingdom.asset.brain 判断
                if (actor.kingdom != null && actor.kingdom.asset != null)
                {
                    if (HasBrainFlag(actor.kingdom.asset)) return true;
                }
                // 无王国时通过种族 asset 判断
                if (actor.asset != null)
                {
                    if (HasBrainFlag(actor.asset)) return true;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] IsHumanoidCivilized 异常: " + dsEx.Message); }

            // 判断标准2：civilized（文明化）特质非智慧种族通过超能或进化开智后获得
            if (actor.hasTrait("civilized"))
                return true;

            return false;
        }

        /// <summary>
        /// 获取全局修行统计快照（用于超能图鉴面板）。
        /// 面板读取快照，不实时全图遍历。
        /// </summary>
        public static CultivationStats GetStatsSnapshot()
        {
            var stats = new CultivationStats();
            var snapshot = new List<long>(_activeCultivatorIds);

            foreach (long id in snapshot)
            {
                Actor actor = FindActorById(id);
                if (actor == null) continue;

                stats.TotalCultivators++;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier >= 1 && tier <= 4) stats.MortalRealm++;
                else if (tier >= 5 && tier <= 9) stats.CultivatorRealm++;
                else if (tier == 10 || tier == 11) stats.SanctuaryCount++;
                else if (tier == 12) stats.Demigod++;
                else if (tier == 13) stats.TrueGod++;

                stats.TotalTurbulence += CultivationData.GetTurbulence(actor);
            }

            if (stats.TotalCultivators > 0)
                stats.AverageTurbulence = stats.TotalTurbulence / stats.TotalCultivators;

            return stats;
        }

        // 单位年度结算队列（v0.47.24：实现迁到 UnitSettleQueue，这里保留公开签名）
        public static bool HasPendingUnitWork => UnitSettleQueue.HasPendingUnitWork;
        public static int PendingUnitCount => UnitSettleQueue.PendingUnitCount;
        public static int DroppedUnitSettleCount => UnitSettleQueue.DroppedUnitSettleCount;
        public static void EnqueueUnitSettlement(List<long> pIds, bool pRunBackfill) { UnitSettleQueue.EnqueueUnitSettlement(pIds, pRunBackfill); }
        public static void FlushUnitSettlement(float pMsBudget, int pHardCap = 400) { UnitSettleQueue.FlushUnitSettlement(pMsBudget, pHardCap); }
        // 年龄队列（v0.47.23：实现迁到 AgeQueue，这里保留公开签名）
        public static void QueueAgeTick(Actor actor) { AgeQueue.QueueAgeTick(actor); }
        public static void DrainAgeQueue(float pMsBudget, int pMaxItems = 512) { AgeQueue.DrainAgeQueue(pMsBudget, pMaxItems); }
        public static bool OnActorAgeUpdated(Actor actor) { return AgeQueue.OnActorAgeUpdated(actor); }
    }
}
