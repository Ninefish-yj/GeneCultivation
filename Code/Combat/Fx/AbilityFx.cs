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
    public static class AbilityFx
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
            // 西幻奥术护盾 0.24 世界单位=罩全身的标准）。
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
        public static void PlayAbilityFx(Actor self, Actor other, PrototypeDef def, bool attack, bool force = false)
        {
            if (!Enabled || def == null || self == null) return;
            // v0.47.0：高倍速下超能演出整体跳过（单次 25~32 个粒子，按命中数放大）
            if (Code.Core.AnnualTickManager.IsHighSpeed) return;
            // v0.26.111：表现层可降级——帧率低时按 PerfGovernor 档位少播/不播（数据层不受影响）
            if (!force && !Code.Core.PerfGovernor.SpawnHitVfx) return;
            if (!attack && !self.isAlive()) return;
            Actor anchor = attack ? (other != null && other.isAlive() ? other : self) : self;
            Vector2 pos = FlyAnchor(anchor);
            if (World.world == null || World.world.GetTileSimple((int)pos.x, (int)pos.y) == null) return;
            if (!force && UnityEngine.Random.value > 0.5f) return;   // 50% 出镜率

            float scale = UnitScale(anchor);
            // v0.26.81：超能特效尺寸跟随境界「作用范围」放大——低阶小而精、高阶大而压迫；
            // 上限 1.8 倍（再大就遮视野）；命中爆本身已有自己的 tierScale，避免二次放大
            int fxTier = Code.Data.CultivationData.GetRealmTier(self);
            float rangeScale = Mathf.Clamp(1f + (fxTier - 1) * 0.06f, 1f, 1.8f);
            float scaleArea = scale * rangeScale;
            Color tint = DeriveTint(def, self);   // v0.18.92 超能专属派生色（基准标签色×超能id哈希）

            // v0.27.17 海水蒸发（用户反馈"你怎么不会蒸发海水"）：命中水面（液体地块）时附加蒸发演出
            // ——蒸汽腾起 + 白雾环 + 水面白化沸腾，程序化图元零素材成本
            try
            {
                WorldTile gTile = World.world.GetTileSimple((int)pos.x, (int)pos.y);
                if (gTile != null && gTile.Type != null && gTile.Type.liquid)
                {
                    SpawnWaterEvaporate(pos, scale, tint);
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] liquid: " + dsEx.Message); }

            if (attack)
            {
                // ---- 攻击：v0.21.27 超能级规格分发（每超能专属形态×特效类型）----
                // Kind: 0爆发 1投射 2领域 3召唤 4附着 5强化（攻击时强化也按爆发表现）
                AbilityFxSpec spec = LookupSpec(def);
                int gIdx = spec != null ? spec.GlyphIdx : -1;
                Sprite[] glyph = PrototypeFramesFor(def, gIdx);
                int seed = StableSeed(def.Id);
                int kind = spec != null ? spec.Kind : 0;
                // v0.25.83 高品阶分级（冲击环/大场面/尺寸放大共用）
                int hitTier = Code.Data.CultivationData.GetRealmTier(self);
                if (glyph != null)
                {
                    if (kind == 1)
                    {
                        SpawnProjectile(def, FlyAnchor(self), pos, scaleArea, tint);
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                    else if (kind == 2)
                    {
                        SpawnField(glyph, pos, scaleArea, tint, seed);
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                    else if (kind == 3)
                    {
                        SpawnSummon(glyph, pos, scaleArea, tint, seed);
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                    else if (kind == 4)
                    {
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                        SpawnAttach(glyph, anchor, scaleArea, tint, seed);
                    }
                    else
                    {
                        SpawnGlyphBurst(glyph, pos, scale, tint, seed, kind, hitTier);
                    }
                }

                // v0.27.29 超能流派印记：命中脚下短暂浮现专属形态印记（每超能形态唯一，派生色，
                // 与浮光膜同源但铺在地面、随命中一闪——超能单位区别于修炼流的独特标识）
                try
                {
                    if (glyph != null && glyph.Length > 0)
                    {
                        float iw = glyph[0].rect.width;
                        float ipx = iw > 0f ? 1f / iw : 1f / 128f;
                        var imprint = CombatFxCore.Spawn(glyph, pos, ipx, 0.9f, FxLayer.Ground, 9);
                        if (imprint != null)
                        {
                            imprint.Sized(scaleArea * 1.6f, scaleArea * 1.6f);
                            imprint.Color(tint, new Color(tint.r, tint.g, tint.b, 0f));
                            imprint.Spin = 25f;                     // 印记成形旋转
                        }
                    }
                }
                catch (System.Exception dsExImprint) { Code.Core.DSDebug.Verbose("[AbilityFx] 流派印记: " + dsExImprint.Message); }

                // v0.25.83：命中冲击环降频——专属形态已足够辨识，环仅作点缀
                // （轻击约 45% 出环，7 阶+ 必出保打击感），解决"满屏圈圈"观感。
                bool showRing = hitTier >= 7 || UnityEngine.Random.value <= 0.45f;
                if (showRing)
                {
                    // 命中冲击环（扩张淡出，贴合目标体型，细环不遮视野）
                    var ring = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos, 0.09f, 0.35f, FxLayer.Top, 30);
                    if (ring != null)
                    {
                        // v0.18.91：命中冲击环按帧宽归一化（世界宽=px×帧宽×size，px=0.09/帧宽17→1.53×size），
                        // 目标 0.9→0.35 世界单位（≈1.5 倍单位宽扩散），原 1.7 世界单位偏大
                        // v0.18.92：环色跟随超能专属派生色
                        ring.Color(new Color(tint.r, tint.g, tint.b, 0.85f), new Color(tint.r, tint.g, tint.b, 0f))
                            .Sized(0.59f * scale, 0.23f * scale);
                    }
                }
                // v0.25.84 顶级大场面分级：7 阶+ 爆裂环阵 / 10 阶+ 光柱星爆——
                // 让"大场面式"震撼演出在可玩战斗中可见（原 11+/13+ 才触发，普通战斗看不到）
                if (hitTier >= 10)
                {
                    SpawnHeavenBlast(pos, scaleArea, tint, hitTier);
                }
                else if (hitTier >= 7)
                {
                    SpawnRingBurst(pos, scaleArea, tint, hitTier);
                }
                // v0.21.7 高品阶大招电影化（登神 11+ / 真神 13+）：短击停 + 慢动作 + 全屏爆炸波
                // 纯表现层（HitStop/SlowMo/Shock 扩散环），不碰原版 AI；对应"神级对轰撕裂大地"世界观
                if (hitTier >= 13)
                {
                    CombatFxHitStop.Request(pos, 0.08f);                      // 真神命中：更长击停
                    CombatFxCinema.SlowMo(0.4f, 0.22f);                       // 慢动作 0.4×
                    SpawnShockWave(pos, scaleArea * 6f, tint);                    // 全屏爆炸波（掀地级）
                }
                else if (hitTier >= 11)
                {
                    CombatFxHitStop.Request(pos, 0.05f);
                    CombatFxCinema.SlowMo(0.55f, 0.14f);
                    SpawnShockWave(pos, scaleArea * 3.6f, tint);
                }
                // v0.21.1 地图融合：攻击命中后按超能标签铺贴地持续域 + 分级地形响应
                // （不再"所有特效都只是砸过去"；火→地面起火、冰→地面结霜、雷→劈焦大地、
                //   登神+真实炸坑/岩浆、超神命中"陆地打没"，复用 DSTerrainDestruction 分级破坏）
                try { if (def != null) CombatMapFx.OnHit(self, pos, def.MainTag, def.SubTag, def); }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatMapFx] " + dsEx.Message); }
            }
            else
            {
                // ---- 防守：超能专属程序化护盾环 + Buff 特效（v0.21.27 按超能规格）----
                AbilityFxSpec spec = LookupSpec(def);
                int gIdx = spec != null ? spec.GlyphIdx : -1;
                Sprite[] glyph = PrototypeFramesFor(def, gIdx);
                int seed = StableSeed(def.Id);
                if (glyph != null)
                {
                    var g = CombatFxCore.Spawn(glyph, pos + new Vector2(0f, 0.17f * scale),
                        1f / 64f, 0.35f, FxLayer.Over, 22);
                    if (g != null)
                    {
                        g.Sized(0.2f * scale, 0.26f * scale);         // 微扩散环（0.8~1 倍单位宽）
                        g.Spin = ((seed % 2 == 0) ? 1f : -1f) * 0.9f;  // 慢转 51°/s
                        g.Color(new Color(tint.r, tint.g, tint.b, 0.5f), new Color(tint.r, tint.g, tint.b, 0f));
                    }
                    // v0.21.27 强化/Buff 超能（治愈/护盾/狂化…）防守时上浮专属粒子——语义可辨
                    if (spec != null && spec.Kind == 5) SpawnBuff(glyph, self, scale, tint, seed);
                }
            }

            // 家族氛围层：v0.21.24 停用（元素系/冰=magic_ice_a、火=vfx_fastfire 等家族素材
            // 让"好多超能都用大冰块大火焰"——同系超能防守时叠同一个大素材。
            // 防守观感统一由超能专属图元弱环承担，不再叠家族大素材。）
        }

        /// <summary>单位体型缩放系数（ActorSize 0-17 / 13，Human=1.0，下限 0.3 防虫级过小）</summary>
        internal static float UnitScale(Actor a)
        {
            if (a == null || a.asset == null) return 1f;
            return Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
        }

        // ================================================================
        // v0.21.6 每超能独立特效核心：超能专属程序化图元
        // 主形态 = MainTag 意象，副形态 = SubTag 点缀，seed = 超能Id 稳定哈希，
        // 颜色 = DeriveTint（标签基准色×Id 哈希）。同标签超能靠 seed 形变+副形态+色区分，
        // 398 超能每超能唯一。懒生成 + 缓存，首次播放才建纹理（非每帧）。
        // ================================================================

        /// <summary>取超能专属图元（懒生成+缓存；失败返回 null 走素材兜底）。</summary>
        /// <summary>每超能独立帧动画序列（v0.21.6.4）。
        /// 原单帧图元 → 由 CombatFxArt.GlyphFrames 生成 5 帧真·动画序列
        /// （呼吸缩放+摆动+旋转漂移，seed 定节奏），懒生成 + 512 LRU 缓存。
        /// 命中/投射命中播帧序列（CombatFxCore Fps=15 自动），不再是"一张图"。</summary>
        private static Sprite[] PrototypeFramesFor(PrototypeDef def, int overrideGlyphIdx = -1)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return null;
            // v0.21.27 超能级规格：spec.GlyphIdx 覆盖小类形态（每超能形态可不同）
            string key = overrideGlyphIdx >= 0 ? def.Id + "#" + overrideGlyphIdx : def.Id;
            if (_prototypeGlyphs.TryGetValue(key, out var cached)) return cached;
            try
            {
                CombatFxArt.EnsureInit();
                int seed = StableSeed(def.Id);
                // v0.21.24 小类语义优先定形态（火衣出火苗/冰封出冰晶/死亡宣告出骨镰），
                // 小类未命中（抽象小类）回退主标签索引；超能级规格覆盖优先
                int mainIdx = overrideGlyphIdx >= 0 ? overrideGlyphIdx : SubCategoryGlyphIndex(def.SubCategory);
                if (overrideGlyphIdx < 0 && mainIdx < 0) mainIdx = TagGlyphIndex(def.MainTag);
                int subIdx = def.SubTag == def.MainTag ? -1 : TagGlyphIndex(def.SubTag);   // 副标签同主标签不重复叠加
                // v0.21.8 形态演化帧（生长→峰值→爆散→有序消散），程序化多帧形态动画
                var frames = CombatFxArt.MakePrototypeFrames(seed, mainIdx, subIdx, def.Tier);
                if (frames == null) return null;
                if (_prototypeGlyphs.Count > 1024) _prototypeGlyphs.Clear();   // 防膨胀（超能级形态翻倍，1024 清重建）
                _prototypeGlyphs[key] = frames;
                return frames;
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[AbilityFx] glyph " + def.Id + ": " + dsEx.Message);
                return null;
            }
        }

        /// <summary>查超能级特效规格（v0.21.27）；无则 null → 回退小类/标签形态。</summary>
        private static AbilityFxSpec LookupSpec(PrototypeDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.Id)) return null;
            AbilityFxSpec spec;
            if (AbilityFxSpecs.All.TryGetValue(def.Id, out spec)) return spec;
            return null;
        }

        /// <summary>超能 Id 稳定哈希（与 DeriveTint 同一算法，保证色/形同源）。</summary>
        internal static int StableSeed(string id)
        {
            unchecked
            {
                int h = 17;
                foreach (char ch in id) h = h * 31 + ch;
                return h < 0 ? -h : h;
            }
        }

        /// <summary>标签 → 形态库索引（主/副形态分发）。</summary>
        internal static int TagGlyphIndex(PrototypeTag tag)
        {
            switch (tag)
            {
                case PrototypeTag.Burn:
                case PrototypeTag.Plasma:
                case PrototypeTag.Berserk: return 20;   // v0.21.42 禁用火苗形态整图：效果走原版 burning 状态机制
                case PrototypeTag.Frost:
                case PrototypeTag.Frostbite:
                case PrototypeTag.Slow: return 22;      // v0.21.42 禁用冰晶形态整图：效果走原版 frozen 状态机制
                case PrototypeTag.TimeSlow: return 14; // 沙漏（v0.21.15 时缓=时间意象，不再用冰晶）
                case PrototypeTag.Thunder:
                case PrototypeTag.Chain:
                case PrototypeTag.Magnetism:
                case PrototypeTag.Stun: return 2;       // Z 闪电
                case PrototypeTag.Wind:
                case PrototypeTag.MultiShot:
                case PrototypeTag.Crit: return 3;       // 风刃
                case PrototypeTag.Water: return 4;      // 波纹
                case PrototypeTag.Earth:
                case PrototypeTag.Petrify: return 5;    // 岩
                case PrototypeTag.Metal:
                case PrototypeTag.ArmorBreak: return 6; // 冷刃
                case PrototypeTag.Light:
                case PrototypeTag.Cleanse:
                case PrototypeTag.Blessing:
                case PrototypeTag.Aura: return 7;       // 光芒星
                case PrototypeTag.Shadow:
                case PrototypeTag.Curse:
                case PrototypeTag.Fear:
                case PrototypeTag.Aging:
                case PrototypeTag.Weakness: return 8;   // 暗弧瞳
                case PrototypeTag.Blood:
                case PrototypeTag.Lifesteal:
                case PrototypeTag.Drain:
                case PrototypeTag.ManaDrain: return 9;  // 血滴
                case PrototypeTag.Execute:
                case PrototypeTag.Soul: return 10;      // 骨镰
                case PrototypeTag.Heal:
                case PrototypeTag.HealAlly:
                case PrototypeTag.Regeneration: return 11; // 心
                case PrototypeTag.Telekinesis:
                case PrototypeTag.Illusion: return 12;  // 眼瞳
                case PrototypeTag.Summon: return 13;    // 爪印
                case PrototypeTag.Sleep: return 15;     // 月牙
                case PrototypeTag.Poison: return 16;    // 毒滴
                case PrototypeTag.Entangle: return 24;  // 藤蔓
                case PrototypeTag.Knockback:
                case PrototypeTag.Gravity:
                case PrototypeTag.Vibration:
                case PrototypeTag.Sound: return 22;     // 冲击双环
                case PrototypeTag.Shield:
                case PrototypeTag.Reflect:
                case PrototypeTag.ElementResist: return 23; // 盾
                case PrototypeTag.Dodge:
                case PrototypeTag.Invisibility:
                case PrototypeTag.Clone: return 22;     // 虚影环
                case PrototypeTag.Teleport: return 3;  // 风刃三斜（v0.21.15 瞬移=空间撕裂感）
                case PrototypeTag.Domain:
                case PrototypeTag.Mark: return 21;      // 符环
                case PrototypeTag.Thorns: return 22;    // 反弹环
                default: return 20;                     // 星芒兜底
            }
        }

        // v0.21.46 移除 ReferencedFxIds()：原版素材审计已无意义（全模组零特效图）。

        /// <summary>小类 → 形态库索引（v0.21.24 语义优先）。
        /// 修复系统性根因：原形态跟主标签走——火衣(主=Regeneration)命中爆出心形、
        /// 冰封(主=Stun)出闪电、死亡宣告(主=Telekinesis)出眼瞳，观感与名字语义不符。
        /// 现按小类（火/冰/雷/…）优先定形态：火衣出火苗、冰封出冰晶、死亡宣告出骨镰；
        /// 小类未命中（如"体魄/意志"等抽象小类）回退主标签索引。</summary>
        internal static int SubCategoryGlyphIndex(string sub)
        {
            if (string.IsNullOrEmpty(sub)) return -1;
            switch (sub)
            {
                case "火": case "炎": case "焚":                     return 20;  // v0.21.44 禁用火苗整图(0)：效果走原版 burning 状态机制
                case "冰": case "霜": case "寒": case "雪": case "冻": return 22;  // v0.21.44 禁用冰晶整图(1)：效果走原版 frozen 状态机制
                case "雷": case "电": case "霆": case "电磁":          return 2;   // Z 闪电
                case "风": case "疾": case "飓": case "气象":          return 3;   // 风刃
                case "水": case "潮": case "海": case "洪":           return 4;   // 波纹
                case "土": case "岩": case "山": case "石": case "地": return 5;   // 岩
                case "金": case "钢铁": case "金属": case "刃":        return 6;   // 冷刃
                case "光": case "圣光": case "晨曦": case "净化":
                case "光刃":                                          return 7;   // 光芒星
                case "暗": case "暗影": case "夜幕": case "影":
                case "幻影":                                          return 8;   // 暗弧瞳
                case "血": case "血咒": case "嗜血": case "血缚":
                case "血蚀":                                          return 9;   // 血滴
                case "死亡": case "亡灵": case "凋零": case "腐化":
                case "灾厄": case "百鬼": case "恶魔":                 return 10;  // 骨镰
                case "治愈": case "生命": case "再生": case "祝福":
                case "圣灵":                                          return 11;  // 心
                case "心灵": case "念力": case "精神": case "操控":
                case "记忆": case "情绪":                              return 12;  // 眼瞳
                case "召唤": case "猛兽": case "神兽": case "野兽":
                case "飞禽": case "爬行": case "虫豸": case "动物":
                case "兽灵": case "巨兽": case "虫潮":     return 13;  // 爪印
                case "龙裔":                                   return 26;  // v0.25.84 龙影（龙裔专属）
                case "时间": case "时空": case "空间": case "次元":
                case "引力": case "速度":                              return 14;  // 沙漏
                case "睡眠": case "梦境": case "催眠":                 return 15;  // 月牙
                case "毒": case "腐蚀":                                return 16;  // 毒滴
                case "木": case "藤蔓": case "植物": case "生长":       return 24;  // 藤蔓
                case "命运": case "因果": case "气运": case "预知":     return 21;  // 符环（命运符文）
                default:                                              return -1;  // 未命中→回退主标签
            }
        }

        /// <summary>命中附着（v0.21.27 Kind=4）：命中后目标身上挂超能形态环 1.2s 循环——
        /// 御木缠绕/冰封冻结/诅咒噬魂/狼群吸血等"效果持续"的视觉，不再一闪而过。</summary>
        private static void SpawnAttach(Sprite[] glyph, Actor target, float scale, Color tint, int seed)
        {
            try
            {
                if (target == null || !target.isAlive()) return;
                var p = CombatFxCore.Spawn(glyph,
                    target.current_position + new Vector2(0f, 0.17f * scale),
                    1f / 64f, 1.2f, FxLayer.Top, 26);
                if (p == null) return;
                p.FollowActor = target;
                p.FollowOffset = new Vector2(0f, 0.17f * scale);
                p.Loop = true;   // 状态持续期间环绕
                p.Sized(0.15f * scale, 0.19f * scale);
                p.Spin = ((seed % 2 == 0) ? 1f : -1f) * (1.1f + (seed % 3) * 0.3f);
                p.Color(new Color(tint.r, tint.g, tint.b, 0.75f), new Color(tint.r, tint.g, tint.b, 0f));
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] attach: " + dsEx.Message); }
        }

        /// <summary>贴地领域展开（v0.21.27 Kind=2）：大扩散环 + 超能形态中心 + 二次冲击——
        /// 领域/结界/火海/雷云/重力场等"区域型"超能的贴地场感（地形响应走 CombatMapFx）。</summary>
        private static void SpawnField(Sprite[] glyph, Vector2 pos, float scale, Color tint, int seed)
        {
            try
            {
                Vector2 center = pos + new Vector2(0f, 0.06f * scale);
                // 中心形态（贴地，弱光）
                var core = CombatFxCore.Spawn(glyph, center, 1f / 64f, 0.8f, FxLayer.Behind, 24);
                if (core != null)
                {
                    core.Sized(0.34f * scale, 0.3f * scale);
                    core.Spin = ((seed % 2 == 0) ? 1f : -1f) * 0.6f;
                    core.Color(new Color(tint.r, tint.g, tint.b, 0.45f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // 扩散环（领域边界，缓慢放大）
                var ring = CombatFxCore.Spawn(CombatFxArt.Rings[seed % CombatFxArt.Rings.Length],
                    center, 1f / 64f, 1.0f, FxLayer.Over, 28);
                if (ring != null)
                {
                    ring.Sized(0.3f * scale, 1.3f * scale);
                    ring.Color(new Color(tint.r, tint.g, tint.b, 0.6f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // v0.27.16 领域法阵外层：反旋符文环（与主扩散环反旋，双层领域感）
                var deco = CombatFxCore.Spawn(CombatFxArt.RuneRing, center, 1f / 64f, 0.9f, FxLayer.Over, 26);
                if (deco != null)
                {
                    deco.Sized(1.1f * scale, 1.1f * scale);
                    deco.Spin = -0.5f;
                    deco.Color(new Color(1f, 1f, 1f, 0.42f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // 贴地星点（区域内能量涌动）
                for (int i = 0; i < 5; i++)
                {
                    float ang = i * Mathf.PI * 2f / 5f + (seed % 7) * 0.15f;
                    float dist = (0.35f + (seed + i * 11) % 5 * 0.07f) * scale;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist,
                        1f / 64f, 0.6f, FxLayer.Over, 27);
                    if (st != null)
                    {
                        st.Sized(0.08f * scale, 0.08f * scale);
                        st.Color(new Color(tint.r, tint.g, tint.b, 0.7f), new Color(tint.r, tint.g, tint.b, 0f));
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] field: " + dsEx.Message); }
        }

        /// <summary>召唤展开（v0.21.27 Kind=3）：旋转召唤环 + 中心形态浮现 + 上浮星尘——
        /// 召唤/唤灵/傀儡/兽群等"从虚空中来"的观感。</summary>
        private static void SpawnSummon(Sprite[] glyph, Vector2 pos, float scale, Color tint, int seed)
        {
            try
            {
                Vector2 center = pos + new Vector2(0f, 0.08f * scale);
                // 召唤环（双环反向旋转）
                for (int r = 0; r < 2; r++)
                {
                    var rg = CombatFxCore.Spawn(CombatFxArt.Rings[(seed + r) % CombatFxArt.Rings.Length],
                        center, 1f / 64f, 0.7f, FxLayer.Over, 28 + r);
                    if (rg != null)
                    {
                        rg.Sized((0.24f + r * 0.08f) * scale, (0.24f + r * 0.08f) * scale);
                        rg.Spin = (r == 0 ? 1f : -1f) * (1.6f + (seed % 3) * 0.4f);
                        rg.Color(new Color(tint.r, tint.g, tint.b, 0.65f), new Color(tint.r, tint.g, tint.b, 0f));
                    }
                }
                // 中心浮现形态（由小变大）
                var core = CombatFxCore.Spawn(glyph, center, 1f / 64f, 0.6f, FxLayer.Top, 30);
                if (core != null)
                {
                    core.Sized(0.12f * scale, 0.22f * scale);
                    core.Spin = ((seed % 2 == 0) ? 1f : -1f) * 0.8f;
                    core.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // 上浮星尘（召唤物升起的能量）
                for (int i = 0; i < 4; i++)
                {
                    float ang = ((seed + i * 29) % 360) * Mathf.Deg2Rad;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center, 1f / 64f, 0.5f, FxLayer.Over, 29);
                    if (st == null) continue;
                    st.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (0.35f * scale);
                    st.Sized(0.06f * scale, 0.06f * scale);
                    st.Color(new Color(tint.r, tint.g, tint.b, 0.8f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] summon: " + dsEx.Message); }
        }

        /// <summary>强化/Buff 特效（v0.21.27 Kind=5 防守）：自身光环 + 上浮专属粒子——
        /// 治愈/护盾/狂化/再生/净化等增益超能的"能量灌注自身"观感。</summary>
        private static void SpawnBuff(Sprite[] glyph, Actor self, float scale, Color tint, int seed)
        {
            try
            {
                if (self == null || !self.isAlive()) return;
                Vector2 center = FlyAnchor(self) + new Vector2(0f, 0.17f * scale);
                for (int i = 0; i < 6; i++)
                {
                    float ang = ((seed + i * 53) % 360) * Mathf.Deg2Rad;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center, 1f / 64f, 0.5f, FxLayer.Top, 26);
                    if (st == null) continue;
                    st.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (0.4f * scale);
                    st.Sized(0.06f * scale, 0.06f * scale);
                    st.Color(new Color(tint.r, tint.g, tint.b, 0.85f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] buff: " + dsEx.Message); }
        }

        /// <summary>专属图元命中爆（真·粒子爆，非贴图）。
        /// v0.21.6.2 用户验收"这就是贴图"——单帧整图扩散+旋转观感仍是"一张图"，
        /// 重做为：中心核心闪光（0.14s）+ 8~10 片同形态碎片八方飞散（Vel 径向外抛 +
        /// Spin 高速自旋 + 尺寸收缩 + 专属色淡出）——"超能形态炸开成碎屑"的粒子爆，
        /// 命中处不再存在可辨认的整张图。</summary>
        private static void SpawnGlyphBurst(Sprite[] glyph, Vector2 pos, float scale, Color tint, int seed, int kind = 0, int tier = 0)
        {
            try
            {
                // v0.21.22 超能语义差异化：seed 派生「尺寸系数 + 爆发风格」——
                // 同标签超能（20 个火系等）命中爆尺寸/密度不同：业火=狂放猛爆、星火=收敛小爆，
                // 每个超能攻击瞬间形态可辨，不再"20 个火系一个样"
                float sizeVar = 0.8f + (seed % 4) * 0.175f;   // 4 档：0.8 / 0.975 / 1.15 / 1.325
                int style = seed % 3;                        // 0=狂放(碎片多) 1=扩散(环大) 2=锐利(线长)
                // v0.25.84 花里胡哨：演出尺寸随阶位分级放大（1 阶 1.0 → 13 阶 1.65），
                // 高品阶命中爆明显更大更有压迫感（"大场面"的基础）
                float tierScale = 1f + Mathf.Min(0.65f, tier * 0.05f);
                Vector2 center = pos + new Vector2(0f, 0.08f * scale);
                // ================================================================
                // v0.21.14 五层命中爆（打击感层次）：
                //   白闪冲击帧 → Burst 爆星 → 超能核心 → 小星飞散 → 冲击环 → 碎片+火花+速度线
                // 零素材、全程序化；观感密度从 3 层升到 7 层，命中瞬间有"爆开"的力度
                // ================================================================
                // ① 白闪冲击帧：命中瞬间全白高亮（0.07s，闪点不构成贴图）
                var flash = CombatFxCore.Spawn(CombatFxArt.White, center, 1f / 64f, 0.07f, FxLayer.Top, 40);
                if (flash != null)
                {
                    flash.Sized(0.2f * scale * tierScale, 0.05f * scale * tierScale);
                    flash.Color(new Color(1f, 1f, 1f, 0.95f), new Color(1f, 1f, 1f, 0f));
                }
                // ② Burst 爆星：标志性爆星元素（大而短，白→专属色）
                var burst = CombatFxCore.Spawn(CombatFxArt.Burst, center, 1f / 64f, 0.3f, FxLayer.Over, 38);
                if (burst != null)
                {
                    burst.Sized(0.34f * scale * sizeVar * tierScale, 0.12f * scale * sizeVar * tierScale);
                    burst.Spin = ((seed % 2 == 0) ? 1f : -1f) * (2.2f + (seed % 3) * 0.4f);
                    burst.Color(new Color(1f, 1f, 1f, 0.95f),
                                new Color(tint.r, tint.g, tint.b, 0.6f),
                                new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ③ 超能核心 · 程序化帧动画（v0.21.29 恢复，多帧演化非贴图）
                //    —— glyph 是多帧数组（5 帧：62%生长→100%峰值→122%爆散→抖动消散），
                //       CombatFxCore.Spawn(frames) 自动 15fps 逐帧播放 = 真·逐帧动画
                //       （px.ToSprite 通道，零素材零额度）。
                //    —— v0.21.25 移除的是"单帧整图贴 0.45s"（贴图感根源）；多帧动画核心才是
                //       用户要的"每超能专属帧动画"。尺寸 0.5×scale≈0.45 世界宽（贴合目标体型，
                //       同原版素材级，不是大冰块）。Kind 差异化节奏：
                //       0 爆发=标准快散 0.4s；2 领域=慢扩 0.55s 且更淡；4 附着=渗入贴体 0.5s 更小。
                float coreLife = kind == 2 ? 0.55f : (kind == 4 ? 0.5f : 0.4f);
                float coreW = (kind == 4 ? 0.42f : 0.5f) * scale * sizeVar * tierScale;
                float coreH = coreW;
                var core = CombatFxCore.Spawn(glyph, center, 1f / 64f, coreLife, FxLayer.Top, 39);
                if (core != null)
                {
                    core.Sized(coreW, coreH);
                    core.Spin = ((seed % 2 == 0) ? 1f : -1f) * (0.6f + (seed % 3) * 0.25f);  // 缓旋（动画内旋）
                    float coreAlpha = kind == 2 ? 0.5f : 0.9f;
                    core.Color(new Color(tint.r, tint.g, tint.b, coreAlpha),
                               new Color(tint.r, tint.g, tint.b, 0f));
                }
                // v0.25.84 花哨复合装饰：核心外圈旋转符文环 + 双星芒（复杂图案）
                var decoRing = CombatFxCore.Spawn(CombatFxArt.RuneRing, center, 1f / 64f, 0.42f, FxLayer.Top, 30);
                if (decoRing != null)
                {
                    decoRing.Sized(0.78f * scale * tierScale, 0.78f * scale * tierScale);
                    decoRing.Spin = ((seed % 2 == 0) ? 1f : -1f) * (1.6f + (seed % 3) * 0.5f);
                    decoRing.Color(new Color(1f, 1f, 1f, 0.55f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                var decoStar = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                    center, 1f / 64f, 0.4f, FxLayer.Top, 32);
                if (decoStar != null)
                {
                    decoStar.Sized(0.1f * scale * tierScale, 0.05f * scale * tierScale);
                    decoStar.Spin = 3f;
                    decoStar.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0.5f));
                }
                // ④ 小星飞散：HitStars 4~6 颗随机方向（短命点缀）
                int stars = 4 + (seed % 3);
                for (int i = 0; i < stars; i++)
                {
                    float ang = ((seed + i * 13) % 360) * Mathf.Deg2Rad;
                    float spd = (0.7f + (seed % 4) * 0.12f) * scale;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center, 1f / 64f, 0.3f, FxLayer.Top, 34);
                    if (st == null) continue;
                    st.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd;
                    st.Spin = ((i % 2 == 0) ? 1f : -1f) * (3f + (seed % 4) * 0.5f);
                    st.Sized(0.07f * scale, 0.015f * scale);
                    st.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ⑤ 冲击环：1 环向外扩散（Sized 0.28→0.75×scale，白→专属色淡出）
                var ring = CombatFxCore.Spawn(CombatFxArt.Rings[seed % CombatFxArt.Rings.Length],
                    center, 1f / 64f, 0.32f, FxLayer.Over, 30);
                if (ring != null)
                {
                    // v0.21.22 扩散型（style 1）：环向外张更大，同标签超能里"领域感"差异
                    float ringOut = style == 1 ? 1.05f : 0.75f;
                    ring.Sized(0.28f * scale, ringOut * scale);
                    ring.Color(new Color(1f, 1f, 1f, 0.7f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ⑥ 碎片溅射：8~10 片同形态小图元向八方飞散（粒子爆主体，加大 0.06→0.08）
                // v0.21.22 狂放型（style 0）：碎片更多更远（猛爆观感）
                int shards = (style == 0 ? 12 : 8) + (seed % 3);
                for (int i = 0; i < shards; i++)
                {
                    float ang = i * Mathf.PI * 2f / shards + ((seed % 7) * 0.13f);
                    float speed = (0.5f + ((seed + i * 3) % 5) * 0.09f) * scale;
                    var s = CombatFxCore.Spawn(glyph, center, 1f / 64f, 0.4f, FxLayer.Top, 33);
                    if (s == null) continue;
                    s.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * speed;
                    s.Spin = ((i % 2 == 0) ? 1f : -1f) * (1.8f + (seed % 5) * 0.3f);
                    s.Sized(0.08f * scale, 0.015f * scale);
                    s.Color(new Color(tint.r, tint.g, tint.b, 0.85f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ⑦ 火花点缀 + 速度线：热感粒子四散；2 条短刃向随机方向拉长（冲击拖尾）
                SpawnHitSparks(center, scale, tint, seed);
                for (int li = 0; li < 2; li++)
                {
                    float ang = ((seed + 41 + li * 97) % 360) * Mathf.Deg2Rad;
                    var ln = CombatFxCore.Spawn(CombatFxArt.Slash, center, 1f / 64f, 0.22f, FxLayer.Over, 31);
                    if (ln == null) continue;
                    ln.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (0.9f * scale);
                    ln.Spin = ang;
                    // v0.21.22 锐利型（style 2）：斩击线更长（锋锐观感）
                    ln.Sized((style == 2 ? 0.8f : 0.55f) * scale, 0.18f * scale);
                    ln.Color(new Color(1f, 1f, 1f, 0.85f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] glyph burst: " + dsEx.Message); }
        }

        /// <summary>全屏爆炸波：大扩散冲击环（登神+大招电影化）。
        /// Shocks[0] 帧宽 64，世界宽 = px×64×size；px 取 1/64 → 宽 = size 世界单位。
        /// 真神 6×scale≈2.6 世界单位、登神 3.6×scale≈1.6，明显大于命中环(0.35)的"掀地"级演出。</summary>
        /// <summary>v0.25.84 顶级·爆裂环阵（7 阶+）：双环扩散 + 8 星爆 + 速度线雨。</summary>
        private static void SpawnRingBurst(Vector2 pos, float scale, Color tint, int tier)
        {
            try
            {
                Vector2 c = pos + new Vector2(0f, 0.08f * scale);
                // v0.27.17 程序化爆点法阵：瞬时展开（0.22s 一闪，Sized 放大），替代 v0.27.16 觉醒级持续法阵（性能重）；
                // 觉醒时刻已轻量化，此复杂四层图案仅作战斗大招瞬时爆点（大场面爆点程序化特效）
                var arr = CombatFxCore.Spawn(CombatFxArt.MegaBurst, c, 1f / 128f, 0.22f, FxLayer.Over, 30);
                if (arr != null)
                {
                    arr.Sized(1.5f * scale, 1.5f * scale);          // 爆点法阵直径≈1.5×单位宽（瞬时放大展开）
                    arr.Spin = 0f;                                  // 瞬时不持续自旋（省性能）
                    arr.Color(new Color(1f, 1f, 1f, 0.95f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                for (int r = 0; r < 2; r++)
                {
                    var ring = CombatFxCore.Spawn(CombatFxArt.Rings[r % CombatFxArt.Rings.Length],
                        c, 1f / 64f, 0.45f + r * 0.12f, FxLayer.Over, 29);
                    if (ring == null) continue;
                    ring.Sized((0.9f + r * 0.55f) * scale, (0.32f + r * 0.16f) * scale);
                    ring.Color(new Color(1f, 1f, 1f, 0.8f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI * 2f / 8f + ((StableSeed("rb" + i) % 360) * Mathf.Deg2Rad);
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[i % CombatFxArt.HitStars.Length],
                        c, 1f / 64f, 0.5f, FxLayer.Top, 40);
                    if (st == null) continue;
                    st.Sized(0.07f * scale, 0.03f * scale);
                    st.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (3f + tier * 0.3f), 0f, 2f, 0f);
                    st.Color(tint);
                }
                for (int i = 0; i < 4; i++)
                {
                    float ang = ((StableSeed("rl" + i) % 360) * Mathf.Deg2Rad);
                    var ln = CombatFxCore.Spawn(CombatFxArt.Slash, c, 1f / 64f, 0.25f, FxLayer.Over, 31);
                    if (ln == null) continue;
                    ln.Sized(0.5f * scale, 0.02f * scale);
                    ln.Rot = ang * Mathf.Rad2Deg;
                    ln.Color(new Color(1f, 1f, 1f, 0.7f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] RingBurst: " + dsEx.Message); }
        }

        /// <summary>v0.25.84 顶级·光柱星爆（10 阶+）：冲天光柱 + 全屏环 + 星雨，大场面。</summary>
        private static void SpawnHeavenBlast(Vector2 pos, float scale, Color tint, int tier)
        {
            try
            {
                Vector2 c = pos + new Vector2(0f, 0.2f * scale);
                // v0.25.99 星爆图案（程序化八芒闪电+双环，登神/10 阶+光柱地面盘）
                var sb = CombatFxCore.Spawn(CombatFxGlyphs.Get("art_glyph_starburst"), pos, 1f / 128f, 0.7f, FxLayer.Over, 29);
                if (sb != null)
                {
                    sb.Sized(2.4f * scale, 2.4f * scale);
                    sb.Spin = -0.5f;                                // 反向慢旋
                    sb.Color(new Color(1f, 1f, 1f, 0.95f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // v0.27.17 光柱演出删除：v0.27.16 双层反旋符文光柱属"觉醒级持续大场面"，性能重且用户否决；
                // 保留星爆+扩散环+星雨作为瞬时爆点（大场面爆点程序化特效）
                var wring = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos, 1f / 64f, 0.7f, FxLayer.Over, 27);
                if (wring != null)
                {
                    wring.Sized(2.2f * scale, 0.12f * scale);
                    wring.Color(new Color(1f, 1f, 1f, 0.75f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                for (int i = 0; i < 12; i++)
                {
                    float ang = i * Mathf.PI * 2f / 12f;
                    float dist = 0.3f + (i % 4) * 0.16f;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[i % CombatFxArt.HitStars.Length],
                        pos + new Vector2(Mathf.Cos(ang) * dist * scale, 0.08f * scale + Mathf.Sin(ang) * dist * scale),
                        1f / 64f, 0.5f, FxLayer.Top, 40);
                    if (st == null) continue;
                    st.Sized(0.05f * scale, 0.025f * scale);
                    st.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0.6f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] HeavenBlast: " + dsEx.Message); }
        }

        private static void SpawnShockWave(Vector2 pos, float worldWidth, Color tint)
        {
            if (CombatFxArt.Shocks == null || CombatFxArt.Shocks.Length == 0) return;
            var w = CombatFxCore.Spawn(new[] { CombatFxArt.Shocks[0] }, pos, 1f / 64f, 0.5f, FxLayer.Top, 40);
            if (w != null)
            {
                // v0.21.30 尺寸重标：px=1/64 → 世界宽=1.5625×size；目标掀地环 2.6→1.4 世界单位（真神级）
                w.Sized(0.276f * worldWidth, 0.15f * worldWidth);
                w.Spin = 0f;
                w.Color(new Color(tint.r, tint.g, tint.b, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
            }
        }

        /// <summary>火花点缀：4 片热感粒子，径向四散 + 收缩淡出（与碎片错开时长，叠加密度）。</summary>
        /// <summary>v0.27.17 海水蒸发：命中水面时蒸汽腾起 + 白雾环扩散 + 水面白化沸腾。
        /// 参考同类游戏"高温命中水面蒸发"表现；沿用 GlyphVapor 蒸汽团 / Rings 白环 / WaterWave 水波图元。</summary>
        private static void SpawnWaterEvaporate(Vector2 pos, float scale, Color tint)
        {
            try
            {
                // 蒸汽柱：雾团上飘并放大淡出
                var steam = CombatFxCore.Spawn(CombatFxArt.GlyphVapor, pos, 1f / 64f, 0.9f, FxLayer.Top, 25);
                if (steam != null)
                {
                    steam.Sized(scale * 0.5f, scale * 1.6f);
                    steam.Vel = new Vector2(0f, scale * 0.6f);
                    steam.Color(new Color(0.9f, 0.95f, 1f, 0.85f), new Color(0.9f, 0.95f, 1f, 0f));
                }
                // 白雾环：贴水扩散
                var mist = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos, 1f / 64f, 0.6f, FxLayer.Over, 26);
                if (mist != null)
                {
                    mist.Sized(scale * 0.3f, scale * 0.7f);
                    mist.Color(new Color(0.9f, 0.95f, 1f, 0.6f), new Color(0.9f, 0.95f, 1f, 0f));
                }
                // 水面白化：水波沸腾
                var boil = CombatFxCore.Spawn(CombatFxArt.WaterWave, pos, 1f / 64f, 0.5f, FxLayer.Over, 24);
                if (boil != null)
                {
                    boil.Sized(scale * 0.4f, scale * 0.9f);
                    boil.Color(new Color(1f, 1f, 1f, 0.7f), new Color(1f, 1f, 1f, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] WaterEvaporate: " + dsEx.Message); }
        }

        private static void SpawnHitSparks(Vector2 pos, float scale, Color tint, int seed)
        {
            if (CombatFxArt.Sparks == null || CombatFxArt.Sparks.Length == 0) return;
            for (int i = 0; i < 4; i++)
            {
                float ang = (i * 90f + (seed % 40) * 2.5f) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var sp = CombatFxCore.Spawn(new[] { CombatFxArt.Sparks[seed % CombatFxArt.Sparks.Length] },
                    pos + dir * 0.05f, 1f / 64f, 0.28f, FxLayer.Top, 34);
                if (sp != null)
                {
                    sp.Sized(0.05f * scale, 0.015f * scale);
                    sp.Vel = dir * (0.35f + (seed % 3) * 0.12f);
                    sp.Spin = ((seed + i) % 2 == 0 ? 1f : -1f) * 2.2f;
                    sp.Color(new Color(tint.r, tint.g, tint.b, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
        }

        /// <summary>投射类特效（球/弹/泡/星/飞火）：可做飞行弹道。
        /// v0.21.2 白名单扩展：soul_ 十元素（水弹/雷球/金刃/风刃/暗波/土块/木刺/圣光弹/空间弹）
        /// 与 blood_vfx 血弹、vfx_anima 灵魂火同为"飞行意象"素材——之前不在白名单全被误判
        /// 成"直接贴目标炸"（用户点名"冰锥类投射物没搞成投射"）。现全部转投射飞行。
        /// 排除窄长条素材（ray/lightning 等）——竖长条旋转 90° 横飞会变成"横着的光条"，观感违和。</summary>
        private static bool IsProjectile(string id)
        {
            if (id == null) return false;
            if (id.Contains("ray") || id.Contains("lightning") || id.Contains("flash")
                || id.Contains("dust") || id.Contains("splash") || id.Contains("smoke")
                || id.Contains("puff") || id.Contains("spark"))
            {
                return false;
            }
            return id.StartsWith("magic_") || id.StartsWith("spx_") || id.StartsWith("bub_")
                || id.StartsWith("soul_") || id.StartsWith("blood_vfx")
                || id == "vfx_fastfire" || id == "vfx_ditheredfire" || id == "vfx_anima";
        }

        /// <summary>地面类特效：贴地扩散（领域/气象/神兽威压/大爆炸/符环）。
        /// 大众认知：领域、海啸、龙威、雷劫是"地/天级演出"，特效应贴地扩散而不是悬在单位头顶。</summary>
        private static bool IsGroundFx(string id)
        {
            if (id == null) return false;
            return id.Contains("vortex") || id.Contains("magma") || id.Contains("eldenring")
                || id.Contains("constellation") || id.Contains("powerchords") || id.Contains("kabooms")
                || id.Contains("explosion") || id == "vfx_bighit" || id == "vfx_tentacles"
                || id == "vfx_worm" || id == "vfx_wheel" || id == "vfx_hyperspeed"
                || id.StartsWith("art_rune");
        }

        /// <summary>特效纵向中心偏移（单位高≈0.33×scale）：
        /// 地面类贴地（0.02）；护盾/符环类罩身体中心（0.17）；普通命中贴躯干（0.08，不再是"头顶"）。</summary>
        private static float CenterOffset(string id, float scale)
        {
            if (id == null) return 0.08f * scale;
            if (IsGroundFx(id)) return 0.02f * scale;
            if (id.StartsWith("shield_") || id == "art_arcaneshield") return 0.17f * scale;   // v0.19.5 奥术光膜罩身体中心
            return 0.08f * scale;
        }

        /// <summary>投射物：自 from 飞向 to（FaceVel 朝向 + 自旋），飞行 0.4s 恰好到点。
        /// v0.18.69：px=1/帧宽归一化（世界尺寸=Size 参数，不再随素材帧宽漂移）；起点从单位身体中部飞出。
        /// v0.18.92：投射体颜色跟随超能专属派生色。
        /// v0.21.2：飞行 0.26s→0.4s（近战距离也能看清弹道；原太快"瞬移到目标"被当成贴脸炸）。</summary>
        private static void SpawnProjectile(PrototypeDef def, Vector2 from, Vector2 to, float scale, Color tint)
        {
            // v0.21.9 弹体程序化：不再用素材图（纯程序化）。按超能形态生成
            // 形态演化帧循环飞行（生长→峰值→爆散 循环 = 弹体脉动飞行），命中处 SpawnGlyphBurst 衔接爆散。
            if (def == null || string.IsNullOrEmpty(def.Id)) return;
            // v0.21.44 投射物走超能级规格形态（对齐攻击/防守路径）：避免小类火/冰
            // 回退到火苗/冰晶整图（0/1）——禁用后火/冰效果走原版状态机制
            AbilityFxSpec spec = LookupSpec(def);
            int gIdx = spec != null ? spec.GlyphIdx : -1;
            var frames = PrototypeFramesFor(def, gIdx);
            if (frames == null || frames.Length == 0) return;
            Vector2 dir = to - from;
            float dist = Mathf.Max(0.5f, dir.magnitude);
            dir /= dist;
            float fly = 0.4f;
            float frameW = frames[0].rect.width;
            if (frameW <= 0f) frameW = 128f;
            float px = 1f / frameW;
            // v0.18.91：起点从单位身体中心飞出（脚底+0.17×体型），原 0.3×scale 在头顶
            var p = CombatFxCore.Spawn(frames, from + new Vector2(0f, 0.17f * scale), px, fly, FxLayer.Top, 34);
            if (p == null) return;
            p.Loop = true;   // v0.21.9 弹体循环播形态演化帧（飞行中脉动，命中处 burst 衔接）
            Color tc = tint;
            // v0.21.6.2 尺寸定标（反编译 ProjectileAsset/ProjectileLibrary 实锤）：
            //   原版投射物 scale_target=0.075~0.2（弹丸级）、scale_start=0.035~0.1，
            //   飞行从小变大。此前 0.34→0.22 = 1.4 倍单位宽（比原版大 2~4 倍）且方向相反。
            //   修正 0.1→0.16（命中时≈0.64 倍单位宽，弹丸级）。
            p.Sized(0.1f * scale, 0.16f * scale)
             .Color(new Color(tc.r, tc.g, tc.b, 0.7f), new Color(tc.r, tc.g, tc.b, 0f))
             .Moving(dir * (dist / fly), 0f, 0.5f, 0f);
            p.FaceVel = true;
            p.Spin = UnityEngine.Random.Range(4f, 8f);
        }

        /// <summary>
        // v0.21.46 移除 SpawnFx()：含 EffectsLibrary.spawn("fx_*") 原版特效图调用，
        // 且无任何调用方（死代码）。全模组特效统一走 CombatFxCore.Spawn 程序化图元。
    }
}
