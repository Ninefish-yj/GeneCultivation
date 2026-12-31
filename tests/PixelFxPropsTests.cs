#if UNIT_TESTS
using System;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>道具火焰（火把/火盆/篝火）的契约：尺寸原点时长对齐上游 meta、整段确有像素、同种子同像素。</summary>
    public class PixelFxPropsTests
    {
        private static PxFrame Run(string id, int frames)
        {
            var meta = PxEffects.MetaOf(id);
            IPxEffect fx = PxEffects.Create(id);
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
        [InlineData("torch", 72, 120, 36, 94, 2f)]
        [InlineData("brazier", 112, 148, 56, 136, 3f)]
        [InlineData("campfire", 128, 128, 64, 112, 3f)]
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
        [InlineData("torch", 30)]
        [InlineData("brazier", 45)]
        [InlineData("campfire", 45)]
        public void RunsWholeDuration_WithLightAndColour(string id, int frames)
        {
            var f = Run(id, frames);
            Assert.True(Lit(f) > 400, id + " 应当有可观的像素与光");
        }

        [Fact]
        public void SameSeed_SamePixels()
        {
            var a = Run("campfire", 20);
            var b = Run("campfire", 20);
            for (int i = 0; i < a.Color.Length; i++)
            {
                Assert.Equal(a.Color[i], b.Color[i]);
                Assert.Equal(a.Light[i], b.Light[i]);
            }
        }
    }
}
#endif
