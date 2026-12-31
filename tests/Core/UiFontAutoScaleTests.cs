#if UNIT_TESTS
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    public class UiFontAutoScaleTests
    {
        [Fact]
        public void Pc_DefaultScale_IsOne()
        {
            Assert.Equal(1.0f, UiFontAutoScale.ComputeDefault(720f, 96f, false));
            Assert.Equal(1.0f, UiFontAutoScale.ResolveStartup(1280f, 720f, 96f, false, 1.0f, false));
        }

        [Fact]
        public void Mobile_HighDpi_GetsLargerDefault()
        {
            // 2400x1080 高 DPI 手机：短边 1080 → 1.35
            float a = UiFontAutoScale.ComputeDefault(1080f, 440f, true);
            // 1920x1080 中 DPI 手机 → 1.25
            float b = UiFontAutoScale.ComputeDefault(1080f, 320f, true);
            // 720p 低端手机 → 1.25（短边 720 档）
            float c = UiFontAutoScale.ComputeDefault(720f, 280f, true);
            Assert.True(a >= 1.35f, "2400x1080@440dpi should be >=1.35, got " + a);
            Assert.True(b >= 1.25f, "1920x1080@320dpi should be >=1.25, got " + b);
            Assert.True(c >= 1.15f, "720p mobile should be >=1.15, got " + c);
            Assert.True(a <= UiFontAutoScale.MaxScale);
        }

        [Fact]
        public void UserManual_IsNotOverwritten()
        {
            float v = UiFontAutoScale.ResolveStartup(2400f, 1080f, 440f, true, 1.6f, true);
            Assert.Equal(1.6f, v);
            float clamped = UiFontAutoScale.ResolveStartup(2400f, 1080f, 440f, true, 9f, true);
            Assert.Equal(UiFontAutoScale.MaxScale, clamped);
        }

        [Fact]
        public void ScaleFont_EnforcesMinReadableBase()
        {
            // 基准 10px（旧硬编码）抬到 12 再缩放：手机 1.35 → 16px
            Assert.Equal(16, UiFontAutoScale.ScaleFont(10, 1.35f));
            Assert.True(UiFontAutoScale.ScaleFont(10, 1.35f) >= 16);
            Assert.Equal(12, UiFontAutoScale.ScaleFont(10, 1.0f));
            Assert.Equal(20, UiFontAutoScale.ScaleFont(15, 1.35f));
        }

        [Fact]
        public void MultiResolution_LineAndBlockFit()
        {
            // 典型手机 2400x1080（横屏短边 1080）与 PC 1280x720：主要面板列宽按设计值校验
            float phone = UiFontAutoScale.ComputeDefault(1080f, 440f, true);
            float pc = 1.0f;
            // 三栏面板单列宽约 360 设计像素；12px 基准的中文标签 12 字（约 12*fs）应能放下
            Assert.True(UiFontAutoScale.FitsLine("世界节奏调试面板标签文字", 360f, 12, phone));
            Assert.True(UiFontAutoScale.FitsBlock(6, 200f, 12, phone));
            Assert.True(UiFontAutoScale.FitsBlock(6, 200f, 12, pc));
            // 行高随字号增长：手机 12px 基准 ≥ 16px 字号行高
            Assert.True(UiFontAutoScale.LineHeight(12, phone) >= 24f);
            Assert.True(UiFontAutoScale.LineHeight(12, pc) >= 18f);
        }

        [Fact]
        public void FitRow_KeepsDesignFloor_AtOneAnd_GrowsWithScale()
        {
            // 1.0 档：设计下限（屏幕像素）不被改动，视觉与原稿一致
            Assert.Equal(34f, UiFontAutoScale.FitRow(34f, 13, 1.0f));
            Assert.Equal(38f, UiFontAutoScale.FitRow(38f, 13, 1.0f));
            // 2.0 档：13 基准字号 → 26px，行高 ceil(26*1.45)+1=39，+8 内边距 → 47，必须顶开设计下限
            float at2 = UiFontAutoScale.FitRow(34f, 13, 2.0f);
            Assert.True(at2 >= 39f, "2.0 档行高必须容得下放大后的字，实际 " + at2);
            Assert.Equal(UiFontAutoScale.LineHeight(13, 2.0f) + 16f, at2, 3);
            // 设计下限本身更大时（如 96px 卡片）保持设计值
            Assert.Equal(96f, UiFontAutoScale.FitRow(96f, 13, 1.35f));
            // 倍率越界按 1.0~3.0 钳制（上限与 GeneCultivationConfig.MaxFontScale 对齐）
            Assert.Equal(UiFontAutoScale.FitRow(34f, 13, 3.0f), UiFontAutoScale.FitRow(34f, 13, 9f));
            Assert.Equal(3.0f, UiFontAutoScale.MaxScale);
        }

        [Fact]
        public void FitRow_AtEveryScale_IsNotSmallerThanTheTextHeight()
        {
            float[] scales = { 1.0f, 1.15f, 1.25f, 1.35f, 1.5f, 1.75f, 2.0f };
            int[] bases = { 9, 10, 12, 13, 15, 20 };
            for (int i = 0; i < scales.Length; i++)
            {
                for (int j = 0; j < bases.Length; j++)
                {
                    float row = UiFontAutoScale.FitRow(0f, bases[j], scales[i], 8f);
                    float textH = UiFontAutoScale.LineHeight(bases[j], scales[i]);
                    Assert.True(row >= textH,
                        "基准 " + bases[j] + " @ " + scales[i] + "：行高 " + row + " < 字高 " + textH);
                }
            }
        }
    }
}
#endif
