// ============================================================
// 战斗表现层·程序化精灵工厂（v0.18.47）
// 运行时用 Texture2D 生成像素美术（FilterMode.Point 保持锐利），
// 零素材文件依赖：星形/火花/碎石/尘土/圆环/冲击波/闪光/光斑。
// 全部白色生成，颜色由粒子的 Grad 渐变控制；alpha 由图元函数给出。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class CombatFxArt
    {
        /// <summary>命中星形（3 档大小）。</summary>
        internal static Sprite[] HitStars;
        /// <summary>火花/斜条（5 变体）。</summary>
        internal static Sprite[] Sparks;
        /// <summary>碎石块（4 变体）。</summary>
        internal static Sprite[] Debris;
        /// <summary>尘土软斑（4 档）。</summary>
        internal static Sprite[] Dust;
        /// <summary>细圆环（小/中/大）。</summary>
        internal static Sprite[] Rings;
        /// <summary>粗冲击波环（小/中/大）。</summary>
        internal static Sprite[] Shocks;
        /// <summary>十字闪光。</summary>
        internal static Sprite Glint;
        /// <summary>中心光斑（径向渐隐）。</summary>
        internal static Sprite Burst;
        /// <summary>纯白 1×1（暗幕/遮罩用）。</summary>
        internal static Sprite White;

        // ---- v0.18.70 战斗动作图元 ----
        /// <summary>月牙剑弧（御剑横扫）。</summary>
        internal static Sprite Slash;
        /// <summary>飞剑/剑气（长菱形条）。</summary>
        internal static Sprite Blade;
        /// <summary>锯齿闪电（连锁电弧）。</summary>
        internal static Sprite Zap;
        /// <summary>地面放射裂纹（震地重击）。</summary>
        internal static Sprite Crack;
        /// <summary>符文法阵环（领域展开）。</summary>
        internal static Sprite RuneRing;

        // ---- v0.27.17 程序化爆点法阵（原觉醒大场面法阵 → 战斗大招瞬时爆点用；
        // 觉醒时刻已轻量化，不再使用持续法阵/光柱演出）----
        /// <summary>爆点法阵（128px 四层复合：24芒星放射+12符文符点+六芒星嵌套+核心三环星芒），瞬时爆点。</summary>
        internal static Sprite MegaBurst;
        internal static Sprite GeneHelix;   // v0.27.52 基因双螺旋（觉醒/低阶贴身图案，非圆）

        // ---- v0.18.74 中式特效重生成（替换 soul_* 人形动画等不符世界观素材）----
        /// <summary>魂焰（魂灵之火：外焰内芯，灵魂/生命/死亡系）。</summary>
        internal static Sprite SoulFlame;
        /// <summary>风痕（双交叉细弧旋风，风系/幻象/残影）。</summary>
        internal static Sprite WindArc;
        /// <summary>木藤（S 形藤蔓带叶片，木系/藤蔓/缠缚）。</summary>
        internal static Sprite WoodVine;

        // ---- v0.19.5 奥术光膜护盾 ----
        /// <summary>奥术光膜（西幻奥术护盾观感：淡光膜罩全身，护盾池变体之一）。</summary>
        internal static Sprite ArcaneShield;

        // ---- v0.19.8 元素细分图元 ----
        internal static Sprite WaterWave;    // 水波（波纹扩散）
        internal static Sprite WindBlade;    // 风刃（双弧刃）
        internal static Sprite ThunderBolt;  // 雷闪（锯齿闪电）
        internal static Sprite EarthRock;    // 土块（碎石岩块）
        internal static Sprite MetalSlash;   // 金属斩刃（冷刃弧）
        internal static Sprite HolyLight;    // 圣光（光柱光环）
        internal static Sprite ShadowWave;   // 暗影波（暗波扩散）

        // ---- v0.21.6 超能专属图元形态库（每超能独立特效的主/副形态素材）----
        internal static Sprite GlyphFlame;        // 火苗（焰尖摆动）
        internal static Sprite GlyphIceCrystal;   // 六角冰晶
        internal static Sprite GlyphBolt;         // Z 闪电
        internal static Sprite GlyphWindEdge;     // 三斜刃（风刃）
        internal static Sprite GlyphWave;         // 波纹+水滴
        internal static Sprite GlyphRock;         // 菱形岩
        internal static Sprite GlyphMetalEdge;    // 冷刃弧
        internal static Sprite GlyphHolyRay;      // 光芒星
        internal static Sprite GlyphShadowArc;    // 暗弧+瞳
        internal static Sprite GlyphBloodDrop;    // 血滴
        internal static Sprite GlyphBoneScythe;   // 骨镰
        internal static Sprite GlyphHeart;        // 心
        internal static Sprite GlyphEye;          // 眼瞳
        internal static Sprite GlyphClaw;         // 爪印
        internal static Sprite GlyphHourglass;    // 沙漏（时缓）
        internal static Sprite GlyphMoon;         // 月牙（睡眠）
        internal static Sprite GlyphToxic;        // 毒滴+气泡
        internal static Sprite GlyphVapor;        // 雾团（毒/衰老）
        internal static Sprite GlyphChain;        // 链环（束缚/连锁）
        internal static Sprite GlyphWing;         // 光翼（召唤/圣光）
        internal static Sprite GlyphStar;         // 星芒（暴击/强化）
        internal static Sprite GlyphSigil;        // 符环（念力/领域）
        internal static Sprite GlyphRipple;       // 冲击双环（击退/溅射）
        internal static Sprite GlyphShield;       // 盾形（护盾/反射）
        internal static Sprite GlyphVine;         // 藤蔓（束缚/自然）
        internal static Sprite GlyphPrism;        // 结晶（石化/土）

        // ---- v0.19.19 程序化神形显现（替代原版 unit_anim boss 待机动画素材）----
        /// <summary>神形显现（v0.19.19 程序化，替代原版 unit_anim 素材，81×81 帧沿用宽归一化）。</summary>
        internal static Sprite DivineVision;

        // ---- v0.27.58 线条星（非实体星芒：五芒/六芒/多芒，全部由线段勾勒，内部镂空）----
        /// <summary>线条星数组：[0]=五芒星线框、[1]=六芒星（大卫之星）线框、[2]=八芒星线框、[3]=十二芒星线框。</summary>
        internal static Sprite[] LineStars;

        // ---- v0.27.59 漫画动漫特效图元库（日漫式爆发/速度线/冲击/烟云/闪电/斩击/网点）----
        /// <summary>速度线（2 档：8 根稀疏 / 16 根密集，冲刺/爆发背景放射线）。</summary>
        internal static Sprite[] MangaSpeedLines;
        /// <summary>集中线（焦点放射细线簇，震惊/领域/天威降临背景）。</summary>
        internal static Sprite MangaFocusLines;
        /// <summary>爆裂星芒（白核 + 细长锯齿长芒，爆炸/暴击/大招核心）。</summary>
        internal static Sprite MangaBurstStar;
        /// <summary>漫画冲击环（粗环 + 环外放射短线簇，震荡波/威压）。</summary>
        internal static Sprite MangaImpactRing;
        /// <summary>漫画烟云（3-blob 爆炸云 + 内部高光点，爆裂余烬/碰撞烟）。</summary>
        internal static Sprite MangaCloud;
        /// <summary>卡通闪电（粗锯齿主折线 + 双分支，雷击/天劫）。</summary>
        internal static Sprite ToonBolt;
        /// <summary>漫画斩击（大月牙弧带 + 尾部速度线，刀光/剑气）。</summary>
        internal static Sprite MangaSlash;
        /// <summary>网点渐变（漫画阴影网点，领域/幻境/封印背景）。</summary>
        internal static Sprite Halftone;
        /// <summary>冲刺星（超细长多芒星，位移/瞬步残影）。</summary>
        internal static Sprite SpeedStar;
        /// <summary>拟声框（锯齿星形冲击边框，大招定格/效果音）。</summary>
        internal static Sprite ImpactFrame;

        // ---- v0.39.29 元素专属高级图元（比 Glyph* 更复杂：三瓣火/多角碎冰/多分叉雷/放射血花/卷曲暗雾）----
        /// <summary>三瓣火舌（主瓣 + 左右副瓣，底部厚顶部尖）。</summary>
        internal static Sprite AdvancedFlame;
        /// <summary>多角碎冰（五尖不规则晶棱 + 内部裂纹）。</summary>
        internal static Sprite AdvancedIceShard;
        /// <summary>多分叉锯齿闪电（主折线 + 上下两条支路）。</summary>
        internal static Sprite AdvancedLightning;
        /// <summary>放射状血花（中心血团 + 8 条血线 + 外周血滴）。</summary>
        internal static Sprite AdvancedBloodSplash;
        /// <summary>卷曲黑雾（波浪边缘 + 由外向内的浓度梯度）。</summary>
        internal static Sprite AdvancedDarkMist;

        // ---- v0.39.33 战斗命中专用图元（线描为主，比 Glyph 更大更粗；火焰保形+亮芯）----
        /// <summary>战斗火焰（实心火苗 + 中轴亮线）。</summary>
        internal static Sprite HitFlame;
        /// <summary>战斗冰晶（六主枝 + 两层侧枝的雪花线描）。</summary>
        internal static Sprite HitIceCrystal;
        /// <summary>战斗闪电（主通道锯齿 + 两条侧支）。</summary>
        internal static Sprite HitBolt;
        /// <summary>战斗血溅（中心血团 + 8 条折线血臂 + 端点血滴）。</summary>
        internal static Sprite HitBloodSplash;
        /// <summary>战斗暗雾（半透明填充噪声团）。</summary>
        internal static Sprite HitMist;

        // ---- v0.39.34 补齐 9 系命中图元（14 系全配齐）----
        /// <summary>水（三层波纹 + 中心水滴）。</summary>
        internal static Sprite HitWave;
        /// <summary>风（三条斜风刃）。</summary>
        internal static Sprite HitWindEdge;
        /// <summary>土（菱形碎岩 + 碎石）。</summary>
        internal static Sprite HitRock;
        /// <summary>金（交叉斩刃）。</summary>
        internal static Sprite HitMetalEdge;
        /// <summary>木（两条缠绕藤蔓）。</summary>
        internal static Sprite HitVine;
        /// <summary>光（八向放射光芒）。</summary>
        internal static Sprite HitHolyRay;
        /// <summary>空间（向内旋的漩涡）。</summary>
        internal static Sprite HitVoid;
        /// <summary>灵（魂火 + 飘带）。</summary>
        internal static Sprite HitSoul;
        /// <summary>机械（齿轮：内圈 + 8 齿 + 轴心）。</summary>
        internal static Sprite HitGear;

        // ---- v0.27.60 漫画动漫特效图元库·第二批（日漫式元素/受击/高速/重击/碎裂/光束）----
        /// <summary>漫画火焰（多层锯齿焰舌 + 内芯高光，燃烧/火系爆发）。</summary>
        internal static Sprite MangaFlame;
        /// <summary>冰晶碎裂（六角主晶 + 放射碎晶棱刺，冰系爆裂）。</summary>
        internal static Sprite MangaIceBurst;
        /// <summary>漫画烟圈（被打飞"砰"的爆散烟团 + 放射短线，击飞/碰撞）。</summary>
        internal static Sprite MangaPoof;
        /// <summary>全屏速度线（64 根密集全屏放射细线，瞬移/超高速/大招背景）。</summary>
        internal static Sprite MangaRingSpeed;
        /// <summary>拳路爆星（直线冲击轨迹 + 前端爆裂星，近战重击/突进）。</summary>
        internal static Sprite MangaPunchStar;
        /// <summary>碎裂纹（中心星形碎裂 + 放射裂纹与碎片，护盾破/重创）。</summary>
        internal static Sprite MangaShatter;
        /// <summary>光束核心（纵向高能光柱 + 白核 + 两侧锯齿光翼，元气弹/光束大招）。</summary>
        internal static Sprite MangaBeam;
        // v0.28.29：高精度神圣法阵（256px 线稿）+ 可选外部贴图（ui/fx_circle.png 优先）
        internal static Sprite DivineCircle;
        // v0.28.35：逐帧动画图元（形状随时间变化，不再是静态贴图）
        internal static Sprite[] AnimBurst;
        internal static Sprite[] AnimSlash;
        internal static Sprite[] AnimRing;
        internal static Sprite BodyGlow;   // v0.28.40：单位身体边缘泛光（仿高级武器泛光，自绘）
        internal static Sprite CustomCircle;

        // v0.45.23：预生成的裂纹路径线段（战斗之神风格：随机游走+弹坑+三层效果）
        private static float[] _crackSegs; // [x1,y1,x2,y2,...] 线段数组
        private static float[] _crackSegW; // 每条线段的线宽（渐变：近中心粗，远中心细）
        private static Vector2[] _crackRubble; // 碎石位置

        private static bool _ready;

        /// <summary>幂等初始化：任意消费方调用均安全，仅首次真正生成。</summary>
        internal static void EnsureInit()
        {
            if (_ready) return;
            _ready = true;
            Init();
        }

        /// <summary>程序化特效图元分发（art_ 前缀由 AbilityFx 播放器消费）。</summary>
        internal static Sprite Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            switch (id)
            {
                case "art_soulflame": return SoulFlame;
                case "art_windarc":   return WindArc;
                case "art_woodvine":  return WoodVine;
                case "art_rune":      return RuneRing;
                case "art_genehelix": return GeneHelix;
                case "art_linestar":  return LineStars.Length > 0 ? LineStars[0] : null;   // v0.27.58 线条星（默认五芒线框）
                // v0.27.59 漫画动漫特效图元库分发
                case "art_speedline": return MangaSpeedLines.Length > 0 ? MangaSpeedLines[0] : null;
                case "art_focus":     return MangaFocusLines;
                case "art_burststar": return MangaBurstStar;
                case "art_impact":    return MangaImpactRing;
                case "art_cloud":     return MangaCloud;
                case "art_toonbolt":  return ToonBolt;
                case "art_mangaslash": return MangaSlash;
                case "art_halftone":  return Halftone;
                case "art_speedstar": return SpeedStar;
                case "art_frame":     return ImpactFrame;
                // v0.27.60 漫画动漫特效图元库·第二批
                case "art_mangaflame":  return MangaFlame;
                case "art_iceburst":    return MangaIceBurst;
                case "art_poof":        return MangaPoof;
                case "art_ringspeed":   return MangaRingSpeed;
                case "art_punchstar":   return MangaPunchStar;
                case "art_shatter":     return MangaShatter;
                case "art_mangabeam":   return MangaBeam;
                case "art_glint":     return Glint;
                case "art_burst":     return Burst;
                case "art_zap":       return Zap;
                case "art_crack":     return Crack;
                case "art_blade":     return Blade;
                case "art_slash":     return Slash;
                case "art_arcaneshield": return ArcaneShield;   // v0.19.5 奥术光膜护盾（西幻观感）
                // ---- v0.19.8 元素细分图元（水/风/雷/土/金/光/暗）----
                case "art_waterwave":   return WaterWave;
                case "art_windblade":   return WindBlade;
                case "art_thunderbolt": return ThunderBolt;
                case "art_earthrock":   return EarthRock;
                case "art_metalslash":  return MetalSlash;
                case "art_holylight":   return HolyLight;
                case "art_shadowwave":  return ShadowWave;
                case "art_divinevision": return DivineVision;   // v0.19.19 程序化神形显现
                default:              return null;
            }
        }

        internal static void Init()
        {
            try
            {
                // v0.39.29：元素专属高级图元（全部走 Make，自带明暗/描边）
                AdvancedFlame = MakeAdvancedFlame(64, 96);
                AdvancedIceShard = MakeAdvancedIceShard(64, 64);
                AdvancedLightning = MakeAdvancedLightning(128, 64);
                AdvancedBloodSplash = MakeAdvancedBloodSplash(64, 64);
                AdvancedDarkMist = MakeAdvancedDarkMist(96, 96);

                // v0.39.33：战斗命中专用图元
                HitFlame = Make(96, 128, (x, y) => HitFlameAt(x, y, 96, 128));
                HitIceCrystal = Make(96, 96, (x, y) => HitIceCrystalAt(x, y, 96, 96, 11));
                HitBolt = Make(128, 64, (x, y) => HitBoltAt(x, y, 128, 64, 13));
                HitBloodSplash = Make(96, 96, (x, y) => HitBloodSplashAt(x, y, 96, 96, 17));
                HitMist = Make(128, 128, (x, y) => HitMistAt(x, y, 128, 128, 19));

                // v0.39.34：补齐 9 系
                HitWave = Make(96, 96, (x, y) => HitWaveAt(x, y, 96, 96, 23));
                HitWindEdge = Make(96, 96, (x, y) => HitWindEdgeAt(x, y, 96, 96, 29));
                HitRock = Make(96, 96, (x, y) => HitRockAt(x, y, 96, 96, 31));
                HitMetalEdge = Make(96, 96, (x, y) => HitMetalEdgeAt(x, y, 96, 96, 37));
                HitVine = Make(96, 96, (x, y) => HitVineAt(x, y, 96, 96, 41));
                HitHolyRay = Make(96, 96, (x, y) => HitHolyRayAt(x, y, 96, 96, 43));
                HitVoid = Make(96, 96, (x, y) => HitVoidAt(x, y, 96, 96, 47));
                HitSoul = Make(96, 96, (x, y) => HitSoulAt(x, y, 96, 96, 53));
                HitGear = Make(96, 96, (x, y) => HitGearAt(x, y, 96, 96, 59));

                HitStars = new[]
                {
                    Make(9, 9, (x, y) => Star5At(x, y, 9, 9, 4.2f)),
                    Make(13, 13, (x, y) => Star5At(x, y, 13, 13, 6.1f)),
                    Make(17, 17, (x, y) => Star5At(x, y, 17, 17, 8.0f))
                };
                Sparks = new[]
                {
                    Make(5, 5, (x, y) => Diamond(x, y, 5, 5, 1.6f)),
                    Make(7, 7, (x, y) => Diamond(x, y, 7, 7, 2.4f)),
                    Make(9, 9, (x, y) => Diamond(x, y, 9, 9, 3.2f)),
                    Make(3, 9, (x, y) => Bar(x, y, 3, 9, 0.9f)),
                    Make(5, 13, (x, y) => Bar(x, y, 5, 13, 1.5f))
                };
                Debris = new[]
                {
                    Make(7, 7, (x, y) => Hash(x, y, 7, 0.45f)),
                    Make(8, 8, (x, y) => Hash(x, y, 8, 0.40f)),
                    Make(9, 9, (x, y) => Hash(x, y, 9, 0.38f)),
                    Make(11, 11, (x, y) => Hash(x, y, 11, 0.34f))
                };
                Dust = new[]
                {
                    Make(9, 9, (x, y) => SoftDot(x, y, 9, 9, 4.2f)),
                    Make(13, 13, (x, y) => SoftDot(x, y, 13, 13, 6.0f)),
                    Make(17, 17, (x, y) => SoftDot(x, y, 17, 17, 8.0f)),
                    Make(23, 23, (x, y) => SoftDot(x, y, 23, 23, 11.0f))
                };
                Rings = new[]
                {
                    Make(17, 17, (x, y) => Ring(x, y, 17, 17, 8.0f, 0.62f, 1.0f)),
                    Make(25, 25, (x, y) => Ring(x, y, 25, 25, 12.0f, 0.66f, 1.0f)),
                    Make(33, 33, (x, y) => Ring(x, y, 33, 33, 16.0f, 0.70f, 1.0f))
                };
                Shocks = new[]
                {
                    Make(25, 25, (x, y) => Ring(x, y, 25, 25, 12.0f, 0.55f, 0.9f)),
                    Make(41, 41, (x, y) => Ring(x, y, 41, 41, 20.0f, 0.58f, 0.9f)),
                    Make(57, 57, (x, y) => Ring(x, y, 57, 57, 28.0f, 0.62f, 0.9f))
                };
                Glint = Make(9, 9, (x, y) => MangaGlintAt(x, y, 9, 9));          // v0.27.59 漫画四角闪光
                Burst = Make(21, 21, (x, y) => MiniBurstAt(x, y, 21, 21));       // v0.27.59 漫画小爆星（白核+8芒）
                White = Make(1, 1, (x, y) => 1f);
                // v0.18.70 战斗动作图元
                Slash = Make(33, 33, (x, y) => SlashAt(x, y, 33, 33));
                Blade = Make(29, 9, (x, y) => BladeAt(x, y, 29, 9));
                Zap = Make(33, 13, (x, y) => ZapAt(x, y, 33, 13));
                // v0.45.23：预生成战斗之神风格裂纹路径（随机游走+弹坑+三层效果）
                BuildCrackPaths();
                Crack = Make(41, 41, (x, y) => CrackAt(x, y, 41, 41));
                RuneRing = Make(49, 49, (x, y) => RuneRingAt(x, y, 49, 49));
                // v0.18.74 中式重生成图元
                SoulFlame = Make(31, 41, (x, y) => SoulFlameAt(x, y, 31, 41));
                WindArc = Make(33, 17, (x, y) => WindArcAt(x, y, 33, 17));
                WoodVine = Make(21, 35, (x, y) => WoodVineAt(x, y, 21, 35));
                // 奥术光膜护盾（淡光膜罩全身，护盾池变体之一）
                ArcaneShield = Make(49, 49, (x, y) => ArcaneShieldAt(x, y, 49, 49));
                // v0.19.8 元素细分图元（水/风/雷/土/金/光/暗 专属意象）
                WaterWave    = Make(33, 33, (x, y) => WaterWaveAt(x, y, 33, 33));
                WindBlade    = Make(33, 33, (x, y) => WindBladeAt(x, y, 33, 33));
                ThunderBolt  = Make(33, 33, (x, y) => ThunderBoltAt(x, y, 33, 33));
                EarthRock    = Make(33, 33, (x, y) => EarthRockAt(x, y, 33, 33));
                MetalSlash   = Make(33, 33, (x, y) => MetalSlashAt(x, y, 33, 33));
                HolyLight    = Make(33, 33, (x, y) => HolyLightAt(x, y, 33, 33));
                ShadowWave   = Make(33, 33, (x, y) => ShadowWaveAt(x, y, 33, 33));
                // v0.19.19 程序化神形显现（替代原版 unit_anim 素材，81×81 帧沿用 1.5 宽归一化）
                DivineVision = Make(81, 81, (x, y) => DivineVisionAt(x, y, 81, 81));
                // ---- v0.21.6 超能专属形态库（64×64，全部按 id 哈希 seed 参数化）----
                GlyphFlame     = Make(64, 64, (x, y) => GlyphFlameAt(x, y, 64, 64, 7));
                GlyphIceCrystal= Make(64, 64, (x, y) => GlyphIceCrystalAt(x, y, 64, 64, 11));
                GlyphBolt      = Make(64, 64, (x, y) => GlyphBoltAt(x, y, 64, 64, 13));
                GlyphWindEdge  = Make(64, 64, (x, y) => GlyphWindEdgeAt(x, y, 64, 64, 17));
                GlyphWave      = Make(64, 64, (x, y) => GlyphWaveAt(x, y, 64, 64, 19));
                GlyphRock      = Make(64, 64, (x, y) => GlyphRockAt(x, y, 64, 64, 23));
                GlyphMetalEdge = Make(64, 64, (x, y) => GlyphMetalEdgeAt(x, y, 64, 64, 29));
                GlyphHolyRay   = Make(64, 64, (x, y) => GlyphHolyRayAt(x, y, 64, 64, 31));
                GlyphShadowArc = Make(64, 64, (x, y) => GlyphShadowArcAt(x, y, 64, 64, 37));
                GlyphBloodDrop = Make(64, 64, (x, y) => GlyphBloodDropAt(x, y, 64, 64, 41));
                GlyphBoneScythe= Make(64, 64, (x, y) => GlyphBoneScytheAt(x, y, 64, 64, 43));
                GlyphHeart     = Make(64, 64, (x, y) => GlyphHeartAt(x, y, 64, 64, 47));
                GlyphEye       = Make(64, 64, (x, y) => GlyphEyeAt(x, y, 64, 64, 53));
                GlyphClaw      = Make(64, 64, (x, y) => GlyphClawAt(x, y, 64, 64, 59));
                GlyphHourglass = Make(64, 64, (x, y) => GlyphHourglassAt(x, y, 64, 64, 61));
                GlyphMoon      = Make(64, 64, (x, y) => GlyphMoonAt(x, y, 64, 64, 67));
                GlyphToxic     = Make(64, 64, (x, y) => GlyphToxicAt(x, y, 64, 64, 71));
                GlyphVapor     = Make(64, 64, (x, y) => GlyphVaporAt(x, y, 64, 64, 73));
                GlyphChain     = Make(64, 64, (x, y) => GlyphChainAt(x, y, 64, 64, 79));
                GlyphWing      = Make(64, 64, (x, y) => GlyphWingAt(x, y, 64, 64, 83));
                GlyphStar      = Make(64, 64, (x, y) => GlyphStarAt(x, y, 64, 64, 89));
                GlyphSigil     = Make(64, 64, (x, y) => GlyphSigilAt(x, y, 64, 64, 97));
                GlyphRipple    = Make(64, 64, (x, y) => GlyphRippleAt(x, y, 64, 64, 101));
                GlyphShield    = Make(64, 64, (x, y) => GlyphShieldAt(x, y, 64, 64, 103));
                GlyphVine      = Make(64, 64, (x, y) => GlyphVineAt(x, y, 64, 64, 107));
                GlyphPrism     = Make(64, 64, (x, y) => GlyphPrismAt(x, y, 64, 64, 109));
                // ---- v0.27.13b 觉醒大场面（128px 高细节法阵/光柱，替代简单圆环）----
                MegaBurst = Make(128, 128, (x, y) => MegaBurstAt(x, y, 128, 128));
                // v0.27.52 基因双螺旋（128×128，DNA 双链+碱基对+端点光点，竖立贴身图案）
                GeneHelix = Make(128, 128, (x, y) => GeneHelixAt(x, y, 128, 128));
                // v0.27.58 线条星（非实体星芒：五芒/六芒/八芒/十二芒，线段勾勒内部镂空）
                LineStars = new[]
                {
                    Make(33, 33, (x, y) => LineStarAt(x, y, 33, 33, 5, 2, 14f)),  // 五芒星（跳 2 连线=一笔画五角星线）
                    Make(33, 33, (x, y) => LineStarAt(x, y, 33, 33, 6, 2, 14f)),  // 六芒星（两正三角叠加=大卫之星）
                    Make(41, 41, (x, y) => LineStarAt(x, y, 41, 41, 8, 3, 17f)),  // 八芒星（跳 3 连线=八角星线）
                    Make(49, 49, (x, y) => LineStarAt(x, y, 49, 49, 12, 5, 21f)) // 十二芒星（跳 5 连线=密芒星线）
                };
                // v0.27.59 漫画动漫特效图元库（日漫式爆发/速度线/冲击/烟云/闪电/斩击/网点）
                MangaSpeedLines = new[]
                {
                    Make(64, 64, (x, y) => MangaSpeedLinesAt(x, y, 64, 64, 8)),
                    Make(64, 64, (x, y) => MangaSpeedLinesAt(x, y, 64, 64, 16))
                };
                MangaFocusLines = Make(96, 96, (x, y) => MangaFocusLinesAt(x, y, 96, 96));
                MangaBurstStar = Make(128, 128, (x, y) => MangaBurstStarAt(x, y, 128, 128));
                MangaImpactRing = Make(96, 96, (x, y) => MangaImpactRingAt(x, y, 96, 96));
                MangaCloud = Make(96, 96, (x, y) => MangaCloudAt(x, y, 96, 96));
                ToonBolt = Make(128, 128, (x, y) => ToonBoltAt(x, y, 128, 128));
                MangaSlash = Make(96, 96, (x, y) => MangaSlashAt(x, y, 96, 96));
                Halftone = Make(64, 64, (x, y) => HalftoneAt(x, y, 64, 64));
                SpeedStar = Make(64, 64, (x, y) => SpeedStarAt(x, y, 64, 64));
                ImpactFrame = Make(128, 128, (x, y) => ImpactFrameAt(x, y, 128, 128));
                // v0.27.60 漫画动漫特效图元库·第二批
                MangaFlame = Make(96, 96, (x, y) => MangaFlameAt(x, y, 96, 96));
                MangaIceBurst = Make(96, 96, (x, y) => MangaIceBurstAt(x, y, 96, 96));
                MangaPoof = Make(64, 64, (x, y) => MangaPoofAt(x, y, 64, 64));
                MangaRingSpeed = Make(128, 128, (x, y) => MangaRingSpeedAt(x, y, 128, 128));
                MangaPunchStar = Make(96, 96, (x, y) => MangaPunchStarAt(x, y, 96, 96));
                MangaShatter = Make(96, 96, (x, y) => MangaShatterAt(x, y, 96, 96));
                MangaBeam = Make(64, 96, (x, y) => MangaBeamAt(x, y, 64, 96));
                DivineCircle = Make(256, 256, (x, y) => DivineCircleAt(x, y, 256, 256));
                AnimBurst = BuildAnimBurst();
                AnimSlash = BuildAnimSlash();
                AnimRing = BuildAnimRing();
                BodyGlow = Make(96, 96, (x, y) => BodyGlowAt(x, y, 96, 96));
                // 若玩家放了 GameResources/ui/fx_circle.png，则整张法阵直接用该图（质量等同美术图）
                try { CustomCircle = Code.UI.GeneIconCache.GetUiIcon("ui/fx_circle"); } catch (System.Exception) { CustomCircle = null; }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Error("[CombatFxArt] 精灵生成失败: " + e.Message);
            }
        }

        /// <summary>v0.28.39：带明暗的精灵——核心亮、边缘压暗、叠少量颗粒噪声，避免"纯白平面"的塑料感</summary>
        private static Sprite MakeShaded(int w, int h, System.Func<int, int, float> pAlpha, System.Func<int, int, float> pShade)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(pAlpha(x, y));
                    if (a <= 0f) { px[y * w + x] = new Color32(255, 255, 255, 0); continue; }
                    float s = Mathf.Clamp01(pShade(x, y));
                    int noise = ((x * 73856093) ^ (y * 19349663)) & 15;      // 0~15
                    float grain = 1f - noise / 15f * 0.08f;                    // ±8% 颗粒
                    byte v = (byte)Mathf.RoundToInt(Mathf.Clamp01(s * grain) * 255f);
                    px[y * w + x] = new Color32(v, v, v, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
        /// <summary>按像素 alpha 生成精灵：PPU 固定 100（世界尺寸 = 像素×px 由粒子的 Px 缩放实现）。</summary>
        /// <summary>v0.29.2：所有图元统一走"带明暗"的生成——中心高光、内描边、边缘透光、细颗粒，
        /// 不再是纯白剪影（此前只有 AnimBurst 用了 MakeShaded，其余都是单色）。</summary>
        private static Sprite Make(int w, int h, Func<int, int, float> alpha)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,   // v0.30.4：Point 会把图元放大成马赛克块，改回双线性
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            Color32[] px = new Color32[w * h];
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float maxR = Mathf.Max(1f, Mathf.Min(cx, cy));
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(alpha(x, y));
                    if (a <= 0.004f) { px[y * w + x] = new Color32(255, 255, 255, 0); continue; }
                    float dx = (x - cx) / maxR, dy = (y - cy) / maxR;
                    float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    float core = Mathf.Lerp(1.32f, 0.94f, r);                       // 中心高光
                    float rim = Mathf.Clamp01(1f - Mathf.Abs(a - 0.55f) / 0.2f) * 0.5f; // 内描边
                    float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, r)) * 0.14f;
                    float grain = (((x * 13 + y * 7) & 7) / 7f - 0.5f) * 0.05f;
                    float lum = Mathf.Clamp(core + rim + edge + grain, 0.72f, 1.5f);
                    byte R = (byte)Mathf.Clamp(255f * lum, 0f, 255f);
                    byte G = (byte)Mathf.Clamp(255f * (lum - edge * 0.55f), 0f, 255f);
                    byte B = (byte)Mathf.Clamp(255f * (lum + edge), 0f, 255f);
                    px[y * w + x] = new Color32(R, G, B, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            // v0.29.3：必须用 FullRect —— Tight 网格会裁剪透明边，配合旋转就出现"只剩四分之一"的残缺图元
            return Sprite.Create(tex, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        // ------------------------------------------------ v0.39.32 高级图元 v4 --
        // 原则：先保证"一眼能认出是什么"（火苗/六角冰晶/锯齿闪电/放射血溅/烟团），
        // 再只在**边缘**用 FBM 侵蚀，而不是让噪声主导形状。
        // 噪声源仍是自写 value noise（跨平台稳定，且与 preview_art.py 一致）。

        private static float Hash2(int xi, int yi)
        {
            float n = Mathf.Sin(xi * 127.1f + yi * 311.7f) * 43758.5453f;
            return n - Mathf.Floor(n);
        }

        /// <summary>双线性 value noise（0..1）。</summary>
        private static float ValueNoise(float x, float y)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float xf = x - xi, yf = y - yi;
            float u = xf * xf * (3f - 2f * xf);
            float v = yf * yf * (3f - 2f * yf);
            float a = Hash2(xi, yi), b = Hash2(xi + 1, yi);
            float c = Hash2(xi, yi + 1), d = Hash2(xi + 1, yi + 1);
            return (a * (1f - u) + b * u) * (1f - v) + (c * (1f - u) + d * u) * v;
        }

        /// <summary>FBM：多层噪声叠加（振幅减半、频率翻倍）。</summary>
        private static float Fbm(float x, float y, int octaves)
        {
            float value = 0f;
            float amp = 0.5f;
            float freq = 1f;
            for (int i = 0; i < octaves; i++)
            {
                value += ValueNoise(x * freq, y * freq) * amp;
                amp *= 0.5f;
                freq *= 2f;
            }
            return value;
        }

        /// <summary>域扭曲：噪声扰动坐标后再采样，只用于打散边缘。</summary>
        private static void Warp(ref float x, ref float y, float strength)
        {
            float dx = Fbm(x + 5.2f, y + 1.3f, 4) - 0.5f;
            float dy = Fbm(x + 8.3f, y + 2.8f, 4) - 0.5f;
            x += dx * strength;
            y += dy * strength;
        }

        /// <summary>火焰 v4：水滴形火苗（下宽上尖、轻微摆动）+ 边缘侵蚀 + 纵向明暗。</summary>
        private static Sprite MakeAdvancedFlame(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float u = (y + 0.5f) / h;                     // 0=底 1=顶
                float nx = (x + 0.5f) / w;

                // 中轴随高度轻微摆动，火焰才不像柱子
                float cx = 0.5f + 0.035f * Mathf.Sin(u * 5.5f);
                // 半宽：两端收 0，最宽处在中下部
                float hw = 0.33f * Mathf.Pow(Mathf.Max(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.72f)), 0f), 0.65f);
                if (hw <= 1e-4f) return 0f;

                float shape = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / hw);

                // 只在边缘侵蚀：噪声低的地方把边界啃掉
                float n = Fbm(nx * 7f, u * 7f, 4);
                shape = Mathf.Clamp01(shape - (1f - n) * 0.35f);

                // 火芯：中轴窄条，越往上越弱
                float core = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / (hw * 0.45f)) *
                             Mathf.Clamp01(1f - u / 0.6f);

                float a = Mathf.Max(shape, core * 0.9f) * (1.25f - 0.55f * u);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>冰晶 v4：实心六角星（尖棱 3θ 四次方）+ 分面 + 裂纹 + 边缘侵蚀。</summary>
        private static Sprite MakeAdvancedIceShard(int w, int h)
        {
            float[] crackAng = { 0.6f, 2.2f, 4.0f };

            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);

                // 六根尖棱：四次方让峰变窄，内部填实（不是圆环）
                float edge = 0.26f + 0.62f * Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 3f)), 4f);
                float body = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((edge - r) / 0.05f));

                // 分面：亮暗相间，像结晶切面
                body *= 0.72f + 0.28f * Mathf.Cos(ang * 6f);

                // 边缘侵蚀
                float n = Fbm(dx * 9f, dy * 9f, 3);
                body = Mathf.Clamp01(body - (1f - n) * 0.18f);

                // 三条内部裂纹
                float crack = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float d = Mathf.Abs(Mathf.Sin(ang - crackAng[i])) * r;
                    crack = Mathf.Max(crack, Mathf.Clamp01(1f - d / 0.025f) *
                                              Mathf.Clamp01(1f - Mathf.Abs(r - 0.38f) / 0.40f));
                }

                float a = body * (1.05f - 0.35f * Mathf.Clamp01(r)) + crack * 0.35f;
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>闪电 v4：FBM 锯齿主路 + 辉光 + 两条支路（路径只随 x 变化）。</summary>
        private static Sprite MakeAdvancedLightning(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float nx = (x + 0.5f) / w;
                float ny = (y + 0.5f) / h;

                float main = 0.5f + (Fbm(nx * 6.5f, 0.37f, 4) - 0.5f) * 0.95f;
                float a = Mathf.Clamp01(1f - Mathf.Abs(ny - main) / 0.050f)
                        + Mathf.Clamp01(1f - Mathf.Abs(ny - main) / 0.15f) * 0.35f;

                if (nx > 0.28f)
                {
                    float t = (nx - 0.28f) / 0.72f;
                    float b1 = main * (1f - t) + 0.16f * t + (Fbm(nx * 10f, 1.7f, 3) - 0.5f) * 0.12f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(ny - b1) / 0.028f));
                }
                if (nx > 0.55f)
                {
                    float t = (nx - 0.55f) / 0.45f;
                    float b2 = main * (1f - t) + 0.84f * t + (Fbm(nx * 12f, 3.1f, 3) - 0.5f) * 0.12f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(ny - b2) / 0.024f));
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>血溅 v4：实心血团 + 8 条锥形血臂（噪声定长）+ 软阈值血滴。</summary>
        private static Sprite MakeAdvancedBloodSplash(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                if (ang < 0f) ang += Mathf.PI * 2f;

                float n = Fbm(dx * 5f, dy * 5f, 4);

                float core = Mathf.Clamp01(1f - r / 0.26f);

                // 8 条血臂：槽内衰减 + 长度由噪声决定
                float slot = ang / (Mathf.PI * 2f) * 8f;
                float frac = Mathf.Abs(slot - Mathf.Floor(slot) - 0.5f) * 2f;
                float arm = 0.55f + 0.35f * n;
                float spoke = Mathf.Clamp01(1f - frac * frac * 7f) *
                              Mathf.Clamp01(1f - Mathf.Abs(r - arm * 0.55f) / (arm * 0.55f));

                // 血滴：软阈值 + 只在外圈
                float drops = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - 0.60f) * 5f)) *
                              Mathf.Clamp01((r - 0.35f) * 3f) *
                              Mathf.Clamp01(1.10f - r);

                float a = Mathf.Max(core, Mathf.Max(spoke * 0.85f, drops));
                a *= 1.10f - 0.42f * Mathf.Clamp01(r);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>暗雾 v4：实心烟团（软圆遮罩）+ FBM 密度，整体半透明。</summary>
        private static Sprite MakeAdvancedDarkMist(int w, int h)
        {
            return Make(w, h, (x, y) =>
            {
                float dx = ((x + 0.5f) - w * 0.5f) / (w * 0.5f);
                float dy = ((y + 0.5f) - h * 0.5f) / (h * 0.5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy);

                float wx = dx * 2.4f, wy = dy * 2.4f;
                Warp(ref wx, ref wy, 0.9f);
                float n = Fbm(wx * 4f, wy * 4f, 5);

                float mask = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((0.95f - r) / 0.35f));
                float density = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((n - 0.22f) * 2.6f));

                return Mathf.Clamp01(mask * density * 1.1f);
            });
        }

        // ------------------------------------------------ v0.39.33 命中专用图元 --

        /// <summary>战斗火焰：保形火苗（水滴形）+ 中轴亮线。纯线描会读成"三根棍"，所以实心+亮芯。</summary>
        private static float HitFlameAt(int x, int y, int w, int h)
        {
            float u = (y + 0.5f) / h;
            float nx = (x + 0.5f) / w;
            float px = x + 0.5f, py = y + 0.5f;

            float cx = 0.5f + 0.035f * Mathf.Sin(u * 5.5f);
            float hw = 0.33f * Mathf.Pow(Mathf.Max(Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.72f)), 0f), 0.65f);
            if (hw <= 1e-4f) return 0f;

            float shape = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / hw);
            float n = Fbm(nx * 7f, u * 7f, 4);
            shape = Mathf.Clamp01(shape - (1f - n) * 0.35f);

            float core = Mathf.Clamp01(1f - Mathf.Abs(nx - cx) / (hw * 0.45f)) *
                         Mathf.Clamp01(1f - u / 0.6f);

            // 中轴亮线：让火有"芯"
            float line = SegGlow(px, py, cx * w, 0.08f * h, cx * w, 0.90f * h, 1.8f);

            float a = Mathf.Max(shape, core * 0.9f) * (1.25f - 0.55f * u);
            return Mathf.Clamp01(Mathf.Max(a, line));
        }

        /// <summary>战斗冰晶：六主枝 + 两层侧枝（雪花线描）。</summary>
        private static float HitIceCrystalAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cx = w * 0.5f, cy = h * 0.5f;
            float R = w * 0.42f;
            float a = 0f;

            for (int i = 0; i < 6; i++)
            {
                float ang = i * Mathf.PI / 3f + (seed % 2) * 0.05f;
                float ex = cx + Mathf.Cos(ang) * R;
                float ey = cy + Mathf.Sin(ang) * R;
                a = Mathf.Max(a, SegGlow(px, py, cx, cy, ex, ey, 2.8f));

                float sideAng = ang + Mathf.PI / 3f;

                // 第一层侧枝（主枝 50% 处，左右对称）
                float t1 = 0.5f;
                float qx = cx + Mathf.Cos(ang) * R * t1;
                float qy = cy + Mathf.Sin(ang) * R * t1;
                float s1 = R * 0.28f;
                a = Mathf.Max(a, SegGlow(px, py, qx, qy, qx + Mathf.Cos(sideAng) * s1, qy + Mathf.Sin(sideAng) * s1, 1.8f));
                a = Mathf.Max(a, SegGlow(px, py, qx, qy, qx - Mathf.Cos(sideAng) * s1, qy - Mathf.Sin(sideAng) * s1, 1.8f));

                // 第二层侧枝（75% 处，更短）
                float t2 = 0.75f;
                float rx = cx + Mathf.Cos(ang) * R * t2;
                float ry = cy + Mathf.Sin(ang) * R * t2;
                float s2 = R * 0.16f;
                a = Mathf.Max(a, SegGlow(px, py, rx, ry, rx + Mathf.Cos(sideAng) * s2, ry + Mathf.Sin(sideAng) * s2, 1.2f));
                a = Mathf.Max(a, SegGlow(px, py, rx, ry, rx - Mathf.Cos(sideAng) * s2, ry - Mathf.Sin(sideAng) * s2, 1.2f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>战斗闪电：主通道锯齿 + 上下两条侧支。</summary>
        private static float HitBoltAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cy = h * 0.5f;
            float a = 0f;

            float startX = w * 0.1f, endX = w * 0.9f;
            int segs = 6;
            float prevX = startX, prevY = cy;
            for (int i = 1; i <= segs; i++)
            {
                float t = i / (float)segs;
                float curX = Mathf.Lerp(startX, endX, t);
                float curY = cy + Mathf.Sin(i * 2.5f + seed) * h * 0.15f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 3.2f));
                prevX = curX; prevY = curY;
            }

            float b1x = w * 0.35f;
            float b1y = cy + Mathf.Sin(3 * 2.5f + seed) * h * 0.15f;
            a = Mathf.Max(a, SegGlow(px, py, b1x, b1y, w * 0.20f, h * 0.20f, 2.0f));

            float b2x = w * 0.55f;
            float b2y = cy + Mathf.Sin(4 * 2.5f + seed) * h * 0.15f;
            a = Mathf.Max(a, SegGlow(px, py, b2x, b2y, w * 0.75f, h * 0.80f, 1.8f));

            return Mathf.Clamp01(a);
        }

        /// <summary>战斗血溅：中心血团 + 8 条折线血臂 + 端点血滴。</summary>
        private static float HitBloodSplashAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float cx = w * 0.5f, cy = h * 0.5f;
            float R = w * 0.40f;

            // 中心血团
            float a = SegGlow(px, py, cx - 3f, cy, cx + 3f, cy, 4.0f);

            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI * 2f / 8f
                          + ((seed % 3) - 1) * 0.06f
                          + 0.15f * Mathf.Sin(i * 2.1f);
                float len = R * (0.62f + 0.16f * ((seed + i * 3) % 4) / 3f);

                // 两段折线：先直线再轻微拐弯，比纯放射更像喷溅
                float mx = cx + Mathf.Cos(ang) * len * 0.55f;
                float my = cy + Mathf.Sin(ang) * len * 0.55f;
                float ex = cx + Mathf.Cos(ang + 0.12f) * len;
                float ey = cy + Mathf.Sin(ang + 0.12f) * len;

                a = Mathf.Max(a, SegGlow(px, py, cx, cy, mx, my, 2.6f));
                a = Mathf.Max(a, SegGlow(px, py, mx, my, ex, ey, 1.8f));
                // 端点血滴
                a = Mathf.Max(a, SegGlow(px, py, ex, ey, ex + 0.5f, ey, 1.9f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>战斗暗雾：半透明填充团（雾本来就是模糊的，不用线描）。</summary>
        private static float HitMistAt(int x, int y, int w, int h, int seed)
        {
            float nx = (x + 0.5f - w * 0.5f) / (w * 0.5f);
            float ny = (y + 0.5f - h * 0.5f) / (h * 0.5f);
            float r = Mathf.Sqrt(nx * nx + ny * ny);

            float circle = Mathf.Clamp01(1f - r);
            float noise = Fbm(x * 0.12f + seed, y * 0.12f, 4);
            return Mathf.Clamp01(circle * (0.35f + 1.4f * noise) * 0.85f);
        }

        // ------------------------------------------------ v0.39.34 其余 9 系命中图元 --

        /// <summary>水：三层同心波纹 + 中心水滴。</summary>
        private static float HitWaveAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            for (int ring = 0; ring < 3; ring++)
            {
                float r = w * (0.15f + ring * 0.12f);
                int segs = 16;
                for (int i = 0; i < segs; i++)
                {
                    float a1 = i * Mathf.PI * 2f / segs;
                    float a2 = (i + 1) * Mathf.PI * 2f / segs;
                    a = Mathf.Max(a, SegGlow(px, py,
                        cx + Mathf.Cos(a1) * r, cy + Mathf.Sin(a1) * r,
                        cx + Mathf.Cos(a2) * r, cy + Mathf.Sin(a2) * r, 1.8f));
                }
            }

            // 中心水滴：两段斜线收成小三角
            a = Mathf.Max(a, SegGlow(px, py, cx, cy - w * 0.08f, cx - w * 0.06f, cy + w * 0.04f, 1.5f));
            a = Mathf.Max(a, SegGlow(px, py, cx, cy - w * 0.08f, cx + w * 0.06f, cy + w * 0.04f, 1.5f));
            return Mathf.Clamp01(a);
        }

        /// <summary>风：三条斜风刃（长度递减）。</summary>
        private static float HitWindEdgeAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;
            a = Mathf.Max(a, SegGlow(px, py, w * 0.15f, h * 0.70f, w * 0.85f, h * 0.30f, 2.5f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.20f, h * 0.55f, w * 0.75f, h * 0.25f, 2.0f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.25f, h * 0.40f, w * 0.65f, h * 0.20f, 1.5f));
            return Mathf.Clamp01(a);
        }

        /// <summary>土：菱形碎岩 + 两块碎石。</summary>
        private static float HitRockAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float R = w * 0.3f;
            float a = 0f;

            a = Mathf.Max(a, SegGlow(px, py, cx, cy - R, cx + R, cy, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx + R, cy, cx, cy + R, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx, cy + R, cx - R, cy, 2.8f));
            a = Mathf.Max(a, SegGlow(px, py, cx - R, cy, cx, cy - R, 2.8f));

            // 碎石：十字小点
            float sx1 = cx + w * 0.35f, sy1 = cy - h * 0.30f;
            a = Mathf.Max(a, SegGlow(px, py, sx1 - 4f, sy1, sx1 + 4f, sy1, 1.5f));
            a = Mathf.Max(a, SegGlow(px, py, sx1, sy1 - 4f, sx1, sy1 + 4f, 1.5f));

            float sx2 = cx - w * 0.30f, sy2 = cy + h * 0.35f;
            a = Mathf.Max(a, SegGlow(px, py, sx2 - 3f, sy2, sx2 + 3f, sy2, 1.2f));
            a = Mathf.Max(a, SegGlow(px, py, sx2, sy2 - 3f, sx2, sy2 + 3f, 1.2f));

            return Mathf.Clamp01(a);
        }

        /// <summary>金：一道长斩刃 + 一道短副刃。</summary>
        private static float HitMetalEdgeAt(int x, int y, int w, int h, int seed)
        {
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;
            a = Mathf.Max(a, SegGlow(px, py, w * 0.15f, h * 0.80f, w * 0.85f, h * 0.20f, 3.0f));
            a = Mathf.Max(a, SegGlow(px, py, w * 0.70f, h * 0.70f, w * 0.90f, h * 0.40f, 2.0f));
            return Mathf.Clamp01(a);
        }

        /// <summary>木：两条反向缠绕的藤蔓（折线）。</summary>
        private static float HitVineAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            float prevX = cx, prevY = cy;
            for (int i = 1; i <= 5; i++)
            {
                float t = i / 5f;
                float curX = cx + Mathf.Cos(i * 1.2f + seed) * w * t * 0.4f;
                float curY = cy + Mathf.Sin(i * 1.2f + seed) * h * t * 0.4f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 2.0f));
                prevX = curX; prevY = curY;
            }

            prevX = cx; prevY = cy;
            for (int i = 1; i <= 4; i++)
            {
                float t = i / 4f;
                float curX = cx - Mathf.Cos(i * 1.5f + seed) * w * t * 0.3f;
                float curY = cy - Mathf.Sin(i * 1.5f + seed) * h * t * 0.3f;
                a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 1.5f));
                prevX = curX; prevY = curY;
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>光：八向放射光芒。</summary>
        private static float HitHolyRayAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float R = w * 0.4f;
            float a = 0f;
            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                a = Mathf.Max(a, SegGlow(px, py, cx, cy,
                    cx + Mathf.Cos(ang) * R, cy + Mathf.Sin(ang) * R, 2.2f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>空间：两圈向内收的螺旋。</summary>
        private static float HitVoidAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            for (int turn = 0; turn < 2; turn++)
            {
                int segs = 20;
                float prevX = cx, prevY = cy;
                for (int i = 1; i <= segs; i++)
                {
                    float t = i / (float)segs;
                    float ang = t * Mathf.PI * 2.5f + turn * Mathf.PI;
                    float r = w * 0.4f * t;
                    float curX = cx + Mathf.Cos(ang) * r;
                    float curY = cy + Mathf.Sin(ang) * r;
                    a = Mathf.Max(a, SegGlow(px, py, prevX, prevY, curX, curY, 1.8f));
                    prevX = curX; prevY = curY;
                }
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>灵：魂火（折线 S 形主体 + 两道侧缕 + 顶端鬼火点）。</summary>
        private static float HitSoulAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f;
            float by = h * 0.18f;                    // y=0 是底边，魂火从下方升起
            float px = x + 0.5f, py = y + 0.5f;
            float a = 0f;

            // 主体：四段折线，越往上越细
            float[] bx = { cx, cx - w * 0.10f, cx + w * 0.09f, cx - w * 0.02f };
            float[] byy = { by, by + h * 0.26f, by + h * 0.50f, by + h * 0.76f };
            for (int i = 0; i < 3; i++)
            {
                a = Mathf.Max(a, SegGlow(px, py, bx[i], byy[i], bx[i + 1], byy[i + 1], 2.6f - i * 0.4f));
            }

            // 两道侧缕
            float[] lx = { cx - w * 0.13f, cx - w * 0.20f, cx - w * 0.12f };
            float[] ly = { by + h * 0.10f, by + h * 0.30f, by + h * 0.46f };
            for (int i = 0; i < 2; i++) a = Mathf.Max(a, SegGlow(px, py, lx[i], ly[i], lx[i + 1], ly[i + 1], 1.6f));

            float[] rx = { cx + w * 0.14f, cx + w * 0.21f, cx + w * 0.13f };
            float[] ry = { by + h * 0.14f, by + h * 0.34f, by + h * 0.50f };
            for (int i = 0; i < 2; i++) a = Mathf.Max(a, SegGlow(px, py, rx[i], ry[i], rx[i + 1], ry[i + 1], 1.6f));

            // 顶端鬼火点
            float tx = bx[3], ty = byy[3];
            a = Mathf.Max(a, SegGlow(px, py, tx - 2f, ty, tx + 2f, ty, 2.2f));

            return Mathf.Clamp01(a);
        }

        /// <summary>机械：齿轮（内圈 + 8 齿 + 轴心）。</summary>
        private static float HitGearAt(int x, int y, int w, int h, int seed)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float px = x + 0.5f, py = y + 0.5f;
            float rOuter = w * 0.35f, rInner = w * 0.25f;
            float a = 0f;

            int segs = 24;
            for (int i = 0; i < segs; i++)
            {
                float a1 = i * Mathf.PI * 2f / segs;
                float a2 = (i + 1) * Mathf.PI * 2f / segs;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(a1) * rInner, cy + Mathf.Sin(a1) * rInner,
                    cx + Mathf.Cos(a2) * rInner, cy + Mathf.Sin(a2) * rInner, 2.0f));
            }

            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(ang) * rInner, cy + Mathf.Sin(ang) * rInner,
                    cx + Mathf.Cos(ang) * rOuter, cy + Mathf.Sin(ang) * rOuter, 1.8f));
            }

            float rCore = w * 0.08f;
            for (int i = 0; i < 12; i++)
            {
                float a1 = i * Mathf.PI * 2f / 12f;
                float a2 = (i + 1) * Mathf.PI * 2f / 12f;
                a = Mathf.Max(a, SegGlow(px, py,
                    cx + Mathf.Cos(a1) * rCore, cy + Mathf.Sin(a1) * rCore,
                    cx + Mathf.Cos(a2) * rCore, cy + Mathf.Sin(a2) * rCore, 1.5f));
            }
            return Mathf.Clamp01(a);
        }

        // ---------------------------------------------------------- 图元 --

        /// <summary>五角星：尖角半径 r，谷底半径 0.62r，硬边。</summary>
        private static float Star5At(int x, int y, int w, int h, float r)
        {
            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            float dx = x - cx;
            float dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > r) return 0f;
            float theta = Mathf.Atan2(dy, dx) + Mathf.PI / 2f; // 尖角朝上
            float sector = theta % (Mathf.PI * 2f / 5f);
            if (sector > Mathf.PI / 5f) sector -= Mathf.PI * 2f / 5f;
            if (sector < -Mathf.PI / 5f) sector += Mathf.PI * 2f / 5f;
            float rad = r * (0.62f + 0.38f * (1f - Mathf.Abs(sector) / (Mathf.PI / 5f)));
            return dist <= rad ? 1f : 0f;
        }

        /// <summary>菱形斜条（火花）：|dx|+|dy| 距离，边缘 1px 软。</summary>
        private static float Diamond(int x, int y, int w, int h, float t)
        {
            float dx = Mathf.Abs(x - (w - 1) * 0.5f);
            float dy = Mathf.Abs(y - (h - 1) * 0.5f);
            return Mathf.Clamp01(t + 0.5f - (dx + dy));
        }

        /// <summary>细长斜条（火花）：绕中心 45° 的窄矩形。</summary>
        private static float Bar(int x, int y, int w, int h, float half)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float ux = (dx + dy) * 0.7071f; // 旋转 45°
            float uy = (-dx + dy) * 0.7071f;
            float len = (Mathf.Max(w, h) - 1) * 0.5f;
            if (Mathf.Abs(uy) > len * 0.98f) return 0f;
            return Mathf.Clamp01(half + 0.5f - Mathf.Abs(ux));
        }

        /// <summary>确定性随机斑点（碎石）：hash 阈值。</summary>
        private static float Hash(int x, int y, int seed, float threshold)
        {
            float h = Mathf.Sin(x * 12.9898f + y * 78.233f + seed * 37.719f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h < threshold ? 1f : 0f;
        }

        /// <summary>软圆斑：径向渐隐。</summary>
        private static float SoftDot(int x, int y, int w, int h, float r)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(1f - dist / r);
        }

        /// <summary>圆环：d ∈ [r*inner, r*outer]，边缘 1px 软。</summary>
        private static float Ring(int x, int y, int w, int h, float r, float inner, float outer)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float lo = r * inner;
            float hi = r * outer;
            if (dist < lo - 1f || dist > hi) return 0f;
            if (dist < lo) return dist - (lo - 1f);
            if (dist > hi - 1f) return hi - dist;
            return 1f;
        }

        /// <summary>v0.27.59 漫画小爆星（命中/爆点通用）：白核硬边 + 8 根细短芒，
        /// 替代原纯软圆 SoftDot，命中反馈带漫画爆裂感（21×21 小尺寸）。</summary>
        private static float MiniBurstAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            if (dist < R * 0.42f) return 1f;                            // 白核硬边
            if (dist > R * 0.95f) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            const int n = 8;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2f / n;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.055f;
                if (da > halfW) continue;
                a = Mathf.Max(a, (1f - da / halfW) * 0.9f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>v0.27.59 漫画四角闪光（Glint 替换）：十字长芒更细更尖 + 中心硬核，
        /// 替代原 Cross 短十字，爆点/高光瞬间带漫画星闪感。</summary>
        private static float MangaGlintAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            if (dist < R * 0.28f) return 1f;
            if (dist > R * 0.96f) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            for (int i = 0; i < 4; i++)
            {
                float a0 = i * Mathf.PI / 2f + Mathf.PI / 4f;   // 45° 斜向十字（星闪感）
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.045f;
                if (da > halfW) continue;
                a = Mathf.Max(a, (1f - da / halfW) * (1f - dist / R));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>奥术光膜护盾（v0.19.5，西幻奥术护盾观感）：
        /// 内部≈0.12 淡光膜（透明不遮人）→ 0.78~1.0 光边渐强到 0.6 → 外缘 1.18 处微晕渐隐。
        /// 圆形罩全身，替代原网格贴图护盾（shield_* 网格观感不符大众认知）。</summary>
        private static float ArcaneShieldAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float nd = dist / ((w - 1) * 0.5f);   // 0 中心 ~ 1 边缘
            if (nd > 1.18f) return 0f;
            if (nd < 0.78f) return 0.12f;                                   // 内部淡膜
            if (nd < 1.0f) return 0.12f + 0.48f * (nd - 0.78f) / 0.22f;    // 光边渐强
            return 0.60f * (1.18f - nd) / 0.18f;                            // 外缘微晕渐隐
        }

        // ---------------------------------------------------------- 元素细分图元（v0.19.8）--

        /// <summary>水波：内外双圈扩散环 + 少量水珠点（水系意象，圆形扩散不旋转）。</summary>
        private static float WaterWaveAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float nd = dist / ((w - 1) * 0.5f);
            // 外圈（0.62~0.95）+ 内圈（0.30~0.45）扩散环，柔边
            float a = 0f;
            if (nd > 0.62f && nd < 0.95f) a = 0.7f * Mathf.Min(1f, 0.95f - nd) * Mathf.Min(1f, nd - 0.62f) * 9f;
            if (nd > 0.30f && nd < 0.45f) a = Mathf.Max(a, 0.5f * Mathf.Min(1f, 0.45f - nd) * Mathf.Min(1f, nd - 0.30f) * 9f);
            // 水珠点
            if (nd < 0.22f) { float s = Mathf.Sin(x * 7.31f + y * 13.7f) * 0.5f + 0.5f; if (s > 0.75f) a = Mathf.Max(a, 0.4f); }
            return Mathf.Clamp01(a);
        }

        /// <summary>风刃：双交叉弧形刃（绕中心 45° 双弧，风系切割意象）。</summary>
        private static float WindBladeAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > (w - 1) * 0.48f) return 0f;
            // 双弧：|dx|≈|dy| 斜带（两条 45° 交叉弧）
            float u = Mathf.Abs(dx - dy);
            float v = Mathf.Abs(dx + dy);
            float a = 0f;
            // 弧带 1
            if (u < 2.6f && dist > 4f) a = Mathf.Max(a, 1f - u / 2.6f);
            // 弧带 2（垂直交叉）
            if (v < 2.6f && dist > 4f) a = Mathf.Max(a, 1f - v / 2.6f);
            // 边缘柔化
            float edge = (w - 1) * 0.48f - dist;
            if (edge < 2f) a *= Mathf.Clamp01(edge);
            return Mathf.Clamp01(a * 0.9f);
        }

        /// <summary>雷闪：主锯齿闪电（Z 字形折线，雷系击穿意象）。</summary>
        private static float ThunderBoltAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            float t = (x - cx) / (w - 1) * 2f;      // -1~1
            float yy = (y - cy) / (h - 1) * 2f;     // -1~1
            // 主闪电：x 从 -0.3 到 0.3 的锯齿折线，粗 1.6px
            float a = 0f;
            float target = 0.5f * Mathf.Sin(t * 9f + 1.3f) * Mathf.Clamp01(1f - Mathf.Abs(t) * 1.5f);
            if (Mathf.Abs(t) < 0.45f)
            {
                float d = Mathf.Abs(yy - target);
                if (d < 0.08f) a = Mathf.Max(a, 1f - d / 0.08f);
            }
            // 分支小叉
            float bt = 0.22f;
            if (Mathf.Abs(t - bt) < 0.1f)
            {
                float d = Mathf.Abs(yy - (target + 0.28f));
                if (d < 0.05f) a = Mathf.Max(a, 1f - d / 0.05f);
            }
            if (Mathf.Abs(t + bt) < 0.1f)
            {
                float d = Mathf.Abs(yy - (target - 0.28f));
                if (d < 0.05f) a = Mathf.Max(a, 1f - d / 0.05f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>土块：碎石岩块（随机斑点团，土系厚重意象）。</summary>
        private static float EarthRockAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > (w - 1) * 0.46f) return 0f;
            // 主体圆团 + 棱角（用菱形距离）
            float q = Mathf.Abs(dx) + Mathf.Abs(dy);
            float a = Mathf.Clamp01(1f - q / ((w - 1) * 0.46f));
            if (a < 0.05f) return 0f;
            // 岩缝（暗线）：q≈某值的窄缝
            float crack = Mathf.Abs(q - (w - 1) * 0.28f);
            if (crack < 1.2f) a *= 0.35f;
            return Mathf.Clamp01(a * 0.85f);
        }

        /// <summary>金属斩刃：月牙金属刃弧（金系锐利意象，与御剑 Blade 区分：更宽弧刃）。</summary>
        private static float MetalSlashAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            // 月牙弧：半径带 + 角度带
            if (dist < 6f || dist > (w - 1) * 0.48f) return 0f;
            float ang = Mathf.Atan2(dy, dx);       // -π~π
            float a = 0f;
            // 主弧：角度在 [0.15π, 0.62π]（右上方月牙）
            if (ang > 0.15f * Mathf.PI && ang < 0.62f * Mathf.PI)
            {
                float edge = Mathf.Min(dist - 6f, (w - 1) * 0.48f - dist);
                a = Mathf.Clamp01(edge / 3f) * 0.95f;
            }
            return a;
        }

        /// <summary>圣光：竖向光柱 + 顶部光环（光明系神圣意象）。</summary>
        private static float HolyLightAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            float dx = x - cx;
            float dy = y - (h - 1) * 0.5f;
            float a = 0f;
            // 光柱（中央窄带，纵向渐隐）
            if (Mathf.Abs(dx) < 4f)
            {
                float v = Mathf.Clamp01((h - 1) * 0.48f - Mathf.Abs(dy)) / ((h - 1) * 0.48f);
                a = Mathf.Max(a, (1f - Mathf.Abs(dx) / 4f) * v * 0.9f);
            }
            // 顶部光环（半径 8~13 的圆环）
            float dist = Mathf.Sqrt(dx * dx + (dy + (h - 1) * 0.42f) * (dy + (h - 1) * 0.42f));
            if (dist > 7f && dist < 13f)
            {
                float edge = Mathf.Min(dist - 7f, 13f - dist);
                a = Mathf.Max(a, Mathf.Clamp01(edge / 2.5f) * 0.8f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>暗影波：中心暗核 + 外扩暗波（黑暗系吞噬意象，圆形扩散）。</summary>
        private static float ShadowWaveAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float nd = dist / ((w - 1) * 0.5f);
            if (nd > 1.0f) return 0f;
            float a = 0f;
            // 暗核（中心实心，柔和）
            if (nd < 0.28f) a = 0.95f * (1f - nd / 0.28f);
            // 外扩波环（0.45~0.85 双环）
            if (nd > 0.45f && nd < 0.60f) a = Mathf.Max(a, 0.6f * Mathf.Min(1f, 0.60f - nd) * 8f);
            if (nd > 0.68f && nd < 0.85f) a = Mathf.Max(a, 0.4f * Mathf.Min(1f, 0.85f - nd) * 8f);
            return Mathf.Clamp01(a);
        }

        /// <summary>十字闪光：细十字。</summary>
        private static float Cross(int x, int y, int w, int h)
        {
            float dx = Mathf.Abs(x - (w - 1) * 0.5f);
            float dy = Mathf.Abs(y - (h - 1) * 0.5f);
            if (dx <= 0.8f || dy <= 0.8f) return 1f;
            return 0f;
        }

        // ---------------------------------------------------------- 战斗动作图元（v0.18.70）--

        /// <summary>确定性线性 hash（[0,1)）。</summary>
        private static float LinHash(int seed)
        {
            float h = Mathf.Sin(seed * 12.9898f + 78.233f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h;
        }

        /// <summary>点到线段距离。</summary>
        private static float SegDist(int x, int y, float ax, float ay, float bx, float by)
        {
            float px = x, py = y;
            float abx = bx - ax, aby = by - ay;
            float len2 = abx * abx + aby * aby;
            float t = len2 < 0.0001f ? 0f : Mathf.Clamp01(((px - ax) * abx + (py - ay) * aby) / len2);
            float cx = ax + abx * t, cy = ay + aby * t;
            float dx = px - cx, dy = py - cy;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>月牙剑弧（御剑横扫）：环形段（角度扇区 ±0.55rad），旋转交给粒子。
        /// v0.27.60 漫画化：主弧带更厚（亮芯+外晕双层）+ 弧尾带 3 根速度短线。</summary>
        private static float SlashAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f * 0.78f;
            float lo = r * 0.42f, hi = r * 0.72f;
            if (dist < lo - 1f || dist > hi) return 0f;
            float a = Mathf.Atan2(dy, dx);
            if (a < -0.55f || a > 0.55f) return 0f;   // 弧段朝右，旋转/翻转由粒子控制
            // 亮芯（内半）+ 外晕（外半，漫画双层弧）
            float alpha = 1f;
            if (dist < lo) alpha = dist - (lo - 1f);
            if (dist > hi - 1f) alpha = hi - dist;
            float arcMid = r * 0.57f;
            float coreB = Mathf.Clamp01(1f - Mathf.Abs(dist - arcMid) / (r * 0.10f));
            alpha = alpha * (0.45f + 0.55f * coreB);
            // 两端渐隐
            float edge = Mathf.Abs(a) > 0.42f ? (0.55f - Mathf.Abs(a)) / 0.13f : 1f;
            float ret = alpha * Mathf.Clamp01(edge);
            // 弧尾速度线（右下角 3 根短斜线，漫画斩击尾迹）
            for (int i = 0; i < 3; i++)
            {
                float sx = cx + r * 0.62f + i * r * 0.06f;
                float sy = cy + r * 0.40f - i * r * 0.12f;
                ret = Mathf.Max(ret, SegGlow(x, y, sx, sy, sx + r * 0.18f + i * r * 0.05f, sy, 1.3f) * 0.6f);
            }
            return Mathf.Clamp01(ret);
        }

        /// <summary>飞剑/剑气（长菱形条）：|dx|+3|dy| 窄条，两端尖。</summary>
        private static float BladeAt(int x, int y, int w, int h)
        {
            float dx = Mathf.Abs(x - (w - 1) * 0.5f);
            float dy = Mathf.Abs(y - (h - 1) * 0.5f);
            float t = (w - 1) * 0.5f;
            return Mathf.Clamp01(t + 0.8f - (dx + 3f * dy));
        }

        /// <summary>锯齿闪电（横向折线）：4 段确定性折点，线宽 1.4px。
        /// v0.27.60 漫画化：主干加粗（亮芯 1.6px + 外晕 3px）+ 中段 2 个闪电分支叉。</summary>
        private static float ZapAt(int x, int y, int w, int h)
        {
            float cy = (h - 1) * 0.5f;
            float x0 = 0f, y0 = cy;
            float amp = (h - 1) * 0.5f - 1.5f;
            float seg = (w - 1) / 4f;
            float min = 10f;
            float coreMin = 10f;
            for (int i = 1; i <= 4; i++)
            {
                float nx = seg * i;
                float ny = cy + (LinHash(i * 7 + 13) - 0.5f) * 2f * amp * (i == 4 ? 0.2f : 1f);
                min = Mathf.Min(min, SegDist(x, y, x0, y0, nx, ny));
                coreMin = Mathf.Min(coreMin, SegDist(x, y, x0, y0, nx, ny));
                // 中段分支叉（第 2、3 段各出一条斜叉）
                if (i == 2 || i == 3)
                {
                    float bx = (x0 + nx) * 0.5f;
                    float by = (y0 + ny) * 0.5f;
                    float dir = (LinHash(i * 3 + 5) - 0.5f) > 0f ? 1f : -1f;
                    float ex = bx + seg * 0.4f;
                    float ey = by + dir * amp * 1.1f;
                    min = Mathf.Min(min, SegDist(x, y, bx, by, ex, ey));
                }
                x0 = nx; y0 = ny;
            }
            if (min > 3f) return 0f;
            // 亮芯 + 外晕双层
            float glow = Mathf.Clamp01(1f - min / 3f);
            float coreA = coreMin <= 1.6f ? 1f : Mathf.Clamp01(1.6f - (coreMin - 1.6f) * 0.4f);
            return Mathf.Clamp01(glow * 0.35f + coreA * 0.8f);
        }

        /// <summary>地面放射裂纹：中心 6 条射线（角度 hash 抖动，线长 11~19px）。
        /// v0.27.60 漫画化：主干 6 条带毛刺分叉 + 中心裂核，裂纹更锐利。</summary>
        // v0.45.23：预生成战斗之神风格裂纹路径（随机游走+弹坑+三层效果）
        private static void BuildCrackPaths()
        {
            // 41x41图元，中心在(20,20)，弹坑半径约6
            float cx = 20f, cy = 20f;
            float crater = 6f;
            int count = 9; // 9条主干（战斗之神是8-11条）
            float minLen = 8f, maxLen = 16f;
            
            var segs = new System.Collections.Generic.List<float>();
            var segW = new System.Collections.Generic.List<float>();
            var rubble = new System.Collections.Generic.List<Vector2>();
            
            System.Random rng = new System.Random(42); // 固定种子，和游戏一致
            
            // 8-11条主干，每条随机游走
            float baseAng = (float)rng.NextDouble() * Mathf.PI * 2f;
            for (int i = 0; i < count; i++)
            {
                float a = baseAng + i * Mathf.PI * 2f / count + ((float)rng.NextDouble() - 0.5f) * 0.6f;
                float len = Mathf.Lerp(minLen, maxLen, (float)rng.NextDouble());
                WalkCrack(segs, segW, cx, cy, 
                    cx + Mathf.Cos(a) * crater * 0.85f, 
                    cy + Mathf.Sin(a) * crater * 0.85f, 
                    a, len, true, rng);
            }
            
            // 散落碎石（6-17块）
            int rubbleCount = 6 + count;
            for (int i = 0; i < rubbleCount; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float d = crater * (1.3f + (float)rng.NextDouble() * 1.4f);
                rubble.Add(new Vector2(cx + Mathf.Cos(a) * d, cy + Mathf.Sin(a) * d));
            }
            
            _crackSegs = segs.ToArray();
            _crackSegW = segW.ToArray();
            _crackRubble = rubble.ToArray();
        }
        
        // v0.45.23：裂纹随机游走（战斗之神风格）
        private static void WalkCrack(System.Collections.Generic.List<float> segs, System.Collections.Generic.List<float> segW,
            float cx, float cy, float fx, float fy, float ang, float len, bool main, System.Random rng)
        {
            int steps = Mathf.RoundToInt(len);
            float prevX = fx, prevY = fy;
            
            for (int s = 0; s < steps; s++)
            {
                float k = s / (float)steps;
                ang += ((float)rng.NextDouble() - 0.5f) * 0.7f;
                fx += Mathf.Cos(ang);
                fy += Mathf.Sin(ang);
                
                // 记录线段
                segs.Add(prevX); segs.Add(prevY);
                segs.Add(fx); segs.Add(fy);
                
                // 线宽：近中心粗（2.2px），远中心细（0.8px）
                float w = main ? Mathf.Lerp(2.2f, 0.8f, k) : 1.2f;
                segW.Add(w);
                
                prevX = fx; prevY = fy;
                
                // 随机分支（7%概率）
                if (main && k > 0.2f && rng.NextDouble() < 0.07)
                {
                    float side = rng.NextDouble() < 0.5 ? -1f : 1f;
                    WalkCrack(segs, segW, cx, cy, fx, fy, 
                        ang + side * (0.5f + (float)rng.NextDouble() * 0.6f), 
                        3f + (float)rng.NextDouble() * len * 0.3f, false, rng);
                }
            }
        }
        
        private static float CrackAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            
            // v0.45.23：战斗之神风格——预生成随机游走裂纹路径
            if (_crackSegs != null && _crackSegs.Length > 0)
            {
                float minDist = 999f;
                for (int i = 0; i < _crackSegW.Length; i++)
                {
                    float x1 = _crackSegs[i * 4];
                    float y1 = _crackSegs[i * 4 + 1];
                    float x2 = _crackSegs[i * 4 + 2];
                    float y2 = _crackSegs[i * 4 + 3];
                    float wSeg = _crackSegW[i];
                    float d = SegDist(x, y, x1, y1, x2, y2);
                    if (d < wSeg)
                    {
                        float segA = 1f - d / wSeg;
                        if (segA > a) a = segA;
                    }
                }
            }
            
            // v0.45.23：弹坑效果（中心椭圆，带深度渐变）
            float dx = x - cx, dy = y - cy;
            float craterR = 6f;
            float e = Mathf.Sqrt((dx / craterR) * (dx / craterR) + (dy / craterR) * (dy / craterR));
            if (e <= 1f)
            {
                float depth = 1f - e;
                float craterA = Mathf.Lerp(0.45f, 0.85f, depth);
                if (craterA > a) a = craterA;
            }
            
            // v0.45.23：碎石效果（随机散点）
            if (_crackRubble != null)
            {
                for (int i = 0; i < _crackRubble.Length; i++)
                {
                    float rx = _crackRubble[i].x, ry = _crackRubble[i].y;
                    float d = Mathf.Sqrt((x - rx) * (x - rx) + (y - ry) * (y - ry));
                    if (d < 1.5f)
                    {
                        float rubbleA = 1f - d / 1.5f;
                        if (rubbleA > a) a = rubbleA * 0.85f;
                    }
                }
            }
            
            return Mathf.Clamp01(a);
        }

        /// <summary>符文法阵环：粗环 + 圆周 12 刻度（领域展开）。
        /// v0.26.19 叠加复合符文环装饰层（双环+对角符线+中心光点），法阵质感更复杂。</summary>
        /// <summary>v0.28.27：符文法阵改为**线稿**——细环 + 12 刻度 + 六芒星 + 核心双环，内部不再有实心色带</summary>
        private static float RuneRingAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            float a = 0f;

            // 1) 外细环（1px 线，不是色带）
            a = Mathf.Max(a, 1f - Mathf.Abs(d - r * 0.92f) / 0.95f);
            // 2) 内细环
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.70f) / 0.85f) * 0.85f);
            // 3) 环间 12 刻度（细短刺，只画在两道环之间）
            if (d > r * 0.70f && d < r * 0.92f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 12f;
                float kf = ang / step - Mathf.Floor(ang / step);
                float spread = Mathf.Min(kf, 1f - kf) * step * r;
                if (spread < 0.9f) a = Mathf.Max(a, 0.95f);
            }
            // 4) 六芒星（正反两个三角形，细线）
            float R = r * 0.56f;
            for (int tri = 0; tri < 2; tri++)
            {
                float off = tri == 0 ? 0f : Mathf.PI / 3f;
                for (int i = 0; i < 3; i++)
                {
                    float a1 = off + i * Mathf.PI * 2f / 3f;
                    float a2 = off + (i + 1) * Mathf.PI * 2f / 3f;
                    float x1 = cx + Mathf.Cos(a1) * R, y1 = cy + Mathf.Sin(a1) * R;
                    float x2 = cx + Mathf.Cos(a2) * R, y2 = cy + Mathf.Sin(a2) * R;
                    a = Mathf.Max(a, SegGlow(x, y, x1, y1, x2, y2, 0.85f) * 0.9f);
                }
            }
            // 5) 核心双细环 + 一点中心
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.20f) / 0.75f) * 0.8f);
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.12f) / 0.7f) * 0.7f);
            if (d < r * 0.05f) a = Mathf.Max(a, 0.9f);
            return Mathf.Clamp01(a);
        }

        /// <summary>兼容旧调用：基础环 = 上面的线稿环（不再有实心色带）</summary>
        private static float RuneRingBaseAt(int x, int y, int w, int h)
        {
            return RuneRingAt(x, y, w, h);
        }
        /// <summary>v0.28.40：身体泛光——沿身体轮廓的柔光环带（中间亮、内外双衰减）</summary>
        private static float BodyGlowAt(int x, int y, int w, int h)
        {
            float c = (w - 1) * 0.5f, R = (w - 1) * 0.5f;
            float dx = x - c, dy = y - c;
            float d = Mathf.Sqrt(dx * dx + dy * dy) / R;
            float band = Mathf.Abs(d - 0.82f);
            float a = Mathf.Clamp01(1f - band / 0.16f);
            return a * a;   // 二次衰减 = 柔光
        }
        // ---- v0.28.35 逐帧动画图元（每帧形状不同，播放时是"动画"而非静止贴图） ----
        private static Sprite[] BuildAnimBurst()
        {
            const int N = 6, S = 96;
            var arr = new Sprite[N];
            for (int f = 0; f < N; f++)
            {
                float k = f / (float)(N - 1);            // 0→1 展开
                float core = Mathf.Lerp(0.10f, 0.03f, k); // 核心缩小
                float pts = Mathf.Lerp(0.30f, 0.95f, k);  // 星芒外扩
                float thin = Mathf.Lerp(0.22f, 0.05f, k); // 芒尖变细
                arr[f] = MakeShaded(S, S, (x, y) =>
                {
                    float c = (S - 1) * 0.5f, R = (S - 1) * 0.5f;
                    float dx = x - c, dy = y - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / R;
                    float a = 0f;
                    if (d < core) a = 1f;
                    float ang = Mathf.Atan2(dy, dx);
                    float sec = Mathf.PI * 2f / 8f;
                    float kk = Mathf.Abs(ang % sec); if (kk > sec * 0.5f) kk = sec - kk;
                    float halfAng = sec * thin * (1f - d / Mathf.Max(0.01f, pts));
                    if (d < pts && kk < Mathf.Max(0.02f, halfAng) * d) a = Mathf.Max(a, Mathf.Lerp(1f, 0.35f, d / pts));
                    return a;
                }, (x, y) =>
                {
                    float c2 = (S - 1) * 0.5f, R2 = (S - 1) * 0.5f;
                    float dd = Mathf.Sqrt((x - c2) * (x - c2) + (y - c2) * (y - c2)) / R2;
                    return Mathf.Lerp(1f, 0.45f, Mathf.Clamp01(dd));   // 核心亮 → 边缘暗
                });
            }
            return arr;
        }

        private static Sprite[] BuildAnimSlash()
        {
            const int N = 5, S = 96;
            var arr = new Sprite[N];
            for (int f = 0; f < N; f++)
            {
                float k = f / (float)(N - 1);
                float span = Mathf.Lerp(0.55f, 1.15f, k);   // 弧长
                float thick = Mathf.Lerp(0.16f, 0.03f, k);  // 变薄
                float offset = Mathf.Lerp(-0.25f, 0.25f, k);
                arr[f] = Make(S, S, (x, y) =>
                {
                    float c = (S - 1) * 0.5f, R = (S - 1) * 0.5f;
                    float dx = (x - c) / R, dy = (y - c) / R;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float arc = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, offset * 180f)) * Mathf.Deg2Rad;
                    if (arc > span) return 0f;
                    float band = Mathf.Abs(d - 0.62f);
                    if (band > thick) return 0f;
                    float fade = 1f - Mathf.Clamp01(arc / span);
                    return Mathf.Clamp01((1f - band / thick) * fade * 1.2f);
                });
            }
            return arr;
        }

        private static Sprite[] BuildAnimRing()
        {
            const int N = 5, S = 96;
            var arr = new Sprite[N];
            for (int f = 0; f < N; f++)
            {
                float k = f / (float)(N - 1);
                float radius = Mathf.Lerp(0.15f, 0.92f, k);
                float thick = Mathf.Lerp(0.10f, 0.02f, k);
                float alpha = Mathf.Lerp(1f, 0.25f, k);
                arr[f] = Make(S, S, (x, y) =>
                {
                    float c = (S - 1) * 0.5f, R = (S - 1) * 0.5f;
                    float dx = (x - c) / R, dy = (y - c) / R;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float band = Mathf.Abs(d - radius);
                    if (band > thick) return 0f;
                    return Mathf.Clamp01(1f - band / thick) * alpha;
                });
            }
            return arr;
        }
        /// <summary>v0.28.29：高精度神圣法阵（256px 纯线稿）——外双符环 + 12 符格 + 八剑芒 + 内六芒星 + 闪电弧 + 核心菱光。
        /// 结构全部按参考图的层次：环→符→剑→星→电→核，无实心填充。</summary>
        private static float DivineCircleAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float lineW = 1.35f;
            float a = 0f;

            // 1) 外环 + 次外环（双线）
            a = Mathf.Max(a, 1f - Mathf.Abs(d - r * 0.96f) / lineW);
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.90f) / (lineW * 0.85f)) * 0.9f);
            // 2) 内环 + 内次环
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.72f) / lineW) * 0.95f);
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.66f) / (lineW * 0.8f)) * 0.8f);

            // 3) 符格带（0.72r~0.90r）：12 个方框符，框内随机小笔画
            if (d > r * 0.72f && d < r * 0.90f)
            {
                float step = Mathf.PI * 2f / 12f;
                float k = (ang + Mathf.PI) / step;
                int idx = Mathf.FloorToInt(k);
                float kf = k - idx;
                float mid = 0.5f;
                float boxHalf = 0.20f;
                if (Mathf.Abs(kf - mid) < boxHalf)
                {
                    float rad = (d - r * 0.72f) / (r * 0.18f);          // 0..1
                    bool box = Mathf.Abs(kf - mid) > boxHalf - 0.035f || rad < 0.06f || rad > 0.94f;
                    if (box) a = Mathf.Max(a, 0.9f);
                    else
                    {
                        // 符内笔画：每格用 idx 决定 3 笔画中的两条
                        int s1 = idx % 3, s2 = (idx + 1) % 3;
                        bool stroke = false;
                        if (s1 == 0) stroke |= Mathf.Abs(rad - 0.45f) < 0.06f;
                        if (s1 == 1) stroke |= Mathf.Abs(rad - 0.65f) < 0.06f;
                        if (s1 == 2) stroke |= Mathf.Abs(kf - mid) < 0.02f;
                        if (s2 == 0) stroke |= Mathf.Abs(rad - 0.30f) < 0.05f && Mathf.Abs(kf - mid) > 0.07f;
                        if (s2 == 1) stroke |= Mathf.Abs(rad - 0.78f) < 0.05f && Mathf.Abs(kf - mid) > 0.07f;
                        if (s2 == 2) stroke |= Mathf.Abs(kf - mid - 0.09f) < 0.018f;
                        if (stroke) a = Mathf.Max(a, 0.72f);
                    }
                }
            }

            // 4) 八剑芒（0.30r~0.66r 的细长菱形，带中脊线）
            for (int i = 0; i < 8; i++)
            {
                float ba = Mathf.PI * 2f / 8f * i + Mathf.PI / 8f;
                float ux = Mathf.Cos(ba), uy = Mathf.Sin(ba);
                float along = dx * ux + dy * uy;              // 沿剑轴
                float perp = Mathf.Abs(dx * -uy + dy * ux);   // 垂直剑轴
                if (along < r * 0.16f || along > r * 0.68f) continue;
                float t = (along - r * 0.16f) / (r * 0.52f);   // 0 根部 → 1 剑尖
                float halfW = r * (0.055f * (1f - t) * (1f - t) + 0.004f);
                if (perp < halfW) a = Mathf.Max(a, 0.95f);
                if (perp < 0.55f && t > 0.05f) a = Mathf.Max(a, 1f);   // 中脊高光
                // 剑柄横挡
                if (Mathf.Abs(along - r * 0.19f) < 0.9f && perp < halfW * 3.2f) a = Mathf.Max(a, 0.9f);
            }

            // 5) 内六芒星（两枚三角，细线）
            float R6 = r * 0.34f;
            for (int tri = 0; tri < 2; tri++)
            {
                float off = tri == 0 ? Mathf.PI / 2f : Mathf.PI / 2f + Mathf.PI / 3f;
                for (int i = 0; i < 3; i++)
                {
                    float a1 = off + i * Mathf.PI * 2f / 3f, a2 = off + (i + 1) * Mathf.PI * 2f / 3f;
                    a = Mathf.Max(a, SegGlow(x, y, cx + Mathf.Cos(a1) * R6, cy + Mathf.Sin(a1) * R6,
                                                   cx + Mathf.Cos(a2) * R6, cy + Mathf.Sin(a2) * R6, 0.9f) * 0.85f);
                }
            }

            // 6) 闪电弧（环内随机折线，按坐标哈希稳定）
            int seed = (x * 73856093) ^ (y * 19349663);
            for (int arc = 0; arc < 3; arc++)
            {
                float baseAng = (arc * 2.1f) + (Mathf.Abs(seed) % 100) * 0.01f;
                float prevX = cx + Mathf.Cos(baseAng) * r * 0.30f, prevY = cy + Mathf.Sin(baseAng) * r * 0.30f;
                for (int seg = 1; seg <= 5; seg++)
                {
                    float rr = r * (0.30f + seg * 0.075f);
                    float jitter = ((Mathf.Abs(seed >> (seg * 3)) % 100) / 100f - 0.5f) * 0.22f;
                    float aa = baseAng + jitter;
                    float nx2 = cx + Mathf.Cos(aa) * rr, ny2 = cy + Mathf.Sin(aa) * rr;
                    a = Mathf.Max(a, SegGlow(x, y, prevX, prevY, nx2, ny2, 0.75f) * 0.8f);
                    prevX = nx2; prevY = ny2;
                }
            }

            // 7) 核心菱光 + 中心一点
            float diamond = Mathf.Abs(dx) + Mathf.Abs(dy);
            a = Mathf.Max(a, (1f - Mathf.Abs(diamond - r * 0.10f) / 1.2f) * 0.95f);
            if (d < r * 0.028f) a = Mathf.Max(a, 1f);
            return Mathf.Clamp01(a);
        }
        // ---- v0.27.13b 觉醒大场面图案函数（四层复合法阵 + 双层反旋光柱环）----

        /// <summary>觉醒法阵（128px 四层复合）：外圈 24 芒星放射 + 芒尖短刺、中圈 12 符文符点连弧、
        /// 内层六芒星双向嵌套、核心三同心细环 + 十字星芒。极坐标对称合成，粒子 Spin 旋转动画。</summary>
        private static float MegaBurstAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            float a = 0f;

            // 层1：外圈 24 芒星环（刻度亮 + 环体暗）
            float ring1 = r * 0.90f;
            if (Mathf.Abs(d - ring1) < 2.6f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 24f;
                float k = ang / step; float kf = k - Mathf.Floor(k);
                float spread = Mathf.Min(kf, 1f - kf) * step;
                float edge = 1f - Mathf.Abs(d - ring1) / 2.6f;
                if (spread < step * 0.14f) a = Mathf.Max(a, edge);
                else a = Mathf.Max(a, edge * 0.32f);
            }
            // 芒尖：24 条放射短刺（外扩到画布缘，尖端渐隐）
            if (d >= ring1 && d <= r * 1.0f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 24f;
                float k = ang / step; float kf = k - Mathf.Floor(k);
                if (Mathf.Min(kf, 1f - kf) * step < step * 0.09f)
                {
                    float t = (d - ring1) / Mathf.Max(1f, r * 1.0f - ring1);
                    a = Mathf.Max(a, (1f - t) * 0.85f);
                }
            }

            // 层2：中圈 12 符文符点（粗点 + 细连弧）
            float ring2 = r * 0.66f;
            if (Mathf.Abs(d - ring2) < 1.8f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 12f;
                float k = ang / step; float kf = k - Mathf.Floor(k);
                float spread = Mathf.Min(kf, 1f - kf) * step;
                float edge = 1f - Mathf.Abs(d - ring2) / 1.8f;
                if (spread < step * 0.30f) a = Mathf.Max(a, edge * 0.95f);
                else a = Mathf.Max(a, edge * 0.28f);
            }

            // 层3：内层六芒星（正反两个等边三角形嵌套）
            float r3 = r * 0.50f;
            for (int i = 0; i < 3; i++)
            {
                float ang = i * Mathf.PI * 2f / 3f;
                float px = cx + Mathf.Cos(ang) * r3, py = cy + Mathf.Sin(ang) * r3;
                float qx = cx + Mathf.Cos(ang + Mathf.PI * 2f / 3f) * r3, qy = cy + Mathf.Sin(ang + Mathf.PI * 2f / 3f) * r3;
                a = Mathf.Max(a, SegGlow(x, y, px, py, qx, qy, 1.6f));
                float r4 = r3 * 0.82f;
                float ux = cx + Mathf.Cos(ang + Mathf.PI / 3f) * r4, uy = cy + Mathf.Sin(ang + Mathf.PI / 3f) * r4;
                float vx = cx + Mathf.Cos(ang + Mathf.PI) * r4, vy = cy + Mathf.Sin(ang + Mathf.PI) * r4;
                a = Mathf.Max(a, SegGlow(x, y, ux, uy, vx, vy, 1.1f));
            }

            // 层4：核心三同心细环 + 中心亮斑 + 十字星芒
            for (int i = 0; i < 3; i++)
            {
                float rr = r * (0.16f + i * 0.09f);
                float lo = rr * 0.78f, hi = rr;
                if (d >= lo && d <= hi)
                {
                    float e = Mathf.Min(d - lo, hi - d);
                    a = Mathf.Max(a, Mathf.Clamp01(e + 0.5f) * 0.65f);
                }
            }
            if (d < r * 0.13f) a = Mathf.Max(a, 1f - d / Mathf.Max(1f, r * 0.13f));
            a = Mathf.Max(a, SegGlow(x, y, cx - r * 0.28f, cy, cx + r * 0.28f, cy, 1.1f));
            a = Mathf.Max(a, SegGlow(x, y, cx, cy - r * 0.28f, cx, cy + r * 0.28f, 1.1f));

            return Mathf.Clamp01(a);
        }

        /// <summary>v0.27.52 基因双螺旋：两股正弦光带 + 峰值碱基对横档 + 顶底端点光点（DNA 意象，非圆）</summary>
        private static float GeneHelixAt(int x, int y, int w, int h)
        {
            float cy = (h - 1) * 0.5f;
            float t = h > 1 ? y / (float)(h - 1) : 0f;
            float theta = t * 6.2831853f * 3f; // 3 个周期
            float amp = w * 0.17f;
            float x1 = cy + Mathf.Sin(theta) * amp;
            float x2 = cy - Mathf.Sin(theta) * amp;
            float a = 0f;

            // 两股主链（线宽 ~2.2px，中心最亮）
            float d1 = Mathf.Abs(x - x1);
            float d2 = Mathf.Abs(x - x2);
            if (d1 <= 2.2f) a = Mathf.Max(a, Mathf.Clamp01(1f - (d1 - 0.6f) / 1.6f));
            if (d2 <= 2.2f) a = Mathf.Max(a, Mathf.Clamp01(1f - (d2 - 0.6f) / 1.6f));

            // 碱基对横档：两股间距最大处（|sin|≈1）连接
            float phase = Mathf.Abs(Mathf.Sin(theta));
            if (phase > 0.80f)
            {
                float lo = Mathf.Min(x1, x2), hi = Mathf.Max(x1, x2);
                if (x >= lo && x <= hi) a = Mathf.Max(a, 0.42f);
            }

            // 顶/底端点光点
            float rEnd = w * 0.045f;
            float topY = h * 0.04f, botY = h * 0.96f;
            float dTop = Mathf.Sqrt((x - cy) * (x - cy) + (y - topY) * (y - topY));
            float dBot = Mathf.Sqrt((x - cy) * (x - cy) + (y - botY) * (y - botY));
            if (dTop < rEnd) a = Mathf.Max(a, 1f - dTop / rEnd);
            if (dBot < rEnd) a = Mathf.Max(a, 1f - dBot / rEnd);

            return Mathf.Clamp01(a);
        }

        /// <summary>v0.27.58 线条星（非实体星芒）：N 顶点圆周均布，每步跳 step 个顶点连线段——
        /// step=2 即一笔画星形线（五芒/六芒/多芒均适用），内部镂空，仅线段有 alpha（SegGlow 线宽 1.8px）。</summary>
        private static float LineStarAt(int x, int y, int w, int h, int pts, int step, float r)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            for (int i = 0; i < pts; i++)
            {
                float ang1 = i * Mathf.PI * 2f / pts - Mathf.PI / 2f;          // 起点（尖角朝上）
                float ang2 = (i + step) * Mathf.PI * 2f / pts - Mathf.PI / 2f;  // 终点（隔 step 顶点）
                float x1 = cx + Mathf.Cos(ang1) * r, y1 = cy + Mathf.Sin(ang1) * r;
                float x2 = cx + Mathf.Cos(ang2) * r, y2 = cy + Mathf.Sin(ang2) * r;
                a = Mathf.Max(a, SegGlow(x, y, x1, y1, x2, y2, 1.8f));
            }
            return Mathf.Clamp01(a);
        }

        // ================================================================
        // v0.27.59 漫画动漫特效图元库：日漫式程序化图元
        // （速度线/集中线/爆裂星芒/冲击环/烟云/卡通闪电/斩击/网点/冲刺星/拟声框）
        // 全部白膜 alpha 生成，颜色由粒子 Grad 统一染；Sized 由调用方控制。
        // ================================================================

        /// <summary>确定性随机 0~1（图元内部 hash 抖动用，输入不依赖像素坐标）。</summary>
        private static float Rand01(int a, int seed)
        {
            float h = Mathf.Sin(a * 12.9898f + seed * 78.233f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h;
        }

        /// <summary>角度差取 [-π, π]。</summary>
        private static float AngDelta(float ang, float baseAng)
        {
            float d = ang - baseAng;
            while (d > Mathf.PI) d -= Mathf.PI * 2f;
            while (d < -Mathf.PI) d += Mathf.PI * 2f;
            return d;
        }

        /// <summary>速度线（冲刺/爆发背景）：从中心向外放射的短线簇，每根线径向长度与宽度
        /// 由 hash 抖动（n=8 稀疏 / n=16 密集），中段最强、首尾渐隐，漫画冲刺感。</summary>
        private static float MangaSpeedLinesAt(int x, int y, int w, int h, int n)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist < R * 0.12f || dist > R) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            float step = Mathf.PI * 2f / n;
            float a = 0f;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step + Rand01(i, 7) * step * 0.4f;   // 每根线角向微抖动
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.05f + Rand01(i, 11) * 0.06f;        // 线宽 0.05~0.11 rad
                if (da > halfW) continue;
                float r0 = R * (0.16f + Rand01(i, 3) * 0.10f);      // 起始半径
                float r1 = R * (0.42f + Rand01(i, 5) * 0.30f);      // 结束半径（长短不一）
                if (dist < r0 || dist > r1) continue;
                // 中段强、两端渐隐
                float fade = Mathf.Min(1f, (dist - r0) / (R * 0.05f)) * Mathf.Min(1f, (r1 - dist) / (R * 0.05f));
                a = Mathf.Max(a, (1f - da / halfW) * fade);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>集中线（震惊/领域/天威背景）：24 根从中心向外延伸到边缘的细放射线，
        /// 中心留出核心空区，线细而密，构成"一切向焦点汇聚"的漫画压迫感。</summary>
        private static float MangaFocusLinesAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist < R * 0.14f || dist > R * 0.96f) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            const int n = 24;
            float step = Mathf.PI * 2f / n;
            float a = 0f;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step;
                float da = Mathf.Abs(AngDelta(ang, a0));
                if (da > 0.028f) continue;                              // 细线
                a = Mathf.Max(a, 1f - da / 0.028f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>爆裂星芒（爆炸/暴击/大招核心）：白核（硬边亮心）+ 16 根细长锯齿长芒
        /// （每根芒根部宽尖端细、边缘正弦抖动=手绘锯齿感）+ 8 根交错短芒，日漫爆炸符号。</summary>
        private static float MangaBurstStarAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            // 白核
            float a = 0f;
            if (dist < R * 0.16f) a = 1f;
            else if (dist < R * 0.20f) a = Mathf.Max(a, 1f - (dist - R * 0.16f) / (R * 0.04f));
            if (dist < R * 0.10f) return 1f;
            float ang = Mathf.Atan2(dy, dx);
            // 长芒 16 根：锯齿边缘（径向正弦抖动）
            for (int i = 0; i < 16; i++)
            {
                float a0 = i * Mathf.PI * 2f / 16f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float wobble = 0.72f + 0.28f * Mathf.Sin(dist * 0.55f + i * 1.7f);  // 锯齿边
                float halfW = 0.030f * wobble + 0.012f * (1f - dist / R);            // 根部宽尖端细
                if (da > halfW) continue;
                if (dist < R * 0.16f || dist > R * 0.92f) continue;
                float edge = (1f - da / halfW) * Mathf.Min(1f, (R * 0.92f - dist) / (R * 0.08f));
                a = Mathf.Max(a, edge);
            }
            // 交错短芒 8 根（半长，加层）
            for (int i = 0; i < 8; i++)
            {
                float a0 = (i + 0.5f) * Mathf.PI * 2f / 8f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.022f;
                if (da > halfW) continue;
                if (dist < R * 0.16f || dist > R * 0.55f) continue;
                a = Mathf.Max(a, (1f - da / halfW) * 0.8f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>漫画冲击环（震荡波/威压）：粗高亮圆环 + 环外 24 根放射短线簇
        /// （线长 hash 抖动），环与线构成"咚！"式冲击波符号。</summary>
        private static float MangaImpactRingAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 粗环
            float rLo = R * 0.44f, rHi = R * 0.52f;
            if (dist >= rLo && dist <= rHi)
                a = Mathf.Max(a, Mathf.Min(1f, Mathf.Min(dist - rLo, rHi - dist) * 3f));
            // 环外放射短线 24 根
            float ang = Mathf.Atan2(dy, dx);
            const int n = 24;
            float step = Mathf.PI * 2f / n;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.05f;
                if (da > halfW) continue;
                float r0 = R * 0.52f;
                float r1 = R * (0.58f + Rand01(i, 13) * 0.22f);
                if (dist < r0 || dist > r1) continue;
                a = Mathf.Max(a, (1f - da / halfW) * 0.85f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>漫画烟云（爆裂余烬/碰撞烟）：三团 blob 软边圆叠加（左大右小上中），
        /// 中心高光小核，圆团边缘 hash 碎点，日漫爆炸云符号。</summary>
        private static float MangaCloudAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float R = (w - 1) * 0.5f;
            // 三个 blob：中心/左/右（半径递减）
            float[,] blobs =
            {
                { cx - R * 0.30f, cy + R * 0.06f, R * 0.46f },
                { cx + R * 0.26f, cy - R * 0.02f, R * 0.38f },
                { cx + R * 0.02f, cy - R * 0.24f, R * 0.34f }
            };
            float a = 0f;
            for (int b = 0; b < 3; b++)
            {
                float bdx = x - blobs[b, 0], bdy = y - blobs[b, 1];
                float d = Mathf.Sqrt(bdx * bdx + bdy * bdy);
                float r = blobs[b, 2];
                if (d < r)
                    a = Mathf.Max(a, 1f - d / r);
            }
            // 中心高光核
            float cdx = x - cx, cdy = y - cy;
            float cd = Mathf.Sqrt(cdx * cdx + cdy * cdy);
            if (cd < R * 0.12f) a = Mathf.Max(a, 1f);
            else if (cd < R * 0.20f) a = Mathf.Max(a, 1f - (cd - R * 0.12f) / (R * 0.08f));
            return Mathf.Clamp01(a);
        }

        /// <summary>卡通闪电（雷击/天劫）：主 Z 字形粗折线（5 折）+ 双分支细叉，
        /// 线宽 2.6px 亮白，末端渐隐，比原 ThunderBolt 更粗更漫画。</summary>
        private static float ToonBoltAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            // 主折线（竖贯画面，锯齿走向）
            float[,] segs =
            {
                { cx - 6f, cy - Rf(w) * 0.78f, cx + 16f, cy - Rf(w) * 0.30f },
                { cx + 16f, cy - Rf(w) * 0.30f, cx - 20f, cy + Rf(w) * 0.12f },
                { cx - 20f, cy + Rf(w) * 0.12f, cx + 14f, cy + Rf(w) * 0.50f },
                { cx + 14f, cy + Rf(w) * 0.50f, cx - 4f, cy + Rf(w) * 0.80f }
            };
            for (int i = 0; i < 4; i++)
                a = Mathf.Max(a, SegGlow(x, y, segs[i, 0], segs[i, 1], segs[i, 2], segs[i, 3], 2.6f));
            // 分支小叉
            a = Mathf.Max(a, SegGlow(x, y, cx + 16f, cy - Rf(w) * 0.30f, cx + 40f, cy - Rf(w) * 0.52f, 1.6f) * 0.8f);
            a = Mathf.Max(a, SegGlow(x, y, cx - 20f, cy + Rf(w) * 0.12f, cx - 42f, cy + Rf(w) * 0.02f, 1.6f) * 0.8f);
            return Mathf.Clamp01(a);
        }

        /// <summary>最大半径辅助。</summary>
        private static float Rf(int w) { return (w - 1) * 0.5f; }

        /// <summary>漫画斩击（刀光/剑气）：粗月牙弧带（内亮外软）+ 尾部 4 根速度短线，
        /// 弧带角度 80°，开口向右，符合右手斩击方向。</summary>
        private static float MangaSlashAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            // 月牙弧带：角度 [20°, 100°]（右下开口），径向 [0.40R, 0.62R]，内亮外软
            float aLo = 20f * Mathf.Deg2Rad, aHi = 100f * Mathf.Deg2Rad;
            if (ang >= aLo && ang <= aHi)
            {
                float rLo = R * 0.40f, rHi = R * 0.62f;
                if (dist >= rLo && dist <= rHi)
                {
                    float core = Mathf.Min(1f, (rHi - dist) / (R * 0.10f));   // 内侧亮
                    float arcFade = Mathf.Min(1f, (ang - aLo) / (R * 0.02f)) * Mathf.Min(1f, (aHi - ang) / (R * 0.02f));
                    a = Mathf.Max(a, core * arcFade);
                }
            }
            // 尾部速度线（月牙右端开口处向后延伸，3 根短斜线）
            for (int i = 0; i < 3; i++)
            {
                float sy = cy + R * 0.30f - i * R * 0.16f;
                float sx = cx + R * 0.58f + i * R * 0.06f;
                a = Mathf.Max(a, SegGlow(x, y, sx, sy, sx + R * (0.16f + i * 0.06f), sy, 1.4f) * 0.7f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>网点渐变（漫画阴影/领域/幻境背景）：规则圆点阵列，点径从中心向外渐大，
        /// 形成漫画网点阴影的"渐变密度"质感（纯白 alpha，颜色由渲染器染）。</summary>
        private static float HalftoneAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            // 网格点（cell=6px）
            const float cell = 6f;
            float gx = (Mathf.Floor(x / cell) + 0.5f) * cell;
            float gy = (Mathf.Floor(y / cell) + 0.5f) * cell;
            float pdx = x - gx, pdy = y - gy;
            float pd = Mathf.Sqrt(pdx * pdx + pdy * pdy);
            // 点半径：中心 0.9 → 边缘 2.4（向外渐大=阴影渐浓）
            float pr = 0.9f + (dist / R) * 1.5f;
            if (pd < pr) return Mathf.Clamp01(1f - pd / pr);
            return 0f;
        }

        /// <summary>冲刺星（位移/瞬步残影）：12 根超细长芒（比爆裂星更细更长，尖端如针）
        /// + 中心亮核，动漫冲刺拖尾符号。</summary>
        private static float SpeedStarAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            if (dist < R * 0.10f) return 1f;
            if (dist > R * 0.94f) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            const int n = 12;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2f / n;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.016f + 0.006f * (1f - dist / R);   // 细如针
                if (da > halfW) continue;
                a = Mathf.Max(a, 1f - da / halfW);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>拟声框（大招定格/效果音框）：12 角锯齿星形外框（内径 0.70R / 外径 0.94R 交替，
        /// 线段描边 2.2px），中心大空区留白，日漫"轰/咚/爆"冲击边框符号。</summary>
        private static float ImpactFrameAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float R = (w - 1) * 0.5f;
            const int n = 12;
            float a = 0f;
            for (int i = 0; i < n; i++)
            {
                float ang1 = i * Mathf.PI * 2f / n - Mathf.PI / 2f;
                float ang2 = (i + 1) * Mathf.PI * 2f / n - Mathf.PI / 2f;
                float r1 = (i % 2 == 0) ? R * 0.70f : R * 0.94f;   // 内外径交替=锯齿
                float r2 = ((i + 1) % 2 == 0) ? R * 0.70f : R * 0.94f;
                float x1 = cx + Mathf.Cos(ang1) * r1, y1 = cy + Mathf.Sin(ang1) * r1;
                float x2 = cx + Mathf.Cos(ang2) * r2, y2 = cy + Mathf.Sin(ang2) * r2;
                a = Mathf.Max(a, SegGlow(x, y, x1, y1, x2, y2, 2.2f));
            }
            return Mathf.Clamp01(a);
        }

        // ---------------------------------------------------------- v0.27.60 第二批漫画图元 --

        /// <summary>漫画火焰（燃烧/火系爆发）：底部宽焰座 + 3 层锯齿焰舌（外焰半透明、
        /// 中焰实亮、内芯白炽），顶端分叉成双焰尖，日漫燃烧符号感。</summary>
        private static float MangaFlameAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.72f;
            float dx = (x - cx) / (w * 0.40f);
            float dy = (y - cy) / (h * 0.42f);
            float a = 0f;
            // 主焰体：心形上尖（火焰主体）
            float body = 1f - Mathf.Sqrt(dx * dx + dy * dy);
            // 顶部双焰尖（两股分叉）
            float tipL = 1f - Mathf.Sqrt((dx + 0.34f) * (dx + 0.34f) + (dy - 0.5f) * (dy - 0.5f) * 1.6f);
            float tipR = 1f - Mathf.Sqrt((dx - 0.34f) * (dx - 0.34f) + (dy - 0.5f) * (dy - 0.5f) * 1.6f);
            float flame = Mathf.Max(body, Mathf.Max(tipL, tipR));
            if (flame > 0f)
            {
                // 外焰（边缘柔）
                a = Mathf.Max(a, flame * 0.5f);
                // 中焰（内圈实亮）
                float mid = 1f - Mathf.Sqrt(dx * dx * 1.6f + dy * dy * 1.8f);
                if (mid > 0f) a = Mathf.Max(a, mid * 0.85f);
                // 白炽内芯（底部核心高光）
                float core = 1f - Mathf.Sqrt(dx * dx * 2.4f + dy * dy * 2.2f) - 0.35f;
                if (core > 0f) a = Mathf.Max(a, core + 0.35f);
            }
            // 底部横向锯齿（焰座边缘刺）
            if (Mathf.Abs(dy + 0.55f) < 0.06f && Mathf.Abs(dx) < 0.55f)
            {
                float saw = 0.55f - Mathf.Abs(dx);
                a = Mathf.Max(a, saw * 2.2f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>冰晶碎裂（冰系爆裂）：六角主冰晶（中心棱线 + 中空面）+ 6 根放射碎晶棱刺
        /// （长短交替）+ 尖端小分叉，日漫冰系碎裂符号感。</summary>
        private static float MangaIceBurstAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            // 六角主晶：6 条主棱线（中心到 R*0.5 尖点）
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3f - Mathf.PI / 2f;
                float tipR = R * 0.52f;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, cx + Mathf.Cos(a0) * tipR, cy + Mathf.Sin(a0) * tipR, 2.4f));
                // 棱线中段加粗菱形（晶面感）
                float mAng = AngDelta(ang, a0);
                float mDist = Mathf.Abs(mAng) < 0.13f ? 1f : 0f;
                if (mDist > 0f && dist < tipR && dist > R * 0.10f)
                    a = Mathf.Max(a, (1f - Mathf.Abs(mAng) / 0.13f) * 0.5f);
            }
            // 放射碎晶棱刺（长短交替 12 根）
            for (int i = 0; i < 12; i++)
            {
                float a0 = i * Mathf.PI / 6f - Mathf.PI / 2f;
                float len = (i % 2 == 0) ? R * 0.88f : R * 0.66f;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, cx + Mathf.Cos(a0) * len, cy + Mathf.Sin(a0) * len, 1.1f) * 0.8f);
            }
            // 中心冰核（小六角实心高光）
            if (dist < R * 0.14f) a = Mathf.Max(a, 0.9f);
            return Mathf.Clamp01(a);
        }

        /// <summary>漫画烟圈（击飞"砰"爆散烟）：中心小烟核 + 6 团烟球围绕 + 放射短线
        /// （卡通爆散符号，受击/击飞/瞬移消散）。</summary>
        private static float MangaPoofAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 中心烟核（实心淡团）
            if (dist < R * 0.22f) a = Mathf.Max(a, 1f - dist / (R * 0.22f));
            // 6 团围绕烟球（半径 0.14R，位于 0.42R 圆周）
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3f + LinHash(i + 3) * 0.2f;
                float bcx = cx + Mathf.Cos(a0) * R * 0.42f;
                float bcy = cy + Mathf.Sin(a0) * R * 0.42f;
                float bd = Mathf.Sqrt((x - bcx) * (x - bcx) + (y - bcy) * (y - bcy));
                if (bd < R * 0.16f) a = Mathf.Max(a, (1f - bd / (R * 0.16f)) * 0.75f);
            }
            // 放射短线（烟圈外缘 8 根）
            for (int i = 0; i < 8; i++)
            {
                float a0 = i * Mathf.PI / 4f + LinHash(i + 11) * 0.3f;
                float sx = cx + Mathf.Cos(a0) * R * 0.60f;
                float sy = cy + Mathf.Sin(a0) * R * 0.60f;
                float ex = cx + Mathf.Cos(a0) * R * 0.82f;
                float ey = cy + Mathf.Sin(a0) * R * 0.82f;
                a = Mathf.Max(a, SegGlow(x, y, sx, sy, ex, ey, 1.3f) * 0.6f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>全屏速度线（瞬移/超高速/大招背景）：64 根全屏放射细线，长度/线宽抖动，
        /// 中心 1/6 留空（主体不被遮挡），日漫速度线背景符号。</summary>
        private static float MangaRingSpeedAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist < R * 0.16f) return 0f;   // 中心留空
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            const int n = 64;
            float step = Mathf.PI * 2f / n;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step + LinHash(i * 3 + 1) * step * 0.6f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.012f + LinHash(i * 5 + 7) * 0.02f;
                if (da > halfW) continue;
                float len = R * (0.40f + LinHash(i * 7 + 13) * 0.55f);
                if (dist > len) continue;
                a = Mathf.Max(a, (1f - dist / len) * (0.45f + LinHash(i * 11 + 5) * 0.4f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>拳路爆星（近战重击/突进）：水平直线冲击轨迹（前亮后淡）+ 前端爆裂星
        /// （4 短芒 + 白核），日漫重击符号。</summary>
        private static float MangaPunchStarAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 冲击轨迹：右向水平线（从 -0.45R 到 +0.5R），前粗后细
            float t = (dx + R * 0.45f) / (R * 0.95f);
            if (t >= 0f && t <= 1f && Mathf.Abs(dy) < R * 0.05f)
            {
                float th = R * (0.10f - t * 0.05f);
                float lineA = Mathf.Clamp01(th + 0.5f - Mathf.Abs(dy));
                a = Mathf.Max(a, lineA * (0.4f + t * 0.55f));
            }
            // 前端爆裂星（白核 + 8 短芒，位于 +0.5R）
            float sx = cx + R * 0.50f, sy = cy;
            float sd = Mathf.Sqrt((x - sx) * (x - sx) + (y - sy) * (y - sy));
            if (sd < R * 0.12f) a = Mathf.Max(a, 1f);
            if (sd > R * 0.12f && sd < R * 0.30f)
            {
                float ang = Mathf.Atan2(y - sy, x - sx);
                const int m = 8;
                for (int i = 0; i < m; i++)
                {
                    float a0 = i * Mathf.PI / 4f + Mathf.PI / 8f;
                    float da = Mathf.Abs(AngDelta(ang, a0));
                    float halfW = 0.07f;
                    if (da <= halfW)
                        a = Mathf.Max(a, (1f - da / halfW) * (1f - (sd - R * 0.12f) / (R * 0.18f)));
                }
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>碎裂纹（护盾破/重创）：中心星形白核 + 6 条放射主裂纹（曲折）+ 10 条
        /// 次级裂纹 + 边缘碎片点，日漫"咔啦"碎裂符号。</summary>
        private static float MangaShatterAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            // 中心星形白核
            if (dist < R * 0.16f) a = Mathf.Max(a, 1f);
            // 6 条放射主裂纹（两段折线，线宽 1.6px）
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3f + LinHash(i + 5) * 0.25f;
                float midR = R * (0.40f + LinHash(i * 3 + 1) * 0.18f);
                float endR = R * (0.80f + LinHash(i * 7 + 9) * 0.18f);
                float mx = cx + Mathf.Cos(a0 + LinHash(i * 5 + 3) * 0.22f) * midR;
                float my = cy + Mathf.Sin(a0 + LinHash(i * 5 + 3) * 0.22f) * midR;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, mx, my, 1.6f));
                a = Mathf.Max(a, SegGlow(x, y, mx, my, cx + Mathf.Cos(a0) * endR, cy + Mathf.Sin(a0) * endR, 1.2f) * 0.8f);
            }
            // 10 条次级裂纹（短放射，线宽 1px）
            for (int i = 0; i < 10; i++)
            {
                float a0 = i * Mathf.PI / 5f + LinHash(i + 17) * 0.3f;
                float len = R * (0.42f + LinHash(i * 9 + 23) * 0.30f);
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, cx + Mathf.Cos(a0) * len, cy + Mathf.Sin(a0) * len, 1f) * 0.5f);
            }
            // 边缘碎片点（放射末梢小三角点）
            for (int i = 0; i < 8; i++)
            {
                float a0 = i * Mathf.PI / 4f + LinHash(i * 13 + 31) * 0.4f;
                float fr = R * (0.86f + LinHash(i * 17 + 37) * 0.10f);
                float fx = cx + Mathf.Cos(a0) * fr, fy = cy + Mathf.Sin(a0) * fr;
                float fd = Mathf.Sqrt((x - fx) * (x - fx) + (y - fy) * (y - fy));
                if (fd < 2.2f) a = Mathf.Max(a, 0.9f - fd * 0.3f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>光束核心（元气弹/光束大招）：纵向高能光柱（白核 + 中层亮 + 外层淡）
        /// + 两侧锯齿光翼 + 上下收束尖端，日漫光束冲击符号。</summary>
        private static float MangaBeamAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx;
            float dy = y - cy;
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 主光柱（纵向窄条，宽度 0.22R，中心白核）
            float wHalf = R * 0.11f;
            float core = Mathf.Clamp01(wHalf + 0.8f - Mathf.Abs(dx));
            if (core > 0f)
            {
                float fade = 1f - Mathf.Clamp01(Mathf.Abs(dy) / (h * 0.48f));
                a = Mathf.Max(a, core * (0.35f + 0.65f * fade));
            }
            // 白炽核（更窄更亮）
            float hot = Mathf.Clamp01(wHalf * 0.42f + 0.5f - Mathf.Abs(dx));
            if (hot > 0f) a = Mathf.Max(a, hot);
            // 两侧锯齿光翼（3 段阶梯，离柱越远越短）
            for (int i = 0; i < 3; i++)
            {
                float wingW = R * (0.34f + i * 0.12f);
                float wLen = h * (0.30f + i * 0.13f);
                float xNear = cx + wHalf + wingW * 0.55f;
                float xFar = cx + wHalf + wingW;
                float yTop = cy + wLen, yBot = cy - wLen;
                a = Mathf.Max(a, SegGlow(x, y, xNear, yTop, xFar, yTop, 1.6f) * 0.55f);
                a = Mathf.Max(a, SegGlow(x, y, xNear, yBot, xFar, yBot, 1.6f) * 0.55f);
                a = Mathf.Max(a, SegGlow(x, y, xFar, yTop, xFar, yBot, 1.6f) * 0.55f);
            }
            // 上下收束尖端（锥形）
            if (Mathf.Abs(dx) < R * 0.16f)
            {
                float tipLen = h * 0.42f;
                float tFade = Mathf.Clamp01(1f - Mathf.Abs(dy) / tipLen);
                a = Mathf.Max(a, tFade * 0.6f);
            }
            return Mathf.Clamp01(a);
        }


        // ---- v0.18.74 中式重生成图元函数 ----

        /// <summary>魂焰：竖向火苗，外焰半透明、内芯实亮（y 越靠上越收尖）。</summary>
        private static float SoulFlameAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.62f;
            float dx = (x - cx) / (w * 0.36f), dy = (y - cy) / (h * 0.32f);
            float top = (cy - y) / (h * 0.5f);          // 顶部收尖
            float squash = 1f + Mathf.Max(0f, top) * 1.5f;
            float dd = Mathf.Sqrt(dx * dx * squash * squash + dy * dy);
            float outer = 1f - Mathf.Clamp01(dd);
            if (outer <= 0f) return 0f;
            // 内芯：火苗下部核心更亮
            float inner = 1f - Mathf.Clamp01(Mathf.Sqrt(dx * dx * 0.9f + dy * dy * 1.5f));
            if (inner > 0f) return 0.95f;
            return outer * 0.45f;
        }

        /// <summary>风痕：双交叉细弧（X 形风刃），中心交叉处留空。</summary>
        private static float WindArcAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float s = (w - 1) * 0.42f;
            float d1 = SegDist(x, y, cx - s, cy + s * 0.55f, cx + s, cy - s * 0.55f);
            float d2 = SegDist(x, y, cx - s, cy - s * 0.55f, cx + s, cy + s * 0.55f);
            float a = Mathf.Min(d1, d2);
            float t = (w - 1) * 0.075f;
            if (a > t) return 0f;
            float alpha = 1f - a / t;
            // 中心留空（两弧交叉点）
            float cdist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float gap = (w - 1) * 0.13f;
            if (cdist < gap) alpha *= cdist / gap;
            return alpha * 0.9f;
        }

        /// <summary>木藤：S 形藤蔓曲线 + 周期叶片凸点。</summary>
        private static float WoodVineAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            float t = y / (h - 1f);
            float amp = (w - 1) * 0.30f;
            float curveX = cx + Mathf.Sin(t * Mathf.PI * 2f) * amp;
            float dx = x - curveX;
            float th = (w - 1) * 0.08f;
            float alpha = Mathf.Clamp01(1f - Mathf.Abs(dx) / th);
            if (alpha <= 0f) return 0f;
            // 叶片：藤线两侧的周期凸点
            float leaf = Mathf.Max(0f, Mathf.Sin(t * 8f * Mathf.PI));
            float side = Mathf.Sin(t * 8f * Mathf.PI * 0.5f) > 0f ? 1f : -1f;
            if (leaf > 0.8f)
            {
                float ldx = Mathf.Abs(dx) - th;
                float lr = 1.6f + leaf * 2.4f;
                if (ldx >= 0f && ldx <= lr)
                {
                    float la = 1f - ldx / lr;
                    alpha = Mathf.Max(alpha, la * 0.85f);
                }
            }
            return alpha;
        }

        // ---- v0.19.19 程序化神形显现图元函数 ----

        /// <summary>神形显现（金色半透明神祇虚影，v0.19.19 纯几何自生成，零素材依赖）：
        /// 背后放射神光（中心向外的细射线，烘托神圣）→ 头顶光环（完整细环，贴头上方）
        /// → 圆首 → 长袍剪影（肩宽下摆喇叭形）→ 两侧展开光翼（斜光带）。
        /// 全部白色生成、alpha 分段给值；粒子端用金色渐变+上升呈现"虚影"，不旋转。</summary>
        private static float DivineVisionAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float W = (w - 1), H = (h - 1);
            float a = 0f;

            // v0.21.5 弱化"人形贴图"感：头/袍/翼主体降为 50% 半透明光体，
            // 放射神光与光环提亮——整体观感从"人形剪影"转向"神性光晕"（登神时的光之化身，而非单位贴图）。
            // 背后放射神光：中心 (cx, cy+0.16H) 向外 10 条细射线（神性光晕，提亮）
            float rx = cx, ry = cy + 0.16f * H;
            float dRay = Mathf.Sqrt((x - rx) * (x - rx) + (y - ry) * (y - ry));
            float rayR = 0.44f * H;
            if (dRay < rayR && dRay > 2f)
            {
                float ang = Mathf.Atan2(y - ry, x - rx);
                float step = Mathf.PI * 2f / 10f;
                float k = ang / step - Mathf.Floor(ang / step);
                float spread = Mathf.Min(k, 1f - k) * step;
                if (spread < 0.09f)
                    a = Mathf.Max(a, 0.48f * (1f - dRay / rayR));
            }

            // 头顶光环（神性光轮）：圆心 (cx, cy-0.36H)，环带 0.82r~r，贴头上缘不压头
            float hx = cx, hy = cy - 0.36f * H;
            float haloR = 0.13f * H;
            float dHalo = Mathf.Sqrt((x - hx) * (x - hx) + (y - hy) * (y - hy));
            if (dHalo > haloR * 0.82f && dHalo < haloR)
            {
                float edge = Mathf.Min(dHalo - haloR * 0.82f, haloR - dHalo);
                a = Mathf.Max(a, Mathf.Clamp01(edge / 1.5f) * 0.8f);
            }

            // 头：圆 (cx, cy-0.17H) 半径 0.115H（半透明光感，非实心人形）
            float headY = cy - 0.17f * H;
            float headR = 0.115f * H;
            float dHead = Mathf.Sqrt((x - cx) * (x - cx) + (y - headY) * (y - headY));
            if (dHead < headR) a = Mathf.Max(a, 0.30f * (1f - dHead / headR * 0.35f));

            // 长袍剪影：梯形（肩 y=+0.07H 半宽 0.18W → 下摆 y=+0.34H 半宽 0.26W），喇叭形（半透明光衣）
            float ty = (y - cy) / H;
            if (ty > 0.07f && ty < 0.34f)
            {
                float k = (ty - 0.07f) / 0.27f;          // 0~1（上→下张开）
                float halfW = W * 0.5f * (0.18f + 0.08f * k);
                if (Mathf.Abs(x - cx) < halfW)
                {
                    float edge = halfW - Mathf.Abs(x - cx);
                    a = Mathf.Max(a, Mathf.Clamp01(edge / 2f) * 0.26f);
                }
            }

            // 展开光翼（双臂）：两条斜光带 (cx±0.20W, cy+0.10H)→(cx±0.42W, cy+0.30H)，线宽 0.055W（降透明度）
            float wx1 = cx - 0.20f * W, wy1 = cy + 0.10f * H;
            float wx2 = cx - 0.42f * W, wy2 = cy + 0.30f * H;
            float dWing1 = SegDist(x, y, wx1, wy1, wx2, wy2);
            float dWing2 = SegDist(x, y, cx + 0.20f * W, cy + 0.10f * H, cx + 0.42f * W, cy + 0.30f * H);
            float wingT = 0.055f * W;
            if (dWing1 < wingT) a = Mathf.Max(a, (1f - dWing1 / wingT) * 0.22f);
            if (dWing2 < wingT) a = Mathf.Max(a, (1f - dWing2 / wingT) * 0.22f);

            return Mathf.Clamp01(a);
        }

        // ================================================================
        // v0.21.6 超能专属形态库：26 个程序化图元，每个超能 = 主形态（MainTag）
        // × 副形态（SubTag 点缀）× id 哈希 seed（形变参数）× 专属派生色。
        // 全部 64×64、白膜 alpha（颜色由 AbilityFx.DeriveTint 运行时叠加）。
        // seed 只改变形变细节（尖角数/环数/刃数/弯曲度），不改变大众认知意象。
        // ================================================================

        /// <summary>火苗：下宽上尖焰体，seed 控制焰尖摆动角度。</summary>
        private static float GlyphFlameAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float bend = ((seed % 5) - 2) * 0.06f;           // 焰尖左右摆
            float a = 0f;
            for (int i = -1; i <= 1; i++)
            {
                float fx = cx + i * 7f * ((seed + i) % 3 == 0 ? 0.5f : 1f);
                float tipX = fx + bend * 18f;
                float tipY = cy - 20f - ((seed + i) % 2) * 4f;
                float baseY = cy + 14f;
                float seg = SegDist(x, y, fx, baseY, tipX, tipY);
                float thick = 5.5f - i * 1.2f;
                if (seg < thick) a = Mathf.Max(a, (1f - seg / thick) * 0.95f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>六角冰晶：主棱×6 + 次级棱，seed 控制次级棱长度。</summary>
        private static float GlyphIceCrystalAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float R = 22f + (seed % 3) * 2f;
            for (int i = 0; i < 6; i++)
            {
                float ang = i * Mathf.PI / 3f + ((seed % 2) * 0.05f);
                float ex = cx + Mathf.Cos(ang) * R, ey = cy + Mathf.Sin(ang) * R;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 2.6f));
                // 次级棱（v 形分支）
                float bx = cx + Mathf.Cos(ang) * R * 0.55f, by = cy + Mathf.Sin(ang) * R * 0.55f;
                float off = ang + Mathf.PI / 2f;
                float br = R * (0.3f + (seed % 4) * 0.06f);
                a = Mathf.Max(a, SegGlow(x, y, bx, by, bx + Mathf.Cos(off) * br, by + Mathf.Sin(off) * br, 1.8f));
                a = Mathf.Max(a, SegGlow(x, y, bx, by, bx - Mathf.Cos(off) * br, by - Mathf.Sin(off) * br, 1.8f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>Z 闪电：多段折线，seed 控制折点数量。</summary>
        private static float GlyphBoltAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            int n = 3 + (seed % 3);
            float a = 0f;
            float px = cx - 10f, py = cy - 20f;
            float targetX = cx + 8f * (((seed / 3) % 2) == 0 ? -1f : 1f), targetY = cy + 22f;
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n;
                float nx = px + (targetX - px) * t + (i > 0 && i < n ? Mathf.Sin(i * 9f + seed) * 6f : 0f);
                float ny = py + (targetY - py) * t;
                if (i > 0) a = Mathf.Max(a, SegGlow(x, y, px, py, nx, ny, 3.4f));
                px = nx; py = ny;
            }
            // 侧支闪电
            float sx = cx - 4f, sy = cy;
            a = Mathf.Max(a, SegGlow(x, y, sx, sy, sx - 12f, sy - 8f, 2.2f));
            return Mathf.Clamp01(a);
        }

        /// <summary>三斜刃：三片风刃绕中心，seed 控制刃夹角。</summary>
        private static float GlyphWindEdgeAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float baseAng = (seed % 6) * 0.12f;
            for (int i = 0; i < 3; i++)
            {
                float ang = baseAng + i * Mathf.PI * 2f / 3f;
                float sx = cx + Mathf.Cos(ang) * 6f, sy = cy + Mathf.Sin(ang) * 6f;
                float ex = cx + Mathf.Cos(ang) * 24f, ey = cy + Mathf.Sin(ang) * 24f;
                a = Mathf.Max(a, SegGlow(x, y, sx, sy, ex, ey, 4f));
                // 刃尖三角
                float txa = ex + Mathf.Cos(ang + 0.5f) * 6f, tya = ey + Mathf.Sin(ang + 0.5f) * 6f;
                float txb = ex + Mathf.Cos(ang - 0.5f) * 6f, tyb = ey + Mathf.Sin(ang - 0.5f) * 6f;
                a = Mathf.Max(a, TriGlow(x, y, ex, ey, txa, tya, txb, tyb));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>波纹+水滴：同心波纹与一滴水珠，seed 控制波数。</summary>
        private static float GlyphWaveAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int rings = 2 + (seed % 2);
            for (int i = 1; i <= rings; i++)
            {
                float r = 10f + i * 7f + (seed % 3);
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy + 6f) * (y - cy + 6f));
                float edge = Mathf.Abs(d - r);
                if (edge < 2.2f) a = Mathf.Max(a, (1f - edge / 2.2f) * 0.8f);
            }
            // 水滴（泪形）
            float dx = cx - 8f + (seed % 3), dy = cy - 14f;
            float dDrop = Mathf.Sqrt((x - dx) * (x - dx) + (y - dy) * (y - dy));
            if (dDrop < 6f) a = Mathf.Max(a, 0.9f * (1f - dDrop / 6f * 0.4f));
            float seg2 = SegDist(x, y, dx, dy + 3f, dx + 4f, dy + 12f);
            if (seg2 < 3f) a = Mathf.Max(a, (1f - seg2 / 3f) * 0.8f);
            return Mathf.Clamp01(a);
        }

        /// <summary>菱形岩：粗棱菱形+内裂，seed 控制棱角。</summary>
        private static float GlyphRockAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float skew = ((seed % 5) - 2) * 0.08f;
            float topX = cx + skew * 10f;
            float d1 = SegDist(x, y, topX, cy - 22f, cx - 18f, cy + 6f);
            float d2 = SegDist(x, y, topX, cy - 22f, cx + 18f, cy + 6f);
            float d3 = SegDist(x, y, cx - 18f, cy + 6f, cx + 8f, cy + 22f);
            float d4 = SegDist(x, y, cx + 18f, cy + 6f, cx - 8f, cy + 22f);
            float t = 3.2f;
            a = Mathf.Max(Mathf.Max(a, 1f - Mathf.Min(d1, d3) / t), 1f - Mathf.Min(d2, d4) / t);
            // 内裂
            float cr = ((seed / 5) % 3) * 0.3f + 0.5f;
            a = Mathf.Max(a, SegGlow(x, y, cx - cr * 8f, cy - cr * 6f, cx + cr * 6f, cy + cr * 4f, 2f));
            return Mathf.Clamp01(a);
        }

        /// <summary>冷刃弧：双刃弧形交错，seed 控制弧向。</summary>
        private static float GlyphMetalEdgeAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int dir = (seed % 2) == 0 ? 1 : -1;
            // 两道弧刃（贝塞尔式：用多段折线近似）
            for (int i = 0; i <= 12; i++)
            {
                float t = i / 12f;
                float ang = -1.1f + t * 2.2f;
                float px1 = cx + Mathf.Cos(ang) * (14f + 6f * t) * dir, py1 = cy + Mathf.Sin(ang) * 14f - 6f * t;
                float px2 = cx + Mathf.Cos(-ang) * (14f + 6f * t) * dir, py2 = cy - Mathf.Sin(-ang) * 14f + 6f * t;
                if (i > 0)
                {
                    a = Mathf.Max(a, SegGlow(x, y, prev1x, prev1y, px1, py1, 3f));
                    a = Mathf.Max(a, SegGlow(x, y, prev2x, prev2y, px2, py2, 3f));
                }
                prev1x = px1; prev1y = py1; prev2x = px2; prev2y = py2;
            }
            return Mathf.Clamp01(a);
        }
        private static float prev1x, prev1y, prev2x, prev2y;   // 弧线折点暂存

        /// <summary>光芒星：核心星芒（8~16 芒），seed 控制芒数。</summary>
        private static float GlyphHolyRayAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int rays = 8 + (seed % 9);
            float R = 26f;
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            if (d < 7f) a = Mathf.Max(a, 1f - d / 7f);
            for (int i = 0; i < rays; i++)
            {
                float ang = i * Mathf.PI * 2f / rays + ((seed % 4) * 0.07f);
                float ex = cx + Mathf.Cos(ang) * R, ey = cy + Mathf.Sin(ang) * R;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 2.4f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>暗弧+瞳：弧带环抱瞳点，seed 控制瞳位。</summary>
        private static float GlyphShadowArcAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            for (int i = 0; i <= 20; i++)
            {
                float t = i / 20f;
                float ang = 0.3f + t * (Mathf.PI * 2f - 0.6f);
                float rx = 20f + (seed % 3) * 2f, ry = 12f + ((seed / 3) % 2) * 3f;
                float px = cx + Mathf.Cos(ang) * rx, py = cy + Mathf.Sin(ang) * ry;
                if (i > 0) a = Mathf.Max(a, SegGlow(x, y, prevArcX, prevArcY, px, py, 2.8f));
                prevArcX = px; prevArcY = py;
            }
            // 瞳（中心竖瞳）
            float dx = cx + ((seed % 5) - 2) * 2f, dy = cy;
            float dEye = Mathf.Sqrt((x - dx) * (x - dx) + ((y - dy) * 0.45f) * ((y - dy) * 0.45f));
            if (dEye < 6f) a = Mathf.Max(a, 0.95f * (1f - dEye / 6f * 0.3f));
            return Mathf.Clamp01(a);
        }
        private static float prevArcX, prevArcY;

        /// <summary>血滴：悬垂血滴+溅点，seed 控制滴数。</summary>
        private static float GlyphBloodDropAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int drops = 2 + (seed % 2);
            for (int i = 0; i < drops; i++)
            {
                float dx = cx + (i == 0 ? 0f : ((seed % 3) - 1) * 14f);
                float dy = cy - (i == 0 ? 6f : -6f);
                float d = Mathf.Sqrt((x - dx) * (x - dx) + (y - dy) * (y - dy));
                if (d < 8f) a = Mathf.Max(a, 0.9f * (1f - d / 8f * 0.35f));
                // 滴尾
                float seg = SegDist(x, y, dx, dy + 2f, dx + 2f, dy + 13f);
                if (seg < 3f) a = Mathf.Max(a, (1f - seg / 3f) * 0.85f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>骨镰：镰刃弧+柄，seed 控制刃弯。</summary>
        private static float GlyphBoneScytheAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float bend = 0.15f + (seed % 4) * 0.05f;
            // 刃弧（上半圆弧）
            for (int i = 0; i <= 18; i++)
            {
                float t = i / 18f;
                float ang = Mathf.PI * (0.15f + t * 0.7f);
                float px = cx + Mathf.Cos(ang) * 22f, py = cy - 8f + Mathf.Sin(ang) * 20f;
                if (i > 0) a = Mathf.Max(a, SegGlow(x, y, prevSx, prevSy, px, py, 3.4f));
                prevSx = px; prevSy = py;
            }
            // 柄
            float hx1 = cx - 14f, hy1 = cy + 14f, hx2 = cx + 16f, hy2 = cy - 6f;
            a = Mathf.Max(a, SegGlow(x, y, hx1, hy1, hx2, hy2, 2.8f));
            return Mathf.Clamp01(a);
        }
        private static float prevSx, prevSy;

        /// <summary>心：经典心形，seed 控制比例。</summary>
        private static float GlyphHeartAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float k = 0.8f + (seed % 3) * 0.1f;    // 心尖长度
            float nx = (x - cx) / 24f, ny = (y - cy) / 24f;
            // 隐式心形曲线 x²+(y-k√|x|)²=1 的近似：到曲面的距离
            float fx = Mathf.Abs(nx);
            float yy = ny * 1.15f - k * 0.35f * Mathf.Sqrt(fx);
            float curve = fx * fx + yy * yy;
            if (curve < 1.15f)
            {
                float inside = 1.15f - curve;
                if (inside > 0f && inside < 0.25f) a = Mathf.Max(a, inside / 0.25f);
                else if (inside >= 0.25f) a = Mathf.Max(a, 0.9f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>眼瞳：眼型+瞳孔，seed 控制瞳偏移。</summary>
        private static float GlyphEyeAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float ex = (x - cx) / 20f, ey = (y - cy) / 12f;
            float d = ex * ex + ey * ey;
            if (d < 1f)
            {
                float ring = Mathf.Abs(d - 0.72f);
                if (ring < 0.14f) a = Mathf.Max(a, (0.14f - ring) / 0.14f);
                else if (d < 0.72f) a = Mathf.Max(a, 0.6f);
                else a = Mathf.Max(a, 0.15f);
            }
            // 瞳孔
            float pox = cx + ((seed % 5) - 2) * 3f, poy = cy + ((seed / 5) % 3 - 1) * 3f;
            float pd = Mathf.Sqrt((x - pox) * (x - pox) + (y - poy) * (y - poy));
            if (pd < 5f) a = Mathf.Max(a, 0.95f * (1f - pd / 5f * 0.2f));
            return Mathf.Clamp01(a);
        }

        /// <summary>爪印：三道爪痕，seed 控制间距。</summary>
        private static float GlyphClawAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float gap = 6f + (seed % 3) * 1.5f;
            for (int i = -1; i <= 1; i++)
            {
                float bx = cx + i * gap, by = cy + 16f;
                float ex = bx + (i * 3f) + ((seed % 2) * 2f), ey = cy - 14f - Mathf.Abs(i) * 3f;
                a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 4f));
                // 爪尖三角
                a = Mathf.Max(a, TriGlow(x, y, ex, ey, ex + 5f, ey + 4f, ex - 3f, ey + 6f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>沙漏：双三角+中腰，seed 控制沙量。</summary>
        private static float GlyphHourglassAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float topX = cx, topY = cy - 20f, botX = cx, botY = cy + 20f;
            a = Mathf.Max(a, SegGlow(x, y, topX, topY, cx - 14f, cy, 3f));
            a = Mathf.Max(a, SegGlow(x, y, topX, topY, cx + 14f, cy, 3f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 14f, cy, botX, botY, 3f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 14f, cy, botX, botY, 3f));
            // 沙（下半填充点）
            float sandY = cy + 4f + (seed % 4) * 2f;
            for (int sy = (int)cy + 6; sy < (int)(cy + 18f); sy += 4)
            {
                float half = 14f * (sy - cy) / 20f;
                if (Mathf.Abs(y - sy) < 2f && Mathf.Abs(x - cx) < half) a = Mathf.Max(a, 0.5f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>月牙：新月弧，seed 控制弯度。</summary>
        private static float GlyphMoonAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float bend = 10f + (seed % 3) * 2f;
            // 外弧与内弧之间的月牙带
            float dOut = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float innerCx = cx + bend, innerCy = cy;
            float dIn = Mathf.Sqrt((x - innerCx) * (x - innerCx) + (y - innerCy) * (y - innerCy));
            if (dOut < 20f && dIn > 12f)
            {
                float band = Mathf.Min(20f - dOut, dIn - 12f);
                if (band > 0f && band < 4f) a = Mathf.Max(a, band / 4f);
                else if (band >= 4f) a = Mathf.Max(a, 0.85f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>毒滴+气泡：毒液滴与升腾气泡，seed 控制泡数。</summary>
        private static float GlyphToxicAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            if (d < 10f) a = Mathf.Max(a, 0.75f * (1f - d / 10f * 0.3f));
            // 升腾气泡
            int bubbles = 2 + (seed % 3);
            for (int i = 0; i < bubbles; i++)
            {
                float bx = cx + ((seed + i * 7) % 21) - 10f;
                float by = cy - 8f - ((seed + i * 13) % 16);
                float bd = Mathf.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by));
                if (bd < 3.5f) a = Mathf.Max(a, 0.6f * (1f - bd / 3.5f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>雾团：多斑雾云，seed 控制斑点数。</summary>
        private static float GlyphVaporAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            int blobs = 3 + (seed % 3);
            for (int i = 0; i < blobs; i++)
            {
                float bx = cx + ((seed + i * 11) % 25) - 12f;
                float by = cy + ((seed + i * 17) % 19) - 9f;
                float r = 7f + ((seed + i * 3) % 5);
                float d = Mathf.Sqrt((x - bx) * (x - bx) + (y - by) * (y - by));
                if (d < r) a = Mathf.Max(a, 0.4f * (1f - d / r));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>链环：双环相扣，seed 控制环径。</summary>
        private static float GlyphChainAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r = 10f + (seed % 3) * 2f;
            float d1 = Mathf.Sqrt((x - cx + r * 0.5f) * (x - cx + r * 0.5f) + (y - cy) * (y - cy));
            float d2 = Mathf.Sqrt((x - cx - r * 0.5f) * (x - cx - r * 0.5f) + (y - cy) * (y - cy));
            float w1 = Mathf.Abs(d1 - r);
            float w2 = Mathf.Abs(d2 - r);
            if (w1 < 2.6f) a = Mathf.Max(a, (1f - w1 / 2.6f) * 0.9f);
            if (w2 < 2.6f) a = Mathf.Max(a, (1f - w2 / 2.6f) * 0.9f);
            return Mathf.Clamp01(a);
        }

        /// <summary>光翼：展翅双翼，seed 控制翼展。</summary>
        private static float GlyphWingAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float span = 20f + (seed % 3) * 4f;
            // 左翼（肩→翼尖，羽状三层）
            for (int i = 0; i < 3; i++)
            {
                float y0 = cy - 6f + i * 6f;
                float x1 = cx - span, y1 = cy - 12f + i * 8f;
                a = Mathf.Max(a, SegGlow(x, y, cx - 2f, y0, x1, y1, 3f - i * 0.5f));
            }
            for (int i = 0; i < 3; i++)
            {
                float y0 = cy - 6f + i * 6f;
                float x1 = cx + span, y1 = cy - 12f + i * 8f;
                a = Mathf.Max(a, SegGlow(x, y, cx + 2f, y0, x1, y1, 3f - i * 0.5f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>星芒：粗星（五角星形），seed 控制星角。</summary>
        private static float GlyphStarAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r = 22f;
            int pts = 5 + (seed % 2) * 2;    // 5 或 7 角星
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            if (d > r) return 0f;
            float theta = Mathf.Atan2(y - cy, x - cx) + Mathf.PI / 2f;
            float step = Mathf.PI * 2f / pts;
            float k = theta / step - Mathf.Floor(theta / step);
            float inSeg = Mathf.Min(k, 1f - k) * step;   // 0~step/2
            float halfStep = step * 0.5f;
            float inR = r * (0.62f + (seed % 4) * 0.03f);
            float edge = inR + (r - inR) * (inSeg / halfStep);
            if (d < edge) a = Mathf.Max(a, 0.9f);
            return Mathf.Clamp01(a);
        }

        /// <summary>符环：外环+符文短线，seed 控制符数。</summary>
        private static float GlyphSigilAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r = 22f;
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float edge = Mathf.Abs(d - r);
            if (edge < 3f) a = Mathf.Max(a, (1f - edge / 3f) * 0.9f);
            // 内符短线
            int glyphs = 4 + (seed % 4);
            for (int i = 0; i < glyphs; i++)
            {
                float ang = i * Mathf.PI * 2f / glyphs + (seed % 7) * 0.09f;
                float bx = cx + Mathf.Cos(ang) * (r - 7f), by = cy + Mathf.Sin(ang) * (r - 7f);
                float ex = cx + Mathf.Cos(ang) * (r - 2f), ey = cy + Mathf.Sin(ang) * (r - 2f);
                a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 2.2f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>冲击双环：两同心环，seed 控制环距。</summary>
        private static float GlyphRippleAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float r1 = 15f, r2 = 15f + 8f + (seed % 3);
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float e1 = Mathf.Abs(d - r1), e2 = Mathf.Abs(d - r2);
            if (e1 < 2.6f) a = Mathf.Max(a, (1f - e1 / 2.6f) * 0.9f);
            if (e2 < 2.6f) a = Mathf.Max(a, (1f - e2 / 2.6f) * 0.7f);
            return Mathf.Clamp01(a);
        }

        /// <summary>盾形：圆盾+中脊，seed 控制盾宽。</summary>
        private static float GlyphShieldAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            // 盾外缘（下半圆+上收）
            float nx = (x - cx) / 22f, ny = (y - cy) / 24f;
            float d = nx * nx + ny * ny;
            if (d < 1.05f)
            {
                float band = Mathf.Abs(d - 0.8f);
                if (band < 0.2f) a = Mathf.Max(a, (0.2f - band) / 0.2f);
                else if (d < 0.8f) a = Mathf.Max(a, 0.25f);
            }
            // 中脊
            float seg = SegDist(x, y, cx, cy - 20f, cx, cy + 20f);
            if (seg < 3f) a = Mathf.Max(a, (1f - seg / 3f) * 0.8f);
            return Mathf.Clamp01(a);
        }

        /// <summary>藤蔓：卷曲藤枝，seed 控制卷数。</summary>
        private static float GlyphVineAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float px = cx - 12f, py = cy + 18f;
            for (int i = 1; i <= 10; i++)
            {
                float t = i / 10f;
                float nx = cx - 12f + t * 24f + Mathf.Sin(t * 3f + seed) * 6f;
                float ny = cy + 18f - t * 30f + Mathf.Cos(t * 2f + seed) * 4f;
                a = Mathf.Max(a, SegGlow(x, y, px, py, nx, ny, 2.6f));
                px = nx; py = ny;
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>结晶：多面晶体（菱形柱+边），seed 控制切面。</summary>
        private static float GlyphPrismAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            float skew = ((seed % 5) - 2) * 0.1f;
            float tx = cx + skew * 8f;
            a = Mathf.Max(a, SegGlow(x, y, tx, cy - 22f, cx - 14f, cy + 16f, 3.2f));
            a = Mathf.Max(a, SegGlow(x, y, tx, cy - 22f, cx + 16f, cy + 12f, 3.2f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 14f, cy + 16f, cx + 6f, cy + 22f, 3f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 16f, cy + 12f, cx - 6f, cy + 22f, 3f));
            // 内切面
            a = Mathf.Max(a, SegGlow(x, y, tx, cy - 22f, cx, cy, 1.8f));
            return Mathf.Clamp01(a);
        }

        // ---- 几何助手 ----
        /// <summary>线段距离（点-线段最近距离）。</summary>
        private static float SegDist(float x, float y, float x1, float y1, float x2, float y2)
        {
            float dx = x2 - x1, dy = y2 - y1;
            float len2 = dx * dx + dy * dy;
            float t = len2 < 0.0001f ? 0f : Mathf.Clamp01(((x - x1) * dx + (y - y1) * dy) / len2);
            float px = x1 + dx * t, py = y1 + dy * t;
            return Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
        }

        /// <summary>线段辉光（带核心亮度）。</summary>
        private static float SegGlow(float x, float y, float x1, float y1, float x2, float y2, float thick)
        {
            float d = SegDist(x, y, x1, y1, x2, y2);
            if (d > thick) return 0f;
            return Mathf.Clamp01(1f - d / thick);
        }

        /// <summary>三角形内亮度（点 P 到三角形三边最近距离衰减）。</summary>
        private static float TriGlow(float x, float y, float ax, float ay, float bx, float by, float cx2, float cy2)
        {
            float d = Mathf.Min(
                SegDist(x, y, ax, ay, bx, by),
                Mathf.Min(SegDist(x, y, bx, by, cx2, cy2), SegDist(x, y, cx2, cy2, ax, ay)));
            float t = 4f;
            if (d > t) return 0f;
            return Mathf.Clamp01(1f - d / t);
        }

        // ================================================================
        // v0.21.6 超能专属图元组合器：主形态（MainTag）× 副形态（SubTag 点缀）
        // × seed（Id 哈希）× 品质辉光。运行时懒生成 + 调用方缓存（AbilityFx）。
        // 398 超能每超能独立可辨识；同标签超能靠 seed 形变 + 副形态 + 专属色区分。
        // ================================================================

        /// <summary>生成超能专属图元精灵（白膜 alpha，颜色由 AbilityFx.DeriveTint 叠加）。</summary>
        internal static Sprite MakePrototypeGlyph(int idHash, int mainIdx, int subIdx, int tier)
        {
            try
            {
                EnsureInit();
                return Make(64, 64, (x, y) =>
                {
                    float a = GlyphMain(x, y, 64, 64, mainIdx, idHash);
                    if (subIdx >= 0)
                        a = Mathf.Max(a, GlyphSub(x, y, 64, 64, subIdx, idHash) * 0.55f);
                    // 品质辉光：高品阶整体提亮（同超能高品阶更"亮"）
                    if (tier >= 7) a = Mathf.Clamp01(a * 1.15f);
                    return a;
                });
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFxArt] PrototypeGlyph: " + e.Message);
                return null;
            }
        }

        /// <summary>主形态分发（按 PrototypeFx 主标签索引）。</summary>
        /// <summary>v0.25.84 龙影：侧龙头轮廓（吻/颅/颈/下颌）+ 双角 + 鬃毛 + 眼 + 獠牙。</summary>
        private static float GlyphDragonAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            // 侧龙头闭合轮廓
            a = Mathf.Max(a, SegGlow(x, y, cx - 18f, cy + 4f, cx - 5f, cy - 12f, 4.5f));  // 吻上部
            a = Mathf.Max(a, SegGlow(x, y, cx - 5f, cy - 12f, cx + 3f, cy - 21f, 4.5f));  // 颅顶
            a = Mathf.Max(a, SegGlow(x, y, cx + 3f, cy - 21f, cx + 15f, cy + 2f, 4f));    // 后颈
            a = Mathf.Max(a, SegGlow(x, y, cx + 15f, cy + 2f, cx - 15f, cy + 6f, 3.5f));  // 下颌
            // 双角后仰
            a = Mathf.Max(a, SegGlow(x, y, cx - 2f, cy - 19f, cx - 10f, cy - 28f, 2.5f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 5f, cy - 20f, cx - 3f, cy - 30f, 2.5f));
            // 鬃毛放射（3~4 根）
            int mane = 3 + (seed % 2);
            for (int i = 0; i < mane; i++)
            {
                float ex = cx + 18f + i * 4f, ey = cy - 2f - i * 7f;
                a = Mathf.Max(a, SegGlow(x, y, cx + 13f, cy - 2f, ex, ey, 2.2f));
            }
            // 眼（横亮线）与獠牙
            a = Mathf.Max(a, SegGlow(x, y, cx - 9f, cy - 2f, cx - 5f, cy - 2f, 1.6f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 13f, cy + 5f, cx - 11f, cy + 12f, 1.8f));
            return Mathf.Clamp01(a);
        }

        /// <summary>v0.25.84 花里胡哨装饰层：主形态外围按 seed 叠 芒刺环 / 四角饰 / 星芒边，
        /// 让专属图元从"单符号"变成"复合华丽图案"（复杂装饰观感）。</summary>
        private static float DecoLayer(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            int style = seed % 3;
            float a = 0f;
            if (style == 0)
            {
                // 芒刺环：8 根径向短刃围核心
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI * 2f / 8f + (seed % 7) * 0.11f;
                    float bx = cx + Mathf.Cos(ang) * 16f, by = cy + Mathf.Sin(ang) * 16f;
                    float ex = cx + Mathf.Cos(ang) * 25f, ey = cy + Mathf.Sin(ang) * 25f;
                    a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 1.6f));
                }
            }
            else if (style == 1)
            {
                // 四角饰：对角线对称短刃（X 形芒）
                a = Mathf.Max(a, SegGlow(x, y, cx - 24f, cy - 24f, cx - 13f, cy - 13f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx + 13f, cy + 13f, cx + 24f, cy + 24f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx + 24f, cy - 24f, cx + 13f, cy - 13f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx - 13f, cy + 13f, cx - 24f, cy + 24f, 2.2f));
            }
            else
            {
                // 星芒边：外圈 6 个短亮星点（稀疏）
                for (int i = 0; i < 6; i++)
                {
                    if (Hash(x, y, seed + i * 13, 0.4f) < 0.5f) continue;
                    float ang = i * Mathf.PI * 2f / 6f;
                    float px = cx + Mathf.Cos(ang) * 23f, py = cy + Mathf.Sin(ang) * 23f;
                    a = Mathf.Max(a, SegGlow(x, y, px, py - 2f, px, py + 2f, 1.8f));
                }
            }
            return a;
        }

        private static float GlyphMain(int x, int y, int w, int h, int idx, int seed)
        {
            float baseA = GlyphMainBase(x, y, w, h, idx, seed);
            // v0.26.19 复合纹样：元素主符号 + 符文装饰层
            // 对齐原著意象（烈焰符文球/冰晶棱镜/圣光十字/领域光圈等"元素+符文"复合图案），
            // 使超能技能特效从单形状升级为符文复合图案；白色 alpha 叠加，颜色由粒子 Grad 控制。
            return Mathf.Clamp01(baseA + RuneDecoAt(x, y, w, h, seed ^ (idx * 37)) * 0.5f);
        }

        /// <summary>符文装饰层（v0.26.19）：按 seed 分流 3 种符文纹路——
        /// 风格0 符点环+放射符线 / 风格1 内切六芒符纹+外细环 / 风格2 复合符文环（双环+对角符线+中心光点）。</summary>
        private static float RuneDecoAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            int style = Mathf.Abs(seed) % 3;
            float a = 0f;
            if (style == 0)
            {
                // 符点环：圆周 8 符点 + 4 向放射符线（能量型：火/雷/光/暗）
                float ringR = r * 0.84f;
                if (Mathf.Abs(dist - ringR) < 1.6f)
                {
                    float ang = Mathf.Atan2(dy, dx);
                    float step = Mathf.PI * 2f / 8f;
                    float k = ang / step;
                    float kf = k - Mathf.Floor(k);
                    float edge = 1f - Mathf.Abs(dist - ringR) / 1.6f;
                    if (Mathf.Min(kf, 1f - kf) * step < 0.22f) a = Mathf.Max(a, edge);
                    else a = Mathf.Max(a, edge * 0.35f);
                }
                for (int i = 0; i < 4; i++)
                {
                    float ang = i * Mathf.PI / 2f + 0.35f;
                    float ex = cx + Mathf.Cos(ang) * r * 0.9f, ey = cy + Mathf.Sin(ang) * r * 0.9f;
                    a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 1.1f) * 0.5f);
                }
            }
            else if (style == 1)
            {
                // 内切符纹：外细环 + 六芒星线（晶型：冰/土/金/水晶）
                if (Mathf.Abs(dist - r * 0.86f) < 1.2f)
                    a = Mathf.Max(a, 1f - Mathf.Abs(dist - r * 0.86f) / 1.2f);
                float R = r * 0.6f;
                for (int i = 0; i < 3; i++)
                {
                    float ang = i * Mathf.PI * 2f / 3f + 0.1f;
                    float ex1 = cx + Mathf.Cos(ang) * R, ey1 = cy + Mathf.Sin(ang) * R;
                    float ex2 = cx + Mathf.Cos(ang + Mathf.PI) * R, ey2 = cy + Mathf.Sin(ang + Mathf.PI) * R;
                    a = Mathf.Max(a, SegGlow(x, y, ex1, ey1, ex2, ey2, 1.0f) * 0.45f);
                }
            }
            else
            {
                // 复合符文环：双环 + 对角符线 + 中心光点（领域/法阵/时空型）
                if (Mathf.Abs(dist - r * 0.8f) < 1.3f)
                    a = Mathf.Max(a, 1f - Mathf.Abs(dist - r * 0.8f) / 1.3f);
                if (Mathf.Abs(dist - r * 0.48f) < 1.0f)
                    a = Mathf.Max(a, (1f - Mathf.Abs(dist - r * 0.48f) / 1.0f) * 0.5f);
                for (int i = 0; i < 4; i++)
                {
                    float ang = i * Mathf.PI / 2f + Mathf.PI / 4f;
                    float ex = cx + Mathf.Cos(ang) * r * 0.8f, ey = cy + Mathf.Sin(ang) * r * 0.8f;
                    a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 0.9f) * 0.4f);
                }
                if (dist < 2.5f) a = Mathf.Max(a, 0.5f);
            }
            return Mathf.Clamp01(a);
        }

        private static float GlyphMainBase(int x, int y, int w, int h, int idx, int seed)
        {
            switch (idx)
            {
                case 0:  return GlyphFlameAt(x, y, w, h, seed);       // 火/狂暴/等离子
                case 1:  return GlyphIceCrystalAt(x, y, w, h, seed);  // 冰/减速
                case 2:  return GlyphBoltAt(x, y, w, h, seed);        // 雷/连锁/磁力
                case 3:  return GlyphWindEdgeAt(x, y, w, h, seed);    // 风/多重
                case 4:  return GlyphWaveAt(x, y, w, h, seed);        // 水
                case 5:  return GlyphRockAt(x, y, w, h, seed);        // 土/石化
                case 6:  return GlyphMetalEdgeAt(x, y, w, h, seed);   // 金/破甲
                case 7:  return GlyphHolyRayAt(x, y, w, h, seed);     // 光/净化/祝福
                case 8:  return GlyphShadowArcAt(x, y, w, h, seed);   // 暗/诅咒/恐惧/虚弱
                case 9:  return GlyphBloodDropAt(x, y, w, h, seed);   // 血/吸血/吸能
                case 10: return GlyphBoneScytheAt(x, y, w, h, seed);  // 死亡/衰老/致死
                case 11: return GlyphHeartAt(x, y, w, h, seed);       // 治疗/再生
                case 12: return GlyphEyeAt(x, y, w, h, seed);         // 灵魂/精神
                case 13: return GlyphClawAt(x, y, w, h, seed);        // 召唤
                case 14: return GlyphHourglassAt(x, y, w, h, seed);   // 时缓
                case 15: return GlyphMoonAt(x, y, w, h, seed);        // 睡眠
                case 16: return GlyphToxicAt(x, y, w, h, seed);       // 毒
                case 17: return GlyphVaporAt(x, y, w, h, seed);       // 毒雾/衰老
                case 18: return GlyphChainAt(x, y, w, h, seed);       // 束缚
                case 19: return GlyphWingAt(x, y, w, h, seed);        // 神圣翼/降临
                case 20: return GlyphStarAt(x, y, w, h, seed);        // 暴击/强化
                case 21: return GlyphSigilAt(x, y, w, h, seed);       // 念力/领域/瞬移
                case 22: return GlyphRippleAt(x, y, w, h, seed);      // 击退/溅射/重力
                case 23: return GlyphShieldAt(x, y, w, h, seed);      // 护盾/反射/元素抗
                case 24: return GlyphVineAt(x, y, w, h, seed);        // 自然/藤蔓
                case 25: return GlyphPrismAt(x, y, w, h, seed);       // 结晶/土
                case 26: return GlyphDragonAt(x, y, w, h, seed);      // v0.25.84 龙影（龙裔/神兽/巨兽）
                default: return GlyphStarAt(x, y, w, h, seed);
            }
        }

        /// <summary>副形态点缀（弱化叠加）。</summary>
        private static float GlyphSub(int x, int y, int w, int h, int idx, int seed)
        {
            // 副形态只取主形态库的一个子集（重复部分弱化即可，避免喧宾夺主）
            return GlyphMain(x, y, w, h, idx, seed + 31);
        }

        /// <summary>单帧图元 → 形态演化帧序列（v0.21.8，程序化多帧形态动画）。
        /// 每帧重绘形态：62% 扩散生长 → 峰值(100%, 最亮) → 外扩爆散 → 有序抖动消散
        /// （离中心越远越先碎，残留零星碎片淡出）。不再是"同一张图的几何抖动"。
        /// seed 定抖动相位 → 398 超能消散节奏各异。零素材成本。</summary>
        // ---- v0.27.24 闪退防御：帧序列全局缓存（seed|主形态|副形态|tier 键）----
        // 放置超能单位（CombatBrain 挂常驻 Aura）、战斗命中/贴地/状态特效每次触发都会调
        // MakePrototypeFrames 重建 5 帧 128×128 native 纹理；v0.27.13 分辨率翻倍（64→128）后，
        // 频繁重建在手机端造成 GPU native 内存风暴 → EGL_BAD_ALLOC → 闪退（历史 v0.26.88 同因）。
        // 同一形态键只生成一次，Aura/Status/贴地/命中全链路共享帧序列；上限 1024 清空重建防膨胀。
        private static readonly Dictionary<string, Sprite[]> _prototypeFrameCache = new Dictionary<string, Sprite[]>();
        /// <summary>v0.47.9：图元帧缓存条目数（诊断用）</summary>
        internal static int PrototypeCacheCount => _prototypeFrameCache.Count;

        internal static Sprite[] MakePrototypeFrames(int idHash, int mainIdx, int subIdx, int tier)
        {
            try
            {
                EnsureInit();
                // v0.47.3：把随机种子量化到 2 种取值。
                // 原来 seed 大多按施法者 id 派生（如 CombatMapFx 用 by.getID()*37），
                // 等于"每个施法者一份 5×128×128 纹理"，缓存 1024 满即整体 Clear 重建 →
                // 主线程像素运算 + 5 次 Apply 的成片卡顿。量化后缓存规模只由「形态×tier×2」决定。
                int visualSeed = idHash & 1;
                string cacheKey = visualSeed + "|" + mainIdx + "|" + subIdx + "|" + tier;
                if (_prototypeFrameCache.TryGetValue(cacheKey, out var cached)) return cached;
                // v0.27.13 炸裂升级：64→128 分辨率翻倍，符文/星芒/裂纹细节不再糊（图案函数全部按 w/h 参数化，零硬编码）
                const int S = 128;
                idHash = visualSeed;
                // 1) 基准 alpha 场（含副形态叠加 + 品质辉光，与单帧 MakePrototypeGlyph 同源）
                float[] baseA = new float[S * S];
                for (int y = 0; y < S; y++)
                {
                    for (int x = 0; x < S; x++)
                    {
                        float a = GlyphMain(x, y, S, S, mainIdx, idHash);
                        if (subIdx >= 0)
                            a = Mathf.Max(a, GlyphSub(x, y, S, S, subIdx, idHash) * 0.55f);
                        // v0.25.84 花哨装饰层：主形态外围叠加（弱化 0.5，不喧宾夺主）
                        a = Mathf.Max(a, DecoLayer(x, y, S, S, idHash) * 0.5f);
                        if (tier >= 7) a = Mathf.Clamp01(a * 1.15f);
                        baseA[y * S + x] = a;
                    }
                }
                // 2) 形态演化 5 帧
                const int frames = 5;
                var result = new Sprite[frames];
                for (int f = 0; f < frames; f++)
                {
                    float k = f / (float)(frames - 1);                       // 0..1
                    float scale = k < 0.5f
                        ? Mathf.Lerp(0.62f, 1.0f, k * 2f)                     // 前半：62% 生长到 100%
                        : Mathf.Lerp(1.0f, 1.22f, (k - 0.5f) * 2f);          // 后半：爆散外扩到 122%
                    float alphaMul = k < 0.5f
                        ? Mathf.Lerp(0.55f, 1f, k * 2f)                      // 前半渐强（峰值最亮）
                        : Mathf.Lerp(1f, 0.15f, (k - 0.5f) * 2f);            // 后半渐弱（消散留零星碎片）
                    float jitter = k >= 0.5f ? (k - 0.5f) * 2f : 0f;         // 消散期抖动强度 0→1
                    result[f] = EvolveFrame(baseA, S, scale, alphaMul, jitter, idHash, f);
                }
                if (_prototypeFrameCache.Count > 1024) _prototypeFrameCache.Clear(); // 防膨胀，重建（同 AbilityFx 策略）
                _prototypeFrameCache[cacheKey] = result;
                return result;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFxArt] PrototypeFrames: " + e.Message);
                return null;
            }
        }

        /// <summary>单帧演化采样：逆缩放取基准 alpha；消散期有序抖动（hash 阈值，边缘先消失）。</summary>
        private static Sprite EvolveFrame(float[] baseA, int S, float scale, float alphaMul, float jitter, int seed, int frame)
        {
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color32[S * S];
            float cx = S * 0.5f, cy = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float u = (x - cx) / scale + cx;
                    float v = (y - cy) / scale + cy;
                    int sx = (int)u, sy = (int)v;
                    float a = 0f;
                    if (sx >= 0 && sy >= 0 && sx < S && sy < S) a = baseA[sy * S + sx];
                    // 有序抖动消散：离中心越远越先散（hash 阈值），残留像素稍降亮
                    if (jitter > 0f && a > 0f)
                    {
                        float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / (S * 0.5f);
                        float th = jitter * (0.35f + dist * 0.65f);
                        if (FrameHash(x, y, frame, seed) < th) a = 0f;
                        else a *= (1f - jitter * 0.5f);
                    }
                    a = Mathf.Clamp01(a * alphaMul);
                    px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0f, 0f, S, S), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>确定性 0..1 哈希（x,y,帧,seed → 抖动阈值，同一超能帧序列可复现）。</summary>
        private static float FrameHash(int x, int y, int f, int seed)
        {
            unchecked
            {
                int h = seed * 374761393 + x * 668265263 + y * (-2048144777) + f * (-1028477379);
                h = (h ^ (h >> 13)) * 1274126177;
                h = h ^ (h >> 16);
                return (h & 0x7fffffff) % 997 / 997f;
            }
        }

        /// <summary>单帧图元 → 真·帧动画序列（v0.21.6.4 每超能独立帧动画）。
        /// 用户要求"那就生成这么多特效图"——用代码按像素仿射变换生成 count 帧
        /// （呼吸缩放 + 摆动平移 + 旋转漂移），等于为每超能生成独立动画帧，
        /// 零素材成本（不烧 AI 生图额度），CombatFxCore 已支持帧序列播放（Fps 自动 15）。
        /// seed 决定摆动方向/幅度/相位 → 398 超能动画各不相同。
        /// 帧0=原形，后续帧为环绕原形的"形变呼吸"，命中处播完整 4~6 帧=真动画而非一张图。</summary>
        internal static Sprite[] GlyphFrames(Sprite baseSpr, int count, int seed)
        {
            if (baseSpr == null) return null;
            count = Mathf.Clamp(count, 3, 8);
            var tex = baseSpr.texture;
            int w = tex.width, h = tex.height;
            var frames = new Sprite[count];
            // seed 派生节奏参数（幅度/方向/相位）
            float amp = 0.10f + (seed % 4) * 0.025f;          // 摆动幅度 10~17.5%
            int dirX = (seed % 2 == 0) ? 1 : -1;              // 横向摆动方向
            int dirY = ((seed / 2) % 2 == 0) ? 1 : -1;        // 纵向摆动方向
            float phase = (seed % 7) * 0.45f;                 // 相位偏移（弧度步）
            for (int i = 0; i < count; i++)
            {
                // 环绕呼吸：scale 1±amp、摆动 dx/dy ±amp*12px、旋转 ±amp*30°
                float t = (i / (float)(count - 1)) * Mathf.PI * 2f + phase;
                float sc = 1f + Mathf.Sin(t) * amp;
                float dx = Mathf.Cos(t) * amp * 12f * dirX;
                float dy = Mathf.Sin(t * 0.7f) * amp * 8f * dirY;
                float rot = Mathf.Sin(t * 0.8f) * amp * 30f * dirX;
                frames[i] = WarpToSprite(tex, sc, dx, dy, rot);
            }
            return frames;
        }

        /// <summary>像素仿射重采样（逆变换采样，Point 滤波保锐利；旋转绕中心）。</summary>
        private static Sprite WarpToSprite(Texture2D src, float scale, float dx, float dy, float rotDeg)
        {
            int w = src.width, h = src.height;
            var dst = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            float rad = rotDeg * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
            var px = new Color32[w * h];
            float cx = w * 0.5f, cy = h * 0.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x - cx, v = y - cy;
                    // 逆变换：先逆平移，再逆旋转，再逆缩放
                    float u2 = (u - dx) * cos + (v - dy) * sin;
                    float v2 = -(u - dx) * sin + (v - dy) * cos;
                    u2 /= scale; v2 /= scale;
                    int sx = (int)(u2 + cx);
                    int sy = (int)(v2 + cy);
                    px[y * w + x] = (sx >= 0 && sy >= 0 && sx < w && sy < h)
                        ? src.GetPixel(sx, sy) : new Color32(0, 0, 0, 0);
                }
            }
            dst.SetPixels32(px);
            dst.Apply(false, false);
            return Sprite.Create(dst, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}
