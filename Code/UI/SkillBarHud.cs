// ============================================================
// v0.37.0: persistent 7-slot skill HUD (vanilla skin)
//   - shows only for the unit the player controls (possession gate)
//   - slots 1..7 = the last seven arts of the actor's path up to its realm
//   - cast by clicking a slot or pressing 1..7
//   - a "技能库" button opens the full 156-art library window
// ============================================================
using System.Collections.Generic;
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
        private const int Slots = 7;
        private const float SlotSize = 46f;
        private const float SlotGap = 4f;

        private static readonly List<ProtoSkill> _slots = new List<ProtoSkill>();
        // v0.49.0：记录槽位对应的单位/境界，避免图鉴技能阶位高于境界时每帧重建
        private static Actor _slotActor;
        private static int _slotTier = -1;

        // v0.39.7: 修复手机闪退——slotStyle 从每帧 new 改成静态缓存（GC 压力大导致 OOM）
        private static GUIStyle _slotStyle;

        /// <summary>v0.48.7：取当前单位窗实例（字段/属性双兼容），供 HUD 与技能库共用。</summary>
        internal static UnitWindow CurrentWindow()
        {
            try
            {
                var t = typeof(UnitWindow);
                var instF = t.GetField("instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                object inst = instF != null ? instF.GetValue(null) : null;
                if (inst == null)
                {
                    var instP = t.GetProperty("instance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    if (instP != null) inst = instP.GetValue(null, null);
                }
                return inst as UnitWindow;
            }
            catch (System.Exception) { return null; }
        }

        private static Actor ControlledActor()
        {
            try
            {
                UnitWindow window = CurrentWindow();
                if (window == null) return null;
                // v0.48.7：0.51.x 的 actor 是属性，旧代码只取字段导致恒为 null（技能栏永不显示）
                Actor a = UnitWindowIntegration.GetUnitActor(window);
                if (a == null || !a.isAlive()) return null;
                return PossessionGate.CanUse(a) ? a : null;
            }
            catch (System.Exception) { return null; }
        }

        private static void RefreshSlots(Actor actor, int tier)
        {
            _slots.Clear();
            _slotActor = actor;
            _slotTier = tier;
            if (actor == null) return;
            try
            {
                // v0.49.0：优先展示该单位绑定的图鉴超能（独立效果/代价）
                ProtoSkill bound = PrototypeSkillTable.ForActor(actor);
                if (bound != null && bound.Id != null && bound.Id.StartsWith("cx_"))
                {
                    _slots.Add(bound);
                    return;
                }
                int cat = PrototypeSkillTable.CategoryIndexOf(actor);
                var all = PrototypeSkillTable.ByCategory(cat);
                var usable = new List<ProtoSkill>();
                for (int i = 0; i < all.Count; i++)
                    if (all[i].Tier <= tier) usable.Add(all[i]);
                int start = Mathf.Max(0, usable.Count - Slots);
                for (int i = start; i < usable.Count; i++) _slots.Add(usable[i]);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>Keyboard input: 1..7 cast the matching slot. Called from the UI input host.</summary>
        public static void HandleInput()
        {
            Actor actor = ControlledActor();
            if (actor == null) return;
            if (SkillBarWindow.IsVisible()) return;   // do not steal keys while the library is open
            for (int i = 0; i < Slots; i++)
            {
                if (!Input.GetKeyDown(KeyCode.Alpha1 + i)) continue;
                Cast(actor, i);
                break;
            }
        }

        private static void Cast(Actor actor, int slot)
        {
            if (actor == null || slot < 0 || slot >= _slots.Count) return;
            if (Time.unscaledTime - _lastCast < CastCooldown) return;
            _lastCast = Time.unscaledTime;
            string reason;
            if (!PrototypeSkillTable.CastSpecific(actor, _slots[slot], out reason))
                DSDebug.Verbose("[SkillHud] " + reason);
        }

        public static void OnGUI()
        {
            try
            {
                Actor actor = ControlledActor();
                if (actor == null) return;
                int tier = CultivationData.GetRealmTier(actor);
                if (_slotActor != actor || _slotTier != tier) RefreshSlots(actor, tier);

                float totalW = Slots * (SlotSize + SlotGap) + 84f;
                float x = (Screen.width - totalW) * 0.5f;
                float y = Screen.height - SlotSize - 26f;

                // v0.39.7: 静态缓存，不再每帧 new（修复手机闪退）
                if (_slotStyle == null)
                {
                    _slotStyle = new GUIStyle(GUI.skin.button);
                    _slotStyle.alignment = TextAnchor.MiddleCenter;
                    _slotStyle.fontSize = 10;
                    _slotStyle.wordWrap = true;
                }

                for (int i = 0; i < Slots; i++)
                {
                    Rect r = new Rect(x + i * (SlotSize + SlotGap), y, SlotSize, SlotSize);
                    bool has = i < _slots.Count;
                    string label = has ? (i + 1) + "\n" + Short(_slots[i]) : (i + 1).ToString();
                    try
                    {
                        GUI.enabled = has;
                        if (GUI.Button(r, label, _slotStyle)) Cast(actor, i);
                    }
                    finally { GUI.enabled = true; }
                }

                Rect libBtn = new Rect(x + Slots * (SlotSize + SlotGap), y, 76f, SlotSize);
                if (GUI.Button(libBtn, "技能库", GUI.skin.button)) SkillBarWindow.Toggle();

                // v0.38.1: 有 3D 背包时，右侧标出空位（只读，不改变按键）
                try
                {
                    if (Code.Compat.FirstPersonBag.Present())
                    {
                        int free = Code.Compat.FirstPersonBag.FreeSlots(actor);
                        GUI.Label(new Rect(libBtn.xMax + 4f, y + 14f, 90f, 20f), "背包空位 " + free, GUI.skin.label);
                    }
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[SkillHud] " + e.Message);
            }
        }

        private static string Short(ProtoSkill s)
        {
            if (s == null) return "";
            string n = string.IsNullOrEmpty(s.NameZh) ? s.NameEn : s.NameZh;
            if (string.IsNullOrEmpty(n)) return "技";
            int cut = n.IndexOf('·');
            if (cut >= 0 && cut + 1 < n.Length) n = n.Substring(cut + 1);
            return n.Length > 4 ? n.Substring(0, 4) : n;
        }
    }
}
