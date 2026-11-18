// ============================================================
// 文件: PrototypeWindow.Part1.cs
// 职责: PrototypeWindow 机械拆分第 1 部分（v0.48.0）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm.Prototype;

namespace Code.UI
{
    public partial class PrototypeWindow
    {
        #region 树区渲染
        private void DrawTreeArea(Event e, Rect area)
        {
            if (_layout == null) return;

            // ---- 输入：滚轮缩放 / 拖动平移 / 点击选中 ----
            HandleTreeInput(e, area);

            // ---- 网格背景（随 pan 滚动）----
            DrawGrid(area);

            // ---- 连线（父 → 子；当前超能父链金色）----
            DrawEdges(area);

            // ---- v0.19.1 品质进化链线（金色传承：低品叶 → 更高品质上级，高品质节点向外辐射链接低品质）----
            DrawQualityEdges(area);

            // ---- 节点（缩放分级渲染）----
            DrawNodes(area);

            // 未觉醒引导（底部）
            if (PrototypeRegistry.GetForActor(_selectedActor) == null)
            {
                GUI.color = DSUITheme.SecondaryText;
                Code.UI.DSUIText.Draw(new Rect(16f, Screen.height - 60f, Screen.width - 32f, 24f),
                    GetText("proto_awaken_hint", "尚未觉醒超能，觉醒时将根据原版基因定相超能。"), _infoStyle);
                GUI.color = Color.white;
            }
        }

        private void HandleTreeInput(Event e, Rect area)
        {
            // ---- 每帧轮询输入（统一在 Repaint 帧执行一次，避免 Layout/事件帧重复应用）----
            if (e.type == EventType.Repaint)
            {
                HandlePolledInput(area);
            }
            if (Input.touchCount > 0) return;   // 触摸期间 IMGUI 鼠标事件不处理

            if (!area.Contains(e.mousePosition)) return;

            // 拖动平移（左键在空白处 / 中键 / 右键）
            if (e.type == EventType.MouseDown && (e.button == 2 || e.button == 1 || (e.button == 0 && HitTestNode(e.mousePosition) == null)))
            {
                _draging = true;
                _dragStart = e.mousePosition;
                _panStart = _pan;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseDrag && _draging)
            {
                Vector2 delta = e.mousePosition - _dragStart;
                _pan = _panStart + delta;
                e.Use();
                return;
            }
            if (e.type == EventType.MouseUp && _draging)
            {
                _draging = false;
                e.Use();
                return;
            }

            // 左键点击节点 → 选中详情；小类节点（辐射树 v0.18.93）→ 展开/收起超能叶
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                OnNodeTap(HitTestNode(e.mousePosition));
                if (e.type == EventType.MouseDown) e.Use();
            }
        }

        /// <summary>轮询输入：PC 滚轮缩放 + 手机双指捏合缩放 + 单指拖动平移。
        /// 说明：IMGUI 的 ScrollWheel 事件只在存在滚动容器时才派发，全屏自绘树不可靠，
        /// 故改用 Input.mouseScrollDelta 轮询；手机双指缩放此前完全缺失，一并补上。</summary>
        private void HandlePolledInput(Rect area)
        {
            // ---- PC 滚轮缩放（以鼠标为中心）----
            float wheel = Input.mouseScrollDelta.y;
            if (Mathf.Abs(wheel) > 0.0001f)
            {
                Vector2 mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y); // → GUI 坐标
                if (area.Contains(mouse))
                {
                    ApplyZoomAt(mouse, wheel > 0f ? 1.15f : 1f / 1.15f);
                }
            }

