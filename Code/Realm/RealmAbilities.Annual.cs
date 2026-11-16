// ============================================================
// 文件: RealmAbilities.Annual.cs
// 职责: RealmAbilities 的 年度维护与状态效果（v0.48.0 机械拆分）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using Code.Combat;

namespace Code.Realm
{
    public static partial class RealmAbilities
    {
        /// <summary>根据ID获取技能</summary>
        public static RealmAbility GetAbilityById(string abilityId)
        {
            if (_abilitiesById.TryGetValue(abilityId, out RealmAbility ability))
                return ability;
            return null;
        }

        /// <summary>获取所有技能（v0.47.0：返回内部只读视图，不再每次 new Dictionary 复制——
        /// 年度结算里每单位调用一次，1000 单位就是 1000 个字典分配）</summary>
        public static IReadOnlyDictionary<string, RealmAbility> GetAllAbilities()
        {
            return _abilitiesById;
        }

        /// <summary>冷却清理（定期调用，清理过期的冷却记录）</summary>
        public static void OnAnnualTick()
        {
            // 清理过期的冷却记录（超过最大冷却时间+60秒的）
            float currentTime = Time.time;
            var toRemove = new List<long>();
            foreach (var kvp in _cooldowns)
            {
                bool allExpired = true;
                foreach (var cd in kvp.Value)
                {
                    RealmAbility ability = GetAbilityById(cd.Key);
                    // 冷却时间现在按秒计算，超过冷却时间+60秒的记录可以清理
                    if (ability != null && currentTime - cd.Value < ability.Cooldown + 60f)
                    {
                        allExpired = false;
                        break;
                    }
                }
                if (allExpired) toRemove.Add(kvp.Key);
            }
            foreach (long id in toRemove)
                _cooldowns.Remove(id);

            // 清理死亡单位的怒气值
            var rageToRemove = new List<long>();
            foreach (var kvp in _rageValues)
            {
                try
                {
                    Actor actor = World.world.units.get(kvp.Key);
                    if (actor == null || !actor.isAlive())
                    {
                        rageToRemove.Add(kvp.Key);
                    }
                }
                catch { rageToRemove.Add(kvp.Key); }
            }
            foreach (long id in rageToRemove)
                _rageValues.Remove(id);
        }

        /// <summary>
        /// 技能释放后，添加对应的状态效果到状态栏（有持续时间）
        /// 状态效果显示在单位窗口的状态栏（buff/debuff区域）
        /// 持续时间结束后状态效果自动消失
        /// </summary>
        public static void AddAbilityStatusEffect(Actor actor, string abilityId)
        {
            if (actor == null || !actor.isAlive()) return;

            try
            {
                var ability = GetAbilityById(abilityId);
                if (ability == null) return;

                // 状态效果持续时间 = 技能持续时间（暂时用冷却时间×10，即冷却1年=持续10秒）
                // 不同类型技能有不同的默认持续时间
                float duration = ability.Type switch
                {
                    AbilityType.Buff => 30f,      // 增益：30秒（0.5年）
                    AbilityType.Debuff => 20f,    // 减益：20秒
                    AbilityType.Heal => 10f,      // 治疗：10秒
                    AbilityType.Damage => 5f,     // 伤害：5秒（瞬间伤害后的短暂效果）
                    AbilityType.Utility => 15f,   // 功能：15秒
                    AbilityType.Ultimate => 60f,  // 终极：60秒（1年）
                    _ => 10f
                };

                // 技能ID即状态ID：DSStatusAsset.Init() 已把每个境界技能注册为真状态资产（v0.21.34 直连修复），
                // 因此 addStatusEffect(abilityId) 不再静默失败——技能 Buff 加成（GetDamageBonus 等）生效
                Code.Core.DSStatusManager.SafeAddStatusEffect(actor, abilityId, duration, true);

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 释放技能【{ability.Name}】，状态效果已添加到状态栏（持续{duration}秒）");
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"添加技能状态效果失败: {e.Message}");
            }
        }
    }
}
