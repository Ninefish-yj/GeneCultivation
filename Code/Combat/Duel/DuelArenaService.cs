using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Realm.AbilityCodex;
using Code.UI;

namespace Code.Combat.Duel
{
    /// <summary>
    /// 1v1 决斗台运行态（战斗手感升级 · 样板 A）。
    ///
    /// 玩家流程（F9 / 左上角「决斗」按钮）：
    ///   ① 选中修行者甲按 F9 → 记下挑战者（同一个人再按 F9 取消）；
    ///   ② 选中修行者乙按 F9 → 校验通过即开台：两人被放到中点两侧、互设攻击目标、就地拉一个
    ///      <see cref="DuelArenaRules.RingRadiusTiles"/> 格半径的擂台圈；
    ///   ③ 决斗期间：周期性重申攻击目标（防仇恨漂移）、把出圈者拉回圈边、判血量地板（点到为止）
    ///      与超时；结束时公告胜负，把血量/位置还原到开台前（不改变世界）；
    ///   ④ 决斗进行中再按 F9 → 中止并还原。
    ///
    /// 规则数值与纯判定都在 <see cref="DuelArenaRules"/>（可无头单测）；本类只做世界层编排，
    /// 由 CombatFxFramePatch 的既有帧拍驱动 <see cref="Tick"/>，不另起轮询。
    /// 决斗中伤害下限由 AbilityStatusPatch 调 <see cref="DuelArenaRules.DamageAllowedToFloor"/> 钳制。
    /// </summary>
    public static class DuelArenaService
    {
        /// <summary>重新锁敌/收圈的真实秒节拍。</summary>
        private const float LockInterval = 0.8f;

        private static bool _active;
        private static Actor _challenger;
        private static Actor _defender;
        private static Vector2 _center;
        private static Vector2 _origChallengerPos;
        private static Vector2 _origDefenderPos;
        private static int _origChallengerHp;
        private static int _origDefenderHp;
        private static float _elapsed;
        private static float _nextLockAt;

        /// <summary>是否已经开台。</summary>
        public static bool IsActive { get { return _active; } }

        /// <summary>已记下、尚未开台的挑战者（可能为 null）。</summary>
        public static Actor ArmedChallenger { get { return _active ? null : _challenger; } }

        /// <summary>
        /// F9 / 按钮统一入口：按当前状态在两段式选人与中止之间切换。
        /// 返回 true = 本次按键已被决斗台消费（调用方不再做其它事）。
        /// </summary>
        public static bool Toggle(Actor pSelected)
        {
            try
            {
                if (_active)
                {
                    Stop(UILocalization.Tr("决斗中止", "Duel aborted"));
                    return true;
                }

                if (pSelected == null)
                {
                    Notify(UILocalization.Tr("先选中一名修行者，再按 F9 开决斗台", "Select a cultivator first, then press F9"));
                    return false;
                }

                if (_challenger == null)
                {
                    if (!Eligible(pSelected))
                    {
                        Notify(UILocalization.Tr("该单位不是修行者，不能上台", "This unit is not a cultivator"));
                        return false;
                    }
                    _challenger = pSelected;
                    Notify(string.Format(
                        UILocalization.Tr("已记下 {0}，请选中对手后再按 F9 开台（再按同一个人取消）",
                            "Challenger {0} armed. Select the opponent and press F9 again (same unit cancels)"),
                        NameOf(pSelected)));
                    return true;
                }

                if (ReferenceEquals(pSelected, _challenger))
                {
                    _challenger = null;
                    Notify(UILocalization.Tr("已取消挑战者选择", "Challenger selection cancelled"));
                    return true;
                }

                return TryStart(_challenger, pSelected);
            }
            catch (Exception e)
            {
                Safe.Report("DuelArena", e);
                return false;
            }
        }

        /// <summary>该单位是否正在台上决斗（供 AI / 反馈层查询）。</summary>
        public static bool IsDuelist(Actor pActor)
        {
            return _active && pActor != null
                && (ReferenceEquals(pActor, _challenger) || ReferenceEquals(pActor, _defender));
        }

        /// <summary>决斗者的对手（非决斗者/对手已死返回 false）。供寻敌优先返回对手。</summary>
        public static bool OpponentOf(Actor pActor, out Actor pOpponent)
        {
            pOpponent = null;
            if (!_active || pActor == null) return false;
            if (ReferenceEquals(pActor, _challenger)) pOpponent = _defender;
            else if (ReferenceEquals(pActor, _defender)) pOpponent = _challenger;
            else return false;
            return pOpponent != null && pOpponent.isAlive();
        }

