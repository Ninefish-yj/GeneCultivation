#if UNIT_TESTS
using Code.Combat.Moves;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    public class MotionCurveTests
    {
        private const float W = 0.05f, H = 0.09f, D = 0.06f, B = 0.18f;
        private const float O = 0.10f, JH = 0.05f, JB = 0.22f;
        private const float Eps = 1e-4f;

        [Fact]
        public void Strike_StartsAtZero_AndStaysWithinUnitRange()
        {
            float total = MotionCurve.StrikeTotal(W, H, D, B);
            Assert.Equal(W + H + D + B, total, 4);
            Assert.Equal(0f, MotionCurve.Strike(0f, W, H, D, B), 4);
            for (float t = 0f; t <= total + 0.1f; t += 0.002f)
            {
                float v = MotionCurve.Strike(t, W, H, D, B);
                Assert.True(v <= 1f + Eps && v >= MotionCurve.WindPull - Eps, "t=" + t + " v=" + v);
            }
        }

        [Fact]
        public void Strike_WindPhase_PullsBackToWindPull()
        {
            float atEndOfWind = MotionCurve.Strike(W, W, H, D, B);
            Assert.Equal(MotionCurve.WindPull, atEndOfWind, 3);
            float mid = MotionCurve.Strike(W * 0.5f, W, H, D, B);
            Assert.True(mid < 0f && mid > MotionCurve.WindPull, "mid=" + mid);
        }

        [Fact]
        public void Strike_HitPhase_MonotonicUpToPeak_ThenHoldAndBack()
        {
            float prev = MotionCurve.Strike(W, W, H, D, B);
            for (float t = W; t <= W + H; t += 0.005f)
            {
                float v = MotionCurve.Strike(t, W, H, D, B);
                Assert.True(v >= prev - Eps, "hit not monotonic at t=" + t);
                prev = v;
            }
            Assert.Equal(1f, MotionCurve.Strike(W + H, W, H, D, B), 3);
            Assert.Equal(1f, MotionCurve.Strike(W + H + D * 0.5f, W, H, D, B), 4);
            // 收步中段越过 0.5，之后单调回到 0
            float midBack = MotionCurve.Strike(W + H + D + B * 0.5f, W, H, D, B);
            Assert.Equal(0.5f, midBack, 3);
            Assert.Equal(0f, MotionCurve.Strike(W + H + D + B, W, H, D, B), 4);
            Assert.Equal(0f, MotionCurve.Strike(W + H + D + B + 1f, W, H, D, B), 4);
        }

        [Fact]
        public void Strike_NegativeOrZeroTime_IsZero()
        {
            Assert.Equal(0f, MotionCurve.Strike(-1f, W, H, D, B), 4);
            Assert.Equal(0f, MotionCurve.Strike(0f, W, H, D, B), 4);
        }

        [Fact]
        public void Juke_OutHoldBack_Shape()
        {
            float total = MotionCurve.JukeTotal(O, JH, JB);
            Assert.Equal(O + JH + JB, total, 4);
            Assert.Equal(0f, MotionCurve.Juke(0f, O, JH, JB), 4);
            Assert.Equal(1f, MotionCurve.Juke(O, O, JH, JB), 3);
            Assert.Equal(1f, MotionCurve.Juke(O + JH * 0.5f, O, JH, JB), 4);
            Assert.Equal(0.5f, MotionCurve.Juke(O + JH + JB * 0.5f, O, JH, JB), 3);
            Assert.Equal(0f, MotionCurve.Juke(total, O, JH, JB), 4);
            Assert.Equal(0f, MotionCurve.Juke(total + 0.5f, O, JH, JB), 4);
            for (float t = 0f; t <= total + 0.05f; t += 0.002f)
            {
                float v = MotionCurve.Juke(t, O, JH, JB);
                Assert.True(v >= -Eps && v <= 1f + Eps, "t=" + t + " v=" + v);
            }
        }

        [Fact]
        public void Total_ClampsZeroSegments()
        {
            Assert.True(MotionCurve.StrikeTotal(0f, 0f, 0f, 0f) > 0f);
            Assert.True(MotionCurve.JukeTotal(0f, 0f, 0f) > 0f);
        }
    }
}
#endif
