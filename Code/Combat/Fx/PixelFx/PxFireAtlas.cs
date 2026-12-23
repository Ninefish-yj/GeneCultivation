using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 共享手绘火元素图集：量产 450 条技巧特效时复用的公共图元层。
    ///
    /// 为什么要有这一层：如果每条都从零画素材，既画不动，各条之间也必然走形。
    /// 所以把"火怎么画"收敛到这些图元（焰舌/余烬/暖烟/月牙弧/直刺束/贴地环/灼痕/白热核），
    /// 条目之间只差**阶段节拍、缩放、目标距离、色板重出**。图元由
    /// <c>tools/pxfx_book/build_fire_atlas_src.py</c> 生成（逐像素吸附 8 阶色板，只允许板内色）。
    ///
    /// 生成器支持 <c>--palette</c> 换律重出，文件名不变（同名覆盖到 GameResources/fx/ytbook/），
    /// 因此代码只需要记图元名与锚点，换律不用改代码。
    /// </summary>
    public static class PxFireAtlas
    {
        // v3：图元底图全部来自 slash8 真帧切件（tools/pxfx_book/build_fire_atlas_src.py），
        // 尺寸按"主形态 ≥300px"给；每件只占自己那一段色阶（见 band），
        // 整条特效合起来才是暗红→橙→黄→白热 4 阶以上。
        public const string FlameTongue = "flame_tongue";     // 180×112, 1 帧，锚=底部中线
        public const string EmberGrain = "ember_grain";       // 28×28, 9 帧，锚=中心
        public const string SmokePuff = "smoke_puff";         // 240×185, 6 帧，锚=中心
        public const string ArcRot = "arc_rot";               // 326×314, 9 帧（-52°..+52°），锚=中心
        public const string BlastBurst = "blast_burst";       // 410×410, 6 帧，锚=中心
        public const string StreakThrust = "streak_thrust";    // 220×87, 1 帧，锚=左端中线
        public const string StreakTail = "streak_tail";        // 220×87, 1 帧，锚=右端中线（镜像，弹体尾焰）
        public const string CometOrb = "comet_orb";            // 240×240, 1 帧，锚=中心（真火焰球=弹体头）
        public const string FlameRibbon = "flame_ribbon";      // 320×177, 1 帧，锚=右端中线（厚尾焰）
        public const string ShockRing = "shock_ring";         // 280×104, 1 帧，锚=中心
        public const string ScorchPatch = "scorch_patch";     // 320×43, 3 帧，锚=中心
        public const string WhiteCore = "white_core";         // 200×238, 8 帧，锚=中心

        // ── 生物意象（兽形）图元：龙 / 凤 / 蛇 / 蟒 ──
        // 龙来自 slash8 已抠帧书 longkou_flight 的真帧切件；凤走与 ⑦ 同一条「关键姿态 → image_to_video → 抽帧暖色抠火」
        // 管线（tools/pxfx_book/build_phoenix_books.py，整段连续动画帧书，索引帧按条目 8 阶色板上色）；
        // 蛇/蟒暂为 image_gen 手绘大图切件（后续按凤翼同管线重做位移动画）。这些帧书不进 spritesheet，走 .pxb 单帧解码。
        public const string DragonHead = "dragon_head";         // 208×252, 5 帧（龙首·含颈火带），锚=中心
        public const string DragonCoil = "dragon_coil";         // 242×293, 6 帧（盘卷龙身/龙尾），锚=中心
        public const string DragonFlight = "longkou_flight";    // 480×270, 43 帧（整条飞龙，⑦ 原帧书），锚=左上(0,0)
        public const string DragonBlast = "longkou_blast";      // 480×270, 15 帧（龙口落点爆焰），锚=左上(0,0)
        public const string PhoenixFlight = "phoenix_flight";   // 480×270, 90 帧（整段火凤连续动画，512 色浅有损真彩·直通色），锚=左上(0,0)
        // ── 量产预留：凤族视频帧书（整画布 480×270 锚 (0,0)；不登记进 All/Anchors，只用于门禁 V1 认名；
        //    特效类直接 PxFrameBook.Get(name).BlitIndexed/Blit，不走 PxFireAtlas.Blit）──
        public const string PhoenixYilve = "phoenix_yilve";       // 火凤临·翼掠（1.8s/54 帧）
        public const string PhoenixFengzhu = "phoenix_fengzhu";   // 火凤临·封柱（2.6s/78 帧）
        public const string PhoenixFengfu = "phoenix_fengfu";     // 火凤临·凤俯（3.4s/102 帧）
        public const string SnakeHead = "snake_head";           // 208×220, 3 帧（蛇首张口·兜帽颈），锚=颈根
        public const string SnakeBody = "snake_body";           // 392×192, 3 帧（S 形蛇身），锚=中心
        public const string PythonHead = "python_head";         // 228×182, 3 帧（蟒首·利齿大口），锚=颈根
        public const string PythonCoil = "python_coil";         // 332×268, 3 帧（盘卷蟒身两圈），锚=中心
        public const string PythonStraight = "python_straight"; // 502×147, 1 帧（白亮直冲巨蟒），锚=中心

        // ── 手写旗舰沿用的整画布帧书常量（真彩直通色 + 灼环索引帧书）──
        public const string TianzhuPillar = "tianzhu_pillar";     // 480×270 炎龙降·天柱整段帧书（真彩）
        public const string HengsaoRing = "hengsao_ring";         // 480×270 熔骨横扫整段帧书（真彩）
        public const string ZhuohuanRingWave = "base_ring_wave";  // 480×270 灼环共享底座（索引，按条目色板现染）
        public const string ZhuohuanKeyframes = "kf_zhuohuan";    // 灼环专属关键帧 3 帧（索引）

        /// <summary>图元名 → 源锚点（像素）。Blit 时把该源点对到目标点。</summary>
        private static readonly Dictionary<string, float[]> Anchors = new Dictionary<string, float[]>
        {
            { FlameTongue, new[] { 90f, 102f } },
            { EmberGrain, new[] { 30f, 30f } },
            { SmokePuff, new[] { 120f, 99f } },
            { ArcRot, new[] { 163f, 157f } },
            { BlastBurst, new[] { 205f, 205f } },
            { StreakThrust, new[] { 8f, 44f } },
            { StreakTail, new[] { 212f, 44f } },
            { CometOrb, new[] { 120f, 120f } },
            { FlameRibbon, new[] { 312f, 89f } },
            { ShockRing, new[] { 140f, 52f } },
            { ScorchPatch, new[] { 160f, 21f } },
            { WhiteCore, new[] { 100f, 103f } },
            // 生物意象（锚点 = build_beast_books.py 输出；龙口两本原帧书锚 0,0 = 整画布原样贴）
            { DragonHead, new[] { 104.0f, 126.0f } },
            { DragonCoil, new[] { 121.0f, 146.5f } },
            { DragonFlight, new[] { 0f, 0f } },
            { DragonBlast, new[] { 0f, 0f } },
            { PhoenixFlight, new[] { 0f, 0f } },
            { SnakeHead, new[] { 37.1f, 185.2f } },
            { SnakeBody, new[] { 196.0f, 96.0f } },
            { PythonHead, new[] { 31.7f, 154.0f } },
            { PythonCoil, new[] { 166.0f, 134.0f } },
            { PythonStraight, new[] { 251.0f, 73.5f } },
        };

        /// <summary>通用火元素 12 件：打进共享 spritesheet（fx_atlas_0.png），sheet / .pxb 两条后端逐像素等价。</summary>
        public static readonly string[] SheetUnits =
        {
            FlameTongue, EmberGrain, SmokePuff, ArcRot, BlastBurst,
            StreakThrust, StreakTail, ShockRing, ScorchPatch, WhiteCore,
            CometOrb, FlameRibbon,
        };

        /// <summary>生物意象（兽形）10 件：不进 spritesheet（共享 sheet 常驻 5.3MB 已满），只走 .pxb 单帧解码。</summary>
        public static readonly string[] BeastUnits =
        {
            DragonHead, DragonCoil, DragonFlight, DragonBlast,
            PhoenixFlight,
            SnakeHead, SnakeBody,
            PythonHead, PythonCoil, PythonStraight,
        };

        /// <summary>图元全部名称（门禁/自检遍历用）= 通用 12 + 兽形 10。</summary>
        public static readonly string[] All = BuildAll();

        private static string[] BuildAll()
        {
            var list = new List<string>(SheetUnits.Length + BeastUnits.Length);
            list.AddRange(SheetUnits);
            list.AddRange(BeastUnits);
            return list.ToArray();
        }

        public static PxFrameBook Get(string pName)
        {
            return PxFrameBook.Get(pName);
        }

        public static bool Ready(string pName)
        {
            if (PxSheetAtlas.Ready(pName)) return true;
            PxFrameBook b = PxFrameBook.Get(pName);
            return b != null && b.Ready;
        }

        public static float AnchorX(string pName)
        {
            float[] a;
            return Anchors.TryGetValue(pName, out a) ? a[0] : 0f;
        }

        public static float AnchorY(string pName)
        {
            float[] a;
            return Anchors.TryGetValue(pName, out a) ? a[1] : 0f;
        }

        /// <summary>弧段角度（度）→ 帧占比。arc_rot 9 帧覆盖 -52°..+52°，每 13° 一帧。</summary>
        public static float ArcU(float pDeg)
        {
            float u = (pDeg + 52f) / 104f;
            if (u < 0f) u = 0f;
            if (u > 0.999f) u = 0.999f;
            return u;
        }

        /// <summary>按帧占比取帧号（防越界），组合时统一走这里。</summary>
        public static int FrameAt(PxFrameBook pBook, float pU)
        {
            if (pBook == null || pBook.Count <= 0) return 0;
            int i = (int)System.Math.Floor(pU * pBook.Count);
            if (i < 0) i = 0;
            if (i > pBook.Count - 1) i = pBook.Count - 1;
            return i;
        }

        /// <summary>
        /// 按图元名 + 帧占比贴图（锚点自动对齐），并用**条目自己的 8 阶色板**上色。
        /// 图集帧书存的是色板序号（见 tools/pxfx_book/build_fire_atlas_src.py），
        /// 因此同一条图元可以被 450 条各不相同的色板复用，且永远不会串到板外颜色。
        /// </summary>
        public static void Blit(PxPainter p, string pName, float pU,
                                float pDstX, float pDstY, float pScaleX, float pScaleY,
                                float pAlpha, uint[] pPalette)
        {
            // 优先走 spritesheet（整张图解一次常驻、按矩形取帧）；sheet 缺失或禁用时回退 .pxb。
            if (PxSheetAtlas.Ready(pName))
            {
                PxSheetAtlas.BlitIndexed(p, pName, PxSheetAtlas.FrameAt(pName, pU),
                                         AnchorX(pName), AnchorY(pName), pDstX, pDstY,
                                         pScaleX, pScaleY, pPalette, pAlpha);
                return;
            }
            PxFrameBook b = PxFrameBook.Get(pName);
            if (b == null || !b.Ready || pPalette == null || pPalette.Length == 0) return;
            b.BlitIndexed(p, FrameAt(b, pU), AnchorX(pName), AnchorY(pName), pDstX, pDstY,
                          pScaleX, pScaleY, pPalette, pAlpha);
        }
    }
}
