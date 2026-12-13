using System;
using System.Collections.Generic;
using Code.Combat.Fx;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 技能栏：选中已入修行的单位时，屏幕底部出现一排招式槽。
    /// 槽位只放招式，不放超能；招式以该单位当前持有的超能为前置。
    /// 1~9 键或点按释放，绑定本地保存，右键清除。释放全走 TechniqueCaster。
    /// </summary>
    public sealed class TechniqueBar : MonoBehaviour
    {
        private const int MaxSlots = 9;
        private const float BaseSlot = 52f;
        private const float BaseGap = 6f;
        private const float RefreshInterval = 0.25f;
        private const float HintGap = 0.5f;
        private const string PrefsPrefix = "ds_techbar_bind_";

        private readonly List<TechniqueDef> _known = new List<TechniqueDef>(MaxSlots);
        private readonly List<string> _slots = new List<string>(MaxSlots);
        private static readonly string[] _bindings = new string[MaxSlots];
        private static bool _bindingsLoaded;

        private Actor _unit;
        private string _unitEntryId;
        private float _nextRefresh;
        private static float _lastHintAt;

        private void Update()
        {
            try { HandleKeys(); }
            catch (Exception ex) { DSDebug.Verbose("[TechBar] key: " + ex.Message); }
        }

        private void OnGUI()
        {
            try { Draw(); }
            catch (Exception ex) { DSDebug.Verbose("[TechBar] gui: " + ex.Message); }
        }

        private static void LoadBindings()
        {
            if (_bindingsLoaded) return;
            for (int i = 0; i < MaxSlots; i++)
                _bindings[i] = PlayerPrefs.GetString(PrefsPrefix + i, "");
            _bindingsLoaded = true;
        }

        private static void SaveBinding(int slot, string id)
        {
            _bindings[slot] = id ?? "";
            PlayerPrefs.SetString(PrefsPrefix + slot, id ?? "");
            PlayerPrefs.Save();
        }

        private void Refresh()
        {
            LoadBindings();
            _unit = null;
            _unitEntryId = null;
            _known.Clear();
            _slots.Clear();

            if (World.world == null) return;
            Actor unit = SelectedUnit.unit;
            if (unit == null || !unit.isAlive()) return;

            int tier = CultivationData.GetRealmTier(unit);
            if (tier <= 0) return;

            string entryId = AbilityCodexIdentity.GetId(unit);
            if (string.IsNullOrEmpty(entryId)) return;

            TechniqueDb.CollectForActor(unit, _known);
            if (_known.Count == 0) return;          // 没有可列招式：不占屏幕

            _unit = unit;
            _unitEntryId = entryId;

            for (int i = 0; i < MaxSlots; i++)
            {
                string bound = ResolveBinding(_bindings[i]);
                if (string.IsNullOrEmpty(bound) && i < _known.Count) bound = _known[i].Id;
                _slots.Add(bound);
            }
        }

        private string ResolveBinding(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            return TechniqueDb.Get(pId) != null ? pId : null;
        }

        private TechniqueDef SlotDef(int pIndex)
        {
            if (pIndex < 0 || pIndex >= _slots.Count) return null;
            return TechniqueDb.Get(_slots[pIndex]);
        }

        private bool IsUsable(TechniqueDef pDef)
        {
            return pDef != null && TechniqueDb.CanUse(_unit, pDef);
        }

        private float RemainingCooldown(TechniqueDef pDef)
        {
            if (pDef == null || pDef.Cooldown <= 0f || _unit == null) return 0f;
            AbilityRuntimeState state = AbilityRuntimeState.Of(_unit, pDef.Id);
            if (state == null) return 0f;
            float left = pDef.Cooldown - (Time.realtimeSinceStartup - state.LastCastAt);
            return left > 0f ? left : 0f;
        }

        private static bool PressedFor(int index)
        {
            if (index == 9)
                return Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0);
            return Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + index))
                || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + index));
        }

        private void HandleKeys()
        {
            if (Time.unscaledTime >= _nextRefresh)
            {
                _nextRefresh = Time.unscaledTime + RefreshInterval;
                Refresh();
            }
            if (_unit == null) return;

            for (int i = 0; i < MaxSlots; i++)
            {
                if (PressedFor(i)) { Fire(i); return; }
            }
        }

        private void Draw()
        {
            if (Time.unscaledTime >= _nextRefresh)
            {
                _nextRefresh = Time.unscaledTime + RefreshInterval;
                Refresh();
            }
            if (_unit == null) return;

            float scale = Mathf.Clamp(Screen.height / 1080f, 0.75f, 1.8f);
            float slot = BaseSlot * scale;
            float gap = BaseGap * scale;
            float barW = MaxSlots * slot + (MaxSlots - 1) * gap;
            float barH = slot;
            float x0 = (Screen.width - barW) * 0.5f;
            float y0 = Screen.height - barH - 22f * scale;

            Rect plate = new Rect(x0 - 10f * scale, y0 - 8f * scale, barW + 20f * scale, barH + 16f * scale);
            DSUIRoundArt.DrawRound(plate, new Color(0.06f, 0.06f, 0.09f, 0.72f), 10f * scale);

            for (int i = 0; i < MaxSlots; i++)
            {
                Rect r = new Rect(x0 + i * (slot + gap), y0, slot, slot);
                DrawSlot(i, r, scale);
            }
        }

        private void DrawSlot(int pIndex, Rect pRect, float pScale)
        {
            TechniqueDef def = SlotDef(pIndex);
            bool hover = pRect.Contains(Event.current.mousePosition);
            bool usable = IsUsable(def);
            float cd = RemainingCooldown(def);

            Color tint = def == null
                ? new Color(0.30f, 0.30f, 0.32f, 1f)
                : (usable ? new Color(1f, 0.52f, 0.24f, 1f) : new Color(0.35f, 0.32f, 0.30f, 1f));
            Color bg = hover && usable
                ? new Color(0.20f, 0.21f, 0.26f, 0.96f)
                : new Color(0.11f, 0.12f, 0.15f, 0.92f);

            DSUIRoundArt.DrawRound(pRect, bg, 8f * pScale);
            DSUIRoundArt.DrawRound(new Rect(pRect.x + 1f, pRect.y + 1f, pRect.width - 2f, pRect.height - 2f),
                new Color(tint.r, tint.g, tint.b, usable ? 0.16f : 0.08f), 7f * pScale);

            if (def != null && TryDrawSprite(pRect, def, pScale))
            {
                // 图元已画
            }
            else
            {
                string glyph = def != null ? FirstChar(def.NameZh) : "+";
                GUI.Label(new Rect(pRect.x, pRect.y + pRect.height * 0.18f, pRect.width, pRect.height * 0.5f),
                    glyph, GlyphStyle(pScale, tint));
            }

            GUI.Label(new Rect(pRect.x + 4f * pScale, pRect.y + 2f * pScale, 24f * pScale, 16f * pScale),
                (pIndex + 1).ToString(), KeyStyle(pScale));

            if (cd > 0f)
            {
                float k = Mathf.Clamp01(cd / Mathf.Max(0.1f, def.Cooldown));
                DSUIRoundArt.DrawRound(new Rect(pRect.x + 1f, pRect.y + 1f, pRect.width - 2f, (pRect.height - 2f) * k),
                    new Color(0f, 0f, 0f, 0.55f), 7f * pScale);
                GUI.Label(new Rect(pRect.x, pRect.y + pRect.height * 0.32f, pRect.width, pRect.height * 0.36f),
                    Mathf.CeilToInt(cd).ToString(), CdStyle(pScale));
            }

            if (Event.current.type == EventType.MouseDown && Event.current.button == 1
                && pRect.Contains(Event.current.mousePosition))
            {
                if (!string.IsNullOrEmpty(_bindings[pIndex]))
                {
                    SaveBinding(pIndex, "");
                    Hint("已清除槽位 " + (pIndex + 1) + " 绑定");
                    Refresh();
                }
                Event.current.Use();
                return;
            }

            if (GUI.Button(pRect, GUIContent.none, GUIStyle.none)) Fire(pIndex);

            if (hover && def != null) DrawTip(pRect, def, usable, pScale);
        }

        private bool TryDrawSprite(Rect pRect, TechniqueDef pDef, float pScale)
        {
            Sprite sprite = AbilityCodexArt.TryResolve(pDef.Art);
            if (sprite == null || sprite.texture == null) return false;
            Rect tr = sprite.textureRect;
            Texture tex = sprite.texture;
            if (tex.width <= 0 || tex.height <= 0) return false;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            float inset = 8f * pScale;
            Rect inner = new Rect(pRect.x + inset, pRect.y + inset, pRect.width - inset * 2f, pRect.height - inset * 2f);
            GUI.DrawTextureWithTexCoords(inner, tex, uv, true);
            return true;
        }

        private void DrawTip(Rect pSlotRect, TechniqueDef pDef, bool pUsable, float pScale)
        {
            string line = pDef.NameZh + "　" + pDef.CostText;
            if (!pUsable)
                line += "　（境界不足，需 " + pDef.RequireRealmTier + " 阶）";

            GUIStyle style = TipStyle(pScale);
            Vector2 size = style.CalcSize(new GUIContent(line));
            float w = Mathf.Min(size.x + 16f * pScale, Screen.width - 20f);
            float h = size.y + 10f * pScale;
            float x = Mathf.Clamp(pSlotRect.x + pSlotRect.width * 0.5f - w * 0.5f, 8f, Screen.width - w - 8f);
            float y = pSlotRect.y - h - 8f * pScale;
            DSUIRoundArt.DrawRound(new Rect(x, y, w, h), new Color(0.08f, 0.08f, 0.11f, 0.94f), 6f * pScale);
            GUI.Label(new Rect(x + 8f * pScale, y + 5f * pScale, w - 16f * pScale, h - 10f * pScale),
                line, style);
        }

        private void Fire(int pIndex)
        {
            if (_unit == null || !_unit.isAlive()) return;
            TechniqueDef def = SlotDef(pIndex);
            if (def == null) { Hint("该槽位没有招式"); return; }

            try
            {
                string reason;
                Actor target = null;
                if (TechniqueCaster.Cast(_unit, def, target, out reason)) Hint("已放出：" + def.NameZh);
                else Hint(reason);
            }
            catch (Exception ex)
            {
                Hint("施放异常：" + ex.Message);
                DSDebug.Verbose("[TechBar] fire: " + ex.Message);
            }
        }

        private static void Hint(string pMessage)
        {
            if (Time.unscaledTime - _lastHintAt < HintGap) return;
            _lastHintAt = Time.unscaledTime;
            try { DSNotificationManager.NotifyInfo("招式　" + pMessage); }
            catch (Exception ex) { DSDebug.Verbose("[TechBar] hint: " + ex.Message); }
        }

        private static string FirstChar(string pText)
        {
            return string.IsNullOrEmpty(pText) ? "·" : pText.Substring(0, 1);
        }

        private static GUIStyle KeyStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(11f * pScale)))
            {
                alignment = TextAnchor.UpperLeft
            };
            style.normal.textColor = new Color(0.78f, 0.78f, 0.74f, 0.9f);
            return style;
        }

        private static GUIStyle GlyphStyle(float pScale, Color pTint)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(20f * pScale), FontStyle.Bold))
            {
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = pTint;
            return style;
        }

        private static GUIStyle CdStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(16f * pScale), FontStyle.Bold))
            {
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = new Color(1f, 0.92f, 0.8f, 0.95f);
            return style;
        }

        private static GUIStyle TipStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(12f * pScale)));
            style.normal.textColor = DSUITheme.BodyText;
            return style;
        }
    }
}
