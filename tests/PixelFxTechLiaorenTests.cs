#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 燎刃·火斩（px-tech-liaoren）自检：一整刀自绘，不复刻上游剑斩——只守自绘契约
    /// （Meta 存在、全程无偏蓝、整段有像素）。
    /// </summary>
    public class PixelFxTechLiaorenTests
    {
        private static readonly HashSet<uint> ForbiddenBlue = new HashSet<uint>
        {
            PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
            PxColor.Hex("#62c8f4"), PxColor.Hex("#b8c9e8"), PxColor.Hex("#e8f1ff")
        };

        private static PxFrame Step(string id, int frame)
        {
            PxEffectMeta meta = PxEffects.MetaOf(id);
            var fx = PxEffects.Create(id);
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

        private static int NonZero(PxFrame f)
        {
            int n = 0;
            foreach (uint c in f.Color) if (c != 0u) n++;
            return n;
        }

        [Fact]
        public void Meta_Exists_AndHasCanvas()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            Assert.NotNull(m);
            Assert.True(m.W > 0 && m.H > 0);
            Assert.True(m.Duration > 0f && m.Fps > 0);
        }

        [Fact]
        public void No_BlueResidue_AnyFrame()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            int frames = (int)System.Math.Round(m.Duration * m.Fps);
            for (int f = 0; f < frames; f++)
            {
                PxFrame buf = Step(m.Id, f);
                foreach (uint c in buf.Color)
                {
                    if (c == 0u) continue;
                    Assert.False(ForbiddenBlue.Contains(c), "frame " + f + " 残留冷蓝 " + c);
                    int r = (int)(c & 255u), g = (int)((c >> 8) & 255u), b = (int)((c >> 16) & 255u);
                    // 火色系 R≥G≥B；蓝 dominant（B 明显高于 R）即残留冷色。
                    Assert.True(b <= r + 8, "frame " + f + " 出现偏蓝像素 " + c);
                }
            }
        }

        [Fact]
        public void Draws_AtSomeFrame()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-liaoren");
            int frames = (int)System.Math.Round(m.Duration * m.Fps);
            bool any = false;
            for (int f = 0; f < frames; f++)
            {
                if (NonZero(Step(m.Id, f)) > 0) { any = true; break; }
            }
            Assert.True(any, "整段无像素");
        }
    }
}
#endif
