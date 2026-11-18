// ============================================================
// 当前单位图鉴详情窗：只展示并施放该单位显式绑定的 cx_ 能力。
// ============================================================
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.AbilityCodex;

namespace Code.UI
{
    public static class SkillBarWindow
    {
        private static bool _visible;
        private static Rect _rect = new Rect(120f, 120f, 560f, 460f);
        private static Vector2 _scroll;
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
                UnitWindow window = SkillBarHud.CurrentWindow();
                return window != null ? UnitWindowIntegration.GetUnitActor(window) : null;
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
                    ? "图鉴 · " + actor.getName() + "（" + UILocalization.GetTierName(Mathf.Max(1, tier)) + "）"
                      + (PossessionGate.HasPossession() ? (canUse ? " · 操控中" : " · 未操控") : "")
                    : "图鉴 · 未选中单位";
                _rect = GUI.Window(0x5C1BB4, _rect, id => DrawWindow(actor, canUse), title);
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[SkillBar] " + e.Message);
            }
        }

        private static void DrawWindow(Actor actor, bool canUse)
        {
            ProtoSkill skill = null;
            AbilityCodexEntry entry = null;
            try
            {
                skill = actor != null ? PrototypeSkillTable.ForActor(actor) : null;
                entry = AbilityCodexEffect.EntryOf(skill);
            }
            catch (System.Exception e) { DSDebug.Verbose("[异常] " + e.Message); }

            if (actor == null) GUILayout.Label("先点选一个单位（点它打开单位面板）。");
            else if (entry == null) GUILayout.Label("该单位尚未踏入修行，或未绑定图鉴超能。");
            else if (!canUse) GUILayout.Label("该单位尚未被操控：当前仅显示图鉴详情。");

            if (entry != null && canUse && GUILayout.Button("施展", GUILayout.Height(26f)))
            {
                if (Time.unscaledTime - _lastCastTime >= CastCooldown)
                {
                    _lastCastTime = Time.unscaledTime;
                    string reason;
                    if (!PrototypeSkillTable.CastSpecific(actor, skill, out reason))
                        DSDebug.Verbose("[SkillBar] " + reason);
                }
            }

            try
            {
                if (Code.Compat.FirstPersonBag.Present() && actor != null)
                {
                    int used = Code.Compat.FirstPersonBag.UsedSlots(actor);
                    int free = Code.Compat.FirstPersonBag.FreeSlots(actor);
                    GUILayout.Label("随身背包：" + used + " 已用 / " + free + " 空位", GUI.skin.label);
                }
            }
            catch (System.Exception e) { DSDebug.Verbose("[异常] " + e.Message); }

            bool opened = false;
            try
            {
                _scroll = DSUIScroll.Begin(_scroll);
                opened = true;
                if (entry != null) DrawDetails(entry);
            }
            finally
            {
                if (opened)
                {
                    try { DSUIScroll.End(); }
                    catch (System.Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
                }
            }

            try { GUI.DragWindow(new Rect(0f, 0f, _rect.width, 22f)); }
            catch (System.Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void DrawDetails(AbilityCodexEntry entry)
        {
            GUILayout.Label(entry.Name + " / " + entry.NameEn);
            GUILayout.Label("系别：" + SeriesName(entry.Series) + "    阶位：" + entry.Tier);
            GUILayout.Space(6f);
            GUILayout.Label("机制：" + entry.Mechanism);
            GUILayout.Label("场景：" + entry.Scene);
            GUILayout.Label("真实代价：" + entry.CostText);
            GUILayout.Label("克制：" + entry.Counter);
            if (!string.IsNullOrEmpty(entry.Note)) GUILayout.Label("备注：" + entry.Note);
        }

        private static string SeriesName(AbilitySeries series)
        {
            switch (series)
            {
                case AbilitySeries.Element: return "元素系";
                case AbilitySeries.Beast: return "兽系";
                case AbilitySeries.Body: return "躯体系";
                case AbilitySeries.Perception: return "感知系";
                case AbilitySeries.Mind: return "精神系";
                case AbilitySeries.Space: return "空间系";
                case AbilitySeries.Time: return "时间系";
                case AbilitySeries.Life: return "生命系";
                case AbilitySeries.Death: return "死亡系";
                case AbilitySeries.Fate: return "命运系";
                case AbilitySeries.Machine: return "机械系";
                case AbilitySeries.Concept: return "概念系";
                default: return "未知";
            }
        }
    }
}
