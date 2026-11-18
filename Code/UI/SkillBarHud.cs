// ============================================================
// 当前单位图鉴超能 HUD：单槽显示、点击/数字键 1 施放、图鉴详情入口。
// ============================================================
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Realm;

namespace Code.UI
{
    public static class SkillBarHud
    {
        private static float _lastCast = -999f;
        private const float CastCooldown = 0.75f;
        private const float SlotSize = 46f;
        private const float SlotGap = 4f;

        private static ProtoSkill _skill;
        private static Actor _slotActor;
        private static int _slotTier = -1;
        private static GUIStyle _slotStyle;

        /// <summary>取当前单位窗实例，兼容字段与属性两种游戏版本。</summary>
        internal static UnitWindow CurrentWindow()
        {
            try
            {
                var type = typeof(UnitWindow);
                var instanceField = type.GetField("instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                object instance = instanceField != null ? instanceField.GetValue(null) : null;
                if (instance == null)
                {
                    var instanceProperty = type.GetProperty("instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    if (instanceProperty != null) instance = instanceProperty.GetValue(null, null);
                }
                return instance as UnitWindow;
            }
            catch (System.Exception) { return null; }
        }

        private static Actor ControlledActor()
        {
            try
            {
                UnitWindow window = CurrentWindow();
                if (window == null) return null;
                Actor actor = UnitWindowIntegration.GetUnitActor(window);
                if (actor == null || !actor.isAlive()) return null;
                return PossessionGate.CanUse(actor) ? actor : null;
            }
            catch (System.Exception) { return null; }
        }

        private static void RefreshSkill(Actor actor, int tier)
        {
            ProtoSkill bound = null;
            try { bound = PrototypeSkillTable.ForActor(actor); }
            catch (System.Exception e) { DSDebug.Verbose("[异常] " + e.Message); }

            string oldId = _skill != null ? _skill.Id : null;
            string newId = bound != null ? bound.Id : null;
            if (_slotActor == actor && _slotTier == tier
                && string.Equals(oldId, newId, System.StringComparison.Ordinal)) return;

            _slotActor = actor;
            _slotTier = tier;
            _skill = bound;
        }

        public static void HandleInput()
        {
            Actor actor = ControlledActor();
            if (actor == null || SkillBarWindow.IsVisible()) return;
            if (Input.GetKeyDown(KeyCode.Alpha1)) Cast(actor);
        }

        private static void Cast(Actor actor)
        {
            if (actor == null || _skill == null) return;
            if (Time.unscaledTime - _lastCast < CastCooldown) return;
            _lastCast = Time.unscaledTime;
            string reason;
            if (!PrototypeSkillTable.CastSpecific(actor, _skill, out reason))
                DSDebug.Verbose("[SkillHud] " + reason);
        }

        public static void OnGUI()
        {
            try
            {
                Actor actor = ControlledActor();
                if (actor == null) return;
                int tier = CultivationData.GetRealmTier(actor);
                RefreshSkill(actor, tier);

                float totalW = SlotSize + SlotGap + 84f;
                float x = (Screen.width - totalW) * 0.5f;
                float y = Screen.height - SlotSize - 26f;

                if (_slotStyle == null)
                {
                    _slotStyle = new GUIStyle(GUI.skin.button);
                    _slotStyle.alignment = TextAnchor.MiddleCenter;
                    _slotStyle.fontSize = 10;
                    _slotStyle.wordWrap = true;
                }

                bool hasSkill = _skill != null;
                Rect slotRect = new Rect(x, y, SlotSize, SlotSize);
                string label = hasSkill ? "1\n" + Short(_skill) : "1\n未绑定";
                try
                {
                    GUI.enabled = hasSkill;
                    if (GUI.Button(slotRect, label, _slotStyle)) Cast(actor);
                }
                finally { GUI.enabled = true; }

                if (!hasSkill)
                    GUI.Label(new Rect(x - 46f, y - 22f, 170f, 20f), "未绑定图鉴超能", GUI.skin.label);

                Rect codexButton = new Rect(x + SlotSize + SlotGap, y, 76f, SlotSize);
                if (GUI.Button(codexButton, "图鉴", GUI.skin.button)) SkillBarWindow.Toggle();

                try
                {
                    if (Code.Compat.FirstPersonBag.Present())
                    {
                        int free = Code.Compat.FirstPersonBag.FreeSlots(actor);
                        GUI.Label(new Rect(codexButton.xMax + 4f, y + 14f, 90f, 20f), "背包空位 " + free, GUI.skin.label);
                    }
                }
                catch (System.Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[SkillHud] " + e.Message);
            }
        }

        private static string Short(ProtoSkill skill)
        {
            if (skill == null) return "";
            string name = string.IsNullOrEmpty(skill.NameZh) ? skill.NameEn : skill.NameZh;
            if (string.IsNullOrEmpty(name)) return "技";
            int cut = name.IndexOf('·');
            if (cut >= 0 && cut + 1 < name.Length) name = name.Substring(cut + 1);
            return name.Length > 4 ? name.Substring(0, 4) : name;
        }
    }
}
