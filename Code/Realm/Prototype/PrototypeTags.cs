
using System.Collections.Generic;

namespace Code.Realm.Prototype
{
    public enum PrototypeTag
    {
        Burn,
        Slow,
        Stun,
        Poison,
        Lifesteal,
        Crit,
        Heal,
        Chain,
        Frostbite,
        Knockback,
        Gravity,
        TimeSlow,
        Fear,
        Berserk,
        Drain,
        Blood,
        Soul,
        Curse,
        Frost,
        Plasma,
        Telekinesis,
        Shield,
        Dodge,
        Blessing,
        Magnetism,
        Vibration,
        Sound,
        Illusion,
        Invisibility,
        Regeneration,
        Entangle,
        Petrify,
        Aging,
        Weakness,
        ArmorBreak,
        Execute,
        Sleep,
        MultiShot,
        HealAlly,
        Thorns,
        Clone,
        ElementResist,
        Cleanse,
        Teleport,
        Summon,
        Water,
        Wind,
        Thunder,
        Earth,
        Metal,
        Light,
        Shadow,
        Aura,
        Mark,
        ManaDrain,
        Buff,
        Reflect,
        Domain
    }

    public sealed class PrototypeTagDef
    {
        public PrototypeTag Tag;
        public string NameZh;
        public string DescZh;
        public bool IsAttackTag;
        public float BaseChance;
        public float MaxChance;
        public float Strength;

        public PrototypeTagDef(PrototypeTag tag, string nameZh, string descZh,
            bool isAttackTag, float baseChance, float maxChance, float strength)
        {
            Tag = tag; NameZh = nameZh; DescZh = descZh;
            IsAttackTag = isAttackTag;
            BaseChance = baseChance; MaxChance = maxChance; Strength = strength;
        }
    }

    public static class PrototypeTags
    {
        private static readonly Dictionary<PrototypeTag, PrototypeTagDef> _defs =
            new Dictionary<PrototypeTag, PrototypeTagDef>();

