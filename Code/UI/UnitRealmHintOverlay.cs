using System.Collections.Generic;
using Code.Core;
using Code.Realm;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.UI
{
    /// <summary>
    /// 挂载在单位面板「境界」行上的交互探针：
    /// 桌面端悬停显示，移动端点按切换固定显示；不新增面板行，不抢原面板输入。
    /// </summary>
    public sealed class UnitRealmHintTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private UnitRealmHintOverlay _overlay;

        internal void Bind(UnitRealmHintOverlay pOverlay)
        {
            _overlay = pOverlay;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_overlay != null) _overlay.SetHover(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_overlay != null) _overlay.SetHover(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_overlay != null) _overlay.TogglePinned();
        }
    }

    /// <summary>
    /// 单位面板「境界」行的 IMGUI 悬浮提示窗口：
    /// 纯逻辑模型由 RealmTalentHintBuilder 生成，本类只负责分段/分栏布局与绘制；
    /// 跟随光标（固定显示时贴行侧边）、屏幕四边避让；不占焦点，OnGUI 仅绘制并上报 InputBlocker 区域。
    /// </summary>
    public sealed class UnitRealmHintOverlay : MonoBehaviour
    {
        private const float PadBase = 12f;
        private const float SectionPadBase = 8f;
        private const float LabelGapBase = 10f;
        private const float MinWidthBase = 320f;
        private const float MaxWidthBase = 480f;

        private static readonly Dictionary<string, GUIStyle> StyleCache = new Dictionary<string, GUIStyle>();

        private Actor _actor;
        private long _actorId = -1L;
        private RectTransform _rowAnchor;
        private bool _hover;
        private bool _pinned;
        private RealmHintModel _model;

        internal static UnitRealmHintOverlay EnsureAttached(UnitWindow window)
        {
            if (window == null) return null;
            var overlay = window.GetComponent<UnitRealmHintOverlay>();
            if (overlay == null) overlay = window.gameObject.AddComponent<UnitRealmHintOverlay>();
            return overlay;
        }

        internal void BindActor(Actor pActor)
        {
            long id = pActor != null ? pActor.getID() : -1L;
            if (id != _actorId)
            {
                _hover = false;
                _pinned = false;
                _model = null;
            }
            _actor = pActor;
            _actorId = id;
        }

        internal void BindRow(RectTransform pRowAnchor)
        {
            _rowAnchor = pRowAnchor;
        }

        internal void SetHover(bool pOn)
        {
            if (_hover == pOn) return;
            _hover = pOn;
            if (pOn) _model = null;
        }

        internal void TogglePinned()
        {
            _pinned = !_pinned;
            if (_pinned) _model = null;
        }

        private void OnDisable() { Clear(); }
        private void OnDestroy() { Clear(); }

        private void Clear()
        {
            _hover = false;
            _pinned = false;
            _model = null;
        }

        private bool Visible { get { return (_hover || _pinned) && _actor != null && _actor.isAlive(); } }

        private void OnGUI()
        {
            if (!Visible) return;
            try
            {
                if (_model == null) _model = RealmJudge.BuildRealmHint(_actor);
                if (_model == null) return;
                DrawHint(_model);
            }
            catch (System.Exception ex) { Safe.Report("UnitRealmHintOverlay", ex); }
        }

        private void DrawHint(RealmHintModel pModel)
        {
            float s = Mathf.Clamp(TechniqueBarLayout.Scale, 0.9f, 1.85f);
            int titlePx = FontPx(15, s);
            int sectionPx = FontPx(12, s);
            int bodyPx = FontPx(12, s);

            GUIStyle titleStyle = TextStyle(titlePx, FontStyle.Bold, DSUITheme.AccentGold, false, TextAnchor.MiddleLeft);
            GUIStyle sectionStyle = TextStyle(sectionPx, FontStyle.Bold, DSUITheme.AccentGold, false, TextAnchor.MiddleLeft);
            GUIStyle labelStyle = TextStyle(bodyPx, FontStyle.Normal, DSUITheme.SecondaryText, true, TextAnchor.UpperLeft);
            GUIStyle valueStyle = TextStyle(bodyPx, FontStyle.Normal, DSUITheme.BodyText, true, TextAnchor.UpperLeft);
            GUIStyle warnStyle = TextStyle(bodyPx, FontStyle.Normal, DSUITheme.WarningOrange, true, TextAnchor.UpperLeft);

            float pad = PadBase * s;
            float secPad = SectionPadBase * s;
            float labelGap = LabelGapBase * s;
            float titleH = Mathf.Ceil(titlePx * 1.45f) + 2f * s;
            float sectionH = Mathf.Ceil(sectionPx * 1.45f) + 2f * s;

            // 1) 宽度自适应：按单行自然宽度求理想值，再夹到 [min, max] 与屏幕宽。
            float ideal = 0f;
            ideal = Mathf.Max(ideal, titleStyle.CalcSize(new GUIContent(pModel.Title)).x + pad * 2f);
            float maxLabelW = 0f;
            for (int i = 0; i < pModel.Sections.Count; i++)
            {
                RealmHintSection sec = pModel.Sections[i];
                ideal = Mathf.Max(ideal, sectionStyle.CalcSize(new GUIContent(sec.Header)).x + secPad * 2f + pad * 2f);
                for (int r = 0; r < sec.Rows.Count; r++)
                {
                    float lw = labelStyle.CalcSize(new GUIContent(sec.Rows[r].Label)).x;
                    if (lw > maxLabelW) maxLabelW = lw;
                }
            }
            float rowLineW = 0f;
            for (int i = 0; i < pModel.Sections.Count; i++)
            {
                RealmHintSection sec = pModel.Sections[i];
                for (int r = 0; r < sec.Rows.Count; r++)
                {
                    float vw = valueStyle.CalcSize(new GUIContent(sec.Rows[r].Value)).x;
                    if (vw > rowLineW) rowLineW = vw;
                }
            }
            float labelColTry = Mathf.Min(maxLabelW + labelGap, 150f * s);
            ideal = Mathf.Max(ideal, pad * 2f + secPad * 2f + labelColTry + rowLineW);

            float width = UnitHintLayout.ClampWidth(ideal, MinWidthBase * s, MaxWidthBase * s, Screen.width, 8f * s);
            float contentW = width - pad * 2f;
            float sectionInnerW = contentW - secPad * 2f;
            float labelCol = Mathf.Clamp(maxLabelW + labelGap, 0f, Mathf.Min(sectionInnerW * 0.46f, 160f * s));
            float valueCol = Mathf.Max(40f * s, sectionInnerW - labelCol);

            // 2) 预排版：先算每段/每行高度，得到总高度；记录每行 y 供绘制。
            var secLayouts = new List<SectionLayout>(pModel.Sections.Count);
            float y = pad;
            y += titleH + 6f * s; // 标题 + 分隔线前间距
            y += 7f * s;
            for (int i = 0; i < pModel.Sections.Count; i++)
            {
                RealmHintSection sec = pModel.Sections[i];
                var sl = new SectionLayout { Section = sec, Top = y, HeaderTop = y + secPad, RowTop = new List<float>(sec.Rows.Count), RowH = new List<float>(sec.Rows.Count) };
                float ry = y + secPad + sectionH + 4f * s;
                for (int r = 0; r < sec.Rows.Count; r++)
                {
                    RealmHintRow row = sec.Rows[r];
                    GUIStyle vs = row.Warning ? warnStyle : valueStyle;
                    float lh = labelStyle.CalcHeight(new GUIContent(row.Label), labelCol > 0f ? labelCol : 1f);
                    float vh = vs.CalcHeight(new GUIContent(row.Value), valueCol);
                    float rh = Mathf.Max(lh, vh);
                    sl.RowTop.Add(ry);
                    sl.RowH.Add(rh);
                    ry += rh + 4f * s;
                }
                sl.Bottom = ry + secPad - 4f * s;
                y = sl.Bottom + 6f * s;
                secLayouts.Add(sl);
            }
            float height = y - 6f * s + pad;

            // 3) 定位：跟随光标 / 固定时贴行右上方；四边避让。
            Vector2 anchor = CursorGuiPos();
            if (_pinned && !_hover) anchor = RowSideAnchor(anchor);
            float x, py;
            UnitHintLayout.Place(anchor.x, anchor.y, width, height, Screen.width, Screen.height, out x, out py, 18f * s, 8f * s);
            Rect box = new Rect(x, py, width, height);
            InputBlocker.ReportWindowRect(box);

            // 4) 绘制：阴影 + 圆角底 + 描边 → 标题 → 分隔线 → 各段卡片与对齐行。
            DSUIRoundArt.DrawShadow(new Rect(x, py + 5f * s, width, height), new Color(0f, 0f, 0f, 0.5f), 12f * s);
            DSUIRoundArt.DrawRound(box, new Color(DSUITheme.WindowBg.r, DSUITheme.WindowBg.g, DSUITheme.WindowBg.b, 0.97f), 10f * s);
            Color border = DSUITheme.AccentGold;
            border.a = 0.55f;
            DSUIRoundArt.DrawRound(new Rect(x + 1f * s, py + 1f * s, width - 2f * s, height - 2f * s), border, 9f * s);

            float cx = x + pad;
            GUI.Label(new Rect(cx, py + pad - 2f * s, contentW, titleH), pModel.Title, titleStyle);
            float sepY = py + pad + titleH + 4f * s;
            DSUIRoundArt.DrawRound(new Rect(cx, sepY, contentW, Mathf.Max(1f, 1f * s)), DSUITheme.Separator, 1f);

            for (int i = 0; i < secLayouts.Count; i++)
            {
                SectionLayout sl = secLayouts[i];
                float sy = py + sl.Top;
                Rect secRect = new Rect(cx, sy, contentW, sl.Bottom - sl.Top);
                Color card = DSUITheme.CardBg;
                card.a = 0.92f;
                DSUIRoundArt.DrawRound(secRect, card, 6f * s);
                float accentW = Mathf.Max(2f, 2.5f * s);
                DSUIRoundArt.DrawRound(new Rect(secRect.x + secPad * 0.45f, sy + secPad + 2f * s, accentW, sectionH - 4f * s), DSUITheme.AccentGold, 1f);

                GUI.Label(new Rect(cx + secPad + 6f * s, py + sl.HeaderTop, sectionInnerW - 6f * s, sectionH), sl.Section.Header, sectionStyle);

                for (int r = 0; r < sl.Section.Rows.Count; r++)
                {
                    RealmHintRow row = sl.Section.Rows[r];
                    float ry = py + sl.RowTop[r];
                    float rh = sl.RowH[r];
                    Rect labelRect = new Rect(cx + secPad, ry, labelCol > 0f ? labelCol - labelGap * 0.5f : 1f, rh);
                    Rect valueRect = new Rect(cx + secPad + labelCol, ry, valueCol, rh);
                    GUI.Label(labelRect, row.Label, labelStyle);
                    GUI.Label(valueRect, row.Value, row.Warning ? warnStyle : valueStyle);
                }
            }
        }

        private struct SectionLayout
        {
            public RealmHintSection Section;
            public float Top;
            public float HeaderTop;
            public float Bottom;
            public List<float> RowTop;
            public List<float> RowH;
        }

        private static int FontPx(int pBase, float pScale)
        {
            return GeneCultivationConfig.ScaleFont(Mathf.Max(1, Mathf.RoundToInt(pBase * pScale)));
        }

        private static GUIStyle TextStyle(int pPx, FontStyle pFontStyle, Color pColor, bool pWrap, TextAnchor pAnchor)
        {
            string key = pPx + "|" + (int)pFontStyle + "|" + ColorKey(pColor) + "|" + (pWrap ? 1 : 0) + "|" + (int)pAnchor;
            GUIStyle style;
            if (!StyleCache.TryGetValue(key, out style))
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = pPx,
                    fontStyle = pFontStyle,
                    wordWrap = pWrap,
                    alignment = pAnchor,
                    clipping = TextClipping.Clip,
                    richText = false,
                };
                style.padding = new RectOffset(0, 0, 0, 0);
                style.margin = new RectOffset(0, 0, 0, 0);
                style.normal.textColor = pColor;
                StyleCache[key] = style;
            }
            return style;
        }

        private static uint ColorKey(Color pColor)
        {
            uint r = (uint)Mathf.RoundToInt(Mathf.Clamp01(pColor.r) * 255f);
            uint g = (uint)Mathf.RoundToInt(Mathf.Clamp01(pColor.g) * 255f);
            uint b = (uint)Mathf.RoundToInt(Mathf.Clamp01(pColor.b) * 255f);
            uint a = (uint)Mathf.RoundToInt(Mathf.Clamp01(pColor.a) * 255f);
            return (r << 24) | (g << 16) | (b << 8) | a;
        }

        private static Vector2 CursorGuiPos()
        {
            Vector3 m = Input.mousePosition;
            return new Vector2(m.x, Screen.height - m.y);
        }

        private Vector2 RowSideAnchor(Vector2 pFallback)
        {
            if (_rowAnchor == null) return pFallback;
            try
            {
                Canvas canvas = GetComponentInParent<Canvas>();
                Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
                var corners = new Vector3[4];
                _rowAnchor.GetWorldCorners(corners);
                Vector2 rightTop = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);
                return new Vector2(rightTop.x, Screen.height - rightTop.y);
            }
            catch (System.Exception ex) { Safe.Report("UnitRealmHintOverlay", ex); return pFallback; }
        }
    }
}
