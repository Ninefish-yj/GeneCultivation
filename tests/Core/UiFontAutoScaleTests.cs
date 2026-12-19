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
    }
}
#endif
