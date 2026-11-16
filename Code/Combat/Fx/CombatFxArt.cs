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
    internal static partial class CombatFxArt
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
        /// <summary>奥术光膜（奥术护盾观感：淡光膜罩全身，护盾池变体之一）。</summary>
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

        // v0.45.23：预生成的裂纹路径线段（裂纹风格：随机游走+弹坑+三层效果）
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
                case "art_arcaneshield": return ArcaneShield;   // v0.19.5 奥术光膜护盾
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
                // v0.45.23：预生成裂纹路径（随机游走+弹坑+三层效果）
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
                try { CustomCircle = Code.UI.GeneIconCache.GetUiIcon("ui/fx_circle"); }
                catch (System.Exception dsEx) { CustomCircle = null; Code.Core.DSDebug.Verbose("[CombatFxArt] 可选图 ui/fx_circle 加载失败: " + dsEx.Message); }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Error("[CombatFxArt] 精灵生成失败: " + e.Message);
            }
        }

    }
}
