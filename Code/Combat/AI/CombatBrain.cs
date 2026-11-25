// ============================================================
// 战斗AI·招式决策器（v0.21.0；v0.59.29 改由普攻驱动）
// 让登神/使徒级超能单位在战斗中"像会打架"：
//   普攻命中 → 按超能标签选招式 → 残血/威胁比决定轻重 → 接招。
// 克制原则（延续全模组"纯表现不碰 AI"）：
//   —— 不修改单位的移动/寻路/攻击数据（原版行为树仍主导）；
//   —— 只触发招式演出 + 地形破坏 + 击停，做顶级战斗观感。
//
// 触发（v0.59.29）：CombatActionLibrary.attackMeleeAction / attackRangeAction
//   的 Postfix → OnNormalAttack。打中这一下，才可能接一招，不再自己找时机。
// 降级：若本局从未收到普攻回调（钩子未装配成功），Tick 退回 0.4s 全图轮询，
//   保证"最差也只是回到旧行为"，不会一个招式都不放。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;
using Code.Combat.Moves;
using Code.Data;
using Code.Realm.AbilityCodex;
using Code.Realm.Prototype;

namespace Code.Combat.AI
{
    public static class CombatBrain
    {
        /// <summary>决策周期（秒）：0.4s 一拍，避免每帧扫单位。</summary>
        private const float DecisionInterval = 0.4f;

        /// <summary>v0.47.35：AI 决策节流随性能档位放宽（Full 0.4s / Balanced 0.5s / Minimal 0.7s / UltraLow 0.9s）。
        /// 只影响重新决策的频率，招式判定与伤害完全不变。</summary>
        private static float CurrentInterval
        {
            get
            {
                switch (Code.Core.PerfGovernor.Current)
                {
                    case Code.Core.PerfGovernor.Tier.UltraLow: return 0.9f;
                    case Code.Core.PerfGovernor.Tier.Minimal: return 0.7f;
                    case Code.Core.PerfGovernor.Tier.Balanced: return 0.5f;
                    default: return DecisionInterval;
                }
            }
        }

        /// <summary>最近决策时间。</summary>
        private static float _lastDecision;

        /// <summary>v0.59.29：本局是否收到过普攻回调。false=钩子未生效，Tick 退回轮询。</summary>
        private static bool _attackHookSeen;

        /// <summary>v0.59.29：每个单位最近一次接招时间（秒），防止一次冲锋连放三招。</summary>
        private static readonly Dictionary<Actor, float> _lastMoveAt = new Dictionary<Actor, float>();

        /// <summary>接招最短间隔（秒）。招式自带冷却之外的第二道闸：两次接招至少隔这么久。</summary>
        private const float MoveMinInterval = 1.2f;

        /// <summary>参与战斗决策的最低境界（v0.21.5 放宽：凡/玄 2 阶以上超能单位也会用超能招式）。
        /// 世界观：凡人觉醒超能后战斗即会显化超能，不必等到 6 阶灵级——轻重随境界分级，
        /// 低阶只有轻招（Nudge/Slash/Chain），高阶才上重招与大招。</summary>
        private const int MinFightTier = 2;

        /// <summary>每帧驱动（FramePatch Postfix 调用；dt=0 时跳过=击停/冻结中不决策）。
        /// v0.59.29：招式决策已移到 OnNormalAttack，这里只剩常驻浮光与清理；
        /// 仅在"本局从未收到普攻回调"时，才退回旧的轮询决策。</summary>
        public static void Tick(float dt)
        {
            try
            {
                if (World.world == null || World.world.isPaused()) return;
                float now = Time.unscaledTime;
                if (now - _lastDecision < CurrentInterval) return;
                _lastDecision = now;
                if (!_attackHookSeen) RunDecisions();
                EnsureAmbientAuras();
                Code.Combat.Fx.CombatAuraFx.Prune();   // 清理已死单位记录（粒子由跟随机制自动回收）
                CombatStanceAI.Prune();                // 清理已死单位的走位冷却记录
                PruneMoveTimes(now);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatBrain] Tick: " + e.Message);
            }
        }

