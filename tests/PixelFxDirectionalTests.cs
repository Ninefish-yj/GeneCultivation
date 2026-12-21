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
            Assert.Equal(480, meta.W);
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
        public void PostureExtra_Longkou_DoesNotPolluteBaseFortySeven()
        {
            Assert.Equal(47, PostureTracks.Count);
            Assert.True(PostureTracks.ExtraCount >= 1);
            PostureTrack track;
            Assert.True(PostureTracks.TryGetExtra(PxTechniqueDirection.YanlongLongkou, out track));
            Assert.Equal(1.95f, track.Duration, 2);
            Assert.False(PostureTracks.TryGetExtra("tq_not_a_real_skill", out track));
        }
    }
}
