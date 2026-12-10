using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;
using Code.Data;
using Code.Realm.Prototype;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    public static partial class CombatMoveDirector
    {
        private static float WeightScale(MoveWeight pWeight)
        {
            return pWeight == MoveWeight.Ultimate ? 1.50f
                : pWeight == MoveWeight.Heavy ? 1.25f : 1.00f;
        }

        private static void Strike(CombatMove move, Actor by, Vector2 pos, Vector2 targetPos, int tier, Actor target = null, AbilityCodexEntry pCodex = null)
        {
            bool visible = CanFull(targetPos);
            float wScale = WeightScale(move.Weight);
            CinematicBeat(move, by, targetPos, tier);

            // 伤害基数先算出来：范围结算即使没有单体目标（例如只打空地）也要用。
            float ultDamage = 0f;
            if (by != null)
            {
                float weightMul = move.Weight == MoveWeight.Ultimate ? 3.0f
                    : move.Weight == MoveWeight.Heavy ? 1.5f : 0.8f;
                ultDamage = by.getMaxHealth() * 0.15f * weightMul * (1f + tier * 0.1f);
            }
            UltimateMechanic mech = UltimateMechanic.Get(move.Id);

            if (target != null && target.isAlive() && move.Kind != MoveKind.Heal && move.Kind != MoveKind.Buff)
            {
                try
                {
                    // 有专属机制的终极技，单体这一下只保留 62%，其余交给下面的范围结算。
                    // 若仍按 100% 打单体再扫一圈，主目标会白吃一份额外伤害。
                    float soloMul = mech != null ? UltimateMechanic.SoloMul : 1f;
                    target.getHit(ultDamage * soloMul, false, AttackType.Other, by, false, false, true);
                }
                catch (System.Exception dsEx)
                {
                    Code.Core.DSDebug.Verbose("[MoveDirector] 招式伤害结算异常: " + dsEx.Message);
                }
            }

            ApplyFeel(move, targetPos, target, by, visible);
            Vector2 dir = targetPos - pos;
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();

            // 机制在表现之前结算：先让伤害/状态真的落下去，再播招式动画。
            if (mech != null && by != null)
                ApplyUltimateMechanic(mech, by, pos, targetPos, wScale, ultDamage, tier);

            bool rangedStyle = IsRangedStyle(by);
            bool fireTemplate = Code.Combat.Fx.AttackTemplateManager.IsFire(by);
            bool thunderTemplate = Code.Combat.Fx.AttackTemplateManager.IsThunder(by);
            Color fxColor = fireTemplate || thunderTemplate
                ? Code.Combat.Fx.AttackTemplateManager.FxColor(by, tier)
                : TierColor(tier);
            if (visible && (move.Weight == MoveWeight.Heavy || move.Weight == MoveWeight.Ultimate))
            {
                bool ult = move.Weight == MoveWeight.Ultimate;
                CombatFxDirector.WeaponArc(pos + dir * 0.22f, dir, fxColor,
                    (ult ? 1.5f : 1.0f) * wScale, ult ? 150f : 110f, tier);
            }
            switch (move.Kind)
            {
                case MoveKind.Lunge:
                    float d1 = Mathf.Min(1.6f, Vector2.Distance(pos, targetPos) * 0.7f);
                    float dur1 = 0.34f;
                    if (move.Pose == PoseVariation.Flow) { d1 *= 1.3f; dur1 *= 0.8f; }
                    else if (move.Pose == PoseVariation.Fierce) { d1 *= 0.8f; dur1 *= 1.4f; }
                    CombatMovePose.Dash(by, dir, d1, dur1);
                    if (visible)
                    {
                        int ghostCount = move.Weight == MoveWeight.Ultimate ? 6 : (tier >= 6 ? 4 : 2);
                        GhostTrail(by, ghostCount, dur1 * 0.92f, 0.52f, fxColor);
                        try { CombatFxDirector.Smear(by, pos, targetPos, fxColor); } catch (Exception) { }
                        CombatFxDirector.SpeedLines(targetPos - dir * 0.4f, dir, tier >= 6 ? 8 : 4, 0.35f, fxColor);
                        CombatFxDirector.DashStrike(by, targetPos);
                        if (move.Id == "mv_beast_avatar") BeastAvatarFx.Play(targetPos, fxColor, tier);
                        RhythmExtra(move, () => CombatFxDirector.DashStrike(by, targetPos), pos, targetPos, by, tier, wScale);
                    }
                    break;
                case MoveKind.Slash:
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
                        CombatFxDirector.SpeedLines((pos + targetPos) * 0.5f, dir, tier >= 6 ? 8 : 4, 0.3f, fxColor);
                        CombatFxDirector.SwooshLine(by, pos, targetPos, fxColor, tier, wScale);
                        CombatFxDirector.SlashArc(by, targetPos, wScale);
                        TrailSystem.Start(by, null, fxColor, wScale * 0.1f, 0.26f, 0.3f);
                        RhythmExtra(move, () => CombatFxDirector.SlashArc(by, targetPos, wScale), pos, targetPos, by, tier, wScale);
                        if (move.Weight != MoveWeight.Light)
                            GhostTrail(by, move.Weight == MoveWeight.Ultimate ? 3 : 2, 0.26f, 0.34f, fxColor);
                        if (move.Weight == MoveWeight.Ultimate && visible)
                            PhantomSlashes(by, targetPos, dir, fxColor, tier, wScale);
                        if (move.Id == "mv_death_ferry") DeathFerryFx.Play(targetPos, fxColor, tier);
                    }
                    break;
                case MoveKind.Strike:
                    float d2 = Mathf.Min(0.9f, Vector2.Distance(pos, targetPos) * 0.55f);
                    float dur2 = 0.34f;
                    if (move.Pose == PoseVariation.Fierce) { d2 *= 1.2f; dur2 *= 1.3f; }
                    else if (move.Pose == PoseVariation.Stealth) { d2 *= 0.6f; dur2 *= 0.7f; }
                    else if (move.Pose == PoseVariation.Aerial) { CombatMovePose.Lift(by, 0.5f, 0.55f); d2 *= 1.1f; }
                    if (thunderTemplate) CombatMovePose.Lift(by, 0.22f, 0.2f);
                    else CombatMovePose.Slam(by, dir, d2, dur2);
                    if (visible)
                    {
                        CombatFxDirector.SpeedLines(targetPos, dir, tier >= 6 ? 8 : 4, 0.32f, fxColor);
                        // 残像普及（B4）：重击/终极技在出手段留一抹涂抹与短暂残像；轻击不堆量。
                        if (move.Weight != MoveWeight.Light)
                        {
                            try { CombatFxDirector.Smear(by, pos, targetPos, fxColor); } catch (Exception) { }
                            GhostTrail(by, move.Weight == MoveWeight.Ultimate ? 2 : 1, 0.26f, 0.30f, fxColor);
                        }
                        CombatFxDirector.SwooshLine(by, pos, targetPos, fxColor, tier, wScale);
                        System.Action slamFx = () =>
                        {
                            if (!thunderTemplate || !Code.Combat.Fx.AttackTemplateManager.TryThunderStrike(by, pos, targetPos, tier))
                                CombatFxDirector.GroundSlam(by, targetPos, wScale);
                        };
                        slamFx();
                        if (move.Id == "mv_fate_verdict") FateVerdictFx.Play(targetPos, fxColor, tier);
                        if (move.Id == "mv_concept_null") ConceptNullFx.Play(targetPos, fxColor, tier);
                        if (move.Id == "mv_blade_downfall") CombatFx.BladeDownfall(targetPos, fxColor, tier);
                        RhythmExtra(move, slamFx, pos, targetPos, by, tier, wScale);
                    }
                    break;
                case MoveKind.Chain:
                    if (targetPos.y == pos.y && targetPos.x == pos.x) break;
                    CombatMovePose.Nudge(by, dir, 0.2f);
                    if (visible)
                    {
                        CombatFxDirector.SpeedLines(targetPos, dir, tier >= 6 ? 6 : 3, 0.28f, fxColor);
                        // 残像普及（B4）：非轻击补一抹淡残像；连击分身（CombatClone）已有环绕残像，此处不堆量。
                        if (move.Weight != MoveWeight.Light)
                        {
                            try { CombatFxDirector.Afterimage(by, pos, 0.28f, 0.28f, fxColor); } catch (Exception) { }
                        }
                        CombatFxDirector.SwooshLine(by, pos, targetPos, fxColor, tier, wScale);
                        System.Action chainFx = () =>
                        {
                            if (thunderTemplate)
                                Code.Combat.Fx.AttackTemplateManager.TryThunderStrike(by, pos, targetPos, tier);
                        };
                        chainFx();
                        RhythmExtra(move, chainFx, pos, targetPos, by, tier, wScale);
                        if (move.Id == "mv_machine_flood") MachineFloodFx.Play(targetPos, fxColor, tier);
                        if (move.Weight != MoveWeight.Light)
                            CombatClone.Surround(by, targetPos, dir, fxColor, tier,
                                Mathf.Max(1, CombatClone.CountFor(tier, move.Weight) - 1));
                    }
                    break;
                case MoveKind.Domain:
                    float liftH = 0.5f, liftD = 0.7f;
                    if (move.Pose == PoseVariation.Aerial) { liftH = 0.7f; liftD = 0.85f; }
                    CombatMovePose.Lift(by, liftH, liftD);
                    float r = (1.2f + Mathf.Min(4f, tier * 0.25f)) * wScale;
                    if (visible)
                    {
                        CombatFxDirector.SpeedLines(targetPos, Vector2.up, tier >= 6 ? 6 : 3, 0.4f, fxColor);
                        CombatFxDirector.DomainCircle(targetPos, r, fxColor, tier, pCodex);
                        if (move.Id == "mv_spirit_sense") SpiritSenseFx.Play(targetPos, fxColor, tier);
                        if (move.Id == "mv_mind_abyss") MindAbyssFx.Play(targetPos, fxColor, tier);
                        if (move.Id == "mv_life_bloom") LifeBloomFx.Play(targetPos, fxColor, tier);
                        if (move.Id == "mv_time_freeze") TimeFreezeFx.Play(targetPos, fxColor, tier);
                        RhythmExtra(move, () => CombatFxDirector.DomainCircle(targetPos, r, fxColor, tier, pCodex), pos, targetPos, by, tier, wScale);
                    }
                    break;
                case MoveKind.Blast:
                    float liftB = 0.26f, recoilB = rangedStyle ? 0.55f : 0.28f;
                    if (move.Pose == PoseVariation.Fierce) recoilB *= 1.3f;
                    else if (move.Pose == PoseVariation.Aerial) { liftB = 0.4f; }
                    CombatMovePose.Lift(by, liftB, 0.34f);
                    CombatMovePose.Recoil(by, -dir, recoilB, 0.3f);
                    if (visible)
                    {
                        CombatFxDirector.SpeedLines(targetPos, dir, tier >= 6 ? 6 : 3, 0.3f, fxColor);
                        System.Action blastFx = () =>
                        {
                            if (fireTemplate && Code.Combat.Fx.AttackTemplateManager.TryFireBlast(by, pos, targetPos, tier)) return;
                            Code.Combat.Fx.AttackTemplateManager.TryElementProjectile(by, pos, targetPos, tier);
                            CombatFxDirector.Shockwave(targetPos, (3f + tier * 0.8f) * wScale);
                            CombatFxDirector.SpellBurst(by, targetPos, tier, wScale);
                        };
                        blastFx();
                        if (move.Id == "mv_blood_ocean") BloodOceanFx.Play(targetPos, fxColor, tier);
                        System.Action blastRhythmFx = fireTemplate
                            ? blastFx
                            : () => CombatFxDirector.SpellBurst(by, targetPos, tier, wScale);
                        RhythmExtra(move, blastRhythmFx, pos, targetPos, by, tier, wScale);
                    }
                    break;
                case MoveKind.Beam:
                    float recoilBeam = rangedStyle ? 0.5f : 0.3f;
                    if (move.Pose == PoseVariation.Fierce) recoilBeam *= 1.25f;
                    CombatMovePose.Recoil(by, -dir, recoilBeam, 0.3f);
                    if (visible) CombatFxDirector.SpeedLines((pos + targetPos) * 0.5f, dir, tier >= 6 ? 8 : 4, 0.35f, fxColor);
                    System.Action beamFx = () =>
                    {
                        if (fireTemplate && Code.Combat.Fx.AttackTemplateManager.TryFireBlast(by, pos, targetPos, tier)) return;
                        BeamVisual(by, pos, targetPos, tier);
                    };
                    beamFx();
                    if (move.Id == "mv_space_tear") SpaceTearFx.Play(targetPos, fxColor, tier);
                    if (move.Id == "mv_element_doom") ElementDoomFx.Play(targetPos, fxColor, tier);
                    RhythmExtra(move, beamFx, pos, targetPos, by, tier, wScale);
                    break;
                case MoveKind.Summon:
                    float liftS = 0.32f;
                    if (move.Pose == PoseVariation.Aerial) liftS = 0.5f;
                    CombatMovePose.Lift(by, liftS, 0.45f);
                    TrySummonFor(by, targetPos, tier);
                    if (visible)
                    {
                        CombatFxDirector.Afterimage(by, pos, 0.5f, 0.4f, TierColor(tier));
                        CombatFxDirector.DomainCircle(targetPos, 1.6f * wScale, TierColor(tier), tier, pCodex);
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

            ApplyTerrain(move, by, pos, targetPos, tier);

            if (move.IsGrapple && target != null && target.isAlive())
            {
                try { GrappleShow(move, by, target, pos, tier); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[MoveDirector] grapple: " + dsEx.Message); }
            }
            if (move.LinkOut != LinkState.None && target != null)
            {
                CombatLink.Apply(target, move.LinkOut, tier);
            }
        }

        private static void ApplyFeel(CombatMove move, Vector2 targetPos, Actor target, Actor by, bool visible)
        {
            if (!visible || move == null) return;
            // 定格只保留给重击/终极技；轻招不请求世界停帧，避免普攻也顿帧。
            if (move.Weight == MoveWeight.Light) return;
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

        /// <summary>
        /// 终极技的专属机制。十二招共用一套单体公式时，Domain 分支的半径只用来画圈、
        /// tags 只参与选招打分，玩家读到「吞没四周」「界内迟滞」却打不到第二个人。
        /// 这里把交付方式、半径、状态真正接进结算。
        /// </summary>
        private static void ApplyUltimateMechanic(UltimateMechanic pMech, Actor by, Vector2 pos,
            Vector2 targetPos, float pScale, float pDamage, int tier)
        {
            try
            {
                if (pDamage <= 0f) return;

                // 范围随境界五档成长：登神档半径覆盖世界对角，倍率/时长/采样段数同步放大。
                float worldDiag = UltimateMechanic.Diagonal(MapBox.width, MapBox.height);
                float r = Mathf.Max(1.2f, pMech.ScaledRadius(tier, worldDiag) * Mathf.Max(0.85f, pScale));
                float dmgMul = pMech.ScaledDamageMul(tier);
                float dur = pMech.ScaledDuration(tier);
                float selfDur = pMech.ScaledSelfDuration(tier);
                float healPct = pMech.ScaledHealPct(tier);
                int n = pMech.ScaledSamples(tier);

                switch (pMech.Deliver)
                {
                    case UltDeliver.Area:
                        AreaHit(by, targetPos, r, pDamage * dmgMul, pMech, true, dur);
                        break;

                    case UltDeliver.Burst:
                        // 周身爆发：圆心在施法者脚下，向外推开
                        AreaHit(by, pos, r, pDamage * dmgMul, pMech, true, dur);
                        SelfRally(by, pMech, healPct, selfDur);
                        break;

                    case UltDeliver.Path:
                    case UltDeliver.Chain:
                    {
                        // 沿施法者→目标采样。每段只打五折：若按段数均摊，末端目标
                        // 只能被最后两段够到，反而比原来的单体重击弱两成。
                        float seg = pDamage * dmgMul * 0.5f;
                        float segR = pMech.Deliver == UltDeliver.Chain ? r * 0.85f : r;
                        for (int i = 0; i < n; i++)
                        {
                            float t = (i + 1f) / n;
                            Vector2 at = Vector2.Lerp(pos, targetPos, t);
                            AreaHit(by, at, segR, seg, pMech, i == n - 1, dur);
                        }
                        break;
                    }

                    case UltDeliver.Rally:
                        SelfRally(by, pMech, healPct, selfDur);
                        AreaHit(by, pos, r, pDamage * dmgMul, pMech, true, dur);
                        break;
                }
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] 终极技机制异常: " + e.Message);
            }
        }

        private static void AreaHit(Actor by, Vector2 center, float radius, float damage,
            UltimateMechanic pMech, bool pStatus, float pDuration)
        {
            if (damage <= 0f || radius <= 0f) return;
            try
            {
                DSAoEDamageManager.ApplyAreaDamage(by, center, radius, damage, 0, true, false,
                    UltimateMechanic.EdgeDecay);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] 范围伤害异常: " + e.Message);
            }

            if (!pStatus || string.IsNullOrEmpty(pMech.Status)) return;
            try
            {
                string statusId = Code.Realm.AbilityCodex.RootedStatusResolver.Derive(pMech.Series, pMech.Status);
                DSAoEDamageManager.ApplyAreaStatus(by, center, radius, statusId, pDuration);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] 范围状态异常: " + e.Message);
            }
        }

        private static void SelfRally(Actor by, UltimateMechanic pMech, float pHealPct, float pSelfDuration)
        {
            if (by == null || !by.isAlive()) return;
            if (pHealPct > 0f)
            {
                try
                {
                    int amount = Mathf.RoundToInt(by.getMaxHealth() * pHealPct);
                    if (amount > 0) by.changeHealth(amount);
                }
                catch (System.Exception e)
                {
                    Code.Core.DSDebug.Verbose("[MoveDirector] 终极技自愈异常: " + e.Message);
                }
            }
            if (string.IsNullOrEmpty(pMech.SelfStatus)) return;
            try
            {
                Code.Core.DSStatusManager.SafeAddStatusEffect(by, pMech.SelfStatus,
                    Mathf.Clamp(pSelfDuration, 0.5f, 30f));
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] 终极技自身状态异常: " + e.Message);
            }
        }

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
                        MoveScript.Append(by, tier, new MoveCue(gap * 1.8f, MoveTempo.Follow, () =>
                        {
                            if (CombatFxDirector.CanFull(targetPos))
                                CombatFxDirector.Shockwave(targetPos, (4f + tier * 0.9f) * pScale);
                        }));
                        break;
                    case FxRhythm.Cascade:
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

        private static void GrappleShow(CombatMove move, Actor by, Actor target, Vector2 pos, int tier)
        {
            Vector2 toTarget = target.current_position - pos;
            if (toTarget.sqrMagnitude < 0.0001f) toTarget = new Vector2(1f, 0f);
            float grabDist = Mathf.Max(0.4f, toTarget.magnitude - 0.55f);
            Vector2 grabDir = toTarget.normalized;
            try { CombatMovePose.GrabPull(target, grabDir, grabDist, 0.22f); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[MoveDirector] grab pull: " + dsEx.Message); }
            CombatLink.Apply(target, LinkState.Grabbed, tier);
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

        private static void CinematicBeat(CombatMove move, Actor by, Vector2 targetPos, int tier)
        {
            if (by == null || !by.isAlive()) return;
            if (!CanFull(targetPos)) return;
            if (move.Weight == MoveWeight.Ultimate)
            {
                CombatFxHitStop.Request(targetPos, 0.08f);
                CombatFxCinema.SlowMo(0.45f, 0.3f);
                ScreenFxLayer.Impact(TierColor(tier), 3);
            }
            else if (move.Weight == MoveWeight.Heavy && tier >= 8)
            {
                CombatFxHitStop.Request(targetPos, 0.05f);
                CombatFxCinema.SlowMo(0.6f, 0.18f);
                ScreenFxLayer.Impact(TierColor(tier), 2);
            }
            else if (move.Weight == MoveWeight.Heavy && tier >= 4)
            {
                CombatFxHitStop.Request(targetPos, 0.04f);
            }
            // 普通招（Light / 低阶 Heavy）不再请求停帧，定格集中给高阶重击与终极技。
        }

        private static bool IsRangedStyle(Actor by)
        {
            return Code.Combat.AI.CombatStyle.IsRanged(by);
        }

        private static void BeamVisual(Actor by, Vector2 pos, Vector2 targetPos, int tier)
        {
            if (!CanFull(targetPos) || !CanFull(pos)) return;
            Vector2 d = targetPos - pos;
            if (d.magnitude < 0.5f) return;
            Color c = TierColor(tier);
            // 贯穿光束本体：出手点→目标的分层光束（辉光/主束/白核/源点/沿线光点），落点星芒与落雷仍由下方命中反馈负责。
            CombatFxDirector.BeamRay(by, pos, targetPos, c, tier, 1f, 0.22f);
            for (int i = 0; i < 6; i++)
            {
                float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                CombatFxCore.Spawn(CombatFxArt.HitStars[UnityEngine.Random.Range(0, CombatFxArt.HitStars.Length)],
                    targetPos + new Vector2(0f, 0.17f), 0.1f, 0.35f, FxLayer.Top, 40)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.3f, 0.12f)
                    .Moving(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 7f, 0f, 2f, 0f);
            }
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
            if (tier >= 10) CombatFxHitStop.Request(targetPos, 0.14f);
        }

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
