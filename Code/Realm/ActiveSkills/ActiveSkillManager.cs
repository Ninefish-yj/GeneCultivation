// ============================================================
// 主动技能管理器（v0.39.13）
// 单一职责：技能冷却计时、释放技能效果
// 直接接现有系统：伤害用 getHit，状态用 DSStatusManager
// ============================================================

using System.Collections.Generic;
using Code.Core;
using Code.Data;
using Code.Realm.Prototype;
using UnityEngine;

namespace Code.Realm.ActiveSkills
{
    public static class ActiveSkillManager
    {
        // custom_data 键：冷却结束时间（float，游戏时间戳）
        private const string KEY_COOLDOWN_PREFIX = "ds_skill_cd_";
        // custom_data 键：自身增益剩余时间（float）
        private const string KEY_BUFF_PREFIX = "ds_skill_buff_";

        /// <summary>检查技能是否可用（冷却好了 + 境界够）</summary>
        public static bool CanCast(Actor caster, ActiveSkillType type)
        {
            if (caster == null) return false;
            var def = ActiveSkillRegistry.Get(type);
            if (def == null) return false;

            // 检查解锁
            var unlocked = ActiveSkillRegistry.GetUnlockedSkills(caster);
            if (!unlocked.Contains(type)) return false;

            // 检查冷却
            float remaining = GetCooldownRemaining(caster, type);
            if (remaining > 0f) return false;

            // 检查境界（8阶以上才能用主动技能）
            int tier = CultivationData.GetRealmTier(caster);
            if (tier < 8) return false;

            return true;
        }

        /// <summary>获取技能剩余冷却时间（秒）</summary>
        public static float GetCooldownRemaining(Actor caster, ActiveSkillType type)
        {
            if (caster == null) return 0f;
            var data = ActorDataAccessor.GetData(caster);
            if (data == null || data.custom_data_float == null) return 0f;

            string key = KEY_COOLDOWN_PREFIX + type;
            float cooldownEnd;
            if (!data.custom_data_float.TryGetValue(key, out cooldownEnd)) return 0f;

            float remaining = cooldownEnd - Time.time;
            return Mathf.Max(0f, remaining);
        }

        /// <summary>释放技能（返回是否成功）</summary>
        public static bool Cast(Actor caster, ActiveSkillType type, Actor target = null)
        {
            if (!CanCast(caster, type)) return false;

            var def = ActiveSkillRegistry.Get(type);
            if (def == null) return false;

            // 设冷却
            SetCooldown(caster, type, def.Cooldown);

            // 执行效果
            ExecuteEffect(caster, type, target, def);

            return true;
        }

        /// <summary>设置冷却</summary>
        private static void SetCooldown(Actor caster, ActiveSkillType type, float cooldown)
        {
            var data = ActorDataAccessor.GetData(caster);
            if (data == null || data.custom_data_float == null) return;
            string key = KEY_COOLDOWN_PREFIX + type;
            data.custom_data_float[key] = Time.time + cooldown;
        }

        // 范围参数（暂为常量，后续可挪进 ActiveSkillDef）
        private const float AOE_RADIUS = 3f;      // 烈焰风暴 / 时间停止
        private const float ICE_RADIUS = 2.5f;    // 寒冰领域
        private const float HEAL_RADIUS = 4f;     // 圣光降临

        /// <summary>状态时长兜底：定义里没填 Duration 时用给定值</summary>
        private static float Dur(ActiveSkillDef def, float fallback)
        {
            return (def != null && def.Duration > 0f) ? def.Duration : fallback;
        }

