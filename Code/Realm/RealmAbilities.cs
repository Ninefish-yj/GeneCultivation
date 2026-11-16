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
    /// <summary>境界技能定义</summary>
    public class RealmAbility
    {
        public int RequiredTier;      // 需要的境界
        public string Id;              // 技能ID
        public string Name;            // 技能名称（中文）
        public string NameEn;          // 技能名称（英文）
        public string Description;     // 技能描述（中文）
        public string DescriptionEn;   // 技能描述（英文）
        public float Cooldown;         // 冷却时间（年）
        public float EnergyCost;       // 超能能量消耗
        public AbilityType Type;       // 技能类型

        /// <summary>获取当前语言的技能名称</summary>
        public string GetName() { return UILocalization.CurrentLanguage == "en" ? NameEn : Name; }
    }

    public enum AbilityType
    {
        Damage,      // 范围伤害
        Heal,        // 治疗
        Buff,        // 增益
        Debuff,      // 减益
        Utility,     // 功能型
        Ultimate     // 终极技能
    }

    public static partial class RealmAbilities
    {
        private static readonly Dictionary<int, List<RealmAbility>> _abilitiesByTier = new Dictionary<int, List<RealmAbility>>();
        private static readonly Dictionary<string, RealmAbility> _abilitiesById = new Dictionary<string, RealmAbility>();
        private static bool _initialized = false;

        // 技能冷却记录（actorId -> (abilityId -> lastUseTime)）
        // 冷却时间按秒计算（使用 World.world.getCurWorldTime()）
        internal static readonly Dictionary<long, Dictionary<string, float>> _cooldowns = new Dictionary<long, Dictionary<string, float>>();

        // 怒气值系统（终极技能需要积累怒气才能释放）
        // actorId -> 当前怒气值（0-100）
        internal static readonly Dictionary<long, float> _rageValues = new Dictionary<long, float>();
        private const float MAX_RAGE = 100f;
        private const float RAGE_PER_ATTACK = 5f;    // 普通攻击获得怒气
        private const float RAGE_PER_HIT = 3f;         // 被攻击获得怒气
        private const float RAGE_PER_KILL = 20f;       // 击杀获得怒气
        private const float RAGE_PER_SECOND = 1f;      // 每秒自动获得怒气

        /// <summary>初始化所有境界技能</summary>
        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            // 1阶 超能者 - 基础超能冲击
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 1,
                Id = "ds_ability_energy_bolt",
                Name = UILocalization.Get("ability_energy_bolt"),
                NameEn = "Energy Bolt",
                Description = UILocalization.Get("ability_energy_bolt_desc"),
                DescriptionEn = "Release a bolt of ability energy, dealing minor damage to enemies in front.",
                Cooldown = 2f,       // 冷却2秒（按秒计算）
                EnergyCost = 10f,    // 能量消耗降低
                Type = AbilityType.Damage
            });

            // 4阶 突变者 - 治愈之光
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 4,
                Id = "ds_ability_healing_light",
                Name = UILocalization.Get("ability_healing_light"),
                NameEn = "Healing Light",
                Description = UILocalization.Get("ability_healing_light_desc"),
                DescriptionEn = "Release healing energy, restoring health to self and nearby allies.",
                Cooldown = 5f,       // 冷却5秒
                EnergyCost = 30f,    // 能量消耗降低
                Type = AbilityType.Heal
            });

            // 9阶天灾级 - 龙卷风风暴
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 9,
                Id = "ds_ability_energy_storm",
                Name = UILocalization.Get("ability_energy_storm"),
                NameEn = "Energy Storm",
                Description = UILocalization.Get("ability_energy_storm_desc"),
                DescriptionEn = "Create an energy storm at a target location, dealing continuous damage to enemies in range.",
                Cooldown = 5f,       // 冷却5秒
                EnergyCost = 50f,    // 能量消耗降低
                Type = AbilityType.Damage
            });

            // 6阶 场域者 - 场域展开
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 6,
                Id = "ds_ability_domain_expand",
                Name = UILocalization.Get("ability_field_expand"),
                NameEn = "Domain Expand",
                Description = UILocalization.Get("ability_field_expand_desc"),
                DescriptionEn = "Expand a personal ability domain, greatly boosting all stats and suppressing enemies within.",
                Cooldown = 10f,      // 冷却10秒
                EnergyCost = 80f,    // 能量消耗降低
                Type = AbilityType.Ultimate
            });

            // 8阶 干涉者 - 规则压制
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 8,
                Id = "ds_ability_law_suppress",
                Name = UILocalization.Get("ability_rule_suppress"),
                NameEn = "Law Suppress",
                Description = UILocalization.Get("ability_rule_suppress_desc"),
                DescriptionEn = "Invoke law authority to suppress enemies in range, preventing them from using skills.",
                Cooldown = 10f,      // 冷却10秒
                EnergyCost = 100f,   // 能量消耗降低
                Type = AbilityType.Debuff
            });

            // 11阶 登神级 - 超神级降临（终极技能，需要满怒气）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 11,
                Id = "ds_ability_sanctuary",
                Name = UILocalization.Get("ability_superbody_descend"),
                NameEn = "Sanctuary",
                Description = UILocalization.Get("ability_superbody_descend_desc"),
                DescriptionEn = "Descend a sanctuary, making allies invulnerable and continuously healing while purifying enemies.",
                Cooldown = 25f,      // 冷却25秒
                EnergyCost = 300f,   // 能量消耗降低
                Type = AbilityType.Ultimate
            });

            // 13阶超神级 - 维度打击（终极技能，需要满怒气）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 13,
                Id = "ds_ability_dimensional_strike",
                Name = UILocalization.Get("ability_dimension_strike"),
                NameEn = "Dimensional Strike",
                Description = UILocalization.Get("ability_dimension_strike_desc"),
                DescriptionEn = "Deliver a devastating strike from dimensional space, dealing massive damage to all enemies on screen.",
                Cooldown = 30f,      // 冷却30秒
                EnergyCost = 400f,   // 能量消耗降低
                Type = AbilityType.Ultimate
            });

            // 12阶真神级 - 神罚（终极技能，需要满怒气）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 12,
                Id = "ds_ability_divine_punishment",
                Name = UILocalization.Get("ability_divine_punishment"),
                NameEn = "Divine Punishment",
                Description = UILocalization.Get("ability_divine_punishment_desc"),
                DescriptionEn = "Descend divine punishment, destroying everything in a target area; only True Gods may wield this power.",
                Cooldown = 45f,      // 冷却45秒
                EnergyCost = 500f,   // 能量消耗降低
                Type = AbilityType.Ultimate
            });

                // v0.26.127：主动造陆——创造类超能概念（11 阶起）
            RegisterAbility(new RealmAbility
            {
                RequiredTier = 11,
                Id = "ds_ability_reshape_land",
                Name = "辟壤·沧海成陆",
                NameEn = "Terraforming: Sea into Land",
                Description = "以超能重塑大地：把周围的海面、深坑与岩浆抬成可居陆地，范围随境界扩大（11 阶约 8 格，13 阶约 14 格）",
                DescriptionEn = "Reshape the land: raise sea, pits and lava around you into solid ground. Radius grows with tier (about 8 tiles at tier 11, 14 at tier 13).",
                Cooldown = 30f,
                EnergyCost = 300f,
                Type = AbilityType.Utility
            });
        DSDebug.Verbose("境界专属技能初始化完成，共" + _abilitiesById.Count + "个技能");
        }

        private static void RegisterAbility(RealmAbility ability)
        {
            if (!_abilitiesByTier.ContainsKey(ability.RequiredTier))
                _abilitiesByTier[ability.RequiredTier] = new List<RealmAbility>();

            _abilitiesByTier[ability.RequiredTier].Add(ability);
            _abilitiesById[ability.Id] = ability;
        }

    }
}
