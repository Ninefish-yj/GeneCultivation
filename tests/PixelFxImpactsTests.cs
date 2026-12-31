#if UNIT_TESTS
using System;
using System.Linq;
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>打击类移植的口径测试：契约尺寸、共用法则的确定性、以及五个特效都能跑完整段且确有像素。</summary>
    public class PixelFxImpactsTests
    {
        private static int NonZero(PxFrame f)
        {
            int n = 0;
            for (int i = 0; i < f.Color.Length; i++) if (f.Color[i] != 0u) n++;
            return n;
        }

        private static PxFrame Run(IPxEffect fx, string id, int frames)
        {
            var meta = PxEffects.MetaOf(id);
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            float dt = 1f / meta.Fps;
            for (int i = 0; i < frames; i++)
            {
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                frame.Clear();
                painter.Reset().Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);
            }
            return frame;
        }


        /// <summary>逐帧扫一遍：任意一帧有非零像素即算画出（用于中段豁免条目的兜底校验）。</summary>
        private static bool DrawsAtSomeFrame(string id, int frames)
        {
            var meta = PxEffects.MetaOf(id);
            var fx = PxEffects.Create(id);
            // law-seal 这类 IPxSealTextEffect 必须由调用方 SetSeal 给定律名文本才出墨；无文本时整段空是契约行为，
            // 这里喂一份火律域称前 2 字样本只为满足「非空特效」统一硬标准（出墨专门断言见 PixelFxSealGlyphsTests）。
            var sealFx = fx as IPxSealTextEffect;
            if (sealFx != null) sealFx.SetSeal("余温", false);
            var frame = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(frame);
            float dt = 1f / meta.Fps;
            for (int i = 0; i < frames; i++)
            {
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6f));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                frame.Clear();
                painter.Reset().Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);
                if (NonZero(frame) > 0) return true;
            }
            return false;
        }

        [Theory]
        [InlineData("hit-spark", 136, 80, 44, 64, 0.5f)]
        [InlineData("impact-frame", 320, 180, 160, 90, 0.3f)]
        [InlineData("blunt-hit", 128, 88, 64, 72, 0.9f)]
        [InlineData("ground-slam", 288, 208, 144, 164, 3.2f)]
        [InlineData("heavy-landing", 176, 80, 88, 60, 1.6f)]
        [InlineData("bullet-impact", 152, 100, 116, 84, 1.4f)]
        [InlineData("crit-hit", 216, 136, 84, 106, 0.9f)]
        [InlineData("parry", 200, 112, 100, 96, 1f)]
        [InlineData("ricochet", 232, 84, 64, 60, 1.1f)]
        [InlineData("shield-block", 148, 104, 40, 88, 1.1f)]
        public void Meta_MatchesUpstream(string id, int w, int h, int ox, int oy, float duration)
        {
            var m = PxEffects.MetaOf(id);
            Assert.NotNull(m);
            Assert.Equal(w, m.W);
            Assert.Equal(h, m.H);
            Assert.Equal(ox, m.Ox);
            Assert.Equal(oy, m.Oy);
            Assert.Equal(duration, m.Duration, 4);
            Assert.Equal(30, m.Fps);
        }

        [Fact]
        public void Catalog_CreatesEveryRegisteredEffect()
        {
            // 上游移植集钉死 244 条（与上游 id 集合逐条对齐）；`px-tech-` 前缀是模组原生技巧专属特效，
            // `fire-dragon` 是模组原生火龙样板特效，均不进上游集合，只参与唯一性与可创建校验。不写死整张名单。
            var ids = PxEffects.All.Select(m => m.Id).OrderBy(x => x).ToArray();
            // 模组原生样板（fire-dragon / fire-slash …）、`px-tech-` 技巧特效与九律被动三拍专属图元（v2：25 个程序化图元 + law-seal 小篆层）
            // 都不属于上游集合，只参与唯一性与可创建校验；原生样板在这里登记，新增样板只需加一个 id。
            var native = new[]
            {
                "fire-dragon", "fire-slash",
                // —— 九律被动三拍专属程序化图元（Code/Combat/Fx/PixelFx/Px*.cs，模组原生、非上游移植）——
                "ember-motes", "ember-flick", "ember-return", "dust-gust", "dust-ring", "fire-burst",
                "magma-drop", "magma-crack", "fracture-red", "fire-seed", "heart-core", "inner-burn",
                "ash-shell", "ember-gather", "flame-curl", "phoenix-wings",
                "mist-motes", "drop-fall", "flow-line", "acid-seep", "water-spike",
                "mud-tide", "water-press", "wave-fall", "water-curl", "law-seal",
                "gust-arc", "scorch-crack", "stick-thread",
                "fire-core", "fire-shield"
            };
            var upstream = ids.Where(x => !x.StartsWith("px-tech-") && Array.IndexOf(native, x) < 0).ToArray();
            Assert.Equal(244, upstream.Length);
            Assert.Equal(ids.Length, ids.Distinct().Count());
            Assert.Equal(ids.Length, ids.Count(x => !string.IsNullOrEmpty(x)));
            foreach (var m in PxEffects.All)
            {
                var fx = PxEffects.Create(m.Id);
                Assert.Equal(m.Id, PxEffects.MetaOf(m.Id).Id);
                Assert.NotNull(fx);
            }
        }

        [Fact]
        public void Cracks_AreDeterministic_AndGrowOutwards()
        {
            var a = PxImpactsLib.MakeCracks(new PxMath.Rng(5), 10, 22f, 58f, 0.55f, 22f, 0.7f, 2f, 9f);
            var b = PxImpactsLib.MakeCracks(new PxMath.Rng(5), 10, 22f, 58f, 0.55f, 22f, 0.7f, 2f, 9f);
            Assert.Equal(10, a.Count);
            for (int i = 0; i < a.Count; i++)
            {
                Assert.Equal(a[i].Pts.Count, b[i].Pts.Count);
                Assert.Equal(a[i].Pts[0].X, b[i].Pts[0].X);
                Assert.Equal(a[i].Pts[a[i].Pts.Count - 1].Y, b[i].Pts[b[i].Pts.Count - 1].Y);
                for (int j = 1; j < a[i].Pts.Count; j++) Assert.True(a[i].Pts[j].D > a[i].Pts[j - 1].D);
                Assert.True(a[i].Len <= 58f + 0.01f);
            }
        }

        [Fact]
        public void Spikes_GrowTowardsAim()
        {
            var list = PxImpactsLib.Spikes(new PxMath.Rng(4), 5, 0f, fwd: 1.8f, back: 0.6f, jag: 1f);
            Assert.Equal(5, list.Count);
            var toward = list.Where(s => Math.Cos(s.A) > 0.7f).Max(s => s.Len);
            var away = list.Where(s => Math.Cos(s.A) < -0.7f).Max(s => s.Len);
            Assert.True(toward > away);
        }

        [Fact]
        public void DustRing_OnlyDrawsTheChosenHalf()
        {
            var far = new PxFrame(80, 40);
            PxImpactsLib.DustRing(new PxPainter(far), 40f, 20f, 16f, 3f, 1f, PxColor.White, 1f, 0f, 0f, 0.35f,
                float.PositiveInfinity, -1);
            var near = new PxFrame(80, 40);
            PxImpactsLib.DustRing(new PxPainter(near), 40f, 20f, 16f, 3f, 1f, PxColor.White, 1f, 0f, 0f, 0.35f,
                float.PositiveInfinity, 1);
            Assert.True(NonZero(far) > 0);
            Assert.True(NonZero(near) > 0);
            for (int y = 20; y < 40; y++)
                for (int x = 0; x < 80; x++)
                    Assert.Equal(0u, far.Color[y * 80 + x]);
        }

        /// <summary>
        /// 每一条特效都必须至少有一帧画出非零像素——这是「不是空特效」的唯一硬标准。
        /// 中段是否为空不作为失败条件：上游有 actor:2 的位移类招式，本体演完后半段交给角色动画，
        /// 这类条目在中段本就该是空的（见 <see cref="DashStrike_PayloadEndsBeforeMid_Documented"/>）。
        /// </summary>
        [Fact]
        public void EveryEffect_DrawsAtSomeFrame()
        {
            var empty = new System.Collections.Generic.List<string>();
            foreach (var m in PxEffects.All)
            {
                int frames = (int)Math.Round(m.Duration * m.Fps);
                if (!DrawsAtSomeFrame(m.Id, frames)) empty.Add(m.Id);
            }
            Assert.True(empty.Count == 0, "整段无像素：" + string.Join(", ", empty));
        }

        /// <summary>
        /// 特征化测试：dash-strike 本体的 create 链在 1.12s 结束，2.3s 时长剩余部分由 actor 位移承担，
        /// 所以无 actor 渲染时中段为空是正确行为，不是缺陷。上游依据：ref-mods/pixelfx/src/fx/moves/dash-strike.js
        /// meta.actor = 2；create = sword-slash(t=0.16, 0.75s) + crit-hit(t=0.22, 0.90s)。
        /// 若将来移植改动让中段有像素，这条会红，提醒同步更新证据。
        /// </summary>
        [Fact]
        public void DashStrike_PayloadEndsBeforeMid_Documented()
        {
            var meta = PxEffects.MetaOf("dash-strike");
            Assert.Equal(2.3f, meta.Duration, 3);
            int frames = (int)Math.Round(meta.Duration * meta.Fps);
            Assert.True(DrawsAtSomeFrame("dash-strike", frames), "整段无像素");
            var mid = Run(PxEffects.Create("dash-strike"), "dash-strike", frames / 2);
            Assert.Equal(0, NonZero(mid));
        }

        [Fact]
        public void SameSeed_SamePixels()
        {
            var a = Run(PxEffects.Create("heavy-landing"), "heavy-landing", 30);
            var b = Run(PxEffects.Create("heavy-landing"), "heavy-landing", 30);
            Assert.Equal(a.Color, b.Color);
            Assert.Equal(a.Light, b.Light);
        }
    }
}
#endif
