#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 灼环（PxTechZhuohuan）沿用的两本索引帧书（共享底座 base_ring_wave + 专属关键帧 kf_zhuohuan，
    /// 4bit 索引 + 4bit alpha）的约定测试：帧里只存「色板序号」，必须走 BlitIndexed 按条目色板现查现染——
    /// 画出来必须是暖色、透明非火焰区、无烘焙黑底。
    /// </summary>
    public class PixelFxIndexBookTests
    {
        /// <summary>灼环沿用的两本索引帧书（base_ring_wave 60 槽 + kf_zhuohuan 3 帧）。</summary>
        private static readonly string[] IndexBooks = { PxFireAtlas.ZhuohuanRingWave, PxFireAtlas.ZhuohuanKeyframes };

        // 代表色板：灼环 9 阶（roster palette 原序，暗→亮）。
        private static readonly uint[] WarmPal =
        {
            PxColor.Hex("#2A140C"), PxColor.Hex("#5C2A12"), PxColor.Hex("#9A4A1E"),
            PxColor.Hex("#D97A33"), PxColor.Hex("#F2A95C"), PxColor.Hex("#FBE0B8"),
            PxColor.Hex("#FFE26B"), PxColor.Hex("#FFF4E6"), PxColor.Hex("#FFFFFF"),
        };

        [Fact]
        public void IndexBooks_AllLoadAtCanvasSize()
        {
            int total = 0;
            foreach (string name in IndexBooks)
            {
                PxFrameBook b = PxFireAtlas.Get(name);
                Assert.True(b.Ready, name + " 索引帧书缺失");
                Assert.True(b.Count >= 1, name + " 帧数太少");
                Assert.Equal(480, b.W);
                Assert.Equal(270, b.H);
                total += b.Count;
            }
            // base_ring_wave 60 槽 + kf_zhuohuan 3 帧
            Assert.True(total >= 60, "索引帧书合计帧数太少：" + total);
        }

        [Fact]
        public void IndexBooks_BlitIndexed_RendersWarmTransparentFire()
        {
            // 按条目色板现染：中段帧整画布 1:1 贴到空白帧，应有可见暖色像素、无偏蓝、非火焰区透明、无烘焙黑底。
            var probe = new PxFrame(480, 270);
            var pp = new PxPainter(probe);
            foreach (string name in IndexBooks)
            {
                PxFrameBook b = PxFireAtlas.Get(name);
                Assert.True(b.Ready, name);
                int f = b.Count / 2;
                probe.Clear();
                pp.Reset();
                pp.Place(0f, 0f);
                b.BlitIndexed(pp, f, 0f, 0f, 0f, 0f, 1f, 1f, WarmPal, 1f);
                int nz = 0, blue = 0, nearBlack = 0, transparent = 0;
                for (int i = 0; i < probe.Color.Length; i++)
                {
                    uint c = probe.Color[i];
                    int al = (int)(c >> 24);
                    if (al == 0) { transparent++; continue; }
                    nz++;
                    int r = (int)(c & 255), g = (int)((c >> 8) & 255), bl = (int)((c >> 16) & 255);
                    if (bl > r + 12) blue++;
                    if (al > 128 && r < 24 && g < 24 && bl < 24) nearBlack++;
                }
                Assert.True(nz > 0, name + " 中段帧没有可见像素");
                Assert.Equal(0, blue);
                Assert.True(nearBlack < 400, name + " 残存不透明近黑底 pixels=" + nearBlack);
                Assert.True(transparent > probe.Color.Length * 0.3, name + " 不像透明火焰素材（透明像素过少）");
            }
        }
    }
}
#endif