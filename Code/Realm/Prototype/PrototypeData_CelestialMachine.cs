// ============================================================
// 超能数据 · 星辰系 / 强化系（v0.18.11 重构；原机械系拆分归位）
// 大类：星辰系（星辰/宇宙/陨石/银河）| 强化系（能量/体魄）——机械系已按大众认知拆分归位
// 描述 = 真实机制（由主/副标签组合表达），不含虚假效果。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Celestial
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 星辰 ----
            new PrototypeDef("ce_star_01", "星爆", "星爆，攻击圣光净化并治疗自身，攻击震退目标", "光明系", "光刃",
                PrototypeTag.Light, PrototypeTag.Knockback, 4, 2),
            new PrototypeDef("ce_star_02", "曙光", "晨曦普照，攻击概率回复生命", "光明系", "圣光",
                PrototypeTag.Light, PrototypeTag.Heal, 4, 1),
            new PrototypeDef("ce_star_03", "聚能", "聚能，攻击强化自身，攻击汲取生命", "强化系", "能量",
                PrototypeTag.Buff, PrototypeTag.Drain, 4, 1),
            // ---- 宇宙 ----
            new PrototypeDef("ce_cosmos_01", "读心", "攻击念力贯穿高伤，恐惧眩晕", "精神系", "心灵",
                PrototypeTag.Telekinesis, PrototypeTag.Fear, 4, 1),
            new PrototypeDef("ce_cosmos_02", "引力", "攻击重力压制目标，减速时缓", "时空系", "引力",
                PrototypeTag.Gravity, PrototypeTag.TimeSlow, 4, 2),
            new PrototypeDef("ce_cosmos_03", "虚空壁", "虚空壁，受击瞬移免伤，受击制造幻象闪避", "时空系", "空间",
                PrototypeTag.Teleport, PrototypeTag.Illusion, 4, 1),
            // ---- 陨石 ----
            new PrototypeDef("ce_meteor_01", "天火燎原", "天火燎原，攻击附加等离子灼烧，攻击重力压制目标", "元素系", "火",
                PrototypeTag.Plasma, PrototypeTag.Gravity, 6, 4),
            new PrototypeDef("ce_meteor_02", "重压", "重压，攻击重力压制目标，攻击震退目标", "时空系", "引力",
                PrototypeTag.Gravity, PrototypeTag.Knockback, 6, 3),
            new PrototypeDef("ce_meteor_03", "万磁", "万磁，攻击概率暴击并破甲，受击磁力麻痹攻击者", "机械系", "电磁",
                PrototypeTag.Metal, PrototypeTag.Magnetism, 6, 1),
            // ---- 银河 ----
            new PrototypeDef("ce_galaxy_01", "落雷", "落雷，攻击雷击麻痹，攻击概率造成双倍伤害", "元素系", "雷",
                PrototypeTag.Thunder, PrototypeTag.Crit, 4, 1),
            new PrototypeDef("ce_galaxy_02", "星愈", "攻击概率回复生命，受击自愈", "生命系", "治愈",
                PrototypeTag.Heal, PrototypeTag.Regeneration, 4, 1),
            new PrototypeDef("ce_galaxy_03", "迷幻", "迷幻，受击制造幻象闪避，受击隐遁免伤", "精神系", "幻象",
                PrototypeTag.Illusion, PrototypeTag.Invisibility, 4, 1),
            new PrototypeDef("el_metal_06", "合金化", "合金强化，受击全额反射伤害，受击护盾减伤", "机械系", "钢铁",
                PrototypeTag.Reflect, PrototypeTag.Shield, 0, 4),
            new PrototypeDef("ma_metal_04", "超合金", "超合金装甲，受击护盾减伤，受击磁力麻痹攻击者", "机械系", "钢铁",
                PrototypeTag.Shield, PrototypeTag.Magnetism, 0, 5),
            new PrototypeDef("ma_metal_05", "电磁脉冲", "电磁脉冲，磁力连锁", "机械系", "电磁",
                PrototypeTag.Magnetism, PrototypeTag.Chain, 0, 6),
        };
    }

    /// <summary>机械系重构（v0.18.11）：不符合大众认知，拆分归位——
    /// 念力操控→精神系·念力；金属操控→元素系·金属；强化/再生→强化系。</summary>
    public static class PrototypeData_Machine
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 念力（原机械：本质是念力操控，归精神系）----
            new PrototypeDef("ma_machine_01", "念力弹", "攻击念力贯穿高伤，护盾减伤", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Shield, 0, 1),
            new PrototypeDef("ma_machine_02", "念流", "念流，攻击以念力贯穿，攻击震慑目标使其恐惧", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Fear, 0, 2),
            new PrototypeDef("ma_machine_03", "念盾", "念盾，攻击以念力贯穿，攻击使目标沉睡", "精神系", "念力",
                PrototypeTag.Telekinesis, PrototypeTag.Sleep, 0, 3),
            // ---- 金属（金属操控，归元素系，与既有金属小类合并）----
            new PrototypeDef("ma_metal_01", "钢魂", "钢魂护体，受击全额反射伤害，受击磁力麻痹攻击者", "机械系", "钢铁",
                PrototypeTag.Reflect, PrototypeTag.Magnetism, 0, 2),
            new PrototypeDef("ma_metal_02", "金属风暴", "金属风暴，受击护盾减伤，攻击麻痹定身", "机械系", "钢铁",
                PrototypeTag.Shield, PrototypeTag.Stun, 0, 3),
            new PrototypeDef("ma_metal_03", "钢壁", "钢壁，攻击概率暴击并破甲，受击护盾减伤", "机械系", "钢铁",
                PrototypeTag.Metal, PrototypeTag.Shield, 0, 4),
            // ---- 能量（原科技：身体能量强化，归强化系）----
            new PrototypeDef("ma_tech_01", "战吼", "战吼，攻击强化自身，攻击狂暴当次伤害提升", "强化系", "能量",
                PrototypeTag.Buff, PrototypeTag.Berserk, 4, 3),
            new PrototypeDef("ma_tech_02", "爆发", "爆发，攻击强化自身，攻击多重连击爆发", "强化系", "能量",
                PrototypeTag.Buff, PrototypeTag.MultiShot, 4, 6),
            new PrototypeDef("ma_tech_03", "超再生", "超再生，攻击强化自身，受击概率完全免伤", "强化系", "能量",
                PrototypeTag.Buff, PrototypeTag.Dodge, 4, 9),
            // ---- 体魄（原改造：身体强化/再生，归强化系）----
            new PrototypeDef("ma_cyber_01", "狂化", "狂化，受击护盾减伤，攻击多重连击爆发", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.MultiShot, 0, 5),
            new PrototypeDef("ma_cyber_02", "金刚不坏", "护盾减伤，攻击念力贯穿", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Telekinesis, 0, 7),
            new PrototypeDef("ma_cyber_03", "浴血", "浴血，受击护盾减伤，受击概率完全免伤", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Dodge, 0, 9),
        };
    }
}
