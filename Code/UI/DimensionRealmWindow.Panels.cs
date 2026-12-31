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
            DrawGlassCard(ToRect(pL.Panel), 18f * pL.Unit, false);
        }

        private void DrawPanelContent(DimensionRealmLayout pL)
        {
            Rect view = _uiPanelContentRect;
            if (view.width <= 1f || view.height <= 1f) return;

            float contentH = MeasurePanelContent(view.width, view.height);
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

            float oy = -_panelScroll.y;
            GUI.BeginClip(view);
            switch (_page)
            {
                case RealmPage.World: DrawWorldContent(view.width, view.height, oy); break;
                case RealmPage.Detail: DrawDetailContent(view.width, view.height, oy); break;
                default: DrawActionsContent(view.width, view.height, oy); break;
            }
            GUI.EndClip();
        }

        private static Rect Shift(Rect pR, float pOy)
        {
            return new Rect(pR.x, pR.y + pOy, pR.width, pR.height);
        }

        private bool DrawSmallButton(Rect pContentRect, float pOy, string pText, Color pFg, Color pBg, Color pBorder, int pPx)
        {
            bool hover = pContentRect.Contains(_panelLocalMouse);
            Rect r = Shift(pContentRect, pOy);
            float rad = Mathf.Min(7f * _layout.Unit, r.height * 0.45f);
            DSUIRoundArt.DrawRound(r, Alpha(pBorder, hover ? 0.85f : 0.58f), rad, 12);
            Rect inner = new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f);
            DSUIRoundArt.DrawRound(inner, hover ? DSUITheme.HoverBg : pBg, Mathf.Max(1f, rad - 1f), 12);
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

        private void DrawChipAt(float pX, float pY, string pText, int pPx, Color pFg, Color pBg, Color pBorder, Color? pDot)
        {
            float w = ChipWidth(pText, pPx, pDot.HasValue);
            float h = pPx + 10f * _layout.Unit;
            DrawChip(new Rect(pX, pY, w, h), pText, pPx, pFg, pBg, pBorder, pDot);
        }

        private void DrawChipRight(float pRight, float pY, string pText, int pPx, Color pFg, Color pBg, Color pBorder, Color? pDot)
        {
            float w = ChipWidth(pText, pPx, pDot.HasValue);
            float h = pPx + 10f * _layout.Unit;
            DrawChip(new Rect(pRight - w, pY, w, h), pText, pPx, pFg, pBg, pBorder, pDot);
        }

        private static string StageDescKey(UnitDimensionSpace pSpace)
        {
            return DimensionRealmRules.StageLocaleKey(pSpace.StageEnum) + "_desc";
        }

        #region 内容高度测量（与绘制共用同一套卡片高度公式）
        private float MeasurePanelContent(float pWidth, float pViewH)
        {
            if (_page == RealmPage.World) return MeasureWorldContent(pWidth, pViewH);
            if (_page == RealmPage.Detail) return MeasureDetailContent(pWidth, pViewH);
            return MeasureActionsContent(pWidth, pViewH);
        }

        private float WorldHintHeight(float pWidth)
        {
            float u = _layout.Unit;
            int px = IPx(11.5f, 10f);
            float tw = Mathf.Max(80f, pWidth - 32f * u);
            float h1 = Mathf.Max(17f * u, TextH(UILocalization.Get("dim_world_owner"), px, tw));
            float h2 = Mathf.Max(17f * u, TextH(UILocalization.Get("dim_world_hint"), px, tw));
            return 14f * u + h1 + 6f * u + h2 + 12f * u;
        }

        private float WorldNaturalHeight(float pWidth, out bool pHasList)
        {
            float u = _layout.Unit;
            float gap = 12f * u;
            List<UnitDimensionSpace> spaces = DimensionRealmManager.GetAllSpaces();
            int count = spaces == null ? 0 : spaces.Count;
            pHasList = count > 0;
            float listH = pHasList ? 44f * u + count * 60f * u + 8f * u : 24f * u + 3f * 56f * u + 6f * u;
            return 120f * u + gap + 104f * u + gap + listH;
        }

        private float MeasureWorldContent(float pWidth, float pViewH)
        {
            float u = _layout.Unit;
            bool hasList;
            float natural = WorldNaturalHeight(pWidth, out hasList);
            float hintH = WorldHintHeight(pWidth);
            float total = natural + 14f * u + hintH;
            return total <= pViewH ? pViewH : total;
        }

        private float MeasureCardAHeight(float pWidth, UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            int px = IPx(12.5f, 10.5f);
            float descH = TextH(UILocalization.Get(StageDescKey(pSpace)), px, Mathf.Max(80f, pWidth - 32f * u));
            descH = Mathf.Min(descH, 3f * 19f * u);
            return Mathf.Max(196f * u, 140f * u + descH + 14f * u);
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

        private float MeasureDetailContent(float pWidth, float pViewH)
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null) return pViewH;
            float u = _layout.Unit;
            float gap = 11f * u;
            float h = MeasureCardAHeight(pWidth, space) + gap + MeasureMetricsHeight(pWidth) + gap + 46f * u + gap
                + MeasureResidentsHeight(pWidth, space) + gap + MeasureBannedHeight(space) + gap + MeasureEligibleHeight(pWidth, space);
            return Mathf.Max(pViewH, h);
        }

        private float MeasureActionCardHeight(float pWidth, string pDesc, bool pEnabled, string pDisabledNote)
        {
            float u = _layout.Unit;
            float descW = Mathf.Max(60f, pWidth - 78f * u - 96f * u);
            int px = IPx(12.3f, 10.5f);
            float descH = TextH(pDesc, px, descW);
            float noteH = pEnabled ? 0f : TextH(pDisabledNote ?? "", IPx(10.5f, 9.5f), pWidth - 62f * u - 16f * u);
            float top = pEnabled ? 46f * u : 41f * u + noteH + 5f * u;
            return Mathf.Max(148f * u, top + descH + 48f * u);
        }

        private float ActionsNaturalHeight(float pWidth, out float[] pHeights)
        {
            float u = _layout.Unit;
            UnitDimensionSpace space = CurrentSpace();
            if (space == null) { pHeights = new float[0]; return 0f; }
            List<ActionCardSpec> cards = BuildActionCards(space);
            pHeights = new float[cards.Count];
            float natural = 0f;
            for (int i = 0; i < cards.Count; i++)
            {
                pHeights[i] = MeasureActionCardHeight(pWidth, cards[i].Desc, cards[i].Enabled, cards[i].Note);
                natural += pHeights[i] + (i > 0 ? 11f * u : 0f);
            }
            return natural;
        }

        private float MeasureActionsContent(float pWidth, float pViewH)
        {
            float[] hs;
            float natural = ActionsNaturalHeight(pWidth, out hs);
            if (natural <= 0f) return pViewH;
            float u = _layout.Unit;
            float total = natural + 11f * u + 50f * u;
            return total <= pViewH ? pViewH : total;
        }
        #endregion

        #region 世界主维度空间概览
        private void DrawWorldContent(float pWidth, float pViewH, float pOy)
        {
            float u = _layout.Unit;
            float gap = 12f * u;
            float y = 0f;
            float veil = DimensionRealmManager.GetVeilIntegrity();
            bool thin = DimensionRealmManager.IsVeilThin();
            List<UnitDimensionSpace> spaces = DimensionRealmManager.GetAllSpaces();
            int spaceCount = spaces == null ? 0 : spaces.Count;

            // ── 卡片 A：天幕稳定度
            Rect ca = new Rect(0f, y, pWidth, 120f * u);
            DrawGlassCard(Shift(ca, pOy), 14f * u, true);
            DrawCardTitle(10f * u, y + 10f * u, ca.width - 20f * u, UILocalization.Get("dim_world_veil"));
            DrawText(new Rect(10f * u, y + 36f * u, 200f * u, 46f * u), Mathf.RoundToInt(veil) + "%",
                IPx(34f, 24f), DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold, false, true);
            if (!thin)
            {
                DrawChipRight(ca.width - 6f * u, y + 34f * u, UILocalization.Get("dim_world_veil_steady"), IPx(12f, 10.5f),
                    DSUITheme.SuccessGreen, DSUITheme.InputBg, Alpha(DSUITheme.SuccessGreen, 0.50f), DSUITheme.SuccessGreen);
            }
            // 进度条
            float barX = 10f * u, barY = y + 76f * u, barW = ca.width - 20f * u, barH = 5f * u;
            DSUIRoundArt.DrawRound(Shift(new Rect(barX, barY, barW, barH), pOy), DSUITheme.InputBg, barH * 0.5f, 8);
            float fill = Mathf.Clamp01(veil / 100f);
            DSUIRoundArt.DrawRound(Shift(new Rect(barX, barY, barW * fill, barH), pOy), thin ? DSUITheme.DangerRed : DSUITheme.AccentGold, barH * 0.5f, 8);
            string veilCaption = thin ? UILocalization.Get("dim_world_veil_thin")
                : string.Format(UILocalization.Get("dim_world_veil_fmt"), veil);
            DrawParagraph(10f * u, y + 86f * u + pOy, ca.width - 20f * u, veilCaption, IPx(12.3f, 10.5f),
                thin ? DSUITheme.DangerRed : DSUITheme.SecondaryText, 17f * u, 2);
            y += ca.height + gap;

            // ── 卡片 B：三枚统计格
            Rect cb = new Rect(0f, y, pWidth, 104f * u);
            DrawGlassCard(Shift(cb, pOy), 14f * u, false);
            float tileW = cb.width / 3f;
            string countFmt = UILocalization.Get("dim_world_space_count_fmt");
            string residentFmt = UILocalization.Get("dim_world_resident_total_fmt");
            string residentLabel = PrefixBeforeFormat(residentFmt);
            string residentUnit = SuffixAfterFormat(residentFmt);
            DrawStatTile(cb, pOy, 0, tileW, string.Format(countFmt, spaceCount), UILocalization.Get("dim_world_space_count"), DSUITheme.AccentGold);
            DrawStatTile(cb, pOy, 1, tileW, string.Format(countFmt, DimensionRealmManager.GetUnstableSpaceCount()),
                UILocalization.Get("dim_world_node_unstable"), DimensionRealmManager.GetUnstableSpaceCount() > 0 ? DSUITheme.DangerRed : DSUITheme.SuccessGreen);
            DrawStatTile(cb, pOy, 2, tileW, DimensionRealmManager.GetInhabitantCount() + residentUnit, residentLabel, DSUITheme.AccentGold);
            y += cb.height + gap;

            // ── 卡片 C：节点列表 / 空间形态图例
            if (spaceCount > 0)
            {
                float listH = 44f * u + spaceCount * 60f * u + 8f * u;
                Rect cc = new Rect(0f, y, pWidth, listH);
                DrawGlassCard(Shift(cc, pOy), 14f * u, false);
                DrawCardTitle(10f * u, y + 8f * u, cc.width - 20f * u, UILocalization.Get("dim_world_space_count"));
                float ry = y + 40f * u;
                for (int i = 0; i < spaces.Count; i++)
                {
                    UnitDimensionSpace space = spaces[i];
                    Rect rowContent = new Rect(8f * u, ry, pWidth - 16f * u, 54f * u);
                    Rect row = Shift(rowContent, pOy);
                    bool selected = space.OwnerId == _selectedOwnerId;
                    bool hover = rowContent.Contains(_panelLocalMouse);
                    Color rowFill = selected ? DSUITheme.CardBgActive : (hover ? DSUITheme.HoverBg : DSUITheme.InputBg);
                    Color border = selected ? Alpha(DSUITheme.AccentGold, 0.62f) : Alpha(DSUITheme.BorderDark, 0.42f);
                    DSUIRoundArt.DrawRound(row, border, 11f * u, 12);
                    DSUIRoundArt.DrawRound(new Rect(row.x + 1f, row.y + 1f, row.width - 2f, row.height - 2f), rowFill, 10f * u, 12);
                    if (selected)
                        DSUIRoundArt.DrawRound(new Rect(row.x, row.y + 10f * u, 3f * u, row.height - 20f * u), DSUITheme.AccentGold, 1.5f * u, 8);
                    Vector2 ic = new Vector2(rowContent.x + 28f * u, rowContent.center.y);
                    float ir = 19f * u;
                    DrawUnifiedIcon(new Rect(ic.x - ir, ic.y - ir, ir * 2f, ir * 2f), space, 1.5f);
                    string ownerName = DimensionRealmManager.GetOwnerDisplayName(space);
                    string stageName = DimensionRealmManager.GetStageName(space);
                    if (space.IsHeirlessRuin)
                        stageName += " · " + string.Format(UILocalization.Get("dim_world_heirless_fmt"), space.HeirlessYears);
                    DrawText(new Rect(rowContent.x + 56f * u, rowContent.y + 7f * u, rowContent.width - 150f * u, 20f * u),
                        ownerName, IPx(15.5f, 12f), DSUITheme.TitleText, TextAnchor.MiddleLeft, FontStyle.Bold);
                    DrawText(new Rect(rowContent.x + 56f * u, rowContent.y + 27f * u, rowContent.width - 150f * u, 18f * u),
                        stageName, IPx(11.5f, 10f), DSUITheme.SecondaryText, TextAnchor.MiddleLeft, FontStyle.Normal);
                    Color stCol = space.Stable ? DSUITheme.SuccessGreen : DSUITheme.DangerRed;
                    float dotR = Mathf.Max(2.6f, 3.2f * u);
                    DrawDiscExact(new Vector2(row.xMax - 16f * u, row.y + 18f * u), dotR, stCol);
                    DrawText(new Rect(rowContent.xMax - 120f * u, rowContent.y + 8f * u, 96f * u, 18f * u),
                        UILocalization.Get(space.Stable ? "dim_world_node_stable" : "dim_world_node_unstable"), IPx(11f, 9.5f),
                        stCol, TextAnchor.MiddleRight, FontStyle.Normal);
                    DrawText(new Rect(rowContent.xMax - 80f * u, rowContent.y + 28f * u, 64f * u, 18f * u),
                        "Lv." + space.Level, IPx(12.5f, 10f), DSUITheme.AccentGold, TextAnchor.MiddleRight, FontStyle.Bold);
                    if (GUI.Button(row, GUIContent.none, GUIStyle.none))
                    {
                        SelectSpace(space);
                        _page = RealmPage.Detail;
                        _panelScroll = Vector2.zero;
                        Event.current.Use();
                        return;
                    }
                    ry += 60f * u;
                }
                y += cc.height;
            }
            else
            {
                float legendH = 24f * u + 3f * 56f * u + 6f * u;
                Rect cc = new Rect(0f, y, pWidth, legendH);
                DrawGlassCard(Shift(cc, pOy), 14f * u, false);
                float ly = y + 12f * u;
                DimensionSpaceStage[] stages = { DimensionSpaceStage.Embryo, DimensionSpaceStage.Projection, DimensionSpaceStage.Solidified };
                for (int i = 0; i < stages.Length; i++)
                {
                    Color col = StageColor(stages[i]);
                    string key = DimensionRealmRules.StageLocaleKey(stages[i]);
                    Vector2 ic = new Vector2(28f * u, ly + 24f * u);
                    DrawDiscExact(ic, 11f * u, DSUITheme.InputBg);
                    DrawRingExact(ic, 11f * u, Alpha(col, 0.86f));
                    DrawDiscExact(ic, 4.5f * u, col);
                    DrawText(new Rect(50f * u, ly + 6f * u, pWidth - 62f * u, 20f * u), UILocalization.Get(key),
                        IPx(14f, 11.5f), DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);
                    DrawParagraph(50f * u, ly + 25f * u + pOy, pWidth - 62f * u, UILocalization.Get(key + "_desc"),
                        IPx(11.3f, 10f), DSUITheme.SecondaryText, 17f * u, 1);
                    ly += 56f * u;
                }
                y += cc.height;
            }

            // ── 提示卡：自然流式 / 视口够高时钉在底部
            bool hasList;
            float natural = WorldNaturalHeight(pWidth, out hasList);
            float hintH = WorldHintHeight(pWidth);
            float total = natural + 14f * u + hintH;
            float hintY = total <= pViewH ? pViewH - hintH : natural + 14f * u;
            Rect hc = new Rect(0f, hintY, pWidth, hintH);
            Rect hcR = Shift(hc, pOy);
            DSUIRoundArt.DrawRound(hcR, Alpha(DSUITheme.BorderLight, 0.55f), 12f * u, 12);
            DSUIRoundArt.DrawRound(new Rect(hcR.x + 1f, hcR.y + 1f, hcR.width - 2f, hcR.height - 2f), DSUITheme.InputBg, 11f * u, 12);
            int spx = IPx(11.5f, 10f);
            DrawText(new Rect(12f * u, hintY + 10f * u, pWidth - 24f * u, 17f * u), UILocalization.Get("dim_world_owner"),
                spx, DSUITheme.BorderLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            DrawParagraph(12f * u, hintY + 10f * u + 17f * u + 6f * u + pOy, pWidth - 24f * u,
                UILocalization.Get("dim_world_hint"), spx, DSUITheme.SecondaryText, 17f * u, 2);
        }

        private static string PrefixBeforeFormat(string pFmt)
        {
            int i = pFmt.IndexOf('{');
            return i > 0 ? pFmt.Substring(0, i).Trim() : pFmt;
        }

        private static string SuffixAfterFormat(string pFmt)
        {
            int i = pFmt.IndexOf('}');
            return i >= 0 && i + 1 < pFmt.Length ? pFmt.Substring(i + 1).Trim() : "";
        }

        private void DrawStatTile(Rect pCard, float pOy, int pIndex, float pTileW, string pValue, string pLabel, Color pColor)
        {
            float u = _layout.Unit;
            float tx = pIndex * pTileW;
            if (pIndex > 0)
                DrawTint(new Rect(pCard.x + tx - 1f, pCard.y + 20f * u + pOy, 1f, pCard.height - 40f * u), Texture2D.whiteTexture, Alpha(DSUITheme.BorderDark, 0.42f));
            DrawText(Shift(new Rect(pCard.x + tx, pCard.y + 16f * u, pTileW, 38f * u), pOy), pValue, IPx(25f, 18f),
                pColor, TextAnchor.MiddleCenter, FontStyle.Bold, false, true);
            DrawText(Shift(new Rect(pCard.x + tx + 4f * u, pCard.y + 58f * u, pTileW - 8f * u, 22f * u), pOy), pLabel,
                IPx(11.5f, 10f), DSUITheme.SecondaryText, TextAnchor.MiddleCenter);
        }

        #endregion
    }
}
