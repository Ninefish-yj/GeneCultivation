// ============================================================
// 超能数据 · 血族系 / 神话系（v0.18.0）
// 大类：血族系（血/暗夜/獠牙/转化）| 神话系（龙/神/恶魔/天使/凤凰/麒麟）
// 描述 = 真实机制（由主/副标签组合表达），不含虚假效果。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Blood
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 血 ----
            new PrototypeDef("bl_blood_01", "血噬", "血噬，攻击吸血回复生命，攻击汲取生命", "血神系", "嗜血",
                PrototypeTag.Lifesteal, PrototypeTag.Drain, 5, 1),
            new PrototypeDef("bl_blood_02", "嗜血", "嗜血，攻击附加诅咒并吸血，攻击吸血回复生命", "血神系", "嗜血",
                PrototypeTag.Shadow, PrototypeTag.Lifesteal, 5, 2),
            new PrototypeDef("bl_blood_03", "血生", "血生，攻击血祭回生，攻击麻痹定身", "血神系", "血缚",
                PrototypeTag.Blood, PrototypeTag.Stun, 5, 3),
            // ---- 暗夜 ----
            new PrototypeDef("bl_night_01", "影舞", "影舞，攻击附加诅咒并吸血，受击概率完全免伤", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Dodge, 5, 4),
            new PrototypeDef("bl_night_02", "永夜", "永夜，攻击附加诅咒并吸血，攻击减速目标", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Slow, 5, 1),
            new PrototypeDef("bl_night_03", "惊魂", "惊魂，攻击附加诅咒并吸血，攻击震慑目标使其恐惧", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Fear, 5, 2),
            // ---- 獠牙 ----
            new PrototypeDef("bl_fang_01", "血咒", "攻击吸血强化，附加诅咒", "血神系", "血咒",
                PrototypeTag.Shadow, PrototypeTag.Curse, 0, 1),
            new PrototypeDef("bl_fang_02", "本能", "本能，受击护盾减伤，受击元素抗性减伤", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.ElementResist, 0, 1),
            new PrototypeDef("bl_fang_03", "狂暴", "狂暴，受击护盾减伤，攻击狂暴当次伤害提升", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Berserk, 0, 3),
            // ---- 转化 ----
            new PrototypeDef("bl_turn_01", "血祭", "血祭，攻击附加诅咒，攻击吸血回复生命", "血神系", "血咒",
                PrototypeTag.Curse, PrototypeTag.Lifesteal, 5, 5),
            new PrototypeDef("bl_turn_02", "觉醒", "潜能觉醒，受击护盾减伤，攻击概率造成双倍伤害", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Crit, 5, 2),
            new PrototypeDef("bl_turn_03", "血威", "血威，攻击附加诅咒并吸血，攻击麻痹定身", "血神系", "血缚",
                PrototypeTag.Shadow, PrototypeTag.Stun, 5, 6),
            new PrototypeDef("bl_blood_04", "鲜血沸腾", "鲜血沸腾，狂暴吸血", "血神系", "嗜血",
                PrototypeTag.Berserk, PrototypeTag.Lifesteal, 0, 4),
            new PrototypeDef("bl_blood_05", "血之诅咒", "血之诅咒，攻击附加诅咒，攻击血祭回生", "血神系", "血咒",
                PrototypeTag.Curse, PrototypeTag.Blood, 0, 5),
        };
    }

    public static class PrototypeData_Myth
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 龙 ----
            new PrototypeDef("my_dragon_01", "狱火", "狱火，攻击附加等离子灼烧，攻击吸血回复生命", "元素系", "火",
                PrototypeTag.Plasma, PrototypeTag.Lifesteal, 6, 1),
            new PrototypeDef("my_dragon_02", "震慑", "攻击恐惧眩晕目标，念力贯穿", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Telekinesis, 6, 1),
            new PrototypeDef("my_dragon_03", "钢躯", "护盾减伤强化，受击反击麻痹攻击者", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Magnetism, 6, 4),
            new PrototypeDef("en_body_06", "铁骨", "护盾减伤，受击反弹伤害", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Thorns, 6, 6),
            new PrototypeDef("en_body_08", "霸体", "受击自愈，护盾减伤", "强化系", "体魄",
                PrototypeTag.Regeneration, PrototypeTag.Shield, 6, 8),
            // ---- 神 ----
            new PrototypeDef("my_god_01", "天罚", "天罚，攻击概率造成双倍伤害，攻击概率回复生命", "光明系", "圣光",
                PrototypeTag.Crit, PrototypeTag.Heal, 3, 1),
            new PrototypeDef("my_god_02", "圣佑", "神恩护体，受击概率清除负面状态，受击元素抗性减伤", "光明系", "圣光",
                PrototypeTag.Cleanse, PrototypeTag.ElementResist, 3, 2),
            new PrototypeDef("my_god_03", "压迫", "压迫，攻击麻痹定身，攻击震慑目标使其恐惧", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Fear, 3, 2),
            // ---- 恶魔 ----
            new PrototypeDef("my_demon_01", "地狱火", "地狱烈焰，攻击附加诅咒，攻击毒蚀目标", "黑暗系", "腐蚀",
                PrototypeTag.Curse, PrototypeTag.Poison, 5, 1),
            new PrototypeDef("my_demon_02", "血契", "血契，攻击血祭回生，攻击附加诅咒", "血神系", "血缚",
                PrototypeTag.Blood, PrototypeTag.Curse, 5, 2),
            new PrototypeDef("my_demon_03", "深渊", "深渊凝视，诅咒目标并吞噬其生命", "黑暗系", "腐蚀",
                PrototypeTag.Curse, PrototypeTag.Lifesteal, 5, 3),
            // ---- 天使 ----
            new PrototypeDef("my_angel_01", "光愈", "光愈，攻击概率造成双倍伤害，攻击圣光净化并治疗自身", "光明系", "圣光",
                PrototypeTag.Crit, PrototypeTag.Light, 3, 3),
            new PrototypeDef("my_angel_02", "光闪", "光闪，攻击圣光净化并治疗自身，攻击概率造成双倍伤害", "光明系", "光刃",
                PrototypeTag.Light, PrototypeTag.Crit, 3, 1),
            new PrototypeDef("my_angel_03", "圣临", "圣临，受击概率清除负面状态，攻击概率造成双倍伤害", "光明系", "净化",
                PrototypeTag.Cleanse, PrototypeTag.Crit, 3, 1),
            // ---- 凤凰 ----
            new PrototypeDef("my_phoenix_01", "重生", "重生，受击再生自愈，攻击强化自身", "生命系", "再生",
                PrototypeTag.Regeneration, PrototypeTag.Buff, 6, 1),
            new PrototypeDef("my_phoenix_02", "焚天", "攻击附加等离子灼烧，溅射波及", "元素系", "火",
                PrototypeTag.Plasma, PrototypeTag.Chain, 6, 7),
            new PrototypeDef("my_phoenix_03", "燃尽", "攻击狂暴当次+25%，灼烧", "元素系", "火",
                PrototypeTag.Berserk, PrototypeTag.Plasma, 6, 3),
            // ---- 麒麟 ----
            new PrototypeDef("my_qilin_01", "祝福", "攻击概率回复生命，受击免伤", "生命系", "祝福",
                PrototypeTag.Heal, PrototypeTag.Dodge, 3, 1),
            new PrototypeDef("my_qilin_02", "千斤坠", "千斤坠，攻击重力压制目标，攻击麻痹定身", "时空系", "引力",
                PrototypeTag.Gravity, PrototypeTag.Stun, 3, 1),
            new PrototypeDef("my_qilin_03", "守护", "守护，受击概率回血，攻击概率回复生命", "生命系", "祝福",
                PrototypeTag.Blessing, PrototypeTag.Heal, 3, 2),
        };
    }
}
