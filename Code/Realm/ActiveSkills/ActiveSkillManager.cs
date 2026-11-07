// ============================================================
// 主动技能管理器（v0.39.10）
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

            // 检查能量
            float energy = CultivationData.GetGeneEnergy(caster);
            if (energy < def.EnergyCost) return false;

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

            // 扣能量
            float energy = CultivationData.GetGeneEnergy(caster);
            CultivationData.SetGeneEnergy(caster, energy - def.EnergyCost);

            // 设冷却
            SetCooldown(caster, type, def.Cooldown);

            // 执行效果
            ExecuteEffect(caster, type, target, def);

            DSDebug.Log($"[ActiveSkill] {caster.getName()} 释放了 {def.NameZh}");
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

        /// <summary>执行技能效果</summary>
        private static void ExecuteEffect(Actor caster, ActiveSkillType type, Actor target, ActiveSkillDef def)
        {
            switch (type)
            {
                // ---- 攻击类 ----
                case ActiveSkillType.FireStorm:
                    ExecuteFireStorm(caster, target, def);
                    break;
                case ActiveSkillType.IceDomain:
                    ExecuteIceDomain(caster, target, def);
                    break;
                case ActiveSkillType.ThunderWrath:
                    ExecuteThunderWrath(caster, target, def);
                    break;
                case ActiveSkillType.DeathSentence:
                    ExecuteDeathSentence(caster, target, def);
                    break;

                // ---- 辅助类 ----
                case ActiveSkillType.HolyLight:
                    ExecuteHolyLight(caster, target, def);
                    break;
                case ActiveSkillType.TimeStop:
                    ExecuteTimeStop(caster, target, def);
                    break;

                // ---- 自身增益类 ----
                case ActiveSkillType.BloodBerserk:
                    ExecuteBloodBerserk(caster, def);
                    break;
                case ActiveSkillType.ShadowClone:
                    ExecuteShadowClone(caster, def);
                    break;
            }
        }

        // ============================================================
        // 各技能效果实现
        // ============================================================

        /// <summary>烈焰风暴：范围灼烧+溅射伤害</summary>
        private static void ExecuteFireStorm(Actor caster, Actor target, ActiveSkillDef def)
        {
            if (target == null) return;
            float damage = caster.getAttack() * def.Power;
            target.addHealth(-damage);
            target.addStatus("burning", 5f);   // 灼烧5秒

            // 溅射：找附近敌人
            var nearby = FindNearbyEnemies(caster, target.tile, 3f, 4);
            foreach (var enemy in nearby)
            {
                enemy.addHealth(-damage * 0.5f);
                enemy.addStatus("burning", 3f);
            }
        }

        /// <summary>寒冰领域：群体减速+定身3秒</summary>
        private static void ExecuteIceDomain(Actor caster, Actor target, ActiveSkillDef def)
        {
            if (target == null) return;
            target.addStatus("frozen", 3f);    // 冰冻3秒

            var nearby = FindNearbyEnemies(caster, target.tile, 3f, 4);
            foreach (var enemy in nearby)
            {
                enemy.addStatus("frozen", 2f);
            }
        }

        /// <summary>雷神之怒：单体高伤+眩晕2秒</summary>
        private static void ExecuteThunderWrath(Actor caster, Actor target, ActiveSkillDef def)
        {
            if (target == null) return;
            float damage = caster.getAttack() * def.Power;
            target.addHealth(-damage);
            target.addStatus("stunned", 2f);   // 眩晕2秒
        }

        /// <summary>死亡宣判：低血量斩杀</summary>
        private static void ExecuteDeathSentence(Actor caster, Actor target, ActiveSkillDef def)
        {
            if (target == null) return;
            float hpPercent = target.getHealth() / target.getMaxHealth();
            if (hpPercent < 0.3f)
            {
                // 直接斩杀
                target.addHealth(-target.getHealth());
            }
            else
            {
                // 高血量造成1.5倍伤害
                float damage = caster.getAttack() * 1.5f;
                target.addHealth(-damage);
            }
        }

        /// <summary>圣光降临：群体回血+护盾</summary>
        private static void ExecuteHolyLight(Actor caster, Actor target, ActiveSkillDef def)
        {
            // 回血：自身+附近友军
            float healAmount = caster.getMaxHealth() * def.Power;
            caster.addHealth(healAmount);

            var nearbyAllies = FindNearbyAllies(caster, caster.tile, 4f, 4);
            foreach (var ally in nearbyAllies)
            {
                ally.addHealth(healAmount * 0.5f);
            }
        }

        /// <summary>时间停止：单体定身5秒</summary>
        private static void ExecuteTimeStop(Actor caster, Actor target, ActiveSkillDef def)
        {
            if (target == null) return;
            target.addStatus("stunned", def.Duration);   // 定身5秒
        }

        /// <summary>嗜血狂暴：自身攻击翻倍10秒</summary>
        private static void ExecuteBloodBerserk(Actor caster, ActiveSkillDef def)
        {
            // TODO: 实现攻击临时翻倍 buff
            // 暂用 addBuff 方式，后面接 buff 系统
            var data = ActorDataAccessor.GetData(caster);
            if (data != null && data.custom_data_float != null)
            {
                data.custom_data_float[KEY_BUFF_PREFIX + ActiveSkillType.BloodBerserk] = Time.time + def.Duration;
            }
        }

        /// <summary>影分身：自身闪避翻倍10秒</summary>
        private static void ExecuteShadowClone(Actor caster, ActiveSkillDef def)
        {
            var data = ActorDataAccessor.GetData(caster);
            if (data != null && data.custom_data_float != null)
            {
                data.custom_data_float[KEY_BUFF_PREFIX + ActiveSkillType.ShadowClone] = Time.time + def.Duration;
            }
        }

        // ============================================================
        // 辅助方法
        // ============================================================

        /// <summary>找附近敌人</summary>
        private static List<Actor> FindNearbyEnemies(Actor caster, Tile tile, float radius, int maxCount)
        {
            var result = new List<Actor>();
            if (World.world == null || World.world.units == null) return result;

            foreach (var u in World.world.units)
            {
                if (u == null || !u.isAlive() || u == caster) continue;
                if (u.kingdom == caster.kingdom) continue;   // 友军跳过

                float dist = Vector2.Distance(tile.position, u.tile.position);
                if (dist <= radius)
                {
                    result.Add(u);
                    if (result.Count >= maxCount) break;
                }
            }
            return result;
        }

        /// <summary>找附近友军</summary>
        private static List<Actor> FindNearbyAllies(Actor caster, Tile tile, float radius, int maxCount)
        {
            var result = new List<Actor>();
            if (World.world == null || World.world.units == null) return result;

            foreach (var u in World.world.units)
            {
                if (u == null || !u.isAlive() || u == caster) continue;
                if (u.kingdom != caster.kingdom) continue;   // 敌军跳过

                float dist = Vector2.Distance(tile.position, u.tile.position);
                if (dist <= radius)
                {
                    result.Add(u);
                    if (result.Count >= maxCount) break;
                }
            }
            return result;
        }
    }
}
