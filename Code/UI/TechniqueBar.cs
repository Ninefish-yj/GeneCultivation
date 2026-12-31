using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Fx;
using Code.Core;
using Code.Data;
using Code.Realm;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 技能栏：只有「操控单位」（原版附身/操控模式 ControllableUnit）时才在屏幕底部出现一排招式槽；
    /// 普通点选单位打开的单位窗口里不出栏（那只是查看信息，不是操控）。
    /// 槽位只放招式，不放超能；招式以该单位当前持有的超能为前置。
    /// 1~9 键或点按释放，绑定本地保存（清槽在技能库面板里操作）。释放全走 TechniqueCaster。
    /// 另：F8 键触发演武演示（选中任意存活单位即可，见 TechniqueDemo），不依赖本栏是否显示。
    /// 画法与其余面板同一套：DSUITheme 配色 + DSUIRoundArt 圆角与描边。
    /// </summary>
    public sealed class TechniqueBar : MonoBehaviour
    {
        private const int MaxSlots = TechniqueBarLayout.Slots;
        private const float RefreshInterval = 0.25f;
        private const float HintGap = 0.5f;
        private const string PrefsPrefix = "ds_techbar_bind_";

        private readonly List<TechniqueDef> _known = new List<TechniqueDef>(MaxSlots);
        /// <summary>可上栏的那部分（含领域技：战斗释放），供槽位填默认值。</summary>
        private readonly List<TechniqueDef> _slotted = new List<TechniqueDef>(MaxSlots);
        private readonly List<string> _slots = new List<string>(MaxSlots);
        /// <summary>槽位图元：在 Update 刷新时一次性取好，OnGUI 里不碰资源接口。</summary>
        private readonly Sprite[] _slotSprites = new Sprite[MaxSlots];
        private static readonly string[] _bindings = new string[MaxSlots];
        private static bool _bindingsLoaded;
        private static readonly Dictionary<string, GUIStyle> _styleCache = new Dictionary<string, GUIStyle>();

        private Actor _unit;
        private float _nextRefresh;
        private int _pressedSlot = -1;
        private float _pressedUntil;
        /// <summary>施放反馈节流：新原因立即弹出，相同原因在时间窗内去重（纯规则 FeedbackThrottle）。</summary>
        private static readonly Code.Core.FeedbackThrottle _hintThrottle = new Code.Core.FeedbackThrottle(HintGap);

        private void Update()
        {
            try { HandleKeys(); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
        }

        private void OnGUI()
        {
            try { Draw(); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
        }

        private static void LoadBindings()
        {
            if (_bindingsLoaded) return;
            bool rewritten = false;
            for (int i = 0; i < MaxSlots; i++)
            {
                string raw = PlayerPrefs.GetString(PrefsPrefix + i, "");
                string next = TechniqueIdMigration.Migrate(raw);
                if (!string.IsNullOrEmpty(next) && next != raw) { PlayerPrefs.SetString(PrefsPrefix + i, next); rewritten = true; }
                _bindings[i] = next ?? "";
            }
            if (rewritten) PlayerPrefs.Save();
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
            _known.Clear();
            _slotted.Clear();
            _slots.Clear();

            for (int i = 0; i < MaxSlots; i++) _slotSprites[i] = null;

            if (World.world == null) return;
            // 只在「操控单位」时出栏：取原版附身/操控模式当前操控的主单位，普通选中不算。
            Actor unit = null;
            try
            {
                if (ControllableUnit.isControllingUnit()) unit = ControllableUnit.getControllableUnit();
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TechniqueBar", __safeEx); unit = null; }
            if (unit == null || !unit.isAlive()) return;
            if (CultivationData.GetRealmTier(unit) <= 0) return;
            if (string.IsNullOrEmpty(AbilityCodexIdentity.GetId(unit))) return;

            TechniqueDb.CollectForActor(unit, _known);
            // 领域技是战斗释放招式：与普通技巧一样可上栏（435 条注册表合成领域 dm_sprite_XXX），
            // 不再剔除 IsDomain；施放走 TechniqueCaster.Cast（境界/途径/冷却/代价照常，0.5 以上冷却 30s）。
            _slotted.AddRange(_known);
            if (_slotted.Count == 0) return;          // 没有可列招式：不占屏幕

            _unit = unit;
            for (int i = 0; i < MaxSlots; i++)
            {
                string bound = ResolveBinding(_bindings[i]);
                if (string.IsNullOrEmpty(bound) && i < _slotted.Count) bound = _slotted[i].Id;
                _slots.Add(bound);
                TechniqueDef def = string.IsNullOrEmpty(bound) ? null : TechniqueDb.Get(bound);
                if (def != null)
                {
                    try { _slotSprites[i] = AbilityCodexArt.TryResolve(def.Art); }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("TechniqueBar", __safeEx); _slotSprites[i] = null; }
                }
            }
        }

        private string ResolveBinding(string pId)
        {
            string migrated = TechniqueIdMigration.Migrate(pId);
            if (string.IsNullOrEmpty(migrated)) return null;
            return TechniqueDb.Get(migrated) != null ? migrated : null;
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

            // 技能库打开时由它接管按键：1~9 是绑定而不是放招。
            try
            {
                if (TechniqueLibraryPanel.IsOpen)
                {
                    TechniqueLibraryPanel.HandleKeys(_unit, _known);
                    return;
                }
                if (_unit != null && Input.GetKeyDown(KeyCode.R))
                {
                    TechniqueLibraryPanel.Toggle(this, _unit, _known);
                    return;
                }
            }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }

            // F8 演武：选中任意单位（不必入修行）即可依次演示 9 条近战/身法招式动作。
            if (Code.Core.GeneCultivationConfig.EnableTechniqueDemo && Input.GetKeyDown(KeyCode.F8))
            {
                try { Code.Combat.Moves.TechniqueDemo.Toggle(SelectedUnit.unit); }
                catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
                return;
            }

            // F9 决斗台（战斗手感升级 · 样板 A）：选中甲→记下挑战者，再选中乙→开台；决斗中再按→中止。
            // 与演武共用同一个「演示」总开关（EnableTechniqueDemo），不另加配置项。
            if (Code.Core.GeneCultivationConfig.EnableTechniqueDemo && Input.GetKeyDown(KeyCode.F9))
            {
                try { Code.Combat.Duel.DuelArenaService.Toggle(SelectedUnit.unit); }
                catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
                return;
            }

            if (_unit == null) return;

            for (int i = 0; i < MaxSlots; i++)
            {
                if (PressedFor(i)) { Fire(i); return; }
            }
        }

        /// <summary>技能库用：把某条招式绑到槽位（槽位与绑定都归本类管，库只调这一个口）。</summary>
        internal void BindSlot(int pSlot, string pTechniqueId)
        {
            if (pSlot < 0 || pSlot >= MaxSlots) return;
            LoadBindings();
            SaveBinding(pSlot, pTechniqueId);
            // 绑定可能从技能库面板的 OnGUI 回调里进来：这里只标记脏，下一帧 Update 再刷新（不在 OnGUI 里碰资源接口）。
            _nextRefresh = 0f;
        }

        /// <summary>技能库用：当前已知招式（只读，供面板列行）。</summary>
        internal List<TechniqueDef> Known { get { return _known; } }

        private void Draw()
        {
            // 技巧库面板打开时整个栏让位：面板里面点行、点槽位按钮，别让下层槽位还能被点穿。
            if (TechniqueLibraryPanel.IsOpen) return;

            float s = TechniqueBarLayout.Scale;
            UiBox safe = TechniqueBarLayout.SafeArea;

            // 演武与决斗按钮固定在安全区左上角（上下两枚），两种状态都在同一处，不随栏出现/消失跳位置。
            if (Code.Core.GeneCultivationConfig.EnableTechniqueDemo)
            {
                DrawDemoCorner(s, safe);
                DrawDuelCorner(s, safe);
            }

            if (_unit != null)
            {
                // 停靠原版单位面板右侧底对齐；右侧放不下改面板上方居中；仍放不下自动缩 scale（见 TechniqueUiLayout）。
                TechniqueBarPlacement place = TechniqueBarLayout.Current;
                float scale = place.Scale;
                float x0 = place.Bar.X;
                float y0 = place.Bar.Y;

                float padI = TechniqueBarLayout.Pad * scale;
                float slot = TechniqueBarLayout.Slot * scale;
                float gap = TechniqueBarLayout.Gap * scale;
                float barW2 = place.Bar.W;
                float barH2 = place.Bar.H;

                Rect plate = new Rect(x0, y0, barW2, barH2);
                // 常驻 HUD 也要上报矩形，否则点在技能栏上的鼠标事件会穿透到世界（选单位/拖地图）。
                InputBlocker.ReportWindowRect(plate);
                DrawPlate(plate, scale);

                float sx = x0 + padI;
                float sy = y0 + padI;
                for (int i = 0; i < MaxSlots; i++)
                    DrawSlot(i, new Rect(sx + i * (slot + gap), sy, slot, slot), scale);

                // 栏随动附按钮：触屏设备没有键盘，开技巧库在这里点（位置由停靠算法一起给出）。
                Rect libR = new Rect(place.Library.X, place.Library.Y, place.Library.W, place.Library.H);
                InputBlocker.ReportWindowRect(libR);
                if (DrawAuxButton(libR, UILocalization.Tr("库", "Skills"), scale, false))
                {
                    try { TechniqueLibraryPanel.Toggle(this, _unit, _known); }
                    catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
                }
            }
        }

        /// <summary>左上角的演武按钮：贴在安全区左上，不压战场中心；演武中显示「停止」。</summary>
        private void DrawDemoCorner(float pScale, UiBox pSafe)
        {
            string label = Code.Combat.Moves.TechniqueDemo.IsActive ? UILocalization.Tr("停止", "Stop") : UILocalization.Tr("演武", "Demo");
            // 双缩放：基准字号先乘屏幕比例 pScale，行高再按全局字号倍率走；宽走实测中文宽兜底。
            int auxBase = Mathf.RoundToInt(15f * pScale);
            GUIStyle auxStyle = Style("aux", 15, FontStyle.Bold, TextAnchor.MiddleCenter,
                Code.Combat.Moves.TechniqueDemo.IsActive ? DSUITheme.AccentGold : DSUITheme.BodyText, pScale);
            float aw = UIScale.FitTextW(auxStyle, label, 76f * pScale, 8f);
            float ah = Mathf.Max(34f * pScale, DSGUIStylePool.LineH(auxBase));
            Rect r = new Rect(pSafe.X + 10f * pScale, pSafe.Y + 10f * pScale, aw, ah);
            InputBlocker.ReportWindowRect(r);
            if (DrawAuxButton(r, label, pScale, Code.Combat.Moves.TechniqueDemo.IsActive))
                ToggleDemo();
        }

        private static void ToggleDemo()
        {
            try { Code.Combat.Moves.TechniqueDemo.Toggle(SelectedUnit.unit); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
        }

        /// <summary>
        /// 左上角的决斗台按钮（战斗手感升级 · 样板 A）：贴在演武按钮正下方。
        /// 未记挑战者时显示「决斗」，已记下挑战者或决斗进行中时高亮。
        /// </summary>
        private void DrawDuelCorner(float pScale, UiBox pSafe)
        {
            bool armed = Code.Combat.Duel.DuelArenaService.ArmedChallenger != null;
            bool active = Code.Combat.Duel.DuelArenaService.IsActive;
            string label = active || armed
                ? UILocalization.Tr("决斗中", "Duel...")
                : UILocalization.Tr("决斗", "Duel");
            bool highlight = active || armed;
            int auxBase = Mathf.RoundToInt(15f * pScale);
            GUIStyle auxStyle = Style("aux", 15, FontStyle.Bold, TextAnchor.MiddleCenter,
                highlight ? DSUITheme.AccentGold : DSUITheme.BodyText, pScale);
            float aw = UIScale.FitTextW(auxStyle, label, 76f * pScale, 8f);
            float rowH = Mathf.Max(34f * pScale, DSGUIStylePool.LineH(auxBase));
            Rect r = new Rect(pSafe.X + 10f * pScale, pSafe.Y + 10f * pScale + rowH + 6f * pScale, aw, rowH);
            InputBlocker.ReportWindowRect(r);
            if (DrawAuxButton(r, label, pScale, highlight))
                ToggleDuel();
        }

        private static void ToggleDuel()
        {
            try { Code.Combat.Duel.DuelArenaService.Toggle(SelectedUnit.unit); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
        }

        /// <summary>附按钮：圆角底 + 居中字，整块可点（GUI.Button 对鼠标与触摸都生效）。返回是否被点。</summary>
        private static bool DrawAuxButton(Rect pRect, string pLabel, float pScale, bool pActive)
        {
            bool hover = pRect.Contains(Event.current.mousePosition);
            Color bg = pActive ? DSUITheme.CardBgActive : hover ? DSUITheme.HoverBg : DSUITheme.InputBg;
            DSUIRoundArt.DrawRound(pRect, bg, 8f * pScale);
            Color edge = pActive ? new Color(0.75f, 0.58f, 0.34f, 0.9f) : new Color(0.42f, 0.36f, 0.30f, 0.8f);
            DSUIRoundArt.DrawRound(Inner(pRect, 1f * pScale), new Color(edge.r, edge.g, edge.b, edge.a * 0.6f), 7f * pScale);
            GUI.Label(pRect, pLabel, Style("aux", 15, FontStyle.Bold, TextAnchor.MiddleCenter, pActive ? DSUITheme.AccentGold : DSUITheme.BodyText, pScale));
            return GUI.Button(pRect, GUIContent.none, GUIStyle.none);
        }

        /// <summary>背板：投影 → 外发光 → 深底 → 内亮描边，四层叠出"浮在战场上的一块板"。</summary>
        private static void DrawPlate(Rect pRect, float pScale)
        {
            DSUIRoundArt.DrawShadow(new Rect(pRect.x, pRect.y + 4f * pScale, pRect.width, pRect.height),
                new Color(0f, 0f, 0f, 0.45f), 10f * pScale);

            Color fireGlow = new Color(1f, 0.42f, 0.17f, 0.10f);
            DSUIRoundArt.DrawGlow(new Rect(pRect.x - 3f * pScale, pRect.y - 3f * pScale,
                pRect.width + 6f * pScale, pRect.height + 6f * pScale), fireGlow);

            DSUIRoundArt.DrawRound(pRect, new Color(0.09f, 0.10f, 0.13f, 0.90f), 10f * pScale);
            DSUIRoundArt.DrawRound(Inner(pRect, 1f * pScale), new Color(0.13f, 0.14f, 0.18f, 0.55f), 9f * pScale);

            // 上下各一道极细高光，收边用。
            GUI.color = new Color(1f, 1f, 1f, 0.06f);
            GUI.DrawTexture(new Rect(pRect.x + 8f * pScale, pRect.y + 1f, pRect.width - 16f * pScale, 1f),
                Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawSlot(int pIndex, Rect pRect, float pScale)
        {
            TechniqueDef def = SlotDef(pIndex);
            bool hover = pRect.Contains(Event.current.mousePosition);
            bool usable = IsUsable(def);
            bool pressed = _pressedSlot == pIndex && Time.unscaledTime < _pressedUntil;
            float cd = RemainingCooldown(def);

            // 底与描边：外深内浅两层，等效 1px 描边。
            Color bg = def == null
                ? new Color(0.08f, 0.09f, 0.11f, 0.92f)
                : pressed ? DSUITheme.CardBgActive
                : hover && usable ? DSUITheme.HoverBg
                : DSUITheme.InputBg;
            DSUIRoundArt.DrawRound(pRect, bg, 8f * pScale);
            Color edge = def == null
                ? new Color(0.18f, 0.19f, 0.23f, 0.9f)
                : usable ? new Color(0.55f, 0.44f, 0.32f, 0.85f)
                : new Color(0.26f, 0.27f, 0.31f, 0.85f);
            DSUIRoundArt.DrawRound(Inner(pRect, 1f * pScale), new Color(edge.r, edge.g, edge.b, edge.a * 0.55f), 7f * pScale);

            if (def != null)
            {
                Color tint = usable ? Tint(def) : new Color(0.42f, 0.41f, 0.40f, 1f);
                if (usable && hover)
                {
                    DSUIRoundArt.DrawGlow(Inner(pRect, 2f * pScale),
                        new Color(tint.r, tint.g, tint.b, 0.18f));
                }
                if (!TryDrawSprite(pIndex, pRect, pScale, usable))
                {
                    GUI.Label(new Rect(pRect.x, pRect.y + pRect.height * 0.18f, pRect.width, pRect.height * 0.5f),
                        FirstChar(DisplayName(def)), Style("glyph", 20, FontStyle.Bold, TextAnchor.MiddleCenter, tint, pScale));
                }
            }
            else
            {
                GUI.Label(new Rect(pRect.x, pRect.y + pRect.height * 0.16f, pRect.width, pRect.height * 0.56f),
                    "+", Style("empty", 20, FontStyle.Normal, TextAnchor.MiddleCenter, new Color(0.32f, 0.33f, 0.38f, 0.8f), pScale));
            }

            // 键位角标：左上，极淡。框高取「设计值」与「基准字号在当前倍率下的行高」较大者。
            int keyBase = Mathf.RoundToInt(10f * pScale);
            float keyH = Mathf.Max(15f * pScale, DSGUIStylePool.LineH(keyBase));
            GUI.Label(new Rect(pRect.x + 5f * pScale, pRect.y + 2f * pScale, 22f * pScale, keyH),
                (pIndex + 1).ToString(), Style("key", 10, FontStyle.Normal, TextAnchor.UpperLeft, DSUITheme.DimText, pScale));

            // 冷却：自下而上退去，中心显示剩余整秒。
            if (def != null && cd > 0f)
            {
                float k = Mathf.Clamp01(cd / Mathf.Max(0.1f, def.Cooldown));
                float h = (pRect.height - 2f) * k;
                DSUIRoundArt.DrawRound(new Rect(pRect.x + 1f, pRect.y + 1f, pRect.width - 2f, h),
                    new Color(0f, 0f, 0f, 0.58f), 7f * pScale);
                GUI.Label(new Rect(pRect.x, pRect.y + pRect.height * 0.30f, pRect.width, pRect.height * 0.4f),
                    Mathf.CeilToInt(cd).ToString(), Style("cd", 16, FontStyle.Bold, TextAnchor.MiddleCenter, DSUITheme.TitleText, pScale));
            }

            // 境界不足：右下角标所需阶位。「N阶」含中文，宽走实测兜底；高跟基准字号行高走。
            if (def != null && !usable)
            {
                string lockText = def.RequireRealmTier + UILocalization.Tr("阶", "T");
                GUIStyle lockStyle = Style("lock", 9, FontStyle.Normal, TextAnchor.MiddleRight,
                    new Color(0.78f, 0.52f, 0.34f, 0.9f), pScale);
                int lockBase = Mathf.RoundToInt(9f * pScale);
                float lockW = UIScale.FitTextW(lockStyle, lockText, 20f * pScale, 4f);
                float lockH = Mathf.Max(14f * pScale, DSGUIStylePool.LineH(lockBase));
                GUI.Label(new Rect(pRect.x + pRect.width - lockW, pRect.y + pRect.height - lockH, lockW, lockH),
                    lockText, lockStyle);
            }

            if (Event.current.type == EventType.MouseDown && Event.current.button == 1
                && pRect.Contains(Event.current.mousePosition))
            {
                if (!string.IsNullOrEmpty(_bindings[pIndex]))
                {
                    SaveBinding(pIndex, "");
                    Hint(UILocalization.Tr("已清除槽位 " + (pIndex + 1) + " 绑定", "Cleared slot " + (pIndex + 1) + " binding"));
                    Refresh();
                }
                Event.current.Use();
                return;
            }

            if (GUI.Button(pRect, GUIContent.none, GUIStyle.none)) Fire(pIndex);

            if (hover && def != null) DrawTip(pRect, def, usable, cd, pScale);
        }

        /// <summary>槽内图元：按槽位可用性整体调灰，图元缺失时返回 false 由调用方画首字。图元已在 Refresh 中缓存。</summary>
        private bool TryDrawSprite(int pIndex, Rect pRect, float pScale, bool pUsable)
        {
            Sprite sprite = pIndex >= 0 && pIndex < _slotSprites.Length ? _slotSprites[pIndex] : null;
            if (sprite == null) return false;
            Texture tex = sprite.texture;
            if (tex == null || tex.width <= 0 || tex.height <= 0) return false;
            Rect tr = sprite.textureRect;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);

            float inset = 7f * pScale;
            Rect inner = new Rect(pRect.x + inset, pRect.y + inset,
                pRect.width - inset * 2f, pRect.height - inset * 2f);
            Color prev = GUI.color;
            GUI.color = pUsable ? Color.white : new Color(0.55f, 0.55f, 0.58f, 0.75f);
            GUI.DrawTextureWithTexCoords(inner, tex, uv, true);
            GUI.color = prev;
            return true;
        }

        private void DrawTip(Rect pSlotRect, TechniqueDef pDef, bool pUsable, float pCd, float pScale)
        {
            bool en = UILocalization.IsEnglishUI;
            string line = DisplayName(pDef) + (en ? "  " : "　") + (en ? pDef.CostTextEn : pDef.CostText);
            if (pDef.RageCost > 0f)
            {
                float rage = _unit != null && _unit.isAlive()
                    ? RageSystem.Current(_unit, Time.realtimeSinceStartup) : 0f;
                line += en ? "  Rage " + Mathf.RoundToInt(pDef.RageCost) + " (" + Mathf.RoundToInt(rage) + ")"
                           : "　怒气 " + Mathf.RoundToInt(pDef.RageCost) + "（当前 " + Mathf.RoundToInt(rage) + "）";
            }
            if (!pUsable) line += en ? "  (Requires tier " + pDef.RequireRealmTier + ")" : "　（需 " + pDef.RequireRealmTier + " 阶）";
            else if (pCd > 0f) line += en ? "  Cooldown " + Mathf.CeilToInt(pCd) + "s" : "　冷却 " + Mathf.CeilToInt(pCd) + "s";

            GUIStyle style = Style("tip", 12, FontStyle.Normal, TextAnchor.UpperLeft, DSUITheme.BodyText, pScale);
            Vector2 size = style.CalcSize(new GUIContent(line));
            float w = Mathf.Min(size.x + 18f * pScale, Screen.width - 20f);
            float h = size.y + 10f * pScale;
            float x = Mathf.Clamp(pSlotRect.x + pSlotRect.width * 0.5f - w * 0.5f, 8f, Screen.width - w - 8f);
            float y = pSlotRect.y - h - 9f * pScale;

            Rect box = new Rect(x, y, w, h);
            DSUIRoundArt.DrawShadow(new Rect(x, y + 2f * pScale, w, h), new Color(0f, 0f, 0f, 0.4f), 6f * pScale);
            DSUIRoundArt.DrawRound(box, new Color(0.10f, 0.11f, 0.14f, 0.95f), 6f * pScale);
            DSUIRoundArt.DrawRound(Inner(box, 1f * pScale), new Color(0.36f, 0.32f, 0.26f, 0.55f), 5f * pScale);
            GUI.Label(new Rect(x + 9f * pScale, y + 5f * pScale, w - 18f * pScale, h - 10f * pScale), line, style);
        }

        private void Fire(int pIndex)
        {
            if (_unit == null || !_unit.isAlive()) return;
            TechniqueDef def = SlotDef(pIndex);
            if (def == null) { Hint(UILocalization.Tr("该槽位没有招式", "No technique in this slot")); return; }

            _pressedSlot = pIndex;
            _pressedUntil = Time.unscaledTime + 0.12f;

            try
            {
                string reason;
                Actor target = null;
                if (TechniqueCaster.Cast(_unit, def, target, out reason)) Hint(UILocalization.Tr("已放出：", "Cast: ") + DisplayName(def));
                else Hint(reason);
            }
            catch (Exception ex)
            {
                Hint(UILocalization.Tr("施放异常：", "Cast error: ") + ex.Message);
                Code.Core.Safe.Report("TechniqueBar", ex);
            }
        }

        private static void Hint(string pMessage)
        {
            // 新出现的失败/成功原因立即可见；同一条重复原因在 HintGap 内节流，避免连点刷屏。
            if (!_hintThrottle.ShouldShow(pMessage, Time.unscaledTime)) return;
            try { DSNotificationManager.NotifyInfo(UILocalization.Tr("招式　", "Technique  ") + pMessage); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueBar", ex); }
        }

        // ---------- 小工具与样式 ----------

        private static Rect Inner(Rect pRect, float pInset)
        {
            return new Rect(pRect.x + pInset, pRect.y + pInset,
                Mathf.Max(1f, pRect.width - pInset * 2f), Mathf.Max(1f, pRect.height - pInset * 2f));
        }

        private static Color Tint(TechniqueDef pDef)
        {
            return new Color32((byte)(pDef.Rgb >> 16), (byte)(pDef.Rgb >> 8), (byte)pDef.Rgb, 255);
        }

        private static string DisplayName(TechniqueDef pDef)
        {
            if (pDef == null) return string.Empty;
            if (UILocalization.IsEnglishUI && !string.IsNullOrEmpty(pDef.NameEn)) return pDef.NameEn;
            return pDef.NameZh ?? string.Empty;
        }

        private static string FirstChar(string pText)
        {
            return string.IsNullOrEmpty(pText) ? "·" : pText.Substring(0, 1);
        }

        /// <summary>
        /// 缓存的 GUIStyle：GUIStyle 持有原生资源，OnGUI 每帧 new 会在手机端持续制造原生垃圾，
        /// 所以按（用途|字号|字形|对齐）缓存一份，只改文字颜色。
        /// </summary>
        private static GUIStyle Style(string pKind, int pBaseFont, FontStyle pFontStyle, TextAnchor pAnchor, Color pColor, float pScale)
        {
            // 字号真源：屏幕比例 pScale × 全局字号系数 UiFontScale；用 LabelExact 避免被再缩放一次。
            float uiScale = Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
            int fs = Code.UI.UiFontAutoScale.ScaleFont(Mathf.RoundToInt(pBaseFont * pScale), uiScale);
            string key = pKind + "|" + fs + "|" + (int)pFontStyle + "|" + (int)pAnchor;
            GUIStyle style;
            if (!_styleCache.TryGetValue(key, out style))
            {
                style = new GUIStyle(DSGUIStylePool.LabelExact(fs, pFontStyle));
                style.alignment = pAnchor;
                _styleCache[key] = style;
            }
            style.normal.textColor = pColor;
            return style;
        }
    }
}
