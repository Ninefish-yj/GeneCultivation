// ============================================================
// 超能数据 · 精神系（v0.18.0）
// 大类：精神系 | 小类：念力/心灵/意志/预知/催眠/操控/幻象
// 描述 = 真实机制（由主/副标签组合表达），不含虚假效果。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Psychic
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 念力 ----
            new PrototypeDef("ps_psycho_01", "念动力", "攻击以念力贯穿，麻痹定身", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Stun, 4, 5),
            new PrototypeDef("ps_psycho_02", "念壁", "念壁，攻击震退目标，受击概率完全免伤", "精神系", "念力",
                PrototypeTag.Knockback, PrototypeTag.Dodge, 4, 7),
            new PrototypeDef("ps_psycho_03", "力场", "攻击震退目标，以念力贯穿", "精神系", "念力",
                PrototypeTag.Knockback, PrototypeTag.Telekinesis, 4, 9),
            // ---- 心灵 ----
            new PrototypeDef("ps_mind_01", "心感", "攻击震慑目标使其恐惧，受击概率完全免伤", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Dodge, 3, 3),
            new PrototypeDef("ps_mind_02", "心爆", "攻击震慑目标使其恐惧，附加诅咒", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Curse, 3, 6),
            new PrototypeDef("ps_mind_03", "心链", "攻击麻痹定身，附加诅咒", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Curse, 3, 9),
            // ---- 意志 ----
            new PrototypeDef("ps_will_01", "钢铁之心", "钢铁之心，攻击震慑目标使其恐惧，麻痹定身", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Stun, 3, 4),
            new PrototypeDef("ps_will_02", "战意", "攻击麻痹定身，概率造成双倍伤害", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Crit, 3, 6),
            new PrototypeDef("ps_will_03", "心志", "攻击麻痹定身，受击概率完全免伤", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Dodge, 3, 9),
            // ---- 预知 ----
            new PrototypeDef("ps_foresight_01", "警兆", "受击制造幻象闪避，受击概率完全免伤", "精神系", "预知",
                PrototypeTag.Illusion, PrototypeTag.Dodge, 4, 1),
            new PrototypeDef("ps_foresight_02", "未来视", "攻击概率造成双倍伤害，以念力贯穿", "精神系", "预知",
                PrototypeTag.Crit, PrototypeTag.Telekinesis, 4, 5),
            new PrototypeDef("ps_foresight_03", "先读", "受击概率完全免伤，制造幻象闪避", "精神系", "预知",
                PrototypeTag.Dodge, PrototypeTag.Illusion, 4, 9),
            // ---- 催眠 ----
            new PrototypeDef("ps_hypno_01", "催眠术", "攻击麻痹定身，震慑使其恐惧", "精神系", "操控",
                PrototypeTag.Stun, PrototypeTag.Fear, 5, 1),
            new PrototypeDef("ps_hypno_02", "沉睡", "攻击使目标沉睡，扭曲时间强减速", "精神系", "操控",
                PrototypeTag.Sleep, PrototypeTag.TimeSlow, 5, 5),
            new PrototypeDef("ps_hypno_03", "梦魇", "攻击麻痹定身，附加诅咒", "精神系", "操控",
                PrototypeTag.Stun, PrototypeTag.Curse, 5, 9),
            // ---- 操控 ----
            new PrototypeDef("ps_control_01", "精神控制", "攻击使目标沉睡，震慑使其恐惧", "精神系", "操控",
                PrototypeTag.Sleep, PrototypeTag.Fear, 5, 1),
            new PrototypeDef("ps_control_02", "夺心", "攻击麻痹定身，溅射波及相邻敌人", "精神系", "操控",
                PrototypeTag.Stun, PrototypeTag.Chain, 5, 5),
            new PrototypeDef("ps_control_03", "提线", "攻击麻痹定身，震退目标", "精神系", "操控",
                PrototypeTag.Stun, PrototypeTag.Knockback, 5, 9),
            // ---- 幻象 ----
            new PrototypeDef("ps_illusion_01", "幻术", "受击制造幻象闪避，震慑使其恐惧", "精神系", "幻象",
                PrototypeTag.Illusion, PrototypeTag.Fear, 4, 3),
            new PrototypeDef("ps_illusion_02", "影分身", "受击制造幻象闪避，分身免伤并回敬伤害", "精神系", "幻象",
                PrototypeTag.Illusion, PrototypeTag.Clone, 4, 6),
            new PrototypeDef("ps_illusion_03", "幻境", "受击制造幻象闪避，震慑攻击者", "精神系", "幻象",
                PrototypeTag.Illusion, PrototypeTag.Sound, 4, 9),
            // ---- 记忆（v0.19.2 大众认知补全：记忆操控系）----
            new PrototypeDef("ps_memory_01", "篡忆", "攻击麻痹定身，附加诅咒", "精神系", "记忆",
                PrototypeTag.Stun, PrototypeTag.Curse, 4, 2),
            new PrototypeDef("ps_memory_02", "遗忆", "攻击附加诅咒，震慑使其恐惧", "精神系", "记忆",
                PrototypeTag.Curse, PrototypeTag.Fear, 4, 5),
            new PrototypeDef("ps_memory_03", "织忆", "攻击麻痹定身，受击震慑攻击者", "精神系", "记忆",
                PrototypeTag.Stun, PrototypeTag.Sound, 4, 8),
            // ---- 情绪（v0.19.2 大众认知补全：情绪操控系）----
            new PrototypeDef("ps_emotion_01", "煽情", "攻击震慑目标使其恐惧，制造幻象闪避", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Illusion, 5, 3),
            new PrototypeDef("ps_emotion_02", "狂澜", "攻击震慑目标使其恐惧，震退目标", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Knockback, 5, 6),
            new PrototypeDef("ps_emotion_03", "心潮", "攻击震慑目标使其恐惧，使目标沉睡", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Sleep, 5, 9),
            // ---- 梦境（v0.19.2 大众认知补全：梦境/梦魇系）----
            new PrototypeDef("ps_dream_01", "入梦", "攻击麻痹定身，扭曲时间强减速", "精神系", "操控",
                PrototypeTag.Stun, PrototypeTag.TimeSlow, 4, 3),
            new PrototypeDef("ps_dream_02", "梦蚀", "攻击使目标沉睡，附加诅咒", "精神系", "操控",
                PrototypeTag.Sleep, PrototypeTag.Curse, 4, 6),
            new PrototypeDef("ps_dream_03", "噩梦", "攻击使目标沉睡，攫取灵魂概率回复生命", "精神系", "操控",
                PrototypeTag.Sleep, PrototypeTag.Soul, 4, 9),
            // ---- 感知（v0.19.2 大众认知补全：痛觉共感与超感官）----
            new PrototypeDef("ps_sense_01", "共感", "共感，攻击以念力贯穿，概率造成双倍伤害", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Crit, 4, 3),
            new PrototypeDef("ps_sense_02", "剥夺", "攻击以念力贯穿，虚弱目标", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Weakness, 4, 5),
            new PrototypeDef("ps_sense_03", "过载", "攻击震退目标，震慑使其恐惧", "精神系", "念力",
                PrototypeTag.Knockback, PrototypeTag.Fear, 4, 7),
            new PrototypeDef("ps_sense_04", "穿刺", "攻击以念力贯穿，震退目标", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Knockback, 4, 8),
            new PrototypeDef("ps_mind_04", "思维加速", "思维超频，攻击震慑使其恐惧，概率造成双倍伤害", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Crit, 0, 4),
            new PrototypeDef("ps_mind_05", "精神鞭挞", "精神鞭挞，攻击麻痹定身，以念力贯穿", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Telekinesis, 0, 5),
            new PrototypeDef("ps_mind_06", "傀儡术", "精神操控，攻击麻痹定身，概率召唤傀儡助战", "精神系", "操控",
                PrototypeTag.Stun, PrototypeTag.Summon, 0, 8),
            new PrototypeDef("ps_mind_07", "记忆读取", "读取记忆，攻击以念力贯穿，附加诅咒", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Curse, 0, 5),
            new PrototypeDef("ps_mind_08", "脑域开发", "开发脑域，攻击麻痹定身，使目标沉睡", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Sleep, 0, 4),
            new PrototypeDef("ps_mind_09", "精神分裂", "精神分裂，攻击麻痹定身，制造幻象闪避", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Illusion, 0, 7),
            new PrototypeDef("ps_mind_10", "心灵传输", "心灵传输，攻击麻痹定身，震退目标", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Knockback, 0, 6),
            new PrototypeDef("ps_mind_11", "记忆抹除", "抹除目标记忆，攻击震慑使其恐惧，攫取灵魂概率回复生命", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Soul, 0, 7),
            new PrototypeDef("ps_mind_12", "意识入侵", "入侵意识，攻击震慑使其恐惧，标记目标易伤", "精神系", "心灵",
                PrototypeTag.Fear, PrototypeTag.Mark, 0, 6),
            new PrototypeDef("ps_mind_13", "心灵屏障", "心灵护壁，攻击麻痹定身，受击护盾减伤", "精神系", "心灵",
                PrototypeTag.Stun, PrototypeTag.Shield, 0, 3),
        };
    }
}
