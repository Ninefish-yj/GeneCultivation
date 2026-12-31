using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Moves;
using Code.Core;
using Code.Data;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 终极技独立槽位（2026-12-28 拍板 A1）：与技巧栏并排的一枚固定按钮，不占用现有 9 个技巧槽、不改技巧栏键位绑定。
    ///
    /// 接线口径：
    ///   · 入口只接「操控单位」（原版附身 / 操控模式 <see cref="ControllableUnit"/>），普通点选不算；与技巧栏取同一操控单位。
    ///   · 桌面端专用键 <see cref="UltimateInputMap.DedicatedKeyLabel"/>（E，UI 层映射 <see cref="KeyCode.E"/>），
    ///     不在技巧栏占用集合内；手机端无键盘，槽位本身就是可点按的屏幕按钮。
    ///   · 施放走 <see cref="UltimateCaster.TryCast"/>；可用性 / 冷却 / 不可用原因读 <see cref="UltimateCaster.Describe"/>。
    ///   · B1 不耗怒气（不读 RageSystem）；C1 无条件（只看 存活 + 11 阶 + 冷却就绪 + 持有可终极条目）；E1 AI 不调用，仅玩家手动释放。
    /// </summary>
    public sealed class UltimateBar : MonoBehaviour
    {
        private const float RefreshInterval = 0.25f;
        private const float HintGap = 0.5f;
        private const float PressedUntil = 0.12f;

        private static readonly Dictionary<string, GUIStyle> _styleCache = new Dictionary<string, GUIStyle>();

        private Actor _unit;
        private UltimateCaster.UltimateCastInfo _info;
        private float _nextRefresh;
        private bool _pressed;
        private float _pressedUntil;
        private static readonly FeedbackThrottle _hintThrottle = new FeedbackThrottle(HintGap);

        private void Update()
        {
            try { HandleKeys(); }
            catch (Exception ex) { Safe.Report("UltimateBar", ex); }
        }

        private void OnGUI()
        {
            try { Draw(); }
            catch (Exception ex) { Safe.Report("UltimateBar", ex); }
        }

        private void Refresh()
        {
            _unit = null;
            _info = null;
            if (World.world == null) return;

            Actor unit = null;
            try
            {
                if (ControllableUnit.isControllingUnit()) unit = ControllableUnit.getControllableUnit();
            }
            catch (Exception ex) { Safe.Report("UltimateBar", ex); unit = null; }
            if (unit == null || !unit.isAlive()) return;
            if (CultivationData.GetRealmTier(unit) <= 0) return;
            if (string.IsNullOrEmpty(AbilityCodexIdentity.GetId(unit))) return;

            _unit = unit;
            _info = UltimateCaster.Describe(unit);
        }

        private void HandleKeys()
        {
            if (Time.unscaledTime >= _nextRefresh)
            {
                _nextRefresh = Time.unscaledTime + RefreshInterval;
                Refresh();
            }

            // 技巧库面板打开时由它接管按键，终极槽位也一并让位，避免点穿。
            if (TechniqueLibraryPanel.IsOpen) return;
            if (_unit == null) return;

            if (Input.GetKeyDown(KeyCode.E))
            {
                Fire();
            }
        }

        private void Draw()
        {
            if (TechniqueLibraryPanel.IsOpen) return;
            if (_unit == null || _info == null) return;

            // 技巧栏当前停靠矩形（含库按钮）；终极槽位挂在旁边，布局算式见 UltimateBarLayout。
            TechniqueBarPlacement place = TechniqueBarLayout.Current;
            float scale = place.Scale;
            UiBox button = UltimateBarLayout.Compute(Screen.width, Screen.height, place.Panel, place.Bar, place.Library, scale,
                place.Safe, place.Status, TechniqueBarLayout.CornerHud(TechniqueBarLayout.Scale));

            Rect rect = new Rect(button.X, button.Y, button.W, button.H);
            InputBlocker.ReportWindowRect(rect);

            bool ok = _info.Reason == UltimateReason.Ok;
            bool hover = rect.Contains(Event.current.mousePosition);
            float cd = _info.CooldownLeft;

            // 底与描边：可用时高亮金边，否则压暗。
            Color bg = _pressed ? DSUITheme.CardBgActive : hover && ok ? DSUITheme.HoverBg : DSUITheme.InputBg;
            DSUIRoundArt.DrawRound(rect, bg, 10f * scale);
            Color edge = ok ? new Color(0.85f, 0.66f, 0.30f, 0.95f) : new Color(0.30f, 0.29f, 0.30f, 0.85f);
            DSUIRoundArt.DrawRound(Inner(rect, 1f * scale), new Color(edge.r, edge.g, edge.b, edge.a * 0.55f), 9f * scale);

            if (ok && hover)
            {
                DSUIRoundArt.DrawGlow(Inner(rect, 2f * scale), new Color(0.85f, 0.66f, 0.30f, 0.18f));
            }

            // 招式首字（无注册图元时的兜底字形；与技巧栏一致）。
            string label = _info.NameZh ?? "·";
            Color tint = ok ? Color.white : new Color(0.55f, 0.55f, 0.58f, 0.85f);
            GUI.Label(new Rect(rect.x, rect.y + rect.height * 0.16f, rect.width, rect.height * 0.5f),
                FirstChar(label), Style("glyph", 20, FontStyle.Bold, TextAnchor.MiddleCenter, tint, scale));

            // 键位角标：左上，极淡（桌面端提示；手机端忽略）。
            int keyBase = Mathf.RoundToInt(10f * scale);
            float keyH = Math.Max(15f * scale, DSGUIStylePool.LineH(keyBase));
            GUI.Label(new Rect(rect.x + 5f * scale, rect.y + 2f * scale, 24f * scale, keyH),
                UltimateInputMap.DedicatedKeyLabel, Style("key", 10, FontStyle.Normal, TextAnchor.UpperLeft, DSUITheme.DimText, scale));

            // 冷却：自下而上退去，中心显示剩余整秒。
            if (cd > 0f)
            {
                float k = Mathf.Clamp01(cd / UltimateRule.DefaultCooldown);
                float h = (rect.height - 2f) * k;
                DSUIRoundArt.DrawRound(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, h),
                    new Color(0f, 0f, 0f, 0.58f), 8f * scale);
                GUI.Label(new Rect(rect.x, rect.y + rect.height * 0.30f, rect.width, rect.height * 0.4f),
                    Mathf.CeilToInt(cd).ToString(), Style("cd", 16, FontStyle.Bold, TextAnchor.MiddleCenter, DSUITheme.TitleText, scale));
            }

            // 不可用原因角标：境界不足标所需阶位；其余原因走 tooltip。
            if (_info.Reason == UltimateReason.RealmBelowGate)
            {
                string lockText = UltimateRule.RealmGate + UILocalization.Tr("阶", "T");
                GUIStyle lockStyle = Style("lock", 9, FontStyle.Normal, TextAnchor.MiddleRight,
                    new Color(0.78f, 0.52f, 0.34f, 0.9f), scale);
                int lockBase = Mathf.RoundToInt(9f * scale);
                float lockW = UIScale.FitTextW(lockStyle, lockText, 22f * scale, 4f);
                float lockH = Math.Max(14f * scale, DSGUIStylePool.LineH(lockBase));
                GUI.Label(new Rect(rect.x + rect.width - lockW, rect.y + rect.height - lockH, lockW, lockH),
                    lockText, lockStyle);
            }

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none)) Fire();
            if (hover) DrawTip(rect, scale);
        }

        private void DrawTip(Rect pRect, float pScale)
        {
            string reason = _info.Reason == UltimateReason.Ok
                ? (_info.NameZh ?? string.Empty)
                : UltimateCaster.ReasonText(_info.Reason);
            if (_info.CooldownLeft > 0f && _info.Reason == UltimateReason.OnCooldown)
            {
                reason += UILocalization.IsEnglishUI
                    ? "  Cooldown " + Mathf.CeilToInt(_info.CooldownLeft) + "s"
                    : "　冷却 " + Mathf.CeilToInt(_info.CooldownLeft) + "s";
            }

            GUIStyle style = Style("tip", 12, FontStyle.Normal, TextAnchor.UpperLeft, DSUITheme.BodyText, pScale);
            Vector2 size = style.CalcSize(new GUIContent(reason));
            float w = Mathf.Min(size.x + 18f * pScale, Screen.width - 20f);
            float h = size.y + 10f * pScale;
            float x = Mathf.Clamp(pRect.x + pRect.width * 0.5f - w * 0.5f, 8f, Screen.width - w - 8f);
            float y = pRect.y - h - 9f * pScale;

            Rect box = new Rect(x, y, w, h);
            DSUIRoundArt.DrawShadow(new Rect(x, y + 2f * pScale, w, h), new Color(0f, 0f, 0f, 0.4f), 6f * pScale);
            DSUIRoundArt.DrawRound(box, new Color(0.10f, 0.11f, 0.14f, 0.95f), 6f * pScale);
            DSUIRoundArt.DrawRound(Inner(box, 1f * pScale), new Color(0.36f, 0.32f, 0.26f, 0.55f), 5f * pScale);
            GUI.Label(new Rect(x + 9f * pScale, y + 5f * pScale, w - 18f * pScale, h - 10f * pScale), reason, style);
        }

        private void Fire()
        {
            if (_unit == null || !_unit.isAlive()) return;
            _pressed = true;
            _pressedUntil = Time.unscaledTime + PressedUntil;

            try
            {
                string reason;
                if (UltimateCaster.TryCast(_unit, null, out reason))
                    Hint(UILocalization.Tr("已放出：", "Cast: ") + (_info != null ? _info.NameZh : string.Empty));
                else
                    Hint(reason);
            }
            catch (Exception ex)
            {
                Hint(UILocalization.Tr("施放异常：", "Cast error: ") + ex.Message);
                Safe.Report("UltimateBar", ex);
            }
            _nextRefresh = 0f;
        }

        private void Hint(string pMessage)
        {
            if (!_hintThrottle.ShouldShow(pMessage, Time.unscaledTime)) return;
            try { DSNotificationManager.NotifyInfo(UILocalization.Tr("终极技　", "Ultimate  ") + pMessage); }
            catch (Exception ex) { Safe.Report("UltimateBar", ex); }
        }

        // ---------- 小工具与样式 ----------

        private static Rect Inner(Rect pRect, float pInset)
        {
            return new Rect(pRect.x + pInset, pRect.y + pInset,
                Mathf.Max(1f, pRect.width - pInset * 2f), Mathf.Max(1f, pRect.height - pInset * 2f));
        }

        private static string FirstChar(string pText)
        {
            return string.IsNullOrEmpty(pText) ? "·" : pText.Substring(0, 1);
        }

        private static GUIStyle Style(string pKind, int pBaseFont, FontStyle pFontStyle, TextAnchor pAnchor, Color pColor, float pScale)
        {
            float uiScale = Mathf.Clamp(GeneCultivationConfig.UiFontScale, 1f, GeneCultivationConfig.MaxFontScale);
            int fs = UiFontAutoScale.ScaleFont(Mathf.RoundToInt(pBaseFont * pScale), uiScale);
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
