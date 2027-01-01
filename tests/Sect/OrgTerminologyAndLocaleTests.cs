#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests.Sect
{
    /// <summary>新组织系统术语守卫：禁止修仙词，9 语键集合完全对称，公共皮肤调用检查。</summary>
    public class OrgTerminologyAndLocaleTests
    {
        private static readonly string[] Forbidden =
        {
            "宗门", "山门", "宗主", "长老", "弟子", "内门", "外门", "镇派", "功法", "传承树",
            "试炼秘境", "护山大阵", "开宗立派", "掌门"
        };

        private static readonly string[] Langs = { "cz", "ch", "en", "de", "es", "fr", "ja", "ko", "ru" };

        [Fact]
        public void OrgSources_NoCultivationTerms()
        {
            foreach (string path in OrgSourceFiles())
            {
                string text = File.ReadAllText(path, Encoding.UTF8);
                foreach (string word in Forbidden)
                    Assert.DoesNotContain(word, text);
            }
        }

        [Fact]
        public void OrgLocales_ValidationErrorsHaveReadableMessagesInEveryLanguage()
        {
            var errors = new HashSet<string>();
            foreach (string path in Directory.EnumerateFiles(Path.Combine(RepoRoot(), "Code", "Sect"), "*.cs", SearchOption.AllDirectories))
            {
                foreach (Match code in Regex.Matches(File.ReadAllText(path, Encoding.UTF8),
                    @"(?:Fail\(|failReason = |missing = )""(\w+)"""))
                    errors.Add(code.Groups[1].Value);
            }
            Assert.Contains("squad_too_small", errors);
            Assert.Contains("contrib", errors);
            foreach (string lang in Langs)
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot(), "Locales", lang + ".json"), Encoding.UTF8));
                foreach (string code in errors)
                {
                    string message = doc.RootElement.GetProperty("org_error_" + code).GetString();
                    Assert.False(string.IsNullOrWhiteSpace(message), lang + ": " + code);
                    Assert.NotEqual(code, message);
                }
            }
        }

        [Fact]
        public void OrgLocales_ActionDescriptions_ExplainRewardsAndRequirements()
        {
            using var locale = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepoRoot(), "Locales", "cz.json")));
            string Text(string action) => locale.RootElement.GetProperty("org_action_" + action + "_desc").GetString();
            string drill = Text("joint_drill");
            Assert.Contains("贡献", drill);
            Assert.Contains("忠诚", drill);
            Assert.DoesNotContain("能量", drill);
            Assert.Contains("研究数据", Text("superpower_research"));
            Assert.DoesNotContain("战力下降", Text("superpower_research"));
            Assert.Contains("部分成功", Text("recruit_trial"));
            Assert.DoesNotContain("潜力", Text("recruit_trial"));
            Assert.Contains("库藏", Text("resource_survey"));
            Assert.Contains("活跃裂隙", Text("rift_response"));
            Assert.Contains("战争期间", Text("disaster_relief"));
            Assert.DoesNotContain("瘟疫", Text("disaster_relief"));
        }

        [Fact]
        public void OrgLocales_NineLanguagesSymmetric_NewKeysComplete_NoForbiddenTerms()
        {
            var sets = new Dictionary<string, HashSet<string>>();
            foreach (string lang in Langs)
            {
                string path = Path.Combine(RepoRoot(), "Locales", lang + ".json");
                string raw = File.ReadAllText(path, Encoding.UTF8);
                var keys = new HashSet<string>();
                foreach (Match m in Regex.Matches(raw, "^\\s*\"([^\"]+)\"\\s*:", RegexOptions.Multiline))
                    keys.Add(m.Groups[1].Value);
                sets[lang] = keys;
            }
            foreach (string lang in Langs)
            {
                Assert.Equal(sets["cz"].Count, sets[lang].Count);
                Assert.True(sets["cz"].SetEquals(sets[lang]), "Locale key mismatch: " + lang);
            }
            string[] required =
            {
                "org_panel_title", "org_tab_overview", "org_tab_members", "org_tab_research",
                "org_tab_actions", "org_tab_relations", "org_tab_succession",
                "org_route_analysis", "org_route_combat", "org_route_mutual_aid", "org_route_expansion",
                "org_policy_alloc_Equal", "org_policy_mgmt_Strict", "org_policy_dev_ResearchFirst",
                "org_action_joint_drill", "org_action_rift_response", "org_outcome_casualty",
                "org_qual_all", "org_qual_captain", "org_qual_leader", "ds_org_node_analysis_1",
                "org_research_unlock_desc", "org_action_event_desc", "org_split_desc"
            };
            foreach (string lang in Langs)
                foreach (string k in required)
                    Assert.Contains(k, sets[lang]);
        }

        [Fact]
        public void OrgNodeTraits_UseExistingNamesAndDescriptionsInEveryLanguage()
        {
            string root = RepoRoot();
            string source = File.ReadAllText(Path.Combine(root, "Code", "Traits", "TraitManager.cs"));
            int start = source.IndexOf("private static void RegisterOrgNodeTraits()", StringComparison.Ordinal);
            int end = source.IndexOf("public static string[] GetOrgNodeTraitIds()", StringComparison.Ordinal);
            Assert.True(start >= 0 && end > start);
            string registration = source.Substring(start, end - start);
            Assert.Contains("special_locale_id = def.TraitId,", registration);
            Assert.Contains("special_locale_description = def.TraitId + \"_desc\",", registration);
            Assert.Contains("has_description_2 = false,", registration);

            var nodes = Code.Sect.SectResearchRules.AllNodes;
            Assert.NotEmpty(nodes);
            foreach (string lang in Langs)
            {
                using var locale = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "Locales", lang + ".json")));
                foreach (var node in nodes)
                {
                    foreach (string key in new[] { node.TraitId, node.TraitId + "_desc" })
                        Assert.True(locale.RootElement.TryGetProperty(key, out var value)
                            && !string.IsNullOrWhiteSpace(value.GetString()), lang + " " + key);
                }
            }
        }

        [Fact]
        public void DimensionAndOrgLocales_UseMatchingFormatArguments()
        {
            string dir = Path.Combine(RepoRoot(), "Locales");
            using var reference = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "cz.json")));
            string Arguments(string text) => string.Join(",", Regex.Matches(text, @"\{\d+[^{}]*\}")
                .Select(m => m.Value).OrderBy(v => v));
            foreach (string lang in Langs)
            {
                using var locale = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, lang + ".json")));
                foreach (var entry in reference.RootElement.EnumerateObject())
                {
                    if (!Regex.IsMatch(entry.Name, @"^(dim_|org_|ds_org_node_)")) continue;
                    string actual = locale.RootElement.GetProperty(entry.Name).GetString();
                    Assert.True(Arguments(entry.Value.GetString()) == Arguments(actual), lang + " " + entry.Name);
                }
            }
        }

        [Fact]
        public void OrgLocales_CzCh_NoForbiddenTermsInNewKeys()
        {
            foreach (string lang in new[] { "cz", "ch" })
            {
                string raw = File.ReadAllText(Path.Combine(RepoRoot(), "Locales", lang + ".json"), Encoding.UTF8);
                foreach (Match m in Regex.Matches(raw, "^\\s*\"((?:org_|ds_org_node_)[^\"]+)\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.Multiline))
                {
                    string val = m.Groups[2].Value;
                    foreach (string word in Forbidden)
                        Assert.DoesNotContain(word, val);
                }
            }
        }

        [Fact]
        public void OrgPanel_UsesPublicSkin_AndSixTabs()
        {
            string ui = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "UI", "AbilityCodexPanel.OrgPanel.cs"), Encoding.UTF8);
            Assert.DoesNotContain("new GUIStyle(", ui);
            Assert.DoesNotContain(".normal.textColor =", ui);
            Assert.Contains("DSGUIStylePool.", ui);
            Assert.Contains("DSUITheme.", ui);
            Assert.Contains("DSUIRoundArt.DrawRound(", ui);
            Assert.Contains("\"org_tab_overview\"", ui);
            Assert.Contains("\"org_tab_members\"", ui);
            Assert.Contains("\"org_tab_research\"", ui);
            Assert.Contains("\"org_tab_actions\"", ui);
            Assert.Contains("\"org_tab_relations\"", ui);
            Assert.Contains("\"org_tab_succession\"", ui);
            foreach (string word in Forbidden)
                Assert.DoesNotContain(word, ui);
        }


        [Theory]
        [InlineData(80, 100, 1)]
        [InlineData(204, 100, 1)]
        [InlineData(205, 100, 2)]
        [InlineData(310, 100, 3)]
        [InlineData(430, 100, 3)]
        [InlineData(430, 150, 2)]
        [InlineData(624, 100, 3)]
        [InlineData(625, 100, 6)]
        public void OrgTabs_UseFullRows_AndReserveGaps(int width, int cell, int expected)
        {
            int count = Code.UI.OrgTabLayout.Columns(width, cell, 5);
            Assert.Equal(expected, count);
            Assert.Equal(0, 6 % count);
            Assert.True(count == 1 || count * cell + (count - 1) * 5 <= width);
        }

        [Fact]
        public void OrgTabs_UseSixDistinctRgbaIcons_MatchingTabKeys()
        {
            string root = RepoRoot();
            string dir = Path.Combine(root, "GameResources", "ui", "org_icons");
            string panel = File.ReadAllText(Path.Combine(root, "Code", "UI", "AbilityCodexPanel.OrgPanel.cs"));
            string navigation = File.ReadAllText(Path.Combine(root, "Code", "UI", "AbilityCodexPanel.OrgNavigation.cs"));
            Assert.Contains("DrawOrgTabs(", panel);
            Assert.Contains("\"ui/org_icons/\" + OrgSubTabKeys[", navigation);
            Assert.Contains("GeneIconCache.GetUiIcon(", navigation);
            Assert.Contains("DrawFieldIcon(", navigation);
            var names = Regex.Matches(panel, @"\borg_tab_[a-z]+\b").Select(m => m.Value).ToHashSet();
            Assert.Equal(6, names.Count);
            string[] files = Directory.GetFiles(dir, "*.png");
            Assert.Equal(6, files.Length);
            var images = new HashSet<string>();
            foreach (string path in files)
            {
                Assert.Contains(Path.GetFileNameWithoutExtension(path), names);
                byte[] bytes = File.ReadAllBytes(path);
                Assert.True(images.Add(Convert.ToBase64String(bytes)), path);
                Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, bytes[0..8]);
                Assert.Equal(new byte[] { 0, 0, 0, 64, 0, 0, 0, 64, 8, 6 }, bytes[16..26]);
            }
        }

        [Fact]
        public void OrgServices_NoExceptionSwallow_EventHistoryAndAnnualWiring()
        {
            string root = Path.Combine(RepoRoot(), "Code", "Sect", "Org");
            foreach (string f in new[] { "SectOrgService.cs", "SectOrgActionService.cs", "SectOrgRelationService.cs", "SectOrgSuccessionService.cs", "SectOrgStore.cs" })
            {
                string src = File.ReadAllText(Path.Combine(root, f), Encoding.UTF8);
                Assert.DoesNotContain("catch (", src);
            }
            string action = File.ReadAllText(Path.Combine(root, "SectOrgActionService.cs"), Encoding.UTF8);
            Assert.Contains("pState.RecentActions.Add(pRecord)", action);
            Assert.Contains("DSEventManager.RecordEvent(", action);
            string store = File.ReadAllText(Path.Combine(root, "SectOrgStore.cs"), Encoding.UTF8);
            Assert.Contains("JsonUtility.FromJson<SectOrgState>", store);
            Assert.Contains("SectOrgMigration.Migrate(", store);
            string mgr = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Sect", "SectManager.cs"), Encoding.UTF8);
            int idx = mgr.IndexOf("public static void RunAnnualWorldTick()", StringComparison.Ordinal);
            Assert.True(idx > 0);
            string body = mgr.Substring(idx, Math.Min(600, mgr.Length - idx));
            Assert.Contains("SectOrgService.RunAnnualWorldTick()", body);
            Assert.DoesNotContain("SectEvents.OnAnnualTick()", body);
        }

        [Fact]
        public void FoundingSlotsOnlyLimitFoundingAndWorldSettlementRunsOnce()
        {
            string core = Path.Combine(RepoRoot(), "Code", "Core");
            string pipeline = File.ReadAllText(Path.Combine(core, "AnnualTickManager.Pipeline.cs"));
            string world = File.ReadAllText(Path.Combine(core, "AnnualTickManager.World.cs"));
            Assert.Single(Regex.Matches(pipeline, @"\bAutoFoundSects\(\);").Cast<Match>());
            Assert.Single(Regex.Matches(world, @"\bSectManager\.RunAnnualWorldTick\(\);").Cast<Match>());
            int slots = world.IndexOf("int slots = SectAnnualRules.AutoFoundSlots(", StringComparison.Ordinal);
            int settle = world.IndexOf("SectManager.RunAnnualWorldTick();", StringComparison.Ordinal);
            int commit = world.IndexOf("stats.custom_data.set(settledYearKey, year);", StringComparison.Ordinal);
            Assert.True(slots >= 0 && slots < settle && settle < commit);
            string founding = world.Substring(slots, settle - slots);
            Assert.Contains("if (slots > 0) FoundAvailableSects(slots);", founding);
            Assert.DoesNotContain("return;", founding);
            Assert.Contains("if (foundedCount == slots) break;", world);
        }

        [Fact]
        public void WorldLoadAndSave_UseCommittedSlotAndRestoreLeaderFields()
        {
            string root = Path.Combine(RepoRoot(), "Code");
            string hooks = File.ReadAllText(Path.Combine(root, "Core", "WorldSaveHooks.cs"));
            Assert.Contains("pNewPath != _saveTarget || !__result", hooks);
            Assert.Contains("DimensionRealmManager.WriteDimensions(_savingStats)", hooks);
            Assert.Contains("SectArchivePatcher.Save(folder)", hooks);
            string archive = File.ReadAllText(Path.Combine(root, "Sect", "SectArchivePatcher.cs"));
            Assert.DoesNotContain("archives.Count == 0", archive);
            Assert.DoesNotContain("catch (", archive);
            string manager = File.ReadAllText(Path.Combine(root, "Sect", "SectManager.cs"));
            Assert.Contains("PersistLeader(sect, heir, false)", manager);
            Assert.Contains("SetSectRank(leader, (int)SectRank.Leader)", manager);
            Assert.Contains("SetSectAncestorName(leader, sect.AncestorName)", manager);
            Assert.Contains("SetHeritageGen(m, sect.HeritageGen)", manager);
            Assert.True(manager.IndexOf("OnSectFounded(sect, pFounder", StringComparison.Ordinal) <
                manager.IndexOf("OnMemberJoined(m, sect", StringComparison.Ordinal));
        }

        private static IEnumerable<string> OrgSourceFiles()
        {
            string root = Path.Combine(RepoRoot(), "Code", "Sect", "Org");
            foreach (string f in Directory.GetFiles(root, "*.cs")) yield return f;
            yield return Path.Combine(RepoRoot(), "Code", "Sect", "SectRank.cs");
            yield return Path.Combine(RepoRoot(), "Code", "Sect", "SectManager.cs");
            yield return Path.Combine(RepoRoot(), "Code", "Sect", "SectPromotion.cs");
            foreach (string f in Directory.GetFiles(Path.Combine(RepoRoot(), "Code", "UI"), "AbilityCodexPanel.Org*.cs"))
                yield return f;
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "UI", "UIScale.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("找不到仓库根（Code/UI/UIScale.cs）");
        }
    }
}
#endif
