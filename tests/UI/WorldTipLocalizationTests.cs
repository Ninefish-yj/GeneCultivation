#if UNIT_TESTS
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    public sealed class WorldTipLocalizationTests
    {
        private static string Locales([CallerFilePath] string file = "") =>
            Path.Combine(Path.GetDirectoryName(file), "..", "..", "Locales");

        [Theory]
        [InlineData("cz")]
        [InlineData("ch")]
        [InlineData("de")]
        [InlineData("en")]
        [InlineData("es")]
        [InlineData("fr")]
        [InlineData("ja")]
        [InlineData("ko")]
        [InlineData("ru")]
        public void TipsUseCurrentLanguageAndSeparateOwnerFromCounts(string language)
        {
            using var text = JsonDocument.Parse(File.ReadAllText(Path.Combine(Locales(), language + ".json")));
            var enabled = text.RootElement.GetProperty("gc_experimental_mode_enabled").GetString();
            Assert.False(string.IsNullOrWhiteSpace(enabled));
            Assert.DoesNotContain("Experimental mode is enabled", enabled);
            if (language != "en") Assert.DoesNotContain("Experimental mode", enabled);
            foreach (var key in new[] { "dim_raid_start", "dim_raid_taken", "dim_raid_end", "dim_raid_unit" })
            {
                var notice = string.Format(text.RootElement.GetProperty(key).GetString(), "Alice", "Bob", 123);
                Assert.Contains("Alice", notice);
                Assert.Contains("Bob", notice);
                if (key == "dim_raid_taken" || key == "dim_raid_unit") Assert.Contains("123", notice);
            }

            var template = text.RootElement.GetProperty("dim_scene_overview").GetString();
            var lines = string.Format(template, "欧根·汤姆森", 9, 7).Split('\n');
            Assert.Equal(2, lines.Length);
            Assert.Contains("欧根·汤姆森", lines[0]);
            Assert.Contains("9", lines[1]);
            Assert.Contains("7", lines[1]);
            if (language == "cz")
            {
                Assert.Equal("实验模式已开启", enabled);
                Assert.Equal("欧根·汤姆森的维度", lines[0]);
                Assert.Equal("9 个单位　7 座建筑", lines[1]);
            }
        }
    }
}
#endif
