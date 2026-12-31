#if UNIT_TESTS
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    public class UiSurfaceTests
    {
        private static string Source(string name)
        {
            for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            {
                string path = Path.Combine(d.FullName, "Code", "UI", name + ".cs");
                if (File.Exists(path)) return File.ReadAllText(path);
            }
            throw new FileNotFoundException(name);
        }

        private static double Linear(string value)
        {
            double c = int.Parse(value) / 255d;
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        [Fact]
        public void TextHasContrastOnAllSharedSurfaces()
        {
            var colors = Regex.Matches(Source("DSUITheme"), @"Color (\w+) = new Color32\((\d+), (\d+), (\d+), 255\)")
                .ToDictionary(m => m.Groups[1].Value, m => 0.2126 * Linear(m.Groups[2].Value)
                    + 0.7152 * Linear(m.Groups[3].Value) + 0.0722 * Linear(m.Groups[4].Value));
            foreach (var fg in new[] { "TitleText", "BodyText", "SecondaryText", "DimText", "AccentGold" })
            foreach (var bg in new[] { "InputBg", "WindowBg", "PanelBg", "CardBg", "CardBgActive", "HoverBg" })
            {
                double ratio = (colors[fg] + 0.05) / (colors[bg] + 0.05);
                Assert.True(ratio >= 4.5, $"{fg} on {bg} = {ratio:F2}");
            }
        }

        [Fact]
        public void CodexDoesNotReplaceSharedPaletteOrDiscardTextures()
        {
            Assert.DoesNotContain("PushSilver", Source("AbilityCodexPanel.Frame"));
            Assert.DoesNotContain("InvalidateTextures", Source("DSUITheme"));
            Assert.Contains("DrawDiamondOutline(mark", Source("CosmicWidgets"));
            Assert.DoesNotContain("GeneIconCache", Source("CosmicWidgets"));
        }

        [Fact]
        public void SkinScopeRestoresEachOriginalStyle()
        {
            string skin = Source("DSGUISkinHelper");
            foreach (string key in new[] { "label", "button", "box", "toggle", "textField" })
            {
                string field = key == "textField" ? "_field" : "_" + key;
                Assert.Contains(field + " = _skin." + key + ";", skin);
                Assert.Contains("_skin." + key + " = " + field + ";", skin);
            }
        }

        [Theory]
        [InlineData("TechniqueBar")]
        [InlineData("TechniqueLibraryPanel")]
        [InlineData("UltimateBar")]
        [InlineData("CultivationStatusBar")]
        [InlineData("UnitRealmHintOverlay")]
        public void HudUsesBorderOutsideSurface(string name)
        {
            Assert.Contains("DSUIRoundArt.DrawFrame(", Source(name));
            string frame = Source("DSUIRoundArt");
            Assert.True(frame.IndexOf("DrawRound(rect, edge, radius)", StringComparison.Ordinal) >= 0);
            Assert.True(frame.IndexOf("DrawRound(rect, fill, radius)", StringComparison.Ordinal) >
                frame.IndexOf("DrawRound(rect, edge, radius)", StringComparison.Ordinal));
        }
    }
}
#endif
