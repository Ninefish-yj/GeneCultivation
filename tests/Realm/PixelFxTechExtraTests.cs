using System;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 其余 126 条超能（sprite_010~135）共 394 条技巧的像素特效冒烟：
    /// 每条技巧都有一层自绘 px-tech；抽 6 个代表帧确认有像素、整帧无偏蓝（B≤R+8）。
    /// 全帧扫描/密度/触边判据在 verification/scripts 批量渲染脚本里跑。
    /// </summary>
    public class PixelFxTechExtraTests
    {
        private static void StepSample(string fxId, int frame, out int nonZero, out int blue)
        {
            PxEffectMeta meta = PxEffects.MetaOf(fxId);
            IPxEffect fx = PxEffects.Create(fxId);
            var buf = new PxFrame(meta.W, meta.H);
            var painter = new PxPainter(buf);
            float dt = 1f / meta.Fps;
            for (int i = 0; i <= frame; i++)
            {
                int sub = Math.Max(1, (int)Math.Ceiling(dt * 120f - 1e-6));
                for (int k = 0; k < sub; k++) fx.Update(dt / sub);
                buf.Clear();
                painter.Reset();
                painter.Place(meta.Ox, meta.Oy);
                fx.DrawBack(painter);
                fx.Draw(painter);
            }
            int nz = 0, bl = 0;
            for (int i = 0; i < buf.Color.Length; i++)
            {
                uint c = buf.Color[i];
                if (c == 0u) continue;
                nz++;
                int r = (int)(c & 255u), b = (int)((c >> 16) & 255u);
                if (b > r + 8) bl++;
            }
            nonZero = nz;
            blue = bl;
        }

        [Fact]
        public void Extra_Rows_All_Have_Fx_And_Clean_Sampled_Frames()
        {
            int checkedRows = 0;
            for (int i = 0; i < TechniqueRoster.All.Length; i++)
            {
                TechniqueRow row = TechniqueRoster.All[i];
                if (!row.Id.StartsWith("tq_") || row.RequireEntryId == null) continue;
                if (row.RequireEntryId.StartsWith("sprite_00")) continue;
                checkedRows++;

                PxLayerSpec[] layers;
                Assert.True(PxTechniqueTable.TryGet(row.Id, out layers), row.Id + " 不在技巧演出表");
                Assert.Single(layers);
                string fxId = layers[0].Fx;
                Assert.Equal("px-tech-" + row.Id.Substring(3), fxId);
                PxEffectMeta meta = PxEffects.MetaOf(fxId);
                Assert.NotNull(meta);
                bool hiResSample = fxId == "px-tech-yanlongjiang_longkou" || fxId == "px-tech-chuyan_kuaishi" || fxId == "px-tech-tanbao_cai" || fxId == "px-tech-huofenglin_fengyi";
                int maxW = hiResSample ? 480 : 320;
                int maxH = hiResSample ? 270 : 220;
                Assert.True(meta.W >= 120 && meta.W <= maxW && meta.H >= 96 && meta.H <= maxH, fxId + " 画布异常");
                Assert.True(meta.Duration >= 1.2f && meta.Duration <= 3.6f, fxId + " 时长=" + meta.Duration);
                Assert.True(meta.Ox > 0 && meta.Ox < meta.W && meta.Oy > 0 && meta.Oy < meta.H, fxId + " 锚点越界");

                int frames = Math.Max(2, (int)Math.Round(meta.Duration * meta.Fps));
                // 前 4 个代表帧必须实有像素；收尾两帧只查配色（母题可按 Dur*0.72 提前收束，空帧属正常淡出）。
                int[] liveSamples = { 0, frames / 4, frames / 2, (int)(frames * 0.62f) };
                for (int s = 0; s < liveSamples.Length; s++)
                {
                    int nz, bl;
                    StepSample(fxId, Math.Max(0, Math.Min(frames - 1, liveSamples[s])), out nz, out bl);
                    Assert.True(nz > 0, fxId + " 第 " + liveSamples[s] + " 帧无像素");
                    Assert.True(bl == 0, fxId + " 第 " + liveSamples[s] + " 帧有偏蓝像素 " + bl);
                }
                int[] tailSamples = { frames - 3, frames - 2 };
                for (int s = 0; s < tailSamples.Length; s++)
                {
                    int nz, bl;
                    StepSample(fxId, Math.Max(0, Math.Min(frames - 1, tailSamples[s])), out nz, out bl);
                    Assert.True(bl == 0, fxId + " 第 " + tailSamples[s] + " 帧有偏蓝像素 " + bl);
                }
            }
            Assert.Equal(394, checkedRows);
        }
    }
}