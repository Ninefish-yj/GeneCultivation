using System;
using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private Vector2 _panelLocalMouse = new Vector2(-99999f, -99999f);

        private float Px(float pBase, float pMin = 10.5f)
        {
            return Mathf.Max(pMin, Mathf.Round(pBase * _layout.Unit));
        }

        private int IPx(float pBase, float pMin = 10.5f)
        {
            return Mathf.Max(9, Mathf.RoundToInt(Px(pBase, pMin)));
        }

        private void DrawPanelShell(DimensionRealmLayout pL)
        {
            if (Event.current.type != EventType.Repaint) return;
            Rect panel = ToRect(pL.Panel);
            CosmicCanvas.DrawGlassPanel(panel, CosmicCanvas.Panel, CosmicCanvas.Hairline, 8f * pL.Unit);
            CosmicCanvas.DrawCornerBrackets(panel, CosmicCanvas.HairlineLit, 14f * pL.Unit, 1.5f);
        }

        private void DrawPanelContent(DimensionRealmLayout pL, List<UnitDimensionSpace> spaces)
        {
            Rect view = _uiPanelContentRect;
            if (view.width <= 1f || view.height <= 1f) return;

            UnitDimensionSpace selected = CurrentSpace();
            List<ActionCardSpec> cards = _page == RealmPage.Actions ? BuildActionCards(selected) : null;
            float natural = _page == RealmPage.World ? WorldContent(view.width, spaces, false)
                : _page == RealmPage.Detail ? MeasureDetailContent(view.width)
                : MeasureActionsContent(view.width, cards);
            UnitDimensionSpace mapSpace = selected ?? (spaces != null && spaces.Count > 0 ? spaces[0] : null);
            float mapY = natural + 12f * pL.Unit;
            float mapH = pL.SideMap.IsDefault && mapSpace != null ? Mathf.Min(view.width, 230f * pL.Unit) + 130f * pL.Unit : 0f;
            float contentH = Mathf.Max(view.height, mapH > 0f ? mapY + mapH : natural);
            float maxScroll = Mathf.Max(0f, contentH - view.height);
            _panelScroll.y = Mathf.Clamp(_panelScroll.y, 0f, maxScroll);

            if (Event.current.type == EventType.ScrollWheel && view.Contains(Event.current.mousePosition))
            {
                _panelScroll.y = Mathf.Clamp(_panelScroll.y + Event.current.delta.y * 28f * pL.Unit, 0f, maxScroll);
                Event.current.Use();
            }

            Vector2 m = Event.current.mousePosition;
            _panelLocalMouse = view.Contains(m)
                ? new Vector2(m.x - view.x, m.y - view.y + _panelScroll.y)
                : new Vector2(-99999f, -99999f);

            // 全部卡片、图标、文本与按钮共用内容坐标，滚动只平移一次。
            GUI.BeginClip(view);
            GUI.BeginGroup(new Rect(0f, -_panelScroll.y, view.width, contentH));
            try
            {
                if (mapH > 0f && mapY < _panelScroll.y + view.height)
                    DrawLiveMiniMap(new Rect(0f, mapY, view.width, mapH), mapSpace, _page == RealmPage.World);
                switch (_page)
                {
                    case RealmPage.World: WorldContent(view.width, spaces, true); break;
                    case RealmPage.Detail: DrawDetailContent(view.width, view.height); break;
                    default: DrawActionsContent(view.width, cards); break;
                }
            }
            finally
            {
                GUI.EndGroup();
                GUI.EndClip();
            }
            if (maxScroll > 0f)
            {
                float thumb = Mathf.Min(view.height, Mathf.Max(24f * pL.Unit, view.height * view.height / contentH));
                float y = view.y + _panelScroll.y / maxScroll * (view.height - thumb);
                DSUIRoundArt.DrawRound(new Rect(view.xMax + 4f * pL.Unit, y, 3f * pL.Unit, thumb),
                    CosmicCanvas.HairlineLit, 2f);
            }
        }

        private bool DrawSmallButton(Rect r, string pText, Color pFg, Color pBg, Color pBorder, int pPx)
        {
            bool hover = r.Contains(_panelLocalMouse);
            float rad = Mathf.Min(7f * _layout.Unit, r.height * 0.45f);
            DSUIRoundArt.DrawRound(r, Alpha(pBorder, hover ? 0.85f : 0.58f), rad);
            Rect inner = new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f);
            DSUIRoundArt.DrawRound(inner, hover ? DSUITheme.HoverBg : pBg, Mathf.Max(1f, rad - 1f));
            DrawText(r, pText, pPx, pFg, TextAnchor.MiddleCenter, FontStyle.Bold);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private float SmallButtonWidth(string pText, int pPx, float pUnit)
        {
            return Mathf.Max(38f * pUnit, TextW(pText, pPx, FontStyle.Bold) + 16f * pUnit);
        }

        private void DrawCardTitle(float pX, float pY, float pW, string pText)
        {
            DrawText(new Rect(pX, pY, pW, 24f * _layout.Unit), pText, IPx(17f, 13f), DSUITheme.AccentGold,
                TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        private static string StageDescKey(UnitDimensionSpace pSpace)
        {
            return DimensionRealmRules.StageLocaleKey(pSpace.StageEnum) + "_desc";
        }

        #region 内容高度测量（与绘制共用同一套卡片高度公式）
        private float MeasureCardAHeight(float pWidth, UnitDimensionSpace pSpace)
        {
            return 94f * _layout.Unit + TextH(UILocalization.Get(StageDescKey(pSpace)),
                IPx(14f, 11f), pWidth - 28f * _layout.Unit);
        }

        private bool DetailSingleColumn(float pWidth)
        {
            return pWidth < 360f * _layout.Unit;
        }

        private float MeasureMetricsHeight(float pWidth)
        {
            float u = _layout.Unit;
            return DetailSingleColumn(pWidth) ? 16f * u + 6f * 52f * u + 10f * u : 22f * u + 3f * 56f * u + 10f * u;
        }

        private float ResidentRowH(float pWidth)
        {
            float u = _layout.Unit;
            return (pWidth - 20f * u) < 430f * u ? 58f * u : 48f * u;
        }

        private float MeasureResidentsHeight(float pWidth, UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            List<DimensionInhabitant> inh = DimensionRealmManager.GetInhabitants(pSpace);
            int rows = inh == null ? 0 : inh.Count;
            return 44f * u + Mathf.Max(1, rows) * ResidentRowH(pWidth) + 12f * u;
        }

        private float MeasureBannedHeight(UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            List<long> banned = pSpace.Banned;
            int rows = banned == null ? 0 : banned.Count;
            return 44f * u + Mathf.Max(1, rows) * 42f * u + 8f * u;
        }

        private float MeasureEligibleHeight(float pWidth, UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            if (!DimensionRealmRules.CanInvite(pSpace.StageEnum))
            {
                int px = IPx(12.5f, 10.5f);
                return 14f * u + TextH(UILocalization.Get("dim_space_invite_embryo_hint"), px, pWidth - 28f * u) + 16f * u;
            }
            List<Actor> eligible = DimensionRealmManager.GetEligibleResidents(pSpace.OwnerId);
            int current = DimensionRealmManager.GetResidents(pSpace).Count;
            int cap = DimensionRealmManager.GetResidentCap(pSpace);
            int rows = eligible == null ? 0 : eligible.Count;
            float h = 40f * u;
            if (current >= cap) h += 26f * u;
            h += Mathf.Max(1, rows) * ResidentRowH(pWidth) + 12f * u;
            return h;
        }

        private float MeasureDetailContent(float pWidth)
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null) return 0f;
            float u = _layout.Unit;
            float gap = 11f * u;
            float h = MeasureCardAHeight(pWidth, space) + gap + MeasureMetricsHeight(pWidth) + gap + StatusHeight(pWidth, space) + gap
                + MeasureResidentsHeight(pWidth, space) + gap + MeasureBannedHeight(space) + gap + MeasureEligibleHeight(pWidth, space);
            return h;
        }

        #endregion

        // 测量与绘制共用同一条纵向排版路径，避免不同语言、字号下卡片与滚动范围错位。
        private float WorldContent(float width, List<UnitDimensionSpace> spaces, bool paint)
        {
            float u = _layout.Unit, pad = 14f * u, textW = width - pad * 2f;
            int px = IPx(14f, 11f);
            int count = spaces.Count;
            float veil = DimensionRealmManager.GetVeilIntegrity();
            bool thin = DimensionRealmManager.IsVeilThin();
            string caption = thin ? UILocalization.Get("dim_world_veil_thin")
                : string.Format(UILocalization.Get("dim_world_veil_fmt"), veil);
            float captionH = TextH(caption, px, textW);
            float statsY = 86f * u + captionH;
            string residents = UILocalization.Get("dim_world_resident_total_fmt");
            int start = residents.IndexOf('{'), end = residents.IndexOf('}');
            string residentLabel = (start > 0 ? residents.Substring(0, start) : residents.Substring(end + 1)).Trim();
            string spaceLabel = UILocalization.Get("dim_world_space_count");
            string unstableLabel = UILocalization.Get("dim_world_node_unstable");
            float labelWidth = width / 3f - 10f * u;
            int labelPx = IPx(13f, 10f);
            float labelH = Mathf.Max(26f * u,
                Mathf.Max(TextH(spaceLabel, labelPx, labelWidth), Mathf.Max(TextH(unstableLabel, labelPx, labelWidth),
                    TextH(residentLabel, labelPx, labelWidth))));
            float summaryH = statsY + 58f * u + labelH;
            if (paint)
            {
                var summary = new Rect(0, 0, width, summaryH);
                DrawGlassCard(summary, 8f * u);
                Color color = thin ? DSUITheme.DangerRed : DSUITheme.EnergyColor;
                DrawCardTitle(pad, pad, textW - 88f * u, UILocalization.Get("dim_world_veil"));
                DrawText(new Rect(width - pad - 86f * u, 8f * u, 86f * u, 36f * u),
                    Mathf.RoundToInt(veil) + "%", IPx(24f, 17f), color, TextAnchor.MiddleRight, FontStyle.Bold);
                var track = new Rect(pad, 49f * u, textW, 6f * u);
                DSUIRoundArt.DrawRound(track, DSUITheme.InputBg, track.height / 2f);
                track.width *= Mathf.Clamp01(veil / 100f);
                DSUIRoundArt.DrawRound(track, color, track.height / 2f);
                DrawText(new Rect(pad, 66f * u, textW, captionH), caption, px,
                    thin ? color : DSUITheme.SecondaryText, TextAnchor.UpperLeft, FontStyle.Normal, true);
                CosmicCanvas.DrawHairlineWithDiamond(new Rect(pad, statsY, textW, 1f), CosmicCanvas.Hairline, 5f);
                int unstable = DimensionRealmManager.GetUnstableSpaceCount();
                DrawStatTile(width, statsY, labelH, 0, count, spaceLabel, DSUITheme.AccentGold);
                DrawStatTile(width, statsY, labelH, 1, unstable, unstableLabel,
                    unstable > 0 ? DSUITheme.DangerRed : DSUITheme.SuccessGreen);
                DrawStatTile(width, statsY, labelH, 2, DimensionRealmManager.GetInhabitantCount(), residentLabel, DSUITheme.TitleText);
            }
            float y = summaryH + 12f * u;
            if (count > 0)
            {
                float rowH = Mathf.Max(54f, 67f * u);
                float listH = 48f * u + count * rowH;
                if (paint) DrawWorldRows(width, y, listH, rowH, spaces);
                y += listH;
            }
            else
            {
                for (int i = 0; i < WorldStages.Length; i++)
                {
                    var stage = WorldStages[i];
                    string key = DimensionRealmRules.StageLocaleKey(stage);
                    string desc = UILocalization.Get(key + "_desc");
                    float h = TextH(desc, px, textW - 28f * u);
                    if (paint)
                    {
                        DrawDiamondExact(new Vector2(pad + 6f * u, y + 18f * u), 6f * u, StageColor(stage));
                        DrawCardTitle(pad + 28f * u, y + 6f * u, textW - 28f * u, UILocalization.Get(key));
                        DrawText(new Rect(pad + 28f * u, y + 36f * u, textW - 28f * u, h), desc, px,
                            DSUITheme.SecondaryText, TextAnchor.UpperLeft, FontStyle.Normal, true);
                    }
                    y += 52f * u + h;
                }
            }
            string owner = UILocalization.Get("dim_world_owner");
            string hint = UILocalization.Get("dim_world_hint");
            float titleH = TextH(owner, px, textW, FontStyle.Bold);
            float hintH = TextH(hint, px, textW);
            y += 12f * u;
            if (paint)
            {
                CosmicCanvas.DrawHLine(new Rect(pad, y, textW, 1f), CosmicCanvas.Hairline);
                DrawText(new Rect(pad, y + pad, textW, titleH), owner, px, CosmicCanvas.GoldDim,
                    TextAnchor.UpperLeft, FontStyle.Bold, true);
                DrawText(new Rect(pad, y + pad + titleH + 6f * u, textW, hintH), hint, px,
                    DSUITheme.SecondaryText, TextAnchor.UpperLeft, FontStyle.Normal, true);
            }
            return y + 2f * pad + titleH + 6f * u + hintH;
        }

        private static readonly DimensionSpaceStage[] WorldStages =
            { DimensionSpaceStage.Embryo, DimensionSpaceStage.Projection, DimensionSpaceStage.Solidified };

        private void DrawWorldRows(float pWidth, float y, float height, float rowHeight, List<UnitDimensionSpace> spaces)
        {
            float u = _layout.Unit;
            DrawGlassCard(new Rect(0f, y, pWidth, height), 8f * u);
            DrawCardTitle(14f * u, y + 10f * u, pWidth - 28f * u, UILocalization.Get("dim_world_space_count"));
            float ry = y + 42f * u;
            for (int i = 0; i < spaces.Count; i++)
            {
                UnitDimensionSpace space = spaces[i];
                Rect row = new Rect(8f * u, ry, pWidth - 16f * u, rowHeight - 6f * u);
                if (Event.current.type == EventType.Repaint && row.yMax >= _panelScroll.y
                    && row.y <= _panelScroll.y + _uiPanelContentRect.height)
                    DrawWorldRow(row, space, u);
                if (GUI.Button(row, GUIContent.none, GUIStyle.none))
                {
                    SelectSpace(space);
                    _page = RealmPage.Detail;
                    _panelScroll = Vector2.zero;
                    Event.current.Use();
                    return;
                }
                ry += rowHeight;
            }
        }

        private void DrawWorldRow(Rect row, UnitDimensionSpace space, float u)
        {
            bool selected = space.OwnerId == _selectedOwnerId;
            bool hover = row.Contains(_panelLocalMouse);
            Color rowFill = selected ? DSUITheme.CardBgActive : (hover ? DSUITheme.HoverBg : DSUITheme.InputBg);
            Color border = selected ? Alpha(DSUITheme.AccentGold, 0.62f) : Alpha(DSUITheme.BorderDark, 0.42f);
            DSUIRoundArt.DrawRound(row, border, 11f * u);
            DSUIRoundArt.DrawRound(new Rect(row.x + 1f, row.y + 1f, row.width - 2f, row.height - 2f), rowFill, 10f * u);
            if (selected)
                DSUIRoundArt.DrawRound(new Rect(row.x, row.y + 10f * u, 3f * u, row.height - 20f * u), DSUITheme.AccentGold, 1.5f * u);
            Vector2 ic = new Vector2(row.x + 28f * u, row.center.y);
            float ir = 19f * u;
            DrawUnifiedIcon(new Rect(ic.x - ir, ic.y - ir, ir * 2f, ir * 2f), space);
            string ownerName = DimensionRealmManager.GetOwnerDisplayName(space);
            string stageName = DimensionRealmManager.GetStageName(space);
            if (space.IsHeirlessRuin)
                stageName += " · " + string.Format(UILocalization.Get("dim_world_heirless_fmt"), space.HeirlessYears);
            float rightW = Mathf.Min(130f * u, row.width * 0.35f);
            float textW = row.width - 64f * u - rightW;
            DrawText(new Rect(row.x + 56f * u, row.center.y - 22f * u, textW, 22f * u),
                ownerName, IPx(15.5f, 12f), DSUITheme.TitleText, TextAnchor.MiddleLeft, FontStyle.Bold);
            DrawText(new Rect(row.x + 56f * u, row.center.y + 2f * u, textW, 20f * u),
                stageName, IPx(11.5f, 10f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft, FontStyle.Normal);
            Color stCol = SpaceStateColor(space);
            float dotR = Mathf.Max(2.6f, 3.2f * u);
            DrawDiscExact(new Vector2(row.xMax - 16f * u, row.center.y - 11f * u), dotR, stCol);
            DrawText(new Rect(row.xMax - rightW, row.center.y - 22f * u, rightW - 26f * u, 22f * u),
                SpaceStateLabel(space), IPx(11f, 9.5f),
                stCol, TextAnchor.MiddleRight, FontStyle.Normal);
            DrawText(new Rect(row.xMax - rightW, row.center.y + 2f * u, rightW - 16f * u, 20f * u),
                "Lv." + space.Level, IPx(12.5f, 10f), DSUITheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
        }

        private void DrawStatTile(float width, float y, float labelH, int index, int count, string label, Color color)
        {
            float u = _layout.Unit, cell = width / 3f, x = cell * index;
            if (index > 0) CosmicCanvas.DrawVLine(new Rect(x, y + 18f * u, 1f, 50f * u), CosmicCanvas.Hairline);
            DrawText(new Rect(x, y + 12f * u, cell, 34f * u), count.ToString(), IPx(24f, 18f),
                color, TextAnchor.MiddleCenter, FontStyle.Bold);
            DrawText(new Rect(x + 5f * u, y + 44f * u, cell - 10f * u, labelH), label,
                IPx(13f, 10f), DSUITheme.SecondaryText, TextAnchor.MiddleCenter, FontStyle.Normal, true);
        }
    }
}