        /// <summary>帧拍驱动（CombatFxFramePatch）：锁敌、收圈、判地板与超时。</summary>
        public static void Tick()
        {
            if (!_active) return;
            if (World.world == null) { ClearAll(); return; }
            if (World.world.isPaused()) return;

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _elapsed += dt;

            if (_challenger == null || _defender == null) { ClearAll(); return; }

            bool challengerAlive = _challenger.isAlive();
            bool defenderAlive = _defender.isAlive();
            if (!challengerAlive || !defenderAlive)
            {
                // 非地板规则的意外死亡（环境/外人补刀）：活着的一方胜，都倒判平。
                DuelOutcome dead = challengerAlive ? DuelOutcome.ChallengerWins
                    : (defenderAlive ? DuelOutcome.DefenderWins : DuelOutcome.Draw);
                Finish(dead);
                return;
            }

            float now = Time.unscaledTime;
            if (now >= _nextLockAt)
            {
                _nextLockAt = now + LockInterval;
                LockTargets();
                ClampToArena(_challenger);
                ClampToArena(_defender);
            }

            float maxA = SafeMaxHp(_challenger);
            float maxB = SafeMaxHp(_defender);
            if (maxA <= 0f || maxB <= 0f) return;

            DuelOutcome outcome = DuelArenaRules.Decide(
                FloorAwareRatio(_challenger, maxA), FloorAwareRatio(_defender, maxB),
                _elapsed, DuelArenaRules.DuelTimeoutSeconds);
            if (outcome != DuelOutcome.None) Finish(outcome);
        }

        /// <summary>世界清空/切图时静默复位（不碰已失效的世界对象）。</summary>
        public static void ClearAll()
        {
            _active = false;
            _challenger = null;
            _defender = null;
            _elapsed = 0f;
            _nextLockAt = 0f;
        }

        // ---------- 内部：开台 / 结束 / 还原 ----------

        private static bool TryStart(Actor pA, Actor pB)
        {
            if (World.world == null) return false;

            float dist = Vector2.Distance(pA.current_position, pB.current_position);
            DuelDenyReason deny = DuelArenaRules.CanStart(
                pA.isAlive(), pB.isAlive(), ReferenceEquals(pA, pB), Eligible(pA), Eligible(pB), dist);
            if (deny != DuelDenyReason.None)
            {
                Notify(DenyText(deny));
                return false;
            }

            _challenger = pA;
            _defender = pB;
            _origChallengerPos = pA.current_position;
            _origDefenderPos = pB.current_position;
            _origChallengerHp = pA.getHealth();
            _origDefenderHp = pB.getHealth();
            _center = (pA.current_position + pB.current_position) * 0.5f;

            Vector2 dir = pB.current_position - pA.current_position;
            float ax, ay, bx, by;
            DuelArenaRules.ArenaPoints(_center.x, _center.y, dir.x, dir.y, DuelArenaRules.ArenaSpanTiles,
                out ax, out ay, out bx, out by);
            SetPosition(pA, new Vector2(ax, ay));
            SetPosition(pB, new Vector2(bx, by));

            LockTargets();
            _elapsed = 0f;
            _nextLockAt = 0f;
            _active = true;

            Notify(string.Format(
                UILocalization.Tr("决斗台开台：{0} 对阵 {1}！（点到为止 · 90 秒）", "Duel arena: {0} vs {1}! (non-lethal, 90s)"),
                NameOf(pA), NameOf(pB)));
            return true;
        }

        private static void Finish(DuelOutcome pOutcome)
        {
            string a = NameOf(_challenger);
            string b = NameOf(_defender);
            string msg;
            switch (pOutcome)
            {
                case DuelOutcome.ChallengerWins:
                    msg = string.Format(UILocalization.Tr("决斗结束：{0} 胜！", "Duel over: {0} wins!"), a);
                    break;
                case DuelOutcome.DefenderWins:
                    msg = string.Format(UILocalization.Tr("决斗结束：{0} 胜！", "Duel over: {0} wins!"), b);
                    break;
                default:
                    msg = UILocalization.Tr(
                        "决斗结束：平局（" + a + " 与 " + b + " 不分高下）",
                        "Duel over: draw (" + a + " vs " + b + ")");
                    break;
            }

            RestoreAll();
            _active = false;
            _challenger = null;
            _defender = null;
            _elapsed = 0f;
            Notify(msg);
        }

        private static void Stop(string pMessage)
        {
            RestoreAll();
            _active = false;
            _challenger = null;
            _defender = null;
            _elapsed = 0f;
            if (!string.IsNullOrEmpty(pMessage)) Notify(pMessage);
        }

        private static void RestoreAll()
        {
            RestoreOne(_challenger, _origChallengerPos, _origChallengerHp);
            RestoreOne(_defender, _origDefenderPos, _origDefenderHp);
        }

        private static void RestoreOne(Actor pActor, Vector2 pPos, int pHp)
        {
            if (pActor == null) return;

            bool alive = false;
            Safe.Run("DuelArena", () => { alive = pActor.isAlive(); });
            DuelRestorePlan plan = DuelRestorePlan.For(alive);

            // 死亡单位也复位位置、清攻击目标与残留控制状态；死亡分支不回血、不复活。
            if (plan.ClearAttackTarget) Safe.Run("DuelArena", () => { pActor.clearAttackTarget(); });
            if (plan.ClearResidualControlStatus) ClearResidualControlStatus(pActor);
            if (plan.HealToOriginal && pHp > 0) Safe.Run("DuelArena", () => { pActor.setHealth(pHp, true); });
            if (plan.ResetPosition) SetPosition(pActor, pPos);
        }

