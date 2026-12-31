using System;
using System.Collections.Generic;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        #region 真实地图区域总览（唯一 MapBox 上的主世界矩形 + 各空间矩形）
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
            if (Event.current.type != EventType.Repaint || pSpace == null || pArea.width <= 8f || pArea.height <= 8f) return;
            float u = _layout.Unit;
            DrawGlassCard(pArea, 12f * u, true);
            float pad = 8f * u;
            int titlePx = IPx(pCompact ? 11.5f : 14f, 9.5f);
            string title = string.Format(UILocalization.Get("dim_minimap_title_fmt"),
                DimensionRealmManager.GetStageName(pSpace), MapBox.width, MapBox.height);
            float textWidth = pArea.width - 2f * pad;
            float headerH = TextH(title, titlePx, textWidth, FontStyle.Bold) + 4f * u;
            DrawText(new Rect(pArea.x + pad, pArea.y + pad * 0.6f, textWidth, headerH),
                title, titlePx, DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold, true);

            DimensionSpaceRegion region = pSpace.Region;
            bool placed = region != null && region.IsValid;
            // GetDwellers 返回独立列表。计数和标点均只取当前区域内的存活单位。
            List<Actor> dwellers = placed ? DimensionRealmManager.GetDwellers(pSpace) : new List<Actor>();
            dwellers.RemoveAll(a => a == null || !a.isAlive() || a.current_tile == null || a.current_tile.pos == null
                || !region.Contains(a.current_tile.pos.x, a.current_tile.pos.y));
            int fpx = IPx(pCompact ? 9.5f : 11f, 9f);
            string units = string.Format(UILocalization.Get("dim_minimap_units_fmt"), dwellers.Count, pSpace.Energy);
            string legend = pCompact ? "" : !placed ? UILocalization.Get("dim_minimap_unavailable")
                : string.Format(UILocalization.Get("dim_minimap_terrain_legend"), SpaceStateLabel(pSpace))
                    + "\n(" + region.X + "," + region.Y + ") " + region.Width + "×" + region.Height;
            float unitsH = TextH(units, fpx, textWidth);
            float legendH = pCompact ? 0f : TextH(legend, fpx, textWidth) + 3f * u;
            float footerH = 6f * u + unitsH + legendH;
            Rect mapBox = new Rect(pArea.x + pad, pArea.y + pad + headerH, pArea.width - pad * 2f, pArea.height - pad * 2f - headerH - footerH);
            if (mapBox.width <= 4f || mapBox.height <= 4f) return;
            float aspect = (float)Mathf.Max(1, MapBox.width) / Mathf.Max(1, MapBox.height);
            float bw = mapBox.width, bh = bw / aspect;
            if (bh > mapBox.height) { bh = mapBox.height; bw = bh * aspect; }
            Rect overview = new Rect(mapBox.x + (mapBox.width - bw) * 0.5f, mapBox.y + (mapBox.height - bh) * 0.5f, bw, bh);
            int canvasW = Mathf.Max(1, MapBox.width), canvasH = Mathf.Max(1, MapBox.height);

            DSUIRoundArt.DrawRound(new Rect(overview.x - 1.5f, overview.y - 1.5f, overview.width + 3f, overview.height + 3f),
                Alpha(DSUITheme.BorderLight, 0.75f), 4f, 8);
            // 虚空底
            DrawTint(overview, Texture2D.whiteTexture, DSUITheme.WindowBg);

            // 主世界矩形：主题蓝色（真实可玩区域）
            DimensionMapRect main = DimensionRealmManager.GetMainWorldRegion();
            if (main != null && main.IsValid)
            {
                Rect mr = new Rect(overview.x + main.X * overview.width / canvasW,
                    overview.y + main.Y * overview.height / canvasH,
                    main.Width * overview.width / canvasW,
                    main.Height * overview.height / canvasH);
                DrawTint(mr, Texture2D.whiteTexture, Alpha(DSUITheme.AccentBlue, 0.9f));
            }

            // 各空间矩形：状态配色（稳定、不稳、威胁、遗迹）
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
                    Color fc = Alpha(SpaceStateColor(s), s.OwnerId == pSpace.OwnerId ? 1f : 0.65f);
                    DrawTint(rr, Texture2D.whiteTexture, fc);
                    if (s.OwnerId == pSpace.OwnerId)
                    {
                        DrawRegionMarker(overview, canvasW, canvasH, r.GateX, r.GateY, DSUITheme.AccentCyan, 4f * u, false);
                        DrawRegionMarker(overview, canvasW, canvasH, r.AnchorX, r.AnchorY, DSUITheme.AccentGold, 5f * u, true);
                    }
                }
            }
            foreach (Actor actor in dwellers)
            {
                var pos = actor.current_tile.pos;
                DrawRegionMarker(overview, canvasW, canvasH, pos.x, pos.y, DSUITheme.TitleText, 2.4f * u, false);
            }

            float fy = mapBox.yMax + 6f * u;
            DrawText(new Rect(pArea.x + pad, fy, textWidth, unitsH), units, fpx,
                DSUITheme.BodyText, TextAnchor.UpperLeft, FontStyle.Normal, true);
            if (!pCompact)
                DrawText(new Rect(pArea.x + pad, fy + unitsH + 3f * u, textWidth, legendH), legend, fpx,
                    DSUITheme.SecondaryText, TextAnchor.UpperLeft, FontStyle.Normal, true);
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
