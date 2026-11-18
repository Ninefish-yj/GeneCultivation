// ============================================================
// 超能数据 · 命运系（v0.18.99 大众认知补齐）
// 大类：命运系（特殊系/命运——操控概率与因果的大众认知体系）
// 小类：命运/因果/气运/灾厄
// 机制 = 主/副标签组合（概率类标签：暴击/斩杀/诅咒/衰老/闪避/回血等）。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Fate
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 命运 ----
            new PrototypeDef("fate_thread", "命运丝线", "编织命运丝线，攻击概率造成双倍伤害，标记目标易伤", "命运系", "命运",
                PrototypeTag.Crit, PrototypeTag.Mark, 5, 6),
            new PrototypeDef("fate_causality", "因果律", "因果纠缠，斩杀重伤目标，受击全额反射伤害", "命运系", "命运",
                PrototypeTag.Execute, PrototypeTag.Reflect, 5, 9),
            new PrototypeDef("fate_weave", "命运编织", "攻击概率造成双倍伤害，分身免伤并回敬伤害", "命运系", "命运",
                PrototypeTag.Crit, PrototypeTag.Clone, 5, 8),
            // ---- 因果 ----
            new PrototypeDef("fate_karma", "业力缠身", "斩杀重伤目标，附加诅咒", "命运系", "因果",
                PrototypeTag.Execute, PrototypeTag.Curse, 5, 7),
            new PrototypeDef("fate_reincarnation", "宿命轮回", "受击概率完全免伤，攫取灵魂概率回复生命", "命运系", "因果",
                PrototypeTag.Dodge, PrototypeTag.Soul, 5, 8),
            new PrototypeDef("fate_doom", "命数已尽", "宿命已定，斩杀重伤目标，使目标衰老", "命运系", "因果",
                PrototypeTag.Execute, PrototypeTag.Aging, 5, 9),
            // ---- 气运 ----
            new PrototypeDef("fate_fortune", "气运加身", "受击概率回血，攻击概率回复生命", "命运系", "气运",
                PrototypeTag.Blessing, PrototypeTag.Heal, 5, 5),
            new PrototypeDef("fate_opportunity", "时来运转", "攻击概率造成双倍伤害，受击概率回血", "命运系", "气运",
                PrototypeTag.Crit, PrototypeTag.Blessing, 5, 6),
            // ---- 灾厄 ----
            new PrototypeDef("fate_misfortune", "厄运缠身", "厄运缠身，斩杀重伤目标，虚弱目标", "命运系", "命运",
                PrototypeTag.Execute, PrototypeTag.Weakness, 5, 7),
            new PrototypeDef("fate_reversal", "命运逆转", "命运逆转，受击概率完全免伤，全额反射伤害", "命运系", "因果",
                PrototypeTag.Dodge, PrototypeTag.Reflect, 0, 8),
            new PrototypeDef("fate_chain", "因果锁链", "因果锁链，斩杀重伤目标，溅射波及相邻敌人", "命运系", "因果",
                PrototypeTag.Execute, PrototypeTag.Chain, 0, 6),
            new PrototypeDef("fate_blessing", "气运加身", "气运加身，受击概率回血，强化自身", "命运系", "气运",
                PrototypeTag.Blessing, PrototypeTag.Buff, 0, 5),
            new PrototypeDef("fate_curse", "厄运缠身", "厄运缠身，攻击概率造成双倍伤害，附加诅咒", "命运系", "命运",
                PrototypeTag.Crit, PrototypeTag.Curse, 0, 6),
            new PrototypeDef("fate_gaze", "命运窥视", "窥视命运，攻击概率造成双倍伤害，以念力贯穿", "命运系", "命运",
                PrototypeTag.Crit, PrototypeTag.Telekinesis, 0, 7),
            new PrototypeDef("fate_rewrite", "命数改写", "改写命数，斩杀重伤目标，扭曲时间强减速", "命运系", "命运",
                PrototypeTag.Execute, PrototypeTag.TimeSlow, 0, 9),
        };
    }
}
