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

            if (target != null && target.isAlive() && move.Kind != MoveKind.Heal && move.Kind != MoveKind.Buff)
            {
                try
                {
                    // 有专属机制的终极技，单体这一下只保留 62%，其余交给下面的范围结算。
                    // 若仍按 100% 打单体再扫一圈，主目标会白吃一份额外伤害。
                    target.getHit(ultDamage, false, AttackType.Other, by, false, false, true);
                }
                catch (System.Exception dsEx)
                {
                    Code.Core.DSDebug.Verbose("[MoveDirector] 招式伤害结算异常: " + dsEx.Message);
                }
            }

            Vector2 dir = targetPos - pos;
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();

            bool rangedStyle = IsRangedStyle(by);
            Color fxColor = TierTint.Of(tier);
            switch (move.Kind)
            {
                case MoveKind.Lunge:
                    float d1 = Mathf.Min(1.6f, Vector2.Distance(pos, targetPos) * 0.7f);
                    float dur1 = 0.34f;
                    if (move.Pose == PoseVariation.Flow) { d1 *= 1.3f; dur1 *= 0.8f; }
                    else if (move.Pose == PoseVariation.Fierce) { d1 *= 0.8f; dur1 *= 1.4f; }
                    CombatMovePose.Dash(by, dir, d1, dur1);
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
                    break;
                case MoveKind.Strike:
                    float d2 = Mathf.Min(0.9f, Vector2.Distance(pos, targetPos) * 0.55f);
                    float dur2 = 0.34f;
                    if (move.Pose == PoseVariation.Fierce) { d2 *= 1.2f; dur2 *= 1.3f; }
                    else if (move.Pose == PoseVariation.Stealth) { d2 *= 0.6f; dur2 *= 0.7f; }
                    else if (move.Pose == PoseVariation.Aerial) { CombatMovePose.Lift(by, 0.5f, 0.55f); d2 *= 1.1f; }
                    CombatMovePose.Slam(by, dir, d2, dur2);
                    break;
                case MoveKind.Chain:
                    if (targetPos.y == pos.y && targetPos.x == pos.x) break;
                    CombatMovePose.Nudge(by, dir, 0.2f);
                    break;
                case MoveKind.Domain:
                    float liftH = 0.5f, liftD = 0.7f;
                    if (move.Pose == PoseVariation.Aerial) { liftH = 0.7f; liftD = 0.85f; }
                    CombatMovePose.Lift(by, liftH, liftD);
                    break;
                case MoveKind.Blast:
                    float liftB = 0.26f, recoilB = rangedStyle ? 0.55f : 0.28f;
                    if (move.Pose == PoseVariation.Fierce) recoilB *= 1.3f;
                    else if (move.Pose == PoseVariation.Aerial) { liftB = 0.4f; }
                    CombatMovePose.Lift(by, liftB, 0.34f);
                    CombatMovePose.Recoil(by, -dir, recoilB, 0.3f);
                    break;
                case MoveKind.Beam:
                    float recoilBeam = rangedStyle ? 0.5f : 0.3f;
                    if (move.Pose == PoseVariation.Fierce) recoilBeam *= 1.25f;
                    CombatMovePose.Recoil(by, -dir, recoilBeam, 0.3f);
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

            try { MoveShow.Play(move, by, pos, targetPos, tier, fxColor); }
            catch (System.Exception dsExMv) { Code.Core.DSDebug.Verbose("[MoveShow] " + dsExMv.Message); }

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
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[MoveDirector] Terrain: " + e.Message);
            }
        }
    }
}
