// ============================================================
// 超能级特效库（v0.48.5）
// 全程序化：超能图元由 CombatFxArt 按标签/小类形态生成，零素材文件依赖。
// 每个超能 = 主/副形态组合 + 标签派生色；命中/施法统一走 CombatFxCore 粒子。
// 纯展示层，不写业务数据。
// ============================================================

using System;
using UnityEngine;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static partial class AbilityFx
    {
        /// <summary>特效总开关（默认开；卡顿时可关）</summary>
        public static bool Enabled = true;

        // ============================================================
        // v0.18.92 超能专属视觉：44 标签基准色 × 超能 id 稳定哈希派生
        // 每个超能都有稳定可辨识的专属色调（同标签超能互不撞色），
        // 且不破坏大众认知（火系仍是暖色、冰系仍是冷色、毒仍是绿）。
        // 同一超能每次播放色调一致（哈希稳定，非随机）。
        // ============================================================

        internal static Color TagBaseColor(PrototypeTag tag)
        {
            switch (tag)
            {
                case PrototypeTag.Burn:          return new Color(1f, 0.42f, 0.18f);  // 橙红
                case PrototypeTag.Plasma:        return new Color(1f, 0.28f, 0.15f);  // 炽红
                case PrototypeTag.Frost:         return new Color(0.55f, 0.82f, 1f);   // 淡蓝
                case PrototypeTag.Frostbite:     return new Color(0.62f, 0.9f, 1f);    // 冰蓝白
                case PrototypeTag.TimeSlow:      return new Color(0.45f, 0.6f, 0.95f); // 蓝紫
                case PrototypeTag.Stun:          return new Color(1f, 0.82f, 0.2f);   // 金黄
                case PrototypeTag.Crit:          return new Color(1f, 0.65f, 0.15f);  // 橙
                case PrototypeTag.Telekinesis:   return new Color(0.68f, 0.5f, 0.95f); // 紫
                case PrototypeTag.Poison:        return new Color(0.45f, 0.85f, 0.35f);// 绿
                case PrototypeTag.Curse:         return new Color(0.5f, 0.3f, 0.65f);  // 暗紫
                case PrototypeTag.Fear:          return new Color(0.4f, 0.25f, 0.55f); // 暗紫
                case PrototypeTag.Slow:          return new Color(0.4f, 0.7f, 0.9f);   // 水蓝
                case PrototypeTag.Lifesteal:     return new Color(0.85f, 0.2f, 0.22f);// 血红
                case PrototypeTag.Drain:         return new Color(0.6f, 0.15f, 0.25f);// 暗红
                case PrototypeTag.Blood:         return new Color(0.75f, 0.12f, 0.15f);// 血红
                case PrototypeTag.Soul:          return new Color(0.45f, 0.75f, 0.95f);// 幽蓝
                case PrototypeTag.Heal:          return new Color(0.4f, 0.85f, 0.5f); // 翠绿
                case PrototypeTag.Chain:         return new Color(0.45f, 0.72f, 1f);  // 电蓝
                case PrototypeTag.Knockback:     return new Color(1f, 0.7f, 0.3f);    // 橙
                case PrototypeTag.Gravity:       return new Color(0.42f, 0.3f, 0.55f);// 暗紫
                case PrototypeTag.Berserk:       return new Color(0.9f, 0.25f, 0.12f);// 血红
                case PrototypeTag.Entangle:      return new Color(0.4f, 0.75f, 0.3f); // 藤绿
                case PrototypeTag.Petrify:       return new Color(0.75f, 0.72f, 0.68f);// 灰
                case PrototypeTag.Aging:         return new Color(0.62f, 0.55f, 0.5f);// 灰褐
                case PrototypeTag.Weakness:      return new Color(0.55f, 0.5f, 0.3f); // 暗黄
                case PrototypeTag.ArmorBreak:    return new Color(1f, 0.72f, 0.2f);   // 橙黄
                case PrototypeTag.Execute:       return new Color(0.85f, 0.1f, 0.08f);// 深红
                case PrototypeTag.Sleep:         return new Color(0.6f, 0.75f, 0.9f); // 淡蓝白
                case PrototypeTag.MultiShot:     return new Color(1f, 0.85f, 0.35f);  // 金黄
                case PrototypeTag.HealAlly:      return new Color(0.45f, 0.85f, 0.55f);// 翠绿
                case PrototypeTag.Shield:        return new Color(0.45f, 0.65f, 1f);  // 蓝
                case PrototypeTag.Dodge:         return new Color(0.4f, 0.8f, 0.85f); // 青
                case PrototypeTag.Blessing:      return new Color(1f, 0.85f, 0.4f);   // 金
                case PrototypeTag.Magnetism:     return new Color(0.4f, 0.6f, 0.95f); // 电蓝
                case PrototypeTag.Vibration:     return new Color(1f, 0.6f, 0.25f);   // 橙
                case PrototypeTag.Sound:         return new Color(0.4f, 0.8f, 0.7f);  // 青绿
                case PrototypeTag.Illusion:      return new Color(0.85f, 0.75f, 0.95f);// 浅紫
                case PrototypeTag.Invisibility:  return new Color(0.8f, 0.85f, 0.95f);// 淡蓝白
                case PrototypeTag.Regeneration:  return new Color(0.45f, 0.9f, 0.6f); // 翠绿
                case PrototypeTag.Thorns:        return new Color(0.5f, 0.8f, 0.35f); // 绿
                case PrototypeTag.Clone:         return new Color(0.55f, 0.8f, 0.85f);// 青
                case PrototypeTag.ElementResist: return new Color(0.5f, 0.7f, 1f);    // 蓝
                case PrototypeTag.Cleanse:       return new Color(0.75f, 0.9f, 0.95f);// 淡青白
                case PrototypeTag.Teleport:      return new Color(0.6f, 0.45f, 0.9f); // 紫
                case PrototypeTag.Summon:        return new Color(0.55f, 0.4f, 0.85f);// 召唤紫（v0.18.99）
                // ---- 元素细分基准色（v0.19.8）----
                case PrototypeTag.Water:         return new Color(0.25f, 0.55f, 0.95f);// 水蓝
                case PrototypeTag.Wind:          return new Color(0.35f, 0.85f, 0.75f);// 风青
                case PrototypeTag.Thunder:       return new Color(0.95f, 0.82f, 0.15f);// 雷黄
                case PrototypeTag.Earth:         return new Color(0.62f, 0.45f, 0.28f);// 土褐
                case PrototypeTag.Metal:         return new Color(0.78f, 0.8f, 0.85f); // 金属银
                case PrototypeTag.Light:         return new Color(1f, 0.92f, 0.55f);  // 圣光金
                case PrototypeTag.Shadow:        return new Color(0.42f, 0.25f, 0.6f);// 暗影紫
                default:                         return new Color(1f, 1f, 1f);
            }
        }

        /// <summary>超能专属派生色：基准标签色 + 超能 id 稳定哈希（色相 ±12°、明度 ±0.08）。
        /// 233 个超能各自稳定可辨识；同标签下不同超能互不撞色；不破坏标签大众认知。</summary>
        internal static Color DeriveTint(PrototypeDef def, Actor actor = null)
        {
            // v0.40.9：优先跟随单位元素色（异能小类→14 系），标签色只作兜底。
            // 否则 Burn/Plasma 这类标签会把所有命中都染成橙红，看起来人人都是余烬。
            Color c = actor != null
                ? Code.Combat.Fx.ElementTraceFx.ColorFor(actor, TagBaseColor(def.MainTag))
                : TagBaseColor(def.MainTag);
            if (def == null || string.IsNullOrEmpty(def.Id)) return c;
            unchecked
            {
                int h = 17;
                foreach (char ch in def.Id) h = h * 31 + ch;
                if (h < 0) h = -h;
                float hueShift = ((h % 240) - 120) / 10f;      // -12° ~ +12°
                float bright = 1f + (((h / 240) % 160) - 80) / 1000f; // ±0.08
                Color.RGBToHSV(c, out float H, out float S, out float V);
                H = (H + hueShift / 360f) % 1f;
                if (H < 0f) H += 1f;
                V = Mathf.Clamp01(V * bright);
                return Color.HSVToRGB(H, S, V);
            }
        }

        // ============================================================
        // 神形显现（v0.19.19 程序化自生成，替代原版 unit_anim boss 待机动画素材）
        // 金色半透明神祇虚影图元（art_divinevision，CombatFxArt 纯几何生成），
        // 零素材文件依赖：不再读取 effects_unit_anims 清单与 unit_anim_* 帧序列。
        // ============================================================

        public static Sprite[] PickDivineVision()
        {
            try
            {
                CombatFxArt.EnsureInit();
                if (CombatFxArt.DivineVision == null) return null;
                return new[] { CombatFxArt.DivineVision };
            }
            catch (Exception) { return null; }
        }

        /// <summary>v0.28.23：超能出手锚点——飞行单位抬到滞空高度，避免特效落在脚下地面</summary>
        private static Vector2 FlyAnchor(Actor a)
        {
            try
            {
                if (a == null) return Vector2.zero;
                Vector2 p = a.current_position + a.move_jump_offset;   // v0.28.30 与单位精灵同坐标
                p.y += a.position_height;
                return p;
            }
            catch (System.Exception) { return Vector2.zero; }
        }

        // ============================================================
        // 播放（超能级：投射物飞行/原地爆发 + 家族氛围 + 命中冲击环）
        // attack=true：self=攻击者，other=目标——投射类特效从攻击者飞向目标并命中爆发；
        //             非投射类直接在目标位置爆发 + 扩张冲击环。
        // attack=false：self=防守者，特效绑定单位跟随（护盾/再生/祝福环绕演出）。
        // 全部尺寸按目标单位体型缩放（actor_size/13，Human=1.0）。
        // ============================================================
    }
}
