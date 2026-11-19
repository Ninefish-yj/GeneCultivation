// ============================================================
// 文件: RealmFeatures.Queries.cs
// 职责: 世界状态查询与倍率——真神/超凡检测、邻近修者、消耗与战斗倍率
// ============================================================

using System;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;

namespace Code.Realm
{
    public static partial class RealmFeatures
    {
        private static bool _trueGodCacheValue;
        private static float _trueGodCacheTime = -999f;

        public static bool HasTrueGodInWorld()
        {
            if (UnityEngine.Time.realtimeSinceStartup - _trueGodCacheTime < 1f) return _trueGodCacheValue;
            _trueGodCacheTime = UnityEngine.Time.realtimeSinceStartup;
            _trueGodCacheValue = ComputeHasTrueGodInWorld();
            return _trueGodCacheValue;
        }

        private static bool ComputeHasTrueGodInWorld()
        {
            try
            {
                var ids = AnnualTickManager.GetActiveCultivatorIds();
                foreach (long id in ids)
                {
                    Actor a = SystemManagerExtensions.FindActorById(id);
                    if (a != null && a.isAlive() && CultivationData.GetRealmTier(a) >= 12)
                    {
                        return true;
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] HasTrueGodInWorld 异常: " + dsEx.Message); }
            return false;
        }

        /// <summary>
        /// 检查当前世界是否存在13阶超神级（供全局系统读取）。
        /// </summary>
        public static bool HasTranscendentInWorld()
        {
            try
            {
                var ids = AnnualTickManager.GetActiveCultivatorIds();
                foreach (long id in ids)
                {
                    Actor a = SystemManagerExtensions.FindActorById(id);
                    if (a != null && a.isAlive() && CultivationData.GetRealmTier(a) >= 13)
                    {
                        return true;
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] HasTranscendentInWorld 异常: " + dsEx.Message); }
            return false;
        }

        /// <summary>
        /// 统计指定半径内的超能者数量（不含自身）。
        /// </summary>
        public static int CountNearbyCultivators(Actor actor, float radius)
        {
            int count = 0;
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var units)) return 0;
                foreach (var unit in units)
                {
                    if (unit == null || !unit.isAlive() || unit == actor) continue;
                    if (CultivationData.GetRealmTier(unit) <= 0) continue;
                    float dist = Vector2.Distance(actor.current_position, unit.current_position);
                    if (dist <= radius) count++;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] CountNearbyCultivators 异常: " + dsEx.Message); }
            return count;
        }

        /// <summary>
        /// 检查指定单位周围radius格内是否存在tier阶以上的干涉者（8阶+）。
        /// 用于规则压制沉默检测。
        /// </summary>
        public static bool HasRuleSuppressorNearby(Actor actor, float radius)
        {
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var units)) return false;
                int actorTier = CultivationData.GetRealmTier(actor);
                foreach (var unit in units)
                {
                    if (unit == null || !unit.isAlive() || unit == actor) continue;
                    int unitTier = CultivationData.GetRealmTier(unit);
                    if (unitTier >= 8 && unitTier > actorTier)
                    {
                        float dist = Vector2.Distance(actor.current_position, unit.current_position);
                        if (dist <= radius) return true;
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] HasRuleSuppressorNearby 异常: " + dsEx.Message); }
            return false;
        }

        /// <summary>
        /// 获取境界技能能量消耗倍率（精细掌控等效果影响）。
        /// 5阶精细掌控：-25%；9阶本源回归：额外-20%；13阶至高：额外-30%。
        /// </summary>
        public static float GetAbilityCostMultiplier(Actor actor)
        {
            if (actor == null) return 1f;
            int tier = CultivationData.GetRealmTier(actor);
            float mult = 1f;
            if (tier >= 5) mult *= 0.75f;  // 精细掌控
            if (tier >= 9) mult *= 0.80f;  // 本源回归
            if (tier >= 13) mult *= 0.70f; // 至高权能
            return mult;
        }

        // ============================================================
        //  战斗中的境界特色效果
        // ============================================================

        /// <summary>
        /// 获取境界战斗伤害倍率
        /// 在战斗中调用，不同境界有不同的伤害加成
        /// </summary>
        public static float GetRealmCombatMultiplier(int tier)
        {
            switch (tier)
            {
                case 1: return 1.0f;    // 超能者：基础
                case 2: return 1.1f;    // E级：+10%
                case 3: return 1.25f;   // D级：+25%
                case 4: return 1.5f;    // C级：+50%
                case 5: return 1.8f;    // B级：+80%
                case 6: return 2.2f;    // A级：+120%【战力分水岭】
                case 7: return 2.7f;    // S级：+170%
                case 8: return 3.5f;    // 称号级：+250%【能量转规则】
                case 9: return 4.5f;    // 天灾级：+350%
                case 10: return 6.0f;   // 使徒级：+500%
                case 11: return 8.0f;   // 登神级：+700%
                case 12: return 12.0f;  // 真神级：+1100%
                case 13: return 20.0f;  // 超神级：+1900%
                default: return 1.0f;
            }
        }

        /// <summary>
        /// 获取境界防御倍率
        /// 在战斗中调用，不同境界有不同的防御加成
        /// </summary>
        public static float GetRealmDefenseMultiplier(int tier)
        {
            switch (tier)
            {
                case 1: return 1.0f;
                case 2: return 1.05f;
                case 3: return 1.15f;
                case 4: return 1.3f;    // C级：抗火抗毒
                case 5: return 1.45f;
                case 6: return 1.7f;    // A级：场域防护
                case 7: return 2.0f;    // S级：实体化防御
                case 8: return 2.5f;    // 称号级：规则防护
                case 9: return 3.0f;
                case 10: return 4.0f;
                case 11: return 5.5f;   // 登神级：圣化防御
                case 12: return 8.0f;   // 真神级：不朽肉身
                case 13: return 15.0f;  // 超神级：永恒维度
                default: return 1.0f;
            }
        }

        // ============================================================
                                // ============================================================


        // ============================================================
        //  工具方法
        // ============================================================

        /// <summary>获取单位最大血量（0.51.x 公开 API）</summary>
        private static float GetMaxHealth(Actor actor)
        {
            if (actor == null) return 0f;
            try { return actor.getMaxHealth(); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] GetMaxHealth 异常: " + dsEx.Message); }
            return 0f;
        }

        /// <summary>获取境界修炼效率倍率（影响超能能量增长速度）</summary>
        public static float GetRealmCultivationEfficiency(int tier)
        {
            switch (tier)
            {
                case 1: return 1.0f;
                case 2: return 1.2f;
                case 3: return 1.5f;
                case 4: return 1.8f;
                case 5: return 2.2f;    // B级：精细控制
                case 6: return 2.7f;    // A级：场域增幅
                case 7: return 3.3f;
                case 8: return 4.0f;    // 称号级：规则加速
                case 9: return 5.0f;    // 天灾级：本源回归
                case 10: return 6.5f;
                case 11: return 8.5f;
                case 12: return 12.0f;  // 真神级：永续闭环
                case 13: return 20.0f;  // 超神级：完整本源
                default: return 1.0f;
            }
        }

                        

        /// <summary>基因进化：10阶突破时清空普通基因，只留神圣基因</summary>

        /// <summary>所有基因效果翻倍</summary>
        private static void ApplyGeneEffectDouble(Actor actor)
        {
            try
            {
                if (!actor.hasTrait("ds_gene_double"))
                {
                    actor.addTrait("ds_gene_double", false);
                }
                DSDebug.Verbose($"[GeneCultivation] {actor.name} 所有基因效果翻倍");
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[GeneCultivation] 基因效果翻倍失败: {e.Message}");
            }
        }

        /// <summary>
        /// 动物开智：非智慧生物（动物）达到3阶后获得原版 civilized（文明化）特质。
        /// 幂等：已有 civilized / 智慧种族跳过。由 ApplyRealmFeaturesForTier case3 调用——
        /// 突破时（ApplyAllRealmFeaturesUpTo）与年度结算（ApplyAnnualRealmFeatures）双路径覆盖，
        /// 旧档 3 阶以上动物在下次年度结算自动补开智。
        /// 开智后 IsHumanoidCivilized=true → 修炼速度惩罚解除，走智慧生物正常修炼路线。
        /// </summary>
        private static void TryCivilizeAnimal(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            if (actor.isSapient() || !actor.isAnimal()) return;   // 智慧种族无需开智
            // v0.28.63：虫族保持虫群社会（不授予文明化，避免被并入普通王国而"社会结构被覆盖"）
            if (Code.Compat.ZergCompat.IsZerg(actor)) return;
            if (actor.hasTrait("civilized")) return;              // 已开智（幂等）
            try
            {
                actor.addTrait("civilized", false);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 达到3阶获得高级脑功能区·文明化（动物开智）");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[GeneCultivation] TryCivilizeAnimal异常: {actor.getName()}, {e.Message}");
            }
        }
    }
}
