using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
        private static readonly string[] ChapterDescriptions =
        {
            "codex_route_overview", "library_ability_summary", "codex_global_stats",
            "codex_factions", "codex_world_threat", "library_pantheon_summary"
        };
        private Vector2 _homeScroll;

        internal void OpenLibrary()
        {
            SelectChapter(Tab.Home);
            _statusMessage = "";
            _visible = true;
        }

        internal void ToggleLibrary()
        {
            if (_visible) _visible = false;
            else OpenLibrary();
        }

        private void SelectChapter(Tab chapter)
        {
            _currentTab = chapter;
            _homeScroll = _genericScroll = _leftScroll = _abilityScroll = _realmPathScroll = _realmCardsScroll = Vector2.zero;
            if (chapter == Tab.Home) _navScroll = Vector2.zero;
        }

        private void DrawLibraryHome(Rect area)
        {
            float gap = UIScale.Px(14f);
            float inset = Mathf.Min(gap * 1.5f, area.width * 0.05f);
            Rect view = new Rect(area.x + inset, area.y + gap, area.width - inset * 2,
                Mathf.Max(1f, area.height - 2 * gap));
            int count = VisibleTabCount() - 1;
            var title = DSGUIStylePool.Label(_currentFontSize + 2, FontStyle.Bold, true, TextAnchor.UpperLeft);
            var subtitle = DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true, TextAnchor.UpperLeft);
            float width = Mathf.Max(1f, view.width - ScrollGutter());
            int cols = width >= 2 * Mathf.Max(UIScale.Px(226f), DSGUIStylePool.LineH(_currentFontSize) * 11) + gap ? 2 : 1;
            int rows = (count + cols - 1) / cols;
            float cardW = (width - (cols - 1) * gap) / cols;
            float textW = Mathf.Max(1f, cardW - 2 * inset);
            float cardH = Mathf.Min(UIScale.Px(146f), (view.height - gap * (rows - 1)) / rows);
            for (int i = 1; i <= count; i++)
            {
                int tab = (int)VisibleTabAt(i);
                float lines = DSUIText.Height(UILocalization.Get(TabKeys[tab]), title, textW)
                    + DSUIText.Height(UILocalization.Get(ChapterDescriptions[tab]), subtitle, textW);
                cardH = Mathf.Max(cardH, lines + 2 * inset + SpacingSmall);
            }
            float total = rows * (cardH + gap) - gap;
            float y = Mathf.Max(0f, (view.height - total) * 0.5f);
            var content = new Rect(0, 0, width, Mathf.Max(total, view.height));
            _homeScroll = DSTouchScroll.Handle(DSUIScroll.BeginGui(view, _homeScroll, content), ScreenRect(view));
            for (int i = 0; i < count; i++)
            {
                Tab tab = VisibleTabAt(i + 1);
                float x = i % cols * (cardW + gap);
                if (i == count - 1 && count % cols != 0) x = (width - cardW) * 0.5f;
                var rect = new Rect(x, y + i / cols * (cardH + gap), cardW, cardH);
                bool hot = rect.Contains(Event.current.mousePosition);
                CosmicCanvas.DrawGlass(rect, hot ? CosmicCanvas.PanelActive : CosmicCanvas.Panel,
                    hot ? CosmicCanvas.HairlineLit : CosmicCanvas.Hairline, 8f, 1f);
                CosmicCanvas.DrawVLine(new Rect(rect.x + 1, rect.y + inset, 2, cardH - 2 * inset),
                    hot ? CosmicCanvas.GoldBright : CosmicCanvas.GoldDim);
                string label = UILocalization.Get(TabKeys[(int)tab]);
                string hint = UILocalization.Get(ChapterDescriptions[(int)tab]);
                float h1 = DSUIText.Height(label, title, textW);
                float h2 = DSUIText.Height(hint, subtitle, textW);
                float top = rect.center.y - (h1 + h2 + SpacingSmall) * 0.5f;
                Label2(new Rect(x + inset, top, textW, h1), label, title, CosmicCanvas.GoldBright);
                Label2(new Rect(x + inset, top + h1 + SpacingSmall, textW, h2), hint, subtitle, CosmicCanvas.Body);
                if (GUI.Button(rect, GUIContent.none, GUIStyle.none)) SelectChapter(tab);
            }
            DSUIScroll.End();
        }
    }
}
