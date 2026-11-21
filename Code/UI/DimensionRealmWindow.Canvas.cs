// ============================================================
// 文件: DimensionRealmWindow.Canvas.cs
// 职责: 维度窗中央星盘与空间内单位绘制、相机平移缩放、点击选中
// 说明: 星盘装饰只在 Repaint 阶段绘制；命中检测独立于绘制
// ============================================================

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

            if (Event.current.type == EventType.Repaint)
            {
                DrawAstrolabe(pCanvas);
                HandleCanvasPolledInput(pCanvas);
            }
            if (Input.touchCount == 0) HandleCanvasMouse(Event.current, pCanvas);

            _nameLabelRects.Clear();

            float realmSize = Mathf.Max(1f, DimensionRealmManager.GetRealmSize());
            foreach (var inhabitant in DimensionRealmManager.GetAllInhabitants())
            {
                Rect unitRect = CanvasUnitRect(inhabitant, pCanvas, realmSize);
                Vector2 center = unitRect.center;
                float unitSize = unitRect.width;
                Color unitColor = GetTierColor(inhabitant.RealmTier);
                if (inhabitant.IsOwner) unitColor = new Color(1f, 0.85f, 0.3f);

                DrawStarUnit(center, unitSize, unitColor, inhabitant.IsOwner);

                GUIStyle nameStyle = DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleCenter);
                Vector2 ts = nameStyle.CalcSize(new GUIContent(inhabitant.ActorName));
                float maxW = Mathf.Max(40f, pCanvas.width - 8f);
                float labelW = Mathf.Clamp(ts.x + 8f, 40f, maxW);
                float labelH = Mathf.Max(20f, ts.y + 6f);
                float lx = Mathf.Clamp(center.x - labelW * 0.5f,
                    pCanvas.x + 2f, pCanvas.x + pCanvas.width - labelW - 2f);
                Rect labelRect = new Rect(lx, center.y + unitSize * 0.55f + 2f, labelW, labelH);

                bool showName = true;
                if (!inhabitant.IsOwner && _selectedInhabitantId > 0 && _selectedInhabitantId != inhabitant.ActorId)
                {
                    for (int i = 0; i < _nameLabelRects.Count; i++)
                    {
                        if (labelRect.Overlaps(_nameLabelRects[i])) { showName = false; break; }
                    }
                }
                if (showName)
                {
                    GUI.color = inhabitant.IsOwner ? Cosmic.Gold : Cosmic.Text;
                    GUI.Label(labelRect, inhabitant.ActorName, nameStyle);
                    GUI.color = Color.white;
                    _nameLabelRects.Add(labelRect);
                }
            }

            if (DimensionRealmManager.GetInhabitantCount() == 0)
            {
                GUI.color = Cosmic.Muted;
                string hint = UILocalization.Get("dim_window_no_units");
                GUIStyle hintStyle = DSGUIStylePool.Label(14, FontStyle.Normal, true, TextAnchor.MiddleCenter);
                float hintH = Mathf.Max(80f, DSUIText.Height(hint, hintStyle, pCanvas.width - 40f));
                float hintY = Mathf.Clamp(pCanvas.y + pCanvas.height * 0.30f - hintH * 0.5f,
                    pCanvas.y + 8f, pCanvas.y + pCanvas.height - hintH - 8f);
                GUI.Label(new Rect(pCanvas.x + 20f, hintY, pCanvas.width - 40f, hintH), hint, hintStyle);
                GUI.color = Color.white;
            }
        }

        /// <summary>金色星盘：三层环 + 十二条辐线 + 缓慢旋转的星点 + 中心星芒</summary>
        private void DrawAstrolabe(Rect pCanvas)
        {
            if (_glowTex == null) return;

            Vector2 c = new Vector2(pCanvas.center.x, pCanvas.y + pCanvas.height * 0.45f);
            float r = Mathf.Min(pCanvas.width, pCanvas.height) * 0.40f;
            if (r <= 8f) return;

            DrawTint(new Rect(c.x - r * 1.25f, c.y - r * 1.25f, r * 2.5f, r * 2.5f),
                _glowTex, new Color(0.45f, 0.22f, 0.82f, 0.14f));
            DrawTint(new Rect(c.x - r * 0.95f, c.y - r * 0.95f, r * 1.9f, r * 1.9f),
                _glowTex, new Color(1f, 0.82f, 0.45f, 0.10f));

            DrawRingAt(c, r, new Color(0.91f, 0.78f, 0.47f, 0.55f));
            DrawRingAt(c, r * 0.72f, new Color(0.91f, 0.78f, 0.47f, 0.34f));
            DrawRingAt(c, r * 0.46f, new Color(0.91f, 0.78f, 0.47f, 0.24f));

            for (int i = 0; i < 12; i++)
                DrawSpoke(c, i * 30f, r * 2f, 1f, new Color(0.91f, 0.78f, 0.47f, 0.15f));

            float spin = _starAnimationTime * 5f;
            for (int i = 0; i < 8; i++)
            {
                float ang = (i * 45f + spin) * Mathf.Deg2Rad;
                Vector2 p = new Vector2(c.x + Mathf.Cos(ang) * r, c.y + Mathf.Sin(ang) * r);
                DrawTint(new Rect(p.x - 2.5f, p.y - 2.5f, 5f, 5f), _discTex, new Color(1f, 0.88f, 0.55f, 0.75f));
            }

            DrawTint(new Rect(c.x - r * 0.14f, c.y - r * 0.14f, r * 0.28f, r * 0.28f),
                _sparkTex, new Color(1f, 0.90f, 0.60f, 0.95f));
        }

        /// <summary>空间内单位 = 星点（光晕 + 核心 + 星芒），主人额外套金环</summary>
        private void DrawStarUnit(Vector2 center, float size, Color color, bool isOwner)
        {
            if (Event.current.type != EventType.Repaint) return;

            float glow = size * 1.9f;
            DrawTint(new Rect(center.x - glow * 0.5f, center.y - glow * 0.5f, glow, glow),
                _glowTex, Alpha(color, isOwner ? 0.55f : 0.35f));
            if (isOwner)
                DrawRingAt(center, size * 0.85f, new Color(1f, 0.85f, 0.35f, 0.85f));
            DrawTint(new Rect(center.x - size * 0.34f, center.y - size * 0.34f, size * 0.68f, size * 0.68f),
                _discTex, color);
            DrawTint(new Rect(center.x - size * 0.22f, center.y - size * 0.22f, size * 0.44f, size * 0.44f),
                _sparkTex, new Color(1f, 1f, 1f, 0.92f));
        }

        /// <summary>单位在画布上的矩形（相机映射）：等比缩放 + 平移</summary>
        private Rect CanvasUnitRect(DimensionInhabitant inhabitant, Rect pCanvas, float realmSize)
        {
            float scale = Mathf.Min(pCanvas.width, pCanvas.height) * _camZoom / realmSize;
            float cx = pCanvas.x + pCanvas.width * 0.5f + _camPan.x;
            float cy = pCanvas.y + pCanvas.height * 0.5f + _camPan.y;
            float px = cx + (inhabitant.X - realmSize * 0.5f) * scale;
            float py = cy + (inhabitant.Y - realmSize * 0.5f) * scale;
            float unitSize = (12f + inhabitant.RealmTier * 1.4f) * Mathf.Clamp(_camZoom, 0.5f, 2.5f);
            return new Rect(px - unitSize * 0.5f, py - unitSize * 0.5f, unitSize, unitSize);
        }

        /// <summary>命中检测：返回命中的单位 id（-1 = 未命中）</summary>
        private long HitTestCanvasUnit(Vector2 p)
        {
            float realmSize = Mathf.Max(1f, DimensionRealmManager.GetRealmSize());
            foreach (var inhabitant in DimensionRealmManager.GetAllInhabitants())
            {
                Rect r = CanvasUnitRect(inhabitant, _lastCanvasRect, realmSize);
                Rect rBig = new Rect(r.x - 12f, r.y - 12f, r.width + 24f, r.height + 24f);   // 手机点选吸附
                if (rBig.Contains(p)) return inhabitant.ActorId;
            }
            return -1;
        }

        private void SelectCanvasUnit(long actorId)
        {
            if (actorId < 0) return;
            _selectedInhabitantId = actorId;
            _selectedActor = SystemManagerExtensions.FindActorById(actorId);
        }

        /// <summary>根据境界获取颜色</summary>
        private Color GetTierColor(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.5f, 1f);
            if (tier >= 12) return new Color(1f, 0.7f, 0.3f);
            if (tier >= 10) return new Color(0.8f, 0.3f, 0.3f);
            if (tier >= 7) return new Color(0.3f, 0.6f, 1f);
            if (tier >= 4) return new Color(0.3f, 1f, 0.6f);
            return new Color(0.7f, 0.7f, 0.7f);
        }
        #endregion

        #region 相机输入
        /// <summary>PC 鼠标：空白处拖拽平移；左键点单位 → 选中（不与拖拽冲突）</summary>
        private void HandleCanvasMouse(Event e, Rect area)
        {
            if (e == null) return;
            bool inside = area.Contains(e.mousePosition);

            // 落在信息卡/功能键上时不接管，交给 IMGUI 控件
            if (e.type == EventType.MouseDown && inside && IsPointerOverChrome(e.mousePosition)) return;

            if (e.type == EventType.MouseDown && inside
                && (e.button == 2 || e.button == 1 || (e.button == 0 && HitTestCanvasUnit(e.mousePosition) < 0)))
            {
                _canvasDraging = true;
                _dragStart = e.mousePosition;
                _panStart = _camPan;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseDrag && _canvasDraging)
            {
                _camPan = _panStart + (e.mousePosition - _dragStart);
                e.Use();
                return;
            }
            if (e.type == EventType.MouseUp && _canvasDraging)
            {
                _canvasDraging = false;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseDown && e.button == 0 && inside)
            {
                long hit = HitTestCanvasUnit(e.mousePosition);
                if (hit >= 0)
                {
                    SelectCanvasUnit(hit);
                    e.Use();
                }
            }
        }

        /// <summary>轮询输入（Repaint 一帧一次）：PC 滚轮缩放 + 手机双指捏合 + 单指拖拽平移</summary>
        private void HandleCanvasPolledInput(Rect area)
        {
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.0001f)
            {
                Vector2 mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
                if (area.Contains(mouse) && !IsPointerOverChrome(mouse))
                    ApplyCanvasZoomAt(mouse, wheel > 0f ? 1.15f : 1f / 1.15f);
            }

            if (Input.touchCount >= 2)
            {
                Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
                Vector2 mid = (t0.position + t1.position) * 0.5f;
                mid.y = Screen.height - mid.y;
                if (area.Contains(mid) && !IsPointerOverChrome(mid))
                {
                    float d = Vector2.Distance(t0.position, t1.position);
                    if (_prevPinchDist > 0f && Mathf.Abs(d - _prevPinchDist) > 1f)
                        ApplyCanvasZoomAt(mid, d / _prevPinchDist);
                    _prevPinchDist = d;
                }
                else _prevPinchDist = 0f;
            }
            else if (Input.touchCount == 1)
            {
                _prevPinchDist = 0f;
                Touch t0 = Input.GetTouch(0);
                Vector2 p = t0.position;
                p.y = Screen.height - p.y;
                if (!area.Contains(p)) return;
                if (t0.phase == TouchPhase.Began)
                {
                    if (IsPointerOverChrome(p)) { _canvasDraging = false; return; }
                    long hit = HitTestCanvasUnit(p);
                    if (hit >= 0) { SelectCanvasUnit(hit); _canvasDraging = false; }
                    else { _canvasDraging = true; _dragStart = p; _panStart = _camPan; }
                }
                else if (t0.phase == TouchPhase.Moved && _canvasDraging)
                {
                    _camPan = _panStart + (p - _dragStart);
                }
                else if (t0.phase == TouchPhase.Ended || t0.phase == TouchPhase.Canceled)
                {
                    _canvasDraging = false;
                }
            }
            else _prevPinchDist = 0f;
        }

        /// <summary>以锚点（GUI 屏幕坐标）为中心的缩放</summary>
        private void ApplyCanvasZoomAt(Vector2 anchor, float factor)
        {
            float before = _camZoom;
            _camZoom = Mathf.Clamp(_camZoom * factor, 0.4f, 6f);
            if (Mathf.Abs(_camZoom - before) > 0.0001f)
                _camPan = anchor + (_camPan - anchor) * (_camZoom / before);
        }
        #endregion
    }
}
