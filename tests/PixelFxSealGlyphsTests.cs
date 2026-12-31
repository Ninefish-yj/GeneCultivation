#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 小篆点阵自检（183d7c8f/9a3ed55d 那套的现役版）：
    /// 字表 83 字（火之九律九域 59 字 + 水之九律律名新采 16 字 + 雷之九律律名新采 8 字）可解、九域 12 字全可解、
    /// 水/雷律 18 条律名 36 字全部可解（归档字库已补入 汇/渗/倾/墟 与 电/蓄/雷/驰/霆/穿/殛/元，无缺字、不造字）、
    /// 两档点位非空、只写调用方色板色；law-seal 图元能按律写字并出墨（火九域 + 水九律全部）。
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
        public void Alphabet_Has83Glyphs_AndIndexRoundTrips()
        {
            Assert.Equal(83, PxSealGlyphs.Count);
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
            var unique = new HashSet<char>();
            foreach (string t in PxSealGlyphs.DomainTexts)
            {
                Assert.Equal(12, t.Length);
                foreach (char ch in t)
                {
                    Assert.True(PxSealGlyphs.IndexOf(ch) >= 0, "字表缺字: " + ch);
                    unique.Add(ch);
                }
            }
            Assert.Equal(59, unique.Count); // 火之九律九域 12 字文本 59 字，原字表一字未改
        }

        [Fact]
        public void WaterTexts_NineLaws_TwoChars_AllResolvable()
        {
            Assert.Equal(9, PxSealGlyphs.WaterTexts.Length);
            var resolved = new HashSet<char>();
            var missing = new List<char>();
            foreach (string t in PxSealGlyphs.WaterTexts)
            {
                Assert.Equal(2, t.Length);
                int[] idx = PxSealGlyphs.Indices(t);
                Assert.Equal(2, idx.Length);
                foreach (int i in idx) if (i < 0) missing.Add(t[0]);
                foreach (char ch in t)
                {
                    if (PxSealGlyphs.IndexOf(ch) >= 0) resolved.Add(ch);
                    else missing.Add(ch);
                }
            }
            Assert.True(missing.Count == 0, "水律律名不应再有缺字: " + new string(missing.ToArray()));
            // 18 字去重后 18 字：与火律 59 字重叠的「天 / 归」2 字 + 归档新采 16 字（都在火律 59 字之后）
            Assert.Equal(18, resolved.Count);
            Assert.Contains('天', resolved);
            Assert.Contains('归', resolved);
            var newChars = new HashSet<char>(resolved);
            newChars.Remove('天');
            newChars.Remove('归');
            Assert.Equal(16, newChars.Count);
            foreach (char ch in newChars) Assert.True(PxSealGlyphs.IndexOf(ch) >= 59, "新采字应在 59 字之后: " + ch);
            // 逐条律印三处文本（环带 / 浮字 / 余影）都可解
            foreach (string t in PxSealGlyphs.WaterTexts)
            {
                Assert.Equal(2, PxSealGlyphs.Indices(t).Length);
                Assert.True(PxSealGlyphs.IndexOf(t[0]) >= 0 && PxSealGlyphs.IndexOf(t[1]) >= 0, "律印缺字: " + t);
            }
        }

        [Fact]
        public void ThunderTexts_NineLaws_TwoChars_AllResolvable()
        {
            Assert.Equal(9, PxSealGlyphs.ThunderTexts.Length);
            var resolved = new HashSet<char>();
            var missing = new List<char>();
            foreach (string t in PxSealGlyphs.ThunderTexts)
            {
                Assert.Equal(2, t.Length);
                int[] idx = PxSealGlyphs.Indices(t);
                Assert.Equal(2, idx.Length);
                foreach (int i in idx) if (i < 0) missing.Add(t[0]);
                foreach (char ch in t)
                {
                    if (PxSealGlyphs.IndexOf(ch) >= 0) resolved.Add(ch);
                    else missing.Add(ch);
                }
            }
            Assert.True(missing.Count == 0, "雷律律名不应有缺字: " + new string(missing.ToArray()));
            // 逐条律印可解；归档新采 8 字位于火 59 + 水 16 之后。
            foreach (string t in PxSealGlyphs.ThunderTexts)
            {
                Assert.Equal(2, PxSealGlyphs.Indices(t).Length);
                Assert.True(PxSealGlyphs.IndexOf(t[0]) >= 0 && PxSealGlyphs.IndexOf(t[1]) >= 0, "律印缺字: " + t);
            }
            foreach (char ch in "电蓄雷驰霆穿殛元")
                Assert.True(PxSealGlyphs.IndexOf(ch) >= 75, "雷新采字应在 75 字之后: " + ch);
        }

        [Fact]
        public void Alphabet_Fire59Slice_MatchesDomainTextsOrder()
        {
            // 火律 59 字切片：按九域 12 字文本顺序去重得到，与 183d7c8f 原字表逐字一致
            var order = new List<char>();
            foreach (string t in PxSealGlyphs.DomainTexts)
                foreach (char ch in t)
                    if (!order.Contains(ch)) order.Add(ch);
            Assert.Equal(59, order.Count);
            for (int i = 0; i < 59; i++)
                Assert.Equal(order[i], PxSealGlyphs.CharAt(i));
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

        private static int SealInk(IPxEffect pFx, float pTime)
        {
            var meta = PxEffects.MetaOf("law-seal");
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            painter.Place(meta.Ox, meta.Oy);
            if (pTime > 0f) pFx.Update(pTime);
            pFx.DrawBack(painter);
            pFx.Draw(painter);
            int n = 0;
            for (int q = 0; q < frame.Color.Length; q++) if (frame.Color[q] != 0u) n++;
            return n;
        }

        /// <summary>画一帧并回出墨像素的包围盒（画布坐标）与墨点数。</summary>
        private static int SealInkBounds(IPxEffect pFx, float pTime, out int minX, out int maxX, out int minY, out int maxY)
        {
            var meta = PxEffects.MetaOf("law-seal");
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            painter.Place(meta.Ox, meta.Oy);
            if (pTime > 0f) pFx.Update(pTime);
            pFx.DrawBack(painter);
            pFx.Draw(painter);
            minX = meta.W; maxX = -1; minY = meta.H; maxY = -1;
            int n = 0;
            for (int y = 0; y < meta.H; y++)
                for (int x = 0; x < meta.W; x++)
                    if (frame.Color[y * meta.W + x] != 0u)
                    {
                        n++;
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
            return n;
        }

        [Fact]
        public void LawSeal_IsLightweightSingleStamp_NotDomainField()
        {
            // 用户 2026-12-27 打回：被动里不再有 18 字位大环带（会被误认成领域法阵）。
            Assert.NotNull(PxEffects.MetaOf(PxPassiveFxTable.SealFx));
            Assert.True(PxEffects.Create("law-seal") is IPxSealTextEffect);
            Assert.False(PxEffects.Create("law-seal") is IPxDomainFieldEffect, "律名落印不再是域场拟合层");
            PxEffectMeta meta = PxEffects.MetaOf("law-seal");
            Assert.Equal(1.5f, meta.Duration, 3);
            Assert.True(meta.W <= 60 && meta.H <= 40, "轻量落印画幅应远小于旧环带 176×120");
        }

        [Fact]
        public void LawSeal_Draws_TwoSmallGlyphs_AtFeet_BelowAnchor_AndFades()
        {
            // 未写文本 = 不出墨
            Assert.Equal(0, SealInk(PxEffects.Create("law-seal"), 0.50f));

            var fireFx = PxEffects.Create("law-seal");
            ((IPxSealTextEffect)fireFx).SetSeal("余温", false);
            int minX, maxX, minY, maxY;
            int ink = SealInkBounds(fireFx, 0.50f, out minX, out maxX, out minY, out maxY);
            Assert.True(ink > 20, "火律落印应出墨（2 字小档）: " + ink);
            PxEffectMeta meta = PxEffects.MetaOf("law-seal");
            // 字心落在锚点下方（脚前地面一行）：墨点全在锚点 y 之下，不压单位本体
            Assert.True(minY > meta.Oy, "落印应在锚点下方（脚前地面）: minY=" + minY + " oy=" + meta.Oy);
            // 2 字并排的小印：宽 ≤ 两字宽 + 间距 + 余量，绝不是一圈环带
            Assert.True(maxX - minX <= 36, "落印宽度应只有两字并排: " + (maxX - minX));
            Assert.True(maxY - minY <= 16, "落印高度应只有小档一字高: " + (maxY - minY));

            // 微上浮：0.90s 的墨点整体不高于 0.15s（画布 y 更小）
            int eMinX, eMaxX, eMinY, eMaxY, lMinX, lMaxX, lMinY, lMaxY;
            var early = PxEffects.Create("law-seal");
            ((IPxSealTextEffect)early).SetSeal("余温", false);
            SealInkBounds(early, 0.15f, out eMinX, out eMaxX, out eMinY, out eMaxY);
            var late = PxEffects.Create("law-seal");
            ((IPxSealTextEffect)late).SetSeal("余温", false);
            SealInkBounds(late, 0.90f, out lMinX, out lMaxX, out lMinY, out lMaxY);
            Assert.True(lMinY <= eMinY && lMaxY <= eMaxY, "落印应微上浮");

            // 渐淡收尽：到时长末帧不再出墨
            var ended = PxEffects.Create("law-seal");
            ((IPxSealTextEffect)ended).SetSeal("余温", false);
            Assert.Equal(0, SealInk(ended, PxLawSeal.Meta.Duration));
        }

        [Fact]
        public void LawSeal_NineFire_And_NineWater_AllDraw_SingleStamp()
        {
            // 火律 9 条（域称前 2 字）+ 水律 9 条（律名 2 字）落印全部出墨
            foreach (string dom in PxSealGlyphs.DomainTexts)
            {
                string text = dom.Substring(0, 2);
                var f = PxEffects.Create("law-seal");
                ((IPxSealTextEffect)f).SetSeal(text, false);
                Assert.True(SealInk(f, 0.50f) > 20, "火律落印出墨不足: " + text);
            }
            foreach (string w in PxSealGlyphs.WaterTexts)
            {
                var f = PxEffects.Create("law-seal");
                ((IPxSealTextEffect)f).SetSeal(w, true);
                Assert.True(SealInk(f, 0.50f) > 20, "水律落印出墨不足: " + w);
            }
        }

        [Fact]
        public void LawSeal_Unknown_Glyph_Skips_Without_Fake()
        {
            // 字表之外的字（如「龘」）记 -1 跳过：不抛异常、不造字
            var fx = PxEffects.Create("law-seal");
            ((IPxSealTextEffect)fx).SetSeal("龘龘", true);
            Assert.Equal(0, SealInk(fx, 0.50f));
        }
    }
}
#endif