#if UNIT_TESTS
using System;
using Code.Combat.Fx.PixelFx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 其余超能（火系 sprite_010~135 共 394 条 + 水系 sprite_137~152 共 79 条：九律 55 + 泉脉链 24）的像素特效冒烟：
    /// 每条技巧都有一层自绘 px-tech；抽 6 个代表帧确认有像素，并按分支查色相：
    /// 火系整帧无偏蓝（B≤R+8），水系整帧无偏暖（R≤B+8）且有水色像素。
    /// 其中严格裁定的 17 条真域技（IsDomain，纯领域场）画幅 384×288 / 时长 4.2s，契约由 PixelFxDomainFieldTests 全套守着，这里跳过；
    /// 被剔除的非领域六阶行（10 条大范围 AoE + 7 条 Hex 控制阵）均回落为一次性 px-tech 特效，其中落入本测筛选范围的有 16 条，照常纳检。
    /// 全帧扫描/密度/触边判据在 verification/scripts 批量渲染脚本里跑。
    /// </summary>
    public class PixelFxTechExtraTests
    {
        private static void StepSample(string fxId, int frame, out int nonZero, out int blue, out int warm)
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
            int nz = 0, bl = 0, wm = 0;
            for (int i = 0; i < buf.Color.Length; i++)
            {
                uint c = buf.Color[i];
                if (c == 0u) continue;
                nz++;
                int r = (int)(c & 255u), b = (int)((c >> 16) & 255u);
                if (b > r + 8) bl++;
                if (r > b + 8) wm++;
            }
            nonZero = nz;
            blue = bl;
            warm = wm;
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
                if (row.IsDomain) continue;   // 真域技（17 条）→ 纯领域场（384×288 / 4.2s），另由 PixelFxDomainFieldTests 全量守约
                checkedRows++;

                PxLayerSpec[] layers;
                Assert.True(PxTechniqueTable.TryGet(row.Id, out layers), row.Id + " 不在技巧演出表");
                Assert.Single(layers);
                string fxId = layers[0].Fx;
                Assert.StartsWith("px-tech-", fxId); // 已注册即可；主超能直控组可复用既有特效
                PxEffectMeta meta = PxEffects.MetaOf(fxId);
                Assert.NotNull(meta);
                // 视频帧书/手写旗舰样板（兽形/通用）已统一升到 480×270 高分辨率画布（与凤翼 v3 同级），
                // 其余老纹理条可继续用 ≤320×220；这里只守上下界，不按名单卡死。
                int maxW = 480;
                int maxH = 270;
                Assert.True(meta.W >= 120 && meta.W <= maxW && meta.H >= 96 && meta.H <= maxH, fxId + " 画布异常");
                Assert.True(meta.Duration >= 1.2f && meta.Duration <= 3.6f, fxId + " 时长=" + meta.Duration);
                Assert.True(meta.Ox > 0 && meta.Ox < meta.W && meta.Oy > 0 && meta.Oy < meta.H, fxId + " 锚点越界");

                bool cold = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(row.RequireEntryId)) != "fire";
                int frames = Math.Max(2, (int)Math.Round(meta.Duration * meta.Fps));
                // 前 4 个代表帧必须实有像素；收尾两帧只查配色（母题可按 Dur*0.72 提前收束，空帧属正常淡出）。
                int[] liveSamples = { 0, frames / 4, frames / 2, (int)(frames * 0.62f) };
                for (int s = 0; s < liveSamples.Length; s++)
                {
                    int nz, bl, wm;
                    StepSample(fxId, Math.Max(0, Math.Min(frames - 1, liveSamples[s])), out nz, out bl, out wm);
                    Assert.True(nz > 0, fxId + " 第 " + liveSamples[s] + " 帧无像素");
                    if (cold)
                    {
                        Assert.True(wm == 0, fxId + " 第 " + liveSamples[s] + " 帧有偏暖像素 " + wm);
                        Assert.True(bl > 0, fxId + " 第 " + liveSamples[s] + " 帧缺冷色像素");
                    }
                    else Assert.True(bl == 0, fxId + " 第 " + liveSamples[s] + " 帧有偏蓝像素 " + bl);
                }
                int[] tailSamples = { frames - 3, frames - 2 };
                for (int s = 0; s < tailSamples.Length; s++)
                {
                    int nz, bl, wm;
                    StepSample(fxId, Math.Max(0, Math.Min(frames - 1, tailSamples[s])), out nz, out bl, out wm);
                    if (cold) Assert.True(wm == 0, fxId + " 第 " + tailSamples[s] + " 帧有偏暖像素 " + wm);
                    else Assert.True(bl == 0, fxId + " 第 " + tailSamples[s] + " 帧有偏蓝像素 " + bl);
                }
            }
            Assert.Equal(1396, checkedRows); // 1444 条 − 火之九律 sprite_001..009 的 48 条（旧 907 = 火 390 + 水 499；新增火/雷 489 条复用现役 px-tech-*）
        }
    }
}
#endif
