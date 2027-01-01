#if UNIT_TESTS
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    public class CodexLibraryNavigationTests
    {
        private static readonly string[] Chapters = { "RealmCodex", "Abilities", "Stats", "Sect", "Disaster", "Divine" };
        private static readonly string[] Titles = { "tab_realm_codex", "tab_abilities", "tab_stats", "tab_sect", "tab_disaster", "tab_pantheon" };
        private static readonly string[] Summaries =
        {
            "codex_route_overview", "library_ability_summary", "codex_global_stats",
            "codex_factions", "codex_world_threat", "library_pantheon_summary"
        };

        private static string Read(params string[] parts)
        {
            string path = Path.Combine(parts);
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                string file = Path.Combine(dir.FullName, path);
                if (File.Exists(file)) return File.ReadAllText(file);
            }
            throw new FileNotFoundException(path);
        }

        private static string Source(string name) => Read("Code", "UI", name + ".cs");

        [Theory]
        [InlineData("cz")]
        [InlineData("ch")]
        [InlineData("en")]
        [InlineData("de")]
        [InlineData("es")]
        [InlineData("fr")]
        [InlineData("ja")]
        [InlineData("ko")]
        [InlineData("ru")]
        public void LibraryAndPantheonEntries_HaveMatchingTitlesAndLocalizedChapters(string lang)
        {
            using var document = JsonDocument.Parse(Read("Locales", lang + ".json"));
            string Text(string key)
            {
                string value = document.RootElement.GetProperty(key).GetString();
                Assert.False(string.IsNullOrWhiteSpace(value) || value == key, lang + " " + key);
                return value.Trim().Replace('’', '\'');
            }
            string title = Text("panel_title").Replace("[Shift+L]", "").Trim();
            Assert.Contains(lang == "ru" ? "Хронику вознесения" : title, Text("tab_open_codex"), StringComparison.OrdinalIgnoreCase);
            Assert.Equal(Text("ds_open_library"), Text("tab_open_codex"));
            Assert.Contains(title, Text("ds_power_tab_description"), StringComparison.OrdinalIgnoreCase);
            Assert.Equal(Titles.Length + 1, Titles.Append("tab_home").Select(Text).Distinct().Count());
            for (int i = 0; i < Titles.Length; i++)
            {
                Assert.Contains(Text(Titles[i]), Text("ds_power_tab_description"));
                Assert.NotEqual(Text(Titles[i]), Text(Summaries[i]));
            }
            Text("tab_open_dimension");
            Text("dim_focus_space");
            Text("dim_focus_space_desc");
            Text("dim_focus_home");
            Text("dim_focus_home_desc");
            Text("dim_laws");
            Text("dim_laws_desc");
            string merged = string.Format(Text("dim_evt_absorbed"), 3, 384, 512);
            Assert.Contains("384", merged);
            Assert.Contains("512", merged);
            Text("pantheon_living_overgods");
            Text("pantheon_rite_title");
            Assert.Contains("Nova", string.Format(Text("pantheon_present_notice"), "Nova"));
            Assert.Contains("Nova", string.Format(Text("pantheon_placed_notice"), "Nova"));
            Assert.NotEqual(Text("tab_dimension"), Text("tab_pantheon"));
            Assert.DoesNotContain(Text("tab_dimension"), Text("ds_power_tab_description"));
            if (lang == "cz") Assert.Equal("神明名册", Text("tab_pantheon"));
        }

        // 主项目依赖 Unity，检查实际导航定义的索引关系，避免组织开关改变后标题与说明错位。
        private static string[] Members(string source, string declaration)
        {
            var match = Regex.Match(source, declaration + @"\s*(?:=\s*)?\{([^}]+)\}");
            Assert.True(match.Success, declaration);
            return match.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(item => item.Trim('"').Replace("Tab.", "")).ToArray();
        }

        [Fact]
        public void ContentsAndRail_UseIdenticalVisibleChapters_WithoutAHomeCard()
        {
            string panel = Source("AbilityCodexPanel");
            string home = Source("AbilityCodexPanel.Home");
            string tabs = Source("AbilityCodexPanel.CodexTabs");
            Assert.Equal(Chapters.Append("Home").ToArray(), Members(panel, "enum Tab"));
            Assert.Equal(Chapters.Prepend("Home").ToArray(), Members(panel, "AllTabs"));
            Assert.Equal(Titles.Append("tab_home").ToArray(), Members(panel, "TabKeys"));
            Assert.Equal(Summaries, Members(home, "ChapterDescriptions"));
            Assert.Contains("EnableSectSystem", panel);
            Assert.Contains("VisibleTabAt(i + 1)", home);
            Assert.Contains("VisibleTabAt(i)", tabs);
            Assert.Contains("SelectChapter(tab)", home);
            Assert.Contains("SelectChapter(tabId)", tabs);
            Assert.Contains("DrawLibraryHome(area)", tabs);
        }

        [Fact]
        public void PowerAndKeyboardOpenContents_AndPantheonKeepsDimensionsSeparate()
        {
            string panel = Source("AbilityCodexPanel");
            string home = Source("AbilityCodexPanel.Home");
            string power = Source("AbilityCodexPowerTab");
            string roster = Source("AbilityCodexPanel.DivineTab");
            Assert.Contains("Input.GetKeyDown(KeyCode.L)", panel);
            Assert.Contains("ToggleLibrary()", panel);
            Assert.Contains("_panelRef.ToggleLibrary()", power);
            Assert.Contains("_panelRef.OpenLibrary()", power);
            Assert.Contains("SelectChapter(Tab.Home)", home);
            Assert.Contains("pantheon_living_overgods", roster);
            Assert.Contains("pantheon_sanctuary_fmt", roster);
            Assert.Contains("pantheon_reincarnation_fmt", roster);
            Assert.DoesNotContain("DimensionRealm", roster);
            Assert.DoesNotContain("dimension_title", roster);
            Assert.DoesNotContain("dimension_opened", roster);
            Assert.Contains("ToggleDimensionSpace()", power);
        }
    }
}
#endif
