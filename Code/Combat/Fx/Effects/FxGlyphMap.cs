// ============================================================
// 显式图元映射表（v0.48.6）
// 取代旧的 TagGlyphIndex / SubCategoryGlyphIndex 反查：
//   ① 标签/小类只映射到「标准元素 id」，再由 ElementFxArt.Glyph 取该元素的精细图元；
//   ② 仍需要 GlyphShape 组合帧的旧路径，也在本文件显式给出，不再散落在各调用点。
// 唯一真源：新增标签/小类只改这里，命中爆/贴地域/光环/状态不会各自漂移。
// ============================================================

using UnityEngine;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    internal static class FxGlyphMap
    {
        /// <summary>标签 → 标准元素 id（取精细图元用）；无法归类的标签返回 null。</summary>
        internal static string Element(PrototypeTag tag)
        {
            switch (tag)
            {
                case PrototypeTag.Burn:
                case PrototypeTag.Plasma:
                case PrototypeTag.Berserk: return "fire";
                case PrototypeTag.Frost:
                case PrototypeTag.Frostbite:
                case PrototypeTag.Slow: return "ice";
                case PrototypeTag.TimeSlow: return "time";
                case PrototypeTag.Thunder:
                case PrototypeTag.Chain:
                case PrototypeTag.Magnetism:
                case PrototypeTag.Stun: return "thunder";
                case PrototypeTag.Wind:
                case PrototypeTag.MultiShot:
                case PrototypeTag.Crit: return "wind";
                case PrototypeTag.Water: return "water";
                case PrototypeTag.Earth:
                case PrototypeTag.Petrify: return "earth";
                case PrototypeTag.Metal:
                case PrototypeTag.ArmorBreak: return "metal";
                case PrototypeTag.Light:
                case PrototypeTag.Cleanse:
                case PrototypeTag.Blessing:
                case PrototypeTag.Aura:
                case PrototypeTag.Shield:
                case PrototypeTag.Reflect:
                case PrototypeTag.ElementResist: return "light";
                case PrototypeTag.Shadow:
                case PrototypeTag.Curse:
                case PrototypeTag.Fear:
                case PrototypeTag.Aging:
                case PrototypeTag.Weakness: return "dark";
                case PrototypeTag.Blood:
                case PrototypeTag.Lifesteal:
                case PrototypeTag.Drain:
                case PrototypeTag.ManaDrain: return "blood";
                case PrototypeTag.Execute:
                case PrototypeTag.Soul:
                case PrototypeTag.Sleep: return "spirit";
                case PrototypeTag.Heal:
                case PrototypeTag.HealAlly:
                case PrototypeTag.Regeneration: return "heal";
                case PrototypeTag.Telekinesis:
                case PrototypeTag.Illusion:
                case PrototypeTag.Teleport:
                case PrototypeTag.Knockback:
                case PrototypeTag.Gravity:
                case PrototypeTag.Vibration:
                case PrototypeTag.Sound: return "space";
                case PrototypeTag.Summon:
                case PrototypeTag.Clone:
                case PrototypeTag.Domain:
                case PrototypeTag.Mark: return "domain";
                case PrototypeTag.Poison: return "poison";
                case PrototypeTag.Entangle:
                case PrototypeTag.Thorns: return "wood";
                case PrototypeTag.Dodge:
                case PrototypeTag.Invisibility: return "wind";
                default: return null;
            }
        }

        /// <summary>小类 → 标准元素 id；抽象小类（体魄/意志等）返回 null。</summary>
        internal static string ElementOfSub(string sub)
        {
            if (string.IsNullOrEmpty(sub)) return null;
            switch (sub)
            {
                case "火": case "炎": case "焚": return "fire";
                case "冰": case "霜": case "寒": case "雪": case "冻": return "ice";
                case "雷": case "电": case "霆": case "电磁": return "thunder";
                case "风": case "疾": case "飓": case "气象": return "wind";
                case "水": case "潮": case "海": case "洪": return "water";
                case "土": case "岩": case "山": case "石": case "地": return "earth";
                case "金": case "钢铁": case "金属": case "刃": return "metal";
                case "光": case "圣光": case "晨曦": case "净化":
                case "光刃": return "light";
                case "暗": case "暗影": case "夜幕": case "影":
                case "幻影": return "dark";
                case "血": case "血咒": case "嗜血": case "血缚":
                case "血蚀": return "blood";
                case "死亡": case "亡灵": case "凋零": case "腐化":
                case "灾厄": case "百鬼": case "恶魔": return "spirit";
                case "治愈": case "生命": case "再生": case "祝福":
                case "圣灵": return "heal";
                case "心灵": case "念力": case "精神": case "操控":
                case "记忆": case "情绪": return "space";
                case "召唤": case "猛兽": case "神兽": case "野兽":
                case "飞禽": case "爬行": case "虫豸": case "动物":
                case "兽灵": case "巨兽": case "虫潮": return "domain";
                case "龙裔": return "spirit";
                case "时间": case "时空": case "空间": case "次元":
                case "引力": case "速度": return "time";
                case "睡眠": case "梦境": case "催眠": return "spirit";
                case "毒": case "腐蚀": return "poison";
                case "木": case "藤蔓": case "植物": case "生长": return "wood";
                case "命运": case "因果": case "气运": case "预知": return "star";
                default: return null;
            }
        }

        /// <summary>标签 → 精细图元；无专属图元返回 null（调用方回退旧图元）。</summary>
        internal static Sprite Detailed(PrototypeTag tag)
        {
            return ElementFxArt.Glyph(Element(tag));
        }

        /// <summary>标签 → 超能形态（供 MakePrototypeFrames 组合帧使用）。
        /// 火/冰恢复 Flame/IceCrystal：设定要求命中爆火出火、冰出冰，
        /// 旧版为规避“整图像贴图”压成 Star/Ripple，精细化图元上线后不再需要该妥协。</summary>
        internal static GlyphShape Shape(PrototypeTag tag)
        {
            switch (tag)
            {
                case PrototypeTag.Burn:
                case PrototypeTag.Plasma:
                case PrototypeTag.Berserk: return GlyphShape.Flame;
                case PrototypeTag.Frost:
                case PrototypeTag.Frostbite:
                case PrototypeTag.Slow: return GlyphShape.IceCrystal;
                case PrototypeTag.TimeSlow: return GlyphShape.Hourglass;
                case PrototypeTag.Thunder:
                case PrototypeTag.Chain:
                case PrototypeTag.Magnetism:
                case PrototypeTag.Stun: return GlyphShape.Bolt;
                case PrototypeTag.Wind:
                case PrototypeTag.MultiShot:
                case PrototypeTag.Crit: return GlyphShape.WindEdge;
                case PrototypeTag.Water: return GlyphShape.Wave;
                case PrototypeTag.Earth:
                case PrototypeTag.Petrify: return GlyphShape.Rock;
                case PrototypeTag.Metal:
                case PrototypeTag.ArmorBreak: return GlyphShape.MetalEdge;
                case PrototypeTag.Light:
                case PrototypeTag.Cleanse:
                case PrototypeTag.Blessing:
                case PrototypeTag.Aura: return GlyphShape.HolyRay;
                case PrototypeTag.Shadow:
                case PrototypeTag.Curse:
                case PrototypeTag.Fear:
                case PrototypeTag.Aging:
                case PrototypeTag.Weakness: return GlyphShape.ShadowArc;
                case PrototypeTag.Blood:
                case PrototypeTag.Lifesteal:
                case PrototypeTag.Drain:
                case PrototypeTag.ManaDrain: return GlyphShape.BloodDrop;
                case PrototypeTag.Execute:
                case PrototypeTag.Soul: return GlyphShape.BoneScythe;
                case PrototypeTag.Heal:
                case PrototypeTag.HealAlly:
                case PrototypeTag.Regeneration: return GlyphShape.Heart;
                case PrototypeTag.Telekinesis:
                case PrototypeTag.Illusion: return GlyphShape.Eye;
                case PrototypeTag.Summon: return GlyphShape.Claw;
                case PrototypeTag.Sleep: return GlyphShape.Moon;
                case PrototypeTag.Poison: return GlyphShape.Toxic;
                case PrototypeTag.Entangle: return GlyphShape.Vine;
                case PrototypeTag.Knockback:
                case PrototypeTag.Gravity:
                case PrototypeTag.Vibration:
                case PrototypeTag.Sound: return GlyphShape.Ripple;
                case PrototypeTag.Shield:
                case PrototypeTag.Reflect:
                case PrototypeTag.ElementResist: return GlyphShape.Shield;
                case PrototypeTag.Dodge:
                case PrototypeTag.Invisibility:
                case PrototypeTag.Clone: return GlyphShape.Ripple;
                case PrototypeTag.Teleport: return GlyphShape.WindEdge;
                case PrototypeTag.Domain:
                case PrototypeTag.Mark: return GlyphShape.Sigil;
                case PrototypeTag.Thorns: return GlyphShape.Ripple;
                default: return GlyphShape.Star;
            }
        }

        /// <summary>小类 → 超能形态；null=未命中（回退主标签）。</summary>
        internal static GlyphShape? SubShape(string sub)
        {
            if (string.IsNullOrEmpty(sub)) return null;
            switch (sub)
            {
                case "火": case "炎": case "焚": return GlyphShape.Flame;
                case "冰": case "霜": case "寒": case "雪": case "冻": return GlyphShape.IceCrystal;
                case "雷": case "电": case "霆": case "电磁": return GlyphShape.Bolt;
                case "风": case "疾": case "飓": case "气象": return GlyphShape.WindEdge;
                case "水": case "潮": case "海": case "洪": return GlyphShape.Wave;
                case "土": case "岩": case "山": case "石": case "地": return GlyphShape.Rock;
                case "金": case "钢铁": case "金属": case "刃": return GlyphShape.MetalEdge;
                case "光": case "圣光": case "晨曦": case "净化":
                case "光刃": return GlyphShape.HolyRay;
                case "暗": case "暗影": case "夜幕": case "影":
                case "幻影": return GlyphShape.ShadowArc;
                case "血": case "血咒": case "嗜血": case "血缚":
                case "血蚀": return GlyphShape.BloodDrop;
                case "死亡": case "亡灵": case "凋零": case "腐化":
                case "灾厄": case "百鬼": case "恶魔": return GlyphShape.BoneScythe;
                case "治愈": case "生命": case "再生": case "祝福":
                case "圣灵": return GlyphShape.Heart;
                case "心灵": case "念力": case "精神": case "操控":
                case "记忆": case "情绪": return GlyphShape.Eye;
                case "召唤": case "猛兽": case "神兽": case "野兽":
                case "飞禽": case "爬行": case "虫豸": case "动物":
                case "兽灵": case "巨兽": case "虫潮": return GlyphShape.Claw;
                case "龙裔": return GlyphShape.Dragon;
                case "时间": case "时空": case "空间": case "次元":
                case "引力": case "速度": return GlyphShape.Hourglass;
                case "睡眠": case "梦境": case "催眠": return GlyphShape.Moon;
                case "毒": case "腐蚀": return GlyphShape.Toxic;
                case "木": case "藤蔓": case "植物": case "生长": return GlyphShape.Vine;
                case "命运": case "因果": case "气运": case "预知": return GlyphShape.Sigil;
                default: return null;
            }
        }
    }
}
