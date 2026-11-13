// ============================================================
// v0.37.1: skill library window
//   - full 156-art list, opened from the HUD "技能库" button
//   - IMGUI layout is written so every Begin* is matched by an End*
//     even when a row throws (that was the "pushing more GUIClips
//     than you are popping" error).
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
        private static Rect _rect = new Rect(120f, 120f, 620f, 440f);
        private static Vector2 _scroll;
        private static int _cat;
        private static float _lastCastTime;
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
            if (_visible && Event.current != null && Event.current.type == EventType.KeyDown
                && Event.current.keyCode == KeyCode.Escape)
            {
                _visible = false;
                return;
            }
            if (!_visible) return;
            try
            {
                Actor actor = Selected();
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
            // 1) data first: never throw while inside a GUI group
            var list = new List<ProtoSkill>();
            try { list = PrototypeSkillTable.ByCategory(_cat); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            string hint = null;
            if (actor == null) hint = "先点选一个单位（点它打开单位面板）；选中后这里会列出 156 条本命技。";
            else if (!canUse) hint = "该单位尚未被操控：操控它之后才能施展（当前只显示技能表）。";

            // 2) tabs
            GUILayout.BeginHorizontal();
            try
            {
                for (int i = 0; i < PrototypeSkillTable.Categories.Length; i++)
                {
                    bool on = _cat == i;
                    GUI.color = on ? DSUITheme.AccentBlue : DSUITheme.BodyText;
                    if (GUILayout.Button(PrototypeSkillTable.Categories[i], GUILayout.Height(24f)))
                        _cat = i;
                }
            }
            finally
            {
                GUI.color = Color.white;
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(4f);
            if (hint != null) GUILayout.Label(hint);

            // v0.38.1: 若装了第一人称模组，显示其背包占用（只读，用于判断还能塞多少）
            try
            {
                if (Code.Compat.FirstPersonBag.Present() && actor != null)
                {
                    int used = Code.Compat.FirstPersonBag.UsedSlots(actor);
                    int free = Code.Compat.FirstPersonBag.FreeSlots(actor);
                    GUILayout.Label("随身背包：" + used + " 已用 / " + free + " 空位", GUI.skin.label);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            // 3) rows inside a scroll view: EndScrollView is guaranteed
            bool opened = false;
            try
            {
                _scroll = DSUIScroll.Begin(_scroll);
                opened = true;
                for (int i = 0; i < list.Count; i++)
                {
                    try
                    {
                        DrawRow(actor, actorTier, canUse, list[i]);
                    }
                    catch (System.Exception)
                    {
                        // a broken row must not leave a half-open horizontal group
                    }
                }
            }
            finally
            {
                if (opened) { try { DSUIScroll.End(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); } }
            }

            try { GUI.DragWindow(new Rect(0f, 0f, _rect.width, 22f)); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void DrawRow(Actor actor, int actorTier, bool canUse, ProtoSkill s)
        {
            if (s == null) return;
            bool locked = s.Tier > actorTier || actor == null;
            GUILayout.BeginHorizontal();
            try
            {
                GUI.color = locked ? new Color(0.45f, 0.45f, 0.5f) : DSUITheme.BodyText;
                GUILayout.Label(UILocalization.GetTierName(s.Tier), GUILayout.Width(64f));
                GUILayout.Label(s.NameZh ?? "", GUILayout.Width(140f));
                GUILayout.Label(locked ? "未解锁" : (s.DescZh ?? ""), GUILayout.ExpandWidth(true));
                GUI.color = Color.white;

                if (!locked)
                {
                    GUI.enabled = canUse;
                    if (GUILayout.Button(canUse ? "施展" : "未操控", GUILayout.Width(56f), GUILayout.Height(22f)))
                    {
                        if (Time.unscaledTime - _lastCastTime >= CastCooldown)
                        {
                            _lastCastTime = Time.unscaledTime;
                            string reason;
                            if (!PrototypeSkillTable.CastSpecific(actor, s, out reason))
                                DSDebug.Verbose("[SkillBar] " + reason);
                        }
                    }
                    GUI.enabled = true;
                }
            }
            finally
            {
                GUI.color = Color.white;
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }
        }
    }
}
