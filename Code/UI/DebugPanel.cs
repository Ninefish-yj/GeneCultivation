// ============================================================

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

        // FPS计算
        private float _fpsTimer = 0f;
        private int _fpsCounter = 0;
        private float _currentFps = 0f;

        private static readonly string[] TabNames = { UILocalization.Get("debug_tab_system"), UILocalization.Get("debug_tab_tools"), UILocalization.Get("debug_tab_actor"), UILocalization.Get("debug_tab_global") };

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3))
                _visible = !_visible;

            // v0.59.39：设置页开关（手机端唯一入口）。切到开 → 面板出现；切到关 → 面板收起。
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
            // v0.47.0：IMGUI 绘制成本归因
            long perfT0 = Code.Core.PerfMeter.Begin();
            try { OnGUICore(); }
            finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
        }

        private void OnGUICore()
        {
            Code.UI.DSUIScroll.CloseAll();   // v0.26.115：清掉上一帧异常残留的滚动裁剪
            // v0.25.22：P3 渲染诊断小字。
            // v0.25.80：改为**只在「详细日志」开启时显示**（默认关 → 屏幕左上角不再常驻）；
            // 排查 UGUI 布局/闪退时在 NML 设置里打开 EnableVerboseLog 即可复现。
            try
            {
                if (GeneCultivationConfig.EnableVerboseLog)
                {
                    string p3 = Code.Realm.Genome.GenomeBridgeDiag.P3Diag;
                    if (!string.IsNullOrEmpty(p3))
                    {
                        var oldColor = GUI.color;
                        GUI.color = new Color(1f, 0.85f, 0.3f);
                        // v0.25.29：字号加大+屏幕左上角，截图必见
                        var st = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(22), fontStyle = FontStyle.Bold };   // v0.26.48：跟随字体倍率
                        Code.UI.DSUIText.Draw(new Rect(16f, 60f, 900f, 40f), p3, st);
                        GUI.color = oldColor;
                    }
                }
            }
            catch { }

            if (!_visible)
                return;

            // 检测鼠标是否在面板区域内
            Event e = Event.current;
            bool mouseOverPanel = (e != null && _windowRect.Contains(e.mousePosition));

            // 用e.Use()拦截窗口内的鼠标事件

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

            //  上报窗口矩形给InputBlocker
            InputBlocker.ReportWindowRect(_windowRect);

            // 二次拦截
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
            // v0.59.2：整窗接入字体倍率（此前 skin.button/label 走游戏默认字号，不跟随模组倍率放大）
            using (DSGUISkinInjector.Inject(13))
            {
                GUILayout.BeginVertical();
                DrawTabBar();
                GUILayout.Space(10f);

                _scroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_scroll, GUILayout.ExpandHeight(true)),
                    new Rect(_windowRect.x + 4f, _windowRect.y + 24f, _windowRect.width - 8f, _windowRect.height - 32f));   // v0.26.95：触控滚动（窗口内容区）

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

        // ============================================================
        //  Tab1: 系统状态监控
        // ============================================================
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
            // 纪元 / 主宰 / 真神 / 维度空间 观测
            var dominator = RealmJudge.GetCurrentDominator();
            DrawStatusRow("纪元", $"{RealmJudge.GetCurrentEra()} {RealmJudge.GetEraName(RealmJudge.GetCurrentEra())} · 主宰{(dominator != null ? dominator.Name : "无")}", Color.magenta);
            DrawStatusRow("真神在册", TrueGodManager.GetTrueGodCount().ToString(), Color.yellow);
            DrawStatusRow("维度空间", $"{(Code.Dimension.DimensionRealmManager.GetRealmEnergyStable() ? "能量稳定" : "能量不稳")} · 等级 {Code.Dimension.DimensionRealmManager.GetRealmLevel()} · 总修炼倍率 {Code.Dimension.DimensionRealmManager.GetTotalCultivationMultiplier():F2}x", Color.cyan);
            DrawStatusRow(UILocalization.Get("debug_cult_rate"), $"{CultivationConfig.CultivationRateMultiplier:F1}x", Color.white);
            DrawStatusRow(UILocalization.Get("debug_awaken_chance"), $"{CultivationConfig.MortalAwakenChance * 100:F1}%", Color.white);
            // v0.26.31：觉醒人口占比软上限（0 = 不限制）
            DrawStatusRow(UILocalization.Get("debug_awaken_cap"), GeneCultivationConfig.MaxAwakenedRatio <= 0f ? UILocalization.Get("debug_off") : $"{GeneCultivationConfig.MaxAwakenedRatio * 100:F0}%", Color.cyan);
            // 突破阶位上限（0 = 不限制）
            DrawStatusRow(UILocalization.Get("MaxBreakthroughTier"), GeneCultivationConfig.MaxBreakthroughTier <= 0f ? UILocalization.Get("debug_off") : GeneCultivationConfig.MaxBreakthroughTier.ToString(), Color.cyan);
            DrawStatusRow(UILocalization.Get("debug_verbose_log"), DSDebug.EnableVerboseLog ? UILocalization.Get("debug_on") : UILocalization.Get("debug_off"),
                DSDebug.EnableVerboseLog ? Color.yellow : Color.gray);

            // ===== v0.47.0：性能归因（最近 1 秒窗口，PerfMeter）=====
            GUILayout.Space(8f);
            GUILayout.Label("性能归因（最近1秒 / 峰值=自上次日志以来最糟1秒）", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow("FPS / 帧时", $"{PerfGovernor.Fps:F0} / {PerfGovernor.FrameMs:F1}ms",
                PerfGovernor.FrameMs <= 20f ? Color.green : (PerfGovernor.FrameMs <= 33f ? Color.yellow : Color.red));
            // v0.59.39：手机端唯一入口就在这里——先看档位，判断是不是已经被自动降级
            DrawStatusRow("性能档位", $"{PerfGovernor.Current}（预算 {PerfGovernor.ProcessBudget} 单位/帧）"
                + (PerfGovernor.IsInFreezeHold ? " · 冻结保持中" : ""),
                PerfGovernor.Current == PerfGovernor.Tier.Full ? Color.green : (PerfGovernor.Current == PerfGovernor.Tier.UltraLow ? Color.red : Color.yellow));
            DrawStatusRow("特效帧书", SafeBookStats(), Color.white);
            DrawStatusRow("结算队列", $"待办={PerfMeterSafe(() => AnnualTickManager.PendingUnitCount)} 丢弃累计={PerfMeterSafe(() => AnnualTickManager.DroppedUnitSettleCount)}",
                AnnualTickManager.PendingUnitCount > 600 ? Color.yellow : Color.white);
            DrawStatusRow("年度管线", AnnualTickManager.HasPendingAnnualSteps ? $"进行中 step={AnnualTickManager.AnnualStepIndex}/8" : "空闲",
                AnnualTickManager.HasPendingAnnualSteps ? Color.yellow : Color.white);
            DrawStatusRow("存活粒子", PerfMeterSafe(() => Code.Combat.Fx.CombatFxCore.Live).ToString(),
                Code.Combat.Fx.CombatFxCore.Live > 400 ? Color.yellow : Color.white);

            // ===== 子系统存活注册表（排查特效残留 / 漏清 / 高占用）=====
            GUILayout.Space(6f);
            GUILayout.Label("子系统存活（注册表计数）", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));
            DrawStatusRow("领域活跃单位", PerfMeterSafe(() => Code.Realm.DSDomainSystem.LiveActiveCount).ToString(), Color.white);
            DrawStatusRow("领域场域视觉", PerfMeterSafe(() => Code.Realm.DSDomainSystem.LiveFieldVisualCount).ToString(), Color.white);
            DrawStatusRow("领域压制缓存", PerfMeterSafe(() => Code.Realm.DSDomainSystem.LiveSuppressedCount).ToString(), Color.gray);
            DrawStatusRow("粒子场", PerfMeterSafe(() => Code.Combat.Fx.ParticleFieldDirector.LiveCount).ToString(), Color.white);
            DrawStatusRow("物理场", PerfMeterSafe(() => Code.Combat.Fx.ForceFieldDirector.LiveCount).ToString(), Color.white);
            DrawStatusRow("拖尾", PerfMeterSafe(() => Code.Combat.Fx.TrailSystem.LiveCount).ToString(), Color.white);
            DrawStatusRow("光龙", PerfMeterSafe(() => Code.Combat.Fx.DragonSerpentFx.LiveCount).ToString(), Color.white);
            DrawStatusRow("大招序列", PerfMeterSafe(() => Code.Combat.Fx.UltimateDirector.LiveCount).ToString(), Color.white);
            DrawStatusRow("领域光环", PerfMeterSafe(() => Code.Combat.Fx.DomainAuraFx.LiveCount).ToString(), Color.white);
            DrawStatusRow("领域场域", PerfMeterSafe(() => Code.Combat.Fx.DomainFieldFx.LiveCount).ToString(), Color.white);
            DrawStatusRow("代价账本在册", PerfMeterSafe(() => Code.Realm.AbilityCodex.AbilityCostLedger.LedgerCount).ToString(), Color.cyan);
            DrawStatusRow("瞬移冷却在册", PerfMeterSafe(() => Code.Realm.AbilityCodex.AbilityShift.LiveCount).ToString(), Color.gray);
            DrawStatusRow("环境氛围", Code.Combat.Fx.AmbientDirector.IsActive ? UILocalization.Get("debug_on") : UILocalization.Get("debug_off"),
                Code.Combat.Fx.AmbientDirector.IsActive ? Color.yellow : Color.gray);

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
            try { return getter(); } catch { return -1; }
        }

        /// <summary>v0.59.39：帧书占用诊断（真机排查闪退/卡顿时看"在播"是否顶满）。</summary>
        private static string SafeBookStats()
        {
            try { return Code.Combat.Fx.ExternalFxLibrary.Stats(); } catch { return "-"; }
        }

        // ============================================================
        //  Tab2: 调试工具
        // ============================================================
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
                DSDebug.EnableVerboseLog = !DSDebug.EnableVerboseLog;
                SetStatus(string.Format(UILocalization.Get("debug_status_verbose_toggle"), DSDebug.EnableVerboseLog ? UILocalization.Get("debug_on") : UILocalization.Get("debug_off")));
            }
            if (GUILayout.Button(UILocalization.Get("debug_clear_log"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                DSDebug.ClearLogFile();
                SetStatus(UILocalization.Get("debug_status_log_cleared"));
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label(UILocalization.Get("debug_disaster"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_gen_rift"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                // v0.27.35 随机坐标（不再硬编码100,100，小地图避免边缘生成）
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

            // v0.27.35 一键破碎测试：屏障归零+立即触发完整破碎链（屏幕破碎+裂隙爆发+全图湮灭）
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_break_barrier"), GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                Disaster.DisasterManager.ForceBreakBarrier();
                SetStatus(UILocalization.Get("debug_status_barrier_broken"));
            }
            GUILayout.EndHorizontal();

            // v0.45.26：强制战斗测试——选中一个单位，让它自动攻击最近的敌人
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

            // ===== 特效与运行时表清理（排查残留 / 漏清 / 高占用）=====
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
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清空特效异常: " + e.Message); SetStatus("清空特效失败"); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空领域名单", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.DSDomainSystem.ClearActive(); SetStatus("已清空领域活跃名单"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清领域名单异常: " + e.Message); }
            }
            if (GUILayout.Button("清空代价账本", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.AbilityCodex.AbilityCostLedger.Clear(); SetStatus("已清空代价账本"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清账本异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空瞬移冷却表", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.AbilityCodex.AbilityShift.Clear(); SetStatus("已清空瞬移冷却表"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清冷却表异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            // ===== 纪元 / 神殿 / 组织 / 统计 复位与触发 =====
            GUILayout.Space(12f);
            GUILayout.Label("纪元 / 神殿 / 组织 / 统计", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13, 6f)));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("复位年度管线", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { AnnualTickManager.ResetYearTracker(); SetStatus("年度管线已复位"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 复位年度管线异常: " + e.Message); }
            }
            if (GUILayout.Button("重置纪元", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.ResetEras(); SetStatus("纪元历史已重置"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 重置纪元异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("切换超神纪元", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.SwitchToTrueGodEra(); SetStatus("已尝试切换超神纪元（无真神则锁定）"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 切换纪元异常: " + e.Message); }
            }
            if (GUILayout.Button("召神下凡×1", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try
                {
                    int n = Code.Realm.TrueGodManager.ReturnGodToWorld(1);
                    SetStatus(n > 0 ? $"已召回 {n} 位神下凡" : "召回失败（归档池为空）");
                }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 召神下凡异常: " + e.Message); }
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
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 随机召神异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("重建组织列表", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Sect.SectManager.RebuildFromActors(); SetStatus("组织列表已按单位重建"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 重建组织异常: " + e.Message); }
            }
            if (GUILayout.Button("清空运行时组织", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Sect.SectManager.ClearRuntime(); SetStatus("运行时组织已清空"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清空组织异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("重置全局统计", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { DSGlobalStats.Reset(); SetStatus("全局统计计数器已重置"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 重置统计异常: " + e.Message); }
            }
            if (GUILayout.Button("复位先驱名录", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.ResetPioneers(); SetStatus("先驱名录已复位"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 复位先驱异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空所有真神", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Realm.TrueGodManager.ClearAllTrueGods(); SetStatus("所有真神已清空"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 清空真神异常: " + e.Message); }
            }
            if (GUILayout.Button("重建维度居民", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { Code.Dimension.DimensionRealmManager.RebuildInhabitants(); SetStatus("维度居民列表已重建"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 重建维度居民异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("重建阶位名额缓存", GUILayout.MinHeight(DSGUIStylePool.BtnHeight(13))))
            {
                try { RealmJudge.RebuildTierCountCache(); SetStatus("阶位名额缓存已重建"); }
                catch (Exception e) { DSDebug.Warning("[DebugPanel] 重建名额缓存异常: " + e.Message); }
            }
            GUILayout.EndHorizontal();
        }

        // v0.45.26：强制攻击最近敌人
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
                    // 强制敌对：双向进仇恨列表。不剥王国——kingdom=null 的存活单位会让原版
                    // prepareForMetaChecks / recalcActors 遍历到 kingdom.wild、current_tile 时 NRE。
                    ForceHostile(self, best);
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[DebugPanel] 强制战斗异常: " + e.Message);
            }
        }

        // v0.45.26：全场强制战斗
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
                // 两两进仇恨列表；调试按钮加配对上限，避免高人口下 O(n²) 失控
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
            {
                DSDebug.Warning("[DebugPanel] 全场强制战斗异常: " + e.Message);
            }
        }

        /// <summary>王国为空的遗留单位回退到对应野生王国，避免原版遍历到 kingdom=null 时 NRE。</summary>
        private static void EnsureWildKingdom(Actor unit)
        {
            if (unit == null || unit.kingdom != null) return;
            try
            {
                if (unit.asset == null) return;
                var wild = World.world.kingdoms_wild.get(unit.asset.kingdom_id_wild);
                if (wild != null) unit.setKingdom(wild);
            }
            catch (Exception e) { DSDebug.Verbose("[DebugPanel] 回退野生王国: " + e.Message); }
        }

        /// <summary>双向进仇恨列表强制敌对；不剥王国（kingdom=null 会触发原版遍历 NRE）。</summary>
        private static void ForceHostile(Actor a, Actor b)
        {
            if (a == null || b == null || a == b) return;
            EnsureWildKingdom(a);
            EnsureWildKingdom(b);
            try { if (!a.isInAggroList(b)) a.addAggro(b); } catch (Exception) { }
            try { if (!b.isInAggroList(a)) b.addAggro(a); } catch (Exception) { }
        }

    }
}
