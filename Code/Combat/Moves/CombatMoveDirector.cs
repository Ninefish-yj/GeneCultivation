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
    public static class CombatMoveDirector
    {
        /// <summary>招式冷却表（actor → (moveId → 剩余秒)）。</summary>
        internal static readonly Dictionary<Actor, Dictionary<string, float>> _cooldowns =
            new Dictionary<Actor, Dictionary<string, float>>();

        private const float MaxFullZoom = 60f;

        private static bool CanFull(Vector2 at)
        {
            if (World.world == null || World.world.isPaused()) return false;
            Camera cam = Camera.main;
            if (cam == null || cam.orthographicSize > MaxFullZoom) return false;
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
        private static void Strike(CombatMove move, Actor by, Vector2 pos, Vector2 targetPos, int tier, Actor target = null)
        {
            bool visible = CanFull(targetPos);
            // v0.21.11 动画语言分层：重招/终极给击停+慢动作（神战级顿挫节奏）；
            // 凡级以下（tier<6）只做普通节奏——低境界搏杀、高境界毁天灭地的观感梯度
            CinematicBeat(move, by, targetPos, tier);

            // v0.47.90 招式伤害结算：之前纯表现层只破坏地形不打人，现在补上真实伤害
            // 治疗/强化类招式不造成伤害
            if (target != null && target.isAlive() && move.Kind != MoveKind.Heal && move.Kind != MoveKind.Buff)
            {
                try
                {
                    // 按招式轻重分级伤害系数
                    float weightMul = move.Weight == MoveWeight.Ultimate ? 3.0f
                        : move.Weight == MoveWeight.Heavy ? 1.5f : 0.8f;
                    // 按境界加成：每阶增加 10% 基础伤害
                    float tierMul = 1f + tier * 0.1f;
                    // 基础伤害：取攻击者最大生命值的 15% 作为基准（超神血量高，伤害自然就高）
                    float baseDamage = by.getMaxHealth() * 0.15f;
                    float finalDamage = baseDamage * weightMul * tierMul;
                    // 调用原版 getHit，走完整的伤害结算链（境界压制、抗性、暴击等全部生效）
                    target.getHit(finalDamage, false, AttackType.Other, by, false, false, true);
                }
                catch (System.Exception dsEx)
                {
                    Code.Core.DSDebug.Verbose("[MoveDirector] 招式伤害结算异常: " + dsEx.Message);
                }
            }

            // v0.21.41 命中手感：Feel 档位 → 额外停帧 + 浮空抛离（Launcher）
            //   （注意：浮空姿态可能被随后 getHit 的自动受击覆盖——Launcher 主要配
            //    Heavy/Ultimate 大招，伤害占比本身就触发击飞，停帧保证"重击感"）
            ApplyFeel(move, targetPos, target, by, visible);
            // v0.21.5 单位本体动作姿态（纯表现不碰 AI）：先让单位"做出动作"再叠特效
            // v0.21.22 动作幅度全面强化（像素游戏 0.2s/0.3格位移根本看不见）+
            //         按超能派系差异化（投射系=后跳拉开距离、近战系=突进贴脸压制）——
            //         纯视觉位移实现"战斗散开"，零 AI 干预、零崩溃风险
            Vector2 dir = targetPos - pos;
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();
            bool rangedStyle = IsRangedStyle(by);   // 超能派系 → 攻击距离意图
            // v0.48.4：火/雷招式用专属模板主色，其余保持原境界色
            bool fireTemplate = Code.Combat.Fx.AttackTemplateManager.IsFire(by);
            bool thunderTemplate = Code.Combat.Fx.AttackTemplateManager.IsThunder(by);
            Color fxColor = fireTemplate || thunderTemplate
                ? Code.Combat.Fx.AttackTemplateManager.FxColor(by, tier)
                : TierColor(tier);
            // v0.57.0：重击/终极技的刀光弧（加法混合，沿挥击扇面铺开）
            if (visible && (move.Weight == MoveWeight.Heavy || move.Weight == MoveWeight.Ultimate))
            {
                bool ult = move.Weight == MoveWeight.Ultimate;
                CombatFxDirector.WeaponArc(pos + dir * 0.22f, dir, fxColor,
                    ult ? 1.5f : 1.0f, ult ? 150f : 110f, tier);
            }
            switch (move.Kind)
            {
                case MoveKind.Lunge:
                    // 近战突进：幅度×3、时长加长——"贴脸压制"肉眼可见
                    // v0.21.41 姿势变体：Flow=更远更快（迅捷突袭）/ Fierce=更近更重（蛮牛冲撞）
                    float d1 = Mathf.Min(1.6f, Vector2.Distance(pos, targetPos) * 0.7f);
                    float dur1 = 0.34f;
                    if (move.Pose == PoseVariation.Flow) { d1 *= 1.3f; dur1 *= 0.8f; }
                    else if (move.Pose == PoseVariation.Fierce) { d1 *= 0.8f; dur1 *= 1.4f; }
                    CombatMovePose.Dash(by, dir, d1, dur1);
                    if (visible)
                    {
                        // v0.27.26 演出链·突进：位移残影链 + 冲刺速度线（贴脸掠过的"残影+速度感"）
                        // v0.57.0：终极技残影加密，突进更像"拉出一条影子"
                        // v0.59.21：残影改为按姿态推进分帧留影——影子落在躯干真实路径上。
                        //   旧版把 2~6 个影子沿直线一次性摆完，而本体那一刻还在原点（姿态是瞬间置顶的），
                        //   看起来是"目标前面凭空多出几个自己"，不是拖影。
                        int ghostCount = move.Weight == MoveWeight.Ultimate ? 6 : (tier >= 6 ? 4 : 2);
                        GhostTrail(by, ghostCount, dur1 * 0.92f, 0.52f, fxColor);
                        // v0.28.25：动画式 smear 拖影（沿运动方向倾斜的本体残影）
                        try { CombatFxDirector.Smear(by, pos, targetPos, fxColor); } catch (Exception) { }
                        CombatFxDirector.SpeedLines(targetPos - dir * 0.4f, dir, tier >= 6 ? 8 : 4, 0.35f, fxColor);
                        CombatFxDirector.DashStrike(by, targetPos);
                        RhythmExtra(move, () => CombatFxDirector.DashStrike(by, targetPos), pos, targetPos, by, tier);
                    }
                    break;
                case MoveKind.Slash:
                    // 挥击：幅度×2；投射系反向后跳（拉开），近战正向挥砍
                    // v0.21.41 姿势变体：Flow=大回环 / Stealth=紧凑快斩 / Aerial=腾空下劈
                    if (rangedStyle)
                        CombatMovePose.Recoil(by, -dir, 0.45f, 0.28f);
                    else
                    {
                        float sw = 0.45f, swDur = 0.3f;
                        if (move.Pose == PoseVariation.Flow) { sw = 0.6f; swDur = 0.34f; }
                        else if (move.Pose == PoseVariation.Stealth) { sw = 0.3f; swDur = 0.2f; }
                        else if (move.Pose == PoseVariation.Aerial) { CombatMovePose.Lift(by, 0.4f, 0.5f); sw = 0.5f; }
                        CombatMovePose.Swing(by, dir, sw, swDur);
                    }
                    if (visible)
                    {
                        // v0.27.26 演出链·斩击：斩向速度线（挥砍的方向冲击感）
                        CombatFxDirector.SpeedLines((pos + targetPos) * 0.5f, dir, tier >= 6 ? 8 : 4, 0.3f, fxColor);
                        CombatFxDirector.SlashArc(by, targetPos);
                        RhythmExtra(move, () => CombatFxDirector.SlashArc(by, targetPos), pos, targetPos, by, tier);
                        // v0.59.21：重斩/终极斩跟两道半透明躯干拖影（挥击幅度 0.45~0.6 格，肉眼能看出位移了）
                        if (move.Weight != MoveWeight.Light)
                            GhostTrail(by, move.Weight == MoveWeight.Ultimate ? 3 : 2, 0.26f, 0.34f, fxColor);
                        // v0.59.21 幻影连斩：终极斩在命中点前后各补一刀"分身"（残影 + 弧光错峰出现），
                        //   把单次挥砍拉成"影随身动、连斩三刀"的分镜。
                        if (move.Weight == MoveWeight.Ultimate && visible)
                            PhantomSlashes(by, targetPos, dir, fxColor, tier);
                    }
                    break;
                case MoveKind.Strike:
                    // 下砸：幅度×2.3 + 顿挫
                    // v0.21.41 姿势变体：Fierce=更重更慢 / Aerial=腾空落锤 / Stealth=贴地短砸
                    float d2 = Mathf.Min(0.9f, Vector2.Distance(pos, targetPos) * 0.55f);
                    float dur2 = 0.34f;
                    if (move.Pose == PoseVariation.Fierce) { d2 *= 1.2f; dur2 *= 1.3f; }
                    else if (move.Pose == PoseVariation.Stealth) { d2 *= 0.6f; dur2 *= 0.7f; }
                    else if (move.Pose == PoseVariation.Aerial) { CombatMovePose.Lift(by, 0.5f, 0.55f); d2 *= 1.1f; }
                    if (thunderTemplate) CombatMovePose.Lift(by, 0.22f, 0.2f);  // 抬手引雷，而非近身下砸
                    else CombatMovePose.Slam(by, dir, d2, dur2);
                    if (visible)
                    {
                        // v0.27.26 演出链·重击：砸落速度线 + 震地（重击的下坠冲击感）
                        CombatFxDirector.SpeedLines(targetPos, dir, tier >= 6 ? 8 : 4, 0.32f, fxColor);
                        System.Action slamFx = () =>
                        {
                            if (!thunderTemplate || !Code.Combat.Fx.AttackTemplateManager.TryThunderStrike(by, pos, targetPos, tier))
                                CombatFxDirector.GroundSlam(by, targetPos);
                        };
                        slamFx();
                        if (move.Id == "mv_fate_verdict") CombatFx.FateVerdict(targetPos, fxColor, tier);   // 命运裁决外部帧演出
                        if (move.Id == "mv_concept_null") CombatFx.ConceptNull(targetPos, fxColor, tier);   // 概念湮灭外部帧演出
                        if (move.Id == "mv_blade_downfall") CombatFx.BladeDownfall(targetPos, fxColor, tier);   // 空中肘击外部帧演出
                        RhythmExtra(move, slamFx, pos, targetPos, by, tier);
                    }
                    break;
                case MoveKind.Chain:
                    if (targetPos.y == pos.y && targetPos.x == pos.x) break;
                    // 链式跳跃位移加大（电链/血链的"跳一下"感）
                    CombatMovePose.Nudge(by, dir, 0.2f);
                    if (visible)
                    {
                        // v0.27.26 演出链·连锁：链向速度线（电链/血链的追打冲击）
                        CombatFxDirector.SpeedLines(targetPos, dir, tier >= 6 ? 6 : 3, 0.28f, fxColor);
                        System.Action chainFx = () =>
                        {
                            if (!thunderTemplate || !Code.Combat.Fx.AttackTemplateManager.TryThunderStrike(by, pos, targetPos, tier))
                                CombatFxDirector.ChainArc(by);
                        };
                        chainFx();
                        RhythmExtra(move, chainFx, pos, targetPos, by, tier);
                        // v0.59.22 连锁重招：侧向分身跟着链上补刀（电链/血链"多向拉扯"的观感）
                        if (move.Weight != MoveWeight.Light)
                            CombatClone.Surround(by, targetPos, dir, fxColor, tier,
                                Mathf.Max(1, CombatClone.CountFor(tier, move.Weight) - 1));
                    }
                    break;
                case MoveKind.Domain:
                    // 腾空展开领域：更高更长
                    float liftH = 0.5f, liftD = 0.7f;
                    if (move.Pose == PoseVariation.Aerial) { liftH = 0.7f; liftD = 0.85f; }
                    CombatMovePose.Lift(by, liftH, liftD);
                    float r = 1.2f + Mathf.Min(4f, tier * 0.25f);
                    if (visible)
                    {
                        // v0.27.26 演出链·领域：上升速度线（领域展开的张力）+ 领域环
                        CombatFxDirector.SpeedLines(targetPos, Vector2.up, tier >= 6 ? 6 : 3, 0.4f, fxColor);
                        CombatFxDirector.DomainCircle(targetPos, r, fxColor, tier);
                        RhythmExtra(move, () => CombatFxDirector.DomainCircle(targetPos, r, fxColor, tier), pos, targetPos, by, tier);
                    }
                    break;
                case MoveKind.Blast:
                    // 起跳引爆 + 反向后坐：投射系后跳幅度更大（远程施法拉开身位）
                    // v0.21.41 姿势变体：Fierce=后坐更猛 / Aerial=起跳更高
                    float liftB = 0.26f, recoilB = rangedStyle ? 0.55f : 0.28f;
                    if (move.Pose == PoseVariation.Fierce) recoilB *= 1.3f;
                    else if (move.Pose == PoseVariation.Aerial) { liftB = 0.4f; }
                    CombatMovePose.Lift(by, liftB, 0.34f);
                    CombatMovePose.Recoil(by, -dir, recoilB, 0.3f);
                    if (visible)
                    {
                        // v0.27.26 演出链·爆裂：冲击速度线 + 冲击波 + 施法爆发
                        CombatFxDirector.SpeedLines(targetPos, dir, tier >= 6 ? 6 : 3, 0.3f, fxColor);
                        System.Action blastFx = () =>
                        {
                            if (fireTemplate && Code.Combat.Fx.AttackTemplateManager.TryFireBlast(by, pos, targetPos, tier)) return;
                            CombatFxDirector.Shockwave(targetPos, 3f + tier * 0.8f);
                            CombatFxDirector.SpellBurst(by, targetPos, tier);
                        };
                        blastFx();
                        if (move.Id == "mv_blood_ocean") CombatFx.BloodOcean(targetPos, fxColor, tier);   // 血海无涯外部帧演出
                        // 非火系仍只重放原 SpellBurst，不能因模板接入多重复一次 Shockwave。
                        System.Action blastRhythmFx = fireTemplate
                            ? blastFx
                            : () => CombatFxDirector.SpellBurst(by, targetPos, tier);
                        RhythmExtra(move, blastRhythmFx, pos, targetPos, by, tier);
                    }
                    break;
                case MoveKind.Beam:
                    // 光束后坐：投射系拉开（施法者保持远程身位）
                    float recoilBeam = rangedStyle ? 0.5f : 0.3f;
                    if (move.Pose == PoseVariation.Fierce) recoilBeam *= 1.25f;
                    CombatMovePose.Recoil(by, -dir, recoilBeam, 0.3f);
                    if (visible) CombatFxDirector.SpeedLines((pos + targetPos) * 0.5f, dir, tier >= 6 ? 8 : 4, 0.35f, fxColor); // v0.27.26 光束贯穿速度线
                    System.Action beamFx = () =>
                    {
                        if (fireTemplate && Code.Combat.Fx.AttackTemplateManager.TryFireBlast(by, pos, targetPos, tier)) return;
                        BeamVisual(by, pos, targetPos, tier);
                    };
                    beamFx();
                    if (move.Id == "mv_space_tear") CombatFx.SpaceTear(targetPos, fxColor, tier);   // v0.33.1：空间撕裂专属演出
                    if (move.Id == "mv_holy_judgment") CombatFx.HolyJudgment(targetPos, fxColor, tier);   // 圣光审判外部帧演出
                    if (move.Id == "mv_element_doom") CombatFx.ElementDoom(targetPos, fxColor, tier);   // 元素终焉外部帧演出
                    RhythmExtra(move, beamFx, pos, targetPos, by, tier);
                    break;
                case MoveKind.Summon:
                    float liftS = 0.32f;
                    if (move.Pose == PoseVariation.Aerial) liftS = 0.5f;
                    CombatMovePose.Lift(by, liftS, 0.45f);          // 召唤腾身
                    // 召唤：目标格唤出助战灵兽（复用召唤引擎）
                    TrySummonFor(by, targetPos, tier);
                    if (visible)
                    {
                        // v0.27.26 演出链·召唤：施法者剪影一闪（"降临"感）+ 召唤光圈
                        CombatFxDirector.Afterimage(by, pos, 0.5f, 0.4f, TierColor(tier));
                        CombatFxDirector.DomainCircle(targetPos, 1.6f, TierColor(tier), tier);
                        // v0.59.22 分身围斩：召唤系"唤出的东西自己出手"，从目标两侧依次斩落
                        CombatClone.Surround(by, targetPos, dir, fxColor, tier,
                            CombatClone.CountFor(tier, move.Weight));
                    }
                    break;
                case MoveKind.Heal:
                case MoveKind.Buff:
                    float liftH2 = 0.18f;
                    if (move.Pose == PoseVariation.Aerial) liftH2 = 0.32f;
                    CombatMovePose.Lift(by, liftH2, 0.3f);
                    if (visible) CombatFxDirector.SpellBurst(by, pos, tier);
                    break;
            }

            // 地形破坏（按招式形态；脚下保护=自身位置）
            ApplyTerrain(move, by, pos, targetPos, tier);

            // ================= v0.21.28 觉醒衔击 =================
            // 擒拿演出：抓取目标拉近 → 短暂持有 → 摔投（纯表现位移，不碰原版 AI）
            if (move.IsGrapple && target != null && target.isAlive())
            {
                try { GrappleShow(move, by, target, pos, tier); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[MoveDirector] grapple: " + dsEx.Message); }
            }
            // 命中后把目标送入失衡状态（腾空/失衡/震慑），供 AI 衔击追击
            if (move.LinkOut != LinkState.None && target != null)
            {
                CombatLink.Apply(target, move.LinkOut, tier);
            }
        }

        /// <summary>v0.21.41 命中手感：Feel 档位 → 额外停帧 + 浮空抛离（Launcher）。
        /// 停帧叠在 CinematicBeat 之上（总停帧有上限保护，见 HitStop.Request）。</summary>
        private static void ApplyFeel(CombatMove move, Vector2 targetPos, Actor target, Actor by, bool visible)
        {
            if (!visible || move == null) return;
            try
            {
                float stop = 0f;
                if (move.Feel == HitFeel.Medium) stop = 0.06f;
                else if (move.Feel == HitFeel.Hard) stop = 0.09f;
                else if (move.Feel == HitFeel.Launcher) stop = 0.10f;
                if (stop > 0f) CombatFxHitStop.Request(targetPos, stop);
                if (move.Feel == HitFeel.Launcher && target != null && target.isAlive() && by != null)
                {
                    Vector2 d = target.current_position - by.current_position;
                    if (d.sqrMagnitude < 0.0001f) d = new Vector2(1f, 0f);
                    d.Normalize();
                    CombatImpactPose.Force(target, d, ImpactLevel.Launch);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>v0.21.41 打击节奏：多段重放主特效（Double/Triple 追打、Pulse 扩散、
        /// Cascade 自施法者向目标级联推进）。延迟经 CombatFxDirector.Schedule 驱动。</summary>
        /// <summary>
        /// v0.59.21：跟随式残影——按姿态推进分帧，在本体真实路径上留影。
        /// 依赖 FxAnchors.Of 读的是 current_position + move_jump_offset，即"这一帧画在哪"。
        /// </summary>
        private static void GhostTrail(Actor by, int count, float span, float alpha, Color tint)
        {
            if (by == null || count <= 0 || span <= 0f) return;
            try
            {
                for (int i = 1; i <= count; i++)
                {
                    float delay = span * (i / (float)(count + 1));
                    CombatFxDirector.Schedule(delay, () =>
                    {
                        try
                        {
                            CombatFxDirector.Afterimage(by, Code.Combat.Fx.FxAnchors.Of(by, by.current_position),
                                alpha, 0.30f, tint);
                        }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] ghost: " + e.Message); }
                    });
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] GhostTrail: " + e.Message); }
        }

        /// <summary>
        /// v0.59.21 幻影连斩：在命中点前后各留一个"分身"位置，错峰补弧光 + 躯干残影。
        /// 纯表现（不追加伤害），用来把终极斩的单帧爆发拉成三连分镜。
        /// </summary>
        private static void PhantomSlashes(Actor by, Vector2 targetPos, Vector2 dir, Color tint, int tier)
        {
            try
            {
                const int n = 2;
                for (int i = 0; i < n; i++)
                {
                    float delay = 0.085f * (i + 1);
                    Vector2 side = dir * ((i == 0 ? 1f : -1f) * (0.30f + 0.16f * i));
                    Vector2 at = targetPos + side;
                    CombatFxDirector.Schedule(delay, () =>
                    {
                        try
                        {
                            if (!CombatFxDirector.CanFull(at)) return;
                            CombatFxDirector.Afterimage(by, at, 0.34f, 0.26f, tint);
                            CombatFxDirector.SlashArc(by, at);
                            CombatFxDirector.Shockwave(at, 2.2f + tier * 0.35f);
                        }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] phantom: " + e.Message); }
                    });
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] PhantomSlashes: " + e.Message); }
        }

        private static void RhythmExtra(CombatMove move, System.Action mainFx, Vector2 pos, Vector2 targetPos, Actor by, int tier)
        {
            if (move == null || mainFx == null) return;
            try
            {
                // v0.59.20：多段追打改走节拍表——间隔按招式轻重取基准，再按境界的 Follow 缩放，
                // 高阶不再和低阶用同一个固定 0.10/0.12 秒（原来高境界连打会糊成一团）。
                float gap = MoveScript.BeatGap(move.Weight);
                switch (move.Rhythm)
                {
                    case FxRhythm.Double:
                        MoveScript.Append(by, tier, new MoveCue(gap, MoveTempo.Follow, mainFx));
                        break;
                    case FxRhythm.Triple:
                        MoveScript.Append(by, tier,
                            new MoveCue(gap, MoveTempo.Follow, mainFx),
                            new MoveCue(gap * 0.85f, MoveTempo.Follow, mainFx));
                        break;
                    case FxRhythm.Pulse:
                        // 先小后大扩散：主击后补一圈更大冲击波（蓄→放）
                        MoveScript.Append(by, tier, new MoveCue(gap * 1.8f, MoveTempo.Follow, () =>
                        {
                            if (CombatFxDirector.CanFull(targetPos))
                                CombatFxDirector.Shockwave(targetPos, 4f + tier * 0.9f);
                        }));
                        break;
                    case FxRhythm.Cascade:
                        // 级联：自施法者向目标 1/3、2/3 处各放一次命中爆（链式推进）
                        MoveScript.Append(by, tier,
                            CascadeCue(pos, targetPos, by, tier, 1f / 3f, gap),
                            CascadeCue(pos, targetPos, by, tier, 2f / 3f, gap * 0.85f));
                        break;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static MoveCue CascadeCue(Vector2 pos, Vector2 targetPos, Actor by, int tier, float frac, float delay)
        {
            Vector2 mid = Vector2.Lerp(pos, targetPos, frac);
            return new MoveCue(delay, MoveTempo.Follow, () =>
            {
                if (CombatFxDirector.CanFull(mid))
                    CombatFxDirector.SpellBurst(by, mid, tier);
            });
        }

        /// <summary>擒拿演出：目标被拉到攻击者身前 → 短暂持有（失衡=擒拿）→ 摔投抛出。</summary>
        private static void GrappleShow(CombatMove move, Actor by, Actor target, Vector2 pos, int tier)
        {
            Vector2 toTarget = target.current_position - pos;
            if (toTarget.sqrMagnitude < 0.0001f) toTarget = new Vector2(1f, 0f);
            float grabDist = Mathf.Max(0.4f, toTarget.magnitude - 0.55f);   // 拉近到贴身
            Vector2 grabDir = toTarget.normalized;
            // 1) 目标被拽到攻击者身前（表现位移）
            try { CombatMovePose.GrabPull(target, grabDir, grabDist, 0.22f); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[MoveDirector] grab pull: " + dsEx.Message); }
            // 2) 目标进入擒拿状态（1.2s 窗口：持有/摔投衔接）
            CombatLink.Apply(target, LinkState.Grabbed, tier);
            // 3) 摔投抛出（背向抛离 + 砸地光效）
            if (target != null && target.isAlive())
            {
                CombatMovePose.ThrowAway(target, -grabDir, 0.9f, 0.5f);
                if (CanFull(target.current_position))
                {
                    Vector2 land = target.current_position + (-grabDir) * 0.9f;
                    CombatFxDirector.GroundSlam(by, land);
                }
            }
        }

        /// <summary>
        /// 节奏分层：终极招=0.08s 击停+0.45×慢动作 0.3s（命中瞬间世界定格）；
        /// 重招（境界≥8）=0.05s 击停+0.6×慢动作 0.18s；轻招/低境界=不动（保持流畅搏杀）。
        /// 世界观：登神级对轰才配得上"世界为之停顿"。
        /// </summary>
        private static void CinematicBeat(CombatMove move, Actor by, Vector2 targetPos, int tier)
        {
            if (by == null || !by.isAlive()) return;
            if (!CanFull(targetPos)) return;
            if (move.Weight == MoveWeight.Ultimate)
            {
                CombatFxHitStop.Request(targetPos, 0.08f);
                CombatFxCinema.SlowMo(0.45f, 0.3f);
                ScreenFxLayer.Impact(TierColor(tier), 3);   // v0.57.0：终极技冲击帧
            }
            else if (move.Weight == MoveWeight.Heavy && tier >= 8)
            {
                CombatFxHitStop.Request(targetPos, 0.05f);
                CombatFxCinema.SlowMo(0.6f, 0.18f);
                ScreenFxLayer.Impact(TierColor(tier), 2);
            }
            // v0.21.22 动画语言降门槛：低境界搏杀也有节奏——
            // 中阶重招（tier>=4）给击停顿挫，所有招式给微击停，普通战斗不再"无声无息"
            else if (move.Weight == MoveWeight.Heavy && tier >= 4)
            {
                CombatFxHitStop.Request(targetPos, 0.04f);
            }
            else
            {
                CombatFxHitStop.Request(targetPos, 0.02f);
            }
        }

        // v0.21.23 超能战斗风格判定抽到共享 CombatStyle（投射/近战/控制），此处直接复用，
        // 消除 CombatMoveDirector 与 CombatStanceAI 两处的重复标签集合
        private static bool IsRangedStyle(Actor by)
        {
            return Code.Combat.AI.CombatStyle.IsRanged(by);
        }

        /// <summary>光束贯穿演出（空间撕裂/圣光审判）：粗刃贯穿 + 两翼光带 + 命中爆闪。</summary>
        private static void BeamVisual(Actor by, Vector2 pos, Vector2 targetPos, int tier)
        {
            if (!CanFull(targetPos) || !CanFull(pos)) return;
            Vector2 d = targetPos - pos;
            if (d.magnitude < 0.5f) return;
            Vector2 mid = (pos + targetPos) * 0.5f;
            mid.y += 0.17f;
            Color c = TierColor(tier);
            // 贯穿刃/两翼光带已随旧线描图元移除
            // 命中爆闪（星雨）
            for (int i = 0; i < 6; i++)
            {
                float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                    targetPos + new Vector2(0f, 0.17f), 0.1f, 0.35f, FxLayer.Top, 40)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.3f, 0.12f)
                    .Moving(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 7f, 0f, 2f, 0f);
            }
            CombatFxSound.Play(tier >= 10 ? CombatFxSound.ExplosionMeteorite : CombatFxSound.Whoosh, mid);
            if (tier >= 10) CombatFxHitStop.Request(targetPos, 0.14f);
        }

        /// <summary>召唤演出：为施法者召一只与自身超能同源的灵兽（无则跳过）。</summary>
        private static void TrySummonFor(Actor by, Vector2 targetPos, int tier)
        {
            try
            {
                Code.Realm.AbilityCodex.AbilityCodexEntry entry = Code.Realm.AbilityCodex.AbilityCodexIdentity.Get(by);
                if (entry == null) return;
                SummonEngine.TrySummon(by, null, entry);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] Summon: " + e.Message);
            }
        }

        /// <summary>地形破坏：按招式形态分派（脚下保护=施法者立足）。</summary>
        private static void ApplyTerrain(CombatMove move, Actor by, Vector2 pos, Vector2 targetPos, int tier)
        {
            try
            {
                DSTerrainDestruction.DestructionScale scale =
                    move.Weight == MoveWeight.Ultimate ? DSTerrainDestruction.DestructionScale.Ultimate :
                    move.Weight == MoveWeight.Heavy ? DSTerrainDestruction.DestructionScale.Heavy :
                    DSTerrainDestruction.DestructionScale.Light;
                Vector2? keep = by.current_position;
                switch (move.Terrain)
                {
                    case MoveTerrain.Crater:
                        DSTerrainDestruction.Blast(by, targetPos, 2.2f, scale, keep, fire: false);
                        break;
                    case MoveTerrain.None:
                        // v0.21.11 无地形形态的终极招（时间凝滞/再生领域等）仍给一次小震波——领域展开撼动大地
                        if (move.Weight == MoveWeight.Ultimate)
                            DSTerrainDestruction.Quake(Mathf.Max(1, DSTerrainDestruction.ForceForTier(tier) - 1), targetPos);
                        break;
                    case MoveTerrain.Furrow:
                        DSTerrainDestruction.Furrow(by, pos, targetPos, 0.9f, scale, keep);
                        break;
                    case MoveTerrain.Magma:
                        DSTerrainDestruction.Blast(by, targetPos, 2.6f, scale, keep, fire: true);
                        break;
                    case MoveTerrain.Scorch:
                        DSTerrainDestruction.Blast(by, targetPos, 1.6f, scale, keep, fire: false);
                        break;
                }
                // v0.21.11 终极招地形余波：主破坏后再震一次（裂痕沿地面蔓延）
                if (move.Weight == MoveWeight.Ultimate && move.Terrain != MoveTerrain.None)
                    DSTerrainDestruction.Quake(Mathf.Max(1, DSTerrainDestruction.ForceForTier(tier) - 1), targetPos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] Terrain: " + e.Message);
            }
        }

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
