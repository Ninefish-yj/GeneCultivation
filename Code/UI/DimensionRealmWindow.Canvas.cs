using System;
using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        #region 星盘画布
        private void DrawSpaceCanvas(Rect pCanvas, List<UnitDimensionSpace> spaces)
        {
            if (pCanvas.width <= 1f || pCanvas.height <= 1f) return;
            _nodeHitRects.Clear();
            _nodeOwnerIds.Clear();
            _nodeLabelRects.Clear();

            if (_page == RealmPage.World)
                DrawWorldAstrolabe(spaces);
            else
                DrawSelectedSpacePortrait();

            HandleCanvasInput(pCanvas);
            DrawSideLiveMiniMap(spaces);
        }

        private Vector2 RingCenter()
        {
            return new Vector2(_layout.RingCenterX, _layout.RingCenterY);
        }

        private void DrawWorldAstrolabe(List<UnitDimensionSpace> spaces)
        {
            Vector2 center = RingCenter();
            float orbit = _layout.OrbitRadius;
            if (spaces.Count == 0)
            {
                DrawOrbitScale(center, orbit);
                DrawEmptyCard(ToRect(_layout.EmptyCard), UILocalization.Get("dim_world_empty"));
                return;
            }

            var plan = new DimensionOrbitLayout(_layout, spaces.Count);
            if (Event.current.type == EventType.Repaint)
            {
                DrawOrbitScale(center, orbit);
                for (int i = 0; i < plan.RingCount; i++)
                    DrawRingExact(center, plan.Radius(i), Alpha(DSUITheme.AccentGold, 0.53f));
                DrawWorldCore(center, _layout.CoreRadius);
            }

            // 先布置全部点击区再排文字，避免前一个标签压住后绘制的节点。
            for (int i = 0; i < spaces.Count; i++)
            {
                Rect icon = ToRect(plan.Node(i));
                float pad = Mathf.Min(icon.width * 0.24f, 10f * _layout.Unit);
                _nodeHitRects.Add(new Rect(icon.x - pad, icon.y - pad, icon.width + pad * 2f, icon.height + pad * 2f));
                _nodeOwnerIds.Add(spaces[i].OwnerId);
            }
            if (Event.current.type != EventType.Repaint) return;
            long hover = HitTestNode(Event.current.mousePosition);
            for (int i = 0; i < spaces.Count; i++)
            {
                var space = spaces[i];
                bool selected = space.OwnerId == _selectedOwnerId;
                bool hovered = space.OwnerId == hover;
                Vector2 pos = _nodeHitRects[i].center;
                DrawNode(pos, plan.IconSize, space, selected, hovered);
                if (selected || hovered)
                    DrawNodeLabel(pos, plan.IconSize, space, _layout.StageInner, true);
            }
            for (int i = 0; i < spaces.Count; i++)
                if (spaces[i].OwnerId != _selectedOwnerId && spaces[i].OwnerId != hover)
                    DrawNodeLabel(_nodeHitRects[i].center, plan.IconSize, spaces[i], _layout.StageInner, false);
        }

        private void DrawWorldCore(Vector2 center, float radius)
        {
            DrawTint(new Rect(center.x - radius * 2f, center.y - radius * 2f, radius * 4f, radius * 4f),
                CosmicCanvas.Glow, Alpha(DSUITheme.AccentPurple, 0.58f));
            DrawRingExact(center, radius, CosmicCanvas.HairlineLit);
            DrawRingExact(center, radius * 1.16f, CosmicCanvas.Hairline);
            if (radius > 28f)
                DrawArc(center, radius * 1.16f, -_starAnimationTime * 0.10f, 0.80f, 1.4f, DSUITheme.AccentGold);
            CosmicCanvas.DrawStarBurst(center, radius * 0.90f, 0.96f);
            DrawDiamondExact(center, radius * 0.13f, CosmicCanvas.GoldBright);
        }

        private void DrawOrbitScale(Vector2 center, float orbit)
        {
            if (Event.current.type != EventType.Repaint) return;
            DrawRingExact(center, orbit * 1.10f, CosmicCanvas.Hairline);
            int ticks = orbit < 110f ? 12 : 48;
            for (int i = 0; i < ticks; i++)
            {
                float angle = 2f * Mathf.PI * i / ticks;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                if (i % (ticks / 4) == 0)
                    DrawDiamondExact(center + direction * (orbit * 1.10f), Mathf.Min(5f * _layout.Unit, orbit * 0.04f),
                        CosmicCanvas.GoldDim);
                else
                    DrawLine(center + direction * (orbit * 1.10f),
                        center + direction * (orbit * (i % 4 == 0 ? 1.15f : 1.12f)), 1f, CosmicCanvas.HairlineLit);
            }
        }

        private void DrawEmptyCard(Rect pRect, string pText)
        {
            float u = _layout.Unit;
            int px = IPx(16f, 11f);
            float pad = 16f * u;
            float maxH = _layout.StageInner.H;
            float width = pRect.width - pad * 2f;
            float textH = TextH(pText, px, width);
            if (textH + 2f * pad > maxH)
            {
                px = 10;
                textH = TextH(pText, px, width);
            }
            float headerH = textH + 85f * u < maxH ? 54f * u : 0f;
            float height = Mathf.Min(maxH, headerH + textH + 2f * pad);
            pRect = new Rect(pRect.x, pRect.center.y - height / 2f, pRect.width, height);
            DrawGlassCard(pRect, 8f * u, true);
            if (headerH > 0f && Event.current.type == EventType.Repaint)
                DrawWorldCore(new Vector2(pRect.center.x, pRect.y + pad + 20f * u), 17f * u);
            DrawText(new Rect(pRect.x + pad, pRect.y + headerH, width, height - headerH), pText, px,
                DSUITheme.BodyText, TextAnchor.MiddleCenter, FontStyle.Normal, true);
        }

        /// <summary>节点使用原色像素图，阶段外环与选中、悬停描边绘于图标下层。</summary>
        private void DrawNode(Vector2 pCenter, float pSize, UnitDimensionSpace pSpace, bool pSelected, bool pHover)
        {
            float u = Mathf.Min(_layout.Unit, pSize / 60f);
            Color stage = StageColor(pSpace.StageEnum);
            float r = pSize * 0.5f;
            if (Event.current.type != EventType.Repaint) return;

            if (pSelected)
            {
                DrawRingExact(pCenter, r + 11f * u, Alpha(DSUITheme.AccentGold, 0.86f));
                DrawRingExact(pCenter, r + 16f * u, Alpha(DSUITheme.AccentGold, 0.29f));
            }
            else if (pHover)
            {
                DrawRingExact(pCenter, r + 8f * u, Alpha(DSUITheme.AccentGold, 0.52f));
            }

            DrawStageRing(pCenter, pSize, pSpace.StageEnum);
            DrawUnifiedIconAt(pCenter, r, pSpace, stage);
        }

        /// <summary>统一圆形画框底层（面板行 / 阶段节点 / 详情大图共用）。</summary>
        private void DrawUnifiedIconAt(Vector2 pCenter, float pRadius, UnitDimensionSpace pSpace, Color pStage)
        {
            DrawDiscExact(pCenter, pRadius, DSUITheme.InputBg);
            DrawRingExact(pCenter, pRadius, Alpha(pStage, 0.75f));
            DrawSpaceIcon(pCenter, pRadius * 1.72f, pSpace);
        }

        private void DrawSpaceIcon(Vector2 center, float size, UnitDimensionSpace space)
        {
            size = Mathf.Round(size);
            Rect rect = new Rect(Mathf.Round(center.x - size * 0.5f), Mathf.Round(center.y - size * 0.5f), size, size);
            DrawSpriteRect(rect, DimensionIconCache.Get(space), Color.white);
        }

        private void DrawUnifiedIcon(Rect pRect, UnitDimensionSpace pSpace)
        {
            float r = Mathf.Min(pRect.width, pRect.height) * 0.5f;
            DrawUnifiedIconAt(pRect.center, r, pSpace, StageColor(pSpace.StageEnum));
        }

        private void DrawNodeLabel(Vector2 pCenter, float pSize, UnitDimensionSpace pSpace, UiBox pStageInner, bool pSelected)
        {
            string ownerName = DimensionRealmManager.GetOwnerDisplayName(pSpace);
            string text = ownerName + " · Lv." + pSpace.Level;
            float u = _layout.Unit;
            int px = Mathf.Clamp(Mathf.RoundToInt(pSize * 0.30f), 12, 18);
            float tw = TextW(text, px, FontStyle.Bold);
            float bh = px + 10f * u;
            Rect stage = ToRect(pStageInner);
            float bw = Mathf.Min(tw + 18f * u, Mathf.Min(stage.width - 4f, 210f * u));
            float by = pCenter.y + pSize * 0.5f + (pSelected ? 17f : 12f) * u;
            float bx = Mathf.Clamp(pCenter.x - bw * 0.5f, stage.x + 2f, stage.xMax - bw - 2f);
            var labelRect = new Rect(bx, by, bw, bh);
            if (!LabelFits(labelRect, stage))
            {
                labelRect.y = 2f * pCenter.y - by - bh;
                if (!LabelFits(labelRect, stage)) return;
            }
            _nodeLabelRects.Add(labelRect);

            Rect outer = new Rect(labelRect.x - 1f, labelRect.y - 1f, labelRect.width + 2f, labelRect.height + 2f);
            Color border = pSelected ? Alpha(DSUITheme.AccentGold, 0.78f) : Alpha(DSUITheme.BorderLight, 0.48f);
            Color bg = pSelected ? DSUITheme.CardBgActive : DSUITheme.CardBg;
            DSUIRoundArt.DrawRound(outer, border, outer.height * 0.5f);
            DSUIRoundArt.DrawRound(labelRect, bg, labelRect.height * 0.5f);
            DrawText(new Rect(labelRect.x + 9f * u, labelRect.y, labelRect.width - 18f * u, labelRect.height), text, px,
                pSelected ? DSUITheme.AccentGold : DSUITheme.BodyText, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        private bool LabelFits(Rect label, Rect stage)
        {
            if (label.y < stage.y || label.yMax > stage.yMax || label.Overlaps(ToRect(_layout.SideMap))) return false;
            float r = _layout.CoreRadius * 1.2f;
            if (label.Overlaps(new Rect(_layout.RingCenterX - r, _layout.RingCenterY - r, 2f * r, 2f * r))) return false;
            foreach (var hit in _nodeHitRects) if (label.Overlaps(hit)) return false;
            foreach (var other in _nodeLabelRects) if (label.Overlaps(other)) return false;
            return true;
        }

        private void DrawSelectedSpacePortrait()
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null || Event.current.type != EventType.Repaint) return;
            float u = _layout.Unit;
            Rect area = ToRect(_layout.StageInner);
            float half = _layout.SideMap.IsDefault ? area.width * 0.5f : _layout.SideMap.X - _layout.RingCenterX - 10f * u;
            float width = Mathf.Min(half * 2f, 620f * u);
            float titleH = Mathf.Max(22f, 32f * u);
            float subH = Mathf.Max(17f, 24f * u);
            float orbit = Mathf.Min(_layout.OrbitRadius, (area.height - titleH - subH - 12f * u) * 0.40f);
            bool compact = orbit < 52f * u;
            if (compact) orbit = _layout.OrbitRadius;
            Vector2 c = RingCenter();
            if (!compact) c.y -= (titleH + subH) * 0.5f;
            Color stage = StageColor(space.StageEnum);
            DrawOrbitScale(c, orbit);
            DrawRingExact(c, orbit * 0.84f, Alpha(stage, 0.54f));
            float r = Mathf.Min(orbit * 0.52f, 80f * u);
            DrawUnifiedIconAt(c, r, space, stage);
            DrawRingExact(c, r * 1.16f, Alpha(stage, 0.68f));

            // 紧凑屏幕左侧面板已有相同的标题和数值。
            if (compact) return;
            float y = c.y + orbit * 1.16f + 4f * u;
            string title = string.Format(UILocalization.Get("dim_space_title_fmt"),
                DimensionRealmManager.GetOwnerDisplayName(space), DimensionRealmManager.GetStageName(space));
            DrawText(new Rect(c.x - width / 2f, y, width, titleH), title, IPx(21f, 14f),
                CosmicCanvas.GoldBright, TextAnchor.MiddleCenter, FontStyle.Bold);
            string sub = "Lv." + space.Level + " · " + string.Format(UILocalization.Get("dim_space_size_fmt"), space.Size)
                + " · " + string.Format(UILocalization.Get("dim_space_multiplier_fmt"),
                    DimensionRealmManager.GetSpaceTotalMultiplier(space), DimensionRealmManager.GetSpaceEffectiveMultiplier(space));
            DrawText(new Rect(c.x - width / 2f, y + titleH, width, subH), sub, IPx(14f, 11f),
                DSUITheme.BodyText, TextAnchor.MiddleCenter);
        }

        /// <summary>阶段颜色：雏形=紫环 / 投影=青环 / 固化=金环（双环 + 四向点）。用于阶段标识和外环。</summary>
        private static Color StageColor(DimensionSpaceStage pStage)
        {
            switch (pStage)
            {
                case DimensionSpaceStage.Solidified: return DSUITheme.AccentGold;
                case DimensionSpaceStage.Projection: return DSUITheme.AccentCyan;
                default: return DSUITheme.AccentPurple;
            }
        }

        private void DrawStageRing(Vector2 pCenter, float pSize, DimensionSpaceStage pStage)
        {
            if (Event.current.type != EventType.Repaint) return;
            float u = Mathf.Min(_layout.Unit, pSize / 60f);
            float r = pSize * 0.5f;
            Color color = StageColor(pStage);
            switch (pStage)
            {
                case DimensionSpaceStage.Solidified:
                    DrawRingExact(pCenter, r + 5f * u, Alpha(color, 0.86f));
                    DrawRingExact(pCenter, r + 9f * u, Alpha(color, 0.45f));
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                        DrawDiscExact(new Vector2(pCenter.x + Mathf.Cos(a) * (r + 9f * u),
                            pCenter.y + Mathf.Sin(a) * (r + 9f * u)), Mathf.Max(1.6f, 2f * u), color);
                    }
                    break;
                case DimensionSpaceStage.Projection:
                    DrawRingExact(pCenter, r + 5f * u, Alpha(color, 0.76f));
                    break;
                default:
                    DrawRingExact(pCenter, r + 4f * u, Alpha(color, 0.49f));
                    break;
            }
        }

        private long HitTestNode(Vector2 p)
        {
            long nearest = -1;
            float distance = float.MaxValue;
            for (int i = 0; i < _nodeHitRects.Count; i++)
            {
                Rect hit = _nodeHitRects[i];
                if (!hit.Contains(p)) continue;
                float d = (hit.center - p).sqrMagnitude;
                if (d < distance)
                {
                    distance = d;
                    nearest = _nodeOwnerIds[i];
                }
            }
            return nearest;
        }

        private void HandleCanvasInput(Rect area)
        {
            if (_page != RealmPage.World) return;
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                && area.Contains(Event.current.mousePosition) && !IsPointerOverChrome(Event.current.mousePosition))
            {
                long hit = HitTestNode(Event.current.mousePosition);
                if (hit >= 0)
                {
                    UnitDimensionSpace space = DimensionRealmManager.GetSpace(hit);
                    SelectSpace(space);
                    _page = RealmPage.Detail;
                    Event.current.Use();
                }
                return;
            }

            if (Input.touchCount != 1) return;
            Touch t = Input.GetTouch(0);
            Vector2 p = t.position;
            p.y = Screen.height - p.y;
            if (t.phase != TouchPhase.Began || !area.Contains(p) || IsPointerOverChrome(p)) return;
            long hitTouch = HitTestNode(p);
            if (hitTouch >= 0)
            {
                UnitDimensionSpace space = DimensionRealmManager.GetSpace(hitTouch);
                SelectSpace(space);
                _page = RealmPage.Detail;
            }
        }
        #endregion
    }
}
