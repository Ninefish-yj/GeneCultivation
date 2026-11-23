// ============================================================
// 招式执行器（v0.21.0）
// 编排层（单一职责：把 CombatMove 变成一段有节奏的演出）：
//   蓄势(charge) → 主击(strike) → 收尾(follow)
// 动作/地形/音效全部复用现有表现层（CombatFxDirector /
// DSTerrainDestruction / CombatFxCore / SummonEngine），
// 本类不新增任何素材——只负责"编排"与"冷却"。
//
// 招式冷却：静态表，AI 用 CanUse/GetCooldown 决定出招；
// Tick() 每帧驱动（由 CombatFxFramePatch 调用）。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;
using Code.Data;
using Code.Realm.Prototype;

namespace Code.Combat.Moves
{
    public static partial class CombatMoveDirector
    {
        /// <summary>招式冷却表（actor → (moveId → 剩余秒)）。</summary>
        internal static readonly Dictionary<Actor, Dictionary<string, float>> _cooldowns =
            new Dictionary<Actor, Dictionary<string, float>>();

        private const float MaxFullZoom = 60f;

        private static bool CanFull(Vector2 at)
        {
            if (World.world == null || World.world.isPaused()) return false;
            Camera cam = Camera.main;
            if (cam == null) return false;
            // v0.59.30：与 CombatFxDirector 同口径——宽门禁期间（重招/大招）放宽到 MaxCoreZoom
            float limit = CombatFxDirector.WideGateActive
                ? CombatFxDirector.MaxCoreZoom
                : MaxFullZoom;
            if (cam.orthographicSize > limit) return false;
            return CombatFxCore.OnScreen(at, 0.1f);
        }

        // ------------------------------------------------------ 对外接口 --

        /// <summary>该招式对目标是否可用（境界达标 + 冷却结束）。</summary>
        public static bool CanUse(Actor by, CombatMove move)
        {
            if (by == null || !by.isAlive() || move == null) return false;
            if (CultivationData.GetRealmTier(by) < move.MinTier) return false;
            return !IsOnCooldown(by, move.Id);
        }

        /// <summary>招式剩余冷却（秒，0=可用）。</summary>
        public static float GetCooldown(Actor by, CombatMove move)
        {
            if (by == null || move == null) return 0f;
            if (!_cooldowns.TryGetValue(by, out var map)) return 0f;
            return map.TryGetValue(move.Id, out float v) ? Mathf.Max(0f, v) : 0f;
        }

        private static bool IsOnCooldown(Actor by, string moveId)
        {
            if (!_cooldowns.TryGetValue(by, out var map)) return false;
            return map.TryGetValue(moveId, out float v) && v > 0f;
        }

        // ================= v0.21.28 觉醒衔击 =================
        /// <summary>每个单位最近执行的招式（供 getHit 查衔击加成/反震归属）。</summary>
        internal static readonly Dictionary<Actor, CombatMove> _lastMove = new Dictionary<Actor, CombatMove>();
        private static float _lastMovePruneTime;   // v0.41.1：定期清理死单位上次招式记录（防内存泄漏）

        /// <summary>单位最近一次使用的招式（无则 null）。</summary>
        public static CombatMove LastMoveOf(Actor by)
        {
            if (by == null) return null;
            CombatMove m;
            return _lastMove.TryGetValue(by, out m) ? m : null;
        }

        /// <summary>仅播放招式对应的外部序列帧演出——不结算伤害/地形/击停，不受镜头缩放门禁限制。
        /// 供 AbilitySystemManager.Cast 复用：普攻满怒释放超能时，真实效果已由 AbilityKit 结算，
        /// 不能再调 Execute（会造成双倍伤害），故单独抽离只播帧。
        /// v0.59.10：原 Strike 内播放受 CanFull(zoom≤60) 门禁，拉远视角一个都不播；此处仅要求落点在屏。</summary>
        public static void PlayUltimateExternalFrame(CombatMove move, Vector2 pos, int tier)
        {
            if (move == null || !CombatMoveRegistry.HasExternalFrame(move.Id)) return;
            try
            {
                Color c = Color.white;   // 外部帧素材自带调色，不染招式色
                switch (move.Id)
                {
                    case "mv_fate_verdict": CombatFx.FateVerdict(pos, c, tier); break;
                    case "mv_concept_null": CombatFx.ConceptNull(pos, c, tier); break;
                    case "mv_blade_downfall": CombatFx.BladeDownfall(pos, c, tier); break;
                    case "mv_blood_ocean": CombatFx.BloodOcean(pos, c, tier); break;
                    case "mv_space_tear": CombatFx.SpaceTear(pos, c, tier); break;
                    case "mv_holy_judgment": CombatFx.HolyJudgment(pos, c, tier); break;
                    case "mv_element_doom": CombatFx.ElementDoom(pos, c, tier); break;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] cast external fx: " + e.Message); }
        }

        /// <summary>
        /// 执行招式（编排：蓄势光效 → 主击动作+地形破坏 → 收尾/冷却）。
        /// 全部包 try，演出失败不影响战斗逻辑。
        /// </summary>
        public static bool Execute(CombatMove move, Actor by, Actor target)
        {
            try
            {
                if (!CanUse(by, move)) return false;
                if (by.current_position == null) return false;
                Vector2 pos = by.current_position;
                Vector2 targetPos = target != null && target.isAlive()
                    ? target.current_position
                    : pos + new Vector2(1f, 0f);
                Execute(move, by, pos, targetPos, target);
                return true;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] Execute(actor): " + e.Message);
                return false;
            }
        }

