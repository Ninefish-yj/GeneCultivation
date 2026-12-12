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
    /// 槽一固定为该单位绑定的超能，其余槽位按境界列出当前可用的普通招式。
    /// 数字键与点按等价；只做施放入口，结算、代价与演出全走既有链路。
    /// </summary>
    public sealed class AbilityHotbar : MonoBehaviour
    {
        private const int MaxSlots = 9;
        private const float BaseSlot = 52f;
        private const float BaseGap = 6f;
        private const float RefreshInterval = 0.25f;
        private const float HintGap = 0.5f;

        private readonly List<CombatMove> _moves = new List<CombatMove>(MaxSlots);
        private Actor _unit;
        private AbilityCodexEntry _entry;
        private ProtoSkill _skill;
        private int _tier;
        private float _nextRefresh;
        private static float _lastHintAt;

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

        // ---------- 数据 ----------

        private void Refresh()
        {
            _unit = null; _entry = null; _skill = null; _tier = 0;
            _moves.Clear();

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
            int limit = MaxSlots - 1;
            for (int i = 0; i < all.Count && _moves.Count < limit; i++)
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
        }

        private int SlotCount()
        {
            if (_unit == null) return 0;
            return 1 + _moves.Count;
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
            int slots = SlotCount();
            if (slots <= 0) return;
            for (int i = 0; i < slots; i++)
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
            int slots = SlotCount();
            if (slots <= 0) return;

            float scale = Mathf.Clamp(Screen.height / 1080f, 0.75f, 1.8f);
            float slot = BaseSlot * scale;
            float gap = BaseGap * scale;
            float barW = slots * slot + (slots - 1) * gap;
            float barH = slot;
            float x0 = (Screen.width - barW) * 0.5f;
            float y0 = Screen.height - barH - 22f * scale;

            // 底板：一层暗底把槽位从战场上抬起来。
            Rect plate = new Rect(x0 - 10f * scale, y0 - 8f * scale, barW + 20f * scale, barH + 16f * scale);
            DSUIRoundArt.DrawRound(plate, new Color(0.06f, 0.06f, 0.09f, 0.72f), 10f * scale);

            for (int i = 0; i < slots; i++)
            {
                Rect r = new Rect(x0 + i * (slot + gap), y0, slot, slot);
                DrawSlot(i, r, scale);
            }
        }

        private void DrawSlot(int index, Rect r, float scale)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            bool ability = index == 0;

            bool usable;
            float cdRatio;
            string glyph;
            string name;
            string cost;

            if (ability)
            {
                AbilityCodexEntry e = _entry;
                name = e != null ? e.Name : "超能未绑定";
                glyph = e != null ? FirstChar(e.Name) : "空";
                cost = e != null ? e.CostText : "";
                usable = e != null && _skill != null;
                cdRatio = 0f;
            }
            else
            {
                CombatMove m = _moves[index - 1];
                name = m.Name;
                glyph = MoveGlyph(m.Kind);
                cost = m.Weight == MoveWeight.Ultimate ? "终极" : m.Weight == MoveWeight.Heavy ? "重" : "轻";
                usable = CombatMoveDirector.CanUse(_unit, m);
                float cd = CombatMoveDirector.GetCooldown(_unit, m);
                cdRatio = m.Cooldown > 0.01f ? Mathf.Clamp01(cd / m.Cooldown) : 0f;
            }

            Color tint = ability
                ? (usable ? new Color(1f, 0.52f, 0.24f, 1f) : new Color(0.35f, 0.32f, 0.30f, 1f))
                : (usable ? new Color(0.58f, 0.74f, 0.95f, 1f) : new Color(0.32f, 0.33f, 0.36f, 1f));

            Color bg = hover && usable
                ? new Color(0.20f, 0.21f, 0.26f, 0.96f)
                : new Color(0.11f, 0.12f, 0.15f, 0.92f);
            DSUIRoundArt.DrawRound(r, bg, 8f * scale);
            DSUIRoundArt.DrawRound(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f),
                new Color(tint.r, tint.g, tint.b, usable ? 0.16f : 0.08f), 7f * scale);

            // 图标：超能取程序化图元，招式画形态字。
            if (ability && _entry != null && TryDrawSprite(r, scale))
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

            // 点按释放
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) Fire(index);

            if (hover) DrawTip(r, index, name, cost, usable, scale);
        }

        private bool TryDrawSprite(Rect r, float scale)
        {
            Sprite sprite = AbilityCodexArt.TryResolve(_entry.Art);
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
            if (!usable) line += "　（不可用）";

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

        // ---------- 施放 ----------

        private void Fire(int index)
        {
            if (_unit == null || !_unit.isAlive()) return;
            try
            {
                if (index == 0) FireAbility();
                else FireMove(_moves[index - 1]);
            }
            catch (Exception ex)
            {
                Hint("施放异常：" + ex.Message);
                DSDebug.Verbose("[Hotbar] fire: " + ex.Message);
            }
        }

        private void FireAbility()
        {
            if (_entry == null) { Hint("该单位没有绑定超能"); return; }
            if (_skill == null) { Hint("尚未踏入修行"); return; }

            Actor target = PickTarget(_unit);
            string reason;
            if (PrototypeSkillTable.CastSpecific(_unit, _skill, target, out reason)) Hint("已放出：" + _entry.Name);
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
    }
}
