#if UNIT_TESTS
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    public class ConfigSliderTests
    {
        private static string RepoRoot([CallerFilePath] string file = null)
            => new FileInfo(file).Directory.Parent.Parent.FullName;

        [Fact]
        public void StartupOnlyCalibratesDeclaredSliders()
        {
            string root = RepoRoot();
            using var config = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "default_config.json")));
            var sliders = config.RootElement.GetProperty("ConfigGeneCultivation").EnumerateArray()
                .Where(item => item.GetProperty("Type").GetString() == "SLIDER")
                .Select(item => item.GetProperty("Id").GetString()).ToHashSet();

            string source = File.ReadAllText(Path.Combine(root, "ModClass.cs"));
            var calibrated = Regex.Matches(source, @"\bfixRange\s*\(\s*""([^""]+)""")
                .Select(match => match.Groups[1].Value).ToArray();
            Assert.Contains("UiFontScale", calibrated);
            Assert.Contains("CultivationRateMultiplier", calibrated);
            Assert.All(calibrated, id => Assert.Contains(id, sliders));
        }
    }
}
#endif
