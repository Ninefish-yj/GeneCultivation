#if UNIT_TESTS
using System;
using Code.Combat.Fx;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>超神法相·纯数学层：门槛、生长曲线、透明包络、飘带展开与扇形。</summary>
    public class DharmaFigureTests
    {
        [Theory]
        [InlineData(11, false)]
        [InlineData(12, false)]
        [InlineData(13, true)]
        [InlineData(14, true)]
        public void AnyForTier_StartsAtThirteen(int pTier, bool pExpected)
        {
            Assert.Equal(pExpected, DharmaFigure.AnyForTier(pTier));
        }

        [Fact]
        public void Grow_StartsAtFloor_EndsAtOne_AndRisesMonotonically()
        {
            Assert.Equal(0.22f, DharmaFigure.Grow(0f), 4);
            Assert.Equal(1f, DharmaFigure.Grow(DharmaFigure.GrowSeconds + 0.1f), 4);

            float prev = -1f;
            for (int i = 0; i <= 40; i++)
            {
                float v = DharmaFigure.Grow(i * 0.05f);
                Assert.True(v >= prev, "生长曲线不应回落");
                prev = v;
            }
        }

        [Fact]
        public void Grow_StaysLowInTheFirstQuarter()
        {
            // smoothstep 前段慢：0.5 秒时还不到一半高度
            Assert.InRange(DharmaFigure.Grow(0.5f), 0.22f, 0.40f);
        }

        [Fact]
        public void Alpha_FadesInFadesOut_AndPeaksMidway()
        {
            Assert.Equal(0f, DharmaFigure.Alpha(0f), 4);
            Assert.Equal(0f, DharmaFigure.Alpha(DharmaFigure.Duration), 4);
            Assert.Equal(0f, DharmaFigure.Alpha(DharmaFigure.Duration + 1f), 4);

            float peak = DharmaFigure.Alpha(2.5f);
            Assert.InRange(peak, 0.80f, 0.83f);
            Assert.True(DharmaFigure.Alpha(4.0f) > 0.7f);
            Assert.True(DharmaFigure.Alpha(5.0f) < 0.3f);
        }

        [Fact]
        public void Expand_OnlyAfterFadeStart()
        {
            Assert.Equal(1f, DharmaFigure.Expand(1f), 4);
            Assert.Equal(1f, DharmaFigure.Expand(DharmaFigure.FadeStart), 4);
            Assert.Equal(1.06f, DharmaFigure.Expand(DharmaFigure.Duration), 4);
        }

        [Fact]
        public void RibbonGrow_IsStaggered_FirstBeforeLast()
        {
            Assert.Equal(0f, DharmaFigure.RibbonGrow(DharmaFigure.RibbonCount - 1, 0.30f), 4);
            Assert.True(DharmaFigure.RibbonGrow(0, 0.9f) > 0.9f);
            Assert.True(DharmaFigure.RibbonGrow(0, 1.6f) > DharmaFigure.RibbonGrow(DharmaFigure.RibbonCount - 1, 1.6f));
            Assert.Equal(1f, DharmaFigure.RibbonGrow(0, 3f), 4);
        }

        [Fact]
        public void RibbonAngle_SpreadsLeftToRight()
        {
            // 展开完成后，扇面从左到右角度递增
            float left = DharmaFigure.RibbonAngle(0, 3f);
            float mid = DharmaFigure.RibbonAngle(DharmaFigure.RibbonCount / 2, 3f);
            float right = DharmaFigure.RibbonAngle(DharmaFigure.RibbonCount - 1, 3f);
            Assert.True(left < mid && mid < right);
            Assert.InRange(left, -30f, -10f);
            Assert.InRange(right, 10f, 30f);
            Assert.InRange(Math.Abs(mid), 0f, 6f);
        }

        [Fact]
        public void RibbonLength_LongestInTheMiddle()
        {
            float edge = DharmaFigure.RibbonLengthMul(0);
            float mid = DharmaFigure.RibbonLengthMul(DharmaFigure.RibbonCount / 2);
            Assert.True(mid > edge);
            Assert.InRange(mid, 0.96f, 1.01f);
            Assert.InRange(edge, 0.73f, 0.76f);
        }

        [Fact]
        public void RibbonWidth_StaysInRange()
        {
            for (int i = 0; i < DharmaFigure.RibbonCount; i++)
            {
                Assert.InRange(DharmaFigure.RibbonWidthMul(i), 0.78f, 1.32f);
            }
        }

        [Fact]
        public void Spread_CoversBothEnds()
        {
            Assert.Equal(-1f, DharmaFigure.Spread(0), 4);
            Assert.Equal(1f, DharmaFigure.Spread(DharmaFigure.RibbonCount - 1), 4);
            // 12 条为偶数，没有正中一条，中间两条各偏 ±0.09
            Assert.InRange(Math.Abs(DharmaFigure.Spread(DharmaFigure.RibbonCount / 2)), 0f, 0.12f);
        }

        [Fact]
        public void CorePulseAndTassel_StayInSaneRange()
        {
            for (int i = 0; i < 120; i++)
            {
                float t = i * 0.05f;
                Assert.InRange(DharmaFigure.CorePulse(t), 0.71f, 1.01f);
                Assert.InRange(DharmaFigure.TasselAngle(t), -3.3f, 3.3f);
            }
        }

        [Fact]
        public void Hash01_IsDeterministic()
        {
            for (int i = 0; i < 100; i++)
            {
                float v = DharmaFigure.Hash01(i * 31 + 7);
                Assert.InRange(v, 0f, 1f);
                Assert.Equal(v, DharmaFigure.Hash01(i * 31 + 7), 6);
            }
        }
    }
}
#endif
