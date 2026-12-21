using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 共享手绘火元素图集：量产 450 条技巧特效时复用的公共图元层。
    ///
    /// 为什么要有这一层：如果每条都从零画素材，既画不动，各条之间也必然走形。
    /// 所以把"火怎么画"收敛到这些图元（焰舌/余烬/暖烟/月牙弧/直刺束/贴地环/灼痕/白热核），
    /// 条目之间只差**阶段节拍、缩放、目标距离、色板重出**。图元由
    /// <c>tools/pxfx_book/build_fire_atlas.py</c> 生成（逐像素吸附 8 阶色板，只允许板内色）。
    ///
    /// 生成器支持 <c>--palette</c> 换律重出，文件名不变（同名覆盖到 GameResources/fx/ytbook/），
    /// 因此代码只需要记图元名与锚点，换律不用改代码。
    /// </summary>
    public static class PxFireAtlas
    {
        public const string FlameTongue = "flame_tongue";     // 44×80, 12 帧，锚=底部中线
        public const string EmberGrain = "ember_grain";       // 18×18, 6 帧，锚=中心
        public const string SmokePuff = "smoke_puff";         // 130×96, 10 帧，锚=底部中线
        public const string ArcBand = "arc_band";             // 260×130, 8 帧，锚=下端出手点
        public const string StreakThrust = "streak_thrust";    // 170×44, 6 帧，锚=左端中线
        public const string ShockRing = "shock_ring";         // 280×90, 10 帧，锚=椭圆心
        public const string ScorchPatch = "scorch_patch";     // 150×44, 8 帧，锚=中心
        public const string WhiteCore = "white_core";         // 52×52, 8 帧，锚=中心

        /// <summary>图元名 → 源锚点（像素）。Blit 时把该源点对到目标点。</summary>
        private static readonly Dictionary<string, float[]> Anchors = new Dictionary<string, float[]>
        {
            { FlameTongue, new[] { 22f, 77f } },
            { EmberGrain, new[] { 9f, 9f } },
            { SmokePuff, new[] { 65f, 75f } },
            { ArcBand, new[] { 16f, 120f } },
            { StreakThrust, new[] { 4f, 22f } },
            { ShockRing, new[] { 140f, 50f } },
            { ScorchPatch, new[] { 75f, 27f } },
            { WhiteCore, new[] { 26f, 26f } },
        };

        /// <summary>图元全部名称（门禁/自检遍历用）。</summary>
        public static readonly string[] All =
        {
            FlameTongue, EmberGrain, SmokePuff, ArcBand,
            StreakThrust, ShockRing, ScorchPatch, WhiteCore,
        };

        public static PxFrameBook Get(string pName)
        {
            return PxFrameBook.Get(pName);
        }

        public static bool Ready(string pName)
        {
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
        /// 图集帧书存的是色板序号（见 tools/pxfx_book/build_fire_atlas.py），
        /// 因此同一条图元可以被 450 条各不相同的色板复用，且永远不会串到板外颜色。
        /// </summary>
        public static void Blit(PxPainter p, string pName, float pU,
                                float pDstX, float pDstY, float pScaleX, float pScaleY,
                                float pAlpha, uint[] pPalette)
        {
            PxFrameBook b = PxFrameBook.Get(pName);
            if (b == null || !b.Ready || pPalette == null || pPalette.Length == 0) return;
            b.BlitIndexed(p, FrameAt(b, pU), AnchorX(pName), AnchorY(pName), pDstX, pDstY,
                          pScaleX, pScaleY, pPalette, pAlpha);
        }
    }
}
