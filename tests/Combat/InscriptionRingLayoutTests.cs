#if UNIT_TESTS
using System;
using Code.Combat.Fx.Inscription;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// 字环布局纯逻辑（#453）：外环剔非汉字、内环去空白、等角排布、半径比与朝向标记校验。
    /// </summary>
    public class InscriptionRingLayoutTests
    {
        [Fact]
        public void Outer_KeepsOnlyHanzi_DropsPunctuationAndLatin()
        {
            var outer = InscriptionRingLayout.Outer("圣火自寒灰中，重燃！AB");
            Assert.Equal(8, outer.Count);
            Assert.All(outer, g => Assert.False(g.Rune));
        }

        [Fact]
        public void Outer_StartsAtTop_EquallySpaced()
        {
            var outer = InscriptionRingLayout.Outer("甲乙丙丁");
            Assert.Equal(4, outer.Count);
            Assert.Equal((float)(-Math.PI / 2), outer[0].Angle, 6);
            float step = (float)(2 * Math.PI / 4);
            Assert.Equal(step, outer[1].Angle - outer[0].Angle, 6);
            Assert.Equal(InscriptionRingLayout.OuterRadiusRatio, outer[0].RadiusRatio, 6);
        }

        [Fact]
        public void Inner_StripsWhitespace_MarksRune()
        {
            var inner = InscriptionRingLayout.Inner("ᚠᚤᚱ ᚹᚢᛚ");
            Assert.Equal(6, inner.Count);
            Assert.All(inner, g => Assert.True(g.Rune));
            Assert.Equal(InscriptionRingLayout.InnerRadiusRatio, inner[0].RadiusRatio, 6);
        }

        [Fact]
        public void Inner_SpinsOppositeDirection()
        {
            var inner = InscriptionRingLayout.Inner("ᚠᚤᚱᚹ");
            float step = (float)(2 * Math.PI / 4);
            Assert.Equal((float)(-Math.PI / 2), inner[0].Angle, 6);
            Assert.Equal(-step, inner[1].Angle - inner[0].Angle, 6);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void EmptyString_ReturnsEmpty(string pText)
        {
            Assert.Empty(InscriptionRingLayout.Outer(pText));
            Assert.Empty(InscriptionRingLayout.Inner(pText));
        }
    }
}
#endif
