using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>维度空间文案与接线守卫：事件文案全部走 Locales 的 dim_evt_* 键，代码侧只填参数。</summary>
    public class DimensionRealmCopyTests
    {
        private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string pSource = null)
        {
            if (!string.IsNullOrEmpty(pSource))
            {
                string fromSource = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(pSource) ?? "", "..", ".."));
                if (Directory.Exists(Path.Combine(fromSource, "Locales"))) return fromSource;
            }
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "Locales")) && Directory.Exists(Path.Combine(dir, "Code"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            return null;
        }

        private static Dictionary<string, string> LoadLocale(string pName)
        {
            string path = Path.Combine(RepoRoot(), "Locales", pName);
            using (var doc = JsonDocument.Parse(File.ReadAllText(path)))
            {
                var dict = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.String) dict[prop.Name] = prop.Value.GetString();
                }
                return dict;
            }
        }

        private static HashSet<string> ReferencedEventKeys()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "Dimension");
            var keys = new HashSet<string>(StringComparer.Ordinal);
            var rx = new Regex("dim_evt_[a-z0-9_]+", RegexOptions.Compiled);
            foreach (string file in Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories))
            {
                foreach (Match m in rx.Matches(File.ReadAllText(file))) keys.Add(m.Value);
            }
            return keys;
        }

        [Fact]
        public void Event_Keys_Used_In_Code_Exist_In_Cz_And_En()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var used = ReferencedEventKeys();
            Assert.True(used.Count >= 30, "维度事件 key 数量异常少: " + used.Count);

            var missing = new List<string>();
            foreach (string key in used)
            {
                if (!cz.ContainsKey(key) || string.IsNullOrWhiteSpace(cz[key])) missing.Add("cz:" + key);
                if (!en.ContainsKey(key) || string.IsNullOrWhiteSpace(en[key])) missing.Add("en:" + key);
            }
            Assert.True(missing.Count == 0, "缺少本地化: " + string.Join(", ", missing));
        }

        [Fact]
        public void Event_Keys_Symmetric_Between_Cz_And_En()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var czKeys = new HashSet<string>();
            foreach (string k in cz.Keys) if (k.StartsWith("dim_evt_", StringComparison.Ordinal)) czKeys.Add(k);
            var enKeys = new HashSet<string>();
            foreach (string k in en.Keys) if (k.StartsWith("dim_evt_", StringComparison.Ordinal)) enKeys.Add(k);

            var onlyCz = new List<string>();
            foreach (string k in czKeys) if (!enKeys.Contains(k)) onlyCz.Add(k);
            var onlyEn = new List<string>();
            foreach (string k in enKeys) if (!czKeys.Contains(k)) onlyEn.Add(k);
            Assert.True(onlyCz.Count == 0, "cz 独有: " + string.Join(", ", onlyCz));
            Assert.True(onlyEn.Count == 0, "en 独有: " + string.Join(", ", onlyEn));
        }

        [Fact]
        public void Descriptions_Are_Two_To_Three_Sentences_And_Not_Stub()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var used = ReferencedEventKeys();
            var bad = new List<string>();
            foreach (string key in used)
            {
                if (!key.EndsWith("_desc", StringComparison.Ordinal)) continue;
                string zh = cz.ContainsKey(key) ? cz[key] : "";
                string eng = en.ContainsKey(key) ? en[key] : "";
                if (zh.Length < 24) bad.Add("cz-len:" + key);
                if (eng.Length < 40) bad.Add("en-len:" + key);
                int zhStops = Regex.Matches(zh, "[。！？]").Count;
                int enStops = Regex.Matches(eng, @"[.!?](\s|$)").Count;
                if (zhStops < 2 || zhStops > 3) bad.Add("cz-sentences:" + key + "=" + zhStops);
                if (enStops < 2 || enStops > 3) bad.Add("en-sentences:" + key + "=" + enStops);
            }
            Assert.True(bad.Count == 0, "事件desc句数/长度不合格: " + string.Join(", ", bad));
        }

        [Fact]
        public void Dimension_Copy_Does_Not_Use_Removed_Term_LingLi()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var bad = new List<string>();
            foreach (var kv in cz)
            {
                if (kv.Key.StartsWith("dim_", StringComparison.Ordinal) && kv.Value.Contains("灵力")) bad.Add("cz:" + kv.Key);
            }
            foreach (var kv in en)
            {
                if (kv.Key.StartsWith("dim_", StringComparison.Ordinal) && kv.Value.Contains("灵力")) bad.Add("en:" + kv.Key);
            }
            Assert.True(bad.Count == 0, "维度文案残留禁用术语 灵力: " + string.Join(", ", bad));
        }

        [Fact]
        public void Dimension_Code_Has_No_Inline_Chinese_Notifications()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "Dimension");
            var rx = new Regex("Notify(?:Major|Info)\\s*\\(\\s*\"[^\"]*[\\u4e00-\\u9fff]", RegexOptions.Compiled);
            var bad = new List<string>();
            foreach (string file in Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories))
            {
                string src = File.ReadAllText(file);
                if (rx.IsMatch(src)) bad.Add(Path.GetFileName(file));
            }
            Assert.True(bad.Count == 0, "维度代码仍有内联中文通知: " + string.Join(", ", bad));
        }

        [Fact]
        public void Multiplier_Is_Wired_Into_Annual_Cultivation_And_No_Auto_Admission()
        {
            string root = RepoRoot();
            string qi = File.ReadAllText(Path.Combine(root, "Code", "Core", "EnergyTurbulenceCalculator.cs"));
            Assert.Contains("GetEffectiveCultivationMultiplier", qi);
            Assert.Contains("IsInDimensionSpace(actor)", qi);

            string settle = File.ReadAllText(Path.Combine(root, "Code", "Core", "AnnualTickManager.UnitSettle.cs"));
            Assert.Contains("GetEffectiveCultivationMultiplier", settle);
            Assert.DoesNotContain("RegisterAsInhabitant(actor)", settle);
            Assert.DoesNotContain("currentQi * 1.0f", settle);

            string mgr = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.cs"));
            Assert.Contains("GetEffectiveCultivationMultiplier", mgr);
            Assert.Contains("UnstableYears", mgr);

            string spect = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionSpectacle.cs"));
            Assert.Contains("SpawnRiftAt", spect);
            Assert.Contains("spawnNewUnit", spect);
        }
    }
}