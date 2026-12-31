#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>v1.5.28 渲染管线统一：两层合成 / EdgeFade / 世界缩放锚点镜像 / Hue Alpha。</summary>
    public class PixelFxPipelineTests
    {
        private sealed class ProbeEffect : IPxEffect
        {
            public void Update(float dt) { }
            public void DrawBack(PxPainter p) { }
            public void Draw(PxPainter p)
            {
                p.Put(10, 10, PxColor.Rgba(200, 100, 40, 160));
                p.Add(10, 10, PxColor.Rgb(80, 60, 20), 0.5f);
                p.Put(12, 10, PxColor.Rgb(10, 200, 30));
            }
        }

        private sealed class EdgeProbeEffect : IPxEffect
        {
            public void Update(float dt) { }
            public void DrawBack(PxPainter p) { }
            public void Draw(PxPainter p)
            {
                p.Add(0, 0, PxColor.Rgb(200, 200, 200), 1f);
                p.Add(20, 20, PxColor.Rgb(200, 200, 200), 1f);
            }
        }

        private sealed class FlatEffect : IPxEffect
        {
            private readonly uint _c;
            private readonly int _w, _h;
            public FlatEffect(uint c, int w, int h) { _c = c; _w = w; _h = h; }
            public void Update(float dt) { }
            public void DrawBack(PxPainter p) { }
            public void Draw(PxPainter p)
            {
                for (int y = 0; y < _h; y++)
                    for (int x = 0; x < _w; x++)
                        p.Put(x, y, _c);
            }
        }

        private static PxEffectMeta Meta(int w, int h, int ox, int oy)
        {
            return new PxEffectMeta("probe", "probe", w, h, ox, oy, 1f, 30, "ground");
        }

        private static bool HasLightPoint(byte[] rgba, int w, int x, int y)
        {
            int j = (y * w + x) * 4;
            return rgba[j + 3] != 0 && (rgba[j] != 0 || rgba[j + 1] != 0 || rgba[j + 2] != 0);
        }

        [Fact]
        public void SplitLayers_CompositeOver_MatchesFrameComposite()
        {
            int w = 8, h = 8;
            var frame = new PxFrame(w, h, 0, 0);
            var rnd = new System.Random(1234);
            for (int i = 0; i < w * h; i++)
            {
                frame.Color[i] = (uint)rnd.Next(0, 256) | ((uint)rnd.Next(0, 256) << 8)
                    | ((uint)rnd.Next(0, 256) << 16) | ((uint)rnd.Next(0, 256) << 24);
                frame.Light[i] = ((uint)rnd.Next(0, 256) | ((uint)rnd.Next(0, 256) << 8)
                    | ((uint)rnd.Next(0, 256) << 16)) & 0xFFFFFFu;
            }
            byte[] baseBuf = new byte[w * h * 4];
            byte[] lightBuf = null;
            bool hasLight = PxRenderPipeline.SplitLayers(frame, baseBuf, ref lightBuf);
            Assert.True(hasLight);

            byte[] viaPipeline = new byte[w * h * 4];
            PxRenderPipeline.FillBackground(viaPipeline, w, h, PxColor.Hex("#141820"));
            PxRenderPipeline.CompositeOver(viaPipeline, baseBuf, lightBuf);

            byte[] viaFrame = new byte[w * h * 4];
            frame.Composite(viaFrame, PxColor.Hex("#141820"));
            Assert.Equal(viaFrame, viaPipeline);
        }

        [Fact]
        public void Glow_AddsToBackground_DoesNotMaskIt()
        {
            int w = 4, h = 4;
            var frame = new PxFrame(w, h, 0, 0);
            frame.Light[0] = 0x00326400u; // R=0,G=100,B=50 little-endian
            byte[] baseBuf = new byte[w * h * 4];
            byte[] lightBuf = null;
            Assert.True(PxRenderPipeline.SplitLayers(frame, baseBuf, ref lightBuf));

            uint bg = PxColor.Hex("#102030");
            byte[] dst = new byte[w * h * 4];
            PxRenderPipeline.FillBackground(dst, w, h, bg);
            PxRenderPipeline.CompositeOver(dst, baseBuf, lightBuf);

            Assert.Equal(16 + 0, dst[0]);
            Assert.Equal(32 + 100, dst[1]);
            Assert.Equal(48 + 50, dst[2]);
            Assert.Equal(255, dst[3]);
        }

        [Fact]
        public void PartialBaseAlpha_LetsBackgroundShowThrough_ThenAddsLight()
        {
            int w = 4, h = 4;
            var frame = new PxFrame(w, h, 0, 0);
            frame.Color[0] = PxColor.Rgba(200, 100, 50, 128);
            frame.Light[0] = PxColor.Rgb(40, 20, 10);
            byte[] baseBuf = new byte[w * h * 4];
            byte[] lightBuf = null;
            PxRenderPipeline.SplitLayers(frame, baseBuf, ref lightBuf);

            uint bg = PxColor.Rgb(10, 20, 30);
            byte[] dst = new byte[w * h * 4];
            PxRenderPipeline.FillBackground(dst, w, h, bg);
            PxRenderPipeline.CompositeOver(dst, baseBuf, lightBuf);

            float a = 128f / 255f;
            Assert.Equal((byte)(200 * a + 10 * (1 - a) + 40), dst[0]);
            Assert.Equal((byte)(100 * a + 20 * (1 - a) + 20), dst[1]);
            Assert.Equal((byte)(50 * a + 30 * (1 - a) + 10), dst[2]);
            Assert.Equal(255, dst[3]);
        }

        [Fact]
        public void Composite_ClampsAt255()
        {
            int w = 4, h = 4;
            var frame = new PxFrame(w, h, 0, 0);
            frame.Color[0] = PxColor.Rgba(250, 250, 250, 255);
            frame.Light[0] = PxColor.Rgb(100, 100, 100);
            byte[] buf = new byte[w * h * 4];
            frame.Composite(buf, PxColor.Rgb(200, 200, 200));
            Assert.Equal(255, buf[0]);
            Assert.Equal(255, buf[1]);
            Assert.Equal(255, buf[2]);
            Assert.Equal(255, buf[3]);
        }

        [Fact]
        public void RenderFrame_AppliesSharedEdgeFade()
        {
            int w = 48, h = 48;
            var frame = new PxFrame(w, h, 0, 0);
            var painter = new PxPainter(frame);
            var meta = Meta(w, h, 0, 0);
            byte[] baseBuf = new byte[w * h * 4];
            byte[] lightBuf = null;
            var fx = new EdgeProbeEffect();

            Assert.True(PxRenderPipeline.RenderFrame(frame, painter, fx, meta, baseBuf, ref lightBuf));
            // 边缘 (0,0) 的辉光被 EdgeFade 压暗；内部 (20,20) 不衰减。
            Assert.InRange((int)lightBuf[0], 0, 12);
            int inner = (20 * w + 20) * 4;
            Assert.True(lightBuf[inner] >= 190);
        }

        [Fact]
        public void EdgeFadePixels_IsSingleSharedConstant()
        {
            Assert.Equal(8, PxRenderPipeline.EdgeFadePixels);
        }

        [Fact]
        public void Placement_32PxPerTile_AndPivotFromOrigin()
        {
            Assert.Equal(32f, PxPlacement.PixelsPerTile);
            Assert.Equal(5.5f, PxPlacement.WorldTilesOf(176, 1f), 3);
            Assert.Equal(5.5f / 176f, PxPlacement.LayerScale(176, 5.5f), 6);
            Assert.Equal(24f / 176f, PxPlacement.PivotX(176, 24), 6);
            Assert.Equal(1f - 72f / 88f, PxPlacement.PivotY(88, 72), 6);
        }

        [Fact]
        public void Placement_FieldRadius_MatchesJudgementRadius()
        {
            // 留温：384x288 画布，DiskRadiusPx=174，判定半径 5.0 格 → 屏幕半径 160px。
            float px = PxPlacement.ScreenPixelsPerCanvasPixel(384, 1f, 5.0f, 174f);
            Assert.Equal(160f, px * 174f, 3);
            Assert.Equal(5.0f * 384f / 174f, PxPlacement.ResolveWorldTiles(384, 1f, 5.0f, 174f), 4);
            // 无领域参数时退回普通 32px/格口径。
            Assert.Equal(5.5f, PxPlacement.ResolveWorldTiles(176, PxPlacement.WorldTilesOf(176, 1f), 0f, 0f), 4);
        }

        private static PxWorldView View(int w, int h, float anchorX, float anchorY, bool mirror = false)
        {
            return new PxWorldView
            {
                Width = w, Height = h, PixelsPerTile = 32f,
                AnchorX = anchorX, AnchorY = anchorY, MirrorX = mirror
            };
        }

        [Fact]
        public void WorldComposer_AnchorScaleMirror_PixelExact()
        {
            var meta = Meta(32, 32, 0, 0);
            float scale = PxPlacement.LayerScale(32, 1f); // 1 格 = 32 屏幕像素 → 1 画布 px = 1 屏幕 px
            var view = View(128, 128, 64f, 64f);

            int cx, cy;
            Assert.True(PxWorldComposer.TryMapViewPixel(view, meta, scale, 64, 64, out cx, out cy));
            Assert.Equal(0, cx); Assert.Equal(0, cy);
            Assert.True(PxWorldComposer.TryMapViewPixel(view, meta, scale, 95, 94, out cx, out cy));
            Assert.Equal(31, cx); Assert.Equal(30, cy);
            Assert.False(PxWorldComposer.TryMapViewPixel(view, meta, scale, 96, 64, out cx, out cy));
            Assert.False(PxWorldComposer.TryMapViewPixel(view, meta, scale, 63, 64, out cx, out cy));

            var metaMid = Meta(32, 32, 16, 16);
            var mirrorView = View(128, 128, 64f, 64f, true);
            Assert.True(PxWorldComposer.TryMapViewPixel(mirrorView, metaMid, scale, 64, 64, out cx, out cy));
            Assert.Equal(15, cx); Assert.Equal(16, cy);
            Assert.True(PxWorldComposer.TryMapViewPixel(mirrorView, metaMid, scale, 63, 64, out cx, out cy));
            Assert.Equal(16, cx); Assert.Equal(16, cy);
            Assert.False(PxWorldComposer.TryMapViewPixel(mirrorView, metaMid, scale, 96, 64, out cx, out cy));
            Assert.False(PxWorldComposer.TryMapViewPixel(mirrorView, metaMid, scale, 31, 64, out cx, out cy));
        }

        [Fact]
        public void WorldComposer_Scale2_DoublesOnScreen()
        {
            var meta = Meta(32, 32, 16, 16);
            float scale2 = PxPlacement.LayerScale(32, 2f); // 2 格 = 64 屏幕 px
            var view = View(160, 160, 80f, 80f);
            int cx, cy;
            // 画布锚点 (16,16) 落在 (80,80)。
            Assert.True(PxWorldComposer.TryMapViewPixel(view, meta, scale2, 80, 80, out cx, out cy));
            Assert.Equal(16, cx); Assert.Equal(16, cy);
            Assert.True(PxWorldComposer.TryMapViewPixel(view, meta, scale2, 110, 110, out cx, out cy));
            Assert.Equal(31, cx); Assert.Equal(31, cy);
            Assert.False(PxWorldComposer.TryMapViewPixel(view, meta, scale2, 112, 80, out cx, out cy));
        }

        [Fact]
        public void WorldComposer_Composite_LeavesOutsideUntouched_AndDrawsInside()
        {
            int w = 64, h = 64;
            var meta = Meta(32, 32, 16, 16);
            var frame = new PxFrame(32, 32, 16, 16);
            frame.Color[16 * 32 + 16] = PxColor.Rgba(255, 0, 0, 255);
            byte[] baseBuf = new byte[32 * 32 * 4];
            byte[] lightBuf = null;
            PxRenderPipeline.SplitLayers(frame, baseBuf, ref lightBuf);

            byte[] dst = new byte[w * h * 4];
            PxRenderPipeline.FillBackground(dst, w, h, PxColor.Rgb(10, 10, 10));
            var view = View(w, h, 32f, 32f);
            float scale = PxPlacement.LayerScale(32, 1f);
            PxWorldComposer.Composite(dst, view, meta, scale, baseBuf, lightBuf);

            // 锚点像素 (32,32) 为纯红；旁边未绘制像素保持底色。
            int j = (32 * w + 32) * 4;
            Assert.Equal(255, dst[j]);
            Assert.Equal(0, dst[j + 1]);
            Assert.Equal(0, dst[j + 2]);
            int outJ = (0 * w + 0) * 4;
            Assert.Equal(10, dst[outJ]);
        }

        [Fact]
        public void RenderFrame_AppliesAlphaAndHue_ToBothLayers()
        {
            int w = 24, h = 24;
            var frame = new PxFrame(w, h, 0, 0);
            var painter = new PxPainter(frame);
            var meta = Meta(w, h, 0, 0);
            byte[] baseBuf = new byte[w * h * 4];
            byte[] lightBuf = null;

            Assert.True(PxRenderPipeline.RenderFrame(frame, painter, new ProbeEffect(), meta, baseBuf, ref lightBuf, 0f, 0.5f));
            // 画布 (10,10) 对应底色 (200,100,40,160) → A=80；辉光 (40,30,10)*0.5=(20,15,5)，A=255。
            int j = (10 * w + 10) * 4;
            Assert.Equal(80, baseBuf[j + 3]);
            Assert.Equal(20, lightBuf[j]);
            Assert.Equal(15, lightBuf[j + 1]);
            Assert.Equal(5, lightBuf[j + 2]);
            Assert.Equal(255, lightBuf[j + 3]);

            // 色相旋转 120°：纯红底 → 绿，辉光同样旋转。
            var frame2 = new PxFrame(w, h, 0, 0);
            var painter2 = new PxPainter(frame2);
            byte[] base2 = new byte[w * h * 4];
            byte[] light2 = null;
            Assert.False(PxRenderPipeline.RenderFrame(frame2, painter2, new FlatEffect(PxColor.Rgba(255, 0, 0, 255), 1, 1),
                meta, base2, ref light2, 120f, 1f));
            Assert.Equal(0, base2[0]);
            Assert.Equal(255, base2[1]);
            Assert.Equal(0, base2[2]);
            Assert.Equal(255, base2[3]);
        }
    }
}
#endif
