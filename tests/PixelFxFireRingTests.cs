#if UNIT_TESTS
using System;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    public class PixelFxFireRingTests
    {
        private static PxFrame Render(PxFireRing fx, int frames, int fps)
        {
            var frame = new PxFrame(PxFireRing.FrameW, PxFireRing.FrameH);
            var painter = new PxPainter(frame);
            float dt = 1f / fps;
            for (int i = 0; i < frames; i++)
            {
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                frame.Clear();
                painter.Reset().Place(PxFireRing.FrameOx, PxFireRing.FrameOy);
                fx.DrawBack(painter);
                fx.Draw(painter);
            }
            return frame;
        }

        [Fact]
        public void Meta_MatchesUpstream()
        {
            Assert.Equal(224, PxFireRing.FrameW);
            Assert.Equal(128, PxFireRing.FrameH);
            Assert.Equal(112, PxFireRing.FrameOx);
            Assert.Equal(92, PxFireRing.FrameOy);
            Assert.Equal(3.9f, PxFireRing.Duration);
            Assert.Equal(30, PxFireRing.Fps);
        }

        [Fact]
        public void SameSeed_RendersIdenticalFrames()
        {
            var a = Render(new PxFireRing(), 36, 30);
            var b = Render(new PxFireRing(), 36, 30);
            for (int i = 0; i < a.Color.Length; i++)
            {
                Assert.Equal(a.Color[i], b.Color[i]);
                Assert.Equal(a.Light[i], b.Light[i]);
            }
        }

        [Fact]
        public void Ring_BurnsAtOneSecond()
        {
            var f = Render(new PxFireRing(), 30, 30);
            int lit = 0;
            for (int i = 0; i < f.Color.Length; i++) if (f.Color[i] != 0u) lit++;
            Assert.True(lit > 1500, "ring should be burning wide at t=1.0s, got " + lit);
            int glow = 0;
            for (int i = 0; i < f.Light.Length; i++) if (f.Light[i] != 0u) glow++;
            Assert.True(glow > 1000, "ring should throw light at t=1.0s, got " + glow);
        }

        [Fact]
        public void Effect_GoesOutByEnd()
        {
            var f = Render(new PxFireRing(), 115, 30);
            int lit = 0;
            for (int i = 0; i < f.Color.Length; i++) if (f.Color[i] != 0u) lit++;
            Assert.True(lit < 40, "effect should be spent by 3.83s, got " + lit);
        }

        [Fact]
        public void Front_RunsOutwardToReach()
        {
            var fx = new PxFireRing();
            Assert.Equal(0f, fx.Front(0.32f), 3);
            Assert.Equal(92f, fx.Front(1.2f), 2);
            float near = fx.ReachedAt(10f), far = fx.ReachedAt(88f);
            Assert.True(near < far, "front reaches near sites first");
            Assert.True(near > 0.32f && far < 1.2f);
        }
    }
}
#endif
