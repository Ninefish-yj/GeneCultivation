#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 燎刃·余温线（px-tech-liaoren）样板自检：契约尺寸、四阶段出像素、白芯仅一帧 4px、
    /// 配色只许四档、不成粒子云、末两帧清空。单类程序化，不叠其他特效。
    /// </summary>
    public class PixelFxTechLiaorenTests
    {
        private static readonly HashSet<uint> Palette = new HashSet<uint>
        {
            0u,
            PxColor.Hex("#FFFFFF"),
            PxColor.Hex("#FF7A2A"),
            PxColor.Hex("#8F2B10"),
            PxColor.Hex("#1A1010")
        };

        private static PxFrame Step(PxEffectMeta meta, int frame, out IPxEffect fx)
        {
            fx = PxEffects.Create(meta.Id);
            var buf = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(buf);
            float dt = 1f / meta.Fps;
            for (int i = 0; i <= frame; i++)
            {
                int sub = System.Math.Max(1, (int)System.Math.Ceiling(dt * 120f - 1e-6));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                buf.Clear();
                painter.Reset();
                painter.Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);
            }
            return buf;
        }

        [Fact]
        public void Meta_Contract_160_12s_36Frames()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            Assert.NotNull(m);
            Assert.Equal(160, m.W);
            Assert.Equal(160, m.H);
            Assert.Equal(80, m.Ox);
            Assert.Equal(80, m.Oy);
            Assert.Equal(1.2f, m.Duration, 3);
            Assert.Equal(30, m.Fps);
            Assert.Equal(36, (int)System.Math.Round(m.Duration * m.Fps));
        }

        [Fact]
        public void Four_Stages_Each_Have_Pixels()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            // 收束 f1 / 划出 f5 / 算账 f9 / 余温 f18
            foreach (int frame in new[] { 1, 5, 9, 18 })
            {
                PxFrame buf = Step(m, frame, out _);
                int nz = 0;
                foreach (uint c in buf.Color) if (c != 0u) nz++;
                Assert.True(nz > 0, "frame " + frame + " 无像素");
            }
        }

        [Fact]
        public void WhiteCore_OneFrame_AtMostFourPixels()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            uint white = PxColor.Hex("#FFFFFF");
            int whiteFrames = 0;
            for (int f = 0; f < 36; f++)
            {
                PxFrame buf = Step(m, f, out _);
                int w = 0;
                foreach (uint c in buf.Color) if (c == white) w++;
                if (w > 0) { whiteFrames++; Assert.True(w <= 4, "白芯像素 " + w); }
            }
            Assert.Equal(1, whiteFrames);
        }

        [Fact]
        public void Colors_Stay_Inside_FourPalette()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            for (int f = 0; f < 36; f++)
            {
                PxFrame buf = Step(m, f, out _);
                foreach (uint c in buf.Color)
                    Assert.True(Palette.Contains(c), "frame " + f + " 越界颜色 " + c);
            }
        }

        [Fact]
        public void No_ParticleCloud_PixelCap()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            int max = 0;
            for (int f = 0; f < 36; f++)
            {
                PxFrame buf = Step(m, f, out _);
                int nz = 0;
                foreach (uint c in buf.Color) if (c != 0u) nz++;
                if (nz > max) max = nz;
            }
            Assert.True(max < 260, "峰值像素 " + max);
        }

        [Fact]
        public void LastTwoFrames_Empty()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            foreach (int f in new[] { 34, 35 })
            {
                PxFrame buf = Step(m, f, out _);
                foreach (uint c in buf.Color) Assert.Equal(0u, c);
            }
        }
    }
}
#endif
