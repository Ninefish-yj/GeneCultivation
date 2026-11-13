// ============================================================
// 滚动视图裁剪平衡守卫（v0.26.115）
// 问题：任何窗口在 BeginScrollView 与 EndScrollView 之间抛异常（NRE 等），
// End 被跳过 → Unity 每帧报 "You are pushing more GUIClips than you are popping"，
// 布局组失衡还会连带后面的面板不渲染。
// 做法：Begin/End 走统一入口并记录类型（GUILayout / GUI），窗口异常时 CloseAll() 兜底关光。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
    public static class DSUIScroll
    {
        /// <summary>true = GUI(立即模式)；false = GUILayout</summary>
        private static readonly List<bool> _open = new List<bool>();

        /// <summary>当前还开着的滚动层数（调试用）</summary>
        public static int Depth => _open.Count;

        /// <summary>打开 GUILayout 滚动（替代 GUILayout.BeginScrollView）</summary>
        public static Vector2 Begin(Vector2 pPos, params GUILayoutOption[] pOptions)
        {
            Vector2 result = GUILayout.BeginScrollView(pPos, pOptions);
            _open.Add(false);
            return result;
        }

        /// <summary>带样式重载</summary>
        public static Vector2 Begin(Vector2 pPos, GUIStyle pStyle, params GUILayoutOption[] pOptions)
        {
            Vector2 result = GUILayout.BeginScrollView(pPos, pStyle, pOptions);
            _open.Add(false);
            return result;
        }

        /// <summary>打开 GUI 立即模式滚动（替代 GUI.BeginScrollView）</summary>
        public static Vector2 BeginGui(Rect pPosition, Vector2 pScrollPosition, Rect pViewRect)
        {
            Vector2 result = GUI.BeginScrollView(pPosition, pScrollPosition, pViewRect);
            _open.Add(true);
            return result;
        }

        /// <summary>关闭最近打开的一层（替代 EndScrollView）</summary>
        public static void End()
        {
            if (_open.Count == 0) return;
            bool isGui = _open[_open.Count - 1];
            _open.RemoveAt(_open.Count - 1);
            if (isGui) GUI.EndScrollView();
            else GUILayout.EndScrollView();
        }

        /// <summary>异常兜底：把这一帧仍开着的滚动全部关掉，保证 GUIClip 平衡</summary>
        public static void CloseAll()
        {
            while (_open.Count > 0)
            {
                bool isGui = _open[_open.Count - 1];
                _open.RemoveAt(_open.Count - 1);
                try
                {
                    if (isGui) GUI.EndScrollView();
                    else GUILayout.EndScrollView();
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
        }
    }
}