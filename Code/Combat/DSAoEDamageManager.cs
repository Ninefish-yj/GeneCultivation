
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Code.Core;

namespace Code.Combat
{
    public static class DSAoEDamageManager
    {

        public static int ApplyAreaDamage(
            Actor attacker,
            Vector2 centerPosition,
            float radius,
            float baseDamage,
            int damageType = 0,
            bool distanceDecay = true,
            bool hitAllies = false,
            float minDecay = 0f)
        {
            if (attacker == null || World.world == null) return 0;
            if (radius <= 0f || baseDamage <= 0f) return 0;
            if (float.IsNaN(baseDamage) || float.IsInfinity(baseDamage)) return 0;

            try
            {
                WorldTile centerTile = World.world.GetTileSimple((int)centerPosition.x, (int)centerPosition.y);
                if (centerTile == null) return 0;

                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, radius + 5f, false);
                if (nearbyUnits == null) return 0;

                int hitCount = 0;

                foreach (Actor target in nearbyUnits)
                {
                    if (target == null || !target.isAlive() || Code.Data.ActorDataAccessor.GetData(target) == null) continue;
                    if (target == attacker) continue;

                    if (!hitAllies && !IsEnemy(attacker, target)) continue;

                    float dist = Vector2.Distance(centerPosition, target.current_position);
                    if (dist > radius) continue;

                    float finalDamage = baseDamage;
                    if (distanceDecay && radius > 0f)
                    {
                        // minDecay 给大范围技能留伤害保底：1-d/r 在边缘归零，
                        // 半径 5 格的领域技会把外圈打成个位数，等于白放。
                        float floor = minDecay > 0f ? Mathf.Clamp01(minDecay) : 0f;
                        finalDamage *= Mathf.Max(floor, 1f - dist / radius);
                    }

                    if (finalDamage <= 0f) continue;

                    ApplyDamageToTarget(attacker, target, finalDamage, damageType);
                    hitCount++;
                }

                return hitCount;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[AOE伤害] ApplyAreaDamage 异常: {e.Message}");
                return 0;
            }
        }

        public static int ApplyAreaDamageAtCaster(
            Actor attacker,
            float radius,
            float baseDamage,
            int damageType = 0,
            bool distanceDecay = true,
            bool hitAllies = false)
        {
            if (attacker == null) return 0;
            return ApplyAreaDamage(attacker, attacker.current_position, radius, baseDamage,
                damageType, distanceDecay, hitAllies);
        }


        public static int ApplyAreaHeal(
            Actor healer,
            Vector2 centerPosition,
            float radius,
            float healAmount,
            bool includeSelf = true)
        {
            if (healer == null || World.world == null) return 0;
            if (radius <= 0f || healAmount <= 0f) return 0;
            if (float.IsNaN(healAmount) || float.IsInfinity(healAmount)) return 0;

            try
            {
                WorldTile centerTile = World.world.GetTileSimple((int)centerPosition.x, (int)centerPosition.y);
                if (centerTile == null) return 0;

                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, radius + 5f, false);
                if (nearbyUnits == null) return 0;

                int healedCount = 0;

                foreach (Actor target in nearbyUnits)
                {
                    if (target == null || !target.isAlive()) continue;
                    if (!includeSelf && target == healer) continue;

                    if (!IsAlly(healer, target)) continue;

                    float dist = Vector2.Distance(centerPosition, target.current_position);
                    if (dist > radius) continue;

                    target.changeHealth(Mathf.RoundToInt(healAmount));
                    healedCount++;
                }

                return healedCount;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[AOE治疗] ApplyAreaHeal 异常: {e.Message}");
                return 0;
            }
        }


        public static int ApplyAreaStatus(
            Actor attacker,
            Vector2 centerPosition,
            float radius,
            string statusId,
            float duration,
            bool hitAllies = false)
        {
            if (attacker == null || World.world == null) return 0;
            if (radius <= 0f || string.IsNullOrEmpty(statusId)) return 0;

            try
            {
                WorldTile centerTile = World.world.GetTileSimple((int)centerPosition.x, (int)centerPosition.y);
                if (centerTile == null) return 0;

                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, radius + 5f, false);
                if (nearbyUnits == null) return 0;

                int hitCount = 0;
                foreach (Actor target in nearbyUnits)
                {
                    if (target == null || !target.isAlive()) continue;
                    if (target == attacker) continue;
                    if (!hitAllies && !IsEnemy(attacker, target)) continue;

                    float dist = Vector2.Distance(centerPosition, target.current_position);
                    if (dist > radius) continue;

                    if (StatusResistPatch.IsControlStatus(statusId))
                        StatusResistPatch.RecordAttacker(target, attacker);
                    SafeAddStatus(target, statusId, duration);
                    hitCount++;
                }

                return hitCount;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[AOE状态] ApplyAreaStatus 异常: {e.Message}");
                return 0;
            }
        }

        private static readonly ConditionalWeakTable<Actor, Dictionary<string, float>> StatusRefresh =
            new ConditionalWeakTable<Actor, Dictionary<string, float>>();
        private const float StatusRefreshInterval = 0.5f;

        private static void SafeAddStatus(Actor target, string statusId, float duration)
        {
            try
            {
                float now = Time.unscaledTime;
                Dictionary<string, float> lastByStatus = StatusRefresh.GetOrCreateValue(target);
                if (lastByStatus.TryGetValue(statusId, out float last) && now - last < StatusRefreshInterval) return;
                if (lastByStatus.Count > 48) lastByStatus.Clear();
                lastByStatus[statusId] = now;
                Code.Core.DSStatusManager.SafeAddStatusEffect(target, statusId, duration);
            }
            catch (Exception e) { DSDebug.Verbose($"[AOE状态] 附加 {statusId} 失败: {e.Message}"); }
        }


        private static bool IsEnemy(Actor a, Actor b)
        {
            if (a == null || b == null) return false;

            if (a.kingdom != null && b.kingdom != null)
            {
                return a.kingdom.isEnemy(b.kingdom);
            }

            if (a.kingdom == null && b.kingdom == null)
            {
                return false;
            }

            return true;
        }

        private static bool IsAlly(Actor a, Actor b)
        {
            if (a == null || b == null) return false;
            if (a == b) return true;

            if (a.kingdom != null && b.kingdom != null)
            {
                return a.kingdom == b.kingdom || !a.kingdom.isEnemy(b.kingdom);
            }

            return false;
        }

        private static void ApplyDamageToTarget(Actor attacker, Actor target, float damage, int damageType)
        {
            if (target == null || !target.isAlive() || damage <= 0f) return;
            if (float.IsNaN(damage) || float.IsInfinity(damage)) return;

            try
            {
                target.getHit(damage, false, AttackType.Other, attacker, false, false, true);
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[AOE伤害] ApplyDamageToTarget 异常: {e.Message}");
            }

            // 技巧命中 → 受击姿态（轻颤/后仰/打飞）。只在技巧结算窗口内生效，不改其它范围伤害的手感。
            try
            {
                if (Code.Realm.AbilityCodex.TechniqueCaster.ResolvingTechnique && target.isAlive())
                {
                    float maxHp = 0f;
                    try { maxHp = target.getMaxHealth(); } catch { }
                    Code.Combat.Moves.CombatImpactPose.OnHit(target, attacker, damage, maxHp);
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[AOE伤害] 受击姿态异常: {e.Message}");
            }
        }
    }
}
