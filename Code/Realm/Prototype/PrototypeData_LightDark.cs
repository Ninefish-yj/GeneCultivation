// ============================================================
// 超能数据 · 光明系 / 黑暗系（v0.18.0）
// 大类：光明系（圣光/光刃/净化/晨曦）| 黑暗系（暗影/腐蚀/诅咒/夜幕）
// 描述 = 真实机制（由主/副标签组合表达），不含虚假效果。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Light
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 圣光 ----
            new PrototypeDef("li_holy_01", "辉光", "攻击概率回复生命，圣光净化并治疗自身", "光明系", "圣光",
                PrototypeTag.Heal, PrototypeTag.Light, 3, 6),
            new PrototypeDef("li_holy_02", "裁决", "受击概率清除负面状态，攻击概率造成双倍伤害", "光明系", "圣光",
                PrototypeTag.Cleanse, PrototypeTag.Crit, 3, 8),
            new PrototypeDef("li_holy_03", "圣盾", "攻击概率回复生命，受击护盾减伤", "光明系", "圣光",
                PrototypeTag.Heal, PrototypeTag.Shield, 3, 9),
            new PrototypeDef("li_holy_04", "神恩", "受击概率清除负面状态，受击概率回血", "光明系", "圣光",
                PrototypeTag.Cleanse, PrototypeTag.Blessing, 3, 7),
            // ---- 光刃 ----
            new PrototypeDef("li_blade_01", "光刃", "攻击概率造成双倍伤害，圣光净化并治疗自身", "光明系", "光刃",
                PrototypeTag.Crit, PrototypeTag.Light, 0, 4),
            new PrototypeDef("li_blade_02", "圣剑", "圣光净化并治疗自身，破甲穿透", "光明系", "光刃",
                PrototypeTag.Light, PrototypeTag.ArmorBreak, 0, 7),
            new PrototypeDef("li_blade_03", "速斩", "攻击概率造成双倍伤害，斩杀重伤目标", "光明系", "光刃",
                PrototypeTag.Crit, PrototypeTag.Execute, 0, 9),
            // ---- 净化 ----
            new PrototypeDef("li_purify_01", "圣焰", "圣焰，受击概率清除负面状态，圣光净化并治疗自身", "光明系", "净化",
                PrototypeTag.Cleanse, PrototypeTag.Light, 3, 4),
            new PrototypeDef("li_purify_02", "驱散", "圣光涤荡，受击概率清除负面状态，标记目标易伤", "光明系", "净化",
                PrototypeTag.Cleanse, PrototypeTag.Mark, 3, 6),
            new PrototypeDef("li_purify_03", "圣水", "攻击概率回复生命，受击概率清除负面状态", "光明系", "净化",
                PrototypeTag.Heal, PrototypeTag.Cleanse, 3, 9),
            // ---- 晨曦 ----
            new PrototypeDef("li_dawn_01", "晨曦", "晨曦，攻击概率回复生命，强化自身", "光明系", "圣光",
                PrototypeTag.Heal, PrototypeTag.Buff, 3, 3),
            new PrototypeDef("li_dawn_02", "破晓", "破晓，攻击概率回复生命，概率造成双倍伤害", "光明系", "圣光",
                PrototypeTag.Heal, PrototypeTag.Crit, 3, 6),
            new PrototypeDef("li_dawn_03", "黎明", "受击概率清除负面状态，圣光净化并治疗自身", "光明系", "圣光",
                PrototypeTag.Cleanse, PrototypeTag.Light, 3, 9),
            new PrototypeDef("li_holy_06", "圣光屏障", "圣光屏障，受击概率清除负面状态，受击护盾减伤", "光明系", "圣光",
                PrototypeTag.Cleanse, PrototypeTag.Shield, 0, 4),
            new PrototypeDef("li_holy_07", "光明印记", "圣光印记，攻击概率造成双倍伤害，受击概率清除负面状态", "光明系", "圣光",
                PrototypeTag.Crit, PrototypeTag.Cleanse, 0, 5),
            new PrototypeDef("li_purify_04", "圣光净化", "圣光净化，受击概率清除负面状态，攻击概率回复生命", "光明系", "净化",
                PrototypeTag.Cleanse, PrototypeTag.Heal, 0, 5),
            new PrototypeDef("li_light_03", "天使之翼", "天使之翼，圣光净化并治疗自身，受击闪避免伤", "光明系", "光刃",
                PrototypeTag.Light, PrototypeTag.Dodge, 0, 3),
            new PrototypeDef("dk_night_04", "黑暗领域", "黑暗领域，攻击附加诅咒并吸血，制造幻象闪避", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Illusion, 0, 7),
            new PrototypeDef("dk_corrode_08", "灵魂腐蚀", "灵魂腐蚀，攻击毒蚀目标，攫取灵魂概率回复生命", "黑暗系", "腐蚀",
                PrototypeTag.Poison, PrototypeTag.Soul, 0, 6),
            new PrototypeDef("dk_curse_08", "死亡凝视", "死亡凝视，使目标衰老，震慑使其恐惧", "黑暗系", "诅咒",
                PrototypeTag.Aging, PrototypeTag.Fear, 0, 8),
            new PrototypeDef("dk_shadow_04", "影袭", "影袭连斩，攻击附加诅咒并吸血，多重连击爆发", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.MultiShot, 0, 4),
            new PrototypeDef("dk_night_05", "夜之帷幕", "夜幕帷幕，攻击附加诅咒并吸血，概率获得光环加持", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Aura, 0, 6),
        };
    }

    public static class PrototypeData_Dark
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 暗影 ----
            new PrototypeDef("dk_shadow_01", "潜伏", "攻击附加诅咒并吸血，概率造成双倍伤害", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Crit, 5, 8),
            new PrototypeDef("dk_shadow_02", "突袭", "攻击附加诅咒并吸血，震退目标", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Knockback, 5, 9),
            new PrototypeDef("dk_shadow_03", "影遁", "攻击附加诅咒并吸血，瞬移免伤", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Teleport, 5, 9),
            // ---- 腐蚀 ----
            new PrototypeDef("dk_corrode_01", "腐蚀", "攻击毒蚀目标，附加诅咒", "黑暗系", "腐蚀",
                PrototypeTag.Poison, PrototypeTag.Curse, 5, 5),
            new PrototypeDef("dk_corrode_02", "溶解", "攻击附加诅咒，暗影诅咒吸血", "黑暗系", "腐蚀",
                PrototypeTag.Curse, PrototypeTag.Shadow, 5, 7),
            new PrototypeDef("dk_corrode_03", "蚀甲", "攻击毒蚀目标，破甲穿透", "黑暗系", "腐蚀",
                PrototypeTag.Poison, PrototypeTag.ArmorBreak, 5, 9),
            new PrototypeDef("dk_corrode_04", "酸蚀", "攻击毒蚀目标，虚弱目标", "黑暗系", "腐蚀",
                PrototypeTag.Poison, PrototypeTag.Weakness, 5, 2),
            new PrototypeDef("dk_corrode_05", "腐沼", "攻击毒蚀目标，减速目标", "黑暗系", "腐蚀",
                PrototypeTag.Poison, PrototypeTag.Slow, 5, 4),
            new PrototypeDef("dk_corrode_06", "噬骨", "攻击毒蚀目标，使目标衰老", "黑暗系", "腐蚀",
                PrototypeTag.Poison, PrototypeTag.Aging, 5, 6),
            new PrototypeDef("dk_corrode_07", "万蚀", "攻击附加诅咒，斩杀重伤目标", "黑暗系", "腐蚀",
                PrototypeTag.Curse, PrototypeTag.Execute, 5, 8),
            // ---- 诅咒 ----
            new PrototypeDef("dk_curse_01", "恶咒", "攻击附加诅咒，使目标沉睡", "黑暗系", "诅咒",
                PrototypeTag.Curse, PrototypeTag.Sleep, 5, 4),
            new PrototypeDef("dk_curse_02", "死印", "攻击吸血回复生命，附加诅咒", "血神系", "血咒",
                PrototypeTag.Lifesteal, PrototypeTag.Curse, 5, 6),
            new PrototypeDef("dk_curse_03", "咒缚", "攻击附加诅咒，溅射波及相邻敌人", "黑暗系", "诅咒",
                PrototypeTag.Curse, PrototypeTag.Chain, 5, 9),
            new PrototypeDef("dk_curse_04", "怨咒", "攻击附加诅咒，概率召唤怨灵助战", "黑暗系", "诅咒",
                PrototypeTag.Curse, PrototypeTag.Summon, 5, 3),
            new PrototypeDef("dk_curse_05", "恶咒缠身", "攻击附加诅咒，缠绕束缚", "黑暗系", "诅咒",
                PrototypeTag.Curse, PrototypeTag.Entangle, 5, 5),
            new PrototypeDef("dk_curse_06", "死咒", "攻击附加诅咒，使目标衰老", "黑暗系", "诅咒",
                PrototypeTag.Curse, PrototypeTag.Aging, 5, 7),
            new PrototypeDef("dk_curse_07", "万咒归一", "攻击附加诅咒，破甲穿透", "黑暗系", "诅咒",
                PrototypeTag.Curse, PrototypeTag.ArmorBreak, 5, 8),
            // ---- 夜幕 ----
            new PrototypeDef("dk_night_01", "夜幕", "攻击附加诅咒并吸血，展开领域压制", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Domain, 5, 5),
            new PrototypeDef("dk_night_02", "夜盾", "攻击附加诅咒并吸血，受击护盾减伤", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Shield, 5, 7),
            new PrototypeDef("dk_night_03", "夜行者", "攻击附加诅咒并吸血，隐遁免伤", "黑暗系", "暗影",
                PrototypeTag.Shadow, PrototypeTag.Invisibility, 5, 9),
        };
    }
}
