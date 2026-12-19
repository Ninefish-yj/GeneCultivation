
using System;
using System.Collections.Generic;
using System.Text;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;

namespace Code.UI
{
    public partial class DebugPanel : MonoBehaviour
    {
        private enum Tab { SystemStatus, DebugTools, ActorDebug, GlobalData }

        private bool _visible = false;
        private bool _cfgPerfPanel = false;
        private Rect _windowRect = new Rect(20, 20, 520f, 500f);
        private Tab _currentTab = Tab.SystemStatus;

        private Vector2 _scroll = Vector2.zero;
        private Actor _debugActor = null;
        private List<Actor> _actorListCache = new List<Actor>();
        private bool _actorListDirty = true;
        private Vector2 _actorListScroll = Vector2.zero;
        private string _morphAssetId = "fire_elemental";
        private string _statusMessage = "";
        private float _statusTimer = 0f;

        private float _fpsTimer = 0f;
        private int _fpsCounter = 0;
        private float _currentFps = 0f;

        private static readonly string[] TabNames = { UILocalization.Get("debug_tab_system"), UILocalization.Get("debug_tab_tools"), UILocalization.Get("debug_tab_actor"), UILocalization.Get("debug_tab_global") };

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3))
                _visible = !_visible;

            bool cfg = GeneCultivationConfig.ShowPerfPanel;
            if (cfg != _cfgPerfPanel)
            {
                _cfgPerfPanel = cfg;
                _visible = cfg;
            }

            if (_statusTimer > 0f)
            {
                _statusTimer -= Time.deltaTime;
                if (_statusTimer <= 0f) _statusMessage = "";
            }

            _fpsCounter++;
            _fpsTimer += Time.deltaTime;
            if (_fpsTimer >= 1f)
            {
                _currentFps = _fpsCounter / _fpsTimer;
                _fpsCounter = 0;
                _fpsTimer = 0f;
            }
        }

        private void OnGUI()
        {
            long perfT0 = Code.Core.PerfMeter.Begin();
            try { OnGUICore(); }
            finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
        }

        private void OnGUICore()
        {
            Code.UI.DSUIScroll.CloseAll();
            try
            {
                if (GeneCultivationConfig.EnableVerboseLog)
                {
                    string p3 = Code.Realm.Genome.GenomeBridgeDiag.P3Diag;
                    if (!string.IsNullOrEmpty(p3))
                    {
                        var oldColor = GUI.color;
                        GUI.color = new Color(1f, 0.85f, 0.3f);
                        var st = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(22), fontStyle = FontStyle.Bold };
                        var diagRect = new Rect(16f, 60f, 900f, 40f);
                        Code.UI.DSUIText.Draw(diagRect, p3, st);
                        // 纯展示文本浮层（无交互控件）；登记矩形仅为屏蔽其覆盖区域内的世界输入，避免点击穿透到浮层下方。
                        InputBlocker.ReportWindowRect(diagRect);
                        GUI.color = oldColor;
                    }
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DebugPanel", __safeEx); }

            if (!_visible)
                return;

            Event e = Event.current;
            bool mouseOverPanel = (e != null && _windowRect.Contains(e.mousePosition));


            if (e != null && mouseOverPanel)
            {
                if (e.type == EventType.MouseDown ||
                    e.type == EventType.MouseUp ||
                    e.type == EventType.MouseDrag ||
                    e.type == EventType.ScrollWheel ||
                    e.type == EventType.MouseMove)
                {
                    e.Use();
                }
            }

            _windowRect = GUI.Window(0xD5C5, _windowRect, DrawWindow, UILocalization.Get("debug_title"));

            InputBlocker.ReportWindowRect(_windowRect);

            e = Event.current;
            if (e != null && _windowRect.Contains(e.mousePosition))
            {
                if (e.type == EventType.MouseDown ||
                    e.type == EventType.MouseUp ||
                    e.type == EventType.MouseDrag ||
                    e.type == EventType.ScrollWheel)
                {
                    e.Use();
                }
            }
        }

        private void DrawWindow(int windowID)
        {
            using (DSGUISkinInjector.Inject(13))
            {
                GUILayout.BeginVertical();
                DrawTabBar();
                GUILayout.Space(10f);

                _scroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_scroll, GUILayout.ExpandHeight(true)),
                    new Rect(_windowRect.x + 4f, _windowRect.y + 24f, _windowRect.width - 8f, _windowRect.height - 32f));

                switch (_currentTab)
                {
                    case Tab.SystemStatus: DrawSystemStatus(); break;
                    case Tab.DebugTools: DrawDebugTools(); break;
                    case Tab.ActorDebug: DrawActorDebug(); break;
                    case Tab.GlobalData: DrawGlobalData(); break;
                }

                Code.UI.DSUIScroll.End();

                if (!string.IsNullOrEmpty(_statusMessage))
                {
                    GUILayout.Space(10f);
                    GUI.color = Color.yellow;
                    GUILayout.Label(_statusMessage, GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 8f)));
                    GUI.color = Color.white;
                }

                GUILayout.EndVertical();
            }
            GUI.DragWindow();
        }

        private void DrawTabBar()
        {
            GUILayout.BeginHorizontal();
            for (int i = 0; i < TabNames.Length; i++)
            {
                bool active = ((int)_currentTab == i);
                GUI.color = active ? new Color(0.4f, 0.7f, 1f) : new Color(0.7f, 0.7f, 0.7f);
                if (GUILayout.Button(TabNames[i], GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
                    _currentTab = (Tab)i;
                GUI.color = Color.white;
            }
            GUILayout.EndHorizontal();
        }

        private void DrawSystemStatus()
        {
            GUILayout.Label(UILocalization.Get("debug_core_status"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            DrawStatusRow(UILocalization.Get("debug_tick_driver"), AnnualTickDriver.TickInitialized ? UILocalization.Get("debug_running") : UILocalization.Get("debug_not_init"),
                AnnualTickDriver.TickInitialized ? Color.green : Color.red);
            DrawStatusRow(UILocalization.Get("debug_next_settle"), $"{60f - (AnnualTickDriver.AccumulatedTime - AnnualTickDriver.LastSettleTime):F1}{UILocalization.Get("unit_day")}", Color.yellow);
            DrawStatusRow(UILocalization.Get("debug_active_cultivators"), AnnualTickManager.GetActiveCultivatorCount().ToString(), Color.green);
            DrawStatusRow(UILocalization.Get("debug_sect_count"), Sect.SectManager.GetAllSects().Count.ToString(), Color.white);
            DrawStatusRow(UILocalization.Get("debug_void_rifts"), Disaster.DisasterManager.GetRiftCount().ToString(), Color.red);
            DrawStatusRow(UILocalization.Get("debug_barrier"), $"{Disaster.DisasterManager.GetBarrierIntegrity():F1}%",
                Disaster.DisasterManager.GetBarrierIntegrity() > 50 ? Color.green : Color.red);
            var dominator = RealmJudge.GetCurrentDominator();
            DrawStatusRow("纪元", $"{RealmJudge.GetCurrentEra()} {RealmJudge.GetEraName(RealmJudge.GetCurrentEra())} · 主宰{(dominator != null ? dominator.Name : "无")}", Color.magenta);
            DrawStatusRow("真神在册", TrueGodManager.GetTrueGodCount().ToString(), Color.yellow);
            DrawStatusRow("维度空间", $"{(Code.Dimension.DimensionRealmManager.GetRealmEnergyStable() ? "能量稳定" : "能量不稳")} · 等级 {Code.Dimension.DimensionRealmManager.GetRealmLevel()} · 总修炼倍率 {Code.Dimension.DimensionRealmManager.GetTotalCultivationMultiplier():F2}x", Color.cyan);
            DrawStatusRow(UILocalization.Get("debug_cult_rate"), $"{CultivationConfig.CultivationRateMultiplier:F1}x", Color.white);
            DrawStatusRow(UILocalization.Get("debug_awaken_chance"), $"{CultivationConfig.MortalAwakenChance * 100:F1}%", Color.white);
            DrawStatusRow(UILocalization.Get("debug_awaken_cap"), GeneCultivationConfig.MaxAwakenedRatio <= 0f ? UILocalization.Get("debug_off") : $"{GeneCultivationConfig.MaxAwakenedRatio * 100:F0}%", Color.cyan);
            DrawStatusRow(UILocalization.Get("MaxBreakthroughTier"), GeneCultivationConfig.MaxBreakthroughTier <= 0f ? UILocalization.Get("debug_off") : GeneCultivationConfig.MaxBreakthroughTier.ToString(), Color.cyan);
            DrawStatusRow(UILocalization.Get("debug_verbose_log"), DSDebug.EnableVerboseLog ? UILocalization.Get("debug_on") : UILocalization.Get("debug_off"),
                DSDebug.EnableVerboseLog ? Color.yellow : Color.gray);

            GUILayout.Space(8f);
            GUILayout.Label("性能归因（最近1秒 / 峰值=自上次日志以来最糟1秒）", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow("FPS / 帧时", $"{PerfGovernor.Fps:F0} / {PerfGovernor.FrameMs:F1}ms",
                PerfGovernor.FrameMs <= 20f ? Color.green : (PerfGovernor.FrameMs <= 33f ? Color.yellow : Color.red));
            DrawStatusRow("性能档位", $"{PerfGovernor.Current}（预算 {PerfGovernor.ProcessBudget} 单位/帧）"
                + (PerfGovernor.IsInFreezeHold ? " · 冻结保持中" : ""),
                PerfGovernor.Current == PerfGovernor.Tier.Full ? Color.green : (PerfGovernor.Current == PerfGovernor.Tier.UltraLow ? Color.red : Color.yellow));
            DrawStatusRow("结算队列", $"待办={PerfMeterSafe(() => AnnualTickManager.PendingUnitCount)} 丢弃累计={PerfMeterSafe(() => AnnualTickManager.DroppedUnitSettleCount)}",
                AnnualTickManager.PendingUnitCount > 600 ? Color.yellow : Color.white);
            DrawStatusRow("年度管线", AnnualTickManager.HasPendingAnnualSteps ? $"进行中 step={AnnualTickManager.AnnualStepIndex}/8" : "空闲",
                AnnualTickManager.HasPendingAnnualSteps ? Color.yellow : Color.white);
            DrawStatusRow("存活粒子", PerfMeterSafe(() => Code.Combat.Fx.CombatFxCore.Live).ToString(),
                Code.Combat.Fx.CombatFxCore.Live > 400 ? Color.yellow : Color.white);

            GUILayout.Space(6f);
            GUILayout.Label("子系统存活（注册表计数）", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow("代价账本在册", PerfMeterSafe(() => Code.Realm.AbilityCodex.AbilityCostLedger.LedgerCount).ToString(), Color.cyan);
            DrawStatusRow("瞬移冷却在册", PerfMeterSafe(() => Code.Realm.AbilityCodex.AbilityShift.LiveCount).ToString(), Color.gray);

            for (int i = 0; i < (int)PerfMeter.Section.Count; i++)
            {
                PerfMeter.Section s = (PerfMeter.Section)i;
                int calls = PerfMeter.GetCalls(s);
                double ms = PerfMeter.GetMs(s);
                if (calls == 0 && ms <= 0.0) continue;
                double peak = PerfMeter.GetPeakMs(s);
                DrawStatusRow(PerfMeter.NameOf(s),
                    $"{ms:F2}ms × {calls}  峰值{peak:F1}ms",
                    ms >= 8.0 ? Color.red : (ms >= 3.0 ? Color.yellow : Color.green));
            }

            GUILayout.Space(4f);
        }

        private static int PerfMeterSafe(System.Func<int> getter)
        {
            try { return getter(); } catch (System.Exception __safeEx) { Code.Core.Safe.Report("DebugPanel", __safeEx); return -1; }
        }


        private void DrawDebugTools()
        {
            GUILayout.Label(UILocalization.Get("debug_annual_tick"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_force_settle"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                AnnualTickManager.ForceAnnualSettlement();
                SetStatus(UILocalization.Get("debug_status_force_settle"));
            }
            if (GUILayout.Button(UILocalization.Get("debug_rebuild_list"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                AnnualTickManager.RebuildActiveList();
                SetStatus(UILocalization.Get("debug_status_list_rebuilt"));
            }
            GUILayout.EndHorizontal();


            GUILayout.Space(12f);
            GUILayout.Label(UILocalization.Get("debug_batch_awaken"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_awaken_10"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                int count = ForceAwaken(10);
                SetStatus(string.Format(UILocalization.Get("debug_status_awaken_count"), count));
            }
            if (GUILayout.Button(UILocalization.Get("debug_awaken_50"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                int count = ForceAwaken(50);
                SetStatus(string.Format(UILocalization.Get("debug_status_awaken_count"), count));
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label(UILocalization.Get("debug_log_control"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(DSDebug.EnableVerboseLog ? UILocalization.Get("debug_verbose_off") : UILocalization.Get("debug_verbose_on"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                GeneCultivationConfig.DebugVerboseIntent = !GeneCultivationConfig.DebugVerboseIntent;
                SetStatus(string.Format(UILocalization.Get("debug_status_verbose_toggle"), DSDebug.EnableVerboseLog ? UILocalization.Get("debug_on") : UILocalization.Get("debug_off")));
            }
            if (GUILayout.Button(UILocalization.Get("debug_clear_log"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                DSDebug.ClearLogFile();
                SetStatus(UILocalization.Get("debug_status_log_cleared"));
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("调试模式总开关: " + (GeneCultivationConfig.EnableDebugTools ? "开" : "关"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                GeneCultivationConfig.EnableDebugTools = !GeneCultivationConfig.EnableDebugTools;
                GeneCultivationConfig.ApplyDebugToolsMaster();
                SetStatus("调试模式 = " + (GeneCultivationConfig.EnableDebugTools ? "开" : "关"));
            }
            if (GUILayout.Button("性能探针: " + (GeneCultivationConfig.EnablePerfProbe ? "开" : "关"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                GeneCultivationConfig.DebugPerfProbeIntent = !GeneCultivationConfig.DebugPerfProbeIntent;
                SetStatus("性能探针意向 = " + (GeneCultivationConfig.DebugPerfProbeIntent ? "开" : "关") + "（需调试模式总开关开启）");
            }
            if (GUILayout.Button("性能面板: " + (GeneCultivationConfig.ShowPerfPanel ? "开" : "关"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                GeneCultivationConfig.DebugPerfPanelIntent = !GeneCultivationConfig.DebugPerfPanelIntent;
                SetStatus("性能面板意向 = " + (GeneCultivationConfig.DebugPerfPanelIntent ? "开" : "关") + "（需调试模式总开关开启）");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("严格异常日志: " + (GeneCultivationConfig.StrictExceptionLog ? "开" : "关"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                GeneCultivationConfig.DebugStrictIntent = !GeneCultivationConfig.DebugStrictIntent;
                SetStatus("严格异常日志意向 = " + (GeneCultivationConfig.DebugStrictIntent ? "开" : "关") + "（需调试模式总开关开启）");
            }
            if (GUILayout.Button("基因编辑器调试: " + (GeneCultivationConfig.EnableGeneEditorDebug ? "开" : "关"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                GeneCultivationConfig.DebugGeneEditorIntent = !GeneCultivationConfig.DebugGeneEditorIntent;
                SetStatus("基因编辑器调试意向 = " + (GeneCultivationConfig.DebugGeneEditorIntent ? "开" : "关") + "（需调试模式总开关开启）");
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label(UILocalization.Get("debug_disaster"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_gen_rift"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                float rx = UnityEngine.Random.Range(5f, Mathf.Max(6f, MapBox.width - 5f));
                float ry = UnityEngine.Random.Range(5f, Mathf.Max(6f, MapBox.height - 5f));
                Disaster.DisasterManager.SpawnDebugRift(rx, ry);
                SetStatus(UILocalization.Get("debug_status_rift_spawned"));
            }
            if (GUILayout.Button(UILocalization.Get("debug_repair_barrier"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                Disaster.DisasterManager.ForceRepairBarrier(100f);
                SetStatus(UILocalization.Get("debug_status_barrier_repaired"));
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_break_barrier"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                Disaster.DisasterManager.ForceBreakBarrier();
                SetStatus(UILocalization.Get("debug_status_barrier_broken"));
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label("强制战斗测试", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            Actor selected = GetSelectedActor();
            if (selected != null)
            {
                GUILayout.Label(selected.getName() + " (ID:" + selected.id + ")", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            }
            else
            {
                GUILayout.Label("（请先在游戏里选中一个单位）", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("强制攻击最近敌人", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                if (selected != null)
                {
                    ForceAttackNearestEnemy(selected);
                    SetStatus("已让 " + selected.getName() + " 强制攻击最近敌人");
                }
            }
            if (GUILayout.Button("全场强制战斗", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                ForceAllUnitsFight();
                SetStatus("已让全场单位互相战斗");
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label("特效与状态清理", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空全部特效演出", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    Code.Combat.Fx.CombatFxDirector.ClearAll();
                    SetStatus("已清空全部特效演出");
                }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空代价账本", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.AbilityCodex.AbilityCostLedger.Clear(); SetStatus("已清空代价账本"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空瞬移冷却表", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.AbilityCodex.AbilityShift.Clear(); SetStatus("已清空瞬移冷却表"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label("纪元 / 神殿 / 组织 / 统计", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("复位年度管线", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { AnnualTickManager.ResetYearTracker(); SetStatus("年度管线已复位"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button("重置纪元", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.ResetEras(); SetStatus("纪元历史已重置"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("切换超神纪元", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.SwitchToTrueGodEra(); SetStatus("已尝试切换超神纪元（无真神则锁定）"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button("召神下凡×1", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    int n = Code.Realm.TrueGodManager.ReturnGodToWorld(1);
                    SetStatus(n > 0 ? $"已召回 {n} 位神下凡" : "召回失败（归档池为空）");
                }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("随机召神", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    string name = Code.Realm.TrueGodManager.TrySummonRandomGod();
                    SetStatus(!string.IsNullOrEmpty(name) ? $"已召出: {name}" : "召神失败（归档池为空）");
                }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("重建组织列表", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Sect.SectManager.RebuildFromActors(); SetStatus("组织列表已按单位重建"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button("清空运行时组织", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Sect.SectManager.ClearRuntime(); SetStatus("运行时组织已清空"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("重置全局统计", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSGlobalStats.Reset(); SetStatus("全局统计计数器已重置"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button("复位先驱名录", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.ResetPioneers(); SetStatus("先驱名录已复位"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空所有真神", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.TrueGodManager.ClearAllTrueGods(); SetStatus("所有真神已清空"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            if (GUILayout.Button("重建维度居民", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Dimension.DimensionRealmManager.RebuildInhabitants(); SetStatus("维度居民列表已重建"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("重建阶位名额缓存", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.RebuildTierCountCache(); SetStatus("阶位名额缓存已重建"); }
                catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
            }
            GUILayout.EndHorizontal();
        }

        private void ForceAttackNearestEnemy(Actor self)
        {
            try
            {
                WorldTile selfTile = World.world.GetTileSimple((int)self.current_position.x, (int)self.current_position.y);
                if (selfTile == null) return;
                var nearby = Code.Core.WorldQuery.SnapshotNearby(selfTile, 8, 20f, false);
                if (nearby == null) return;
                Actor best = null;
                float bestDist = float.MaxValue;
                foreach (Actor a in nearby)
                {
                    if (a == null || !a.isAlive() || a == self) continue;
                    float d = Vector2.Distance(self.current_position, a.current_position);
                    if (d < bestDist) { bestDist = d; best = a; }
                }
                if (best != null)
                {
                    ForceHostile(self, best);
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DebugPanel", e); }
        }

        private void ForceAllUnitsFight()
        {
            try
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                WorldTile centerTile = World.world.GetTileSimple(
                    (int)cam.transform.position.x, (int)cam.transform.position.y);
                if (centerTile == null) return;
                var units = Code.Core.WorldQuery.SnapshotNearby(centerTile, 24, 60f, false);
                if (units == null) return;
                var list = new List<Actor>();
                foreach (Actor unit in units)
                {
                    if (unit == null || !unit.isAlive()) continue;
                    EnsureWildKingdom(unit);
                    list.Add(unit);
                }
                int cap = Math.Min(list.Count, 64);
                for (int i = 0; i < cap; i++)
                {
                    for (int j = i + 1; j < cap; j++)
                    {
                        ForceHostile(list[i], list[j]);
                    }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("DebugPanel", e); }
        }

        private static void EnsureWildKingdom(Actor unit)
        {
            if (unit == null || unit.kingdom != null) return;
            try
            {
                if (unit.asset == null) return;
                var wild = World.world.kingdoms_wild.get(unit.asset.kingdom_id_wild);
                if (wild != null) unit.setKingdom(wild);
            }
            catch (Exception e) { Code.Core.Safe.Report("DebugPanel", e); }
        }

        private static void ForceHostile(Actor a, Actor b)
        {
            if (a == null || b == null || a == b) return;
            EnsureWildKingdom(a);
            EnsureWildKingdom(b);
            Code.Core.Safe.Run("DebugPanel", () => { if (!a.isInAggroList(b)) a.addAggro(b); });
            Code.Core.Safe.Run("DebugPanel", () => { if (!b.isInAggroList(a)) b.addAggro(a); });
        }

    }
}
