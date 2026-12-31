#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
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

        private static IEnumerable<string> OrgSourceFiles()
        {
            string root = Path.Combine(RepoRoot(), "Code", "Sect", "Org");
            foreach (string f in Directory.GetFiles(root, "*.cs")) yield return f;
            yield return Path.Combine(RepoRoot(), "Code", "Sect", "SectRank.cs");
            yield return Path.Combine(RepoRoot(), "Code", "Sect", "SectManager.cs");
            yield return Path.Combine(RepoRoot(), "Code", "Sect", "SectPromotion.cs");
            yield return Path.Combine(RepoRoot(), "Code", "UI", "AbilityCodexPanel.OrgPanel.cs");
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
