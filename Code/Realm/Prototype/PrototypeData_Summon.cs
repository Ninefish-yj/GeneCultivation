// ============================================================
// 超能数据 · 召唤系（v0.18.99 大众认知补齐）
// 大类：召唤系（大众认知核心体系之一）
// 小类：兽灵/元素/亡灵/幻影/虫潮/巨兽/圣灵/龙裔/百鬼
// 机制 = Summon 标签（攻击概率召唤灵兽助战，短暂作战后消散）
//       + 副标签（吸血/溅射/灵魂/闪避/毒蚀/击退/治疗/斩杀/恐惧）。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Summon
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            new PrototypeDef("sum_beast", "兽灵召唤", "召唤灵兽助战，攻击吸血", "召唤系", "兽灵",
                PrototypeTag.Summon, PrototypeTag.Lifesteal, 4, 4),
            new PrototypeDef("sum_element", "元素召唤", "召唤元素精怪，制造幻象闪避", "召唤系", "元素",
                PrototypeTag.Summon, PrototypeTag.Illusion, 6, 5),
            new PrototypeDef("sum_undead", "亡灵召唤", "召唤亡灵，攻击吸血回复生命", "召唤系", "亡灵",
                PrototypeTag.Summon, PrototypeTag.Lifesteal, 6, 6),
            new PrototypeDef("sum_phantom", "幻影召唤", "召唤幻影，受击幻象闪避", "召唤系", "幻影",
                PrototypeTag.Summon, PrototypeTag.Illusion, 4, 5),
            new PrototypeDef("sum_swarm", "虫潮召唤", "召唤虫群，毒蚀目标", "召唤系", "亡灵",
                PrototypeTag.Summon, PrototypeTag.Poison, 2, 3),
            new PrototypeDef("sum_giant", "巨兽召唤", "召唤巨兽，震退目标", "召唤系", "兽灵",
                PrototypeTag.Summon, PrototypeTag.Knockback, 2, 6),
            new PrototypeDef("sum_holy", "圣灵召唤", "召唤圣灵，攻击概率回复生命", "召唤系", "圣灵",
                PrototypeTag.Summon, PrototypeTag.Heal, 5, 7),
            new PrototypeDef("sum_dragon", "龙裔召唤", "召唤龙裔，攻击吸血回复生命", "召唤系", "圣灵",
                PrototypeTag.Summon, PrototypeTag.Lifesteal, 0, 9),
            new PrototypeDef("sum_ghost_night", "百鬼夜行", "百鬼夜行，召唤幻象迷惑", "召唤系", "恶魔",
                PrototypeTag.Summon, PrototypeTag.Illusion, 6, 8),
            new PrototypeDef("sm_spirit_fire", "火元素", "召唤火元素助战", "召唤系", "元素",
                PrototypeTag.Summon, PrototypeTag.Burn, 0, 3),
            new PrototypeDef("sm_spirit_ice", "冰元素", "召唤冰元素助战，攻击汲取生命", "召唤系", "元素",
                PrototypeTag.Summon, PrototypeTag.Drain, 0, 3),
            new PrototypeDef("sm_spirit_earth", "石魔像", "召唤石魔像护卫，攻击吸血回复生命", "召唤系", "元素",
                PrototypeTag.Summon, PrototypeTag.Lifesteal, 0, 4),
            new PrototypeDef("sm_spirit_water", "水元素", "召唤水元素助战，攻击概率回复生命", "召唤系", "元素",
                PrototypeTag.Summon, PrototypeTag.Heal, 0, 3),
            new PrototypeDef("sm_demon_01", "恶魔召唤", "召唤恶魔，附带诅咒", "召唤系", "恶魔",
                PrototypeTag.Summon, PrototypeTag.Curse, 0, 6),
            new PrototypeDef("sm_demon_02", "魔仆", "召唤魔仆，汲取生命", "召唤系", "恶魔",
                PrototypeTag.Summon, PrototypeTag.Drain, 0, 5),
            new PrototypeDef("sm_light_01", "光天使", "召唤光天使助战", "召唤系", "圣灵",
                PrototypeTag.Summon, PrototypeTag.Light, 0, 7),
            new PrototypeDef("sm_shadow_01", "影魔", "召唤影魔潜伏", "召唤系", "恶魔",
                PrototypeTag.Summon, PrototypeTag.Shadow, 0, 6),
        };
    }
}
