#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 九域小篆点阵的自检：字表完整（59 字、九域各 12 字全命中）、真字形解码非空（不是空壳表）、
    /// 绘制只写颜色不走加色（颜色由调用方色板定）、越界/零透明度直接跳过。
    /// </summary>
    public class PixelFxSealGlyphsTests
    {
        private static int InkCount(int pGlyph, bool pBig)
        {
            var frame = new PxFrame(32, 32);
            var painter = new PxPainter(frame);
            painter.Place(16f, 16f);
            PxSealGlyphs.Draw(painter, pGlyph, pBig, 0f, 0f, PxColor.Rgb(255, 200, 120), 1f);
            int n = 0;
            for (int q = 0; q < frame.Color.Length; q++) if (frame.Color[q] != 0u) n++;
            return n;
        }

        [Fact]
        public void Alphabet_Has59Glyphs_AndIndexRoundTrips()
        {
            Assert.Equal(59, PxSealGlyphs.Count);
            for (int i = 0; i < PxSealGlyphs.Count; i++)
            {
                char ch = PxSealGlyphs.CharAt(i);
                Assert.NotEqual('\0', ch);
                Assert.Equal(i, PxSealGlyphs.IndexOf(ch));
                Assert.Equal(ch, PxSealGlyphs.CharAt(PxSealGlyphs.IndexOf(ch)));
            }
            Assert.Equal('\0', PxSealGlyphs.CharAt(-1));
            Assert.Equal('\0', PxSealGlyphs.CharAt(PxSealGlyphs.Count));
            Assert.Equal(-1, PxSealGlyphs.IndexOf('龘'));
        }

        [Fact]
        public void DomainTexts_NineDomains_TwelveChars_AllResolvable()
        {
            Assert.Equal(9, PxSealGlyphs.DomainTexts.Length);
            var unique = new System.Collections.Generic.HashSet<char>();
            foreach (string t in PxSealGlyphs.DomainTexts)
            {
                Assert.Equal(12, t.Length);
                foreach (char ch in t)
                {
                    Assert.True(PxSealGlyphs.IndexOf(ch) >= 0, "字表缺字: " + ch);
                    unique.Add(ch);
                }
            }
            Assert.Equal(PxSealGlyphs.Count, unique.Count);
        }

        [Fact]
        public void Indices_UnknownCharMapsToMinusOne()
        {
            int[] idx = PxSealGlyphs.Indices("余龘温");
            Assert.Equal(3, idx.Length);
            Assert.True(idx[0] >= 0);
            Assert.Equal(-1, idx[1]);
            Assert.True(idx[2] >= 0);
            Assert.Empty(PxSealGlyphs.Indices(null));
            Assert.Empty(PxSealGlyphs.Indices(""));
        }

        [Fact]
        public void EveryGlyph_DrawsInk_SmallAndBig()
        {
            for (int i = 0; i < PxSealGlyphs.Count; i++)
            {
                int small = InkCount(i, false);
                int big = InkCount(i, true);
                Assert.True(small >= 6, "小档点阵几乎为空: " + PxSealGlyphs.CharAt(i) + " " + small);
                Assert.True(big >= 8, "大档点阵几乎为空: " + PxSealGlyphs.CharAt(i) + " " + big);
                Assert.True(big <= PxSealGlyphs.BigW * PxSealGlyphs.BigH);
                Assert.True(small <= PxSealGlyphs.SmallW * PxSealGlyphs.SmallH);
            }
        }

        [Fact]
        public void Draw_WritesColorOnly_NoLightBuffer()
        {
            var frame = new PxFrame(32, 32);
            var painter = new PxPainter(frame);
            painter.Place(16f, 16f);
            PxSealGlyphs.Draw(painter, 0, true, 0f, 0f, PxColor.Rgb(255, 200, 120), 1f);
            for (int q = 0; q < frame.Light.Length; q++) Assert.Equal(0u, frame.Light[q]);
            int lit = 0;
            for (int q = 0; q < frame.Color.Length; q++)
                if (frame.Color[q] != 0u)
                {
                    lit++;
                    Assert.Equal(PxColor.Rgb(255, 200, 120), frame.Color[q]);
                }
            Assert.True(lit > 0);
        }

        [Fact]
        public void Draw_OutOfRangeOrZeroAlpha_IsNoop()
        {
            var frame = new PxFrame(32, 32);
            var painter = new PxPainter(frame);
            painter.Place(16f, 16f);
            PxSealGlyphs.Draw(painter, -1, false, 0f, 0f, PxColor.White, 1f);
            PxSealGlyphs.Draw(painter, PxSealGlyphs.Count, false, 0f, 0f, PxColor.White, 1f);
            PxSealGlyphs.Draw(painter, 0, false, 0f, 0f, PxColor.White, 0f);
            PxSealGlyphs.Draw(null, 0, false, 0f, 0f, PxColor.White, 1f);
            int n = 0;
            for (int q = 0; q < frame.Color.Length; q++) if (frame.Color[q] != 0u) n++;
            Assert.Equal(0, n);
        }
    }
}
#endif