        /// <summary>执行招式（显式坐标版本，AI 用目标格、事件用技能格）。</summary>
        public static void Execute(CombatMove move, Actor by, Vector2 pos, Vector2 targetPos, Actor target = null)
        {
            // v0.59.30：重招/大招走宽门禁——拉远看国战时不再"只剩受击闪白"。
            bool wide = move != null && move.Weight != MoveWeight.Light;
            if (wide) CombatFxDirector.BeginWideGate();
            try
            {
                if (move == null || by == null || !by.isAlive()) return;
                int tier = CultivationData.GetRealmTier(by);
                // v0.27.27 飞行单位空中演出：演出基准提到滞空高度——
                //   残影/剑弧/速度线/冲击波/领域都在飞行高度执行，不再贴地
                try
                {
                    // 限幅：position_height 异常大时会把整段演出甩到天上（与 AnchorOf 同口径）
                    if (by.isFlying() && by.position_height > 0.02f)
                        pos.y += Mathf.Min(by.position_height, FxAnchors.MaxFlightLift);
                    if (target != null && target.isAlive() && target.isFlying() && target.position_height > 0.02f)
                        targetPos.y += Mathf.Min(target.position_height, FxAnchors.MaxFlightLift);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.21.28 记录最近招式（衔击伤害放大/反震归属查询）
                if (move.Id != null) _lastMove[by] = move;
                // 蓄势：中心光斑（不同轻重不同强度）
                Charge(move, by, pos, tier);
                // 主击：动作 + 地形破坏
                Strike(move, by, pos, targetPos, tier, target);
                // v0.21.39 决斗聚焦：重招/终极招把交战从混战里"提出来"（暗场+焦点光环）
                if (move.Weight == MoveWeight.Ultimate) CombatSpotlight.Focus(by, target, 1.8f);
                else if (move.Weight == MoveWeight.Heavy) CombatSpotlight.Pulse(by, 1.1f);
                // v0.59.20 收势拍：重招落地后补一圈余波，把"一击"拉成"一击+回响"，
                // 间隔按境界收缩（高阶余波来得更快，形成连击感而不是回声感）。
                if (move.Weight != MoveWeight.Light)
                {
                    float echo = move.Weight == MoveWeight.Ultimate ? 0.20f : 0.14f;
                    MoveScript.Append(by, tier, new MoveCue(echo, MoveTempo.Follow, () =>
                    {
                        try
                        {
                            if (!CombatFxDirector.CanFull(targetPos)) return;
                            CombatFxDirector.Shockwave(targetPos, 3f + tier * 0.55f);
                        }
                        catch (System.Exception e2) { Code.Core.DSDebug.Verbose("[MoveDirector] echo: " + e2.Message); }
                    }));
                }
                // 收尾：冷却登记
                PutOnCooldown(by, move.Id, move.Cooldown);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] Execute: " + e.Message);
            }
            finally
            {
                if (wide) CombatFxDirector.EndWideGate();
            }
        }

        // ------------------------------------------------------ 编排分段 --

        /// <summary>蓄势：招式起手光效（轻重决定光斑强度）。</summary>
        private static void Charge(CombatMove move, Actor by, Vector2 pos, int tier)
        {
            if (!CanFull(pos)) return;
            pos.y += 0.17f;
            Color c = TierColor(tier);
            // v0.21.33 蓄势光斑重标（真实公式 世界宽=帧宽×px×size，Burst 帧宽21）：
            //   px=1/21 → 世界宽=size；Ultimate 0.32 / 普通 0.2 世界单位（≈单位宽，蓄势可见）
            float chargeSize = move.Weight == MoveWeight.Ultimate ? 0.32f : 0.2f;
            CombatFxCore.Spawn(CombatFxArt.Burst, pos, 1f / 21f, 0.3f, FxLayer.Over, 28)
                .Color(c, new Color(c.r, c.g, c.b, 0f))
                .Sized(chargeSize, chargeSize * 0.38f);
            // v0.21.40 读招反击·打断蓄势：大招起手窗口可被附近敌对方打断（小额伤害+失衡）
            try { Code.Combat.AI.CombatRead.NotifyCharge(by, pos, tier); }
            catch (System.Exception dsExI) { Code.Core.DSDebug.Verbose("[Interrupt] " + dsExI.Message); }
        }

