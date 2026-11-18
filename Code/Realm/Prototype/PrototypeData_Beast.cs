// ============================================================
// 超能数据 · 兽化系（v0.18.99 大众认知补齐）
// 大类：兽化系（大众认知占比最高的超能体系）
// 小类：猛兽/飞禽/爬行/虫豸/神兽
// 机制 = 主/副标签组合（复用 45 标签引擎，无新增机制）；
// 大众意象 = 名称/描述贴合对应生物的战斗特征。
// ============================================================

using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public static class PrototypeData_Beast
    {
        public static readonly List<PrototypeDef> List = new List<PrototypeDef>
        {
            // ---- 猛兽 ----
            new PrototypeDef("beast_tiger_roar", "虎啸", "虎啸震林，攻击狂暴当次伤害提升，攻击麻痹定身", "兽化系", "猛兽",
                PrototypeTag.Berserk, PrototypeTag.Stun, 0, 5),
            new PrototypeDef("beast_wolf_pack", "狼群撕咬", "攻击吸血，多重连击", "兽化系", "猛兽",
                PrototypeTag.Lifesteal, PrototypeTag.MultiShot, 0, 2),
            new PrototypeDef("beast_bear_strength", "熊罴之力", "狂暴强化当次攻击，震退目标", "兽化系", "猛兽",
                PrototypeTag.Berserk, PrototypeTag.Knockback, 2, 4),
            new PrototypeDef("beast_lion_awe", "狮王威压", "狮王威压，狂暴强化当次攻击，攻击概率造成双倍伤害", "兽化系", "猛兽",
                PrototypeTag.Berserk, PrototypeTag.Crit, 0, 6),
            new PrototypeDef("beast_leopard_strike", "豹袭", "豹袭突进，攻击狂暴当次伤害提升，攻击多重连击爆发", "兽化系", "猛兽",
                PrototypeTag.Berserk, PrototypeTag.MultiShot, 1, 3),
            // ---- 飞禽 ----
            new PrototypeDef("beast_eagle_eye", "鹰眼锁定", "鹰眼锁定，攻击击退目标，攻击概率造成双倍伤害", "兽化系", "飞禽",
                PrototypeTag.Wind, PrototypeTag.Crit, 4, 4),
            new PrototypeDef("beast_falcon_dive", "隼击", "隼击俯冲，攻击多重连击爆发，攻击斩杀重伤目标", "兽化系", "飞禽",
                PrototypeTag.MultiShot, PrototypeTag.Execute, 1, 6),
            new PrototypeDef("beast_roc_wings", "鹏翼御风", "鹏翼御风，攻击击退目标，攻击多重连击爆发", "兽化系", "飞禽",
                PrototypeTag.Wind, PrototypeTag.MultiShot, 1, 8),
            // ---- 爬行 ----
            new PrototypeDef("beast_viper_fang", "蛇蛊毒牙", "蛇蛊毒牙，攻击狂暴当次伤害提升，攻击毒蚀目标", "兽化系", "猛兽",
                PrototypeTag.Berserk, PrototypeTag.Poison, 2, 5),
            new PrototypeDef("beast_croc_roll", "鳄噬缠杀", "鳄噬缠杀，攻击吸血回复生命，攻击缠绕束缚", "兽化系", "猛兽",
                PrototypeTag.Lifesteal, PrototypeTag.Entangle, 2, 6),
            new PrototypeDef("beast_lizard_regrow", "蜥蜴再生", "蜥蜴再生，攻击吸血回复生命，受击再生自愈", "兽化系", "猛兽",
                PrototypeTag.Lifesteal, PrototypeTag.Regeneration, 2, 3),
            // ---- 虫豸 ----
            new PrototypeDef("beast_spider_web", "蛛网缚敌", "缠绕定身，减速目标", "兽化系", "虫豸",
                PrototypeTag.Entangle, PrototypeTag.Slow, 2, 3),
            new PrototypeDef("beast_scorpion_sting", "蝎尾毒针", "毒蚀目标，破甲穿透", "兽化系", "虫豸",
                PrototypeTag.Poison, PrototypeTag.ArmorBreak, 2, 5),
            new PrototypeDef("beast_bee_swarm", "蜂群蜇刺", "多重连击，毒蚀目标", "兽化系", "虫豸",
                PrototypeTag.MultiShot, PrototypeTag.Poison, 2, 2),
            // ---- 神兽 ----
            new PrototypeDef("beast_dragon_awes", "龙威浩荡", "龙威浩荡，攻击概率造成双倍伤害，攻击概率回复生命", "兽化系", "神兽",
                PrototypeTag.Crit, PrototypeTag.Heal, 0, 9),
            new PrototypeDef("beast_qilin_bless", "麒麟瑞气", "麒麟瑞气，攻击概率回复生命，攻击概率治愈友军", "兽化系", "神兽",
                PrototypeTag.Heal, PrototypeTag.HealAlly, 5, 8),
            new PrototypeDef("beast_phoenix_burn", "朱雀焚天", "朱雀焚天，攻击概率造成双倍伤害，攻击附加灼烧", "兽化系", "神兽",
                PrototypeTag.Crit, PrototypeTag.Burn, 0, 9),
            new PrototypeDef("beast_tortoise_guard", "玄武镇守", "玄武镇守，攻击概率回复生命，受击护盾减伤", "兽化系", "神兽",
                PrototypeTag.Heal, PrototypeTag.Shield, 2, 8),
            new PrototypeDef("beast_white_tiger", "白虎啸天", "白虎啸天，攻击概率造成双倍伤害，受击震慑攻击者", "兽化系", "神兽",
                PrototypeTag.Crit, PrototypeTag.Sound, 0, 9),
        };
    }
}
