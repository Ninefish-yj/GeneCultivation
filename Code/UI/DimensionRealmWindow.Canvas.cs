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
        private void DrawSpaceCanvas(Rect pCanvas)
        {
            if (pCanvas.width <= 1f || pCanvas.height <= 1f) return;
            _nodeHitRects.Clear();
            _nodeOwnerIds.Clear();
            _nodeLabelRects.Clear();

            if (_page == RealmPage.World)
                DrawWorldAstrolabe(pCanvas);
            else
                DrawSelectedSpacePortrait(pCanvas);

            HandleCanvasInput(pCanvas);
            DrawSideLiveMiniMap(pCanvas);
        }

        private Vector2 RingCenter()
        {
            return new Vector2(_layout.RingCenterX, _layout.RingCenterY);
        }

        /// <summary>世界主维度空间星盘：新程序化鎏金星核 + 星盘轨道 + 次级空间节点（无蓝色兜底旧图标）。</summary>
        private void DrawWorldAstrolabe(Rect pStage)
        {
            float u = _layout.Unit;
            Vector2 center = RingCenter();
            float orbit = _layout.OrbitRadius;

            DrawStarOrbits(center, orbit, u);
            DrawWorldCore(center, _layout.CoreRadius, false);

            List<UnitDimensionSpace> spaces = DimensionRealmManager.GetAllSpaces();
            if (spaces == null || spaces.Count == 0)
            {
                DrawEmptyCard(ToRect(_layout.EmptyCard), UILocalization.Get("dim_world_empty"));
                return;
            }

            int count = spaces.Count;
            int ring0Count;
            int perRing;
            if (count <= 3) { ring0Count = count; perRing = count; }
            else if (count <= 6) { ring0Count = (count + 1) / 2; perRing = ring0Count; }
            else { perRing = 10; ring0Count = Math.Min(perRing, count); }

            Vector2 mouse = Event.current.mousePosition;
            float nodeSize = Mathf.Clamp(62f - 0f, 42f, 64f) * u;
            for (int i = 0; i < count; i++)
            {
                UnitDimensionSpace space = spaces[i];
                int ring;
                int indexInRing;
                int countInRing;
                if (count <= 6)
                {
                    if (i < ring0Count) { ring = 0; indexInRing = i; countInRing = ring0Count; }
                    else { ring = 1; indexInRing = i - ring0Count; countInRing = count - ring0Count; }
                }
                else
                {
                    ring = i / perRing;
                    int ringStart = ring * perRing;
                    countInRing = Math.Min(perRing, count - ringStart);
                    indexInRing = i - ringStart;
                }
                float ringRadius = orbit * (ring == 0 ? 0.72f : 0.98f);
                float stepDeg = 360f / Mathf.Max(1, countInRing);
                float angBase = ring == 0 ? -135f : 135f;
                float angleDeg = angBase + indexInRing * stepDeg;
                float angle = angleDeg * Mathf.Deg2Rad;
                Vector2 pos = new Vector2(center.x + Mathf.Cos(angle) * ringRadius,
                    center.y + Mathf.Sin(angle) * ringRadius);

                float size = Mathf.Clamp(62f - ring * 8f, 42f, 64f) * u;
                float hitHalf = size * 0.78f;
                Rect hit = new Rect(pos.x - hitHalf, pos.y - hitHalf, hitHalf * 2f, hitHalf * 2f);
                _nodeHitRects.Add(hit);
                _nodeOwnerIds.Add(space.OwnerId);

                bool selected = space.OwnerId == _selectedOwnerId;
                bool hover = !selected && hit.Contains(mouse);
                DrawNode(pos, size, space, selected, hover);

                DrawNodeLabel(pos, size, space, _layout.StageInner, selected);
            }
        }

        /// <summary>新世界核心：暗紫微光星核 + 鎏金细线环 + 四芒星纹，全部程序化绘制（与暗紫/鎏金主题同色系）。</summary>
        private void DrawWorldCore(Vector2 pCenter, float pR, bool pMini)
        {
            float u = _layout.Unit;
            if (pR <= 1f) return;
            if (Event.current.type != EventType.Repaint) return;

            // 外圈细金线
            DrawRingExact(pCenter, pR * 1.52f, Alpha(DSUITheme.AccentGold, 0.28f));
            DrawRingExact(pCenter, pR * 1.30f, Alpha(DSUITheme.AccentGold, 0.52f), 1.3f);
            DrawRingExact(pCenter, pR * 1.12f, Alpha(DSUITheme.AccentGold, 0.34f));

            float spin = -_starAnimationTime * 0.06f;
            if (!pMini)
            {
                // 24 刻度 + 48 段外虚线环 + 四向菱星
                for (int i = 0; i < 24; i++)
                {
                    float a = spin + i * Mathf.PI / 12f;
                    Vector2 r0 = new Vector2(pCenter.x + Mathf.Cos(a) * pR * 1.34f, pCenter.y + Mathf.Sin(a) * pR * 1.34f);
                    Vector2 r1 = new Vector2(pCenter.x + Mathf.Cos(a) * pR * 1.41f, pCenter.y + Mathf.Sin(a) * pR * 1.41f);
                    DrawLine(r0, r1, Mathf.Max(1f, u), Alpha(DSUITheme.AccentGold, 0.44f));
                }
                for (int i = 0; i < 48; i++)
                {
                    if (i % 3 == 2) continue;
                    float a0 = -spin * 0.5f + i * Mathf.PI / 24f;
                    float a1 = a0 + Mathf.PI / 48f * 0.85f;
                    Vector2 p0 = new Vector2(pCenter.x + Mathf.Cos(a0) * pR * 1.78f, pCenter.y + Mathf.Sin(a0) * pR * 1.78f);
                    Vector2 p1 = new Vector2(pCenter.x + Mathf.Cos(a1) * pR * 1.86f, pCenter.y + Mathf.Sin(a1) * pR * 1.86f);
                    DrawLine(p0, p1, Mathf.Max(1f, u), Alpha(DSUITheme.BorderLight, 0.34f));
                }
                float dsz = pR * 0.26f;
                for (int i = 0; i < 4; i++)
                {
                    float a = Mathf.PI * 0.25f + i * Mathf.PI * 0.5f;
                    Vector2 p1 = new Vector2(pCenter.x + Mathf.Cos(a) * pR * 1.68f, pCenter.y + Mathf.Sin(a) * pR * 1.68f);
                    Vector2 p0 = new Vector2(pCenter.x + Mathf.Cos(a) * pR * 1.08f, pCenter.y + Mathf.Sin(a) * pR * 1.08f);
                    DrawLine(p0, p1, Mathf.Max(1.2f, u * 1.3f), Alpha(DSUITheme.AccentGold, 0.58f));
                    DrawDiamondExact(p1, dsz * 0.5f, DSUITheme.AccentGold);
                }
            }

            // 星核三层（公共配色：WindowBg / CardBg / AccentPurple）
            DrawDiscExact(pCenter, pR * 1.02f, DSUITheme.WindowBg);
            DrawDiscExact(pCenter, pR * 0.86f, DSUITheme.CardBg);
            DrawDiscExact(pCenter, pR * 0.62f, DSUITheme.AccentPurple);

            // 内环金线
            DrawRingExact(pCenter, pR * 0.98f, Alpha(DSUITheme.AccentGold, 0.76f), pMini ? 1.2f : 2.0f);
            DrawRingExact(pCenter, pR * 0.66f, Alpha(DSUITheme.AccentGold, 0.51f));
            DrawRingExact(pCenter, pR * 1.0f, Alpha(DSUITheme.AccentGold, 0.24f));

            // 八瓣星纹
            float spin2 = _starAnimationTime * 0.02f;
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 0.25f + spin2;
                float rr = pR * ((i % 2 == 0) ? 0.56f : 0.36f);
                Vector2 tip = new Vector2(pCenter.x + Mathf.Cos(a) * rr, pCenter.y + Mathf.Sin(a) * rr);
                DrawLine(pCenter, tip, Mathf.Max(1f, u), Alpha(DSUITheme.AccentGold, i % 2 == 0 ? 0.47f : 0.29f));
            }
            // 四芒主星
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                float tip = pR * ((i % 2 == 0) ? 0.50f : 0.34f);
                Vector2 p1 = new Vector2(pCenter.x + Mathf.Cos(a) * tip, pCenter.y + Mathf.Sin(a) * tip);
                DrawLine(pCenter, p1, Mathf.Max(1.6f, u * (pMini ? 1.4f : 2.2f)), Alpha(DSUITheme.AccentGold, 0.92f));
            }
            DrawDiscExact(pCenter, pR * 0.13f, DSUITheme.AccentGold);
            DrawDiscExact(pCenter, pR * 0.055f, new Color(1f, 0.98f, 0.92f, 1f));
        }

        /// <summary>外环星盘轨道（两条节点轨道 + 刻度 + 分段高亮弧 + 四向星点）。</summary>
        private void DrawStarOrbits(Vector2 pCenter, float pOrbit, float pUnit)
        {
            if (Event.current.type != EventType.Repaint) return;
            DrawRingExact(pCenter, pOrbit * 0.72f, Alpha(DSUITheme.AccentGold, 0.45f), 1.2f);
            DrawRingExact(pCenter, pOrbit * 0.98f, Alpha(DSUITheme.AccentGold, 0.37f), 1.2f);
            DrawRingExact(pCenter, pOrbit * 0.72f + 2.4f * pUnit, Alpha(DSUITheme.AccentPurple, 0.22f), 2.0f);
            DrawRingExact(pCenter, pOrbit * 0.98f + 2.4f * pUnit, Alpha(DSUITheme.AccentPurple, 0.22f), 2.0f);

            float spin = _starAnimationTime * 0.015f;
            for (int i = 0; i < 72; i++)
            {
                float a = i * Mathf.PI / 36f + spin;
                bool major = i % 6 == 0;
                float r0 = pOrbit * 0.985f;
                float r1 = pOrbit * (major ? 1.02f : 1.008f);
                Vector2 p0 = new Vector2(pCenter.x + Mathf.Cos(a) * r0, pCenter.y + Mathf.Sin(a) * r0);
                Vector2 p1 = new Vector2(pCenter.x + Mathf.Cos(a) * r1, pCenter.y + Mathf.Sin(a) * r1);
                DrawLine(p0, p1, Mathf.Max(1f, pUnit), Alpha(DSUITheme.AccentGold, major ? 0.38f : 0.18f));
            }
            DrawArc(pCenter, pOrbit * 0.72f, -1.15f, 0.90f, 2f * pUnit, Alpha(DSUITheme.AccentCyan, 0.59f));
            DrawArc(pCenter, pOrbit * 0.72f, 1.70f, 0.65f, 1.8f * pUnit, Alpha(DSUITheme.AccentGold, 0.55f));
            DrawArc(pCenter, pOrbit * 0.98f, 0.40f, 0.80f, 2f * pUnit, Alpha(DSUITheme.AccentGold, 0.55f));
            DrawArc(pCenter, pOrbit * 0.98f, 2.70f, 0.50f, 2f * pUnit, Alpha(DSUITheme.AccentPurple, 0.55f));

            float ds = Mathf.Max(4f, 5f * pUnit);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                Vector2 pt = new Vector2(pCenter.x + Mathf.Cos(a) * pOrbit * 0.98f, pCenter.y + Mathf.Sin(a) * pOrbit * 0.98f);
                DrawDiamondExact(pt, ds, Alpha(DSUITheme.AccentGold, 0.75f));
            }
        }

        private void DrawEmptyCard(Rect pRect, string pText)
        {
            float u = _layout.Unit;
            DrawGlassCard(pRect, 18f * u, true);
            Vector2 c = new Vector2(pRect.center.x, pRect.y + 42f * u);
            float rr = 20f * u;
            DSUIRoundArt.DrawDisc(new Rect(c.x - rr, c.y - rr, rr * 2f, rr * 2f), DSUITheme.InputBg);
            DrawRingExact(c, rr, Alpha(DSUITheme.AccentGold, 0.67f));
            DrawWorldCore(c, 9f * u, true);
            int px = Mathf.Max(14, Mathf.RoundToInt(17f * u));
            GUIStyle st = Style(px, FontStyle.Normal, TextAnchor.MiddleCenter, true);
            float textW = Mathf.Max(60f, pRect.width - 36f * u);
            float textH = st.CalcHeight(new GUIContent(pText), textW);
            float ty = c.y + 34f * u;
            float avail = pRect.yMax - 8f * u - ty;
            GUI.color = DSUITheme.BodyText;
            GUI.Label(new Rect(pRect.x + 18f * u, ty, textW, Mathf.Max(20f, Mathf.Min(textH + 4f, avail))), pText, st);
            GUI.color = Color.white;
        }

        /// <summary>节点：统一暗紫玻璃画框 + 金线 + 降饱和图标；阶段外环（固化双金环 / 投影青环 / 雏形弱环）+ 选中/悬停反馈。</summary>
        private void DrawNode(Vector2 pCenter, float pSize, UnitDimensionSpace pSpace, bool pSelected, bool pHover)
        {
            float u = _layout.Unit;
            Color stage = StageColor(pSpace.StageEnum);
            float r = pSize * 0.5f;
            if (Event.current.type != EventType.Repaint) return;

            if (pSelected)
            {
                DrawRingExact(pCenter, r + 11f * u, Alpha(DSUITheme.AccentGold, 0.86f), 2.2f);
                DrawRingExact(pCenter, r + 16f * u, Alpha(DSUITheme.AccentGold, 0.29f));
            }
            else if (pHover)
            {
                DrawRingExact(pCenter, r + 8f * u, Alpha(DSUITheme.AccentGold, 0.52f), 1.4f);
            }

            DrawStageRing(pCenter, pSize, pSpace.StageEnum);
            DrawUnifiedIconAt(pCenter, r, pSpace, stage, 1.6f);
            DrawSpriteTinted(pCenter, r, pSpace);

            // 右上阶段角标
            float br = Mathf.Max(3.4f, 4.2f * u);
            Vector2 bp = new Vector2(pCenter.x + r * 0.72f, pCenter.y - r * 0.72f);
            DrawDiscExact(bp, br + 1.2f, DSUITheme.WindowBg);
            DrawDiscExact(bp, br, stage);
        }

        private void DrawSpriteTinted(Vector2 pCenter, float pRadius, UnitDimensionSpace pSpace)
        {
            Sprite sprite = DimensionIconCache.Get(pSpace);
            if (sprite == null) return;
            float size = pRadius * 2f * 0.78f;
            Rect iconRect = new Rect(pCenter.x - size * 0.5f, pCenter.y - size * 0.5f, size, size);
            DrawSpriteRect(iconRect, sprite, Color.white);
        }

        /// <summary>统一圆形画框底层（面板行 / 阶段节点 / 详情大图共用）。</summary>
        private void DrawUnifiedIconAt(Vector2 pCenter, float pRadius, UnitDimensionSpace pSpace, Color pStage, float pRingWidth)
        {
            DrawDiscExact(pCenter, pRadius, DSUITheme.InputBg);
            DrawRingExact(pCenter, pRadius, Alpha(DSUITheme.AccentGold, 0.75f), pRingWidth);
            DrawRingExact(pCenter, pRadius - 3f * _layout.Unit, Alpha(DSUITheme.BorderDark, 0.43f));
        }

        private void DrawUnifiedIcon(Rect pRect, UnitDimensionSpace pSpace, float pRingWidth = 1.6f)
        {
            float r = Mathf.Min(pRect.width, pRect.height) * 0.5f;
            Vector2 c = pRect.center;
            Color stage = StageColor(pSpace.StageEnum);
            DrawDiscExact(c, r, DSUITheme.InputBg);
            Sprite sprite = DimensionIconCache.Get(pSpace);
            float size = r * 1.62f;
            Rect iconRect = new Rect(c.x - size * 0.5f, c.y - size * 0.5f, size, size);
            DrawSpriteRect(iconRect, sprite, Color.white);
            DrawRingExact(c, r, Alpha(stage, 0.86f), pRingWidth);
        }

        private void DrawNodeLabel(Vector2 pCenter, float pSize, UnitDimensionSpace pSpace, UiBox pStageInner, bool pSelected)
        {
            string ownerName = DimensionRealmManager.GetOwnerDisplayName(pSpace);
            string text = ownerName + " · Lv." + pSpace.Level;
            float u = _layout.Unit;
            int px = Mathf.Clamp(Mathf.RoundToInt(pSize * 0.30f), 12, 18);
            float tw = TextW(text, px, FontStyle.Bold);
            float bh = px + 10f * u;
            float bw = tw + 18f * u;
            float r = pSize * 0.5f;
            float by = pCenter.y + r + (pSelected ? 15f * u : 11f * u);
            float bx = pCenter.x - bw * 0.5f;
            Rect stage = ToRect(pStageInner);
            bx = Mathf.Clamp(bx, stage.x + 2f, Mathf.Max(stage.x + 2f, stage.xMax - bw - 2f));
            Rect labelRect = new Rect(bx, by, bw, bh);

            for (int i = 0; i < _nodeLabelRects.Count; i++)
                if (labelRect.Overlaps(_nodeLabelRects[i])) return;
            _nodeLabelRects.Add(labelRect);

            Rect outer = new Rect(labelRect.x - 1f, labelRect.y - 1f, labelRect.width + 2f, labelRect.height + 2f);
            Color border = pSelected ? Alpha(DSUITheme.AccentGold, 0.78f) : Alpha(DSUITheme.BorderLight, 0.48f);
            Color bg = pSelected ? DSUITheme.CardBgActive : DSUITheme.CardBg;
            DSUIRoundArt.DrawRound(outer, border, outer.height * 0.5f, 12);
            DSUIRoundArt.DrawRound(labelRect, bg, labelRect.height * 0.5f, 12);
            DrawText(new Rect(labelRect.x + 9f * u, labelRect.y, labelRect.width - 18f * u, labelRect.height), text, px,
                pSelected ? DSUITheme.AccentGold : DSUITheme.BodyText, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        /// <summary>详情 / 操作页：选中空间的详情肖像（统一画框大图 + 阶段双环 + 标题胶囊 + 摘要行）。</summary>
        private void DrawSelectedSpacePortrait(Rect pStage)
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null)
            {
                DrawEmptyCard(ToRect(_layout.EmptyCard), UILocalization.Get("dim_window_need_select"));
                return;
            }

            float u = _layout.Unit;
            Vector2 c = RingCenter();
            float orbit = _layout.OrbitRadius;
            Color stage = StageColor(space.StageEnum);

            DrawRingExact(c, orbit * 0.92f, Alpha(DSUITheme.AccentGold, 0.41f), 1.2f);
            DrawRingExact(c, orbit * 0.78f, Alpha(DSUITheme.BorderLight, 0.34f));
            if (Event.current.type == EventType.Repaint)
            {
                float spin = _starAnimationTime * 0.01f;
                for (int i = 0; i < 48; i++)
                {
                    float a = spin + i * Mathf.PI / 24f;
                    bool major = i % 6 == 0;
                    Vector2 p0 = new Vector2(c.x + Mathf.Cos(a) * orbit * 0.92f, c.y + Mathf.Sin(a) * orbit * 0.92f);
                    Vector2 p1 = new Vector2(c.x + Mathf.Cos(a) * orbit * (major ? 0.95f : 0.935f),
                        c.y + Mathf.Sin(a) * orbit * (major ? 0.95f : 0.935f));
                    DrawLine(p0, p1, Mathf.Max(1f, u), Alpha(DSUITheme.AccentGold, major ? 0.30f : 0.16f));
                }
            }

            float size = Mathf.Min(orbit * 0.72f, 150f * u);
            float r = size * 0.5f;
            float pr = r + 14f * u;
            DrawRingExact(c, pr, Alpha(stage, 0.80f), 2.2f);
            DrawRingExact(c, r + 22f * u, Alpha(stage, 0.36f));
            DrawUnifiedIconAt(c, r, space, stage, 2.0f);
            DrawSpriteTinted(c, r, space);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                DrawDiscExact(new Vector2(c.x + Mathf.Cos(a) * pr, c.y + Mathf.Sin(a) * pr), Mathf.Max(2.2f, 3f * u), stage);
            }

            string title = string.Format(UILocalization.Get("dim_space_title_fmt"),
                DimensionRealmManager.GetOwnerDisplayName(space), DimensionRealmManager.GetStageName(space));
            int tpx = Mathf.Max(16, Mathf.RoundToInt(20f * u));
            float tw = TextW(title, tpx, FontStyle.Bold);
            float pw = tw + 40f * u;
            float ph = 36f * u;
            Rect pill = new Rect(c.x - pw * 0.5f, c.y + r + 42f * u, pw, ph);
            DSUIRoundArt.DrawRound(new Rect(pill.x - 1.2f, pill.y - 1.2f, pill.width + 2.4f, pill.height + 2.4f), Alpha(stage, 0.60f), ph * 0.5f, 16);
            DSUIRoundArt.DrawRound(pill, DSUITheme.CardBg, ph * 0.5f, 16);
            DrawText(pill, title, tpx, DSUITheme.AccentGold, TextAnchor.MiddleCenter, FontStyle.Bold);

            int spx = Mathf.Max(11, Mathf.RoundToInt(12.5f * u));
            string sub = "Lv." + space.Level + " · " + string.Format(UILocalization.Get("dim_space_size_fmt"), space.Size)
                + " · " + string.Format(UILocalization.Get("dim_space_multiplier_fmt"),
                    DimensionRealmManager.GetSpaceTotalMultiplier(space), DimensionRealmManager.GetSpaceEffectiveMultiplier(space));
            DrawText(new Rect(pStage.x + 12f, pill.yMax + 10f * u, pStage.width - 24f, spx * 1.8f), sub, spx, DSUITheme.BodyText,
                TextAnchor.MiddleCenter);
        }

        /// <summary>阶段颜色：雏形=灰紫弱环 / 投影=青环 / 固化=金环（双环 + 四向点）。仅用于外环与角标。</summary>
        private static Color StageColor(DimensionSpaceStage pStage)
        {
            switch (pStage)
            {
                case DimensionSpaceStage.Solidified: return DSUITheme.AccentGold;
                case DimensionSpaceStage.Projection: return DSUITheme.AccentCyan;
                default: return DSUITheme.SecondaryText;
            }
        }

        private void DrawStageRing(Vector2 pCenter, float pSize, DimensionSpaceStage pStage)
        {
            if (Event.current.type != EventType.Repaint) return;
            float u = _layout.Unit;
            float r = pSize * 0.5f;
            Color color = StageColor(pStage);
            switch (pStage)
            {
                case DimensionSpaceStage.Solidified:
                    DrawRingExact(pCenter, r + 5f * u, Alpha(color, 0.86f), 1.8f);
                    DrawRingExact(pCenter, r + 9f * u, Alpha(color, 0.45f));
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                        DrawDiscExact(new Vector2(pCenter.x + Mathf.Cos(a) * (r + 9f * u),
                            pCenter.y + Mathf.Sin(a) * (r + 9f * u)), Mathf.Max(1.6f, 2f * u), color);
                    }
                    break;
                case DimensionSpaceStage.Projection:
                    DrawRingExact(pCenter, r + 5f * u, Alpha(color, 0.76f), 1.6f);
                    break;
                default:
                    DrawRingExact(pCenter, r + 4f * u, Alpha(color, 0.49f));
                    break;
            }
        }

        private long HitTestNode(Vector2 p)
        {
            float pad = 8f * _layout.Unit;
            for (int i = 0; i < _nodeHitRects.Count; i++)
            {
                Rect r = new Rect(_nodeHitRects[i].x - pad, _nodeHitRects[i].y - pad,
                    _nodeHitRects[i].width + pad * 2f, _nodeHitRects[i].height + pad * 2f);
                if (r.Contains(p)) return _nodeOwnerIds[i];
            }
            return -1;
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
