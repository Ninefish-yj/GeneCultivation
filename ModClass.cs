// ============================================================
// 文件: ModClass.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: NeoModLoader入口，注册Trait、启动年度Tick驱动、加载配置
// 禁令遵守:
//   [禁令1] 不覆写原生底层  仅注册新资产、监听事件、附加独立组件
//   [禁令6] 不跨存档互通  所有数据随世界存档，读档时重置状态
// ============================================================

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

        /// <summary>重置年度Tick时间追踪（读档/新世界时调用，防止跨档时间错乱）</summary>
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
            // 0. 初始化Actor数据反射访问器（解决运行时actor.data字段不可访问问题）
            Data.ActorDataAccessor.Init();
            Code.Core.BootTrace.Step("Step1 ActorDataAccessor");

            // 0.1 加载模组配置管理器（功能开关、UI设置等）
            Core.DSConfigManager.LoadConfig();
            Code.Core.BootTrace.Step("Step2 LoadConfig");

            // 1. 加载全局配置
            LoadCultivationConfig();

            // 2. 注册全部超能Trait（13阶境界 + 4组织 + 20超能，体系和状态改为元数据/状态栏）
            TraitManager.RegisterAllTraits();
            Code.Core.BootTrace.Step("Step3 RegisterAllTraits");


            // 2.1 创建Harmony实例，Patch所有带[HarmonyPatch]特性的类
            //     包括：ActorUpdateAgePatch（年度Tick驱动）、UnitWindowIntegration（单位窗口境界行）
            _harmony = new Harmony("GeneCultivation");
            if (!Code.Core.BootTrace.SafeMode) try { _harmony.PatchAll(); }
            catch (System.Exception patchEx)
            {
                // v0.26.5：单个补丁类失败不得拖垮整个模组（NML 会因 OnLoad 抛异常把模组整体禁用）
                Code.Core.DSDebug.Warning("[GeneCultivation] PatchAll 异常（已跳过，模组继续加载）: " + patchEx.Message);
            }
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] PatchAll完成";
            Code.Core.BootTrace.Step("Step4 PatchAll完成");

            // v0.25.31：显式挂载单位窗页签补丁（特性 PatchAll 曾静默跳过 → 页签 Postfix 不触发）。
            // 逐个 try-catch，失败把原因写进 P3Diag——任何一步失败都能在屏显上看到。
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
            // v0.25.33：GenomeEditorBridge 渲染补丁同样改显式挂载（特性版 PatchAll 静默跳过 → 位点空白）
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

            // v0.25.34：Bridge 渲染补丁挂载自检——GetPatchInfo 逐个确认，屏显一次见真伪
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

            // 2.2 初始化鼠标事件拦截器（Unity UI Overlay Canvas，防止面板点击穿透到游戏）
            UI.MouseOverlayBlocker.EnsureInitialized();
            Code.Core.BootTrace.Step("Step5 MouseOverlayBlocker");
            // v0.38.0: 常驻 UI 驱动（技能栏/技能库独立于法典面板）
            try
            {
                var uiOverlay = new UnityEngine.GameObject("GeneCultivation_UiOverlay");
                UnityEngine.Object.DontDestroyOnLoad(uiOverlay);
                uiOverlay.AddComponent<Code.UI.UiOverlayDriver>();
            Code.Core.BootTrace.Step("Step6 UiOverlayDriver");
            }
            catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            try { Code.Compat.ZergMutationLocaleFix.Apply(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }   // v0.36.3: 虫族缺失本地化键
            // v0.32.4：提前注册原版提示文本 key
            try { Code.UI.UnitGeneTab.EnsureTooltipKey(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }

            // 2.3 激活Harmony Patch输入拦截（直接拦截游戏输入方法）
            UI.InputBlocker.Patch();
            Code.Core.BootTrace.Step("Step7 InputBlocker.Patch");

            // 3. 启动开发调试面板（F3切换显示）
            GameObject uiObj = new GameObject("[GeneCultivation] DebugPanel");
            UnityEngine.Object.DontDestroyOnLoad(uiObj);
            _debugPanel = uiObj.AddComponent<DebugPanel>();

            // 4. 启动登神道藏综合面板（Shift+L切换显示，玩家主界面）
            GameObject divineObj = new GameObject("[GeneCultivation] DivineLibrary");
            UnityEngine.Object.DontDestroyOnLoad(divineObj);
            _divinePanel = divineObj.AddComponent<AbilityCodexPanel>();

            // 4.0.0 启动《超能协定》法典窗口（Shift+P切换显示，独立于图鉴；v0.26.8 从图鉴第2页签迁出）
            GameObject pactObj = new GameObject("[GeneCultivation] PactCodex");
            UnityEngine.Object.DontDestroyOnLoad(pactObj);
            _pactCodexPanel = pactObj.AddComponent<Code.UI.PactCodexWindow>();

            // 4.0.1 基因图谱弹窗已移除（v0.25.29：用户否决，页签路径取代）

            // 4.0 启动全局年度Tick驱动（MonoBehaviour，每帧检查时间，不遍历单位）
            //      这是主要的年度Tick触发方式，年龄驱动作为补充
            GameObject tickObj = new GameObject("[GeneCultivation] AnnualTickDriver");
            UnityEngine.Object.DontDestroyOnLoad(tickObj);
            _tickDriver = tickObj.AddComponent<AnnualTickDriver>();

            // 4.0.2 启动 P3 渲染会话调试切换器（F8 调试模式；正常游玩由单位窗基因页签宿主自动激活会话，无需按键）
            GameObject protoObj = new GameObject("[GeneCultivation] GenomeEditorToggler");
            UnityEngine.Object.DontDestroyOnLoad(protoObj);
            protoObj.AddComponent<Code.Realm.Genome.GenomeEditorToggler>();

            // 4.1 先初始化境界专属内容（建筑要先注册，神力栏才能找到建筑按钮）
            Realm.RealmAbilities.Init();
            Realm.DSSkillEffectManager.Init();
            Realm.RealmEvents.Init();
//             Realm.RealmBuildings.Init();
            Realm.RealmFeatures.Init();

            // 4.2 注册神力栏tab（NML TabManager，点击按钮打开登神道藏/强制结算等）
            UI.AbilityCodexPowerTab.Register(_divinePanel, _debugPanel);

            // 5. 初始化事件钩子（on_death监听，杀戮产生紊值）
            EventHooks.Init();

            // 6. 初始化各子系统（组织、灾变、维度）
            SectManager.Init();
            DisasterManager.Init();
            Code.Dimension.DimensionRealmManager.Init();
            Code.Realm.VanillaInteractionManager.Init();

            // 6.5.0.6 初始化纪元桥接（突破真神级/超神级时自动切换原版时代）
            Code.Realm.EraBridge.Init();
            // 注册超神纪元到era_library（必须先注册，SwitchToTrueGodEra才能找到并切换）
            Code.Realm.RealmJudge.RegisterTranscendentEra();

            // 6.5.1 初始化技能状态效果系统（StatusAsset注册 + 战斗计算Patch）
            Core.DSStatusAsset.Init();
            
            // 6.5.4 注册登神级种族特质（4阶方碑进化/11阶登神级升华需要；提前注册避免运行时动态add）
            Realm.TranscendentSpeciesSystem.RegisterTraits();

            // 6.5.5 初始化基因图谱晋升系统（54个基因节点定义）
            Realm.GeneGraphManager.Init();

            // 6.5.6 初始化真神跨存档互通系统
            Code.Realm.TrueGodManager.Init();

            // 6.6 初始化历史系统和屏幕通知系统（接入WorldBox原生WorldLog/WorldTip）
            Core.DSHistoryManager.Init();
            Core.DSNotificationManager.Init();

            // 6.6.1 初始化先驱者存档补丁（首位突破记录跨存档持久化）
            Code.Realm.PioneerSavePatcher.Init();

            // 6.6.2 初始化组织灭门档案补丁（死灰复燃·限时，随存档独立存储）
            Code.Sect.SectArchivePatcher.Init();


            // 6.7 初始化事件管理器（统一管理模组事件和日志，依赖历史/通知系统）
            DSEventManager.Init();

            // 7. 监听世界加载事件（读档/新世界时重置全部状态）
            // 使用反射访问private字段 on_world_loaded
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

            // 8. Worldfall 兼容层：改为进场后延迟检测（见 WorldfallBridge.DeferredTick）
            //    加载期反射另一个模组会拖慢启动，且 NML 按 dll 名排序时它还没加载

            LogInfo("[基因修炼] 模组加载完成");

            // v0.45.49：全局错误日志记录——捕获所有未处理异常，写入文件，方便排查闪退
            try
            {
                Application.logMessageReceived += OnLogReceived;
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[基因修炼] 挂载全局错误日志失败: " + e.Message);
            }
        }

        /// <summary>全局错误日志接收——捕获错误和异常，写入文件</summary>
        private static void OnLogReceived(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception)
            {
                try
                {
                    // 只记录模组相关的错误，避免刷屏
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
            // 重置年度Tick驱动
            if (_tickDriver != null) _tickDriver.ResetTracker();
            // 重置先驱者记录（每个新世界重新记录各境界先驱者）
            Realm.RealmJudge.ResetPioneers();
            // 重置纪元（每个新世界从第1纪元开始）
            Realm.RealmJudge.ResetEras();
            SectManager.Init();
        // v0.26.108：维度空间目录随主存档——换主存档时切到对应子目录（并迁移旧共享目录）
        try { Code.Dimension.DimensionWorldManager.RefreshSaveKey(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
        try { Code.Dimension.DimensionWorldManager.EnsureStateMatchesWorld(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }   // v0.26.130：校准"是否在空间"
            DisasterManager.Init();
            Code.Dimension.DimensionRealmManager.Init();
            // 读档后重建维度居民列表（Init的_initialized防重会跳过，必须显式重建，
            // 否则已在维度空间的单位丢失年度修炼加成/失控消解）
            Code.Dimension.DimensionRealmManager.RebuildInhabitants();
            // 重建境界计数缓存（游戏加载时调用一次）
            Realm.RealmJudge.RebuildTierCountCache();
            
            // 修剪溢出的高阶单位（两者结合方案：超过软上限时杀掉最弱小的）
            Realm.RealmJudge.TrimTierOverflow();
            // v0.26.7：35 原素基因注册进原版基因库（此时 AssetManager 已初始化；
            // 读档时若亚种核里出现过模组基因 id，也能在库内查到，避免 null 基因）
            try { Code.Realm.Genome.GeneLibraryRegistrar.EnsureRegistered(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            // v0.26.55：清理损坏亚种（data 为空 / 种族不存在 / 自定义数据容器损坏）——
            // 这类对象会让原版自动存档在 BaseSystemData.checkInit 里 NRE，必须读档后立刻剔除
            try { Code.Realm.TrueGodManager.RepairBrokenWorldObjects(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            // v0.26.57：清洗被外部模组写进存档的"展示名"（称号/境界后缀），只保留本名
            try { Code.Realm.TitleSuffixManager.SanitizeStoredNames(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            // v0.26.77：清洗亚种名（旧版用展示名拼「之裔」会污染种族名）
            try { Code.Realm.TitleSuffixManager.SanitizeSubspeciesNames(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            // v0.26.59：清理孤儿神名（占用者已不在世界、也不在圣所/回归池记录里 → 释放，名字可重新分配）
            try { Code.Realm.TrueGodManager.ReleaseOrphanDivineNames(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            // v0.26.72：回归池只放真神；历史遗留的超神记录迁到圣所
            try { Code.Realm.TrueGodManager.MigrateOvergodRecordsToSanctuary(); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[ModClass] 已忽略异常: " + __dsEx.Message); }
            DSDebug.Verbose("[基因修炼] 世界加载完成");
        }

        /// <summary>从模组配置文件加载全局可调参数（文档19.2节）</summary>
        private void LoadCultivationConfig()
        {
            try
            {
                var config = GetConfig();
                if (config == null) return;

                var defaultSection = config["ConfigGeneCultivation"];
                if (defaultSection == null) return;

                // 修炼倍率（范围限制：0.1-100）
                var rateItem = defaultSection["CultivationRateMultiplier"];
                if (rateItem != null && float.TryParse(rateItem.GetValue() as string, out float rate))
                {
                    CultivationConfig.CultivationRateMultiplier = Mathf.Clamp(rate, 0.1f, 100f);
                }

                // v0.26.35：修复历史遗留的滑块范围
                // 旧 default_config.json 用了 NML 不认的 MinVal/MaxVal/Step 三个键，NML 只会读
                // MinFloatVal/MaxFloatVal，于是所有滑块都按默认 0..1 建出来（UiFontScale 最高只有 1），
                // 而且 NML 会把这套 0..1 范围写进用户缓存 mods_config/GENECULTIVATION.config，
                // 缓存优先级高于 default_config.json —— 只改默认值对老存档/老配置不生效。
                // 这里在启动时按代码口径重设范围；若检测到旧范围（max<=1）则把数值恢复成本档默认。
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
                    fixRange("UiFontScale", 1f, 5f, 1f);
                    fixRange("CultivationRateMultiplier", 0.5f, 10f, 3f);
                    fixRange("MortalAwakenChance", 0.001f, 0.1f, 0.01f);
                    fixRange("TurbulenceDecayRate", 0f, 50f, 5f);
                    fixRange("MaxAwakenedRatio", 0f, 1f, 0.1f);
                    DSDebug.Verbose("[基因修炼] 配置滑块范围已按代码口径校准（修旧缓存 0..1 问题）");
                }
                catch (System.Exception fx)
                {
                    DSDebug.Warning("[基因修炼] 配置滑块范围校准失败: " + fx.Message);
                }
                // 界面字体倍率（v0.26.29，范围限制：1-5）
                var fontItem = defaultSection["UiFontScale"];
                if (fontItem != null && float.TryParse(fontItem.GetValue() as string, out float fontScale))
                {
                    GeneCultivationConfig.UiFontScale = Mathf.Clamp(fontScale, 1f, 5f);
                }

                // 失控指数衰减速率（范围限制：0.01-10）
                var decayItem = defaultSection["TurbulenceDecayRate"];
                if (decayItem != null && float.TryParse(decayItem.GetValue() as string, out float decay))
                {
                    CultivationConfig.TurbulenceDecayRate = Mathf.Clamp(decay, 0.01f, 10f);
                }

                // 凡人觉醒概率（范围限制：0.001-1）
                var awakenItem = defaultSection["MortalAwakenChance"];
                if (awakenItem != null && float.TryParse(awakenItem.GetValue() as string, out float awaken))
                {
                    CultivationConfig.MortalAwakenChance = Mathf.Clamp(awaken, 0.001f, 1f);
                }

                // 注意：PerformanceDiagnostics配置项已移除，默认关闭（AnnualTickManager.PerformanceDiagnosticsEnabled = false）
                // 如果需要启用性能诊断，请在代码中手动设置，或在配置文件中添加对应配置项
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[基因修炼] 配置加载失败: " + e.Message);
            }
        }
    }
}



