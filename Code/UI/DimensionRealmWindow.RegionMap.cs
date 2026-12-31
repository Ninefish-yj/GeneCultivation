using System.Collections.Generic;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        // WorldBox 的格子从左下角计数，IMGUI 从左上角绘制。标记放在格子中心。
        private static Vector2 LocalMapPoint(Rect area, DimensionSpaceRegion region, int x, int y)
        {
            return new Vector2(area.x + (x + 0.5f) * area.width / region.Width,
                area.yMax - (y + 0.5f) * area.height / region.Height);
        }

        private void DrawLiveMiniMap(Rect pArea, UnitDimensionSpace pSpace, bool pCompact)
        {
            if (Event.current.type != EventType.Repaint || pSpace == null || pArea.width <= 8f || pArea.height <= 8f) return;
            float u = _layout.Unit;
            DrawGlassCard(pArea, 12f * u, true);
            float pad = 8f * u;
            int titlePx = IPx(pCompact ? 11.5f : 14f, 9.5f);
            DimensionSpaceRegion region = pSpace.Region;
            if (region == null || !region.Carved || !region.IsValid)
            {
                DrawText(new Rect(pArea.x + pad, pArea.y + pad, pArea.width - 2f * pad, pArea.height - 2f * pad),
                    UILocalization.Get("dim_minimap_unavailable"), titlePx, DSUITheme.SecondaryText,
                    TextAnchor.MiddleCenter, FontStyle.Normal, true);
                return;
            }

            string title = string.Format(UILocalization.Get("dim_minimap_title_fmt"),
                DimensionRealmManager.GetStageName(pSpace), region.Width, region.Height);
            float textWidth = pArea.width - 2f * pad;
            float headerH = TextH(title, titlePx, textWidth, FontStyle.Bold) + 4f * u;
            DrawText(new Rect(pArea.x + pad, pArea.y + pad * 0.6f, textWidth, headerH),
                title, titlePx, DSUITheme.AccentGold, TextAnchor.MiddleLeft, FontStyle.Bold, true);

            Actor traveler = DimensionRealmManager.IsVisiting && DimensionRealmManager.VisitingSpace == pSpace
                ? DimensionRealmManager.Traveler : null;
            WorldTile tile = traveler != null && traveler.isAlive() ? traveler.current_tile : null;
            int fpx = IPx(pCompact ? 9.5f : 11f, 9f);
            string units = string.Format(UILocalization.Get("dim_minimap_units_fmt"), tile != null ? 1 : 0, pSpace.Energy);
            string legend = pCompact ? "" : string.Format(UILocalization.Get("dim_minimap_terrain_legend"), SpaceStateLabel(pSpace));
            float unitsH = TextH(units, fpx, textWidth);
            float legendH = pCompact ? 0f : TextH(legend, fpx, textWidth) + 3f * u;
            float footerH = 6f * u + unitsH + legendH;
            Rect mapBox = new Rect(pArea.x + pad, pArea.y + pad + headerH, textWidth, pArea.height - 2f * pad - headerH - footerH);
            if (mapBox.height <= 4f) return;
            float fit = Mathf.Min(mapBox.width / region.Width, mapBox.height / region.Height);
            float bw = fit * region.Width, bh = fit * region.Height;
            Rect overview = new Rect(mapBox.center.x - bw * 0.5f, mapBox.center.y - bh * 0.5f, bw, bh);

            // 只绘制所选世界的地标。格线按本地坐标等分，不依赖当前活动地图的尺寸。
            DSUIRoundArt.DrawFrame(overview, DSUITheme.WindowBg, SpaceStateColor(pSpace), 4f);
            Color line = Alpha(DSUITheme.AccentBlue, 0.25f);
            for (int i = 1; i < 4; ++i)
            {
                DrawTint(new Rect(overview.x + bw * i / 4f, overview.y, 1f, bh), Texture2D.whiteTexture, line);
                DrawTint(new Rect(overview.x, overview.y + bh * i / 4f, bw, 1f), Texture2D.whiteTexture, line);
            }
            Vector2 gate = LocalMapPoint(overview, region, region.GateX, region.GateY);
            Vector2 anchor = LocalMapPoint(overview, region, region.AnchorX, region.AnchorY);
            DrawLine(gate, anchor, Mathf.Max(1f, u), Alpha(DSUITheme.AccentGold, 0.68f));
            DrawDiscExact(gate, 4f * u, DSUITheme.AccentCyan);
            DrawRingExact(anchor, 5f * u, DSUITheme.AccentGold, 1.5f);
            if (tile != null) DrawDiscExact(LocalMapPoint(overview, region, tile.pos.x, tile.pos.y), 2.6f * u, DSUITheme.TitleText);

            float fy = mapBox.yMax + 6f * u;
            DrawText(new Rect(pArea.x + pad, fy, textWidth, unitsH), units, fpx,
                DSUITheme.BodyText, TextAnchor.UpperLeft, FontStyle.Normal, true);
            if (!pCompact)
                DrawText(new Rect(pArea.x + pad, fy + unitsH + 3f * u, textWidth, legendH), legend, fpx,
                    DSUITheme.SecondaryText, TextAnchor.UpperLeft, FontStyle.Normal, true);
        }

        /// <summary>星盘侧卡展示所选维度的门与锚点。尚未选中时展示列表第一项。</summary>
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
    }
}