            // ---- 手机触摸 ----
            if (Input.touchCount >= 2)
            {
                // 双指捏合缩放（以两指中点为中心）
                Touch t0 = Input.GetTouch(0), t1 = Input.GetTouch(1);
                Vector2 mid = (t0.position + t1.position) * 0.5f;
                mid.y = Screen.height - mid.y; // → GUI 坐标
                if (area.Contains(mid))
                {
                    float d = Vector2.Distance(t0.position, t1.position);
                    if (_prevPinchDist > 0f && Mathf.Abs(d - _prevPinchDist) > 1f)
                    {
                        ApplyZoomAt(mid, d / _prevPinchDist);
                    }
                    _prevPinchDist = d;
                }
                else _prevPinchDist = 0f;
            }
            else if (Input.touchCount == 1)
            {
                // 单指拖动平移；Began 时若命中节点则选中详情
                _prevPinchDist = 0f;
                Touch t0 = Input.GetTouch(0);
                Vector2 p = t0.position;
                p.y = Screen.height - p.y; // → GUI 坐标
                if (!area.Contains(p)) return;
                if (t0.phase == TouchPhase.Began)
                {
                    var hit = HitTestNode(p);
                    if (hit != null) { OnNodeTap(hit); _draging = false; }
                    else { _draging = true; _dragStart = p; _panStart = _pan; }
                }
                else if (t0.phase == TouchPhase.Moved && _draging)
                {
                    _pan = _panStart + (p - _dragStart);
                }
                else if (t0.phase == TouchPhase.Ended || t0.phase == TouchPhase.Canceled)
                {
                    _draging = false;
                }
            }
            else _prevPinchDist = 0f;
        }

        /// <summary>以 anchor 为锚点缩放（anchor 为 GUI 屏幕坐标）</summary>
        private void ApplyZoomAt(Vector2 anchor, float factor)
        {
            float before = _zoom;
            _zoom = Mathf.Clamp(_zoom * factor, ZOOM_MIN, ZOOM_MAX);
            if (Mathf.Abs(_zoom - before) > 0.0001f)
            {
                _pan = anchor + (_pan - anchor) * (_zoom / before);
            }
        }

        private ProtoTreeNode HitTestNode(Vector2 screenPos)
        {
            if (_layout == null) return null;
            string activeId = GetActiveProtoId();
            foreach (var node in _layout.Nodes)
            {
                if (!IsNodeVisibleInPathMode(node, activeId)) continue;   // v0.45.12：路径模式下只检测可见节点
                Rect r = NodeScreenRect(node, activeId);
                if (r.Contains(screenPos)) return node;
            }
            return null;
        }

        // ============================================================
        // v0.18.93 辐射树 · 展开交互（单一职责：小类展开/收起 + 可见性过滤 + Fit 包围盒）
        // ============================================================

        /// <summary>节点是否可见：根/系/小类恒可见；超能叶仅在其所属小类展开时可见（路径模式链上叶恒显）</summary>
        private bool IsNodeVisible(ProtoTreeNode node)
        {
            // v0.45.31：全部显示模式下，分类节点默认收起，点击展开超能叶
            // 路径模式下：链上节点恒显，手动展开的分类也显示
            if (_pathMode)
            {
                string activeId = GetActiveProtoId();
                return IsNodeVisibleInPathMode(node, activeId);
            }
            // 全部显示模式：根/系/小类恒可见，超能叶仅在其所属小类展开时可见
            if (node.Level <= 1) return true;
            // 超能叶：检查其父节点（小类）是否展开
            var parent = _layout.GetNode(node.ParentId);
            return parent != null && _expandedNodes.Contains(parent.Id);
        }

        /// <summary>节点点击：小类双击展开/收起，超能叶双击切换（单击只选中看详情）</summary>
        private void OnNodeTap(ProtoTreeNode hit)
        {
            if (hit == null) return;
            _focusNodeId = hit.Id;

            // v0.47.1：统一双击检测——0.3秒内点同一个节点才算双击
            float now = Time.realtimeSinceStartup;
            bool isDoubleClick = (_lastClickNodeId == hit.Id && now - _lastClickTime < 0.3f);
            _lastClickNodeId = hit.Id;
            _lastClickTime = now;

            if (hit.Level == 0 || hit.Level == 1)
            {
                // v0.45.15：全部显示模式下分类节点=双击展开/收起；路径模式下只选中看详情
                if (!_pathMode && isDoubleClick)
                {
                    if (_expandedNodes.Contains(hit.Id))
                        _expandedNodes.Remove(hit.Id);
                    else
                        _expandedNodes.Add(hit.Id);
                    // 重置，避免连续三次点击变成两次双击
                    _lastClickNodeId = null;
                }
            }
            else if (hit.Level == 2)
            {
                // v0.47.1：双击超能叶才给选中单位切换当前超能（避免误触）
                if (isDoubleClick && _selectedActor != null)
                {
                    try
                    {
                        Code.Realm.Prototype.PrototypeRegistry.SetForActor(_selectedActor, hit.Id);
                        DSDebug.Verbose($"异能树：给单位切换当前超能 = {hit.Id}");
                        // 重置，避免连续三次点击变成两次双击
                        _lastClickNodeId = null;
                    }
                    catch (System.Exception e)
                    {
                        DSDebug.Warning($"异能树切换超能失败: {e.Message}");
                    }
                }
            }
        }

        /// <summary>可见层包围盒（根+系+小类+已展开小类的超能叶）</summary>
        private Rect ComputeVisibleBounds()
        {
            if (_layout == null || _layout.Nodes.Count == 0) return _layout != null ? _layout.Bounds : new Rect(0, 0, 1, 1);
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var n in _layout.Nodes)
            {
                if (!IsNodeVisible(n)) continue;
                x0 = Mathf.Min(x0, n.X); y0 = Mathf.Min(y0, n.Y);
                x1 = Mathf.Max(x1, n.X + n.W); y1 = Mathf.Max(y1, n.Y + n.H);
            }
            return Rect.MinMaxRect(x0 - 40f, y0 - 40f, x1 + 40f, y1 + 40f);
        }

        /// <summary>指定小类局部包围盒（小类节点 + 其全部超能叶）</summary>
        private Rect ComputeSubLocalBounds(string subId)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var n in _layout.Nodes)
            {
                if (n.Id != subId && !(n.Level == 2 && n.ParentId == subId)) continue;
                x0 = Mathf.Min(x0, n.X); y0 = Mathf.Min(y0, n.Y);
                x1 = Mathf.Max(x1, n.X + n.W); y1 = Mathf.Max(y1, n.Y + n.H);
            }
            return x0 > 1e9f ? ComputeVisibleBounds() : Rect.MinMaxRect(x0 - 60f, y0 - 60f, x1 + 60f, y1 + 60f);
        }

        /// <summary>当前选中单位已觉醒的超能 Id（无则 null）</summary>
        private string GetActiveProtoId()
        {
            var proto = PrototypeRegistry.GetForActor(_selectedActor);
            return proto != null ? proto.Id : null;
        }

        /// <summary>世界坐标 → 屏幕矩形</summary>
        private Rect ScreenRect(ProtoTreeNode node)
        {
            return new Rect(node.X * _zoom + _pan.x, node.Y * _zoom + _pan.y,
                node.W * _zoom, node.H * _zoom);
        }

        private void DrawGrid(Rect area)
        {
            float pitch = 40f * Mathf.Max(0.6f, _zoom);
            if (pitch < 6f) return;
            GUI.color = new Color(0.10f, 0.14f, 0.20f, 0.35f);
            for (float x = _pan.x % pitch; x < area.width; x += pitch)
                GUI.DrawTexture(new Rect(x, area.y, 1f, area.height), Texture2D.whiteTexture);
            for (float y = _pan.y % pitch; y < area.y + area.height; y += pitch)
                GUI.DrawTexture(new Rect(0f, y, area.width, 1f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawEdges(Rect area)
        {
            var proto = PrototypeRegistry.GetForActor(_selectedActor);
            string activeId = proto != null ? proto.Id : null;

            foreach (var node in _layout.Nodes)
            {
                if (!IsNodeVisible(node)) continue;   // v0.18.93：折叠的超能叶不画连线
                if (string.IsNullOrEmpty(node.ParentId)) continue;   // 根节点无父，不画入线
                if (!IsNodeVisibleInPathMode(node, activeId)) continue;   // v0.45.12：路径模式：链上节点+手动展开的分类
                var parent = _layout.GetNode(node.ParentId);
                if (parent == null) continue;
                Rect pr = NodeScreenRect(parent, activeId);
                Rect nr = NodeScreenRect(node, activeId);
                // v0.18.94 圆形节点：端点裁剪到圆边缘，沿中心连线方向
                // （全树模式=径向连线，路径模式=垂直连线，均自然贴合圆形节点）
                Vector2 fromC = pr.center, toC = nr.center;
                Vector2 dir = toC - fromC;
                float len = dir.magnitude;
                if (len < 0.001f) continue;
                dir /= len;
                Vector2 from = fromC + dir * (pr.width * 0.5f);
                Vector2 to = toC - dir * (nr.width * 0.5f);
                // 当前超能所在路径高亮发光（双层：晕+实线）
                bool activeEdge = IsOnActiveChain(node, activeId);
                Color c = activeEdge ? DSUITheme.AccentGold : DSUITheme.BorderDark;
                float t = activeEdge ? 3f : LINE_THICK;
                if (activeEdge)
                {
                    DrawLine(from, to, new Color(c.r, c.g, c.b, 0.26f), t + 4f);   // 外层发光晕
                    DrawLine(from, to, c, t);                                       // 内层实线
                }
                else
                {
                    DrawLine(from, to, c, t);
                }
            }
        }

        /// <summary>v0.19.1 品质进化链线：同家族超能按品质递进串联（低品叶 → 高品上级）。
        /// 大众认知"进阶/传承"意象=金色；高品端亮、低品端暗，体现品质梯度。
        /// 仅当链两端超能叶都可见（小类展开）时画，折叠时自动隐藏。</summary>
        private void DrawQualityEdges(Rect area)
        {
            if (_layout.QualityEdges.Count == 0) return;
            foreach (var edge in _layout.QualityEdges)
            {
                if (edge == null || string.IsNullOrEmpty(edge.LowId) || string.IsNullOrEmpty(edge.HighId)) continue;
                var low = _layout.GetNode(edge.LowId);
                var high = _layout.GetNode(edge.HighId);
                if (low == null || high == null) continue;
                if (!IsNodeVisible(low) || !IsNodeVisible(high)) continue;   // 折叠的超能叶不画
                if (_pathMode) continue;   // 仅路径模式：只保留层级链路，避免进化链干扰定位

                Rect lr = NodeScreenRect(low, null);
                Rect hr = NodeScreenRect(high, null);
                Vector2 fromC = lr.center, toC = hr.center;
                Vector2 dir = toC - fromC;
                float len = dir.magnitude;
                if (len < 0.001f) continue;
                dir /= len;
                Vector2 from = fromC + dir * (lr.width * 0.5f);
                Vector2 to = toC - dir * (hr.width * 0.5f);

                // 低品端暗金 → 高品端亮金（品质梯度）；双色分段绘制
                Color dim = new Color(0.85f, 0.70f, 0.30f, 0.22f);
                Color bright = new Color(1.00f, 0.85f, 0.40f, 0.55f);
                // 靠近低品端 60%：暗金；靠近高品端 40%：亮金（渐变感，单段近似）
                Vector2 split = from + (to - from) * 0.6f;
                DrawLine(from, split, dim, 2f);
                DrawLine(split, to, bright, 2.5f);
            }
        }

        private bool IsOnActiveChain(ProtoTreeNode node, string activeId)
        {
            if (string.IsNullOrEmpty(activeId)) return false;
            // 从当前超能沿父链向上爬：node 是 activeId 的祖先或自己 → 在链路上
            var cur = _layout.GetNode(activeId);
            while (cur != null)
            {
                if (cur.Id == node.Id) return true;
                cur = _layout.GetNode(cur.ParentId);
            }
            return false;
        }

        // v0.45.12：路径模式下节点可见性判断——在链上，或祖先节点被手动展开
        private bool IsNodeVisibleInPathMode(ProtoTreeNode node, string activeId)
        {
            // v0.45.31：全部显示模式下，分类节点默认收起，点击展开超能叶
            if (!_pathMode)
            {
                // 根/系/小类恒可见
                if (node.Level <= 1) return true;
                // 超能叶：检查其父节点（小类）是否展开
                var parent = _layout.GetNode(node.ParentId);
                return parent != null && _expandedNodes.Contains(parent.Id);
            }
            if (string.IsNullOrEmpty(activeId)) return true;
            // v0.47.1：路径模式纯净模式——只显示当前链上节点，忽略手动展开状态
            // 之前路径模式会受全部显示模式的展开状态影响，导致乱显示其他节点
            return IsOnActiveChain(node, activeId);
        }

        /// <summary>仅路径模式：链上节点紧凑重排（根在下→叶在上，同 x 居中堆叠），连线自然变短</summary>
        private void EnsureChainLayout(string activeId)
        {
            if (_chainCacheKey == activeId && _chainPos.Count > 0) return;
            _chainCacheKey = activeId;
            _chainPos.Clear();
            _chainMaxW = 0f; _chainMaxH = 0f;
            if (_layout == null || string.IsNullOrEmpty(activeId)) return;

            // 收集链上节点，按 Level 升序（根 Level0 在底部 → 超能叶 Level2 在顶部）
            var nodes = new List<ProtoTreeNode>();
            foreach (var n in _layout.Nodes)
                if (IsOnActiveChain(n, activeId)) nodes.Add(n);
            nodes.Sort((a, b) => a.Level.CompareTo(b.Level));

            float maxW = 0f;
            foreach (var n in nodes) maxW = Mathf.Max(maxW, n.W);
            const float SPACING = 26f;   // 世界单位纵向间隙（缩放后仍紧凑）
            float curY = 0f;
            foreach (var n in nodes)
            {
                float x = (maxW - n.W) * 0.5f;
                _chainPos[n.Id] = new Vector2(x, curY);
                curY += n.H + SPACING;
            }
            _chainMaxW = maxW;
            _chainMaxH = curY - SPACING;   // 去掉末尾间隙 = 链总高
        }

        /// <summary>节点屏幕矩形：仅路径模式链上节点用紧凑坐标，其余用原布局坐标</summary>
        private Rect NodeScreenRect(ProtoTreeNode node, string activeId)
        {
            if (_pathMode && !string.IsNullOrEmpty(activeId) && IsOnActiveChain(node, activeId))
            {
                EnsureChainLayout(activeId);
                if (_chainPos.TryGetValue(node.Id, out Vector2 p))
                    return new Rect(p.x * _zoom + _pan.x, p.y * _zoom + _pan.y, node.W * _zoom, node.H * _zoom);
            }
            return ScreenRect(node);
        }

        /// <summary>聚焦当前超能链路（含根，Fit 到链路包围盒）</summary>
        private void FocusChain(string activeId)
        {
            if (_layout == null || string.IsNullOrEmpty(activeId)) return;
            Rect b = GetChainBounds(activeId);
            FitToRect(b);
        }

        /// <summary>当前超能链路的节点包围盒（超能叶→小类→系→根，含边距）；仅路径模式=紧凑链包围盒</summary>
        private Rect GetChainBounds(string activeId)
        {
            if (_pathMode && !string.IsNullOrEmpty(activeId))
            {
                EnsureChainLayout(activeId);
                if (_chainPos.Count > 0)
                    return new Rect(-60f, -60f, _chainMaxW + 120f, _chainMaxH + 120f);
            }
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var n in _layout.Nodes)
            {
                if (!IsOnActiveChain(n, activeId)) continue;
                x0 = Mathf.Min(x0, n.X); y0 = Mathf.Min(y0, n.Y);
                x1 = Mathf.Max(x1, n.X + n.W); y1 = Mathf.Max(y1, n.Y + n.H);
            }
            if (x0 > 1e9f) return _layout.Bounds;
            return Rect.MinMaxRect(x0 - 60f, y0 - 60f, x1 + 60f, y1 + 60f);
        }

        private void DrawNodes(Rect area)
        {
            var proto = PrototypeRegistry.GetForActor(_selectedActor);
            string activeId = proto != null ? proto.Id : null;

            foreach (var node in _layout.Nodes)
            {
                if (!IsNodeVisible(node)) continue;   // v0.18.93：折叠的超能叶不画
                if (!IsNodeVisibleInPathMode(node, activeId)) continue;   // v0.45.12：路径模式：链上节点+手动展开的分类
                Rect r = NodeScreenRect(node, activeId);
                if (r.xMax < -20f || r.yMax < -20f || r.x > area.width + 20f || r.y > area.height + 20f) continue; // 视口裁剪

                bool isActive = node.Id == activeId;
                bool onActiveChain = !isActive && node.Level != -1 && IsOnActiveChain(node, activeId);
                // v0.19.1 超能叶外圈按品质色（F灰→SSS金橙，品质分层直观可见）；根/系/小类保持大类色
                Color mainColor = isActive ? DSUITheme.AccentGold
                    : (node.Level == 2 && node.Def != null
                        ? ProtoTreeLayoutBuilder.GetQualityColor(PrototypeEvolution.GetTier(node.Def))
                        : node.Color);

                // ---- v0.18.94 圆形节点：外圈彩环 → 内圆深底 → 居中文字 → (叶)底部标签色点 ----
                float d = r.width;   // 圆形节点 W=H=直径
                // 路径发光：当前超能链路的中间节点外扩金晕
                if (onActiveChain)
                {
                    GUI.color = new Color(0.95f, 0.85f, 0.55f, 0.28f);
                    GUI.DrawTexture(new Rect(r.x - d * 0.09f, r.y - d * 0.09f, d * 1.18f, d * 1.18f), _nodeCircleTex);
                }
                // 外圈（大类色/金色）
                GUI.color = mainColor;
                GUI.DrawTexture(r, _nodeCircleTex);
                // 内圆深底（形成彩环）
                float inner = d * 0.84f;
                GUI.color = isActive ? new Color(0.36f, 0.32f, 0.18f, 0.98f) : new Color(0.15f, 0.16f, 0.21f, 0.95f);
                GUI.DrawTexture(new Rect(r.x + (d - inner) * 0.5f, r.y + (d - inner) * 0.5f, inner, inner), _nodeCircleTex);
                GUI.color = Color.white;

                // 缩放分级：根/系/小类 >=0.10 显名；超能叶 >=0.35 显名；叶标签色点 >=0.45
                bool showName = node.Level == 2 ? _zoom >= 0.35f : _zoom >= 0.10f;
                if (showName)
                {
                    GUIStyle nameStyle = node.Level == 2 ? _leafStyle : (node.Level == 1 ? _subStyle : (node.Level == 0 ? _nodeStyle : _rootStyle));
                    nameStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt((node.Level == 2 ? 11 : node.Level == 1 ? 12 : node.Level == 0 ? 14 : 18) * _zoom), 8, 22);
                    GUI.color = isActive ? DSUITheme.AccentGold : DSUITheme.BodyText;
                    GUI.Label(r, node.Name, nameStyle);   // 居中（样式 MiddleCenter）
                    GUI.color = Color.white;

                    // 超能叶：圆外正下方两个标签色点（主/副，不占圆内空间）
                    if (node.Level == 2 && node.Def != null && _zoom >= 0.45f)
                    {
                        float dot = Mathf.Max(6f, d * 0.24f);
                        float gap = dot + 4f;
                        float by = r.yMax + 2f;
                        float startX = r.center.x - gap;
                        GUI.color = GetTagColor(node.Def.MainTag);
                        GUI.DrawTexture(new Rect(startX, by, dot, dot), _circleTex);
                        GUI.color = GetTagColor(node.Def.SubTag);
                        GUI.DrawTexture(new Rect(startX + gap, by, dot, dot), _circleTex);
                        GUI.color = Color.white;
                    }
                }

                // 当前超能：右上角金色小圆角标；非激活高品阶超能：右上角金色小星圆点
                if (isActive)
                {
                    float dot = Mathf.Max(5f, 7f * _zoom);
                    GUI.color = new Color(1f, 0.85f, 0.35f, 1f);
                    GUI.DrawTexture(new Rect(r.xMax - dot - 1f, r.y - dot * 0.6f + 1f, dot, dot), _circleTex);
                    GUI.color = Color.white;
                }
                else if (node.Level == 2 && node.Def != null && PrototypeEvolution.GetTier(node.Def) >= 5 && _zoom >= 0.28f)
                {
                    float dot = Mathf.Max(5f, 7f * _zoom);
                    GUI.color = new Color(1f, 0.85f, 0.35f, 0.75f);
                    GUI.DrawTexture(new Rect(r.xMax - dot - 1f, r.y - dot * 0.6f + 1f, dot, dot), _circleTex);
                    GUI.color = Color.white;
                }
            }
        }
        #endregion
    }
}