        /// <summary>v0.59.29 普攻接招入口：由 attackMeleeAction / attackRangeAction 的 Postfix 调用。
        /// 语义 = "这一下打中了，顺势接一招"，不再是"定时器认为该放了"。
        /// 与图鉴超能（RageSystem 攒怒）共用同一个攻击信号，但互不影响：招式有独立冷却表。</summary>
        public static void OnNormalAttack(Actor self, Actor enemy)
        {
            _attackHookSeen = true;
            try
            {
                if (World.world == null || World.world.isPaused()) return;
                if (self == null || !self.isAlive()) return;
                if (enemy == null || !enemy.isAlive() || enemy == self) return;

                int tier = CultivationData.GetRealmTier(self);
                if (tier < MinFightTier) return;
                // 与轮询路径同一门槛：超能觉醒单位，或 11 阶+ 的无原型修行流
                if (!AbilityCodexIdentity.Has(self) && tier < 11) return;

                float now = Time.unscaledTime;
                float last;
                if (_lastMoveAt.TryGetValue(self, out last) && now - last < MoveMinInterval) return;

                // 只有真的出招才占用间隔：被距离/冷却挡下的普攻，下一次仍可尝试
                if (DecideFor(self, enemy)) _lastMoveAt[self] = now;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatBrain] OnNormalAttack: " + e.Message);
            }
        }

        /// <summary>清理已死单位的接招时间记录。</summary>
        private static void PruneMoveTimes(float now)
        {
            if (_lastMoveAt.Count == 0) return;
            List<Actor> dead = null;
            foreach (var kv in _lastMoveAt)
            {
                if (kv.Key == null || !kv.Key.isAlive() || now - kv.Value > 30f)
                {
                    if (dead == null) dead = new List<Actor>();
                    dead.Add(kv.Key);
                }
            }
            if (dead == null) return;
            for (int i = 0; i < dead.Count; i++) _lastMoveAt.Remove(dead[i]);
        }

        private static void RunDecisions()
        {
            // 遍历视野内的超能单位（chunk 分区，性能安全）
            Camera cam = Camera.main;
            if (cam == null) return;
            WorldTile centerTile = World.world.GetTileSimple(
                (int)cam.transform.position.x, (int)cam.transform.position.y);
            if (centerTile == null) return;
            var units = Code.Core.WorldQuery.SnapshotNearby(centerTile, 24, 60f, false);
            if (units == null) return;

            int budget = 0;
            foreach (Actor unit in units)
            {
                if (++budget > 80) break;                    // 每拍最多看 80 个单位
                if (unit == null || !unit.isAlive()) continue;
                if (CultivationData.GetRealmTier(unit) < MinFightTier) continue;
                // v0.27.29 放开修炼流高阶：11 阶+ 无超能原型的登神/真神/超神单位也进招式系统
                //   （此前只有超能觉醒单位能出招，修炼流 13 阶只靠境界大招，观感"就两个效果"）
                if (!AbilityCodexIdentity.Has(unit) && CultivationData.GetRealmTier(unit) < 11) continue;
                DecideFor(unit, null);
            }
        }

        /// <summary>常驻浮光（v0.26.101）：给视野内 11 阶+ 超能单位挂辨识光晕。
        /// 与战斗 AI 解耦——走路/和平时期也按超能派生色显示，一眼区分超能单位与普通单位；
        /// 已挂单位幂等跳过，128 上限防膨胀，可由设置"常驻浮光"开关关闭。</summary>
        private static void EnsureAmbientAuras()
        {
            if (!Code.Core.GeneCultivationConfig.EnableUnitAura) return;
            try
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                WorldTile centerTile = World.world.GetTileSimple(
                    (int)cam.transform.position.x, (int)cam.transform.position.y);
                if (centerTile == null) return;
                var units = Code.Core.WorldQuery.SnapshotNearby(centerTile, 24, 60f, false);
                if (units == null) return;

                int budget = 0;
                foreach (Actor unit in units)
                {
                    if (++budget > 80) break;                    // 每拍最多看 80 个单位
                    if (unit == null || !unit.isAlive()) continue;
                    if (CultivationData.GetRealmTier(unit) < 11) continue;   // 仅 11 阶+
                    Code.Combat.Fx.CombatAuraFx.EnsureAura(unit);  // 无原型修炼流=境界色法阵
                }
                Code.Combat.Fx.CombatAuraFx.Prune();
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[EnsureAmbientAuras] " + e.Message);
            }
        }

        /// <summary>为 self 决定这一下接什么招。enemy 由普攻回调直接给（打谁就接谁）；
        /// 轮询降级路径传 null，退回视野内最近敌人。
        /// 返回 true 表示这一下真的出招了（已 Execute），用于记录接招间隔。</summary>
        private static bool DecideFor(Actor self, Actor enemy)
        {
            int enemyCount;
            Actor nearest = FindBestEnemy(self, out enemyCount);
            if (enemy == null || !enemy.isAlive() || enemy == self) enemy = nearest;
            if (enemy == null) return false;

            // v0.59.35 领域封锁法则：站在敌方械域/灵域/空域里，出招被打断——这一下只能普攻。
            // 与「领域减伤」区分：这是"规则"（放不出来），不是"数值"（放出来但不疼）。
            if (Code.Realm.DSDomainSystem.IsMoveLocked(self)) return false;

            // v0.21.23 真走位：先按超能风格调整站位（投射拉开/近战贴脸/控制游走），再出招
            //  —— 走原版 Actor.moveTo 寻路、每单位 2s 冷却、目标格校验、全 try-catch（防崩溃）
            CombatStanceAI.AdjustStance(self, enemy);
            // v0.56.1 技能与超能严格配对：招式/终极全部由超能所属系列决定
            AbilityCodexEntry codex = AbilityCodexIdentity.Get(self);
            int realmTierSelf = CultivationData.GetRealmTier(self);
            CombatMove move = CombatMoveRegistry.PickForCodex(codex, realmTierSelf);
            // 标签全没命中时退回本系兜底招；无超能的修行流才走通用兜底
            if (move == null)
                move = CombatMoveRegistry.FallbackFor(codex, realmTierSelf);
            if (move == null) return false;

            // ================= v0.21.28 觉醒衔击 =================
            // 世界观：每次得手都是下次攻击的起点——
            //   目标处于失衡（腾空/倒地/震慑）→ 优先衔接追击招（衔击 ×1.5 伤害）
            //   目标未失衡且贴身 → 概率用挑空起手/擒拿开启衔击链
            int tierSelf = realmTierSelf;
            LinkState enemyLink = CombatLink.Get(enemy);
            if (enemyLink != LinkState.None)
            {
                CombatMove finisher = CombatMoveRegistry.LinkFinisherFor(enemyLink, tierSelf);
                if (finisher != null && CombatMoveDirector.CanUse(self, finisher))
                {
                    // 衔击追击（残血/群战保命仍可覆盖：处决优先但给保命让路）
                    bool fleeWants = CombatThreat.WantsFlee(self, enemy);
                    move = finisher;
                    if (!fleeWants) goto DistanceCheck;
                }
            }
            else if (enemyCount < 3 && UnityEngine.Random.value < 0.22f)
            {
                // 起手：贴身时挑空/擒拿开启衔击链（22% 触发，不喧宾夺主）
                float d = Vector2.Distance(self.current_position, enemy.current_position);
                if (d < 2.6f)
                {
                    CombatMove grapple = CombatMoveRegistry.GrappleFor(tierSelf);
                    if (grapple != null && CombatMoveDirector.CanUse(self, grapple)) move = grapple;
                    else
                    {
                        CombatMove launcher = CombatMoveRegistry.LauncherFor(tierSelf);
                        if (launcher != null && CombatMoveDirector.CanUse(self, launcher)) move = launcher;
                    }
                }
            }

            // v0.21.11 战斗AI补全（纯表现，不碰原版行为树）：
            //   —— 群战 AOE：被 ≥3 敌人包围时优先领域/爆破招（清场演出，观感"孤身战群"）
            //   —— 残血保命：HP<25% 且威胁比>2 时优先再生领域/金刚护体（演出上"自救回气"）
            //   —— 终极判定：残血拼大（原有）保持
            if (enemyCount >= 3)
            {
                CombatMove aoe = PickAoEFor(self, codex, realmTierSelf);
                if (aoe != null && CombatMoveDirector.CanUse(self, aoe)) move = aoe;
            }
            else if (CombatThreat.WantsFlee(self, enemy))
            {
                CombatMove heal = PickHealFor(self, codex, realmTierSelf);
                if (heal != null && CombatMoveDirector.CanUse(self, heal)) move = heal;
            }

            // 威胁比/残血 → 轻重提升（残血拼大）
            if (CombatThreat.WantsUltimate(self, enemy))
            {
                CombatMove ult = PickUltimateFor(self, codex, realmTierSelf);
                if (ult != null && CombatMoveDirector.CanUse(self, ult)) move = ult;
            }

            if (!CombatMoveDirector.CanUse(self, move)) return false;

        DistanceCheck:
            // 距离克制：近战招式只在贴脸时用；远程招式拉开才用
            float dist = Vector2.Distance(self.current_position, enemy.current_position);
            if (move.Kind == MoveKind.Slash || move.Kind == MoveKind.Strike || move.Kind == MoveKind.Lunge)
            {
                if (dist > 4.5f) return false;
            }
            if (move.Kind == MoveKind.Beam && dist < 1.2f) return false;

            // 出招（演出+地形破坏+冷却）
            CombatMoveDirector.Execute(move, self, enemy);
            return true;
        }

        /// <summary>群战 AOE 招：只从本系超能标签里挑领域/爆破/连锁，不跨系硬套。</summary>
        private static CombatMove PickAoEFor(Actor self, AbilityCodexEntry codex, int realmTier)
        {
            CombatMove tagged = CombatMoveRegistry.PickCompatible(codex, realmTier,
                MoveKind.Domain, MoveKind.Blast, MoveKind.Chain);
            if (tagged != null) return tagged;
            // 无超能的修行流保留通用兜底；有超能但不擅长 AOE 就不放 AOE
            if (codex != null) return null;
            CombatMove thunder = CombatMoveRegistry.Get("mv_thunder_judge");
            if (thunder != null && CombatMoveDirector.CanUse(self, thunder)) return thunder;
            CombatMove mind = CombatMoveRegistry.Get("mv_mind_storm");
            if (mind != null && CombatMoveDirector.CanUse(self, mind)) return mind;
            return null;
        }

        /// <summary>残血保命招：优先本系治疗/护体，不跨系强塞再生领域。</summary>
        private static CombatMove PickHealFor(Actor self, AbilityCodexEntry codex, int realmTier)
        {
            CombatMove tagged = CombatMoveRegistry.PickCompatible(codex, realmTier,
                MoveKind.Heal, MoveKind.Buff);
            if (tagged != null) return tagged;
            if (codex != null) return null;
            CombatMove regen = CombatMoveRegistry.Get("mv_regen_field");
            if (regen != null && CombatMoveDirector.CanUse(self, regen)) return regen;
            CombatMove guard = CombatMoveRegistry.Get("mv_steel_guard");
            if (guard != null && CombatMoveDirector.CanUse(self, guard)) return guard;
            return null;
        }

        /// <summary>找最近的敌对单位 + 记敌人数（复用原版 chunk 查询 + 王国敌我判断；群战 AOE 判定用）。</summary>
        private static Actor FindBestEnemy(Actor self, out int enemyCount)
        {
            enemyCount = 0;
            WorldTile selfTile = World.world.GetTileSimple((int)self.current_position.x, (int)self.current_position.y);
            if (selfTile == null) return null;
            var nearby = Code.Core.WorldQuery.SnapshotNearby(selfTile, 8, 10f, false);
            if (nearby == null) return null;
            Actor best = null;
            float bestDist = float.MaxValue;
            foreach (Actor a in nearby)
            {
                if (a == null || !a.isAlive() || a == self) continue;
                if (!IsEnemy(self, a)) continue;
                enemyCount++;
                float d = Vector2.Distance(self.current_position, a.current_position);
                if (d < bestDist) { bestDist = d; best = a; }
            }
            return best;
        }

        /// <summary>敌我判断（王国敌对优先，无王国=野生互敌）。v0.21.40 改 public：CombatRead 打断蓄势复用。</summary>
        public static bool IsEnemy(Actor a, Actor b)
        {
            try
            {
                if (a.kingdom != null && b.kingdom != null)
                {
                    if (a.kingdom.isEnemy(b.kingdom)) return true;
                    if (ReferenceEquals(a.kingdom, b.kingdom)) return false;
                }
                // v0.59.44：高阶超能者之间强制互视为敌。野生/未入伍强者原版按物种派系判非敌，
                // 这里兜底让我方选敌/招式 AI 也能识别彼此；与 HighTierAggroService 仇恨列表互补。
                if (IsHighTier(a) && IsHighTier(b) && !ReferenceEquals(a.kingdom, b.kingdom)) return true;
                return a.kingdom != b.kingdom;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>是否达到强制仇恨门槛（登神级及以上）。</summary>
        private static bool IsHighTier(Actor x)
        {
            return x != null && CultivationData.GetRealmTier(x) >= Code.Core.GeneCultivationConfig.HighTierAggroTier;
        }

        /// <summary>终极招：严格取超能所属系列的终极技；无超能的修行流才按境界兜底。</summary>
        private static CombatMove PickUltimateFor(Actor self, AbilityCodexEntry codex, int realmTier)
        {
            CombatMove ult = CombatMoveRegistry.PickClimaxFor(codex, realmTier);
            if (ult != null) return ult;
            if (codex != null) return null;   // 有超能但境界不够 → 不强塞别系大招
            if (realmTier >= 11) return CombatMoveRegistry.Get("mv_fate_verdict");
            if (realmTier >= 10) return CombatMoveRegistry.Get("mv_holy_judgment");
            if (realmTier >= 9) return CombatMoveRegistry.Get("mv_space_tear");
            return null;
        }
    }
}
