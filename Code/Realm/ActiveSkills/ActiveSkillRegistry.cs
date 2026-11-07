// ============================================================
// 主动技能系统（v0.39.10）
// 玩家选中单位后，旁边弹出技能按钮栏，点击释放大招
// 技能 = 标签组合的大招版，比被动触发效果更强，有冷却和能量消耗
// ============================================================

using System;
using System.Collections.Generic;
using Code.Realm.Prototype;
using UnityEngine;

namespace Code.Realm.ActiveSkills
{
    /// <summary>主动技能类型枚举</summary>
    public enum ActiveSkillType
    {
        // 攻击类
        FireStorm,       // 烈焰风暴：范围灼烧+溅射
        IceDomain,       // 寒冰领域：群体减速+定身
        ThunderWrath,    // 雷神之怒：单体高伤+眩晕
        DeathSentence,   // 死亡宣判：低血量斩杀
        // 辅助类
        HolyLight,       // 圣光降临：群体回血+护盾
        TimeStop,        // 时间停止：单体定身5秒
        // 自身增益类
        BloodBerserk,    // 嗜血狂暴：自身攻击翻倍10秒
        ShadowClone,     // 影分身：自身闪避翻倍10秒
    }

    /// <summary>主动技能定义（数据驱动）</summary>
    public sealed class ActiveSkillDef
    {
        public ActiveSkillType Type;         // 技能类型
        public string NameZh;                 // 中文名
        public string DescZh;                  // 效果描述
        public PrototypeTag[] RequiredTags;   // 解锁需要的标签组合
        public float Cooldown;                 // 冷却时间（秒）
        public float EnergyCost;               // 能量消耗
        public float Power;                    // 强度参数（伤害倍率/回血比例等）
        public float Duration;                 // 持续时间（自身增益类用）

        public ActiveSkillDef(ActiveSkillType type, string nameZh, string descZh,
            PrototypeTag[] requiredTags, float cooldown, float energyCost, float power, float duration = 0f)
        {
            Type = type; NameZh = nameZh; DescZh = descZh;
            RequiredTags = requiredTags;
            Cooldown = cooldown; EnergyCost = energyCost;
            Power = power; Duration = duration;
        }
    }

    /// <summary>主动技能注册表（单一职责：提供技能静态数据）</summary>
    public static class ActiveSkillRegistry
    {
        private static readonly Dictionary<ActiveSkillType, ActiveSkillDef> _defs =
            new Dictionary<ActiveSkillType, ActiveSkillDef>();

        static ActiveSkillRegistry()
        {
            // ---- 攻击类 ----
            Add(new ActiveSkillDef(
                ActiveSkillType.FireStorm,
                "烈焰风暴",
                "召唤烈焰风暴，对目标区域造成范围灼烧+溅射伤害",
                new[] { PrototypeTag.Burn, PrototypeTag.Chain },
                30f,   // 冷却30秒
                50f,   // 能量消耗50
                2.0f   // 伤害倍率：2倍
            ));

            Add(new ActiveSkillDef(
                ActiveSkillType.IceDomain,
                "寒冰领域",
                "展开寒冰领域，群体减速+定身3秒",
                new[] { PrototypeTag.Frost, PrototypeTag.Slow },
                45f,   // 冷却45秒
                60f,   // 能量消耗60
                1.5f   // 强度：减速/定身强度
            ));

            Add(new ActiveSkillDef(
                ActiveSkillType.ThunderWrath,
                "雷神之怒",
                "召唤雷霆轰击单体目标，高伤害+眩晕2秒",
                new[] { PrototypeTag.Thunder, PrototypeTag.Stun },
                20f,   // 冷却20秒
                40f,   // 能量消耗40
                3.0f   // 伤害倍率：3倍
            ));

            Add(new ActiveSkillDef(
                ActiveSkillType.DeathSentence,
                "死亡宣判",
                "对低血量目标（<30%）直接斩杀，高血量造成1.5倍伤害",
                new[] { PrototypeTag.Death, PrototypeTag.Execute },
                120f,  // 冷却120秒
                100f,  // 能量消耗100
                5.0f   // 斩杀线：30%血量
            ));

            // ---- 辅助类 ----
            Add(new ActiveSkillDef(
                ActiveSkillType.HolyLight,
                "圣光降临",
                "召唤圣光，群体回血+护盾5秒",
                new[] { PrototypeTag.Heal, PrototypeTag.Blessing },
                60f,   // 冷却60秒
                80f,   // 能量消耗80
                0.5f   // 回血比例：最大生命50%
            ));

            Add(new ActiveSkillDef(
                ActiveSkillType.TimeStop,
                "时间停止",
                "扭曲时间，定身单体目标5秒",
                new[] { PrototypeTag.TimeSlow, PrototypeTag.Petrify },
                90f,   // 冷却90秒
                90f,   // 能量消耗90
                5.0f   // 定身时长：5秒
            ));

            // ---- 自身增益类 ----
            Add(new ActiveSkillDef(
                ActiveSkillType.BloodBerserk,
                "嗜血狂暴",
                "进入狂暴状态，攻击翻倍10秒",
                new[] { PrototypeTag.Blood, PrototypeTag.Berserk },
                60f,   // 冷却60秒
                70f,   // 能量消耗70
                2.0f,  // 攻击倍率：2倍
                10f    // 持续10秒
            ));

            Add(new ActiveSkillDef(
                ActiveSkillType.ShadowClone,
                "影分身",
                "制造影分身，闪避翻倍10秒",
                new[] { PrototypeTag.Illusion, PrototypeTag.Dodge },
                45f,   // 冷却45秒
                50f,   // 能量消耗50
                2.0f,  // 闪避倍率：2倍
                10f    // 持续10秒
            ));
        }

        private static void Add(ActiveSkillDef def)
        {
            _defs[def.Type] = def;
        }

        /// <summary>获取技能定义</summary>
        public static ActiveSkillDef Get(ActiveSkillType type)
        {
            ActiveSkillDef def;
            return _defs.TryGetValue(type, out def) ? def : null;
        }

        /// <summary>获取所有已解锁的主动技能（根据单位已掌握的标签）</summary>
        public static List<ActiveSkillType> GetUnlockedSkills(Actor actor)
        {
            var result = new List<ActiveSkillType>();
            if (actor == null) return result;

            // 获取单位已掌握的标签
            var ownedTags = GetOwnedTags(actor);

            foreach (var kv in _defs)
            {
                bool allOwned = true;
                foreach (var tag in kv.Value.RequiredTags)
                {
                    if (!ownedTags.Contains(tag)) { allOwned = false; break; }
                }
                if (allOwned) result.Add(kv.Key);
            }

            return result;
        }

        /// <summary>获取单位已掌握的标签列表（从觉醒的超能里提取 MainTag + SubTag）</summary>
        private static HashSet<PrototypeTag> GetOwnedTags(Actor actor)
        {
            var result = new HashSet<PrototypeTag>();
            try
            {
                var proto = PrototypeRegistry.GetForActor(actor);
                if (proto != null)
                {
                    result.Add(proto.MainTag);
                    result.Add(proto.SubTag);
                }
            }
            catch { }
            return result;
        }
    }
}
