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
    /// v0.59.35：领域从「数值光环」改为「规则改写」——
    ///   ① 地形法则：火/冰/土/木/水领域会真的改写脚下地表（岩浆/冻土/沙化/蔓生/湿地）；
    ///   ② 血偿法则：血域按最大生命抽血回主；
    ///   ③ 封锁法则：械域静默、灵域失神、空域迟滞，站进去会被打断出招（见 IsMoveLocked）；
    ///   ④ 修掉 11/12 阶每次脉冲 ×0.95 永久写敌人属性的累积 bug（改成有限时长状态）。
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

        /// <summary>当前参战活跃单位数（调试面板只读监控）。</summary>
        public static int LiveActiveCount => s_active.Count;
        /// <summary>当前挂在场域视觉名单上的单位数（调试面板只读监控）。</summary>
        public static int LiveFieldVisualCount => s_fieldVisual.Count;
        /// <summary>当前压制结果缓存条数（调试面板只读监控）。</summary>
        public static int LiveSuppressedCount => s_suppressed.Count;

        /// <summary>v0.59.44：超能领域场域(AbilityField)强制视觉名单。仅喂领域视觉层持续显示，
        /// 不参与 Pulse 逻辑脉冲；施法者同时存活多个场域时按引用计数，归零才移出。</summary>
        internal static readonly Dictionary<Actor, int> s_fieldVisual = new Dictionary<Actor, int>();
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
        private static float s_pulseDrain;       // v0.59.35：血域本轮抽血总量，脉冲后回给主人

        /// <summary>登记"活跃单位"（由 CombatFxDirector.HitImpact 调用）</summary>
        public static void RegisterActive(Actor a)
        {
            if (a == null) return;
            float now = Time.unscaledTime;
            if (s_active.Count > MAX_ACTIVE) PurgeStale(now);
            s_active[a] = now;
        }

        /// <summary>登记一个存活的超能领域场域视觉（引用计数 +1）。仅驱动领域视觉持续显示，不触发逻辑脉冲。</summary>
        public static void RegisterFieldVisual(Actor a)
        {
            if (a == null) return;
            s_fieldVisual.TryGetValue(a, out int count);
            s_fieldVisual[a] = count + 1;
        }

        /// <summary>释放一个超能领域场域视觉（引用计数 -1，归零移出名单）。</summary>
        public static void ReleaseFieldVisual(Actor a)
        {
            if (a == null) return;
            if (!s_fieldVisual.TryGetValue(a, out int count)) return;
            if (count <= 1) s_fieldVisual.Remove(a);
            else s_fieldVisual[a] = count - 1;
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
            s_fieldVisual.Clear();
            s_pulseDrain = 0f;
            s_nextPulse = 0f;
            DomainTerrainLaw.Clear();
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
            // 场域视觉名单顺带清掉已死单位，避免字典滞留
            s_activeBuf.Clear();
            foreach (var kv in s_fieldVisual)
            {
                if (kv.Key == null || !kv.Key.isAlive()) s_activeBuf.Add(kv.Key);
            }
            for (int i = 0; i < s_activeBuf.Count; i++) s_fieldVisual.Remove(s_activeBuf[i]);
            s_activeBuf.Clear();
        }

        /// <summary>把当前活跃单位填入缓冲（视觉服务遍历用，避免视觉层再扫全图）。</summary>
        internal static void CopyActive(List<Actor> pBuf)
        {
            pBuf.Clear();
            foreach (var kv in s_active) pBuf.Add(kv.Key);
            // 并入存活超能领域场域的施法者（仅视觉，不含逻辑脉冲）
            foreach (var kv in s_fieldVisual) pBuf.Add(kv.Key);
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
            s_pulseDrain = 0f;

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

            // 法则层：把脚下这块地改成"这一系的规则"（地形法则，约 15s 一次，错峰）
            ApplyLawOnPulse(caster, s_pulseElement, tier);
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
                // 圣域：从"永久写敌人属性"改成"限时压制状态"。
                // 旧写法每 2.5s 把 damage ×0.95，几十个脉冲后目标攻击永久归零，且无法恢复。
                if (UnityEngine.Random.value < 0.5f) SafeStatus(u, "weakened", 3f);
            }
            if (tier >= 12)
            {
                // 神域：迟滞 + 概率震慑，同样只给状态，不碰基础属性
                SafeStatus(u, "slowness", 3f);
                if (UnityEngine.Random.value < 0.35f) SafeStatus(u, "stunned", 1.2f);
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
                    if (UnityEngine.Random.value < 0.25f)       // 概率额外打击（金属/机巧系）
                    {
                        try { target.getHit(damage * 0.5f, false, AttackType.Other, caster, false, false, true); }
                        catch { }
                    }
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
                    // 血偿法则（v0.59.35）：按最大生命抽血，抽到的血回给领域主人（见 self）
                    DrainHealth(caster, target, 0.012f);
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
                    HealFlat(caster, s_pulseDrain);             // 追加：血偿抽到的那部分
                    break;
                case "dark":
                    HealByDamage(caster, 0.15f);                // 吸血反给自身
                    break;
                default:
                    break;
            }
        }

        // ------------------------------------------------------------ 法则层（v0.59.35）

        /// <summary>
        /// 领域真正改写脚下这块地，而不只是挂一个减伤光环。
        /// 目前落地三条"看得见"的规则：火域熔地（此处）、血域抽血（见敌我效果）、
        /// 械/灵/空域封锁出招（见 <see cref="IsMoveLocked"/>）；
        /// 其余系仍走状态法则（灼烧/冻结/破甲/缠绕），不为每个系硬造不确定的原版 API。
        /// 熔地按 id+时间错峰，同一单位约 15 秒一次，不会每回合刷地。
        /// </summary>
        private static void ApplyLawOnPulse(Actor caster, string element, int tier)
        {
            if (caster == null || string.IsNullOrEmpty(element)) return;

            if (element == "fire")
            {
                // 火系走既有的半径遮罩破坏（真的出岩浆+焦痕），节奏由相位错峰控制
                int phase = (int)(Time.unscaledTime / Mathf.Max(1f, PulseInterval) + caster.getID()) % 6;
                if (phase != 0) return;
                try { Code.Combat.Fx.CombatFx.ApplyTerrain(caster.current_position, tier, element, caster, 0.9f); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[DomainLaw] terrain: " + e.Message); }
                return;
            }

            // 其余 12 系写原版地形/植被资产（冻土/沼泽/丛林/沙地/赛博/晶簇/圣辉/腐化/血肉/奇点/附魔/稀树草原）
            DomainTerrainLaw.OnPulse(caster, element, tier);
        }

        /// <summary>
        /// 封锁法则：站在敌方领域里会被打断出招。
        /// 械域=静默（60%）、灵域=失神（45%）、空域=迟滞（35%），只对 8 阶+ 的领域主人生效。
        /// 由 CombatBrain 每次决策调用（≤1.2s 一次/单位），活跃名单 ≤64，不额外建缓存。
        /// </summary>
        public static bool IsMoveLocked(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive() || World.world == null) return false;
            if (s_active.Count == 0) return false;

            Vector2 pos = pActor.current_position;
            foreach (var kv in s_active)
            {
                Actor owner = kv.Key;
                if (owner == null || owner == pActor || !owner.isAlive()) continue;
                if (CultivationData.GetRealmTier(owner) < 8) continue;

                string el = Code.Combat.Fx.ElementTraceFx.PrimaryElement(owner);
                float chance;
                // 注意：PrimaryElement 只会返回图鉴映射后的 13 系 id（金属系是 "metal"，没有 "machine"）
                if (el == "metal") chance = 0.60f;
                else if (el == "spirit") chance = 0.45f;
                else if (el == "space") chance = 0.35f;
                else continue;

                bool hostile;
                try { hostile = owner.kingdom == null || pActor.kingdom == null || owner.kingdom.isEnemy(pActor.kingdom); }
                catch { hostile = true; }
                if (!hostile) continue;

                int radius = GetRadiusTiles(owner);
                if ((owner.current_position - pos).sqrMagnitude > radius * radius) continue;
                if (UnityEngine.Random.value < chance) return true;
            }
            return false;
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

        /// <summary>血偿：按最大生命抽血（走 getHit，保证致死与仇恨链正常），抽到的实量累计回主。</summary>
        private static void DrainHealth(Actor caster, Actor a, float pctMax)
        {
            if (a == null || !a.isAlive()) return;
            float max = a.getMaxHealth();
            if (max <= 0f) return;
            int amount = (int)Mathf.Max(1f, max * pctMax);
            int before = (int)a.getHealth();
            try { a.getHit(amount, false, AttackType.Other, caster, false, false, true); }
            catch { return; }
            int after = a.isAlive() ? (int)a.getHealth() : 0;
            int drained = Mathf.Max(0, before - after);
            if (drained > 0) s_pulseDrain += drained;
        }

        private static void HealFlat(Actor a, float amount)
        {
            if (amount < 1f) return;
            try
            {
                var d = Code.Data.ActorDataAccessor.GetData(a);
                if (d == null) return;
                d.health = (int)Mathf.Min(a.getMaxHealth(), a.getHealth() + amount);
            }
            catch { }
        }

        private static void AddEnergy(Actor a, float amount)
        {
            try { CultivationData.SetEnergy(a, CultivationData.GetEnergy(a) + amount); } catch { }
        }
    }
}
