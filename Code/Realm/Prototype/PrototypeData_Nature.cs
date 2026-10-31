// ============================================================
// 超能数据 · 自然系（v0.18.0）
// 大类：自然系 | 小类：植物/动物/气象/毒/治愈/野兽/藤蔓
// 描述 = 真实机制（由主/副标签组合表达），不含虚假效果。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Nature
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 植物 ----
            new PrototypeDef("na_plant_01", "草木之心", "草木之心，攻击概率治愈友军，缠绕束缚敌人", "自然系", "植物",
                PrototypeTag.HealAlly, PrototypeTag.Entangle, 2, 1),
            new PrototypeDef("na_plant_02", "荆棘", "荆棘丛生，攻击缠绕束缚，吸血回复生命", "自然系", "植物",
                PrototypeTag.Entangle, PrototypeTag.Lifesteal, 2, 5),
            new PrototypeDef("na_plant_03", "花愈", "花愈飘香，攻击概率治愈友军，毒蚀目标", "自然系", "植物",
                PrototypeTag.HealAlly, PrototypeTag.Poison, 2, 9),
            // ---- 动物 ----
            new PrototypeDef("na_beast_01", "野性", "野性迸发，攻击吸血回复生命，多重连击爆发", "自然系", "野兽",
                PrototypeTag.Lifesteal, PrototypeTag.MultiShot, 1, 1),
            new PrototypeDef("na_beast_02", "群狼", "群狼围猎，多重连击爆发，攻击吸血回复生命", "自然系", "野兽",
                PrototypeTag.MultiShot, PrototypeTag.Lifesteal, 1, 5),
            new PrototypeDef("na_beast_03", "扑杀", "扑杀突袭，多重连击爆发，毒蚀目标", "自然系", "野兽",
                PrototypeTag.MultiShot, PrototypeTag.Poison, 0, 9),
            // ---- 气象 ----
            new PrototypeDef("na_weather_01", "呼风唤雨", "呼风唤雨，风刃击退目标，雷击麻痹", "自然系", "气象",
                PrototypeTag.Wind, PrototypeTag.Thunder, 4, 1),
            new PrototypeDef("na_weather_02", "雷暴", "雷暴交加，雷击麻痹，风刃击退目标", "自然系", "气象",
                PrototypeTag.Thunder, PrototypeTag.Wind, 4, 5),
            new PrototypeDef("na_weather_03", "沙暴", "沙暴席卷，风刃击退目标，减速目标", "自然系", "气象",
                PrototypeTag.Wind, PrototypeTag.Slow, 4, 9),
            // ---- 毒 ----
            new PrototypeDef("na_poison_01", "蚀骨", "攻击附加中毒持续伤害，诅咒加深", "自然系", "毒",
                PrototypeTag.Poison, PrototypeTag.Curse, 5, 1),
            new PrototypeDef("na_poison_02", "毒躯", "受击反击震慑攻击者，攻击中毒", "自然系", "毒",
                PrototypeTag.Sound, PrototypeTag.Poison, 5, 5),
            new PrototypeDef("na_poison_03", "毒瘴", "释放剧毒瘴气，持续侵蚀并减速", "自然系", "毒",
                PrototypeTag.Poison, PrototypeTag.Slow, 5, 9),
            // ---- 治愈 ----
            new PrototypeDef("na_heal_01", "复苏", "攻击概率回复生命，攻击强化自身", "生命系", "治愈",
                PrototypeTag.Heal, PrototypeTag.Buff, 2, 3),
            new PrototypeDef("na_heal_02", "圣歌", "攻击概率回复生命，受击震慑攻击者", "生命系", "治愈",
                PrototypeTag.Heal, PrototypeTag.Sound, 2, 7),
            new PrototypeDef("na_heal_03", "回春术", "回春术，受击再生自愈，受击概率清除负面状态", "生命系", "治愈",
                PrototypeTag.Regeneration, PrototypeTag.Cleanse, 2, 9),
            // ---- 野兽 ----
            new PrototypeDef("na_wild_01", "兽血", "攻击吸血，暴击高伤", "自然系", "野兽",
                PrototypeTag.Lifesteal, PrototypeTag.Crit, 0, 1),
            new PrototypeDef("na_wild_02", "熊力", "熊力扑击，多重连击爆发，缠绕束缚", "自然系", "野兽",
                PrototypeTag.MultiShot, PrototypeTag.Entangle, 0, 5),
            new PrototypeDef("na_wild_03", "豹速", "豹速疾风，多重连击爆发，风刃击退目标", "自然系", "野兽",
                PrototypeTag.MultiShot, PrototypeTag.Wind, 1, 9),
            // ---- 藤蔓 ----
            new PrototypeDef("na_vine_01", "缚藤", "缚藤缠绕，攻击缠绕束缚，风刃击退目标", "自然系", "植物",
                PrototypeTag.Entangle, PrototypeTag.Wind, 2, 1),
            new PrototypeDef("na_vine_02", "绞藤", "绞藤层层缠缚，缠绕束缚，多重连击爆发", "自然系", "植物",
                PrototypeTag.Entangle, PrototypeTag.MultiShot, 2, 5),
            new PrototypeDef("na_vine_03", "藤墙", "藤墙护持，攻击概率治愈友军，风刃击退目标", "自然系", "植物",
                PrototypeTag.HealAlly, PrototypeTag.Wind, 2, 9),
            new PrototypeDef("na_plant_04", "灵植术", "催生灵植，攻击缠绕束缚，概率治愈友军", "自然系", "植物",
                PrototypeTag.Entangle, PrototypeTag.HealAlly, 0, 4),
            new PrototypeDef("na_wild_04", "兽性觉醒", "兽性觉醒，攻击吸血回复生命，毒蚀目标", "自然系", "野兽",
                PrototypeTag.Lifesteal, PrototypeTag.Poison, 0, 5),
            new PrototypeDef("na_plant_05", "荆棘缠绕", "荆棘缠绕，束缚反伤", "自然系", "植物",
                PrototypeTag.Entangle, PrototypeTag.Thorns, 0, 3),
            new PrototypeDef("na_plant_06", "花粉迷瘴", "花粉迷瘴，缠绕束缚，毒蚀目标", "自然系", "植物",
                PrototypeTag.Entangle, PrototypeTag.Poison, 0, 5),
            new PrototypeDef("na_plant_07", "光合作用", "光合作用，攻击概率治愈友军，吸血回复生命", "自然系", "植物",
                PrototypeTag.HealAlly, PrototypeTag.Lifesteal, 0, 2),
        };
    }
}
