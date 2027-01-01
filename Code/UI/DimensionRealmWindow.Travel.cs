using Code.Core;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        /// <summary>星盘关闭时仍可返回。退出的是当前世界，操作不依赖选中单位或旅行者存活状态。</summary>
        public static void DrawTravelHud()
        {
            if (!DimensionRealmManager.IsVisiting && !DimensionRealmManager.IsTravelPending) return;
            Rect sa = Screen.safeArea;
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(Screen.width, Screen.height, sa.x, sa.y, sa.width, sa.height);
            int px = Mathf.Clamp(Mathf.RoundToInt(Screen.height / 72f), 12, 18);
            string label = TravelButtonLabel();
            float width = Mathf.Min(safe.W - 12f, Instance.TextW(label, px, FontStyle.Bold) + 36f);
            var button = new Rect(safe.X + (safe.W - width) * 0.5f, safe.Y + 8f, width, Mathf.Max(34f, px * 2.5f));
            Instance.DrawReturnButton(button, label, px);
            InputBlocker.ReportWindowRect(button);
        }

        private static string TravelButtonLabel()
        {
            return UILocalization.Get(DimensionRealmManager.IsTravelPending ? "dim_window_travel_pending" : "dim_window_exit_space");
        }

        private void DrawReturnButton(Rect rect, string label, int px)
        {
            bool pending = DimensionRealmManager.IsTravelPending;
            bool hover = !pending && rect.Contains(Event.current.mousePosition);
            DSUIRoundArt.DrawFrame(rect, hover ? DSUITheme.CardBgActive : CosmicCanvas.Panel,
                pending ? CosmicCanvas.Hairline : CosmicCanvas.HairlineLit, 7f);
            DrawText(rect, label, px, pending ? DSUITheme.SecondaryText : DSUITheme.TitleText, TextAnchor.MiddleCenter, FontStyle.Bold);
            if (!pending && GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                if (DimensionRealmManager.ReturnToMainWorld()) Hide();
                else Notify(UILocalization.Get("dim_window_action_failed"));
            }
        }

        private void DrawVisitPanel()
        {
            if (DimensionRealmManager.IsTravelPending)
            {
                DrawTravelHud();
                return;
            }
            _layout = ResolveLayout();
            float u = _layout.Unit;
            var safe = ToRect(_layout.Safe);
            var space = DimensionRealmManager.VisitingSpace;
            float width = Mathf.Min(safe.width - 24f * u, 460f * u);
            float pad = 16f * u;
            float innerW = width - 2f * pad;
            float controlH = Mathf.Max(36f, 42f * u);
            string title = string.Format(UILocalization.Get("dim_space_title_fmt"), space.OwnerName, DimensionRealmManager.GetStageName(space));
            string desc = string.Format(UILocalization.Get("dim_window_exit_space_desc"), DimensionRealmManager.GetOwnerDisplayName(space));
            int bodyPx = IPx(14f, 11f);
            float textH = TextH(desc, bodyPx, innerW) + 4f;
            float baseH = 2f * controlH + textH + 4f * pad;
            float mapH = Mathf.Min(300f * u, safe.height - baseH - 3f * pad);
            bool showMap = mapH >= 130f * u;
            float height = baseH + (showMap ? mapH + pad : 0f);
            var card = new Rect(safe.center.x - width * 0.5f, safe.center.y - height * 0.5f, width, height);
            DrawGlassCard(card, 8f * u);
            if (Event.current.type == EventType.Repaint)
                CosmicCanvas.DrawCornerBrackets(card, CosmicCanvas.HairlineLit, 14f * u, 1.5f);
            float left = card.x + pad;
            DrawText(new Rect(left, card.y + pad, innerW - controlH - pad, controlH), title,
                IPx(18f, 13f), DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            DrawCloseButton(new Rect(card.xMax - pad - controlH, card.y + pad, controlH, controlH), u);
            if (showMap) DrawLiveMiniMap(new Rect(left, card.y + pad * 2f + controlH, innerW, mapH), space, false);
            float buttonY = card.yMax - pad - controlH;
            DrawText(new Rect(left, buttonY - pad - textH, innerW, textH), desc, bodyPx, DSUITheme.BodyText,
                TextAnchor.MiddleLeft, FontStyle.Normal, true);
            DrawReturnButton(new Rect(left, buttonY, innerW, controlH), TravelButtonLabel(), IPx(15f, 12f));
            InputBlocker.ReportWindowRect(card);
        }
    }
}
