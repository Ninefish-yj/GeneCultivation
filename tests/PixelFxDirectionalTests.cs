using System;
using Code.Combat.Fx.PixelFx;
using Code.Combat.Moves;
using Xunit;

namespace GeneCultivation.Tests
{
    public class PixelFxDirectionalTests
    {
        [Fact]
        public void DirectionTable_Longkou_IsRegisteredWithHitTimeAndRange()
        {
            const string id = PxTechniqueDirection.YanlongLongkou;
            Assert.Equal("tq_yanlongjiang_longkou", id);
            Assert.True(PxTechniqueDirection.IsAimed(id));
            Assert.Contains(id, PxTechniqueDirection.AimedIds);
            Assert.Equal(PxTechYanlongjiangLongkou.HitTime, PxTechniqueDirection.HitDelayOf(id), 3);
            Assert.Equal(PxTechYanlongjiangLongkou.MaxAimPx, PxTechniqueDirection.MaxRangePxOf(id), 3);
            Assert.True(PxTechniqueDirection.HitDelayOf(id) > 0f);
            Assert.True(PxTechniqueDirection.MaxRangePxOf(id) >= PxTechYanlongjiangLongkou.DefaultAimPx);
        }

        [Fact]
        public void DirectionTable_UnknownOrNull_ReturnsZero()
        {
            Assert.False(PxTechniqueDirection.IsAimed(null));
            Assert.False(PxTechniqueDirection.IsAimed(""));
            Assert.False(PxTechniqueDirection.IsAimed("tq_not_a_real_skill"));
            Assert.Equal(0f, PxTechniqueDirection.HitDelayOf("tq_not_a_real_skill"));
            Assert.Equal(0f, PxTechniqueDirection.MaxRangePxOf("tq_not_a_real_skill"));
        }

        [Fact]
        public void Longkou_Meta_MatchesTimelineContract()
        {
            var meta = PxTechYanlongjiangLongkou.Meta;
            Assert.Equal("px-tech-yanlongjiang_longkou", meta.Id);
            Assert.Equal(320, meta.W);
            Assert.Equal(180, meta.H);
            Assert.Equal(30, meta.Fps);
            Assert.InRange(meta.Duration, 1.5f, 2.3f);
            Assert.True(PxTechYanlongjiangLongkou.HitTime > 0.4f && PxTechYanlongjiangLongkou.HitTime < meta.Duration);
            IPxEffect fx = PxEffects.Create(meta.Id);
            Assert.IsAssignableFrom<IPxAimEffect>(fx);
        }

        [Fact]
        public void AimedEffect_SetAim_DoesNotThrowAndKeepsDrawing()
        {
            IPxEffect fx = PxEffects.Create(PxTechYanlongjiangLongkou.Meta.Id);
            var aim = (IPxAimEffect)fx;
            var frame = new PxFrame(PxTechYanlongjiangLongkou.Meta.W, PxTechYanlongjiangLongkou.Meta.H);
            var painter = new PxPainter(frame);
            float[] aims = { 96f, 128f, 208f };
            bool[] hasTarget = { false, true, true };
            for (int m = 0; m < aims.Length; m++)
            {
                fx = PxEffects.Create(PxTechYanlongjiangLongkou.Meta.Id);
                aim = (IPxAimEffect)fx;
                aim.SetAim(aims[m], 0f, hasTarget[m]);
                for (int i = 0; i < 60; i++)
                {
                    fx.Update(1f / 60f);
                    frame.Clear(); painter.Reset();
                    painter.Place(PxTechYanlongjiangLongkou.Meta.Ox, PxTechYanlongjiangLongkou.Meta.Oy);
                    fx.DrawBack(painter);
                    fx.Draw(painter);
                }
            }
            Assert.NotNull(fx);
        }

        [Fact]
        public void DirectionTable_LimbSamples_AreBespokeAimed()
        {
            Assert.True(PxTechniqueDirection.IsAimed("tq_chuyan_kuaishi"));
            Assert.True(PxTechniqueDirection.IsAimed("tq_tanbao_cai"));
            Assert.Equal(PxTechChuyanKuaishi.HitTime, PxTechniqueDirection.HitDelayOf("tq_chuyan_kuaishi"), 3);
            Assert.Equal(0.42f, PxTechniqueDirection.HitDelayOf("tq_tanbao_cai"), 3);
            Assert.Null(PxTechniqueDirection.FxOf("tq_chuyan_kuaishi"));
            Assert.Null(PxTechniqueDirection.FxOf("tq_tanbao_cai"));
            Assert.IsAssignableFrom<IPxAimEffect>(PxEffects.Create("px-tech-chuyan_kuaishi"));
            Assert.IsAssignableFrom<IPxAimEffect>(PxEffects.Create("px-tech-tanbao_cai"));
        }

        [Fact]
        public void AutoBolt_GenericProjectiles_RouteToAimedBoltEffect()
        {
            Assert.True(PxTechniqueDirection.AutoBoltCount >= 20);
            string fx = PxTechniqueDirection.FxOf("tq_dengxin_dianzhang");
            Assert.Equal("px-tech-aimed_bolt", fx);
            Assert.True(PxTechniqueDirection.IsAimed("tq_dengxin_dianzhang"));
            Assert.Equal(PxTechAimedBolt.HitTime, PxTechniqueDirection.HitDelayOf("tq_dengxin_dianzhang"), 3);
            Assert.Equal(PxTechAimedBolt.MaxAimPx, PxTechniqueDirection.MaxRangePxOf("tq_dengxin_dianzhang"), 3);
            Assert.IsAssignableFrom<IPxAimEffect>(PxEffects.Create("px-tech-aimed_bolt"));
        }

        [Fact]
        public void PostureExtra_Longkou_DoesNotPolluteBaseFortySeven()
        {
            Assert.Equal(47, PostureTracks.Count);
            Assert.True(PostureTracks.ExtraCount >= 3);
            PostureTrack limb;
            Assert.True(PostureTracks.TryGetExtra(PxTechniqueDirection.ChuyanKuaishi, out limb));
            Assert.Equal(1.15f, limb.Duration, 2);
            Assert.True(PostureTracks.TryGetExtra(PxTechniqueDirection.TanbaoCai, out limb));
            Assert.Equal(1.25f, limb.Duration, 2);
            Assert.Equal(7, PostureTracks.AutoCount);
            PostureTrack track;
            Assert.True(PostureTracks.TryGetExtra(PxTechniqueDirection.YanlongLongkou, out track));
            Assert.Equal(1.95f, track.Duration, 2);
            Assert.False(PostureTracks.TryGetExtra("tq_not_a_real_skill", out track));
        }
    }
}
