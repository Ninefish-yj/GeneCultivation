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
    public class DebugPanel : MonoBehaviour
    {
        private enum Tab { SystemStatus, DebugTools, ActorDebug, GlobalData }

        private bool _visible = false;
                private bool _wasVisible = false;
        private Rect _windowRect = new Rect(20, 20, 520f, 500f);
        private Tab _currentTab = Tab.SystemStatus;

        private Vector2 _scroll = Vector2.zero;
        private Actor _debugActor = null;
        private List<Actor> _actorListCache = new List<Actor>();
        private bool _actorListDirty = true;
        private Vector2 _actorListScroll = Vector2.zero;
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
            // 只在可见状态变化时调用RequestBlock/ReleaseBlock，避免计数混乱
            if (_visible != _wasVisible)
            {
                if (_visible)
                    MouseOverlayBlocker.RequestBlock();
                else
                    MouseOverlayBlocker.ReleaseBlock();
                _wasVisible = _visible;
            }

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

            // 使用MouseOverlayBlocker拦截鼠标事件
            MouseOverlayBlocker.UpdateBlockArea(_windowRect, mouseOverPanel);

            // 同时也用e.Use()作为双重保险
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
                GUILayout.Label(_statusMessage, GUILayout.MinHeight(20f));
                GUI.color = Color.white;
            }

            GUILayout.EndVertical();
            GUI.DragWindow();
        }

        private void DrawTabBar()
        {
            GUILayout.BeginHorizontal();
            for (int i = 0; i < TabNames.Length; i++)
            {
                bool active = ((int)_currentTab == i);
                GUI.color = active ? new Color(0.4f, 0.7f, 1f) : new Color(0.7f, 0.7f, 0.7f);
                if (GUILayout.Button(TabNames[i], GUILayout.MinHeight(26f)))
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
            GUILayout.Label(UILocalization.Get("debug_core_status"), GUILayout.MinHeight(22f));

            DrawStatusRow(UILocalization.Get("debug_tick_driver"), AnnualTickDriver.TickInitialized ? UILocalization.Get("debug_running") : UILocalization.Get("debug_not_init"),
                AnnualTickDriver.TickInitialized ? Color.green : Color.red);
            DrawStatusRow(UILocalization.Get("debug_next_settle"), $"{60f - (AnnualTickDriver.AccumulatedTime - AnnualTickDriver.LastSettleTime):F1}{UILocalization.Get("unit_day")}", Color.yellow);
            DrawStatusRow(UILocalization.Get("debug_active_cultivators"), AnnualTickManager.GetActiveCultivatorCount().ToString(), Color.green);
            DrawStatusRow(UILocalization.Get("debug_sect_count"), Sect.SectManager.GetAllSects().Count.ToString(), Color.white);
            DrawStatusRow(UILocalization.Get("debug_void_rifts"), Disaster.DisasterManager.GetRiftCount().ToString(), Color.red);
            DrawStatusRow(UILocalization.Get("debug_barrier"), $"{Disaster.DisasterManager.GetBarrierIntegrity():F1}%",
                Disaster.DisasterManager.GetBarrierIntegrity() > 50 ? Color.green : Color.red);
            DrawStatusRow(UILocalization.Get("debug_cult_rate"), $"{CultivationConfig.CultivationRateMultiplier:F1}x", Color.white);
            DrawStatusRow(UILocalization.Get("debug_awaken_chance"), $"{CultivationConfig.MortalAwakenChance * 100:F1}%", Color.white);
            // v0.26.31：觉醒人口占比软上限（0 = 不限制）
            DrawStatusRow(UILocalization.Get("debug_awaken_cap"), GeneCultivationConfig.MaxAwakenedRatio <= 0f ? UILocalization.Get("debug_off") : $"{GeneCultivationConfig.MaxAwakenedRatio * 100:F0}%", Color.cyan);
            DrawStatusRow(UILocalization.Get("debug_verbose_log"), DSDebug.EnableVerboseLog ? UILocalization.Get("debug_on") : UILocalization.Get("debug_off"),
                DSDebug.EnableVerboseLog ? Color.yellow : Color.gray);

            // ===== v0.47.0：性能归因（最近 1 秒窗口，PerfMeter）=====
            GUILayout.Space(8f);
            GUILayout.Label("性能归因（最近1秒 / 峰值=自上次日志以来最糟1秒）", GUILayout.MinHeight(22f));
            DrawStatusRow("FPS / 帧时", $"{PerfGovernor.Fps:F0} / {PerfGovernor.FrameMs:F1}ms",
                PerfGovernor.FrameMs <= 20f ? Color.green : (PerfGovernor.FrameMs <= 33f ? Color.yellow : Color.red));
            DrawStatusRow("结算队列", $"待办={PerfMeterSafe(() => AnnualTickManager.PendingUnitCount)} 丢弃累计={PerfMeterSafe(() => AnnualTickManager.DroppedUnitSettleCount)}",
                AnnualTickManager.PendingUnitCount > 600 ? Color.yellow : Color.white);
            DrawStatusRow("年度管线", AnnualTickManager.HasPendingAnnualSteps ? $"进行中 step={AnnualTickManager.AnnualStepIndex}/8" : "空闲",
                AnnualTickManager.HasPendingAnnualSteps ? Color.yellow : Color.white);
            DrawStatusRow("存活粒子", PerfMeterSafe(() => Code.Combat.Fx.CombatFxCore.Live).ToString(),
                Code.Combat.Fx.CombatFxCore.Live > 400 ? Color.yellow : Color.white);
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

        // ============================================================
        //  Tab2: 调试工具
        // ============================================================
        private void DrawDebugTools()
        {
            GUILayout.Label(UILocalization.Get("debug_annual_tick"), GUILayout.MinHeight(22f));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_force_settle"), GUILayout.MinHeight(26f)))
            {
                AnnualTickManager.ForceAnnualSettlement();
                SetStatus(UILocalization.Get("debug_status_force_settle"));
            }
            if (GUILayout.Button(UILocalization.Get("debug_rebuild_list"), GUILayout.MinHeight(26f)))
            {
                AnnualTickManager.RebuildActiveList();
                SetStatus(UILocalization.Get("debug_status_list_rebuilt"));
            }
            GUILayout.EndHorizontal();


            GUILayout.Space(12f);
            GUILayout.Label(UILocalization.Get("debug_batch_awaken"), GUILayout.MinHeight(22f));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_awaken_10"), GUILayout.MinHeight(26f)))
            {
                int count = ForceAwaken(10);
                SetStatus(string.Format(UILocalization.Get("debug_status_awaken_count"), count));
            }
            if (GUILayout.Button(UILocalization.Get("debug_awaken_50"), GUILayout.MinHeight(26f)))
            {
                int count = ForceAwaken(50);
                SetStatus(string.Format(UILocalization.Get("debug_status_awaken_count"), count));
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label(UILocalization.Get("debug_log_control"), GUILayout.MinHeight(22f));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(DSDebug.EnableVerboseLog ? UILocalization.Get("debug_verbose_off") : UILocalization.Get("debug_verbose_on"), GUILayout.MinHeight(26f)))
            {
                DSDebug.EnableVerboseLog = !DSDebug.EnableVerboseLog;
                SetStatus(string.Format(UILocalization.Get("debug_status_verbose_toggle"), DSDebug.EnableVerboseLog ? UILocalization.Get("debug_on") : UILocalization.Get("debug_off")));
            }
            if (GUILayout.Button(UILocalization.Get("debug_clear_log"), GUILayout.MinHeight(26f)))
            {
                DSDebug.ClearLogFile();
                SetStatus(UILocalization.Get("debug_status_log_cleared"));
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(12f);
            GUILayout.Label(UILocalization.Get("debug_disaster"), GUILayout.MinHeight(22f));

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_gen_rift"), GUILayout.MinHeight(26f)))
            {
                // v0.27.35 随机坐标（不再硬编码100,100，小地图避免边缘生成）
                float rx = UnityEngine.Random.Range(5f, Mathf.Max(6f, MapBox.width - 5f));
                float ry = UnityEngine.Random.Range(5f, Mathf.Max(6f, MapBox.height - 5f));
                Disaster.DisasterManager.SpawnDebugRift(rx, ry);
                SetStatus(UILocalization.Get("debug_status_rift_spawned"));
            }
            if (GUILayout.Button(UILocalization.Get("debug_repair_barrier"), GUILayout.MinHeight(26f)))
            {
                Disaster.DisasterManager.ForceRepairBarrier(100f);
                SetStatus(UILocalization.Get("debug_status_barrier_repaired"));
            }
            GUILayout.EndHorizontal();

            // v0.27.35 一键破碎测试：屏障归零+立即触发完整破碎链（屏幕破碎+裂隙爆发+全图湮灭）
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_break_barrier"), GUILayout.MinHeight(26f)))
            {
                Disaster.DisasterManager.ForceBreakBarrier();
                SetStatus(UILocalization.Get("debug_status_barrier_broken"));
            }
            GUILayout.EndHorizontal();

            // v0.45.26：强制战斗测试——选中一个单位，让它自动攻击最近的敌人
            GUILayout.Space(12f);
            GUILayout.Label("强制战斗测试", GUILayout.MinHeight(22f));

            GUILayout.BeginHorizontal();
            Actor selected = GetSelectedActor();
            if (selected != null)
            {
                GUILayout.Label(selected.getName() + " (ID:" + selected.id + ")", GUILayout.MinHeight(22f));
            }
            else
            {
                GUILayout.Label("（请先在游戏里选中一个单位）", GUILayout.MinHeight(22f));
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("强制攻击最近敌人", GUILayout.MinHeight(26f)))
            {
                if (selected != null)
                {
                    ForceAttackNearestEnemy(selected);
                    SetStatus("已让 " + selected.getName() + " 强制攻击最近敌人");
                }
            }
            if (GUILayout.Button("全场强制战斗", GUILayout.MinHeight(26f)))
            {
                ForceAllUnitsFight();
                SetStatus("已让全场单位互相战斗");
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
                    // 让两个单位都变成敌对关系（取消王国归属）
                    self.kingdom = null;
                    best.kingdom = null;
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
                foreach (Actor unit in units)
                {
                    if (unit == null || !unit.isAlive()) continue;
                    unit.kingdom = null;
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning("[DebugPanel] 全场强制战斗异常: " + e.Message);
            }
        }

        // ============================================================
        //  Tab3: 单位调试
        // ============================================================
        private void DrawActorDebug()
        {
            GUILayout.Label(UILocalization.Get("debug_actor_info"), GUILayout.MinHeight(22f));

            // 游戏内选中单位
            Actor gameSelected = GetSelectedActor();
            if (gameSelected != null)
            {
                GUILayout.BeginHorizontal();
                DrawStatusRow(UILocalization.Get("debug_actor_sel"), Code.Realm.TitleSuffixManager.GetBaseName(gameSelected) + " (ID:" + gameSelected.id + ")", Color.cyan);
                if (GUILayout.Button(UILocalization.Get("debug_actor_take"), GUILayout.Width(60f), GUILayout.MinHeight(22f)))
                {
                    _debugActor = gameSelected;
                    SetStatus(gameSelected.getName());
                }
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_actor_list"), GUILayout.MinHeight(22f));
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_refresh"), GUILayout.MinHeight(24f)))
            {
                RefreshActorList();
                SetStatus(string.Format(UILocalization.Get("debug_actor_count"), _actorListCache.Count));
            }
            GUILayout.EndHorizontal();

            // 单位列表（滚动选择）
            if (_actorListDirty) RefreshActorList();
            if (_actorListCache.Count > 0)
            {
                GUILayout.BeginVertical(GUI.skin.box);
                _actorListScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_actorListScroll, GUILayout.Height(180f), GUILayout.ExpandHeight(false)),
                    new Rect(_windowRect.x + 4f, _windowRect.y + 24f, _windowRect.width - 8f, _windowRect.height - 32f));   // v0.26.95：触控滚动
                for (int i = 0; i < _actorListCache.Count; i++)
                {
                    Actor a = _actorListCache[i];
                    if (a == null || !a.isAlive()) continue;
                    int tier = CultivationData.GetRealmTier(a);
                    string tierName = tier > 0 ? UILocalization.GetTierName(tier) : "-";
                    GUI.color = (a == _debugActor) ? new Color(0.4f, 0.7f, 1f) : new Color(0.8f, 0.8f, 0.8f);
                    if (GUILayout.Button(string.Format("{0}  |  {1}  |  {2:F0}", Code.Realm.TitleSuffixManager.GetBaseName(a), tierName, CultivationData.GetEnergy(a)), GUILayout.MinHeight(22f)))
                    {
                        _debugActor = a;
                        SetStatus(a.getName());
                    }
                    GUI.color = Color.white;
                }
                Code.UI.DSUIScroll.End();
                GUILayout.EndVertical();
            }

            GUILayout.Space(10f);
            if (_debugActor == null || !_debugActor.isAlive())
            {
                GUILayout.Label(UILocalization.Get("debug_actor_none"), GUILayout.MinHeight(20f));
                return;
            }

            Actor actor = _debugActor;
            int curTier = CultivationData.GetRealmTier(actor);
            int geneCount = CultivationData.GetUnlockedElements(actor) != null ? CultivationData.GetUnlockedElements(actor).Count : 0;

            DrawStatusRow("Name", actor.getName() + " (ID:" + actor.id + ")", Color.white);
            DrawStatusRow("Awakened", CultivationData.IsAwakened(actor) ? "Yes" : "No", Color.white);
            DrawStatusRow("Tier", curTier > 0 ? curTier + " - " + UILocalization.GetTierName(curTier) : "Mortal", Color.cyan);
            DrawStatusRow("Qi", CultivationData.GetEnergy(actor).ToString("F0"), Color.yellow);
            DrawStatusRow("Turbulence", CultivationData.GetTurbulence(actor).ToString("F1"), CultivationData.GetTurbulence(actor) >= 70f ? Color.red : Color.green);
            DrawStatusRow("Mastery", CultivationData.GetMastery(actor).ToString("F1") + "/100", Color.cyan);
            DrawStatusRow("DeepAwaken", CultivationData.GetEnlightenmentExp(actor).ToString("F0"), new Color(0.7f, 0.55f, 1f));
            DrawStatusRow("Genes", geneCount.ToString(), Color.white);

            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_awaken"), GUILayout.MinHeight(26f)))
            {
                bool ok = CultivationData.IsAscended(actor) || RealmJudge.AwakenMortal(actor);
                if (ok) AnnualTickManager.RegisterCultivator(actor);
                SetStatus(ok ? "Awaken OK" : "Awaken Fail");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_break"), GUILayout.MinHeight(26f)))
            {
                var result = RealmJudge.DoBreakthrough(actor);
                SetStatus("Breakthrough: " + result);
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_enlighten"), GUILayout.MinHeight(26f)))
            {
                var result = RealmJudge.DoEnlightenmentBreakthrough(actor);
                SetStatus("Enlighten: " + result);
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            for (int t = 1; t <= 13; t += 3)
            {
                int tier = t;
                if (GUILayout.Button(string.Format(UILocalization.Get("debug_actor_set_tier"), tier), GUILayout.MinHeight(26f)))
                {
                    ForceSetTier(actor, tier);
                    SetStatus(string.Format("Tier -> {0} {1}", tier, UILocalization.GetTierName(tier)));
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_qi_100m"), GUILayout.MinHeight(26f)))
            {
                CultivationData.SetEnergy(actor, CultivationData.GetEnergy(actor) + 100000000f);
                SetStatus("Qi +1e8");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_qi_fill"), GUILayout.MinHeight(26f)))
            {
                float next = RealmJudge.GetQiThreshold(curTier + 1);
                CultivationData.SetEnergy(actor, next);
                SetStatus("Qi -> " + next);
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_qi_zero"), GUILayout.MinHeight(26f)))
            {
                CultivationData.SetEnergy(actor, 0f);
                SetStatus("Qi = 0");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_turb20"), GUILayout.MinHeight(26f)))
            {
                CultivationData.SetTurbulence(actor, CultivationData.GetTurbulence(actor) + 20f);
                SetStatus("Turb +20");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_turb0"), GUILayout.MinHeight(26f)))
            {
                CultivationData.SetTurbulence(actor, 0f);
                SetStatus("Turb = 0");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_mastery"), GUILayout.MinHeight(26f)))
            {
                CultivationData.SetMastery(actor, 100f);
                SetStatus("Mastery = 100");
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(UILocalization.Get("debug_actor_unlock_all"), GUILayout.MinHeight(26f)))
            {
                int cnt = UnlockAllGenes(actor);
                SetStatus("Unlocked " + cnt + " elements");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_unlock_truth"), GUILayout.MinHeight(26f)))
            {
                // v0.26.9：旧 gene_life_sublimation 已于 v0.26.0 作废（GetById 返回 null），
                // 改解锁现役「超能本源 α」——否则按钮只是往 ds_elem_unlocked 里塞一个死 id
                CultivationData.UnlockElement(actor, "gene_super_source");
                SetStatus(UILocalization.CurrentLanguage == "en" ? "Source gene unlocked" : "本源基因已解锁");
            }
            if (GUILayout.Button(UILocalization.Get("debug_actor_export"), GUILayout.MinHeight(26f)))
            {
                ExportRawData(actor);
                SetStatus("Exported to log");
            }
            GUILayout.EndHorizontal();
        }

        // ============================================================
        //  Tab4: 全局数据
        // ============================================================
        private void DrawGlobalData()
        {
            //  使用全局统计快照，一次性遍历计算所有数据，避免UI多次遍历
            var snap = DSGlobalStats.GetStatsSnapshot();

            // ===== 全局统计卡片（顶部）=====
            GUILayout.Label(UILocalization.Get("debug_global_overview"), GUILayout.MinHeight(22f));
            DrawStatusRow(UILocalization.Get("stats_total_awakened"), string.Format("{0} / {1} ({2:F1}%)",
                snap.TotalAwakened, snap.TotalPopulation, snap.AwakenedRatio * 100f), Color.cyan);
            DrawStatusRow(UILocalization.Get("stats_total_breakthroughs"), snap.TotalBreakthroughs.ToString(), Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_total_awakenings"), snap.TotalAwakenings.ToString(), Color.green);
            DrawStatusRow(UILocalization.Get("stats_total_disasters"), snap.TotalDisasters.ToString(), Color.red);
            DrawStatusRow(UILocalization.Get("stats_total_ability_uses"), snap.TotalAbilityUses.ToString(), Color.magenta);
            DrawStatusRow(UILocalization.Get("stats_avg_turbulence"), string.Format("{0:F1}", snap.AverageTurbulence),
                snap.AverageTurbulence >= 50f ? Color.red : Color.green);
            DrawStatusRow(UILocalization.Get("stats_highest_tier"), snap.HighestTierReached > 0
                ? snap.HighestTierReached + " - " + UILocalization.GetTierName(snap.HighestTierReached)
                : "无", Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_total_kills"), string.Format("{0} / {1}", snap.TotalKills, snap.TotalAbilityKills), Color.white);

            // ===== 境界分布（增强：百分比 + 分组统计）=====
            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_global_dist"), GUILayout.MinHeight(22f));

            // 分组统计
            int lowTier = DSGlobalStats.GetLowTierCount(snap.TierDistribution);
            int midTier = DSGlobalStats.GetMidTierCount(snap.TierDistribution);
            int highTier = DSGlobalStats.GetHighTierCount(snap.TierDistribution);
            int ultraTier = DSGlobalStats.GetUltraTierCount(snap.TierDistribution);
            int trueTier = DSGlobalStats.GetTrueTierCount(snap.TierDistribution);
            DrawStatusRow(UILocalization.Get("stats_tier_low"), lowTier.ToString(), Color.gray);
            DrawStatusRow(UILocalization.Get("stats_tier_mid"), midTier.ToString(), Color.cyan);
            DrawStatusRow(UILocalization.Get("stats_tier_high"), highTier.ToString(), Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_tier_ultra"), ultraTier.ToString(), Color.magenta);
            DrawStatusRow(UILocalization.Get("stats_tier_truegod"), trueTier.ToString(), Color.red);

            GUILayout.Space(4f);
            int maxTierCount = 1;
            for (int i = 1; i <= 13; i++) if (snap.TierDistribution[i] > maxTierCount) maxTierCount = snap.TierDistribution[i];

            for (int t = 1; t <= 13; t++)
            {
                if (snap.TierDistribution[t] == 0) continue;
                float pct = snap.TotalAwakened > 0 ? (float)snap.TierDistribution[t] / snap.TotalAwakened * 100f : 0f;
                GUILayout.BeginHorizontal();
                GUILayout.Label(t + " " + UILocalization.GetTierName(t), DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(11), FontStyle.Normal, true), GUILayout.MinWidth(120f), GUILayout.ExpandWidth(true));
                float barWidth = (float)snap.TierDistribution[t] / maxTierCount * 180f;
                GUI.color = new Color(0.4f, 0.7f, 1f);
                GUILayout.Box("", GUILayout.Width(Mathf.Max(barWidth, 4f)), GUILayout.MinHeight(14f));
                GUI.color = Color.white;
                GUILayout.Label(string.Format("{0} ({1:F1}%)", snap.TierDistribution[t], pct), DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(11), FontStyle.Normal, true), GUILayout.MinWidth(80f), GUILayout.ExpandWidth(true));
                GUILayout.EndHorizontal();
            }

            // ===== 基因分布（横向条形图 + 连锁数）=====
            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("stats_gene_dist"), GUILayout.MinHeight(22f));

            DrawStatusRow(UILocalization.Get("stats_total_linkages"), snap.TotalGeneLinkages.ToString(), Color.yellow);

            GUILayout.Space(4f);
            if (snap.GeneDistribution != null && snap.GeneDistribution.Count > 0)
            {
                // 找出最大值用于条形图缩放
                int maxElemCount = 1;
                foreach (var kv in snap.GeneDistribution)
                    if (kv.Value > maxElemCount) maxElemCount = kv.Value;

                // 按掌握人数降序排列
                var sortedElems = new List<KeyValuePair<string, int>>(snap.GeneDistribution);
                sortedElems.Sort((a, b) => b.Value.CompareTo(a.Value));

                foreach (var kv in sortedElems)
                {
                    var elemInfo = ElementDef.GetById(kv.Key);
                    string elemName = elemInfo != null ? elemInfo.NameZh : kv.Key;
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(elemName, DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(11), FontStyle.Normal, true), GUILayout.MinWidth(80f), GUILayout.ExpandWidth(true));
                    float barWidth = (float)kv.Value / maxElemCount * 180f;
                    GUI.color = new Color(0.6f, 0.8f, 1f);
                    GUILayout.Box("", GUILayout.Width(Mathf.Max(barWidth, 4f)), GUILayout.MinHeight(14f));
                    GUI.color = Color.white;
                    GUILayout.Label(kv.Value.ToString(), DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(11), FontStyle.Normal, true), GUILayout.MinWidth(40f), GUILayout.ExpandWidth(true));
                    GUILayout.EndHorizontal();
                }
            }
            else
            {
                GUILayout.Label(UILocalization.Get("stats_no_gene_data"), GUILayout.MinHeight(18f));
            }

            // ===== 组织与灾变（增强）=====
            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_global_sects"), GUILayout.MinHeight(22f));
            try
            {
                var sects = Sect.SectManager.GetAllSects();
                if (sects != null && sects.Count > 0)
                {
                    // 组织总人数/平均境界统计
                    int totalSectMembers = 0;
                    float totalSectTier = 0f;
                    int sectTierCount = 0;
                    foreach (var s in sects)
                    {
                        if (s == null || s.MemberIds == null) continue;
                        totalSectMembers += s.MemberIds.Count;
                        foreach (long mid in s.MemberIds)
                        {
                            try
                            {
                                Actor m = SystemManagerExtensions.FindActorById(mid);
                                if (m != null && m.isAlive())
                                {
                                    totalSectTier += CultivationData.GetRealmTier(m);
                                    sectTierCount++;
                                }
                            }
                            catch { }
                        }
                    }
                    float avgSectTier = sectTierCount > 0 ? totalSectTier / sectTierCount : 0f;
                    DrawStatusRow(UILocalization.Get("stats_sect_total"), string.Format("{0} / {1}", sects.Count, totalSectMembers), Color.cyan);
                    DrawStatusRow(UILocalization.Get("stats_sect_avg_tier"), string.Format("{0:F1}", avgSectTier), Color.yellow);

                    GUILayout.Space(4f);
                    foreach (var s in sects)
                    {
                        if (s == null) continue;
                        DrawStatusRow(s.Name, string.Format("{0} members, Heritage: {1}", s.MemberIds != null ? s.MemberIds.Count : 0, s.HeritageGen), Color.white);
                    }
                }
                else
                {
                    GUILayout.Label("(none)", GUILayout.MinHeight(18f));
                }
            }
            catch (Exception e) { DSDebug.Warning("DrawGlobalData sects Error: " + e.Message); }

            // 灾变统计
            GUILayout.Space(4f);
            GUILayout.Label(UILocalization.Get("stats_disaster"), GUILayout.MinHeight(22f));
            DrawStatusRow(UILocalization.Get("stats_total_disasters"), snap.TotalDisasters.ToString(), Color.red);
            DrawStatusRow(UILocalization.Get("stats_active_rifts"), snap.ActiveRifts.ToString(), Color.yellow);
            DrawStatusRow(UILocalization.Get("stats_barrier"), string.Format("{0:F1}% ({1})",
                snap.BarrierIntegrity, Disaster.DisasterManager.GetBarrierStatus()),
                snap.BarrierIntegrity > 50f ? Color.green : Color.red);

            // ===== 真神纪元系统（新增）=====
            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("stats_truegod_era"), GUILayout.MinHeight(22f));
            try
            {
                int currentEra = RealmJudge.GetCurrentEra();
                string eraName = RealmJudge.GetEraName(currentEra);
                var dominator = RealmJudge.GetCurrentDominator();

                DrawStatusRow(UILocalization.Get("stats_current_era"), string.Format(UILocalization.Get("debug_current_era"), currentEra), Color.cyan);
                DrawStatusRow(UILocalization.Get("stats_era_name"), eraName, Color.cyan);
                if (dominator != null)
                {
                    DrawStatusRow(UILocalization.Get("stats_era_dominator"), string.Format(UILocalization.Get("debug_dominator_info"), dominator.Name, dominator.Energy, dominator.ElementCount), Color.yellow);
                }
                else
                {
                    DrawStatusRow(UILocalization.Get("stats_era_dominator"), UILocalization.Get("stats_chaos_no_master"), Color.gray);
                }

                // 纪元历史（最近3个纪元）
                GUILayout.Space(4f);
                GUILayout.Label(UILocalization.Get("debug_era_history"), GUILayout.MinHeight(18f));
                for (int era = currentEra; era >= Mathf.Max(1, currentEra - 2); era--)
                {
                    var history = RealmJudge.GetEraHistory(era);
                    string eraDisplayName = RealmJudge.GetEraName(era);
                    if (history != null && history.Count > 0)
                    {
                        var lastDom = history[history.Count - 1];
                        DrawStatusRow(string.Format(UILocalization.Get("debug_era_item"), era), string.Format(UILocalization.Get("debug_era_dominator"), lastDom.Name, history.Count), new Color(0.7f, 0.7f, 0.9f));
                    }
                    else
                    {
                        DrawStatusRow(string.Format(UILocalization.Get("debug_era_item"), era), UILocalization.Get("stats_chaos_no_master"), Color.gray);
                    }
                }
            }
            catch (Exception e) { DSDebug.Warning("DrawGlobalData era Error: " + e.Message); }

            // ===== 真神神殿（已有，保留）=====
            GUILayout.Space(8f);
            GUILayout.Label(UILocalization.Get("debug_global_pantheon"), GUILayout.MinHeight(22f));
            try
            {
                var gods = TrueGodManager.GetAllTrueGods();
                if (gods != null && gods.Count > 0)
                {
                    foreach (var g in gods)
                    {
                        if (g == null) continue;
                        DrawStatusRow(g.Name, string.Format("{0} · Qi:{1:F0}", g.Race, g.Qi), Color.yellow);
                    }
                }
                else
                {
                    GUILayout.Label("(none)", GUILayout.MinHeight(18f));
                }

                GUILayout.Space(4f);
                if (GUILayout.Button(UILocalization.Get("debug_global_clear"), GUILayout.MinHeight(24f)))
                {
                    TrueGodManager.ClearAllTrueGods();
                    SetStatus("Pantheon cleared");
                }
            }
            catch (Exception e) { DSDebug.Warning("DrawGlobalData pantheon Error: " + e.Message); }

            // ===== 数据导出按钮（新增）=====
            GUILayout.Space(8f);
            if (GUILayout.Button(UILocalization.Get("stats_export"), GUILayout.MinHeight(28f)))
            {
                ExportGlobalStats(snap);
                SetStatus(UILocalization.Get("stats_export_done"));
            }
        }

        /// <summary>导出全局统计数据到控制台日志</summary>
        private void ExportGlobalStats(GlobalStatsSnapshot snap)
        {
            try
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine(UILocalization.Get("debug_export_header"));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_awakened"), snap.TotalAwakened, snap.TotalPopulation, snap.AwakenedRatio * 100f));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_breakthroughs"), snap.TotalBreakthroughs));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_awakenings"), snap.TotalAwakenings));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_disasters"), snap.TotalDisasters));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_ability_uses"), snap.TotalAbilityUses));
                sb.AppendLine(string.Format(UILocalization.Get("debug_avg_turbulence"), snap.AverageTurbulence));
                sb.AppendLine(string.Format(UILocalization.Get("debug_highest_tier"), snap.HighestTierReached));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_kills"), snap.TotalKills, snap.TotalAbilityKills));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_combos"), snap.TotalGeneLinkages));
                int totalGeneUsers = 0;
                foreach (var kv in snap.GeneDistribution) totalGeneUsers += kv.Value;
                sb.AppendLine(string.Format("Gene Users: {0}", totalGeneUsers));
                sb.AppendLine(string.Format(UILocalization.Get("debug_total_sects"), snap.TotalSects));
                sb.AppendLine(string.Format(UILocalization.Get("debug_active_rifts"), snap.ActiveRifts));
                sb.AppendLine(string.Format(UILocalization.Get("debug_barrier_integrity"), snap.BarrierIntegrity));
                sb.AppendLine(string.Format(UILocalization.Get("debug_true_god_count"), snap.TrueGodCount));
                sb.AppendLine(string.Format(UILocalization.Get("debug_current_era_info"), RealmJudge.GetCurrentEra(), RealmJudge.GetEraName(RealmJudge.GetCurrentEra())));
                var dom = RealmJudge.GetCurrentDominator();
                if (dom != null) sb.AppendLine(string.Format(UILocalization.Get("debug_era_dominator_info"), dom.Name, dom.Energy, dom.ElementCount));

                sb.AppendLine(UILocalization.Get("debug_tier_distribution"));
                for (int t = 1; t <= 13; t++)
                {
                    if (snap.TierDistribution[t] > 0)
                        sb.AppendLine(string.Format(UILocalization.Get("debug_tier_item"), t, UILocalization.GetTierName(t), snap.TierDistribution[t]));
                }

                sb.AppendLine(UILocalization.Get("debug_element_distribution"));
                if (snap.GeneDistribution != null)
                {
                    foreach (var kv in snap.GeneDistribution)
                    {
                        var elemInfo = ElementDef.GetById(kv.Key);
                        string name = elemInfo != null ? elemInfo.NameZh : kv.Key;
                        sb.AppendLine($"  {name}: {kv.Value}");
                    }
                }

                sb.AppendLine("==============================================");
                DSDebug.Verbose(sb.ToString());
            }
            catch (Exception e)
            {
                DSDebug.Warning("ExportGlobalStats Error: " + e.Message);
            }
        }

        // ============================================================
        //  辅助方法
        // ============================================================
        private string FindActorNameById(long id)
        {
            try
            {
                var units = World.world?.units?.units_only_alive;
                if (units != null)
                {
                    foreach (var a in units)
                    {
                        if (a != null && a.isAlive() && a.getID() == id) return a.getName();
                    }
                }
            }
            catch (Exception e) { DSDebug.Warning("FindActorNameById Error: " + e.Message); }
            return UILocalization.Get("debug_sect_fallen");
        }

        private void RefreshActorList()
        {
            _actorListCache.Clear();
            _actorListDirty = false;
            try
            {
                var units = World.world?.units?.units_only_alive;
                if (units == null) return;
                foreach (var a in units)
                {
                    if (a == null || !a.isAlive()) continue;
                    if (!CultivationData.IsAscended(a)) continue;
                    _actorListCache.Add(a);
                }
            }
            catch (Exception e) { DSDebug.Warning("RefreshActorList Error: " + e.Message); }
        }

        private int UnlockAllGenes(Actor actor)
        {
            int cnt = 0;
            if (actor == null) return 0;
            try
            {
                var all = ElementDef.AllElements;
                if (all == null) return 0;
                foreach (var el in all)
                {
                    if (!CultivationData.IsElementUnlocked(actor, el.Id))
                    {
                        CultivationData.UnlockElement(actor, el.Id);
                        cnt++;
                    }
                }
                GeneLinkageSystem.CheckAllLinkages(actor);
            }
            catch (Exception e) { DSDebug.Warning("UnlockAllGenes Error: " + e.Message); }
            return cnt;
        }

        private void ForceSetTier(Actor actor, int tier)
        {
            if (actor == null) return;
            try
            {
                CultivationData.SetRealmTier(actor, tier, allowBigJump: true);
                TraitManager.SetRealmTrait(actor, tier);
                if (!CultivationData.IsAscended(actor))
                {
                    CultivationData.SetEnergy(actor, RealmJudge.GetQiThreshold(tier));
                    CultivationData.SetAwakened(actor, true);
                    AnnualTickManager.RegisterCultivator(actor);
                }
            }
            catch (Exception e) { DSDebug.Warning("ForceSetTier Error: " + e.Message); }
        }
        private void DrawStatusRow(string label, string value, Color valueColor)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, DSGUIStylePool.Label(Code.Core.GeneCultivationConfig.ScaleFont(11), FontStyle.Normal, true), GUILayout.MinWidth(160f), GUILayout.ExpandWidth(true));
            GUI.color = valueColor;
            GUILayout.Label(value, GUILayout.MinHeight(20f));
            GUI.color = Color.white;
            GUILayout.EndHorizontal();
        }

        private Actor GetSelectedActor()
        {
            try
            {
                if (MapBox.instance != null)
                {
                    var selectedField = typeof(MapBox).GetField("selected_actor",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (selectedField != null)
                    {
                        Actor actor = selectedField.GetValue(MapBox.instance) as Actor;
                        if (actor != null && actor.isAlive()) return actor;
                    }
                }
            }
            catch { }
            return null;
        }

        private int ForceAwaken(int count)
        {
            if (World.world == null || World.world.units == null) return 0;

            int awakened = 0;
            try
            {
                if (!WorldSafe.TryGetAliveUnits(out var aliveUnits)) return 0;

                foreach (var actor in aliveUnits)
                {
                    if (awakened >= count) break;
                    if (actor == null || !actor.isAlive()) continue;
                    if (!RealmJudge.CanAwaken(actor)) continue;
                    if (CultivationData.IsAscended(actor)) continue;

                    if (RealmJudge.AwakenMortal(actor))
                    {
                        AnnualTickManager.RegisterCultivator(actor);
                        awakened++;
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Error($"ForceAwaken Error: {e.Message}");
            }
            return awakened;
        }

        private void ExportRawData(Actor actor)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_data_header"), Code.Realm.TitleSuffixManager.GetBaseName(actor), actor.id));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_tier"), CultivationData.GetRealmTier(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_energy"), CultivationData.GetEnergy(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_turbulence"), CultivationData.GetTurbulence(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_affinity"), ""));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_sect"), CultivationData.GetSectId(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_sect_rank"), CultivationData.GetSectRank(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_anchor"), CultivationData.GetAnchorMind(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_enlightenment"), CultivationData.GetEnlightenmentExp(actor)));
                sb.AppendLine(string.Format(UILocalization.Get("debug_raw_enlightenment_duration"), CultivationData.GetEnlightenmentDuration(actor)));

                sb.AppendLine(UILocalization.Get("debug_mod_traits"));
                if (actor.traits != null)
                {
                    foreach (ActorTrait trait in actor.traits)
                        if (trait != null && trait.id != null && trait.id.StartsWith("ds_"))
                            sb.AppendLine($"  {trait.id}");
                }

                DSDebug.Verbose(sb.ToString());
            }
            catch (Exception e)
            {
                DSDebug.Error($"ExportRawData Error: {e.Message}");
            }
        }

        private void SetStatus(string msg)
        {
            _statusMessage = msg;
            _statusTimer = 3f;
        }
        // ============================================================

    }
}



