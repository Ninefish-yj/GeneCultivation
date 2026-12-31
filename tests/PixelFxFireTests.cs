#if UNIT_TESTS
using System;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>火系循环特效的契约与确定性：尺寸/原点/时长对齐上游 meta，整段跑完确有像素，同种子同像素。</summary>
    public class PixelFxFireTests
    {
        private static PxFrame Run(string id, int frames, int seed = -1)
        {
            var meta = PxEffects.MetaOf(id);
            IPxEffect fx = seed < 0 ? PxEffects.Create(id)
                : id == "fireball" ? new PxFireball(null, 5f, 120f, seed)
                : id == "fire-tornado" ? new PxFireTornado(null, 80f, seed)
                : new PxFireBreath(null, 0.24f, 320f, seed);
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            float dt = 1f / meta.Fps;
            for (int i = 0; i < frames; i++)
            {
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                frame.Clear();
                painter.Reset().Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);
            }
            return frame;
        }

        private static int Lit(PxFrame f)
        {
            int n = 0;
            for (int i = 0; i < f.Color.Length; i++) if (f.Color[i] != 0u || f.Light[i] != 0u) n++;
            return n;
        }

        [Theory]
        [InlineData("fireball", 136, 56, 112, 28, 1.2f)]
        [InlineData("fire-tornado", 120, 152, 60, 136, 2f)]
        [InlineData("fire-breath", 160, 116, 12, 72, 1.5f)]
        [InlineData("candle", 56, 76, 28, 64, 4f)]
        [InlineData("spirit-flame", 80, 124, 40, 94, 3f)]
        [InlineData("flamethrower", 184, 104, 30, 60, 1.6f)]
        [InlineData("flame-pillar", 184, 256, 92, 232, 5f)]
        [InlineData("meteor", 272, 232, 150, 208, 5f)]
        public void Meta_MatchesUpstream(string id, int w, int h, int ox, int oy, float duration)
        {
            var m = PxEffects.MetaOf(id);
            Assert.NotNull(m);
            Assert.Equal(w, m.W);
            Assert.Equal(h, m.H);
            Assert.Equal(ox, m.Ox);
            Assert.Equal(oy, m.Oy);
            Assert.Equal(duration, m.Duration, 4);
            Assert.Equal(30, m.Fps);
        }

        [Theory]
        [InlineData("fireball", 36)]
        [InlineData("fire-tornado", 60)]
        [InlineData("fire-breath", 45)]
        [InlineData("candle", 60)]
        [InlineData("spirit-flame", 45)]
        [InlineData("flamethrower", 24)]
        [InlineData("flame-pillar", 75)]
        [InlineData("meteor", 75)]
        public void RunsWholeDuration_WithLightAndColour(string id, int frames)
        {
            var f = Run(id, frames);
            Assert.True(Lit(f) > 200, id + " 应当有可观的像素与光");
        }

        [Fact]
        public void SameSeed_SamePixels()
        {
            var a = Run("fire-tornado", 20, 11);
            var b = Run("fire-tornado", 20, 11);
            for (int i = 0; i < a.Color.Length; i++)
            {
                Assert.Equal(a.Color[i], b.Color[i]);
                Assert.Equal(a.Light[i], b.Light[i]);
            }
        }
    }
}
#endif
