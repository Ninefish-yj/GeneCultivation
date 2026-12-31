#if UNIT_TESTS
using System;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// spritesheet 后端与 .pxb 后端的**逐像素等价**测试。
    ///
    /// 把图集改打成一张 sheet 的前提是"效果不变"：同一图元、同一帧、同一锚点、同一缩放、
    /// 同一色板下，两条后端写进 PxFrame.Color 的结果必须完全一致（含 alpha）。
    /// 只比颜色不比 alpha 是不够的——覆盖差会直接让特效变胖变瘦。
    /// </summary>
    public class PixelFxSheetTests
    {
        private static readonly uint[] Pal =
        {
            PxColor.Hex("#2B0E06"), PxColor.Hex("#6E1F0C"), PxColor.Hex("#B03A12"),
            PxColor.Hex("#E85A1E"), PxColor.Hex("#FF8A3C"), PxColor.Hex("#FFC490"),
            PxColor.Hex("#FFF0DC"),
        };

        [Fact]
        public void Sheet_IsPackaged_WithEveryAtlasUnit()
        {
            PxSheetAtlas.ResetCache();
            Assert.True(PxSheetAtlas.SheetCount >= 1, "没找到 spritesheet（GameResources/fx/atlas）");
            foreach (string name in PxFireAtlas.SheetUnits)
            {
                Assert.True(PxSheetAtlas.Ready(name), "sheet 缺图元：" + name);
                Assert.True(PxSheetAtlas.FrameCount(name) > 0, "sheet 图元无帧：" + name);
            }
        }

        [Fact]
        public void Sheet_Anchors_MatchCodeAnchors()
        {
            PxSheetAtlas.ResetCache();
            foreach (string name in PxFireAtlas.SheetUnits)
            {
                PxSheetAtlas.Unit u = PxSheetAtlas.Get(name);
                Assert.NotNull(u);
                Assert.Equal(PxFireAtlas.AnchorX(name), u.Ax);
                Assert.Equal(PxFireAtlas.AnchorY(name), u.Ay);
            }
        }

        [Fact]
        public void Sheet_AndFrameBook_ProduceIdenticalPixels()
        {
            PxSheetAtlas.ResetCache();
            PxFrameBook.ResetCache();
            var frameA = new PxFrame(480, 270);
            var frameB = new PxFrame(480, 270);
            var painterA = new PxPainter(frameA);
            var painterB = new PxPainter(frameB);
            int compared = 0;
            foreach (string name in PxFireAtlas.SheetUnits)
            {
                PxFrameBook book = PxFrameBook.Get(name);
                Assert.True(book.Ready, "缺 .pxb 图元：" + name);
                int n = Math.Min(book.Count, PxSheetAtlas.FrameCount(name));
                Assert.True(n > 0, "图元无帧：" + name);
                for (int f = 0; f < n; f++)
                {
                    frameA.Clear();
                    frameB.Clear();
                    painterA.Reset();
                    painterB.Reset();
                    // 覆盖多种缩放/位移组合：整数倍、缩小、拉伸、贴边（测采样边界）
                    float sx = 0.37f + 0.61f * (f % 5) / 4f;
                    float sy = 0.41f + 0.55f * (f % 3) / 2f;
                    float dx = 120f + 7f * f;
                    float dy = 150f - 5f * f;
                    book.BlitIndexed(painterA, f, PxFireAtlas.AnchorX(name), PxFireAtlas.AnchorY(name),
                                     dx, dy, sx, sy, Pal, 0.83f);
                    PxSheetAtlas.BlitIndexed(painterB, name, f, PxFireAtlas.AnchorX(name), PxFireAtlas.AnchorY(name),
                                             dx, dy, sx, sy, Pal, 0.83f);
                    for (int i = 0; i < frameA.Color.Length; i++)
                    {
                        if (frameA.Color[i] != frameB.Color[i])
                        {
                            int px = i % 480, py = i / 480;
                            Assert.Fail(string.Format(
                                "图元 {0} 第 {1} 帧像素不一致 @({2},{3})：pxb=0x{4:X8} sheet=0x{5:X8}",
                                name, f, px, py, frameA.Color[i], frameB.Color[i]));
                        }
                    }
                    compared++;
                }
            }
            Assert.True(compared >= 40, "对比帧数太少：" + compared);
        }

        [Fact]
        public void Sheet_Disabled_FallsBackToFrameBook()
        {
            PxSheetAtlas.ResetCache();
            PxSheetAtlas.Enabled = false;
            try
            {
                Assert.False(PxSheetAtlas.Ready(PxFireAtlas.ArcRot));
                Assert.True(PxFireAtlas.Ready(PxFireAtlas.ArcRot), "关掉 sheet 后应回退 .pxb");
            }
            finally
            {
                PxSheetAtlas.Enabled = true;
                PxSheetAtlas.ResetCache();
            }
        }
    }
}
#endif
