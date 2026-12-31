#if UNIT_TESTS
using System;
using System.Linq;
using Code.Combat.Fx.PixelFx;
using Code.Combat.Moves;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 受击闪光（PxHitFlash，D 版口径）目录契约、默认参数与相位压缩的纯逻辑校验；
    /// 以及受击闪光节流器的窗口行为。不引入 Unity 依赖。
    /// </summary>
    public class PixelFxHitFlashTests
    {
        [Fact]
        public void Meta_HitFlash_IsRegistered_WithVariantD_Duration()
        {
            var m = PxEffects.MetaOf("hit-flash");
            Assert.NotNull(m);
            Assert.Equal(80, m.W);
            Assert.Equal(64, m.H);
            Assert.Equal(40, m.Ox);
            Assert.Equal(54, m.Oy);
            Assert.Equal(30, m.Fps);
            Assert.Equal("ground", m.Bg);
            // D 版时长 0.36s（容差 1ms）。
            Assert.Equal(PxHitFlash.DefaultDuration, m.Duration, 3);
            Assert.True(m.Duration <= 0.36f + 1e-3f);
        }

        [Fact]
        public void Defaults_AreVariantD_Parameters()
        {
            Assert.Equal(7, PxHitFlash.DefaultLines);
            Assert.Equal(30.0f, PxHitFlash.DefaultGlow, 3);
            Assert.Equal(0.36f, PxHitFlash.DefaultDuration, 3);
            Assert.Equal(1.55f, PxHitFlash.DefaultBoost, 3);
            Assert.Equal(0.50f, PxHitFlash.PhaseReferenceDuration, 3);

            // 无参构造（反射工厂补齐可选参数）必须可造，且目录工厂产出同一类型。
            var direct = new PxHitFlash();
            Assert.NotNull(direct);
            var viaFactory = PxEffects.Create("hit-flash");
            Assert.IsType<PxHitFlash>(viaFactory);
        }

        [Fact]
        public void Phase_Completes_Within_036s_Life_And_DrawsPixels()
        {
            var meta = PxEffects.MetaOf("hit-flash");
            var fx = PxEffects.Create("hit-flash");
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            float dt = 1f / meta.Fps;
            bool drew = false;
            // 跑完名义寿命 0.36s（含收尾余量），全程不得抛异常、相位不被截断。
            int frames = (int)Math.Ceiling(meta.Duration * meta.Fps) + 2;
            for (int i = 0; i < frames; i++)
            {
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                frame.Clear();
                painter.Reset().Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);
                if (frame.Color.Any(c => c != 0u)) drew = true;
            }
            Assert.True(drew);
        }

        [Fact]
        public void Throttle_AllowsOncePerWindow_BlocksRepeat_UntilExpired()
        {
            var throttle = new HitFlashThrottle(0.08f);
            var key = new object();

            Assert.True(throttle.TryAllow(key, 0f));
            // 窗口内重复命中：被节流。
            Assert.False(throttle.TryAllow(key, 0.05f));
            Assert.False(throttle.TryAllow(key, 0.079f));
            // 窗口过期后：再次放行。
            Assert.True(throttle.TryAllow(key, 0.09f));
        }

        [Fact]
        public void Throttle_KeysAreIndependent_AndForgetClearsRecord()
        {
            var throttle = new HitFlashThrottle(0.08f);
            var a = new object();
            var b = new object();

            Assert.True(throttle.TryAllow(a, 0f));
            // 不同受害者互不影响。
            Assert.True(throttle.TryAllow(b, 0f));
            Assert.False(throttle.TryAllow(a, 0.04f));

            throttle.Forget(a);
            Assert.True(throttle.TryAllow(a, 0.04f));

            throttle.Clear();
            Assert.True(throttle.TryAllow(b, 0.04f));
        }

        [Fact]
        public void Throttle_NullKey_IsNotThrottled()
        {
            var throttle = new HitFlashThrottle(0.08f);
            Assert.True(throttle.TryAllow(null, 0f));
            Assert.True(throttle.TryAllow(null, 0.01f));
        }
    }
}
#endif
