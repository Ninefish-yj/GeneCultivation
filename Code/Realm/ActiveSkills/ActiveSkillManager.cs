// ============================================================
// 主动技能管理器（v0.39.13）
// 单一职责：技能冷却计时、能量消耗检查、释放技能效果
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

        /// <summary>检查技能是否可用（冷却好了 + 能量够）</summary>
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

            // 检查能量（暂用境界等级代替，后面接真实能量系统）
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

            // 执行效果（暂留框架，后面接真实伤害/状态 API）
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

        /// <summary>执行技能效果（框架版：暂只存 buff 时间戳，后面接真实效果）</summary>
        private static void ExecuteEffect(Actor caster, ActiveSkillType type, Actor target, ActiveSkillDef def)
        {
            // 自身增益类：存 buff 时间戳
            if (type == ActiveSkillType.BloodBerserk || type == ActiveSkillType.ShadowClone)
            {
                var data = ActorDataAccessor.GetData(caster);
                if (data != null && data.custom_data_float != null)
                {
                    data.custom_data_float[KEY_BUFF_PREFIX + type] = Time.time + def.Duration;
                }
            }
            // 攻击/辅助类：暂留空，后面接真实伤害/状态 API
        }
    }
}
