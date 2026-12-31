using System.Collections.Generic;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private List<UnitDimensionSpace> _exteriorSpaces = new List<UnitDimensionSpace>();

        // 只在归属发生变化时重排，避免年度等级变化让地图在镜头中跳动。
        private void RefreshExteriorSpaces()
        {
            int count = DimensionRealmManager.GetSpaceCount();
            if (count == 0)
            {
                _exteriorSpaces.Clear();
                return;
            }
            if (_exteriorSpaces.Count == count)
            {
                int i = 0;
                while (i < count && DimensionRealmManager.GetSpace(_exteriorSpaces[i].OwnerId) == _exteriorSpaces[i] &&
                       (i == 0 || _exteriorSpaces[i - 1].OwnerId < _exteriorSpaces[i].OwnerId)) i++;
                if (i == count) return;
            }
            _exteriorSpaces = DimensionRealmManager.GetAllSpaces();
            _exteriorSpaces.Sort((a, b) => a.OwnerId.CompareTo(b.OwnerId));
        }

        /// <summary>在实际地图边缘外投影暂停世界。沿用原版相机缩放和移动，不写入主世界地块。</summary>
        internal void DrawExteriorMaps()
        {
            if (!Config.game_loaded || SmoothLoader.isLoading() || World.world == null ||
                DimensionRealmManager.IsVisiting || DimensionRealmManager.IsTravelPending ||
                ScrollWindow.isWindowActive()) return;
            Event ev = Event.current;
            if (ev.type != EventType.Repaint && ev.type != EventType.MouseDown) return;
            RefreshExteriorSpaces();
            if (_exteriorSpaces.Count == 0) return;

            // v4 存档可能保留扩过的旧图。外侧边界取当前地图的尺寸，避免覆盖原有地形。
            Camera camera = World.world.camera;
            Vector3 low = camera.WorldToScreenPoint(Vector3.zero);
            Vector3 high = camera.WorldToScreenPoint(new Vector3(MapBox.width, MapBox.height, 0f));
            var home = new UiBox(low.x, Screen.height - high.y, high.x - low.x, high.y - low.y);
            if (home.IsDefault || low.z <= 0f) return;
            bool right = Screen.width * home.H >= Screen.height * home.W;
            if (right ? home.Right >= Screen.width : home.Y <= 0f) return;
            var screen = new Rect(0f, 0f, Screen.width, Screen.height);
            bool built = false;
            for (int i = 0; i < _exteriorSpaces.Count; i++)
            {
                UnitDimensionSpace space = _exteriorSpaces[i];
                var region = space.Region;
                Rect area = ToRect(DimensionExteriorLayout.Place(home, right, i, _exteriorSpaces.Count,
                    region.Width, region.Height));
                if (!screen.Overlaps(area)) continue;
                // 同时出现多张旧存档时逐帧解包，已有地图继续显示。尚未绘制的区域不可点击。
                Texture2D texture = DimensionTerrainTextures.Cached(space);
                if (texture == null)
                {
                    if (built || ev.type != EventType.Repaint) continue;
                    texture = DimensionTerrainTextures.Get(space);
                    built = true;
                }
                bool hover = area.Contains(ev.mousePosition) && !World.world.player_control.isPointerOverUIObject();
                if (ev.type == EventType.Repaint)
                {
                    DrawExteriorMap(space, area, texture, hover);
                    InputBlocker.ReportWindowRect(area);
                }
                else if (hover && ev.button == 0)
                {
                    SelectSpace(space);
                    _page = RealmPage.Actions;
                    _visible = true;
                    ev.Use();
                    return;
                }
            }
        }

        private void DrawExteriorMap(UnitDimensionSpace space, Rect area, Texture2D texture, bool hover)
        {
            Color edge = hover ? CosmicCanvas.GoldBright : SpaceStateColor(space);
            float rim = Mathf.Clamp(area.width * 0.025f, 1f, 5f);
            Rect frame = new Rect(area.x - rim, area.y - rim, area.width + 2f * rim, area.height + 2f * rim);
            DSUIRoundArt.DrawFrame(frame, CosmicCanvas.Panel, edge, rim);
            DrawTint(area, texture, Color.white);
            if (area.width < 40f || area.height < 40f) return;
            var r = space.Region;
            Vector2 gate = LocalMapPoint(area, r, r.GateX, r.GateY);
            Vector2 anchor = LocalMapPoint(area, r, r.AnchorX, r.AnchorY);
            float radius = Mathf.Clamp(area.width * 0.035f, 2f, 6f);
            DrawDiscExact(gate, radius + 1f, CosmicCanvas.VoidDeep);
            DrawDiscExact(gate, radius, DSUITheme.AccentCyan);
            DrawDiscExact(anchor, radius + 1f, CosmicCanvas.VoidDeep);
            DrawRingExact(anchor, radius, DSUITheme.AccentGold);
            if (area.width < 65f || area.height < 65f) return;
            int px = Mathf.Clamp(Mathf.RoundToInt(area.width * 0.11f), 11, 17);
            var label = new Rect(area.x, area.y, area.width, px + 9f);
            DrawTint(label, Texture2D.whiteTexture, Alpha(CosmicCanvas.VoidDeep, 0.86f));
            string name = hover ? UILocalization.Get("dim_window_enter_space") :
                DimensionRealmManager.GetOwnerDisplayName(space) + " · " + DimensionRealmManager.GetStageName(space);
            DrawText(new Rect(label.x + 4f, label.y, label.width - 8f, label.height), name, px,
                hover ? CosmicCanvas.GoldBright : DSUITheme.TitleText, TextAnchor.MiddleCenter, FontStyle.Bold);
        }
    }
}
