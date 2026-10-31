// ============================================================
// 超能数据 · 强化系细分（v0.18.99 大众认知补齐）
// 大类：强化系（原有：体魄 9 + 能量 4）
// 新增小类：力量/速度/防御/变形（大众认知强化四大方向）
// 机制 = 主/副标签组合（狂暴/斩杀/破甲/多重/闪避/护盾/反弹/变形等）。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Fortify
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 力量 ----
            new PrototypeDef("fort_giant", "巨力", "狂暴强化当次攻击，破甲穿透", "强化系", "力量",
                PrototypeTag.Berserk, PrototypeTag.ArmorBreak, 0, 2),
            new PrototypeDef("fort_rock_shatter", "碎岩", "狂暴强化当次攻击，概率造成双倍伤害", "强化系", "力量",
                PrototypeTag.Berserk, PrototypeTag.Crit, 0, 4),
            new PrototypeDef("fort_mountain_break", "破岳", "斩杀重伤，狂暴强化", "强化系", "力量",
                PrototypeTag.Execute, PrototypeTag.Berserk, 0, 6),
            new PrototypeDef("fort_sky_hold", "擎天", "狂暴强化，重力压制", "强化系", "力量",
                PrototypeTag.Berserk, PrototypeTag.Gravity, 0, 7),
            // ---- 速度 ----
            new PrototypeDef("fort_shadow", "疾影", "多重连击，受击闪避", "强化系", "速度",
                PrototypeTag.MultiShot, PrototypeTag.Dodge, 1, 3),
            new PrototypeDef("fort_blink", "瞬步", "瞬移遁走，受击闪避", "强化系", "速度",
                PrototypeTag.Dodge, PrototypeTag.Teleport, 1, 5),
            new PrototypeDef("fort_light_stream", "流光", "多重连击，时缓强减速", "强化系", "速度",
                PrototypeTag.MultiShot, PrototypeTag.TimeSlow, 1, 6),
            new PrototypeDef("fort_quick_step", "疾走", "受击闪避，时缓强减速", "强化系", "速度",
                PrototypeTag.Dodge, PrototypeTag.TimeSlow, 1, 2),
            // ---- 防御 ----
            new PrototypeDef("fort_iron_wall", "铁壁", "铁壁护体，受击护盾减伤，分身免伤回敬", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Clone, 2, 3),
            new PrototypeDef("fort_vajra", "金刚", "护盾减伤，反弹伤害", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Reflect, 2, 5),
            new PrototypeDef("fort_boulder", "磐石", "磐石稳固，受击元素抗性减伤，反弹伤害", "强化系", "体魄",
                PrototypeTag.ElementResist, PrototypeTag.Thorns, 2, 4),
            new PrototypeDef("fort_indestructible", "不坏", "不坏之身，受击护盾减伤，受击幻象闪避", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Illusion, 2, 7),
            // ---- 变形 ----
            new PrototypeDef("fort_steelize", "钢化", "钢化变形，受击幻象闪避，分身免伤回敬", "强化系", "变形",
                PrototypeTag.Illusion, PrototypeTag.Clone, 2, 5),
            new PrototypeDef("fort_beast_morph", "兽化", "兽化变身，分身免伤回敬，攻击狂暴当次伤害提升", "强化系", "变形",
                PrototypeTag.Clone, PrototypeTag.Berserk, 2, 6),
            new PrototypeDef("fort_liquify", "液化", "瞬移遁形，分身免伤", "强化系", "变形",
                PrototypeTag.Clone, PrototypeTag.Teleport, 2, 6),
            new PrototypeDef("fort_mimic", "拟态", "隐身遁形，幻象迷惑", "强化系", "变形",
                PrototypeTag.Invisibility, PrototypeTag.Illusion, 2, 7),
            new PrototypeDef("en_body_09", "巨力术", "巨力术，受击护盾减伤，攻击强化自身", "强化系", "体魄",
                PrototypeTag.Shield, PrototypeTag.Buff, 0, 2),
            new PrototypeDef("en_body_10", "铜皮", "铜皮硬化，受击元素抗性减伤，攻击强化自身", "强化系", "体魄",
                PrototypeTag.ElementResist, PrototypeTag.Buff, 0, 2),
            new PrototypeDef("en_body_11", "战神附体", "战神附体，受击元素抗性减伤，攻击狂暴当次伤害提升", "强化系", "体魄",
                PrototypeTag.ElementResist, PrototypeTag.Berserk, 0, 6),
            new PrototypeDef("en_body_12", "生命爆发", "燃烧生命，攻击汲取生命，狂暴当次伤害提升", "强化系", "能量",
                PrototypeTag.Drain, PrototypeTag.Berserk, 0, 5),
            new PrototypeDef("en_body_13", "钢铁意志", "钢铁意志，攻击狂暴当次伤害提升，攻击强化自身", "强化系", "力量",
                PrototypeTag.Berserk, PrototypeTag.Buff, 0, 4),
            new PrototypeDef("en_body_14", "超速再生", "汲取生命，攻击强化自身", "强化系", "能量",
                PrototypeTag.Drain, PrototypeTag.Buff, 0, 6),
        };
    }
}
