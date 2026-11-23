using System;
using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Realm
{
    /// <summary>
    /// 超能领域系统：领域对抗、压制与争夺机制
    /// v0.39.42：脉冲从「年度结算」改到每帧驱动里每秒节流（CombatFxDirector.Tick）
    ///           并按元素系（14 系）做效果差异化
    /// </summary>
    public static class DSDomainSystem
    {
        public const float PulseIntervalSeconds = 2.5f;   // v0.45.1：1s→2.5s，降频防高人口卡死
        public const int BaseRadiusTiles = 12;           // v0.45.1：20→12，缩小扫描范围

        // 活跃单位：参战即登记，6 秒无战斗自动过期（不扫全图）
        private const float ACTIVE_TIMEOUT = 6f;
        private const int MAX_ACTIVE = 64;

        internal static readonly Dictionary<Actor, float> s_active = new Dictionary<Actor, float>();
        private static readonly List<Actor> s_activeBuf = new List<Actor>();
        /// <summary>按 Pulse 节拍刷新的压制结果缓存；视觉层只读缓存，不做近邻扫描。</summary>
        internal static readonly Dictionary<Actor, bool> s_suppressed = new Dictionary<Actor, bool>();
        private static float s_nextPulse;

        /// <summary>脉冲间隔：高倍速下进一步降频，避免疯狂扫描卡死。v0.45.2。</summary>
        private static float PulseInterval => Code.Core.AnnualTickManager.IsHighSpeed ? 5f : 2.5f;

        private static readonly HashSet<long> s_seen = new HashSet<long>();
        private static Action<Actor> s_pulseCb;
        private static Actor s_pulseCaster;
        private static float s_pulseDamageMul = 1f;
        private static string s_pulseElement;
        private static float s_pulseDamageDone;

        /// <summary>登记"活跃单位"（由 CombatFxDirector.HitImpact 调用）</summary>
        public static void RegisterActive(Actor a)
        {
            if (a == null) return;
            float now = Time.unscaledTime;
            if (s_active.Count > MAX_ACTIVE) PurgeStale(now);
            s_active[a] = now;
        }

        /// <summary>每秒节流：只对活跃的 6 阶以上单位跑一次领域脉冲</summary>
        public static void TickAuras()
        {
            float now = Time.unscaledTime;
            if (now < s_nextPulse) return;
            s_nextPulse = now + PulseInterval;

            PurgeStale(now);
            if (s_active.Count == 0) return;

            s_activeBuf.Clear();
            foreach (var kv in s_active) s_activeBuf.Add(kv.Key);

            for (int i = 0; i < s_activeBuf.Count; i++)
            {
                Actor a = s_activeBuf[i];
                if (a == null || !a.isAlive()) continue;
                if (CultivationData.GetRealmTier(a) < 6) continue;   // 6 阶以下没有领域
                // v0.45.1：屏幕外的单位跳过脉冲，不做区域扫描（防高人口卡死）
                if (!Code.Combat.Fx.CombatFxCore.OnScreen(a.current_position, 5f)) continue;
                Pulse(a);
            }
            s_activeBuf.Clear();
        }

        /// <summary>换档/清场：清空活跃名单与节流计时</summary>
        public static void ClearActive()
        {
            s_active.Clear();
            s_activeBuf.Clear();
            s_suppressed.Clear();
            s_nextPulse = 0f;
        }

        private static void PurgeStale(float now)
        {
            s_activeBuf.Clear();
            foreach (var kv in s_active)
            {
                if (kv.Key == null || !kv.Key.isAlive() || now - kv.Value > ACTIVE_TIMEOUT)
                    s_activeBuf.Add(kv.Key);
            }
            for (int i = 0; i < s_activeBuf.Count; i++)
            {
                s_active.Remove(s_activeBuf[i]);
                s_suppressed.Remove(s_activeBuf[i]);
            }
            s_activeBuf.Clear();
        }

        /// <summary>把当前活跃单位填入缓冲（视觉服务遍历用，避免视觉层再扫全图）。</summary>
        internal static void CopyActive(List<Actor> pBuf)
        {
            pBuf.Clear();
            foreach (var kv in s_active) pBuf.Add(kv.Key);
        }

        /// <summary>读取 Pulse 节拍刷新的压制缓存；无记录视为未压制。视觉层禁止自行调 <see cref="IsSuppressed"/>。</summary>
        internal static bool IsSuppressedCached(Actor pActor)
        {
            return pActor != null && s_suppressed.TryGetValue(pActor, out bool v) && v;
        }

        /// <summary>
        /// 检查领域是否被压制（同阶或更高阶的单位进入领域时，领域效果减半）
        /// </summary>
        public static bool IsSuppressed(Actor caster)
        {
            if (caster == null || World.world == null) return false;
            
            int casterTier = CultivationData.GetRealmTier(caster);
            if (casterTier < 6) return true; // 6阶以下没有领域

            // 检查范围内有没有同阶或更高阶的敌人
            int radius = GetRadiusTiles(caster);
            WorldTile center = World.world.GetTileSimple((int)caster.current_position.x, (int)caster.current_position.y);
            if (center == null) return false;

            int chunkScan = (radius + 15) / 16 + 1;
            var list = Code.Core.WorldQuery.SnapshotNearby(center, chunkScan, radius, false);
            if (list == null) return false;

            long casterId = caster.getID();
            s_seen.Clear();
            
            foreach (Actor u in list)
            {
                if (u == null || !u.isAlive()) continue;
                long uid = u.getID();
                if (uid == casterId) continue;
                if (!s_seen.Add(uid)) continue;
                
                // 只检查敌对单位
                try
                {
                    if (!(caster.kingdom?.isEnemy(u.kingdom) ?? true)) continue;
                }
                catch { continue; }
                
                int uTier = CultivationData.GetRealmTier(u);
                if (uTier >= casterTier)
                {
                    return true; // 有同阶或更高阶的敌人，领域被压制
                }
            }
            return false;
        }

        /// <summary>
        /// 获取领域半径
        /// </summary>
        public static int GetRadiusTiles(Actor caster)
        {
            if (caster == null) return BaseRadiusTiles;
            int tier = CultivationData.GetRealmTier(caster);
            int radius = BaseRadiusTiles;
            
            // 高阶增加半径
            if (tier >= 9) radius += 5;
            if (tier >= 11) radius += 5;
            if (tier >= 12) radius += 5;
            if (tier >= 13) radius += 10;
            
            return radius;
        }

        /// <summary>
        /// 领域脉冲：对范围内所有敌人造成效果（元素系差异化）
        /// </summary>
        public static void Pulse(Actor caster)
        {
            if (caster == null || !caster.isAlive() || World.world == null) return;
            int tier = CultivationData.GetRealmTier(caster);
            if (tier < 6) return; // 6阶以下没有领域
            
            bool suppressed = IsSuppressed(caster);
            s_pulseDamageMul = suppressed ? 0.5f : 1f; // 被压制时伤害减半
            s_suppressed[caster] = suppressed;          // 视觉层只读此缓存，不重复近邻扫描

            s_pulseElement = Code.Combat.Fx.ElementTraceFx.PrimaryElement(caster);
            s_pulseDamageDone = 0f;

            s_pulseCaster = caster;
            s_pulseCb = OnPulseEnemy;
            
            int radius = GetRadiusTiles(caster);
            WorldTile center = World.world.GetTileSimple((int)caster.current_position.x, (int)caster.current_position.y);
            if (center == null) return;

            int chunkScan = (radius + 15) / 16 + 1;
            s_seen.Clear();
            long casterId = caster.getID();
            
            var list = Code.Core.WorldQuery.SnapshotNearby(center, chunkScan, radius, false);
            if (list == null) return;

            foreach (Actor u in list)
            {
                if (u == null || !u.isAlive() || Code.Data.ActorDataAccessor.GetData(u) == null) continue;
                long uid = u.getID();
                if (uid == casterId) continue;
                if (!s_seen.Add(uid)) continue;
                
                // 只处理敌对单位
                try
                {
                    if (!(caster.kingdom?.isEnemy(u.kingdom) ?? true)) continue;
                }
                catch { continue; }

                s_pulseCb(u);
            }

            s_pulseCaster = null;
            s_pulseCb = null;

            // 自身效果：每次脉冲只结算一次（不随敌人数叠加）
            ApplyDomainSelfEffect(caster, s_pulseElement);
        }

        /// <summary>
        /// 对单个敌人施加领域效果
        /// </summary>
        private static void OnPulseEnemy(Actor u)
        {
            Actor caster = s_pulseCaster;
            if (caster == null || u == null) return;

            int tier = CultivationData.GetRealmTier(caster);
            float atk = 0f;
            try { var cs = Code.Data.ActorDataAccessor.GetStats(caster); if (cs != null) atk = cs["damage"]; } catch { }
            
            if (atk <= 0f) return;
            float damage = atk * 0.1f * s_pulseDamageMul; // 每秒造成10%攻击力的伤害

            // 不同阶位的额外效果
            if (tier >= 9)
            {
                // 天灾领域：额外造成能量伤害
                damage *= 1.5f;
            }
            if (tier >= 11)
            {
                // 圣域：额外降低敌人属性
                try { var us = Code.Data.ActorDataAccessor.GetStats(u); if (us != null) us["damage"] = Mathf.Max(0f, us["damage"] * 0.95f); } catch { }
            }
            if (tier >= 12)
            {
                // 神域：全属性降低
                try { var us = Code.Data.ActorDataAccessor.GetStats(u); if (us != null) { us["strength"] = Mathf.Max(0f, us["strength"] * 0.95f); us["intelligence"] = Mathf.Max(0f, us["intelligence"] * 0.95f); } } catch { }
            }
            if (tier >= 13)
            {
                // 超神领域：法则伤害，无视防御
                damage *= 2f;
            }

            // 造成伤害
            bool hitOk = false;
            try
            {
                u.getHit(damage, false, AttackType.Other, caster, false, false, true);
                hitOk = true;
            }
            catch { }
            if (hitOk) s_pulseDamageDone += damage;

            // v0.39.42：元素系差异化（叠加在伤害与阶位加成之上）
            ApplyDomainEnemyEffect(caster, u, s_pulseElement, damage);
        }

        /// <summary>14 系领域：对敌人的差异化效果</summary>
        private static void ApplyDomainEnemyEffect(Actor caster, Actor target, string element, float damage)
        {
            if (target == null || !target.isAlive()) return;
            switch (element)
            {
                case "fire":
                    SafeStatus(target, "burning", 3f);          // 灼烧
                    break;
                case "ice":
                    SafeStatus(target, "frozen", 2f);           // 减速/冻结
                    break;
                case "thunder":
                    if (UnityEngine.Random.value < 0.3f) SafeStatus(target, "stunned", 1.5f);   // 概率麻痹
                    break;
                case "water":
                    SafeStatus(target, "frozen", 1.5f);         // 减速（自身回血见 self）
                    break;
                case "wind":
                    SafeStatus(target, "slowness", 2f);         // 移速降低
                    break;
                case "earth":
                    SafeStatus(target, "frozen", 1.5f);         // 减速（自身减伤见 self）
                    break;
                case "wood":
                    break;                                      // 纯回复型
                case "metal":
                    SafeStatus(target, "weakened", 4f);         // 破甲：虚弱
                    break;
                case "light":
                    SafeStatus(target, "weakened", 3f);         // 减攻击
                    break;
                case "dark":
                    SafeStatus(target, "poisoned", 4f);         // 暗蚀
                    break;
                case "space":
                    if (UnityEngine.Random.value < 0.25f) SafeStatus(target, "stunned", 0.8f);  // 概率击退（硬直）
                    break;
                case "spirit":
                    break;                                      // 自身回能
                case "blood":
                    break;                                      // 自身吸血
                case "machine":
                    if (UnityEngine.Random.value < 0.25f)       // 概率额外打击
                    {
                        try { target.getHit(damage * 0.5f, false, AttackType.Other, caster, false, false, true); }
                        catch { }
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>14 系领域：对施法者自身的效果（每次脉冲一次）</summary>
        private static void ApplyDomainSelfEffect(Actor caster, string element)
        {
            if (caster == null || !caster.isAlive()) return;
            switch (element)
            {
                case "water":
                    HealByPercent(caster, 0.01f);
                    HealByDamage(caster, 0.25f);
                    break;
                case "wind":
                    SafeStatus(caster, "rage", 2f);             // 攻击/攻速提升
                    break;
                case "earth":
                    SafeStatus(caster, "shield", 2f);           // 自身减伤
                    break;
                case "wood":
                    HealByPercent(caster, 0.02f);               // 持续回血
                    break;
                case "light":
                    HealByPercent(caster, 0.015f);              // 自身治疗
                    break;
                case "spirit":
                    AddEnergy(caster, 2f);                      // 每秒回能
                    break;
                case "blood":
                    HealByDamage(caster, 0.30f);                // 按伤害吸血
                    break;
                case "dark":
                    HealByDamage(caster, 0.15f);                // 吸血反给自身
                    break;
                default:
                    break;
            }
        }

        // ------------------------------------------------------------ 小工具

        private static void SafeStatus(Actor a, string id, float dur)
        {
            try { Code.Core.DSStatusManager.SafeAddStatusEffect(a, id, dur); } catch { }
        }

        private static void HealByPercent(Actor a, float pct)
        {
            try
            {
                var d = Code.Data.ActorDataAccessor.GetData(a);
                if (d == null) return;
                float max = a.getMaxHealth();
                if (max <= 0f) return;
                d.health = (int)Mathf.Min(max, a.getHealth() + max * pct);
            }
            catch { }
        }

        private static void HealByDamage(Actor a, float ratio)
        {
            float heal = s_pulseDamageDone * ratio;
            if (heal < 1f) return;
            try
            {
                var d = Code.Data.ActorDataAccessor.GetData(a);
                if (d == null) return;
                d.health = (int)Mathf.Min(a.getMaxHealth(), a.getHealth() + heal);
            }
            catch { }
        }

        private static void AddEnergy(Actor a, float amount)
        {
            try { CultivationData.SetEnergy(a, CultivationData.GetEnergy(a) + amount); } catch { }
        }
    }
}
