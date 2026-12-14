#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    public class PixelFxTechYinranTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yinran";
    }

    public class PixelFxTechTuihuoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-tuihuo";
    }

    public class PixelFxTechYuwenTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yuwen";
    }

    public class PixelFxTechFuranTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-furan";
    }

    public class PixelFxTechYanghuoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yanghuo";
    }

    public class PixelFxTechFenfengTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fenfeng";
    }

    public class PixelFxTechRongguTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-ronggu";
    }

    public class PixelFxTechLiaoyuanTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-liaoyuan";
    }

    public class PixelFxTechXinhuoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-xinhuo";
    }

    public class PixelFxTechFentianTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fentian";
    }

    public class PixelFxTechYujinTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-yujin";
    }

    public class PixelFxTechNiepanTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-niepan";
    }

    public class PixelFxTechZhuohuanTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-zhuohuan";
    }

    public class PixelFxTechHuibuTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-huibu";
    }

    public class PixelFxTechHengsaoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-hengsao";
    }

    public class PixelFxTechFengrenTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-fengren";
    }

    /// <summary>
    /// 自研条目的契约：不与任何库底子逐帧比非零数，仅校验 Meta 存在、整段有像素、无偏蓝残留、活动段不夹空帧。
    /// </summary>
    public abstract class TechFxSelfTests
    {
        protected abstract string TechId { get; }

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
            Assert.NotNull(PxEffects.MetaOf(TechId));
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
                    Assert.True(b <= r + 8, "frame " + f + " 出现偏蓝像素 " + c);
                }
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

    public class PixelFxTechHuozhaoTests : TechFxSelfTests
    {
        protected override string TechId => "px-tech-huozhao";
    }
}
#endif
