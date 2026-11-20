
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Code.Core;

namespace Code.Combat
{
    /// <summary>
    /// 统一AOE伤害管理器
    /// 提供范围伤害的统一接口，修复了原实现的性能和敌友判断问题
    /// </summary>
    public static class DSAoEDamageManager
    {
        // ============================================================
        // 核心AOE伤害方法
        // ============================================================

        /// <summary>
        /// 对指定位置周围的敌人造成范围伤害
        /// </summary>
        /// <param name="attacker">施法者（用于敌友判断和伤害加成）</param>
        /// <param name="centerPosition">AOE中心位置</param>
        /// <param name="radius">伤害半径（世界坐标单位）</param>
        /// <param name="baseDamage">基础伤害</param>
        /// <param name="damageType">伤害类型（0=物理，1=魔法，2=真实）</param>
        /// <param name="distanceDecay">是否启用距离衰减（中心伤害最高，边缘为0）</param>
        /// <param name="hitAllies">是否伤害友军（默认false，只伤害敌人）</param>
        /// <returns>命中的敌人数量</returns>
        public static int ApplyAreaDamage(
            Actor attacker,
            Vector2 centerPosition,
            float radius,
            float baseDamage,
            int damageType = 0,
            bool distanceDecay = true,
            bool hitAllies = false)
        {
            if (attacker == null || World.world == null) return 0;
            if (radius <= 0f || baseDamage <= 0f) return 0;
            // NaN/Infinity 会写坏生命值存档，直接拦截。
            if (float.IsNaN(baseDamage) || float.IsInfinity(baseDamage)) return 0;

            try
            {
                // 获取中心瓦片
                WorldTile centerTile = World.world.GetTileSimple((int)centerPosition.x, (int)centerPosition.y);
                if (centerTile == null) return 0;

                // 使用空间分区查询附近单位（性能优化，替代遍历所有单位）
                // 参数: 中心瓦片, chunk搜索范围, 搜索半径, 是否包含死亡单位
                var nearbyUnits = Code.Core.WorldQuery.SnapshotNearby(centerTile, 16, radius + 5f, false);
                if (nearbyUnits == null) return 0;

                int hitCount = 0;

                foreach (Actor target in nearbyUnits)
                {
                    if (target == null || !target.isAlive() || Code.Data.ActorDataAccessor.GetData(target) == null) continue;
                    if (target == attacker) continue;

                    // 敌友判断
                    if (!hitAllies && !IsEnemy(attacker, target)) continue;

                    // 距离检查
                    float dist = Vector2.Distance(centerPosition, target.current_position);
                    if (dist > radius) continue;

                    // 计算最终伤害
                    float finalDamage = baseDamage;
                    if (distanceDecay && radius > 0f)
                    {
                        // 线性距离衰减：中心100%，边缘0%
                        finalDamage *= Mathf.Max(0f, 1f - dist / radius);
                    }

                    if (finalDamage <= 0f) continue;

                    // 造成伤害（使用原版getHit，经过抗性和防御计算）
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

        /// <summary>
        /// 对施法者周围的敌人造成范围伤害
        /// </summary>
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

        /// <summary>
        /// 对目标单位周围的敌人造成范围伤害
        /// </summary>
                // ============================================================
        // 范围治疗方法
        // ============================================================

        /// <summary>
        /// 对指定位置周围的友军进行范围治疗
        /// </summary>
        /// <param name="healer">治疗者</param>
        /// <param name="centerPosition">治疗中心位置</param>
        /// <param name="radius">治疗半径</param>
        /// <param name="healAmount">治疗量</param>
        /// <param name="includeSelf">是否包含自己</param>
        /// <returns>治疗的友军数量</returns>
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

                    // 只治疗友军
                    if (!IsAlly(healer, target)) continue;

                    float dist = Vector2.Distance(centerPosition, target.current_position);
                    if (dist > radius) continue;

                    // 走原版 changeHealth：自动向 getMaxHealth() 收敛，并触发原生生命变更路径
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

        // ============================================================
        // 范围状态方法
        // ============================================================

        /// <summary>
        /// 对指定位置周围的敌人附加状态（不造成伤害）
        /// </summary>
        /// <param name="attacker">施法者（用于敌友判断）</param>
        /// <param name="centerPosition">中心位置</param>
        /// <param name="radius">半径（世界坐标单位）</param>
        /// <param name="statusId">原版状态 id（frozen/stunned/burning…）</param>
        /// <param name="duration">持续时间（秒）</param>
        /// <param name="hitAllies">是否也作用于友军（默认 false）</param>
        /// <returns>命中的单位数量</returns>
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

                    // 硬控交给 StatusResistPatch.Prefix 统一判定：先记录施法者为本次状态来源，
                    // 避免 AOE/持续场直接 addStatusEffect 绕过境界差抵抗，也避免重复掷两次概率。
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

        // 参考蛊真人 GzSkillStatus：同一单位同一状态 0.5 秒内只重挂一次，
        // 避免持续场/多段超能每 tick 重复 addStatusEffect 造成状态栏与属性重算抖动。
        private static readonly ConditionalWeakTable<Actor, Dictionary<string, float>> StatusRefresh =
            new ConditionalWeakTable<Actor, Dictionary<string, float>>();
        private const float StatusRefreshInterval = 0.5f;

        /// <summary>加状态失败不影响其它目标；高频重复挂载按单位+状态节流。</summary>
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

        // ============================================================
        // 辅助方法
        // ============================================================

        /// <summary>
        /// 判断两个单位是否为敌人
        /// </summary>
        private static bool IsEnemy(Actor a, Actor b)
        {
            if (a == null || b == null) return false;

            // 都有王国时，判断王国是否敌对
            if (a.kingdom != null && b.kingdom != null)
            {
                return a.kingdom.isEnemy(b.kingdom);
            }

            // 一方无王国时，默认视为敌人（野生生物/中立单位）
            // 但如果是同一种族的野生单位，视为中立
            if (a.kingdom == null && b.kingdom == null)
            {
                // 双方都是野生单位，不互相伤害
                return false;
            }

            // 一方有王国一方没有，视为敌人（野生单位攻击城市等）
            return true;
        }

        /// <summary>
        /// 判断两个单位是否为友军
        /// </summary>
        private static bool IsAlly(Actor a, Actor b)
        {
            if (a == null || b == null) return false;
            if (a == b) return true;

            // 同一王国视为友军
            if (a.kingdom != null && b.kingdom != null)
            {
                return a.kingdom == b.kingdom || !a.kingdom.isEnemy(b.kingdom);
            }

            // 都无王国时，视为中立（不互相治疗）
            return false;
        }

        /// <summary>
        /// 对目标造成伤害（使用原版getHit，经过抗性和防御计算）
        /// </summary>
        private static void ApplyDamageToTarget(Actor attacker, Actor target, float damage, int damageType)
        {
            if (target == null || !target.isAlive() || damage <= 0f) return;
            if (float.IsNaN(damage) || float.IsInfinity(damage)) return;

            try
            {
                // 原版签名：getHit(伤害, 闪白, 攻击类型, 攻击者, 抖动时跳过, 金属武器, 检查减伤)
                // pCheckDamageReduction 必须为 true，否则会绕过护甲与 checkSpecialAttackLogic；
                // pSkipIfShake 用 false，避免持续场 tick 被受击抖动帧吞掉。
                target.getHit(damage, false, AttackType.Other, attacker, false, false, true);
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[AOE伤害] ApplyDamageToTarget 异常: {e.Message}");
            }
        }
    }
}
