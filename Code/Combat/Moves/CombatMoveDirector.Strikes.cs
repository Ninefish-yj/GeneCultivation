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

            Vector2 dir = targetPos - pos;
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();

            // 机制在表现之前结算：先让伤害/状态真的落下去，再播招式动画。
            if (mech != null && by != null)
                ApplyUltimateMechanic(mech, by, pos, targetPos, wScale, ultDamage, tier);

            bool rangedStyle = IsRangedStyle(by);
            Color fxColor = TierColor(tier);
            switch (move.Kind)
            {
                case MoveKind.Lunge:
                    float d1 = Mathf.Min(1.6f, Vector2.Distance(pos, targetPos) * 0.7f);
                    float dur1 = 0.34f;
                    if (move.Pose == PoseVariation.Flow) { d1 *= 1.3f; dur1 *= 0.8f; }
                    else if (move.Pose == PoseVariation.Fierce) { d1 *= 0.8f; dur1 *= 1.4f; }
                    CombatMovePose.Dash(by, dir, d1, dur1);
                    if (move.Id == "mv_beast_avatar") BeastAvatarFx.Play(targetPos, fxColor, tier);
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
                    if (move.Id == "mv_death_ferry") DeathFerryFx.Play(targetPos, fxColor, tier);
                    break;
                case MoveKind.Strike:
                    float d2 = Mathf.Min(0.9f, Vector2.Distance(pos, targetPos) * 0.55f);
                    float dur2 = 0.34f;
                    if (move.Pose == PoseVariation.Fierce) { d2 *= 1.2f; dur2 *= 1.3f; }
                    else if (move.Pose == PoseVariation.Stealth) { d2 *= 0.6f; dur2 *= 0.7f; }
                    else if (move.Pose == PoseVariation.Aerial) { CombatMovePose.Lift(by, 0.5f, 0.55f); d2 *= 1.1f; }
                    CombatMovePose.Slam(by, dir, d2, dur2);
                    if (move.Id == "mv_fate_verdict") FateVerdictFx.Play(targetPos, fxColor, tier);
                    if (move.Id == "mv_concept_null") ConceptNullFx.Play(targetPos, fxColor, tier);
                    break;
                case MoveKind.Chain:
                    if (targetPos.y == pos.y && targetPos.x == pos.x) break;
                    CombatMovePose.Nudge(by, dir, 0.2f);
                    if (move.Id == "mv_machine_flood") MachineFloodFx.Play(targetPos, fxColor, tier);
                    break;
                case MoveKind.Domain:
                    float liftH = 0.5f, liftD = 0.7f;
                    if (move.Pose == PoseVariation.Aerial) { liftH = 0.7f; liftD = 0.85f; }
                    CombatMovePose.Lift(by, liftH, liftD);
                    if (move.Id == "mv_spirit_sense") SpiritSenseFx.Play(targetPos, fxColor, tier);
                    if (move.Id == "mv_mind_abyss") MindAbyssFx.Play(targetPos, fxColor, tier);
                    if (move.Id == "mv_life_bloom") LifeBloomFx.Play(targetPos, fxColor, tier);
                    if (move.Id == "mv_time_freeze") TimeFreezeFx.Play(targetPos, fxColor, tier);
                    break;
                case MoveKind.Blast:
                    float liftB = 0.26f, recoilB = rangedStyle ? 0.55f : 0.28f;
                    if (move.Pose == PoseVariation.Fierce) recoilB *= 1.3f;
                    else if (move.Pose == PoseVariation.Aerial) { liftB = 0.4f; }
                    CombatMovePose.Lift(by, liftB, 0.34f);
                    CombatMovePose.Recoil(by, -dir, recoilB, 0.3f);
                    if (move.Id == "mv_blood_ocean") BloodOceanFx.Play(targetPos, fxColor, tier);
                    break;
                case MoveKind.Beam:
                    float recoilBeam = rangedStyle ? 0.5f : 0.3f;
                    if (move.Pose == PoseVariation.Fierce) recoilBeam *= 1.25f;
                    CombatMovePose.Recoil(by, -dir, recoilBeam, 0.3f);
                    if (move.Id == "mv_space_tear") SpaceTearFx.Play(targetPos, fxColor, tier);
                    if (move.Id == "mv_element_doom") ElementDoomFx.Play(targetPos, fxColor, tier);
                    break;
                case MoveKind.Summon:
                    float liftS = 0.32f;
                    if (move.Pose == PoseVariation.Aerial) liftS = 0.5f;
                    CombatMovePose.Lift(by, liftS, 0.45f);
                    TrySummonFor(by, targetPos, tier);
                    break;
                case MoveKind.Heal:
                case MoveKind.Buff:
                    float liftH2 = 0.18f;
                    if (move.Pose == PoseVariation.Aerial) liftH2 = 0.32f;
                    CombatMovePose.Lift(by, liftH2, 0.3f);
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
            }
        }

        private static bool IsRangedStyle(Actor by)
        {
            return Code.Combat.AI.CombatStyle.IsRanged(by);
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
