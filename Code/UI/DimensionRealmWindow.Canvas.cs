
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
        #region 星盘画布
        private void DrawSpaceCanvas(Rect pCanvas)
        {
            if (pCanvas.width <= 1f || pCanvas.height <= 1f) return;
            _lastCanvasRect = pCanvas;
            _nodeHitRects.Clear();
            _nodeOwnerIds.Clear();
            _nodeLabelRects.Clear();

    if (_page == RealmPage.World)
                DrawWorldAstrolabe(pCanvas);
            else
                DrawSelectedSpacePortrait(pCanvas);

            HandleCanvasInput(pCanvas);
        }

        /// <summary>世界主维度空间星盘：中央世界核心 + 按 index 均匀排布的次级空间节点。</summary>
        private void DrawWorldAstrolabe(Rect pCanvas)
        {
            List<UnitDimensionSpace> spaces = DimensionRealmManager.GetAllSpaces();
            Vector2 center = pCanvas.center;
            float minSide = Mathf.Min(pCanvas.width, pCanvas.height);

            DrawAstrolabeCore(center, minSide * 0.34f);

            if (spaces == null || spaces.Count == 0)
            {
                GUI.color = Cosmic.Muted;
                GUIStyle hintStyle = DSGUIStylePool.Label(14, FontStyle.Normal, true, TextAnchor.MiddleCenter);
                string hint = UILocalization.Get("dim_world_empty");
                float hintW = pCanvas.width - UIScale.Px(40f);
                float hintH = Mathf.Max(UIScale.Px(80f), DSUIText.Height(hint, hintStyle, hintW));
                GUI.Label(new Rect(pCanvas.x + UIScale.Px(20f),
                    Mathf.Clamp(center.y + minSide * 0.30f - hintH * 0.5f, pCanvas.y + 8f, pCanvas.yMax - hintH - 8f),
                    hintW, hintH), hint, hintStyle);
                GUI.color = Color.white;
                return;
            }

            const int perRing = 10;
            for (int i = 0; i < spaces.Count; i++)
            {
                UnitDimensionSpace space = spaces[i];
                int ring = i / perRing;
                int ringStart = ring * perRing;
                int countInRing = Math.Min(perRing, spaces.Count - ringStart);
                float ringRadius = minSide * (0.26f + 0.13f * ring);
                float angBase = -90f + (ring % 2) * (180f / Mathf.Max(1, countInRing));
                float angle = (angBase + (i - ringStart) * (360f / countInRing)) * Mathf.Deg2Rad;
                Vector2 pos = new Vector2(center.x + Mathf.Cos(angle) * ringRadius,
                    center.y + Mathf.Sin(angle) * ringRadius);

                float nodeSize = Mathf.Max(40f, 54f - ring * 5f);
                Rect hit = new Rect(pos.x - nodeSize * 0.6f, pos.y - nodeSize * 0.6f, nodeSize * 1.2f, nodeSize * 1.2f);
                _nodeHitRects.Add(hit);
                _nodeOwnerIds.Add(space.OwnerId);

                bool selected = space.OwnerId == _selectedOwnerId;
                DrawNode(pos, nodeSize, space, selected);

                DrawNodeLabel(pos, nodeSize, space, pCanvas);
            }
        }

        /// <summary>世界本体核心：无主容器，允许使用兜底旧图标；不代表任何次级空间节点。</summary>
        private void DrawAstrolabeCore(Vector2 center, float radius)
        {
            if (_glowTex != null)
            {
                DrawTint(new Rect(center.x - radius * 1.25f, center.y - radius * 1.25f, radius * 2.5f, radius * 2.5f),
                    _glowTex, new Color(0.45f, 0.22f, 0.82f, 0.14f));
                DrawTint(new Rect(center.x - radius * 0.95f, center.y - radius * 0.95f, radius * 1.9f, radius * 1.9f),
                    _glowTex, new Color(1f, 0.82f, 0.45f, 0.10f));
            }
            DrawRingAt(center, radius, new Color(0.91f, 0.78f, 0.47f, 0.55f));
            DrawRingAt(center, radius * 0.72f, new Color(0.91f, 0.78f, 0.47f, 0.34f));
            DrawRingAt(center, radius * 0.46f, new Color(0.91f, 0.78f, 0.47f, 0.24f));

            Sprite coreSprite = null;
            try { coreSprite = GeneIconCache.GetUiIcon(DimensionIconDb.FallbackRel); }
            catch (Exception e) { Code.Core.Safe.Report("DimensionRealmWindow", e); }
            float coreSize = radius * 0.42f;
            Rect coreRect = new Rect(center.x - coreSize * 0.5f, center.y - coreSize * 0.5f, coreSize, coreSize);
            if (coreSprite != null) DrawSpriteRect(coreRect, coreSprite, new Color(1f, 1f, 1f, 0.95f));
            else DrawTint(coreRect, _sparkTex, new Color(1f, 0.90f, 0.60f, 0.95f));

            if (Event.current.type == EventType.Repaint)
            {
                float spin = _starAnimationTime * 5f;
                for (int i = 0; i < 8; i++)
                {
                    float ang = (i * 45f + spin) * Mathf.Deg2Rad;
                    Vector2 p = new Vector2(center.x + Mathf.Cos(ang) * radius, center.y + Mathf.Sin(ang) * radius);
                    DrawTint(new Rect(p.x - 2.5f, p.y - 2.5f, 5f, 5f), _discTex, new Color(1f, 0.88f, 0.55f, 0.75f));
                }
            }
        }

        /// <summary>节点：主体图标 = 主人主超能维度空间图标；阶段只由外环 / 角标区分。</summary>
        private void DrawNode(Vector2 pCenter, float pSize, UnitDimensionSpace pSpace, bool pSelected)
        {
            Color stageColor = StageColor(pSpace.StageEnum);
            if (Event.current.type == EventType.Repaint)
                DrawTint(new Rect(pCenter.x - pSize, pCenter.y - pSize, pSize * 2f, pSize * 2f),
                    _glowTex, Alpha(stageColor, pSelected ? 0.45f : 0.22f));

            DrawStageRing(pCenter, pSize, pSpace.StageEnum);

            Rect iconRect = new Rect(pCenter.x - pSize * 0.42f, pCenter.y - pSize * 0.42f, pSize * 0.84f, pSize * 0.84f);
            DrawSpaceIcon(iconRect, pSpace);

            if (pSelected)
                DrawRingAt(pCenter, pSize * 0.62f, Cosmic.Gold);

            // 阶段角标：节点右上角的小色点（阶段外环之外的补充区分）。
            float badge = Mathf.Max(7f, pSize * 0.16f);
            Rect badgeRect = new Rect(pCenter.x + pSize * 0.42f - badge, pCenter.y - pSize * 0.42f, badge, badge);
            DrawTint(badgeRect, _discTex, stageColor);
        }

        private void DrawNodeLabel(Vector2 pCenter, float pSize, UnitDimensionSpace pSpace, Rect pCanvas)
        {
    string ownerName = DimensionRealmManager.GetOwnerDisplayName(pSpace);
            string stageName = DimensionRealmManager.GetStageName(pSpace);
            string text = ownerName + " · " + stageName;
            GUIStyle nameStyle = DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleCenter);
            Vector2 ts = nameStyle.CalcSize(new GUIContent(text));
            float maxW = Mathf.Max(UIScale.Px(40f), pCanvas.width - UIScale.Px(8f));
            float labelW = Mathf.Clamp(ts.x + UIScale.Px(8f), UIScale.Px(40f), maxW);
            float labelH = Mathf.Max(UIScale.Px(20f), ts.y + UIScale.Px(6f));
            float lx = Mathf.Clamp(pCenter.x - labelW * 0.5f, pCanvas.x + 2f, pCanvas.x + pCanvas.width - labelW - 2f);
            Rect labelRect = new Rect(lx, pCenter.y + pSize * 0.55f + 2f, labelW, labelH);

            bool show = true;
            for (int i = 0; i < _nodeLabelRects.Count; i++)
            {
                if (labelRect.Overlaps(_nodeLabelRects[i])) { show = false; break; }
            }
            if (show)
            {
                GUI.color = pSpace.OwnerId == _selectedOwnerId ? Cosmic.Gold : Cosmic.Text;
                GUI.Label(labelRect, text, nameStyle);
                GUI.color = Color.white;
                _nodeLabelRects.Add(labelRect);
            }
        }

        /// <summary>详情 / 操作页：选中空间的大图标与阶段外环。</summary>
        private void DrawSelectedSpacePortrait(Rect pCanvas)
        {
            UnitDimensionSpace space = CurrentSpace();
            if (space == null)
            {
                GUI.color = Cosmic.Muted;
                GUIStyle hintStyle = DSGUIStylePool.Label(14, FontStyle.Normal, true, TextAnchor.MiddleCenter);
                GUI.Label(new Rect(pCanvas.x + 20f, pCanvas.y + pCanvas.height * 0.35f, pCanvas.width - 40f, Mathf.Clamp(pCanvas.height * 0.15f, 30f, 80f)),
                    UILocalization.Get("dim_window_need_select"), hintStyle);
                GUI.color = Color.white;
                return;
            }

            Vector2 center = pCanvas.center;
    float size = Mathf.Clamp(Mathf.Min(pCanvas.width, pCanvas.height) * 0.30f, 80f, 140f);
            Color stageColor = StageColor(space.StageEnum);
            if (Event.current.type == EventType.Repaint)
                DrawTint(new Rect(center.x - size, center.y - size, size * 2f, size * 2f),
                    _glowTex, Alpha(stageColor, 0.30f));
            DrawStageRing(center, size, space.StageEnum);

            Rect iconRect = new Rect(center.x - size * 0.42f, center.y - size * 0.42f, size * 0.84f, size * 0.84f);
            DrawSpaceIcon(iconRect, space);

            string title = string.Format(UILocalization.Get("dim_space_title_fmt"),
                DimensionRealmManager.GetOwnerDisplayName(space), DimensionRealmManager.GetStageName(space));
            GUIStyle titleStyle = DSGUIStylePool.Label(17, FontStyle.Bold, true, TextAnchor.MiddleCenter);
            Rect titleRect = new Rect(pCanvas.x + 16f, center.y + size * 0.62f, pCanvas.width - 32f, 30f);
            GUI.color = Cosmic.Gold;
            GUI.Label(titleRect, title, titleStyle);
            GUI.color = Color.white;

            GUIStyle descStyle = DSGUIStylePool.Label(12, FontStyle.Normal, false, TextAnchor.MiddleCenter);
            Rect descRect = new Rect(pCanvas.x + 24f, titleRect.yMax + 6f, pCanvas.width - 48f, 60f);
            GUI.color = Cosmic.Muted;
            GUI.Label(descRect, UILocalization.Get(StageDescKey(space)), descStyle);
            GUI.color = Color.white;
        }

        /// <summary>阶段颜色：雏形=暗灰环 / 投影=亮青环 / 固化=金环（双环）。仅用于外环与角标。</summary>
        private static Color StageColor(DimensionSpaceStage pStage)
        {
            switch (pStage)
            {
                case DimensionSpaceStage.Solidified: return new Color(0.95f, 0.78f, 0.40f, 1f);
                case DimensionSpaceStage.Projection: return new Color(0.40f, 0.85f, 1.0f, 0.95f);
                default: return new Color(0.55f, 0.52f, 0.62f, 0.8f);
            }
        }

        private void DrawStageRing(Vector2 pCenter, float pSize, DimensionSpaceStage pStage)
        {
            Color color = StageColor(pStage);
            switch (pStage)
            {
                case DimensionSpaceStage.Solidified:
                    DrawRingAt(pCenter, pSize * 0.58f, Alpha(color, 0.95f));
                    DrawRingAt(pCenter, pSize * 0.48f, Alpha(color, 0.65f));
                    break;
                case DimensionSpaceStage.Projection:
                    DrawRingAt(pCenter, pSize * 0.58f, Alpha(color, 0.90f));
                    break;
                default:
                    DrawRingAt(pCenter, pSize * 0.58f, Alpha(color, 0.55f));
                    break;
            }
        }

        private long HitTestNode(Vector2 p)
        {
            for (int i = 0; i < _nodeHitRects.Count; i++)
            {
                Rect r = new Rect(_nodeHitRects[i].x - 10f, _nodeHitRects[i].y - 10f,
                    _nodeHitRects[i].width + 20f, _nodeHitRects[i].height + 20f);
                if (r.Contains(p)) return _nodeOwnerIds[i];
            }
            return -1;
        }

        private void HandleCanvasInput(Rect area)
        {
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
