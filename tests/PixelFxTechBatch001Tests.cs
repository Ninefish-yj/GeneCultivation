#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 001 引火剩余四条技巧自检：契约与各自底子逐字一致（只换主色板/烟灰板），不留偏蓝残留；
    /// 同种子下像素分布与底子一致（形状复刻），整段非空。
    /// </summary>
    public abstract class TechFxParityTests
    {
        protected abstract string TechId { get; }
        protected abstract string BaseId { get; }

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
        public void Meta_MatchesBaseVerbatim()
        {
            PxEffectMeta m = PxEffects.MetaOf(TechId);
            PxEffectMeta s = PxEffects.MetaOf(BaseId);
            Assert.NotNull(m);
            Assert.Equal(s.W, m.W);
            Assert.Equal(s.H, m.H);
            Assert.Equal(s.Ox, m.Ox);
            Assert.Equal(s.Oy, m.Oy);
            Assert.Equal(s.Duration, m.Duration, 3);
            Assert.Equal(s.Fps, m.Fps);
            Assert.Equal((int)System.Math.Round(m.Duration * m.Fps),
                (int)System.Math.Round(s.Duration * s.Fps));
        }

        [Fact]
        public void No_BlueResidue_AnyFrame()
        {
            PxEffectMeta m = PxEffects.MetaOf(TechId);
            int frames = (int)System.Math.Round(m.Duration * m.Fps);
            for (int f = 0; f < frames; f++)
            {
                PxFrame buf = Step(TechId, f);
                foreach (uint c in buf.Color)
                {
                    if (c == 0u) continue;
                    int r = (int)(c & 255u), g = (int)((c >> 8) & 255u), b = (int)((c >> 16) & 255u);
                    // 火色系 R≥G≥B；蓝 dominant（B 明显高于 R）即残留冷色。
                    Assert.True(b <= r + 8, "frame " + f + " 出现偏蓝像素 " + c);
                }
            }
        }

        [Fact]
        public void Shape_Parity_WithBase_SameSeed()
        {
            PxEffectMeta m = PxEffects.MetaOf(TechId);
            int frames = (int)System.Math.Round(m.Duration * m.Fps);
            for (int f = 0; f < frames; f++)
            {
                int ours = NonZero(Step(TechId, f));
                int refer = NonZero(Step(BaseId, f));
                Assert.Equal(refer, ours);
            }
        }

        [Fact]
        public void Draws_AtSomeFrame()
        {
            PxEffectMeta m = PxEffects.MetaOf(TechId);
            int frames = (int)System.Math.Round(m.Duration * m.Fps);
            bool any = false;
            for (int f = 0; f < frames; f++)
            {
                if (NonZero(Step(TechId, f)) > 0) { any = true; break; }
            }
            Assert.True(any, "整段无像素");
        }
    }

    public class PixelFxTechYinranTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-yinran";
        protected override string BaseId => "fire-ring";
    }

    public class PixelFxTechTuihuoTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-tuihuo";
        protected override string BaseId => "poof";
    }

    public class PixelFxTechYuwenTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-yuwen";
        protected override string BaseId => "divine-shield";
    }

    public class PixelFxTechFuranTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-furan";
        protected override string BaseId => "hex-sigil";
    }

    public class PixelFxTechYanghuoTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-yanghuo";
        protected override string BaseId => "fire-ring";
    }

    public class PixelFxTechFenfengTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-fenfeng";
        protected override string BaseId => "wave-crash";
    }

    public class PixelFxTechRongguTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-ronggu";
        protected override string BaseId => "thrust";
    }

    public class PixelFxTechLiaoyuanTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-liaoyuan";
        protected override string BaseId => "poison-cloud";
    }

    public class PixelFxTechXinhuoTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-xinhuo";
        protected override string BaseId => "energy-core";
    }

    public class PixelFxTechFentianTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-fentian";
        protected override string BaseId => "meteor";
    }

    public class PixelFxTechYujinTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-yujin";
        protected override string BaseId => "force-field";
    }

    public class PixelFxTechNiepanTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-niepan";
        protected override string BaseId => "resurrection";
    }

    public class PixelFxTechZhuohuanTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-zhuohuan";
        protected override string BaseId => "energy-disc";
    }

    public class PixelFxTechHuibuTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-huibu";
        protected override string BaseId => "blink-out";
    }

    public class PixelFxTechHengsaoTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-hengsao";
        protected override string BaseId => "heavy-cleave";
    }

    public class PixelFxTechFengrenTests : TechFxParityTests
    {
        protected override string TechId => "px-tech-fengren";
        protected override string BaseId => "whip-crack";
    }

    /// <summary>
    /// 焚天火沼为自研贴地火沼造型（不搬间歇泉水柱/雨珠/蒸汽），不与 geyser 逐帧比非零数；
    /// 仅校验 Meta 存在、整段有像素、无偏蓝残留。
    /// </summary>
    public class PixelFxTechHuozhaoTests
    {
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
        public void Meta_Exists()
        {
            Assert.NotNull(PxEffects.MetaOf("px-tech-huozhao"));
        }

        [Fact]
        public void No_BlueResidue_AnyFrame()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-huozhao");
            int frames = (int)System.Math.Round(m.Duration * m.Fps);
            for (int f = 0; f < frames; f++)
            {
                PxFrame buf = Step("px-tech-huozhao", f);
                foreach (uint c in buf.Color)
                {
                    if (c == 0u) continue;
                    int r = (int)(c & 255u), g = (int)((c >> 8) & 255u), b = (int)((c >> 16) & 255u);
                    Assert.True(b <= r + 8, "frame " + f + " 出现偏蓝像素 " + c);
                }
            }
        }

        [Fact]
        public void Draws_AtSomeFrame()
        {
            PxEffectMeta m = PxEffects.MetaOf("px-tech-huozhao");
            int frames = (int)System.Math.Round(m.Duration * m.Fps);
            bool any = false;
            for (int f = 0; f < frames; f++)
            {
                if (NonZero(Step("px-tech-huozhao", f)) > 0) { any = true; break; }
            }
            Assert.True(any, "整段无像素");
        }
    }
}
#endif
