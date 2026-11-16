// ============================================================
// 超能级特效库（v0.18.66）
// 全量素材：GameResources/effects/<id>/frame_NN.png（VFX 免费包精筛 100 特效单元）
// 每个超能 = 标签主体特效（按 主+副标签组合 选池内变体，保证 233 超能组合唯一）
//          + 家族氛围特效（低透明背景层，贴合小类意象）
// 播放走 CombatFxCore 粒子（自有渲染器，不依赖原版 EffectsLibrary）；
// 加载失败静默回退（调用方保留原版标签特效兜底）。
// 纯展示层，不写业务数据；出镜率 + 粒子预算双重门禁防刷屏。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static partial class AbilityFx
    {
        /// <summary>特效总开关（默认开；卡顿时可关）</summary>
        public static bool Enabled = true;

        private static readonly Dictionary<string, Sprite[]> _cache = new Dictionary<string, Sprite[]>();

        // v0.21.6 每超能独立特效：超能Id → 专属程序化图元（懒生成，首次播放才建，398 上限）
        private static readonly Dictionary<string, Sprite[]> _prototypeGlyphs = new Dictionary<string, Sprite[]>();

        // 主标签 → 特效池（多个变体；按副标签哈希取用，保证 (主,副) 组合唯一）
        private static readonly Dictionary<PrototypeTag, string[]> _tagPool = new Dictionary<PrototypeTag, string[]>();
        // 家族（大类/小类）→ 氛围特效
        private static readonly Dictionary<string, string> _family = new Dictionary<string, string>();

        static AbilityFx()
        {
            // ---- 攻击标签池（v0.19.13 素材全面回接：12 素材包图检确认接入，意象对位见 VFXSource/FX_CONTENT_MAP.md）----
            // v0.21.42 冰/火标签池禁用火焰/冰块粒子：效果走原版状态机制（burning/frozen）
            // （本池当前仅作引用审计收集，未参与命中播放；仍清空火焰/冰块意象防回接）
            _tagPool[PrototypeTag.Burn]       = new[] { "vfx_smallhit", "magic_spark", "vfx_impact" };
            _tagPool[PrototypeTag.Plasma]     = new[] { "magic_spark2", "magic_spark4", "spx_splatter" };
            _tagPool[PrototypeTag.Frost]      = new[] { "magic_dust", "magic_spark", "vfx_smallhit" };
            _tagPool[PrototypeTag.Frostbite]  = new[] { "vfx_smallhit", "magic_spark4", "magic_dust" };
            _tagPool[PrototypeTag.TimeSlow]   = new[] { "vfx_eldenring", "soul_kong", "magic_spark4" };   // 时间环意象
            _tagPool[PrototypeTag.Stun]       = new[] { "magic_lightning", "vfx_impact", "magic_spark" };
            _tagPool[PrototypeTag.Crit]       = new[] { "vfx_bighit", "magic_spark4", "vfx_smallhit" };   // 暴击=重击大闪（v0.19.8 定，非爆炸）
            _tagPool[PrototypeTag.Telekinesis]= new[] { "soul_kong", "magic_bolt", "vfx_constellation" };
            _tagPool[PrototypeTag.Poison]     = new[] { "bub_toxic", "magic_smoke", "magic_dust" };
            _tagPool[PrototypeTag.Curse]      = new[] { "soul_yin", "magic_darkbolt", "vfx_vortex" };
            _tagPool[PrototypeTag.Fear]       = new[] { "vfx_vortex", "soul_yin", "magic_darkbolt" };
            _tagPool[PrototypeTag.Slow]       = new[] { "magic_dust", "magic_spark4", "vfx_smallhit" };
            _tagPool[PrototypeTag.Lifesteal]  = new[] { "blood_vfx1", "blood_vfx3", "bub_blood" };
            _tagPool[PrototypeTag.Drain]      = new[] { "blood_vfx2", "blood_vfx1", "blood_vfx3" };
            _tagPool[PrototypeTag.Blood]      = new[] { "blood_vfx3", "blood_vfx1", "bub_blood" };
            _tagPool[PrototypeTag.Soul]       = new[] { "vfx_anima", "soul_yang", "magic_darkbolt" };
            _tagPool[PrototypeTag.Heal]       = new[] { "vfx_puffstars", "magic_flash", "bub_green2" };
            _tagPool[PrototypeTag.Chain]      = new[] { "magic_lightning", "magic_bolt", "vfx_elecshield" };
            _tagPool[PrototypeTag.Knockback]  = new[] { "vfx_smallhit", "magic_spark", "vfx_impact" };
            _tagPool[PrototypeTag.Gravity]    = new[] { "vfx_vortex", "soul_kong", "magic_dust" };
            _tagPool[PrototypeTag.Berserk]    = new[] { "blood_vfx1", "blood_vfx3", "spx_explosion" };
            _tagPool[PrototypeTag.Entangle]   = new[] { "vfx_tentacles", "soul_wood", "bub_green1" };
            _tagPool[PrototypeTag.Petrify]    = new[] { "soul_earth", "magic_dust", "vfx_impact" };
            _tagPool[PrototypeTag.Aging]      = new[] { "soul_yin", "magic_darkbolt", "bub_purple" };
            _tagPool[PrototypeTag.Weakness]   = new[] { "magic_darkbolt", "soul_yin", "bub_purple2" };
            _tagPool[PrototypeTag.ArmorBreak] = new[] { "magic_spark", "magic_spark4", "vfx_smallhit" };
            _tagPool[PrototypeTag.Execute]    = new[] { "vfx_explosion2", "spx_explosion", "blood_vfx1" };   // v0.19.7 剔除KABOOM
            _tagPool[PrototypeTag.Sleep]      = new[] { "soul_yin", "magic_spark4", "magic_darkbolt" };
            _tagPool[PrototypeTag.MultiShot]  = new[] { "magic_spark2", "magic_spark4", "spx_splatter" };
            _tagPool[PrototypeTag.HealAlly]   = new[] { "vfx_puffstars", "bub_green1", "magic_flash" };
            _tagPool[PrototypeTag.Summon]     = new[] { "vfx_vortex", "magic_flash", "soul_jin" };
            // ---- 元素细分标签池（v0.19.13：Souls 包十元素专属素材）----
            _tagPool[PrototypeTag.Water]      = new[] { "soul_water", "magic_splash", "bub_water1" };
            _tagPool[PrototypeTag.Wind]       = new[] { "soul_wind", "magic_spark2", "vfx_anima" };
            _tagPool[PrototypeTag.Thunder]    = new[] { "soul_thunder", "magic_lightning", "magic_bolt" };
            _tagPool[PrototypeTag.Earth]      = new[] { "soul_earth", "magic_dust", "vfx_impact" };
            _tagPool[PrototypeTag.Metal]      = new[] { "soul_jin", "magic_spark4", "magic_spark" };
            _tagPool[PrototypeTag.Light]      = new[] { "soul_yang", "magic_flash", "vfx_eldenring" };
            _tagPool[PrototypeTag.Shadow]     = new[] { "soul_yin", "magic_darkbolt", "vfx_vortex" };
            // ---- v0.20.0 6 新机制标签特效池 ----
            _tagPool[PrototypeTag.Aura]       = new[] { "vfx_eldenring", "vfx_powerchords", "magic_flash" };   // 光环=金色环
            _tagPool[PrototypeTag.Mark]       = new[] { "magic_spark4", "vfx_smallhit", "magic_spark" };       // 标记=锐点
            _tagPool[PrototypeTag.ManaDrain]  = new[] { "soul_yin", "magic_darkbolt", "vfx_vortex" };          // 吸能=暗紫夺灵
            _tagPool[PrototypeTag.Buff]       = new[] { "vfx_fastfire", "vfx_magma", "spx_explosion" };        // 强化=赤红增益
            _tagPool[PrototypeTag.Reflect]    = new[] { "magic_spark", "vfx_smallhit", "vfx_impact" };         // 反射=反震
            _tagPool[PrototypeTag.Domain]     = new[] { "vfx_elecshield", "vfx_eldenring", "magic_flash" };    // 领域=结界罩

            // ---- 防守标签池（v0.19.13 全素材，剔除 art_windarc/art_burst/art_holylight/art_woodvine 程序化残留）----
            // v0.19.13b 网格护盾回归：用户澄清从未否决网格盾，问题只在尺寸过大——现统一 0.28 罩全身（与奥术光膜同级）
            _tagPool[PrototypeTag.Shield]         = new[] { "art_arcaneshield", "shield_blue_loop", "shield_green_loop" };
            _tagPool[PrototypeTag.Dodge]          = new[] { "soul_wind", "magic_spark2" };
            _tagPool[PrototypeTag.Illusion]       = new[] { "magic_spark4", "soul_wind" };
            _tagPool[PrototypeTag.Invisibility]   = new[] { "magic_spark2", "soul_yin" };
            _tagPool[PrototypeTag.Teleport]       = new[] { "soul_kong", "vfx_vortex" };
            _tagPool[PrototypeTag.Clone]          = new[] { "vfx_elecshield", "soul_wind" };
            _tagPool[PrototypeTag.Blessing]       = new[] { "vfx_puffstars", "soul_yang" };
            _tagPool[PrototypeTag.Regeneration]   = new[] { "vfx_puffstars", "soul_wood" };
            _tagPool[PrototypeTag.Magnetism]      = new[] { "vfx_elecshield", "magic_bolt", "magic_spark4" };
            _tagPool[PrototypeTag.Vibration]      = new[] { "vfx_smallhit", "vfx_impact" };
            _tagPool[PrototypeTag.Sound]          = new[] { "vfx_powerchords", "vfx_impact", "magic_spark2" };   // v0.19.8 声波=音爆波纹，不是爆炸
            _tagPool[PrototypeTag.Thorns]         = new[] { "magic_spark", "spx_splatter", "vfx_impact" };
            _tagPool[PrototypeTag.ElementResist]  = new[] { "art_arcaneshield", "shield_bw_loop", "shield_blue_loop" };   // 元素抗性=同款淡罩/网格盾（0.28 罩全身）
            _tagPool[PrototypeTag.Cleanse]        = new[] { "magic_spark4", "vfx_puffstars" };

            // ---- 家族氛围（大类/小类 → 特效）----
            // ---- 家族氛围（v0.19.13 全素材，剔除 art_* 程序化残留）----
            _family["元素系/火"] = "vfx_fastfire";     _family["元素系/水"] = "magic_splash";
            _family["元素系/风"] = "soul_wind";        _family["元素系/雷"] = "magic_lightning";
            _family["元素系/冰"] = "magic_ice_a";      _family["元素系/土"] = "magic_dust";
            _family["元素系/木"] = "soul_wood";        _family["元素系/光"] = "soul_yang";
            _family["元素系/暗"] = "soul_yin";
            // ---- v0.20.0 血神系/机械系独立成大分类（自黑暗系/元素系金属迁出）----
            _family["血神系/嗜血"] = "blood_vfx1";     _family["血神系/血蚀"] = "blood_vfx2";
            _family["血神系/血缚"] = "vfx_tentacles";  _family["血神系/血咒"] = "magic_darkbolt";
            _family["机械系/钢铁"] = "magic_spark4";   _family["机械系/电磁"] = "vfx_elecshield";
            _family["机械系/机械"] = "soul_jin";
            _family["光明系/圣光"] = "soul_yang";       _family["光明系/光刃"] = "spx_shock";
            _family["光明系/净化"] = "magic_spark4";    _family["光明系/晨曦"] = "magic_flash";
            _family["黑暗系/暗影"] = "soul_yin";        _family["黑暗系/腐蚀"] = "magic_smoke";
            _family["黑暗系/诅咒"] = "magic_darkbolt";  _family["黑暗系/夜幕"] = "soul_yin";
            _family["生命系/生命"] = "vfx_anima";       _family["生命系/治愈"] = "vfx_puffstars";
            _family["生命系/再生"] = "vfx_puffstars";   _family["生命系/生长"] = "soul_wood";
            _family["生命系/祝福"] = "soul_yang";
            _family["死亡系/亡灵"] = "vfx_bloodimpact"; _family["死亡系/凋零"] = "bub_black";
            _family["死亡系/死亡"] = "vfx_anima";       _family["死亡系/灵魂"] = "vfx_anima";
            _family["死亡系/腐化"] = "soul_yin";
            _family["精神系/催眠"] = "magic_spark4";    _family["精神系/幻象"] = "soul_wind";
            _family["精神系/心灵"] = "vfx_constellation"; _family["精神系/念力"] = "vfx_constellation";
            _family["精神系/意志"] = "vfx_eldenring";   _family["精神系/操控"] = "vfx_constellation";
            _family["精神系/预知"] = "vfx_constellation";
            _family["时空系/时间"] = "magic_spark4";    _family["时空系/空间"] = "soul_kong";
            _family["时空系/次元"] = "vfx_vortex";      _family["时空系/引力"] = "vfx_vortex";
            _family["时空系/速度"] = "magic_spark2";    // v0.19.8 剔除原版等离子尾迹(可能持续残留)
            _family["自然系/动物"] = "vfx_puffstars";   _family["自然系/植物"] = "soul_wood";
            _family["自然系/毒"] = "bub_toxic";         _family["自然系/气象"] = "vfx_elecshield";
            _family["自然系/藤蔓"] = "vfx_tentacles";   _family["自然系/野兽"] = "spx_shock";
            _family["强化系/体魄"] = "vfx_impact";      _family["强化系/能量"] = "vfx_anima";
            // ---- v0.18.99 新体系家族氛围 ----
            _family["兽化系/猛兽"] = "vfx_puffstars";    _family["兽化系/飞禽"] = "soul_wind";
            _family["兽化系/爬行"] = "soul_wood";       _family["兽化系/虫豸"] = "spx_shock";
            _family["兽化系/神兽"] = "vfx_powerchords";
            _family["命运系/命运"] = "vfx_constellation"; _family["命运系/因果"] = "vfx_constellation";
            _family["命运系/气运"] = "vfx_puffstars";    _family["命运系/灾厄"] = "vfx_vortex";
            _family["召唤系/兽灵"] = "vfx_puffstars";    _family["召唤系/元素"] = "magic_lightning";
            _family["召唤系/亡灵"] = "vfx_anima";        _family["召唤系/幻影"] = "soul_wind";
            _family["召唤系/虫潮"] = "spx_shock";        _family["召唤系/巨兽"] = "vfx_tentacles";
            _family["召唤系/圣灵"] = "soul_yang";        _family["召唤系/龙裔"] = "vfx_powerchords";
            _family["召唤系/百鬼"] = "vfx_vortex";
            _family["强化系/力量"] = "vfx_impact";       _family["强化系/速度"] = "magic_spark2";   // v0.19.8 剔除原版等离子尾迹(可能持续残留)
            _family["强化系/防御"] = "art_arcaneshield"; _family["强化系/变形"] = "soul_wind";   // v0.19.5 防御氛围=奥术光膜
        }

        // v0.21.46 移除 Load()：含 Resources.LoadAll<Sprite>("effects/"+id) 原版特效图加载，
        // 且已无调用方（PickTagFx/PickFamilyFx 同步移除）。全模组特效统一走 CombatFxArt 程序化。

        // ============================================================
        // 特效样式（按 id 前缀分组：大/中/小/护盾/气泡）
        // ============================================================
        internal static void Style(string id, out float size, out float life)
        {
            // 尺寸基准：px=1/帧宽 → 世界宽恒等于 size（size 即期望世界宽）。
            // 人类 actor_scale≈0.25 → 单位视觉宽≈0.22~0.28 世界单位（v0.18.91 反编译复核；
            // 奥术护盾 0.24 世界单位=罩全身的标准）。
            // v0.19.4 按超能定位分级（大众认知），v0.19.5 回调防遮挡，v0.19.7 状态泡/命中贴体型：
            //   护盾≈1.1 倍单位宽罩全身（奥术光膜）· 状态泡≈0.8 倍（小泡贴体）· 单体命中≈1.3 倍 · 图元≈1.5 倍
            //   星座≈2 倍（念力星图）· 大爆≈2.2 倍（波及周围）· 领域/结界/威压≈2.5 倍（笼罩四方但半透明贴地，不遮地图）
            if (id == null) { size = 0.4f; life = 0.6f; return; }
            // v0.19.13 Souls 十元素：命中贴体；空间/阳=爆发级
            if (id.StartsWith("soul_"))
            {
                if (id == "soul_kong" || id == "soul_yang") { size = 0.5f; life = 0.6f; return; }
                size = 0.2f; life = 0.5f; return;
            }
            // v0.19.13 Magic Packs 投射弹/魔法分级
            if (id == "magic_bolt" || id == "magic_darkbolt") { size = 0.2f; life = 0.5f; return; }
            if (id == "magic_fireball" || id == "magic_firebomb") { size = 0.22f; life = 0.55f; return; }
            if (id == "magic_lightning") { size = 0.25f; life = 0.5f; return; }
            if (id.StartsWith("magic_ice")) { size = 0.2f; life = 0.5f; return; }
            if (id == "magic_smoke") { size = 0.25f; life = 0.7f; return; }
            if (id == "magic_splash") { size = 0.2f; life = 0.5f; return; }
            if (id.StartsWith("art_"))
            {
                // 奥术光膜护盾（罩全身≈1.1 倍单位宽，持续环绕）；符环=领域环（v0.19.5 回调 0.62）
                if (id == "art_arcaneshield") { size = 0.28f; life = 2.0f; return; }
                if (id == "art_rune") { size = 0.45f; life = 0.8f; return; }
                // 程序化图元兜底尺寸（主池已全素材，仅异常路径）
                if (id.StartsWith("art_glyph_"))
                {
                    if (id == "art_glyph_shield") { size = 0.28f; life = 2.0f; return; }        // 持续护罩
                    if (id == "art_glyph_ghost") { size = 0.32f; life = 0.5f; return; }         // 虚影瞬闪
                    if (id == "art_glyph_pulse") { size = 0.62f; life = 0.8f; return; }         // 领域脉冲
                    size = 0.22f; life = 0.55f; return;                                        // 命中意象贴体（≈0.9 倍单位宽，原版命中 0.1~0.25）
                }
                size = 0.26f; life = 0.55f; return;                                     // v0.21.6.2 定标：≈单位 scale（原版施法特效=stats["scale"]0.25）
            }
            if (id.StartsWith("shield_")) { size = 0.28f; life = 2.0f; return; }      // 兼容旧引用（池已切奥术光膜）
            if (id.StartsWith("bub_")) { size = 0.1f; life = 0.55f; return; }        // v0.19.11 状态泡回调：0.32 倍单位宽（粒子级小光点，贴身不显眼）
            if (id.StartsWith("spx_") || id.StartsWith("magic_spark") || id == "magic_flash"
                || id == "magic_dust" || id == "vfx_impact" || id == "vfx_smallhit"
                || id == "vfx_ditheredfire" || id == "vfx_fastfire" || id == "vfx_bloodimpact"
                || id == "vfx_puffstars" || id == "vfx_elecshield" || id == "vfx_anima")
            {
                size = 0.22f; life = 0.5f; return;                                    // v0.21.6.2 定标：≈0.9 倍单位宽（原版命中 0.1~0.25）
            }
            // v0.19.5 领域级：结界/领域/威压/巨兽（贴地扩散，笼罩≈2.5 倍单位宽，回调防遮挡）
            if (id.StartsWith("vfx_") && (id.Contains("tentacles") || id.Contains("vortex")
                || id.Contains("eldenring") || id.Contains("powerchords")))
            {
                size = 0.45f; life = 0.8f; return;
            }
            // v0.19.5 大爆级：爆炸/震地/重击（波及≈2.2 倍单位宽）
            if (id.StartsWith("vfx_") && (id.Contains("explosion") || id.Contains("kabooms")
                || id.Contains("bighit") || id.Contains("charged") || id.Contains("magma")))
            {
                size = 0.4f; life = 0.7f; return;
            }
            // 星座：念力星图（≈2 倍单位宽）
            if (id.StartsWith("vfx_") && id.Contains("constellation"))
            {
                size = 0.35f; life = 0.6f; return;
            }
            size = 0.25f; life = 0.6f;
        }

        // v0.21.46 移除 PickTagFx/PickFamilyFx：调用已删除的 Load()，且无调用方。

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
