// ============================================================

using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public static partial class RealmJudge
    {
        public static int GetWorldTrueGodCount()
        {
            return GetTierCount(13);
        }

        /// <summary>获取当前世界的真神级（12阶）数量（用缓存）</summary>
        public static int GetWorldAscendedCount()
        {
            return GetTierCount(12);
        }

        /// <summary>获取指定境界的存活数量上限</summary>
        public static int GetTierCap(int tier)
        {
            if (tier >= 13) return MAX_TRUEGOD_COUNT;
            if (tier == 12) return MAX_ASCENDED_COUNT;
            if (tier == 11) return MAX_DOMAIN_LORD_COUNT;
            if (tier == 10) return MAX_APOSTLE_COUNT;
            return int.MaxValue; // 9阶及以下无限制
        }

        /// <summary>
        /// 启动时修剪溢出的高阶单位（两者结合方案）
        /// 如果超过上限+5，杀掉最弱小的，降到上限+5，然后自然淘汰
        /// </summary>
        public static void TrimTierOverflow()
        {
            try
            {
                // 检查13阶超神级
                int trueGodCount = GetWorldTrueGodCount();
                int trueGodCap = MAX_TRUEGOD_COUNT;
                int trueGodSoftCap = trueGodCap + 3; // 软上限=上限+3
                if (trueGodCount > trueGodSoftCap)
                {
                    TrimTierToSoftCap(13, trueGodSoftCap);
                }

                // 检查12阶真神级
                int ascendedCount = GetWorldAscendedCount();
                int ascendedCap = MAX_ASCENDED_COUNT;
                int ascendedSoftCap = ascendedCap + 3; // 软上限=上限+3
                if (ascendedCount > ascendedSoftCap)
                {
                    TrimTierToSoftCap(12, ascendedSoftCap);
                }

                // 检查11阶登神级
                int domainLordCount = RealmTierCounter.AliveCount(11);
                int domainLordCap = MAX_DOMAIN_LORD_COUNT;
                int domainLordSoftCap = domainLordCap + 3; // 软上限=上限+3
                if (domainLordCount > domainLordSoftCap)
                {
                    TrimTierToSoftCap(11, domainLordSoftCap);
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 修剪溢出高阶单位失败: {e.Message}");
            }
        }

        /// <summary>将指定境界的单位数量修剪到软上限（杀掉最弱小的）</summary>
        private static void TrimTierToSoftCap(int tier, int softCap)
        {
            var actorsAtTier = new List<Actor>();
            foreach (var actor in World.world.units)
            {
                if (actor == null || !actor.isAlive()) continue;
                int actorTier = CultivationData.GetRealmTier(actor);
                if ((tier >= 13 && actorTier >= 13) || (tier == 12 && actorTier == 12) || (tier == 11 && actorTier == 11))
                {
                    actorsAtTier.Add(actor);
                }
            }

            if (actorsAtTier.Count <= softCap) return;

            // 按战力排序（升序，最弱的在前）
            actorsAtTier.Sort((a, b) => CalculateCombatPower(a).CompareTo(CalculateCombatPower(b)));

            // 杀掉最弱小的，直到降到软上限
            int toKill = actorsAtTier.Count - softCap;
            string tierName = UILocalization.GetTierName(tier);
            DSDebug.Warning($"[GeneCultivation] {tierName}数量溢出（{actorsAtTier.Count}人），修剪最弱的{toKill}人，降到{softCap}人");

            for (int i = 0; i < toKill; i++)
            {
                var weakActor = actorsAtTier[i];
                if (weakActor != null && weakActor.isAlive())
                {
                    // 直接杀死（不触发战斗，因为是启动时的清理）
                    try
                    {
                        var killMethod = weakActor.GetType().GetMethod("kill",
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (killMethod != null)
                        {
                            killMethod.Invoke(weakActor, new object[] { null, null });
                        }
                    }
                    catch { }
                }
            }
        }

        /// <summary>计算单位的战力（用于挑战上位的胜率计算）</summary>
        /// <remarks>
        /// 战力 = 最大生命值 × (1 + 攻击力/100) × (1 + 境界加成) × (1 + 基因能量加成)
        /// 强者更容易获胜，但保留一定随机性（弱者也有逆袭的可能）
        /// </remarks>
        private static float CalculateCombatPower(Actor actor)
        {
            if (actor == null) return 1f;
            try
            {
                // 基础属性
                float maxHealth = actor.getMaxHealth();
                float attack = 0f;
                float defense = 0f;
                try
                {
                    // 通过反射获取攻击力和防御力（stats字典）
                    var statsField = actor.GetType().GetField("stats",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (statsField != null)
                    {
                        var stats = statsField.GetValue(actor);
                        if (stats != null)
                        {
                            var attackProp = stats.GetType().GetProperty("attack");
                            var defenseProp = stats.GetType().GetProperty("defense");
                            if (attackProp != null) attack = (float)attackProp.GetValue(stats);
                            if (defenseProp != null) defense = (float)defenseProp.GetValue(stats);
                        }
                    }
                }
                catch { /* 反射失败时使用默认值 */ }

                // 境界加成：每阶+10%
                int tier = CultivationData.GetRealmTier(actor);
                float tierBonus = 1f + tier * 0.10f;

                // 基因能量加成（GE公式）
                float geBonus = 1f;
                try
                {
                    geBonus += Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                }
                catch { /* GE计算失败时使用默认值 */ }

                // 战力 = 最大生命值 × (1 + 攻击力/100) × (1 + 防御力/200) × 境界加成 × 基因能量加成
                float power = maxHealth * (1f + attack / 100f) * (1f + defense / 200f) * tierBonus * geBonus;
                return Mathf.Max(1f, power);
            }
            catch
            {
                return 1f;
            }
        }

                /// <summary>
        /// 确保指定境界有空位。如果达到上限，随机杀死一个同境界单位腾出位置。
        /// 弱肉强食：高位阶名额有限，后来者要上位，旧人就得陨落。
        /// </summary>
        /// <param name="tier">目标境界</param>
        /// <param name="excludeActor">要突破的单位（不杀自己）</param>
        /// <returns>true表示有空位（或已杀出人空位），false表示无法腾出空位</returns>
        public static bool EnsureTierSlot(int tier, Actor excludeActor)
        {
            int cap = GetTierCap(tier);
            if (cap == int.MaxValue) return true; // 无限制境界

            // 计算当前境界的存活数量
            int currentCount = 0;
            if (tier >= 13)
                currentCount = GetWorldTrueGodCount();
            else if (tier == 12)
                currentCount = GetWorldAscendedCount();
            else if (tier == 11)
                currentCount = RealmTierCounter.AliveCount(11);
            else if (tier == 10)
                currentCount = RealmTierCounter.AliveCount(10);
            if (currentCount < cap) return true; // 还有空位

            // 年度挑战次数限制：每年最多触发MaxChallengesPerYear次挑战上位
            int currentYear = (int)(World.world.getCurWorldTime() / 365.0);
            if (currentYear != _lastChallengeYear)
            {
                _lastChallengeYear = currentYear;
                _yearlyChallengeCount = 0;
            }
            if (_yearlyChallengeCount >= MaxChallengesPerYear)
            {
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(tier)}阶年度挑战次数已用完（{MaxChallengesPerYear}次），{excludeActor?.getName()} 今年无法挑战");
                return false;
            }
            _yearlyChallengeCount++;

            // 达到上限，突破者必须主动挑战一个同境界单位，胜者上位
            var candidates = new System.Collections.Generic.List<Actor>();

            // v0.39.47：优先用境界单位缓存（最多 0.5 秒旧），避免每次突破都扫全图找挑战者
            List<Actor> cachedAtTier;
            if (RealmTierCounter.ActorsCache.TryGetValue(tier, out cachedAtTier) && cachedAtTier != null)
            {
                for (int i = 0; i < cachedAtTier.Count; i++)
                {
                    Actor a = cachedAtTier[i];
                    if (a == null || !a.isAlive() || a == excludeActor) continue;
                    int at = CultivationData.GetRealmTier(a);
                    if ((tier >= 13 && at >= 13) || (tier == 12 && at == 12) ||
                        (tier == 11 && at == 11) || (tier == 10 && at == 10))
                    {
                        candidates.Add(a);
                    }
                }
            }
            else
            {
                foreach (var actor in World.world.units)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    if (actor == excludeActor) continue;
                    int actorTier = CultivationData.GetRealmTier(actor);
                    if ((tier >= 13 && actorTier >= 13) || 
                        (tier == 12 && actorTier == 12) || 
                        (tier == 11 && actorTier == 11) ||
                        (tier == 10 && actorTier == 10))
                    {
                        candidates.Add(actor);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                DSDebug.Verbose($"[GeneCultivation] {tier}阶名额已满（{cap}人），但找不到可挑战的同阶单位，{excludeActor?.getName()} 无法突破");
                return false;
            }

            // 突破者选择一个同境界单位挑战（随机选择目标）
            Actor victim = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            string tierName = UILocalization.GetTierName(tier);
            string victimName = victim.getName();
            string challengerName = excludeActor?.getName() ?? "未知";

            // 挑战者进入"破境之势"状态（临时属性加成，战斗结束后消失）
            // 11阶挑战12阶需要巨大加成，否则永远打不过
            try { excludeActor.addTrait(TraitManager.STATUS_BREAKTHROUGH_MOMENTUM); } catch { }

            // 直接触发原版战斗，让两个单位真的打，原版战斗系统自己决定胜负
            // 不再离线模拟算胜负
            StartChallengeDuelCoroutineReal(excludeActor, victim, tier);
            return true; // 暂时返回true，战斗结果在协程里处理
        }

        /// <summary>启动真正的原版战斗协程（不提前算胜负，让原版战斗系统自己打）</summary>
        private static void StartChallengeDuelCoroutineReal(Actor challenger, Actor defender, int tier)
        {
            try
            {
                // 找到AnnualTickDriver实例
                var driver = GameObject.FindObjectOfType<Code.Core.AnnualTickDriver>();
                if (driver != null)
                {
                    driver.StartCoroutine(driver.ChallengeDuelRealCoroutine(challenger, defender, tier));
                }
                else
                {
                    DSDebug.Warning("[GeneCultivation] 找不到AnnualTickDriver，挑战战斗无法启动");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] 启动战斗协程失败: {e.Message}");
            }
        }

    }
}
