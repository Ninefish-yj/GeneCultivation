#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 维度空间 v2 文案与结构守卫：
    /// dim_* / dimension_* 文案三语（cz/en/ch）对齐、2~3 句、无「主宰/灵力」、代码零内联中文；
    /// 结构上不再有全局唯一的 _ownerId/_realmLevel 等单空间字段，改为 _spaces 字典按 owner 索引。
    /// </summary>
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

        private static IEnumerable<string> DimensionAndWindowSources()
        {
            string root = RepoRoot();
            foreach (string f in Directory.GetFiles(Path.Combine(root, "Code", "Dimension"), "*.cs"))
                yield return f;
            string ui = Path.Combine(root, "Code", "UI");
            foreach (string f in Directory.GetFiles(ui, "DimensionRealmWindow*.cs"))
                yield return f;
            string cache = Path.Combine(ui, "DimensionIconCache.cs");
            if (File.Exists(cache)) yield return cache;
        }

        private static HashSet<string> ReferencedDimensionKeys()
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            var rx = new Regex("\"(dim(?:ension)?_[a-z0-9_]+)\"", RegexOptions.Compiled);
            foreach (string file in DimensionAndWindowSources())
            {
                foreach (Match m in rx.Matches(File.ReadAllText(file))) keys.Add(m.Groups[1].Value);
            }
            return keys;
        }

        private static bool IsDimKey(string k)
        {
            return k.StartsWith("dim_", StringComparison.Ordinal) || k.StartsWith("dimension_", StringComparison.Ordinal);
        }

        [Fact]
        public void Dimension_Keys_Used_In_Code_Exist_In_Cz_En_And_Ch()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var ch = LoadLocale("ch.json");
            var used = ReferencedDimensionKeys();
            Assert.True(used.Count >= 50, "维度 key 引用数量异常少: " + used.Count);

            var missing = new List<string>();
            foreach (string key in used)
            {
                if (!cz.ContainsKey(key) || string.IsNullOrWhiteSpace(cz[key])) missing.Add("cz:" + key);
                if (!en.ContainsKey(key) || string.IsNullOrWhiteSpace(en[key])) missing.Add("en:" + key);
                if (!ch.ContainsKey(key) || string.IsNullOrWhiteSpace(ch[key])) missing.Add("ch:" + key);
            }
            Assert.True(missing.Count == 0, "缺少本地化: " + string.Join(", ", missing));
        }

        [Fact]
        public void Dim_Key_Sets_Are_Symmetric_Across_Cz_En_Ch()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var ch = LoadLocale("ch.json");
            var czKeys = new HashSet<string>();
            foreach (string k in cz.Keys) if (IsDimKey(k)) czKeys.Add(k);
            var enKeys = new HashSet<string>();
            foreach (string k in en.Keys) if (IsDimKey(k)) enKeys.Add(k);
            var chKeys = new HashSet<string>();
            foreach (string k in ch.Keys) if (IsDimKey(k)) chKeys.Add(k);
            Assert.True(czKeys.Count >= 150, "dim* key 数量异常: " + czKeys.Count);

            var onlyCz = new List<string>();
            foreach (string k in czKeys) if (!enKeys.Contains(k) || !chKeys.Contains(k)) onlyCz.Add(k);
            var onlyEn = new List<string>();
            foreach (string k in enKeys) if (!czKeys.Contains(k) || !chKeys.Contains(k)) onlyEn.Add(k);
            var onlyCh = new List<string>();
            foreach (string k in chKeys) if (!czKeys.Contains(k) || !enKeys.Contains(k)) onlyCh.Add(k);
            Assert.True(onlyCz.Count == 0, "cz 独有: " + string.Join(", ", onlyCz));
            Assert.True(onlyEn.Count == 0, "en 独有: " + string.Join(", ", onlyEn));
            Assert.True(onlyCh.Count == 0, "ch 独有: " + string.Join(", ", onlyCh));
            Assert.Equal(czKeys.Count, enKeys.Count);
            Assert.Equal(czKeys.Count, chKeys.Count);
        }

        [Fact]
        public void Desc_Copy_Is_Two_To_Three_Sentences_In_All_Three_Languages()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var ch = LoadLocale("ch.json");
            var bad = new List<string>();
            foreach (string key in cz.Keys)
            {
                if (!IsDimKey(key) || !key.EndsWith("_desc", StringComparison.Ordinal)) continue;
                string zh = cz[key];
                string eng = en.ContainsKey(key) ? en[key] : "";
                string trad = ch.ContainsKey(key) ? ch[key] : "";
                if (zh.Length < 20) bad.Add("cz-len:" + key);
                if (eng.Length < 36) bad.Add("en-len:" + key);
                if (trad.Length < 20) bad.Add("ch-len:" + key);
                int czStops = Regex.Matches(zh, "[。！？]").Count;
                int enStops = Regex.Matches(eng, @"[.!?](\s|$)").Count;
                int chStops = Regex.Matches(trad, "[。！？]").Count;
                if (czStops < 2 || czStops > 3) bad.Add("cz-sentences:" + key + "=" + czStops);
                if (enStops < 2 || enStops > 3) bad.Add("en-sentences:" + key + "=" + enStops);
                if (chStops < 2 || chStops > 3) bad.Add("ch-sentences:" + key + "=" + chStops);
            }
            Assert.True(bad.Count == 0, "desc句数/长度不合格: " + string.Join(", ", bad));
        }

        [Fact]
        public void Dim_Copy_Has_No_Overlord_Or_LingLi_Terminology()
        {
            var cz = LoadLocale("cz.json");
            var en = LoadLocale("en.json");
            var ch = LoadLocale("ch.json");
            var bad = new List<string>();
            foreach (var kv in cz)
            {
                if (!IsDimKey(kv.Key)) continue;
                if (kv.Value.Contains("主宰")) bad.Add("cz-主宰:" + kv.Key);
                if (kv.Value.Contains("灵力")) bad.Add("cz-灵力:" + kv.Key);
            }
            foreach (var kv in ch)
            {
                if (!IsDimKey(kv.Key)) continue;
                if (kv.Value.Contains("主宰")) bad.Add("ch-主宰:" + kv.Key);
                if (kv.Value.Contains("灵力")) bad.Add("ch-灵力:" + kv.Key);
            }
            foreach (var kv in en)
            {
                if (!IsDimKey(kv.Key)) continue;
                string low = kv.Value.ToLowerInvariant();
                if (low.Contains("overlord")) bad.Add("en-overlord:" + kv.Key);
                if (low.Contains("sovereign")) bad.Add("en-sovereign:" + kv.Key);
                if (low.Contains("spiritual power")) bad.Add("en-spiritual:" + kv.Key);
            }
            Assert.True(bad.Count == 0, "维度文案残留旧术语: " + string.Join(", ", bad));
        }

        [Fact]
        public void Dimension_Code_Has_No_Inline_Chinese_Notifications_Or_Tr_Text()
        {
            string root = RepoRoot();
            var rx = new Regex("(?:Notify(?:Major|Info|Minor)|UILocalization\\.Tr)\\s*\\(\\s*\"[^\"]*[\\u4e00-\\u9fff]", RegexOptions.Compiled);
            var bad = new List<string>();
            foreach (string file in DimensionAndWindowSources())
            {
                string src = File.ReadAllText(file);
                if (rx.IsMatch(src)) bad.Add(Path.GetFileName(file));
            }
            Assert.True(bad.Count == 0, "维度代码/窗口仍有内联中文通知: " + string.Join(", ", bad));
        }

        [Fact]
        public void Structure_Is_World_Container_Plus_Per_Owner_Spaces_No_Global_Single_Owner_State()
        {
            string root = RepoRoot();
            string mgr = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.cs"));
            string spaces = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.Spaces.cs"));
            string events = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.Events.cs"));
            string persist0 = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.Persistence.cs"));
            string all = mgr + spaces + events + persist0;

            // 多空间字典 + 世界文档层；旧的全局单空间字段与方法必须消失
            Assert.Contains("Dictionary<long, UnitDimensionSpace> _spaces", mgr);
            Assert.Contains("WorldDimensionMeta _world", mgr);
            Assert.DoesNotContain("GetRealmLevel", all);
            Assert.DoesNotContain("GetRealmEnergyStable", all);
            Assert.DoesNotContain("GetTotalCultivationMultiplier()", all);
            Assert.DoesNotContain("_realmLevel", all);
            Assert.DoesNotContain("_realmEnergy", all);
            Assert.DoesNotContain("_realmSize", all);
            Assert.DoesNotContain("_cultivationBonus", all);
            Assert.DoesNotContain("_memberIds", all);
            Assert.DoesNotContain("_bannedIds", all);
            Assert.DoesNotContain("_ownerId", all);
            Assert.DoesNotContain("Sovereign", all);

            // 空间模型：每个 owner 一份，含阶段/等级/能量/居民/封禁/承继等字段
            string models = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionSpaceModels.cs"));
            Assert.Contains("class UnitDimensionSpace", models);
            Assert.Contains("public long OwnerId", models);
            Assert.Contains("public List<long> Residents", models);
            Assert.Contains("public List<long> Banned", models);
            Assert.Contains("public int HeirlessYears", models);
            Assert.Contains("public string OwnerAbilityId", models);
            Assert.Contains("class WorldDimensionMeta", models);
        }

        [Fact]
        public void Structure_Has_SchemaV2_Migration_Stage_Hooks_And_Owner_Death_Rules()
        {
            string root = RepoRoot();
            string mgr = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.cs"));
            string persist = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.Persistence.cs"));
            string spaces = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.Spaces.cs"));
            Assert.Contains("SchemaVersion = DimensionRealmRules.SchemaVersion", persist);
            Assert.Contains("MigrateV1OnLoad", persist);
            Assert.Contains("DimensionSpaceMigration.MigrateV1", persist);
            Assert.Contains("PickMigrationOwner", persist);
            // 开阶/升档/突破钩子与主人陨落处理
            Assert.Contains("OnActorBreakthrough", spaces);
            Assert.Contains("SyncStageForActor", spaces);
            Assert.Contains("ProcessOwnership", spaces);
            Assert.Contains("InheritSpace", spaces);
            Assert.Contains("CollapseSpace", spaces);
            Assert.Contains("dim_evt_embryo_open_title", spaces);
            Assert.Contains("dim_evt_projection_open_title", spaces);
            Assert.Contains("dim_evt_solidified_open_title", spaces);

            string events = File.ReadAllText(Path.Combine(root, "Code", "Realm", "RealmEvents.cs"));
            string flow = File.ReadAllText(Path.Combine(root, "Code", "Realm", "RealmJudge.BreakthroughFlow.cs"));
            Assert.True(events.Contains("OnActorBreakthrough") || flow.Contains("OnActorBreakthrough"), "11/12/13 阶突破必须接入 OnActorBreakthrough");
            Assert.Contains("OnActorBreakthrough", events);
            Assert.Contains("OnActorBreakthrough", flow);

            // 低阶被排斥的语义保留：写明被哪个空间排斥
            string all = mgr + spaces + events;
            Assert.Contains("dim_evt_expel_desc", mgr);
            Assert.Contains("HandleTierSuppression", mgr);
        }

        [Fact]
        public void Multiplier_Is_Per_Actor_And_Wired_Into_Annual_Cultivation()
        {
            string root = RepoRoot();
            string qi = File.ReadAllText(Path.Combine(root, "Code", "Core", "EnergyTurbulenceCalculator.cs"));
            Assert.Contains("GetEffectiveCultivationMultiplier(actor)", qi);
            Assert.Contains("IsInDimensionSpace(actor)", qi);

            string settle = File.ReadAllText(Path.Combine(root, "Code", "Core", "AnnualTickManager.UnitSettle.cs"));
            Assert.Contains("GetEffectiveCultivationMultiplier(actor)", settle);
            Assert.Contains("HandleTierSuppression(actor)", settle);
            Assert.DoesNotContain("RegisterAsInhabitant(actor)", settle);
            Assert.DoesNotContain("ds_cultivating", settle);

            string mgr = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.cs"));
            Assert.Contains("GetEffectiveCultivationMultiplier(Actor pActor)", mgr);
            Assert.Contains("FindSpaceOfActor(pActor)", mgr);

            string spect = File.ReadAllText(Path.Combine(root, "Code", "Dimension", "DimensionSpectacle.cs"));
            Assert.Contains("SpawnRiftAt", spect);
            Assert.Contains("spawnNewUnit", spect);
            Assert.Contains("PlayStageOpen", spect);
        }

        [Fact]
        public void Dimension_Code_Has_No_Stage_Sovereign_Fx_Names()
        {
            string root = RepoRoot();
            string fx = File.ReadAllText(Path.Combine(root, "Code", "Core", "FxBridge.cs"));
            Assert.DoesNotContain("DimensionSovereignFx", fx);
            Assert.DoesNotContain("DimensionSovereignVacantFx", fx);
            Assert.Contains("DimensionStageOpenFx", fx);
            string dp = File.ReadAllText(Path.Combine(root, "Code", "Combat", "Fx", "Effects", "DimensionSpectacleFx.cs"));
            Assert.DoesNotContain("Sovereign", dp);
            Assert.DoesNotContain("主宰", dp);
        }
    }
}
#endif