        /// <summary>主击：动作姿态 + 按动作类型分派到现有动作 + 地形破坏 + 伤害结算。</summary>
        /// <summary>境界档位主色（与演出导演一致，Ultimate 亮金强调）。</summary>
        // 注意：与 CombatFxDirector / RealmAuraFx 的 TierColor 是【有意的分档差异】（多 9 阶紫档），不要合并
        private static Color TierColor(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.85f, 0.25f); // 超神：金
            if (tier >= 11) return new Color(0.75f, 0.9f, 1f);  // 登神：苍蓝
            if (tier >= 9) return new Color(0.85f, 0.7f, 1f);   // 圣：紫
            if (tier >= 6) return new Color(0.55f, 0.8f, 1f);   // 使徒：蓝
            return new Color(1f, 1f, 1f);                       // 低阶：白
        }

        // ------------------------------------------------------ 冷却 --

        private static void PutOnCooldown(Actor by, string moveId, float seconds)
        {
            if (by == null || moveId == null) return;
            if (!_cooldowns.TryGetValue(by, out var map))
            {
                map = new Dictionary<string, float>();
                _cooldowns[by] = map;
            }
            map[moveId] = seconds;
        }

        /// <summary>每帧驱动：冷却递减 + 清死单位（FramePatch Postfix 调用）。</summary>
        private static readonly List<Actor> _tickKeys = new List<Actor>(64);
        private static readonly List<string> _tickMoves = new List<string>(8);

        public static void Tick(float dt)
        {
            // v0.21.28 失衡窗口衰减（衔击追击计时）
            try { CombatLink.Tick(dt); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatLink] tick: " + dsEx.Message); }
            if (_cooldowns.Count == 0) return;
            // v0.47.83：遍历快照——原实现在 foreach 内改字典，会抛 Collection was modified
            // v0.47.84：复用快照缓冲，避免每帧 new List（此前每帧两次分配）
            _tickKeys.Clear();
            foreach (var k in _cooldowns.Keys) _tickKeys.Add(k);
            var keys = _tickKeys;
            var dead = new List<Actor>();
            for (int i = 0; i < keys.Count; i++)
            {
                Actor actor = keys[i];
                if (actor == null || !actor.isAlive())
                {
                    dead.Add(actor);
                    continue;
                }
                if (!_cooldowns.TryGetValue(actor, out var moves) || moves == null)
                {
                    dead.Add(actor);
                    continue;
                }
                bool empty = true;
                _tickMoves.Clear();
                foreach (var mk0 in moves.Keys) _tickMoves.Add(mk0);
                var moveKeys = _tickMoves;
                for (int j = 0; j < moveKeys.Count; j++)
                {
                    string mk = moveKeys[j];
                    if (!moves.TryGetValue(mk, out float nv0)) continue;
                    float nv = nv0 - dt;
                    moves[mk] = nv;
                    if (nv > 0f) empty = false;
                }
                if (empty) dead.Add(actor);
            }
            foreach (var d in dead) _cooldowns.Remove(d);

            // v0.41.1：定期清理死单位的上次招式记录（防内存泄漏）
            PruneLastMove();
        }

        /// <summary>清理死单位的上次招式记录（每30秒跑一次）</summary>
        private static void PruneLastMove()
        {
            if (_lastMove.Count <= 0) return;
            float now = Time.unscaledTime;
            if (now - _lastMovePruneTime < 30f) return;
            _lastMovePruneTime = now;
            var dead = new List<Actor>();
            var snapshot = new List<Actor>(_lastMove.Keys);
            for (int i = 0; i < snapshot.Count; i++)
            {
                if (snapshot[i] == null || !snapshot[i].isAlive()) dead.Add(snapshot[i]);
            }
            for (int i = 0; i < dead.Count; i++) _lastMove.Remove(dead[i]);
        }

        /// <summary>世界销毁/存档切换：清空冷却。</summary>
        public static void ClearAll()
        {
            _cooldowns.Clear();
            _lastMove.Clear();
        }
    }
}
