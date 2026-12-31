#if UNIT_TESTS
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
            Assert.Equal(270, meta.H);
            Assert.Equal(30, meta.Fps);                       // roster 定义 30fps
            Assert.InRange(meta.Duration, 3.15f, 3.25f);       // roster 定义 3.2s / 96 帧
            Assert.Equal(2.5f, PxTechYanlongjiangLongkou.HitTime, 3);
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
            Assert.Equal(PxTechTanbaoCai.HitTime, PxTechniqueDirection.HitDelayOf("tq_tanbao_cai"), 3);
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
            Assert.Equal(1.5f, limb.Duration, 2);              // roster 定义 1.5s
            Assert.True(PostureTracks.TryGetExtra(PxTechniqueDirection.TanbaoCai, out limb));
            Assert.Equal(1.6f, limb.Duration, 2);              // roster 定义 1.6s
            Assert.Equal(7, PostureTracks.AutoCount);
            PostureTrack track;
            Assert.True(PostureTracks.TryGetExtra(PxTechniqueDirection.YanlongLongkou, out track));
            Assert.Equal(3.2f, track.Duration, 2);
            Assert.False(PostureTracks.TryGetExtra("tq_not_a_real_skill", out track));
        }

        [Fact]
        public void FrameBook_HandPaintedAssets_LoadDecodeAndBlitCleanWarm()
        {
            PxFrameBook.ResetCache();
            var flight = PxFrameBook.Get("longkou_flight");
            var blast = PxFrameBook.Get("longkou_blast");
            Assert.True(flight.Ready && flight.Count == 43 && flight.W == 480 && flight.H == 270);
            Assert.True(blast.Ready && blast.Count == 15);
            // 素材原件（blast_core / fire_orb / dragon_spear / fire_wave）不进包体，
            // 它们只在烘焙图元时被读一次，因此放在 tools/pxfx_book/src_books/；这里只校验文件在。
            foreach (string mat in new[] { "blast_core", "fire_orb", "dragon_spear", "fire_wave" })
            {
                Assert.True(MaterialExists(mat), "缺素材帧书：" + mat);
            }
            Assert.False(PxFrameBook.Get("__no_such_book__").Ready);

            var frame = new PxFrame(480, 270);
            var painter = new PxPainter(frame);
            // 飞行末帧（龙身横贯画布）：必须实有饱满暖色像素，且无偏蓝
            flight.Blit(painter, 42, 100f, 232f, 96f, 232f, 0.7f, 0.7f, 1f);
            int nz = 0, warm = 0, blue = 0;
            for (int i = 0; i < frame.Color.Length; i++)
            {
                uint c = frame.Color[i];
                uint a = c >> 24;
                if (a < 16) continue;
                nz++;
                int r = (int)(c & 255), g = (int)((c >> 8) & 255), b = (int)((c >> 16) & 255);
                if (r >= b - 6 && r >= g - 6 && r > 40) warm++;
                if (b > r + 24 && b > g + 24) blue++;
            }
            Assert.True(nz > 12000, "飞行末帧手绘龙身覆盖像素过少: " + nz);
            Assert.True(warm > nz * 0.88, "龙身应为主暖色手绘火焰: warm=" + warm + "/" + nz);
            Assert.Equal(0, blue);
        }

        [Fact]
        public void AimedEffects_NoTarget_FlyFullRangeAndStillBlastAtEnd()
        {
            string[] ids = { "px-tech-yanlongjiang_longkou", "px-tech-chuyan_kuaishi", "px-tech-tanbao_cai" };
            // 覆盖下限按各自定义取：⑦⑤ 有爆焰/热浪大范围，⑨ 定义要求命中只留单颗金火核+金芒（不做大爆炸），故下限更低
            int[] minNz = { 300, 120, 300 };
            for (int k = 0; k < ids.Length; k++)
            {
                IPxEffect fx = PxEffects.Create(ids[k]);
                var aim = (IPxAimEffect)fx;
                aim.SetAim(9999f, 0f, false);
                var frame = new PxFrame(PxEffects.MetaOf(ids[k]).W, PxEffects.MetaOf(ids[k]).H);
                var painter = new PxPainter(frame);
                float hit = PxTechniqueDirection.HitDelayOf(ids[k] == "px-tech-yanlongjiang_longkou" ? PxTechniqueDirection.YanlongLongkou
                    : ids[k] == "px-tech-chuyan_kuaishi" ? PxTechniqueDirection.ChuyanKuaishi : PxTechniqueDirection.TanbaoCai);
                int steps = (int)Math.Ceiling((hit + 0.08f) * 60f);
                var meta = PxEffects.MetaOf(ids[k]);
                for (int i = 0; i < steps; i++)
                {
                    fx.Update(1f / 60f);
                    frame.Clear(); painter.Reset(); painter.Place(meta.Ox, meta.Oy);
                    fx.DrawBack(painter); fx.Draw(painter);
                }
                int nz = 0;
                for (int i = 0; i < frame.Color.Length; i++) if ((frame.Color[i] >> 24) >= 32) nz++;
                Assert.True(nz > minNz[k], ids[k] + " 无目标满射程命中帧应仍有爆焰覆盖, nz=" + nz + " min=" + minNz[k]);
            }
        }

        /// <summary>素材原件查找：包体内 ytbook 优先，其次 tools/pxfx_book/src_books。</summary>
        private static bool MaterialExists(string pName)
        {
            string bookDir = PxFrameBook.FindDir();
            if (string.IsNullOrEmpty(bookDir)) return false;
            string repo = System.IO.Path.GetFullPath(System.IO.Path.Combine(bookDir, "..", "..", ".."));
            string[] cands =
            {
                System.IO.Path.Combine(bookDir, pName + ".pxb"),
                System.IO.Path.Combine(repo, "tools", "pxfx_book", "src_books", pName + ".pxb"),
            };
            foreach (string c in cands) if (System.IO.File.Exists(c)) return true;
            return false;
        }
    }
}
#endif
