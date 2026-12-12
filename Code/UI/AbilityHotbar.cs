using System;
using System.Collections.Generic;
using Code.Combat.Fx;
using Code.Combat.Moves;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 超能快捷栏：选中一个已入修行的单位时，屏幕底部出现一排槽位。
    /// 槽位默认自动排布（首槽超能，其余可用招式）；玩家可把超能或招式绑到任意槽位，
    /// 绑定关系本地持久化，右键槽位清除。B 键打开超能图鉴；栏旁按钮打开绑定面板。
    /// 只做施放入口，结算、代价与演出全走既有链路。
    /// </summary>
    public sealed class AbilityHotbar : MonoBehaviour
    {
        private const int MaxSlots = 9;
        private const float BaseSlot = 52f;
        private const float BaseGap = 6f;
        private const float RefreshInterval = 0.25f;
        private const float HintGap = 0.5f;
        private const string PrefsPrefix = "ds_hotbar_bind_";

        private readonly List<CombatMove> _moves = new List<CombatMove>(MaxSlots);
        private readonly List<SlotItem> _slots = new List<SlotItem>(MaxSlots);
        private static readonly string[] _bindings = new string[MaxSlots];
        private static bool _bindingsLoaded;

        private Actor _unit;
        private AbilityCodexEntry _entry;
        private ProtoSkill _skill;
        private int _tier;
        private float _nextRefresh;
        private static float _lastHintAt;
        private bool _bindPanelOpen;

        private struct SlotItem
        {
            public bool IsAbility;
            public string Id;
            public ProtoSkill Skill;
            public AbilityCodexEntry Entry;
            public CombatMove MoveRef;

            public bool IsEmpty { get { return Skill == null && MoveRef == null; } }

            public static SlotItem Ability(ProtoSkill skill)
            {
                return new SlotItem
                {
                    IsAbility = true,
                    Id = skill != null ? skill.Id : null,
                    Skill = skill,
                    Entry = skill != null ? skill.Entry : null
                };
            }

            public static SlotItem Move(CombatMove move)
            {
                return new SlotItem { IsAbility = false, Id = move != null ? move.Id : null, MoveRef = move };
            }
        }

        private void Update()
        {
            try { HandleKeys(); }
            catch (Exception ex) { DSDebug.Verbose("[Hotbar] key: " + ex.Message); }
        }

        private void OnGUI()
        {
            try { Draw(); }
            catch (Exception ex) { DSDebug.Verbose("[Hotbar] gui: " + ex.Message); }
        }

        // ---------- 绑定持久化 ----------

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

        // ---------- 数据 ----------

        private void Refresh()
        {
            LoadBindings();
            _unit = null; _entry = null; _skill = null; _tier = 0;
            _moves.Clear();
            _slots.Clear();

            if (World.world == null) return;
            Actor unit = SelectedUnit.unit;
            if (unit == null || !unit.isAlive()) return;

            int tier = CultivationData.GetRealmTier(unit);
            if (tier <= 0) return;              // 未入修行：不占屏幕

            _unit = unit;
            _tier = tier;
            _entry = AbilityCodexIdentity.Get(unit);
            if (_entry != null) _skill = PrototypeSkillTable.ForActor(unit);

            // 招式按解锁阶位升序取前几槽：低阶在前，后来解锁的高阶接在后面，
            // 槽位顺序不随刷新漂移，玩家的键位记忆才靠得住。
            IReadOnlyList<CombatMove> all = CombatMoveRegistry.All;
            for (int i = 0; i < all.Count; i++)
            {
                CombatMove m = all[i];
                if (m == null || m.MinTier > tier) continue;
                bool dup = false;
                for (int j = 0; j < _moves.Count; j++)
                {
                    if (_moves[j].Id == m.Id) { dup = true; break; }
                }
                if (dup) continue;

                int pos = _moves.Count;
                while (pos > 0 && _moves[pos - 1].MinTier > m.MinTier) pos--;
                _moves.Insert(pos, m);
            }

            // 自动序列：超能在前，招式按序排后；绑定槽位覆盖自动条目。
            var auto = new List<SlotItem>();
            if (_skill != null) auto.Add(SlotItem.Ability(_skill));
            for (int i = 0; i < _moves.Count; i++) auto.Add(SlotItem.Move(_moves[i]));

            for (int i = 0; i < MaxSlots; i++)
            {
                SlotItem item = ResolveBinding(_bindings[i]);
                if (item.IsEmpty && i < auto.Count) item = auto[i];
                _slots.Add(item);
            }
        }

        private SlotItem ResolveBinding(string id)
        {
            if (string.IsNullOrEmpty(id)) return default;
            if (id.StartsWith("cx_"))
            {
                ProtoSkill s = PrototypeSkillTable.ById(id);
                if (s != null) return SlotItem.Ability(s);
            }
            else
            {
                CombatMove m = CombatMoveRegistry.Get(id);
                if (m != null) return SlotItem.Move(m);
            }
            return default;
        }

        private bool IsUsable(SlotItem item)
        {
            if (item.IsEmpty) return false;
            if (item.IsAbility) return _skill != null && item.Skill.Id == _skill.Id;
            return CombatMoveDirector.CanUse(_unit, item.MoveRef);
        }

        // ---------- 输入 ----------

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

            if (Input.GetKeyDown(KeyCode.B))
            {
                AbilityCodexPowerTab.OpenPanel();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_bindPanelOpen) _bindPanelOpen = false;
                return;
            }
            if (_bindPanelOpen) return;

            for (int i = 0; i < MaxSlots; i++)
            {
                if (PressedFor(i)) { Fire(i); return; }
            }
        }

        // ---------- 绘制 ----------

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

            // 底板：一层暗底把槽位从战场上抬起来。
            Rect plate = new Rect(x0 - 10f * scale, y0 - 8f * scale, barW + 20f * scale, barH + 16f * scale);
            DSUIRoundArt.DrawRound(plate, new Color(0.06f, 0.06f, 0.09f, 0.72f), 10f * scale);

            for (int i = 0; i < MaxSlots; i++)
            {
                Rect r = new Rect(x0 + i * (slot + gap), y0, slot, slot);
                DrawSlot(i, r, scale);
            }

            // 栏侧功能按钮：技能库（R）、绑定面板。
            float btnW = 64f * scale;
            float btnH = 24f * scale;
            Rect libBtn = new Rect(x0 - btnW - 8f * scale, y0 + (barH - btnH) * 0.5f, btnW, btnH);
            Rect bindBtn = new Rect(x0 + barW + 8f * scale, y0 + (barH - btnH) * 0.5f, btnW, btnH);
            if (GUI.Button(libBtn, "技能库 B", SideButtonStyle(scale, _bindPanelOpen))) AbilityCodexPowerTab.OpenPanel();
            if (GUI.Button(bindBtn, "绑定", SideButtonStyle(scale, _bindPanelOpen))) _bindPanelOpen = !_bindPanelOpen;

            if (_bindPanelOpen) DrawBindPanel(scale, x0, y0);
        }

        private void DrawSlot(int index, Rect r, float scale)
        {
            SlotItem item = _slots[index];
            bool hover = r.Contains(Event.current.mousePosition);
            bool usable = !item.IsEmpty && IsUsable(item);

            string glyph;
            string name;
            string cost;

            if (item.IsEmpty)
            {
                glyph = "+";
                name = "空槽位";
                cost = "点按绑定招式";
                usable = true;
            }
            else if (item.IsAbility)
            {
                AbilityCodexEntry e = item.Entry;
                name = e != null ? e.Name : "超能未绑定";
                glyph = e != null ? FirstChar(e.Name) : "空";
                cost = e != null ? e.CostText : "";
            }
            else
            {
                CombatMove m = item.MoveRef;
                name = m.Name;
                glyph = MoveGlyph(m.Kind);
                cost = m.Weight == MoveWeight.Ultimate ? "终极" : m.Weight == MoveWeight.Heavy ? "重" : "轻";
            }

            float cdRatio = 0f;
            if (!item.IsEmpty && !item.IsAbility)
            {
                float cd = CombatMoveDirector.GetCooldown(_unit, item.MoveRef);
                cdRatio = item.MoveRef.Cooldown > 0.01f ? Mathf.Clamp01(cd / item.MoveRef.Cooldown) : 0f;
            }

            Color tint = item.IsEmpty
                ? new Color(0.30f, 0.30f, 0.32f, 1f)
                : item.IsAbility
                    ? (usable ? new Color(1f, 0.52f, 0.24f, 1f) : new Color(0.35f, 0.32f, 0.30f, 1f))
                    : (usable ? new Color(0.58f, 0.74f, 0.95f, 1f) : new Color(0.32f, 0.33f, 0.36f, 1f));

            Color bg = hover && usable
                ? new Color(0.20f, 0.21f, 0.26f, 0.96f)
                : new Color(0.11f, 0.12f, 0.15f, 0.92f);
            DSUIRoundArt.DrawRound(r, bg, 8f * scale);
            DSUIRoundArt.DrawRound(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f),
                new Color(tint.r, tint.g, tint.b, usable ? 0.16f : 0.08f), 7f * scale);

            // 图标：超能取程序化图元，招式画形态字。
            if (!item.IsEmpty && item.IsAbility && item.Entry != null && TryDrawSprite(r, item.Entry, scale))
            {
                // 图元已画
            }
            else
            {
                GUI.Label(new Rect(r.x, r.y + r.height * 0.18f, r.width, r.height * 0.5f),
                    glyph, GlyphStyle(scale, tint));
            }

            // 键位号
            int keyNum = index + 1;
            GUI.Label(new Rect(r.x + 4f * scale, r.y + 2f * scale, 24f * scale, 16f * scale),
                keyNum.ToString(), KeyStyle(scale));

            // 冷却遮罩：自下而上退去
            if (cdRatio > 0.01f)
            {
                float h = r.height * cdRatio;
                GUI.DrawTexture(new Rect(r.x, r.y + r.height - h, r.width, h),
                    Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
                    new Color(0f, 0f, 0f, 0.62f), 0f, 0f);
            }

            // 右键清除绑定（在点按之前消费右键事件）。
            if (Event.current.type == EventType.MouseDown && Event.current.button == 1 && r.Contains(Event.current.mousePosition))
            {
                if (!string.IsNullOrEmpty(_bindings[index]))
                {
                    SaveBinding(index, "");
                    Hint("已清除槽位 " + (index + 1) + " 绑定");
                    Refresh();
                }
                Event.current.Use();
                return;
            }

            // 点按释放；空槽打开绑定面板。
            if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                if (item.IsEmpty) _bindPanelOpen = true;
                else Fire(index);
            }

            if (hover) DrawTip(r, index, name, cost, usable, scale);
        }

        private bool TryDrawSprite(Rect r, AbilityCodexEntry entry, float scale)
        {
            Sprite sprite = AbilityCodexArt.TryResolve(entry.Art);
            if (sprite == null || sprite.texture == null) return false;
            Rect tr = sprite.textureRect;
            Texture tex = sprite.texture;
            if (tex.width <= 0 || tex.height <= 0) return false;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            float inset = 8f * scale;
            Rect inner = new Rect(r.x + inset, r.y + inset, r.width - inset * 2f, r.height - inset * 2f);
            GUI.DrawTextureWithTexCoords(inner, tex, uv, true);
            return true;
        }

        private void DrawTip(Rect slotRect, int index, string name, string cost, bool usable, float scale)
        {
            string line = name;
            if (!string.IsNullOrEmpty(cost)) line += "　" + cost;
            if (!string.IsNullOrEmpty(_bindings[index])) line += "　（已绑定）";
            if (!usable && !_slots[index].IsEmpty) line += "　（不可用）";

            GUIStyle style = TipStyle(scale);
            Vector2 size = style.CalcSize(new GUIContent(line));
            float w = Mathf.Min(size.x + 16f * scale, Screen.width - 20f);
            float h = size.y + 10f * scale;
            float x = Mathf.Clamp(slotRect.x + slotRect.width * 0.5f - w * 0.5f, 8f, Screen.width - w - 8f);
            float y = slotRect.y - h - 8f * scale;
            DSUIRoundArt.DrawRound(new Rect(x, y, w, h), new Color(0.08f, 0.08f, 0.11f, 0.94f), 6f * scale);
            GUI.Label(new Rect(x + 8f * scale, y + 5f * scale, w - 16f * scale, h - 10f * scale),
                line, style);
        }

        // ---------- 绑定面板 ----------

        private void DrawBindPanel(float scale, float barX, float barY)
        {
            float w = 420f * scale;
            float rowH = 30f * scale;
            float headH = 44f * scale;
            List<CombatMove> list = BuildBindableMoves();
            int rows = (_skill != null ? 1 : 0) + list.Count;
            float h = headH + rows * rowH + 16f * scale;
            Rect r = new Rect(barX, barY - h - 14f * scale, w, h);
            r.x = Mathf.Clamp(r.x, 12f, Screen.width - w - 12f);

            DSUIRoundArt.DrawRound(r, new Color(0.09f, 0.09f, 0.13f, 0.97f), 10f * scale);
            GUI.Label(new Rect(r.x + 12f * scale, r.y + 8f * scale, w - 24f * scale, 18f * scale),
                "技能绑定", PanelTitleStyle(scale));
            GUI.Label(new Rect(r.x + 12f * scale, r.y + 26f * scale, w - 24f * scale, 14f * scale),
                "点技能行右侧槽号完成绑定；槽位右键清除", PanelHintStyle(scale));

            float rowY = r.y + headH;
            if (_skill != null)
            {
                DrawBindRow(r, rowY, rowH, scale, _skill.NameZh, _entry != null ? _entry.CostText : "", _skill.Id, true);
                rowY += rowH;
            }
            for (int i = 0; i < list.Count; i++)
            {
                CombatMove m = list[i];
                string cost = m.Weight == MoveWeight.Ultimate ? "终极" : m.Weight == MoveWeight.Heavy ? "重" : "轻";
                DrawBindRow(r, rowY, rowH, scale, m.Name, cost, m.Id, false);
                rowY += rowH;
            }
        }

        private List<CombatMove> BuildBindableMoves()
        {
            var result = new List<CombatMove>();
            IReadOnlyList<CombatMove> all = CombatMoveRegistry.All;
            for (int i = 0; i < all.Count; i++)
            {
                CombatMove m = all[i];
                if (m == null || m.MinTier > _tier) continue;
                result.Add(m);
            }
            return result;
        }

        private void DrawBindRow(Rect panel, float rowY, float rowH, float scale, string name, string cost, string id, bool isAbility)
        {
            Rect row = new Rect(panel.x + 10f * scale, rowY, panel.width - 20f * scale, rowH - 4f * scale);
            DSUIRoundArt.DrawRound(row, new Color(0.14f, 0.15f, 0.19f, 0.9f), 6f * scale);

            GUI.Label(new Rect(row.x + 10f * scale, row.y, row.width * 0.55f, row.height),
                name, PanelRowStyle(scale, isAbility));
            GUI.Label(new Rect(row.x + row.width * 0.55f, row.y, row.width * 0.18f, row.height),
                cost, PanelRowStyle(scale, false));

            float numSize = 22f * scale;
            float numGap = 3f * scale;
            float numsW = MaxSlots * numSize + (MaxSlots - 1) * numGap;
            float nx = row.x + row.width - numsW - 6f * scale;
            for (int s = 0; s < MaxSlots; s++)
            {
                Rect nr = new Rect(nx + s * (numSize + numGap), row.y + (row.height - numSize) * 0.5f, numSize, numSize);
                bool bound = _bindings[s] == id;
                if (GUI.Button(nr, (s + 1).ToString(), NumButtonStyle(scale, bound)))
                {
                    SaveBinding(s, id);
                    Hint("已绑定 " + name + " 到槽位 " + (s + 1));
                    Refresh();
                }
            }
        }

        // ---------- 施放 ----------

        private void Fire(int index)
        {
            if (_unit == null || !_unit.isAlive()) return;
            try
            {
                SlotItem item = _slots[index];
                if (item.IsEmpty) return;
                if (item.IsAbility) FireAbility(item);
                else FireMove(item.MoveRef);
            }
            catch (Exception ex)
            {
                Hint("施放异常：" + ex.Message);
                DSDebug.Verbose("[Hotbar] fire: " + ex.Message);
            }
        }

        private void FireAbility(SlotItem item)
        {
            if (_entry == null) { Hint("该单位没有绑定超能"); return; }
            if (_skill == null) { Hint("尚未踏入修行"); return; }
            if (item.Skill.Id != _skill.Id) { Hint("该超能不属于此单位"); return; }

            Actor target = PickTarget(_unit);
            string reason;
            if (PrototypeSkillTable.CastSpecific(_unit, item.Skill, target, out reason)) Hint("已放出：" + item.Entry.Name);
            else Hint(reason);
        }

        private void FireMove(CombatMove move)
        {
            if (move == null) return;
            if (!CombatMoveDirector.CanUse(_unit, move))
            {
                Hint(move.MinTier > _tier ? "境界不足：" + move.Name : move.Name + " 冷却中");
                return;
            }
            Actor target = PickTarget(_unit);
            if (CombatMoveDirector.Execute(move, _unit, target, _entry))
                Hint("已出招：" + move.Name);
            else Hint(move.Name + " 无法施放");
        }

        private static Actor PickTarget(Actor by)
        {
            Actor t = by.attack_target as Actor;
            if (t != null && t != by && t.isAlive()) return t;
            return null;
        }

        private static void Hint(string message)
        {
            if (Time.unscaledTime - _lastHintAt < HintGap) return;
            _lastHintAt = Time.unscaledTime;
            try { DSNotificationManager.NotifyInfo("手动施法　" + message); }
            catch (Exception ex) { DSDebug.Verbose("[Hotbar] hint: " + ex.Message); }
        }

        // ---------- 小工具 ----------

        private static string FirstChar(string s)
        {
            return string.IsNullOrEmpty(s) ? "·" : s.Substring(0, 1);
        }

        private static string MoveGlyph(MoveKind kind)
        {
            switch (kind)
            {
                case MoveKind.Slash: return "斩";
                case MoveKind.Strike: return "击";
                case MoveKind.Lunge: return "突";
                case MoveKind.Blast: return "轰";
                case MoveKind.Beam: return "射";
                case MoveKind.Chain: return "连";
                case MoveKind.Domain: return "域";
                case MoveKind.Summon: return "召";
                case MoveKind.Heal: return "愈";
                case MoveKind.Buff: return "护";
                default: return "起";
            }
        }

        private static GUIStyle KeyStyle(float scale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(11f * scale)))
            {
                alignment = TextAnchor.UpperLeft
            };
            style.normal.textColor = new Color(0.78f, 0.78f, 0.74f, 0.9f);
            return style;
        }

        private static GUIStyle GlyphStyle(float scale, Color tint)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(20f * scale), FontStyle.Bold))
            {
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = tint;
            return style;
        }

        private static GUIStyle TipStyle(float scale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(12f * scale)));
            style.normal.textColor = DSUITheme.BodyText;
            return style;
        }

        private static GUIStyle SideButtonStyle(float scale, bool active)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(11f * scale), FontStyle.Bold))
            {
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = active ? new Color(1f, 0.85f, 0.5f, 1f) : DSUITheme.SecondaryText;
            return style;
        }

        private static GUIStyle PanelTitleStyle(float scale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(14f * scale), FontStyle.Bold))
            {
                alignment = TextAnchor.UpperLeft
            };
            style.normal.textColor = DSUITheme.TitleText;
            return style;
        }

        private static GUIStyle PanelHintStyle(float scale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(10f * scale)))
            {
                alignment = TextAnchor.UpperLeft
            };
            style.normal.textColor = DSUITheme.DimText;
            return style;
        }

        private static GUIStyle PanelRowStyle(float scale, bool ability)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(12f * scale)))
            {
                alignment = TextAnchor.MiddleLeft
            };
            style.normal.textColor = ability ? new Color(1f, 0.66f, 0.38f, 1f) : DSUITheme.BodyText;
            return style;
        }

        private static GUIStyle NumButtonStyle(float scale, bool bound)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(11f * scale), FontStyle.Bold))
            {
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = bound ? new Color(1f, 0.85f, 0.5f, 1f) : new Color(0.72f, 0.72f, 0.70f, 1f);
            return style;
        }
    }
}
