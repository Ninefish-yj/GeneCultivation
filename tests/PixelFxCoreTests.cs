#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    public class PixelFxCoreTests
    {
        [Fact]
        public void Hex_ParsesShortAndLongForms()
        {
            Assert.Equal(PxColor.Rgb(255, 136, 68), PxColor.Hex("#f84"));
            Assert.Equal(PxColor.Rgb(255, 136, 34), PxColor.Hex("ff8822"));
            Assert.Equal(PxColor.None, PxColor.Hex(""));
        }

        [Fact]
        public void Mix_ClampsAtEnds()
        {
            uint a = PxColor.Rgb(0, 0, 0), b = PxColor.Rgb(100, 200, 40);
            Assert.Equal(a, PxColor.Mix(a, b, 0f));
            Assert.Equal(b, PxColor.Mix(a, b, 1f));
            Assert.Equal(b, PxColor.Mix(a, b, 3f));
            Assert.Equal(PxColor.Rgb(50, 100, 20), PxColor.Mix(a, b, 0.5f));
        }

        [Fact]
        public void Fit_KeepsEndsAndLength()
        {
            var src = new[] { PxColor.Hex("#000000"), PxColor.Hex("#ff0000"), PxColor.Hex("#ffffff") };
            var fit = PxColor.Fit(src, 9);
            Assert.Equal(9, fit.Length);
            Assert.Equal(src[0], fit[0]);
            Assert.Equal(src[src.Length - 1], fit[8]);
        }

        [Fact]
        public void HotFirst_ReversesRamp()
        {
            var src = new[] { 1u, 2u, 3u };
            var hot = PxColor.HotFirst(src);
            Assert.Equal(3u, hot[0]);
            Assert.Equal(1u, hot[2]);
        }

        [Fact]
        public void Noise_IsDeterministicAndBounded()
        {
            for (int i = 0; i < 64; i++)
            {
                float x = i * 0.37f;
                float a = PxMath.Noise(x, 7);
                float b = PxMath.Noise(x, 7);
                Assert.Equal(a, b);
                Assert.InRange(a, -1f, 1f);
            }
        }

        [Fact]
        public void Rand_IsStableAcrossCalls()
        {
            Assert.Equal(PxMath.Rand(3, 9, 27), PxMath.Rand(3, 9, 27));
            Assert.NotEqual(PxMath.Rand(3, 9, 27), PxMath.Rand(3, 9, 28));
        }

        [Fact]
        public void Rng_StaysInUnitRange()
        {
            var rng = new PxMath.Rng(6);
            for (int i = 0; i < 512; i++)
            {
                float v = rng.Next();
                Assert.InRange(v, 0f, 1f);
            }
        }

        [Fact]
        public void Painter_WritesInsideFrameOnly()
        {
            var f = new PxFrame(8, 8);
            var p = new PxPainter(f);
            p.Px(0f, 0f, PxColor.White);
            p.Px(7f, 7f, PxColor.White);
            p.Px(-1f, 3f, PxColor.White);
            p.Px(8f, 3f, PxColor.White);

            Assert.Equal(PxColor.White, f.Color[0]);
            Assert.Equal(PxColor.White, f.Color[7 * 8 + 7]);
            Assert.Equal(2, CountOpaque(f));
        }

        [Fact]
        public void Painter_SolidDiscIsSymmetric()
        {
            var f = new PxFrame(32, 32);
            var p = new PxPainter(f);
            p.Solid(16f, 16f, 5f, PxColor.White);
            Assert.Equal(PxColor.White, f.Color[16 * 32 + 16]);
            Assert.Equal(0u, f.Color[16 * 32 + 0]);
            Assert.Equal(f.Color[16 * 32 + 16 - 4], f.Color[16 * 32 + 16 + 4]);
        }

        [Fact]
        public void Painter_AddAccumulatesLight()
        {
            var f = new PxFrame(4, 4);
            var p = new PxPainter(f);
            uint glow = PxColor.Rgb(40, 20, 10);
            p.Add(1, 1, glow);
            p.Add(1, 1, glow);
            uint got = f.Light[1 * 4 + 1];
            Assert.Equal(80, PxColor.Red(got));
            Assert.Equal(40, PxColor.Green(got));
            Assert.Equal(20, PxColor.Blue(got));
        }

        [Fact]
        public void Frame_Composite_LightRaisesAlphaOverTransparency()
        {
            var f = new PxFrame(2, 1);
            f.Light[0] = PxColor.Rgb(255, 0, 0);
            var rgba = new byte[8];
            f.Composite(rgba);
            Assert.Equal(255, rgba[0]);
            Assert.Equal(255, rgba[3]);
            Assert.Equal(0, rgba[4 + 3]);
        }

        [Fact]
        public void Frame_Composite_OverBackgroundIgnoresAlpha()
        {
            var f = new PxFrame(1, 1);
            f.Color[0] = PxColor.Rgba(255, 0, 0, 128);
            var rgba = new byte[4];
            f.Composite(rgba, PxColor.Rgb(0, 0, 255));
            Assert.Equal(255, rgba[3]);
            Assert.InRange(rgba[0], 120, 135);
            Assert.InRange(rgba[2], 120, 135);
        }

        [Fact]
        public void Painter_PlaceMirrorsAndShifts()
        {
            var f = new PxFrame(16, 16);
            var p = new PxPainter(f);
            p.Place(8f, 8f, true, 0f);
            p.Px(-2f, 0f, PxColor.White);
            // 镜像后局部 (-2,0) 落在屏幕 (9.5,8.5)，取像素中心所在格 (9,8)
            Assert.Equal(PxColor.White, f.Color[8 * 16 + 9]);
            Assert.Equal(1, CountOpaque(f));
        }

        private static int CountOpaque(PxFrame f)
        {
            int n = 0;
            for (int i = 0; i < f.Color.Length; i++) if (f.Color[i] != 0u) n++;
            return n;
        }
    }
}
#endif
