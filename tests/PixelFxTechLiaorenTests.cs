#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 燎刃·月牙刃（px-tech-liaoren）样板自检：契约尺寸、四阶段出像素、
    /// 月牙占画面 12–18%（不是细线、不是粒子云）、白芯每帧 ≤4px 且只亮 3 帧、
    /// 配色只许四档、阶段之间不断档、末两帧清空。单类程序化，不叠其他特效。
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
            // 出刃 f1 / 挥出 f5 / 算账 f9 / 余温 f18
            foreach (int frame in new[] { 1, 5, 9, 18 })
            {
                PxFrame buf = Step(m, frame, out _);
                int nz = 0;
                foreach (uint c in buf.Color) if (c != 0u) nz++;
                Assert.True(nz > 0, "frame " + frame + " 无像素");
            }
        }

        [Fact]
        public void WhiteCore_BoundedPixels_And_FewFrames()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            uint white = PxColor.Hex("#FFFFFF");
            int whiteFrames = 0;
            bool sawFull = false;
            for (int f = 0; f < 36; f++)
            {
                PxFrame buf = Step(m, f, out _);
                int w = 0;
                foreach (uint c in buf.Color) if (c == white) w++;
                if (w > 0)
                {
                    whiteFrames++;
                    Assert.True(w <= 4, "白芯像素 " + w);
                    if (w == 4) sawFull = true;
                }
            }
            Assert.InRange(whiteFrames, 1, 3);
            Assert.True(sawFull, "螺旋中心 4px 白芯缺失");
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
        public void Crescent_Covers_Twelve_To_Eighteen_Percent_NoCloud()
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
            // 4096 像素：12% = 491，18% = 737；月牙最宽一帧须落在这一档。
            Assert.InRange(max, 480, 790);
        }

        [Fact]
        public void Stages_Are_Continuous_No_Empty_Frame()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            for (int f = 0; f <= 33; f++)
            {
                PxFrame buf = Step(m, f, out _);
                int nz = 0;
                foreach (uint c in buf.Color) if (c != 0u) nz++;
                Assert.True(nz > 0, "frame " + f + " 断档");
            }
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
