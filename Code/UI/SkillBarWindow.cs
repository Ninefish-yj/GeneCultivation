// ============================================================
// v0.36.0: RPG skill bar for the 156 signature arts
//   - pure IMGUI, own style (DSUITheme / DSGUIStylePool)
//   - lists 12 categories x 13 tiers, locks tiers above the actor's realm
//   - click to cast (uses PrototypeSkillTable.CastSpecific)
//   - optional First Person (3D) awareness via reflection only:
//     no static reference to the 3D mod, no copied logic.
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Realm;

namespace Code.UI
{
    public static class SkillBarWindow
    {
        private static bool _visible;
        private static Rect _rect = new Rect(120f, 120f, 560f, 420f);
        private static Vector2 _scroll;
        private static int _cat;
        private static float _lastCastTime;
        private static Actor _lastActor;   // v0.36.2: keep the last valid selection so the bar stays usable
        private const float CastCooldown = 0.8f;

        public static bool IsVisible() { return _visible; }

        public static void Toggle() { _visible = !_visible; }

        public static void Show() { _visible = true; }

        public static void Hide() { _visible = false; }

        private static Actor Selected()
        {
            try
            {
                var t = typeof(UnitWindow);
                var instF = t.GetField("instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                object inst = instF != null ? instF.GetValue(null) : null;
                if (inst == null) return null;
                var aF = t.GetField("actor", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                return aF != null ? aF.GetValue(inst) as Actor : null;
            }
            catch (System.Exception) { return null; }
        }

        public static void OnGUI()
        {
            if (_visible && Input.GetKeyDown(KeyCode.Escape)) { _visible = false; return; }
            if (!_visible) return;
            try
            {
                Actor actor = Selected();
                if (actor != null && actor.isAlive()) _lastActor = actor;
                else if (_lastActor != null && !_lastActor.isAlive()) _lastActor = null;
                if (actor == null) actor = _lastActor;   // 未选中时沿用上次的单位
                int tier = actor != null ? CultivationData.GetRealmTier(actor) : 0;
                bool canUse = PossessionGate.CanUse(actor);
                string title = actor != null
                    ? "技能库 · " + actor.getName() + "（" + UILocalization.GetTierName(Mathf.Max(1, tier)) + "）"
                      + (PossessionGate.HasPossession() ? (canUse ? " · 操控中" : " · 未操控") : "")
                    : "技能库 · 未选中单位";
                _rect = GUI.Window(0x5C1BB4, _rect, id => DrawWindow(actor, tier, canUse), title);
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[SkillBar] " + e.Message);
            }
        }

        private static void DrawWindow(Actor actor, int actorTier, bool canUse)
        {
            try
            {
                // category tabs
                GUILayout.BeginHorizontal();
                for (int i = 0; i < PrototypeSkillTable.Categories.Length; i++)
                {
                    bool on = _cat == i;
                    GUI.color = on ? DSUITheme.AccentBlue : DSUITheme.BodyText;
                    if (GUILayout.Button(PrototypeSkillTable.Categories[i], GUILayout.Height(24f)))
                        _cat = i;
                }
                GUI.color = Color.white;
                GUILayout.EndHorizontal();

                GUILayout.Space(4f);
                if (actor == null)
                {
                    GUILayout.Label("先点选一个单位（点它打开单位面板）再按 F9；选中后这里会列出 156 条本命技。");
                }
                else if (!canUse)
                {
                    GUILayout.Label("该单位尚未被操控：在第一人称中操控它之后才能施展（当前只显示技能表）。");
                }
                _scroll = GUILayout.BeginScrollView(_scroll);
                var list = PrototypeSkillTable.ByCategory(_cat);
                for (int i = 0; i < list.Count; i++)
                {
                    ProtoSkill s = list[i];
                    bool locked = s.Tier > actorTier;
                    GUILayout.BeginHorizontal();
                    GUI.color = locked ? new Color(0.45f, 0.45f, 0.5f) : DSUITheme.BodyText;
                    GUILayout.Label(UILocalization.GetTierName(s.Tier), GUILayout.Width(64f));
                    GUILayout.Label(s.NameZh, GUILayout.Width(140f));
                    GUILayout.Label(locked ? "未解锁" : s.DescZh, GUILayout.ExpandWidth(true));
                    GUI.color = Color.white;

                    if (!locked && actor != null)
                    {
                        GUI.enabled = canUse;
                        if (GUILayout.Button(canUse ? "施展" : "未操控", GUILayout.Width(56f), GUILayout.Height(22f)))
                        {
                            if (Time.unscaledTime - _lastCastTime >= CastCooldown)
                            {
                                _lastCastTime = Time.unscaledTime;
                                string reason;
                                if (!PrototypeSkillTable.CastSpecific(actor, s, out reason))
                                    DSDebug.Warning("[SkillBar] 施展失败: " + reason);
                            }
                        }
                        GUI.enabled = true;
                    }
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndScrollView();

                GUI.DragWindow(new Rect(0f, 0f, _rect.width, 22f));
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[SkillBar] draw: " + e.Message);
            }
        }
    }
}
