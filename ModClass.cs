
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
            var failedPatches = new System.Collections.Generic.List<string>();
            // 挂接失败必须同时留痕：P3Diag 给调试面板看，DSDebug/BootTrace 给 Player.log 看
            System.Action<string, System.Action> attempt = (label, act) =>
            {
                try { act(); ok++; }
                catch (System.Exception e)
                {
                    failedPatches.Add(label);
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Patch " + label + " 失败: " + e.Message;
                    Code.Core.DSDebug.Warning("[GeneCultivation] 补丁挂接失败: " + label + " -> " + e.Message);
                }
            };
            attempt(nameof(UnitWindow.OnEnable), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(uiw, nameof(UnitWindow.OnEnable)),
                postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), nameof(UI.UnitGeneTabPatches.OnEnable_Postfix))));
            attempt(nameof(UnitWindow.showInfo), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(uiw, nameof(UnitWindow.showInfo)),
                postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), nameof(UI.UnitGeneTabPatches.ShowInfo_Postfix))));
            attempt(nameof(UnitWindow.showStatsRows), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(uiw, nameof(UnitWindow.showStatsRows)),
                postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), nameof(UI.UnitGeneTabPatches.ShowStatsRows_Postfix))));
            attempt(nameof(UnitWindow.OnDisable), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(uiw, nameof(UnitWindow.OnDisable)),
                postfix: new HarmonyLib.HarmonyMethod(typeof(UI.UnitGeneTabPatches), nameof(UI.UnitGeneTabPatches.OnDisable_Postfix))));

            attempt(nameof(GeneEditor.loadGeneButtons), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.loadGeneButtons)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_LoadGeneButtons), nameof(Code.Realm.Genome.GenomeBridge_LoadGeneButtons.Prefix))));
            attempt(nameof(GeneEditor.loadChromosomes), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.loadChromosomes)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_LoadChromosomes), nameof(Code.Realm.Genome.GenomeBridge_LoadChromosomes.Prefix))));
            attempt(nameof(GeneEditor.chromosomeUpdatedEvent), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.chromosomeUpdatedEvent)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_ChromosomeUpdated), nameof(Code.Realm.Genome.GenomeBridge_ChromosomeUpdated.Prefix))));
            attempt(nameof(GeneEditor.showGenes), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.showGenes)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_ShowGenes), nameof(Code.Realm.Genome.GenomeBridge_ShowGenes.Prefix))));
            attempt(nameof(GeneEditor.reloadButtons), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.reloadButtons)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_ReloadButtons), nameof(Code.Realm.Genome.GenomeBridge_ReloadButtons.Prefix))));
            attempt(nameof(GeneEditor.clickGeneAssetAction), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.clickGeneAssetAction)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_ClickGeneAsset), nameof(Code.Realm.Genome.GenomeBridge_ClickGeneAsset.Prefix))));
            attempt(nameof(LocusElement.OnDrop), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(LocusElement), nameof(LocusElement.OnDrop)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_LocusDropGuard), nameof(Code.Realm.Genome.GenomeBridge_LocusDropGuard.Prefix))));
            attempt(nameof(GeneEditor.debugRandomizeGenes), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.debugRandomizeGenes)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_DebugRandomize), nameof(Code.Realm.Genome.GenomeBridge_DebugRandomize.Prefix))));
            attempt(nameof(GeneEditor.debugShuffleGenes), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.debugShuffleGenes)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_DebugShuffle), nameof(Code.Realm.Genome.GenomeBridge_DebugShuffle.Prefix))));

            attempt(nameof(ScrollWindow.clickCloseButton), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(ScrollWindow), nameof(ScrollWindow.clickCloseButton)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_WindowClose), nameof(Code.Realm.Genome.GenomeBridge_WindowClose.Prefix))));
            attempt(nameof(GeneEditor.Update), () => geneHarmony.Patch(
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.Update)),
                prefix: new HarmonyLib.HarmonyMethod(typeof(Code.Realm.Genome.GenomeBridge_Update), nameof(Code.Realm.Genome.GenomeBridge_Update.Prefix))));

            if (failedPatches.Count > 0)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 显式补丁挂接失败数=" + failedPatches.Count + "/15: " + string.Join(",", failedPatches.ToArray()));
            }
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] 显式Patch完成 ok=" + ok + "/15 失败=" + failedPatches.Count +
                (failedPatches.Count > 0 ? " (" + string.Join(",", failedPatches.ToArray()) + ")" : "");
            Code.Core.BootTrace.Step("显式Patch完成 ok=" + ok + "/15 失败=" + failedPatches.Count);

            int bOk = 0;
            var bTargets = new[]
            {
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.loadGeneButtons)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.loadChromosomes)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.chromosomeUpdatedEvent)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.showGenes)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.reloadButtons)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.clickGeneAssetAction)),
                HarmonyLib.AccessTools.Method(typeof(LocusElement), nameof(LocusElement.OnDrop)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.debugRandomizeGenes)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.debugShuffleGenes)),
                HarmonyLib.AccessTools.Method(typeof(GeneEditor), nameof(GeneEditor.Update)),
                HarmonyLib.AccessTools.Method(typeof(ScrollWindow), nameof(ScrollWindow.clickCloseButton)),
            };
            var bNames = new[]
            {
                nameof(GeneEditor.loadGeneButtons), nameof(GeneEditor.loadChromosomes), nameof(GeneEditor.chromosomeUpdatedEvent),
                nameof(GeneEditor.showGenes), nameof(GeneEditor.reloadButtons), nameof(GeneEditor.clickGeneAssetAction), nameof(LocusElement.OnDrop),
                nameof(GeneEditor.debugRandomizeGenes), nameof(GeneEditor.debugShuffleGenes), nameof(GeneEditor.Update),
                nameof(ScrollWindow.clickCloseButton),
            };
            for (int bi = 0; bi < bTargets.Length; bi++)
            {
                try
                {
                    var mi = bTargets[bi];
                    if (mi == null)
                    {
                        Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Bridge目标缺失 " + bNames[bi];
                        Code.Core.DSDebug.Warning("[GeneCultivation] Bridge 复核目标缺失: " + bNames[bi]);
                        continue;
                    }
                    var pi = HarmonyLib.Harmony.GetPatchInfo(mi);
                    if (pi != null && pi.Prefixes != null && pi.Prefixes.Count > 0) bOk++;
                    else
                    {
                        Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Bridge未挂 " + bNames[bi];
                        Code.Core.DSDebug.Warning("[GeneCultivation] Bridge 未挂: " + bNames[bi]);
                    }
                }
                catch (System.Exception __dsEx)
                { Code.Core.DSDebug.Warning("[GeneCultivation] Bridge 复核异常 " + bNames[bi] + ": " + __dsEx.Message); }
            }
            if (bOk < bTargets.Length)
                Code.Core.DSDebug.Warning("[GeneCultivation] Bridge挂载不足: " + bOk + "/" + bTargets.Length);
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] Bridge挂载=" + bOk + "/" + bTargets.Length;
            Code.Core.BootTrace.Step("Bridge挂载 " + bOk + "/" + bTargets.Length);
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

            Code.Disaster.BarrierSavePatcher.Init();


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
            Realm.RealmJudge.ResetRiskFailureLog();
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

            // 新手引导：首次进入世界弹一条简短概览提示（会话内只一次，门规则见 OnboardingGate）。
            try
            {
                if (OnboardingGate.Take(OnboardingGate.KeyFirstWorld))
                {
                    DSNotificationManager.NotifyInfo(UILocalization.Tr(
                        "点开单位查看境界与超能；图鉴查传承，技巧库配招式",
                        "Open a unit to see realm and abilities; codex lists inheritances, library binds techniques"));
                }
            }
            catch (System.Exception __dsEx) { Code.Core.Safe.Report("ModClass", __dsEx); }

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



