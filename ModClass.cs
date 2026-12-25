
using System;
using NeoModLoader.api;
using UnityEngine;
using HarmonyLib;
using Code.Core;
using Code.Disaster;
using Code.Dimension;
using Code.Events;
using Code.Sect;
using Code.Traits;
using Code.UI;

namespace Code
{
    public class ModClass : BasicMod<ModClass>
    {
        private static DebugPanel _debugPanel;
        private static AbilityCodexPanel _divinePanel;
        private static Code.UI.PactCodexWindow _pactCodexPanel;
        private static AnnualTickDriver _tickDriver;
        private static Harmony _harmony;

        public static void ResetAnnualTickTracker()
        {
            if (_tickDriver != null)
            {
                _tickDriver.ResetTracker();
            }
        }
        protected override void OnModLoad()
        {
            Code.Core.BootTrace.Step("Step0 OnModLoad 进入" + (Code.Core.BootTrace.SafeMode ? "（SAFE_MODE）" : ""));
            Data.ActorDataAccessor.Init();
            Code.Core.BootTrace.Step("Step1 ActorDataAccessor");

            Core.DSConfigManager.LoadConfig();
            Code.Core.BootTrace.Step("Step2 LoadConfig");

            Code.UI.UILocalization.SyncLanguage();
            Code.Core.BootTrace.Step("Step2.1 SyncLanguage " + Code.UI.UILocalization.CurrentLanguage);

            LoadCultivationConfig();

            TraitManager.RegisterAllTraits();
            Code.Core.BootTrace.Step("Step3 RegisterAllTraits");


            _harmony = new Harmony("GeneCultivation");
            if (!Code.Core.BootTrace.SafeMode) try { _harmony.PatchAll(); }
            catch (System.Exception patchEx)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] PatchAll 异常（已跳过，模组继续加载）: " + patchEx.Message);
            }
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] PatchAll完成";
            Code.Core.BootTrace.Step("Step4 PatchAll完成");

            if (!Code.Core.BootTrace.SafeMode)
            {
            var uiw = typeof(UnitWindow);
            var geneHarmony = _harmony;
            int ok = 0;
            try
            {
                geneHarmony.Patch(HarmonyLib.AccessTools.Method(uiw, "OnEnable"),
                    postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), "OnEnable_Postfix"));
                ok++;
            }
            catch (System.Exception e) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch OnEnable 失败: " + e.Message; }
            try
            {
                geneHarmony.Patch(HarmonyLib.AccessTools.Method(uiw, "showInfo"),
                    postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), "ShowInfo_Postfix"));
                ok++;
            }
            catch (System.Exception e) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch showInfo 失败: " + e.Message; }
            try
            {
                geneHarmony.Patch(HarmonyLib.AccessTools.Method(uiw, "showStatsRows"),
                    postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), "ShowStatsRows_Postfix"));
                ok++;
            }
            catch (System.Exception e) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch showStatsRows 失败: " + e.Message; }
            try
            {
                geneHarmony.Patch(HarmonyLib.AccessTools.Method(uiw, "OnDisable"),
                    postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), "OnDisable_Postfix"));
                ok++;
            }
            catch (System.Exception e) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch OnDisable 失败: " + e.Message; }
            var bridge = new[]
            {
                new object[] { "loadGeneButtons", "Code.Realm.Genome.GenomeBridge_LoadGeneButtons" },
                new object[] { "loadChromosomes", "Code.Realm.Genome.GenomeBridge_LoadChromosomes" },
                new object[] { "chromosomeUpdatedEvent", "Code.Realm.Genome.GenomeBridge_ChromosomeUpdated" },
                new object[] { "showGenes", "Code.Realm.Genome.GenomeBridge_ShowGenes" },
                new object[] { "reloadButtons", "Code.Realm.Genome.GenomeBridge_ReloadButtons" },
                new object[] { "clickGeneAssetAction", "Code.Realm.Genome.GenomeBridge_ClickGeneAsset" },
                new object[] { "debugRandomizeGenes", "Code.Realm.Genome.GenomeBridge_DebugRandomize" },
                new object[] { "debugShuffleGenes", "Code.Realm.Genome.GenomeBridge_DebugShuffle" },
            };
            foreach (var e in bridge)
            {
                try
                {
                    var targetType = typeof(GeneEditor);
                    var patchType = System.Type.GetType((string)e[1]);
                    if (patchType == null) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 缺补丁类 " + e[1]; continue; }
                    geneHarmony.Patch(HarmonyLib.AccessTools.Method(targetType, (string)e[0]),
                        prefix: new HarmonyLib.HarmonyMethod(patchType, "Prefix"));
                    ok++;
                }
                catch (System.Exception ex) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch " + e[0] + " 失败: " + ex.Message; }
            }
            try
            {
                geneHarmony.Patch(HarmonyLib.AccessTools.Method(typeof(ScrollWindow), "clickCloseButton"),
                    prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_WindowClose), "Prefix"));
                ok++;
            }
            catch (System.Exception e) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch clickCloseButton 失败: " + e.Message; }
            try
            {
                geneHarmony.Patch(HarmonyLib.AccessTools.Method(typeof(GeneEditor), "Update"),
                    prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_Update), "Prefix"));
                ok++;
            }
            catch (System.Exception e) { Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch Update 失败: " + e.Message; }
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 显式Patch完成 ok=" + ok + "/14";

            int bOk = 0;
            var bTargets = new[] {
                new object[] { typeof(GeneEditor), "loadGeneButtons" },
                new object[] { typeof(GeneEditor), "loadChromosomes" },
                new object[] { typeof(GeneEditor), "chromosomeUpdatedEvent" },
                new object[] { typeof(GeneEditor), "showGenes" },
                new object[] { typeof(GeneEditor), "reloadButtons" },
                new object[] { typeof(GeneEditor), "clickGeneAssetAction" },
                new object[] { typeof(GeneEditor), "debugRandomizeGenes" },
                new object[] { typeof(GeneEditor), "debugShuffleGenes" },
                new object[] { typeof(GeneEditor), "Update" },
                new object[] { typeof(ScrollWindow), "clickCloseButton" },
            };
            foreach (var e in bTargets)
            {
                try
                {
                    var mi = HarmonyLib.AccessTools.Method((System.Type)e[0], (string)e[1]);
                    if (mi == null) continue;
                    var pi = HarmonyLib.Harmony.GetPatchInfo(mi);
                    if (pi != null && pi.Prefixes != null && pi.Prefixes.Count > 0) bOk++;
                    else Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Bridge未挂 " + e[1];
                }
                catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            }
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Bridge挂载=" + bOk + "/10";
            Code.Core.BootTrace.Step("Bridge挂载 " + bOk + "/10");
            }


            try { Code.Compat.ZergMutationLocaleFix.Apply(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            try { Code.UI.UnitGeneTab.EnsureTooltipKey(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }

            UI.InputBlocker.Patch();
            Code.Core.BootTrace.Step("Step7 InputBlocker.Patch");

            GameObject uiObj = new GameObject("[GeneCultivation] DebugPanel");
            UnityEngine.Object.DontDestroyOnLoad(uiObj);
            _debugPanel = uiObj.AddComponent<DebugPanel>();

            GameObject divineObj = new GameObject("[GeneCultivation] DivineLibrary");
            UnityEngine.Object.DontDestroyOnLoad(divineObj);
            _divinePanel = divineObj.AddComponent<AbilityCodexPanel>();

            GameObject pactObj = new GameObject("[GeneCultivation] PactCodex");
            UnityEngine.Object.DontDestroyOnLoad(pactObj);
            _pactCodexPanel = pactObj.AddComponent<Code.UI.PactCodexWindow>();

            GameObject tickObj = new GameObject("[GeneCultivation] AnnualTickDriver");
            UnityEngine.Object.DontDestroyOnLoad(tickObj);
            _tickDriver = tickObj.AddComponent<AnnualTickDriver>();

            GameObject protoObj = new GameObject("[GeneCultivation] GenomeEditorToggler");
            UnityEngine.Object.DontDestroyOnLoad(protoObj);
            protoObj.AddComponent<Code.Realm.Genome.GenomeEditorToggler>();

            GameObject techObj = new GameObject("[GeneCultivation] TechniqueBar");
            UnityEngine.Object.DontDestroyOnLoad(techObj);
            techObj.AddComponent<Code.UI.TechniqueBar>();
            techObj.AddComponent<Code.UI.CultivationStatusBar>();

            Realm.RealmEvents.Init();
            Realm.RealmFeatures.Init();

            UI.AbilityCodexPowerTab.Register(_divinePanel, _debugPanel);

            EventHooks.Init();

            SectManager.Init();
            DisasterManager.Init();
            Code.Dimension.DimensionRealmManager.Init();
            Code.Realm.VanillaInteractionManager.Init();

            // 装配虚空裂隙表现层：内容层（灾变）只描述"在哪、多大"，帧书演出挂到 FxBridge。
            // 唯一接线点——漏了不会崩，但裂隙会只剩数据没有画面。
            try { Code.Combat.Fx.VoidRiftFx.Register(); }
            catch (System.Exception regEx) { Code.Core.DSDebug.Warning("[GeneCultivation] 裂隙演出装配失败: " + regEx.Message); }

            // 装配维度空间奇观演出：内容层（Code/Dimension）只报坐标与事件，像素表演挂到 FxBridge。
            try { Code.Combat.Fx.DimensionSpectacleFx.Register(); }
            catch (System.Exception regEx2) { Code.Core.DSDebug.Warning("[GeneCultivation] 维度奇观演出装配失败: " + regEx2.Message); }

            Code.Realm.EraBridge.Init();
            Code.Realm.RealmJudge.RegisterTranscendentEra();

            Core.DSStatusAsset.Init();

            Realm.TranscendentSpeciesSystem.RegisterTraits();

            Realm.GeneGraphManager.Init();

            Code.Realm.TrueGodManager.Init();

            Core.DSHistoryManager.Init();
            Core.DSNotificationManager.Init();

            Code.Realm.PioneerSavePatcher.Init();

            Code.Sect.SectArchivePatcher.Init();


            DSEventManager.Init();

            try
            {
                var worldLoadedField = typeof(MapBox).GetField("on_world_loaded",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                if (worldLoadedField != null)
                {
                    var handler = (System.Action)worldLoadedField.GetValue(null);
                    handler += OnWorldLoaded;
                    worldLoadedField.SetValue(null, handler);
                    DSDebug.Verbose("[基因修炼] 世界加载事件监听已挂载");
                }
                else
                {
                    DSDebug.Verbose("[基因修炼] 未找到on_world_loaded字段，使用轮询实现");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[基因修炼] 挂载世界加载事件失败: " + e.Message);
            }


            LogInfo("[基因修炼] 模组加载完成");

            try
            {
                Application.logMessageReceived += OnLogReceived;
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[基因修炼] 挂载全局错误日志失败: " + e.Message);
            }
        }

        private static void OnLogReceived(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception)
            {
                try
                {
                    if (condition.Contains("GeneCultivation") || condition.Contains("Code.") || stackTrace.Contains("Code."))
                    {
                        string logLine = $"[{System.DateTime.Now:HH:mm:ss.fff}] [{type}] {condition}\n{stackTrace}\n\n";
                        string modDir = System.IO.Path.Combine(Application.persistentDataPath, "GeneCultivation");
                        if (!System.IO.Directory.Exists(modDir)) System.IO.Directory.CreateDirectory(modDir);
                        string logPath = System.IO.Path.Combine(modDir, "error_log.txt");
                        System.IO.File.AppendAllText(logPath, logLine);
                    }
                }
                catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            }
        }

        private void OnWorldLoaded()
        {
            AnnualTickManager.ResetYearTracker();
            if (_tickDriver != null) _tickDriver.ResetTracker();
            Realm.RealmJudge.ResetPioneers();
            Realm.RealmJudge.ResetEras();
            SectManager.Init();
            DisasterManager.Init();
            Code.Dimension.DimensionRealmManager.Init();
            Code.Dimension.DimensionRealmManager.RebuildInhabitants();
            Realm.RealmJudge.RebuildTierCountCache();

            Realm.RealmJudge.TrimTierOverflow();
            try { Code.Realm.Genome.GeneLibraryRegistrar.EnsureRegistered(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            try { Code.Realm.TrueGodManager.RepairBrokenWorldObjects(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            try { Code.Realm.TitleSuffixManager.SanitizeStoredNames(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            try { Code.Realm.TitleSuffixManager.SanitizeSubspeciesNames(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            try { Code.Realm.TrueGodManager.ReleaseOrphanDivineNames(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            try { Code.Realm.TrueGodManager.MigrateOvergodRecordsToSanctuary(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            DSDebug.Verbose("[基因修炼] 世界加载完成");
        }

        private void LoadCultivationConfig()
        {
            try
            {
                var config = GetConfig();
                if (config == null) return;

                var defaultSection = config["ConfigGeneCultivation"];
                if (defaultSection == null) return;

                var rateItem = defaultSection["CultivationRateMultiplier"];
                if (rateItem != null && float.TryParse(rateItem.GetValue() as string, out float rate))
                {
                    CultivationConfig.CultivationRateMultiplier = Mathf.Clamp(rate, 0.1f, 100f);
                }

                try
                {
                    System.Action<string, float, float, float> fixRange = (id, min, max, def) =>
                    {
                        var item = defaultSection[id];
                        if (item == null) return;
                        bool stale = item.MaxFloatVal <= 1f && max > 1f;
                        item.SetFloatRange(min, max);
                        if (stale) item.SetValue(def, false);
                    };
                    fixRange("UiFontScale", 1f, GeneCultivationConfig.MaxFontScale, 1f);
                    fixRange("CultivationRateMultiplier", 0.5f, 10f, 3f);
                    fixRange("MaxAwakenedRatio", 0f, 1f, 0.1f);
                    DSDebug.Verbose("[基因修炼] 配置滑块范围已按代码口径校准（修旧缓存 0..1 问题）");
                }
                catch (System.Exception fx)
                {
                    DSDebug.Warning("[基因修炼] 配置滑块范围校准失败: " + fx.Message);
                }
                GeneCultivationConfig.UiFontScale = Mathf.Clamp(
                    GeneCultivationConfig.UiFontScale, 1f, GeneCultivationConfig.MaxFontScale);

            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[基因修炼] 配置加载失败: " + e.Message);
            }
        }
    }
}