        static PrototypeTags()
        {
            Add(new PrototypeTagDef(PrototypeTag.Burn, "灼烧", "攻击附加燃烧状态（每2秒 10% 最大生命持续伤害）", true, 0.22f, 0.5f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Slow, "减速", "攻击附加冰冻状态（减速目标行动）", true, 0.18f, 0.45f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Stun, "麻痹", "攻击附加眩晕状态（目标短暂定身）", true, 0.12f, 0.35f, 1.5f));
            Add(new PrototypeTagDef(PrototypeTag.Poison, "毒蚀", "攻击附加中毒状态（每秒持续伤害）", true, 0.18f, 0.45f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Lifesteal, "吸血", "攻击回复生命（按造成伤害比例）", true, 0.5f, 1f, 0.15f));
            Add(new PrototypeTagDef(PrototypeTag.Crit, "暴击", "攻击概率造成双倍伤害", true, 0.10f, 0.4f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Heal, "治疗", "攻击概率回复生命（按伤害比例）", true, 0.5f, 1f, 0.3f));
            Add(new PrototypeTagDef(PrototypeTag.Chain, "溅射", "攻击波及相邻敌人（30% 溅射伤害）", true, 0.5f, 1f, 0.3f));
            Add(new PrototypeTagDef(PrototypeTag.Frostbite, "霜冻", "攻击附加深度冰冻（强减速目标行动）", true, 0.18f, 0.45f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Knockback, "击退", "攻击将目标震退（短暂定身）", true, 0.12f, 0.35f, 1.5f));
            Add(new PrototypeTagDef(PrototypeTag.Gravity, "重力", "攻击以重力压制目标（短暂定身）", true, 0.12f, 0.35f, 1.5f));
            Add(new PrototypeTagDef(PrototypeTag.TimeSlow, "时缓", "攻击扭曲时间减速目标（强减速）", true, 0.18f, 0.45f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Fear, "恐惧", "攻击使目标恐惧（眩晕+怯战）", true, 0.12f, 0.35f, 1.5f));
            Add(new PrototypeTagDef(PrototypeTag.Berserk, "狂暴", "攻击进入狂暴（当次伤害提升25%）", true, 0.5f, 1f, 0.25f));
            Add(new PrototypeTagDef(PrototypeTag.Drain, "汲取", "攻击汲取生命（吸血弱化版）", true, 0.5f, 1f, 0.12f));
            Add(new PrototypeTagDef(PrototypeTag.Blood, "血祭", "攻击以血祭回生（吸血强化版）", true, 0.5f, 1f, 0.35f));
            Add(new PrototypeTagDef(PrototypeTag.Soul, "灵魂", "攻击攫取灵魂（概率回复生命）", true, 0.3f, 0.8f, 0.2f));
            Add(new PrototypeTagDef(PrototypeTag.Curse, "诅咒", "攻击附加诅咒（中毒持续伤害）", true, 0.2f, 0.5f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Frost, "寒冰", "攻击附加寒霜（减速+微伤）", true, 0.2f, 0.5f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Plasma, "等离子", "攻击附加等离子灼烧（强化燃烧）", true, 0.25f, 0.55f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Telekinesis, "念力", "攻击以念力贯穿（破甲高伤）", true, 0.12f, 0.4f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Shield, "护盾", "受击减伤（最高 40%）", false, 1f, 1f, 0.25f));
            Add(new PrototypeTagDef(PrototypeTag.Dodge, "闪避", "受击概率完全免伤（最高 40%）", false, 1f, 1f, 0.15f));
            Add(new PrototypeTagDef(PrototypeTag.Blessing, "祝福", "受击概率回血（神圣庇护）", false, 0.5f, 1f, 0.2f));
            Add(new PrototypeTagDef(PrototypeTag.Magnetism, "磁力", "受击概率麻痹攻击者（电磁反击）", false, 0.15f, 0.4f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Vibration, "震动", "受击概率震晕攻击者（冲击反震）", false, 0.15f, 0.4f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Sound, "声波", "受击概率震慑攻击者（音爆反震）", false, 0.18f, 0.45f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Illusion, "幻象", "受击概率制造幻象闪避（闪避强化）", false, 1f, 1f, 0.22f));
            Add(new PrototypeTagDef(PrototypeTag.Invisibility, "隐身", "受击概率隐遁免伤（闪避最高）", false, 1f, 1f, 0.3f));
            Add(new PrototypeTagDef(PrototypeTag.Regeneration, "再生", "受击概率自愈回血（战斗再生）", false, 0.5f, 1f, 0.25f));
            Add(new PrototypeTagDef(PrototypeTag.Entangle, "束缚", "攻击缠绕定身目标（深度冰冻）", true, 0.20f, 0.45f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Petrify, "石化", "攻击将目标石化（长眩晕+易碎）", true, 0.12f, 0.35f, 1.1f));
            Add(new PrototypeTagDef(PrototypeTag.Aging, "衰老", "攻击使目标衰老（虚弱+减速）", true, 0.18f, 0.45f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Weakness, "虚弱", "攻击削弱目标（长时虚弱）", true, 0.20f, 0.50f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.ArmorBreak, "破甲", "攻击破开护甲（穿透减伤+虚弱）", true, 0.25f, 0.55f, 1.3f));
            Add(new PrototypeTagDef(PrototypeTag.Execute, "致死", "攻击斩杀重伤目标（低血量）", true, 0.05f, 0.15f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Sleep, "睡眠", "攻击使目标陷入沉睡（长眩晕）", true, 0.12f, 0.35f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.MultiShot, "多重", "攻击连击爆发（当次伤害+50%）", true, 0.30f, 0.70f, 0.5f));
            Add(new PrototypeTagDef(PrototypeTag.HealAlly, "治疗", "攻击概率治愈友军（含自身）", true, 0.30f, 0.60f, 0.3f));
            Add(new PrototypeTagDef(PrototypeTag.Thorns, "反弹", "受击反弹伤害给攻击者", false, 0.25f, 0.60f, 0.3f));
            Add(new PrototypeTagDef(PrototypeTag.Clone, "分身", "受击概率完全免伤并回敬伤害", false, 1f, 1f, 0.22f));
            Add(new PrototypeTagDef(PrototypeTag.ElementResist, "元素抗性", "受击减伤（元素/异常攻击抗性）", false, 1f, 1f, 0.2f));
            Add(new PrototypeTagDef(PrototypeTag.Cleanse, "净化", "受击概率清除自身负面状态", false, 0.30f, 0.70f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Teleport, "瞬移", "受击概率遁走免伤（闪避最高）", false, 1f, 1f, 0.35f));
            Add(new PrototypeTagDef(PrototypeTag.Summon, "召唤", "攻击概率召唤灵兽助战（短暂作战后消散）", true, 0.25f, 0.60f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Water, "水", "攻击附加湿润减速，概率治疗自身（水波）", true, 0.20f, 0.50f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Wind, "风", "攻击概率击退目标，提升自身闪避（风刃）", true, 0.18f, 0.45f, 1.2f));
            Add(new PrototypeTagDef(PrototypeTag.Thunder, "雷", "攻击概率麻痹目标并连锁溅射（雷闪）", true, 0.15f, 0.40f, 1.3f));
            Add(new PrototypeTagDef(PrototypeTag.Earth, "土", "攻击概率破甲并石化定身（土块）", true, 0.20f, 0.50f, 1.1f));
            Add(new PrototypeTagDef(PrototypeTag.Metal, "金", "攻击概率暴击并破甲穿透（金属刃）", true, 0.15f, 0.45f, 1.2f));
            Add(new PrototypeTagDef(PrototypeTag.Light, "光", "攻击概率净化负面并治疗自身（圣光）", true, 0.20f, 0.50f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Shadow, "暗", "攻击附加诅咒并吸血（暗影）", true, 0.22f, 0.55f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Aura, "光环", "攻击概率获得光环加持（持续强化，strong 5秒）", true, 0.30f, 0.65f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Mark, "标记", "攻击概率标记目标（虚弱易伤，weakened 8秒）", true, 0.25f, 0.55f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.ManaDrain, "吸能", "攻击概率汲取目标能量并回血（夺灵吸能）", true, 0.35f, 0.70f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Buff, "强化", "攻击概率强化自身（持续战斗增益，strong 6秒）", true, 0.30f, 0.65f, 1f));
            Add(new PrototypeTagDef(PrototypeTag.Reflect, "反射", "受击概率全额反射伤害给攻击者（护体反伤）", false, 0.30f, 0.65f, 0.5f));
            Add(new PrototypeTagDef(PrototypeTag.Domain, "领域", "受击概率展开领域（压制攻击者+自身回气）", false, 0.25f, 0.60f, 1f));
        }

        private static void Add(PrototypeTagDef def)
        {
            if (def != null) _defs[def.Tag] = def;
        }

        public static PrototypeTagDef Get(PrototypeTag tag)
        {
            _defs.TryGetValue(tag, out var def);
            return def;
        }

        public static string GetName(PrototypeTag tag)
        {
            var def = Get(tag);
            return def != null ? def.NameZh : tag.ToString();
        }
    }
}
