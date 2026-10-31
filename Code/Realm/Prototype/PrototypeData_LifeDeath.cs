// ============================================================
// 超能数据 · 生命系 / 死亡系（v0.18.0）
// 大类：生命系（生命/治愈/再生/生长/祝福）| 死亡系（亡灵/死亡/腐化/灵魂/凋零）
// 描述 = 真实机制（由主/副标签组合表达），不含虚假效果。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Life
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 生命 ----
            new PrototypeDef("lf_life_01", "生息", "生息流转，攻击概率回复生命，受击再生自愈", "生命系", "生命",
                PrototypeTag.Heal, PrototypeTag.Regeneration, 2, 1),
            new PrototypeDef("lf_life_02", "共生", "共生互利，受击概率回血，攻击吸血回复生命", "生命系", "生命",
                PrototypeTag.Blessing, PrototypeTag.Lifesteal, 2, 5),
            new PrototypeDef("lf_life_03", "命泉", "命泉涌动，攻击概率回复生命，攻击吸血回复生命", "生命系", "生命",
                PrototypeTag.Heal, PrototypeTag.Lifesteal, 2, 9),
            // ---- 治愈 ----
            new PrototypeDef("lf_heal_01", "圣愈术", "圣愈术施展，治疗自身并治愈友军", "生命系", "治愈",
                PrototypeTag.Heal, PrototypeTag.HealAlly, 2, 2),
            new PrototypeDef("lf_heal_02", "群疗", "群疗普照，攻击概率回复生命，受击概率回血", "生命系", "治愈",
                PrototypeTag.Heal, PrototypeTag.Blessing, 2, 4),
            new PrototypeDef("lf_heal_03", "愈合", "愈合持续，受击再生自愈，攻击概率回复生命", "生命系", "治愈",
                PrototypeTag.Regeneration, PrototypeTag.Heal, 2, 5),
            new PrototypeDef("lf_heal_04", "圣泉", "圣泉涌流，攻击概率回复生命，攻击吸血回复生命", "生命系", "治愈",
                PrototypeTag.Heal, PrototypeTag.Lifesteal, 2, 6),
            new PrototypeDef("lf_heal_05", "神愈", "攻击群疗友军，受击再生", "生命系", "治愈",
                PrototypeTag.HealAlly, PrototypeTag.Regeneration, 2, 8),
            // ---- 再生 ----
            new PrototypeDef("lf_regrow_01", "复生", "复生不息，受击再生自愈，攻击吸血回复生命", "生命系", "再生",
                PrototypeTag.Regeneration, PrototypeTag.Lifesteal, 2, 3),
            new PrototypeDef("lf_regrow_02", "不死", "不死之躯，受击再生自愈，攻击概率回复生命", "生命系", "再生",
                PrototypeTag.Regeneration, PrototypeTag.Heal, 2, 6),
            new PrototypeDef("lf_regrow_03", "活化", "活化生机，攻击吸血回复生命，受击再生自愈", "生命系", "再生",
                PrototypeTag.Lifesteal, PrototypeTag.Regeneration, 2, 9),
            // ---- 生长 ----
            new PrototypeDef("lf_grow_01", "滋生", "滋生勃发，受击再生自愈，受击概率回血", "生命系", "治愈",
                PrototypeTag.Regeneration, PrototypeTag.Blessing, 2, 1),
            new PrototypeDef("lf_grow_02", "树人", "树人扎根，受击再生自愈，护盾减伤", "生命系", "治愈",
                PrototypeTag.Regeneration, PrototypeTag.Shield, 2, 5),
            new PrototypeDef("lf_grow_03", "蔓生", "蔓生蔓延，受击再生自愈，攻击吸血回复生命", "生命系", "治愈",
                PrototypeTag.Regeneration, PrototypeTag.Lifesteal, 2, 9),
            // ---- 祝福 ----
            new PrototypeDef("lf_bless_01", "祷言", "祷言垂赐，受击概率回血，受击再生自愈", "生命系", "祝福",
                PrototypeTag.Blessing, PrototypeTag.Regeneration, 3, 4),
            new PrototypeDef("lf_bless_02", "战歌", "战歌鼓舞，攻击概率回复生命，受击概率回血", "生命系", "祝福",
                PrototypeTag.Heal, PrototypeTag.Blessing, 3, 6),
            new PrototypeDef("lf_bless_03", "光环", "光环普照，受击概率回血，攻击吸血回复生命", "生命系", "祝福",
                PrototypeTag.Blessing, PrototypeTag.Lifesteal, 3, 9),
            new PrototypeDef("lf_life_04", "不死之身", "不死之身，受击再生自愈，受击概率回血", "生命系", "再生",
                PrototypeTag.Regeneration, PrototypeTag.Blessing, 0, 8),
            new PrototypeDef("lf_life_05", "生命绽放", "生命绽放，群体治愈友军，攻击概率回复生命", "生命系", "治愈",
                PrototypeTag.HealAlly, PrototypeTag.Heal, 0, 3),
            new PrototypeDef("de_undead_04", "亡灵天灾", "亡灵天灾，攻击概率召唤助战，攻击汲取生命", "死亡系", "亡灵",
                PrototypeTag.Summon, PrototypeTag.Drain, 0, 9),
            new PrototypeDef("lf_life_06", "生命链接", "生命链接，攻击概率回复生命，受击概率回血", "生命系", "生命",
                PrototypeTag.Heal, PrototypeTag.Blessing, 0, 6),
            new PrototypeDef("lf_life_07", "生命源泉", "生命源泉，受击概率回血，攻击概率回复生命", "生命系", "生命",
                PrototypeTag.Blessing, PrototypeTag.Heal, 0, 4),
        };
    }

    public static class PrototypeData_Death
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 亡灵 ----
            new PrototypeDef("de_undead_01", "亡灵", "召唤亡灵助战，攻击附加诅咒", "死亡系", "亡灵",
                PrototypeTag.Summon, PrototypeTag.Curse, 5, 1),
            new PrototypeDef("de_undead_02", "亡视", "亡视凝视，攻击附加诅咒，攫取灵魂概率回复生命", "死亡系", "亡灵",
                PrototypeTag.Curse, PrototypeTag.Soul, 5, 5),
            new PrototypeDef("de_undead_03", "招魂", "召唤亡灵仆从助战，汲取灵魂", "死亡系", "亡灵",
                PrototypeTag.Summon, PrototypeTag.Soul, 5, 9),
            // ---- 死亡 ----
            new PrototypeDef("de_death_01", "死亡宣告", "死亡宣告，攻击斩杀重伤目标，附加诅咒", "死亡系", "死亡",
                PrototypeTag.Execute, PrototypeTag.Curse, 5, 1),
            new PrototypeDef("de_death_02", "收割", "收割残魂，攻击斩杀重伤目标，攫取灵魂回复生命", "死亡系", "死亡",
                PrototypeTag.Execute, PrototypeTag.Soul, 5, 5),
            new PrototypeDef("de_death_03", "死域", "死域笼罩，攻击附加诅咒，使目标衰老", "死亡系", "死亡",
                PrototypeTag.Curse, PrototypeTag.Aging, 5, 9),
            // ---- 腐化 ----
            new PrototypeDef("de_corrupt_01", "腐化", "攻击毒蚀目标，使目标衰老", "死亡系", "腐化",
                PrototypeTag.Poison, PrototypeTag.Aging, 5, 1),
            new PrototypeDef("de_corrupt_02", "衰败", "攻击使目标衰老，毒蚀目标", "死亡系", "腐化",
                PrototypeTag.Aging, PrototypeTag.Poison, 5, 5),
            new PrototypeDef("de_corrupt_03", "腐甲", "腐甲侵蚀，攻击毒蚀目标，附加诅咒", "死亡系", "腐化",
                PrototypeTag.Poison, PrototypeTag.Curse, 5, 9),
            // ---- 灵魂 ----
            new PrototypeDef("de_soul_01", "噬魂", "噬魂攫灵，攻击攫取灵魂概率回复生命，攻击汲取生命", "死亡系", "灵魂",
                PrototypeTag.Soul, PrototypeTag.Drain, 5, 1),
            new PrototypeDef("de_soul_02", "魂火", "魂火灼烧，攻击汲取生命，攫取灵魂概率回复生命", "死亡系", "灵魂",
                PrototypeTag.Drain, PrototypeTag.Soul, 5, 5),
            new PrototypeDef("de_soul_03", "镇魂", "镇魂压制，攻击攫取灵魂概率回复生命，使目标衰老", "死亡系", "灵魂",
                PrototypeTag.Soul, PrototypeTag.Aging, 5, 9),
            // ---- 凋零 ----
            new PrototypeDef("de_wilt_01", "凋零", "凋零侵蚀，攻击附加诅咒，毒蚀目标", "死亡系", "死亡",
                PrototypeTag.Curse, PrototypeTag.Poison, 5, 1),
            new PrototypeDef("de_wilt_02", "枯萎", "枯萎衰败，攻击斩杀重伤目标，使目标衰老", "死亡系", "死亡",
                PrototypeTag.Execute, PrototypeTag.Aging, 5, 5),
            new PrototypeDef("de_wilt_03", "终焉", "终焉降临，攻击斩杀重伤目标，毒蚀目标", "死亡系", "死亡",
                PrototypeTag.Execute, PrototypeTag.Poison, 5, 9),
        };
    }
}
