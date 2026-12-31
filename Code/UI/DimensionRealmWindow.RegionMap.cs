using System;
using System.Collections.Generic;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        #region 真实地图区域总览（唯一 MapBox 上的主世界矩形 + 各空间矩形）
        private static Color RegionFillColor(UnitDimensionSpace pSpace)
        {
            switch (DimensionIconDb.ResolveVisualState(pSpace))
            {
                case DimensionSpaceVisualState.HeirlessRuin: return new Color(0.42f, 0.44f, 0.48f, 0.85f);
                case DimensionSpaceVisualState.Threat: return new Color(0.60f, 0.22f, 0.22f, 0.85f);
                case DimensionSpaceVisualState.Unstable: return new Color(0.58f, 0.39f, 0.16f, 0.85f);
                default: return new Color(0.22f, 0.44f, 0.32f, 0.85f);
            }
        }

        private void DrawRegionMarker(Rect pOverview, int pCanvasW, int pCanvasH, int pX, int pY, Color pColor, float pSize, bool pRing)
        {
            float sx = pOverview.width / Mathf.Max(1, pCanvasW);
            float sy = pOverview.height / Mathf.Max(1, pCanvasH);
            Vector2 c = new Vector2(pOverview.x + pX * sx, pOverview.y + pY * sy);
            if (pRing) DrawRingExact(c, pSize * 1.25f, pColor, 1.5f);
            else DrawTint(new Rect(c.x - pSize * 0.5f, c.y - pSize * 0.5f, pSize, pSize), Texture2D.whiteTexture, pColor);
        }

        private void DrawLiveMiniMap(Rect pArea, UnitDimensionSpace pSpace, bool pCompact)
        {
            if (pSpace == null || pArea.width <= 8f || pArea.height <= 8f) return;
            float u = _layout.Unit;
            DrawGlassCard(pArea, 12f * u, true);
            float pad = 8f * u;
            int titlePx = IPx(pCompact ? 11.5f : 14f, 9.5f);
            string title = string.Format(UILocalization.Get("dim_minimap_title_fmt"),
                DimensionRealmManager.GetStageName(pSpace), MapBox.width, MapBox.height);
            DrawText(new Rect(pArea.x + pad, pArea.y + pad * 0.6f, pArea.width - pad * 2f, 20f * u),
                title, titlePx, DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold);

            float headerH = 24f * u;
            float footerH = pCompact ? 34f * u : 44f * u;
            Rect mapBox = new Rect(pArea.x + pad, pArea.y + pad + headerH, pArea.width - pad * 2f, pArea.height - pad * 2f - headerH - footerH);
            if (mapBox.width <= 4f || mapBox.height <= 4f) return;
            float aspect = (float)Mathf.Max(1, MapBox.width) / Mathf.Max(1, MapBox.height);
            float bw = mapBox.width, bh = bw / aspect;
            if (bh > mapBox.height) { bh = mapBox.height; bw = bh * aspect; }
            Rect overview = new Rect(mapBox.x + (mapBox.width - bw) * 0.5f, mapBox.y + (mapBox.height - bh) * 0.5f, bw, bh);
            int canvasW = Mathf.Max(1, MapBox.width), canvasH = Mathf.Max(1, MapBox.height);

            if (Event.current.type == EventType.Repaint)
            {
                DSUIRoundArt.DrawRound(new Rect(overview.x - 1.5f, overview.y - 1.5f, overview.width + 3f, overview.height + 3f),
                    Alpha(DSUITheme.BorderLight, 0.75f), 4f, 8);
                // 虚空底
                DrawTint(overview, Texture2D.whiteTexture, DSUITheme.WindowBg);

                // 主世界矩形：青绿实心（真实可玩区域）
                DimensionMapRect main = DimensionRealmManager.GetMainWorldRegion();
                if (main != null && main.IsValid)
                {
                    Rect mr = new Rect(overview.x + main.X * overview.width / canvasW,
                        overview.y + main.Y * overview.height / canvasH,
                        main.Width * overview.width / canvasW,
                        main.Height * overview.height / canvasH);
                    DrawTint(mr, Texture2D.whiteTexture, new Color(0.18f, 0.40f, 0.50f, 0.9f));
                }

                // 各空间矩形：状态配色（阶段/稳定/裂隙/遗迹）
                List<UnitDimensionSpace> all = DimensionRealmManager.GetAllSpaces();
                if (all != null)
                {
                    for (int i = 0; i < all.Count; i++)
                    {
                        UnitDimensionSpace s = all[i];
                        DimensionSpaceRegion r = s.Region;
                        if (r == null || !r.IsValid) continue;
                        Rect rr = new Rect(overview.x + r.X * overview.width / canvasW,
                            overview.y + r.Y * overview.height / canvasH,
                            r.Width * overview.width / canvasW,
                            r.Height * overview.height / canvasH);
                        Color fc = RegionFillColor(s);
                        if (s.OwnerId == pSpace.OwnerId) fc.a = 1f;
                        DrawTint(rr, Texture2D.whiteTexture, fc);
                        if (s.OwnerId == pSpace.OwnerId)
                        {
                            DrawRegionMarker(overview, canvasW, canvasH, r.GateX, r.GateY, DSUITheme.AccentCyan, 4f * u, false);
                            DrawRegionMarker(overview, canvasW, canvasH, r.AnchorX, r.AnchorY, DSUITheme.AccentGold, 5f * u, true);
                        }
                    }
                }
                // 维度之门 / 空间锚点 / 直实单位位置点：只对当前选中空间
                DimensionSpaceRegion cur = pSpace.Region;
                if (cur != null && cur.IsValid)
                {
                    List<Actor> dwellers = DimensionRealmManager.GetDwellers(pSpace);
                    for (int i = 0; i < dwellers.Count; i++)
                    {
                        Actor a = dwellers[i];
                        if (a == null || !a.isAlive() || a.current_tile == null || a.current_tile.pos == null) continue;
                        int tx = a.current_tile.pos.x, ty = a.current_tile.pos.y;
                        if (!cur.Contains(tx, ty)) continue;
                        DrawRegionMarker(overview, canvasW, canvasH, tx, ty, DSUITheme.TitleText, 2.4f * u, false);
                    }
                }
            }

            float fy = overview.yMax + 6f * u;
            int fpx = IPx(pCompact ? 9.5f : 11f, 9f);
            DimensionSpaceRegion region = pSpace.Region;
            int dwellersCount = DimensionRealmManager.GetDwellers(pSpace).Count;
            string line1 = string.Format(UILocalization.Get("dim_minimap_units_fmt"), dwellersCount, pSpace.Energy);
            DrawText(new Rect(pArea.x + pad, fy, pArea.width - pad * 2f, 16f * u), line1, fpx, DSUITheme.BodyText, TextAnchor.MiddleLeft);
            if (!pCompact)
            {
                string line2 = region == null || !region.IsValid
                    ? UILocalization.Get("dim_minimap_unavailable")
                    : string.Format(UILocalization.Get("dim_minimap_terrain_legend"),
                        pSpace.Stable ? UILocalization.Get("dim_space_stable") : UILocalization.Get("dim_world_node_unstable"))
                        + " · (" + region.X + "," + region.Y + ") " + region.Width + "×" + region.Height;
                DrawText(new Rect(pArea.x + pad, fy + 16f * u, pArea.width - pad * 2f, 16f * u), line2, fpx, DSUITheme.SecondaryText, TextAnchor.MiddleLeft);
            }
        }

        /// <summary>放在舞台侧边的真实地图区域总览：优先当前选中空间，否则展示首个已开空间。</summary>
        private void DrawSideLiveMiniMap(Rect pStage)
        {
            if (pStage.width <= 10f || pStage.height <= 10f) return;
            float u = _layout.Unit;
            UnitDimensionSpace space = CurrentSpace();
            if (space == null)
            {
                List<UnitDimensionSpace> all = DimensionRealmManager.GetAllSpaces();
                if (all != null && all.Count > 0) space = all[0];
            }
            if (space == null) return;
            bool compact = _page == RealmPage.World;
            float w = compact ? Mathf.Clamp(pStage.width * 0.25f, 150f * u, 220f * u) : Mathf.Clamp(pStage.width * 0.30f, 180f * u, 260f * u);
            float h = Mathf.Min(pStage.height - 12f * u, w + (compact ? 58f * u : 78f * u));
            Rect card = new Rect(pStage.x + 8f * u, pStage.y + 8f * u, w, h);
            DrawLiveMiniMap(card, space, compact);
        }
        #endregion
    }
}