        /// <summary>清掉单位身上决斗中残留的控制状态（眩晕/冰冻/减速/束缚系）；逐个状态上报，互不牵连。</summary>
        private static void ClearResidualControlStatus(Actor pActor)
        {
            var statusIds = new List<string>();
            Safe.Run("DuelArena", () =>
            {
                foreach (string id in pActor.getStatusesIds()) statusIds.Add(id);
            });
            foreach (string id in statusIds)
            {
                if (!StatusControlRules.IsControlStatus(id)) continue;
                Safe.Run("DuelArena", () => { pActor.finishStatusEffect(id); });
            }
        }

        private static void LockTargets()
        {
            Actor a = _challenger;
            Actor b = _defender;
            if (a == null || b == null) return;
            Safe.Run("DuelArena", () => { a.setAttackTarget(b); });
            Safe.Run("DuelArena", () => { b.setAttackTarget(a); });
        }

        private static void ClampToArena(Actor pActor)
        {
            if (pActor == null) return;
            Vector2 pos = pActor.current_position;
            float ox, oy;
            if (DuelArenaRules.ClampToRing(_center.x, _center.y, pos.x, pos.y,
                    DuelArenaRules.RingRadiusTiles, out ox, out oy))
            {
                SetPosition(pActor, new Vector2(ox, oy));
            }
        }

        /// <summary>写位置：同 AbilityShift 的写法（停步、写坐标、同步格子、清速度），不走寻路。</summary>
        private static void SetPosition(Actor pActor, Vector2 pPos)
        {
            if (pActor == null) return;
            Safe.Run("DuelArena", () =>
            {
                pActor.stopMovement();
                pActor.current_position = pPos;
                WorldTile tile = World.world != null
                    ? World.world.GetTileSimple(Mathf.RoundToInt(pPos.x), Mathf.RoundToInt(pPos.y))
                    : null;
                if (tile != null)
                {
                    pActor.current_tile = tile;
                    pActor.dirty_current_tile = true;
                }
                pActor.velocity = Vector3.zero;
            });
        }

        // ---------- 内部：小工具 ----------

        private static bool Eligible(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive()) return false;
            try { return CultivationData.IsAscended(pActor) || AbilityCodexIdentity.Has(pActor); }
            catch (Exception) { return false; }
        }

        private static string NameOf(Actor pActor)
        {
            try { return pActor != null ? pActor.getName() : "?"; }
            catch (Exception) { return "?"; }
        }

        private static float SafeMaxHp(Actor pActor)
        {
            try { return pActor != null ? pActor.getMaxHealth() : 0f; }
            catch (Exception) { return 0f; }
        }

        /// <summary>
        /// 血量比例（地板感知）：整数血量向下取整后可能比地板高 1 点，只要离地板不超过 1 点就按触地板算，
        /// 避免「伤害被钳到地板但裁决一直不触发」。
        /// </summary>
        private static float FloorAwareRatio(Actor pActor, float pMaxHp)
        {
            float r = 1f;
            try { r = pActor.getHealthRatio(); }
            catch (Exception) { r = pActor.getHealth() / Mathf.Max(1f, pMaxHp); }
            float floorHp = pMaxHp * DuelArenaRules.HpFloorRatio;
            if (pActor.getHealth() <= floorHp + 1f) return Mathf.Min(r, DuelArenaRules.HpFloorRatio);
            return r;
        }

        private static string DenyText(DuelDenyReason pReason)
        {
            switch (pReason)
            {
                case DuelDenyReason.NoChallenger:
                case DuelDenyReason.NoDefender:
                    return UILocalization.Tr("决斗双方都要存活", "Both duelists must be alive");
                case DuelDenyReason.SameUnit:
                    return UILocalization.Tr("不能和自己决斗", "A unit cannot duel itself");
                case DuelDenyReason.NotEligible:
                    return UILocalization.Tr("决斗双方都必须是修行者", "Both duelists must be cultivators");
                case DuelDenyReason.TooFar:
                    return string.Format(UILocalization.Tr("双方距离超过 {0:0} 格，拉近再开台", "Too far apart (max {0:0} tiles)"),
                        DuelArenaRules.MaxStartDistanceTiles);
                default:
                    return UILocalization.Tr("无法开台", "Cannot start duel");
            }
        }

        private static void Notify(string pMessage)
        {
            if (string.IsNullOrEmpty(pMessage)) return;
            Safe.Run("DuelArena", () => { DSNotificationManager.NotifyInfo(pMessage); });
        }
    }
}