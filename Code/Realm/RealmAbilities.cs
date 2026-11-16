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

            // v0.48.2：技能定义外置到 GameResources/Data/realm_abilities.tsv，
            // 文件缺失或格式错误时自动回退到内置默认表（行为与原硬编码一致）。
            bool fromFile;
            RealmAbilityDef[] defs = RealmAbilityTable.LoadOrFallback(Code.UI.GeneIconCache.GetModRoot(), out fromFile);
            foreach (RealmAbilityDef d in defs)
            {
                RegisterAbility(new RealmAbility
                {
                    RequiredTier = d.RequiredTier,
                    Id = d.Id,
                    Name = string.IsNullOrEmpty(d.NameKey) ? d.NameZh : UILocalization.Get(d.NameKey),
                    NameEn = d.NameEn,
                    Description = string.IsNullOrEmpty(d.DescKey) ? d.DescZh : UILocalization.Get(d.DescKey),
                    DescriptionEn = d.DescEn,
                    Cooldown = d.Cooldown,
                    EnergyCost = d.EnergyCost,
                    Type = d.Type
                });
            }
            DSDebug.Verbose("境界专属技能初始化完成，共" + _abilitiesById.Count + "个技能" + (fromFile ? "（数据表）" : "（内置）"));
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
