
using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
    public static class DSUIScroll
    {
        private static readonly List<bool> _open = new List<bool>();

        public static int Depth => _open.Count;

        public static Vector2 Begin(Vector2 pPos, params GUILayoutOption[] pOptions)
        {
            Vector2 result = GUILayout.BeginScrollView(pPos, pOptions);
            _open.Add(false);
            return result;
        }

        public static Vector2 Begin(Vector2 pPos, GUIStyle pStyle, params GUILayoutOption[] pOptions)
        {
            Vector2 result = GUILayout.BeginScrollView(pPos, pStyle, pOptions);
            _open.Add(false);
            return result;
        }

        public static Vector2 BeginGui(Rect pPosition, Vector2 pScrollPosition, Rect pViewRect)
        {
            Vector2 result = GUI.BeginScrollView(pPosition, pScrollPosition, pViewRect);
            _open.Add(true);
            return result;
        }

        public static void End()
        {
            if (_open.Count == 0) return;
            bool isGui = _open[_open.Count - 1];
            _open.RemoveAt(_open.Count - 1);
            if (isGui) GUI.EndScrollView();
            else GUILayout.EndScrollView();
        }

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