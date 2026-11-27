// ============================================================
// 招式执行器·主击与演出分支（v0.59.32 自 CombatMoveDirector.cs 拆出）
// 职责：Strike 主击编排、各 MoveKind 视觉分支、GrappleShow / CinematicBeat、
//       BeamVisual / TrySummonFor / ApplyTerrain。
//   本文件只是把"演出编排"从"冷却/入口/Tick"里分出去，
//   与主文件共享同一个 static partial class，语义零变化。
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
        /// <summary>
        /// 招式重量档尺寸乘子：实战图元此前只按境界 tier 缩放，同境界轻招/重招/终极招
        /// 爆炸、法阵、刀弧一样大。这里补重量档维度——轻击 1.00、重击 1.25、终极 1.50，
        /// 与伤害系数（0.8/1.5/3.0）同一三档口径。
        /// </summary>
        private static float WeightScale(MoveWeight pWeight)
        {
            return pWeight == MoveWeight.Ultimate ? 1.50f
                : pWeight == MoveWeight.Heavy ? 1.25f : 1.00f;
        }

        private static void Strike(CombatMove move, Actor by, Vector2 pos, Vector2 targetPos, int tier, Actor target = null)
        {
            bool visible = CanFull(targetPos);
            float wScale = WeightScale(move.Weight);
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
                    (ult ? 1.5f : 1.0f) * wScale, ult ? 150f : 110f, tier);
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
                        RhythmExtra(move, () => CombatFxDirector.DashStrike(by, targetPos), pos, targetPos, by, tier, wScale);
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
                        CombatFxDirector.SlashArc(by, targetPos, wScale);
                        // 刀光轨迹拖尾：挥击期记录单位锚点轨迹，收尾后线段残影自然淡出
                        TrailSystem.Start(by, null, fxColor, wScale * 0.1f, 0.26f, 0.3f);
                        RhythmExtra(move, () => CombatFxDirector.SlashArc(by, targetPos, wScale), pos, targetPos, by, tier, wScale);
                        // v0.59.21：重斩/终极斩跟两道半透明躯干拖影（挥击幅度 0.45~0.6 格，肉眼能看出位移了）
                        if (move.Weight != MoveWeight.Light)
                            GhostTrail(by, move.Weight == MoveWeight.Ultimate ? 3 : 2, 0.26f, 0.34f, fxColor);
                        // v0.59.21 幻影连斩：终极斩在命中点前后各补一刀"分身"（残影 + 弧光错峰出现），
                        //   把单次挥砍拉成"影随身动、连斩三刀"的分镜。
                        if (move.Weight == MoveWeight.Ultimate && visible)
                            PhantomSlashes(by, targetPos, dir, fxColor, tier, wScale);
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
                                CombatFxDirector.GroundSlam(by, targetPos, wScale);
                        };
                        slamFx();
                        if (move.Id == "mv_fate_verdict") CombatFx.FateVerdict(targetPos, fxColor, tier);   // 命运裁决外部帧演出
                        if (move.Id == "mv_concept_null") CombatFx.ConceptNull(targetPos, fxColor, tier);   // 概念湮灭外部帧演出
                        if (move.Id == "mv_blade_downfall") CombatFx.BladeDownfall(targetPos, fxColor, tier);   // 空中肘击外部帧演出
                        RhythmExtra(move, slamFx, pos, targetPos, by, tier, wScale);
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
                        RhythmExtra(move, chainFx, pos, targetPos, by, tier, wScale);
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
                    float r = (1.2f + Mathf.Min(4f, tier * 0.25f)) * wScale;
                    if (visible)
                    {
                        // v0.27.26 演出链·领域：上升速度线（领域展开的张力）+ 领域环
                        CombatFxDirector.SpeedLines(targetPos, Vector2.up, tier >= 6 ? 6 : 3, 0.4f, fxColor);
                        CombatFxDirector.DomainCircle(targetPos, r, fxColor, tier);
                        RhythmExtra(move, () => CombatFxDirector.DomainCircle(targetPos, r, fxColor, tier), pos, targetPos, by, tier, wScale);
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
                            // 非火系：补一枚通用元素弹丸匀速飞向目标（纯表现弹道，不改伤害）。
                            Code.Combat.Fx.AttackTemplateManager.TryElementProjectile(by, pos, targetPos, tier);
                            CombatFxDirector.Shockwave(targetPos, (3f + tier * 0.8f) * wScale);
                            CombatFxDirector.SpellBurst(by, targetPos, tier, wScale);
                        };
                        blastFx();
                        if (move.Id == "mv_blood_ocean") CombatFx.BloodOcean(targetPos, fxColor, tier);   // 血海无涯外部帧演出
                        // 非火系仍只重放原 SpellBurst，不能因模板接入多重复一次 Shockwave。
                        System.Action blastRhythmFx = fireTemplate
                            ? blastFx
                            : () => CombatFxDirector.SpellBurst(by, targetPos, tier, wScale);
                        RhythmExtra(move, blastRhythmFx, pos, targetPos, by, tier, wScale);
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
                    RhythmExtra(move, beamFx, pos, targetPos, by, tier, wScale);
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
                        CombatFxDirector.DomainCircle(targetPos, 1.6f * wScale, TierColor(tier), tier);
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
        private static void PhantomSlashes(Actor by, Vector2 targetPos, Vector2 dir, Color tint, int tier, float pScale)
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
                            CombatFxDirector.SlashArc(by, at, pScale);
                            CombatFxDirector.Shockwave(at, (2.2f + tier * 0.35f) * pScale);
                        }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] phantom: " + e.Message); }
                    });
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[MoveDirector] PhantomSlashes: " + e.Message); }
        }

        private static void RhythmExtra(CombatMove move, System.Action mainFx, Vector2 pos, Vector2 targetPos, Actor by, int tier, float pScale)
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
                        // 先小后大扩散：主击后补一圈更大冲击波（蓄→放）；半径同主链路乘重量档。
                        MoveScript.Append(by, tier, new MoveCue(gap * 1.8f, MoveTempo.Follow, () =>
                        {
                            if (CombatFxDirector.CanFull(targetPos))
                                CombatFxDirector.Shockwave(targetPos, (4f + tier * 0.9f) * pScale);
                        }));
                        break;
                    case FxRhythm.Cascade:
                        // 级联：自施法者向目标 1/3、2/3 处各放一次命中爆（链式推进）
                        MoveScript.Append(by, tier,
                            CascadeCue(pos, targetPos, by, tier, 1f / 3f, gap, pScale),
                            CascadeCue(pos, targetPos, by, tier, 2f / 3f, gap * 0.85f, pScale));
                        break;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static MoveCue CascadeCue(Vector2 pos, Vector2 targetPos, Actor by, int tier, float frac, float delay, float pScale)
        {
            Vector2 mid = Vector2.Lerp(pos, targetPos, frac);
            return new MoveCue(delay, MoveTempo.Follow, () =>
            {
                if (CombatFxDirector.CanFull(mid))
                    CombatFxDirector.SpellBurst(by, mid, tier, pScale);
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
            // v0.59.33：雷系贯穿落雷——外部帧书优先（gc_lightning_strike，中性白底运行时按
            // 招式主色染色，锚点 PivotY=0.15 让雷体从落点向上展开）；
            // 素材缺失回退程序化 LightningStrike 帧书（Fps=0 全长贴合 0.38s）。
            if (ExternalFxPlayer.Play("gc_lightning_strike", targetPos + new Vector2(0f, 0.10f), 1.5f,
                FxLayer.Top, tint: c) == null)
            {
                var bolt = CombatFxArt.Flipbook(FxFlipKind.LightningStrike);
                if (bolt.Ready)
                {
                    var strike = CombatFxCore.Spawn(bolt.Frames, targetPos + new Vector2(0f, 0.3f),
                        1f / 128f, 0.38f, FxLayer.Top, 44);
                    if (strike != null)
                    {
                        strike.Fps = 0f;
                        strike.Sized(0.9f, 0.75f);
                        strike.Color(new Color(c.r, c.g, c.b, 0.9f), new Color(c.r, c.g, c.b, 0f));
                    }
                }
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
    }
}
