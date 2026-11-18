using System;
using UnityEngine;

namespace Code.UI
{
    /// <summary>v0.26.95：IMGUI 滚动视图手机触控滚动通用工具。
    /// 根因：IMGUI ScrollView 靠鼠标拖动事件滚动，触屏上拖动会失效，手机无滚轮时列表/卡片拖不动。
    /// 用法：
    ///   Vector2 sp = GUILayout.BeginScrollView(pos, ...);
    ///   pos = DSTouchScroll.Handle(sp, area);   // area=滚动区（屏幕坐标）
    ///   GUILayout.EndScrollView();
    /// 行为：单指在 area 内拖动时直接调整滚动位置（1:1 跟手，Repaint 阶段单次累加），
    /// 并拦截 MouseDrag 防止 ScrollView 原生拖动叠加；点按（无位移）不影响按钮点击。</summary>
    public static class DSTouchScroll
    {
        public static Vector2 Handle(Vector2 scrollPos, Rect area)
        {
            if (Input.touchCount != 1) return scrollPos;
            Touch t = Input.GetTouch(0);
            if (t.phase != TouchPhase.Moved && t.phase != TouchPhase.Stationary) return scrollPos;
            Vector2 local = new Vector2(t.position.x, Screen.height - t.position.y); // GUI 屏幕坐标（y 向下）
            if (!area.Contains(local)) return scrollPos;
            // 拦截鼠标拖动事件：ScrollView 原生触屏拖动失效场景下手动接管，避免双滚
            if (Event.current.type == EventType.MouseDrag) Event.current.Use();
            // 每帧只在 Repaint 阶段累加一次 delta（OnGUI 的 Layout/事件阶段会重复执行 → 多倍速乱跳）
            if (Event.current.type != EventType.Repaint) return scrollPos;
            // 屏幕坐标：手指上滑 deltaPosition.y<0 → -= 负 → 滚动位置增大 → 内容上移看下方
            scrollPos.y -= t.deltaPosition.y;
            if (scrollPos.y < 0f) scrollPos.y = 0f;
            return scrollPos;
        }
    }
}