        /// <summary>执行技能效果（接现有 getHit + DSStatusManager + DSAoEDamageManager）</summary>
        private static void ExecuteEffect(Actor caster, ActiveSkillType type, Actor target, ActiveSkillDef def)
        {
            switch (type)
            {
                // ---- 攻击类 ----
                case ActiveSkillType.FireStorm:
                    // 烈焰风暴：以施法者为中心 3 格范围伤害 + 灼烧
                    Code.Combat.DSAoEDamageManager.ApplyAreaDamageAtCaster(
                        caster, AOE_RADIUS, GetCasterAttack(caster) * def.Power);
                    Code.Combat.DSAoEDamageManager.ApplyAreaStatus(
                        caster, caster.current_position, AOE_RADIUS, "burning", 5f);
                    break;

                case ActiveSkillType.IceDomain:
                    // 寒冰领域：以施法者为中心 2.5 格范围冰冻
                    Code.Combat.DSAoEDamageManager.ApplyAreaStatus(
                        caster, caster.current_position, ICE_RADIUS, "frozen", Dur(def, 3f));
                    break;

                case ActiveSkillType.ThunderWrath:
                    // 雷神之怒：单体高伤 + 眩晕
                    if (target != null)
                    {
                        target.getHit(GetCasterAttack(caster) * def.Power, false, AttackType.Other, caster, false, false, true);
                        DSStatusManager.SafeAddStatusEffect(target, "stunned", 2f);
                    }
                    break;

                case ActiveSkillType.DeathSentence:
                    // 死亡宣判：目标血越少伤害越高（满血 5x → 濒死 15x，def.Power=5 为基数）
                    if (target != null)
                    {
                        float hpRatio = Mathf.Clamp01(target.getHealthRatio());
                        float multiplier = def.Power * (1f + (1f - hpRatio) * 2f);
                        target.getHit(GetCasterAttack(caster) * multiplier, false, AttackType.Other, caster, false, false, true);
                    }
                    break;

                // ---- 辅助类 ----
                case ActiveSkillType.HolyLight:
                    // 圣光降临：以施法者为中心 4 格群体回血（50% 施法者最大生命）+ 自身护盾
                    Code.Combat.DSAoEDamageManager.ApplyAreaHeal(
                        caster, caster.current_position, HEAL_RADIUS, caster.getMaxHealth() * 0.5f);
                    DSStatusManager.SafeAddStatusEffect(caster, "shield", Dur(def, 10f));
                    break;

                case ActiveSkillType.TimeStop:
                    // 时间停止：以施法者为中心 3 格定身
                    Code.Combat.DSAoEDamageManager.ApplyAreaStatus(
                        caster, caster.current_position, AOE_RADIUS, "stunned", Dur(def, 5f));
                    break;

                // ---- 自身增益类 ----
                case ActiveSkillType.BloodBerserk:
                    // 嗜血狂暴：攻击加成（属性系统后续接）+ 原版 rage 状态
                    SaveBuffTimestamp(caster, type, def.Duration);
                    DSStatusManager.SafeAddStatusEffect(caster, "rage", Dur(def, 10f));
                    break;

                case ActiveSkillType.ShadowClone:
                    // 影分身：闪避加成（属性系统后续接）+ 原版 dodge 状态
                    SaveBuffTimestamp(caster, type, def.Duration);
                    DSStatusManager.SafeAddStatusEffect(caster, "dodge", Dur(def, 10f));
                    break;
            }
        }

        /// <summary>获取施法者攻击力：优先原版 stats.attack，取不到再按境界估算</summary>
        private static float GetCasterAttack(Actor caster)
        {
            if (caster == null) return 100f;

            try
            {
                float atk = caster.stats.get("attack");
                if (atk > 0f) return atk;
            }
            catch { }

            int tier = CultivationData.GetRealmTier(caster);
            return 100f * Mathf.Pow(2f, tier - 1);
        }

        /// <summary>存自身增益 buff 时间戳</summary>
        private static void SaveBuffTimestamp(Actor caster, ActiveSkillType type, float duration)
        {
            var data = ActorDataAccessor.GetData(caster);
            if (data != null && data.custom_data_float != null)
            {
                data.custom_data_float[KEY_BUFF_PREFIX + type] = Time.time + duration;
            }
        }
    }
}
