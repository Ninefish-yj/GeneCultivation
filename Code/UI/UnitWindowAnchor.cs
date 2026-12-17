using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using Code.Core;

namespace Code.UI
{
    /// <summary>
    /// 单位窗口（点单位弹出的那个属性窗口）的定位缓存。
    /// 技巧栏要画进窗口里，就得知道窗口此刻在屏幕上的位置与可见区域：
    /// 窗口是可滚动窗口，所以取 ScrollWindow 的 viewport 四角换算成 IMGUI 坐标，
    /// 而不是取内容层（内容层会超出可视区，越滚越离谱）。
    /// 窗口实例由 <see cref="UnitWindowAnchorPatch"/> 在刷新属性行时捕获。
    /// </summary>
    internal static class UnitWindowAnchor
    {
        private static UnitWindow _window;
        private static ScrollWindow _scroll;
        private static Actor _actor;

        internal static void Capture(UnitWindow pWindow)
        {
            if (pWindow == null) return;
            try
            {
                _window = pWindow;
                _scroll = pWindow.GetComponentInParent<ScrollWindow>();
                _actor = UnitWindowIntegration.GetUnitActor(pWindow);
            }
            catch (Exception ex) { DSDebug.Verbose("[UnitWindowAnchor] capture: " + ex.Message); }
        }

        /// <summary>窗口是否正在显示、且显示的就是这个单位。</summary>
        internal static bool IsShowing(Actor pUnit)
        {
            if (_window == null || _scroll == null) return false;
            try
            {
                if (!_window.gameObject.activeInHierarchy) return false;
                if (!ScrollWindow.isWindowActive()) return false;
                if (_actor != null && pUnit != null && !ReferenceEquals(_actor, pUnit)) return false;
                return true;
            }
            catch (Exception) { return false; }
        }

        /// <summary>窗口可见区域的 IMGUI 矩形（左上原点）；取不到返回 false。</summary>
        internal static bool TryGetRect(out Rect pGui)
        {
            pGui = default;
            if (_window == null || _scroll == null) return false;
            try
            {
                RectTransform viewport = _scroll.transform_viewport;
                if (viewport == null) return false;
                Canvas canvas = viewport.GetComponentInParent<Canvas>();
                Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                    ? canvas.worldCamera
                    : null;
                var corners = new Vector3[4];
                viewport.GetWorldCorners(corners);
                Vector2 bl = RectTransformUtility.WorldToScreenPoint(cam, corners[0]);
                Vector2 tr = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);
                float w = tr.x - bl.x;
                float h = tr.y - bl.y;
                if (w < 40f || h < 40f) return false;
                pGui = new Rect(bl.x, Screen.height - tr.y, w, h);
                return true;
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[UnitWindowAnchor] rect: " + ex.Message);
                return false;
            }
        }

        internal static void Clear()
        {
            _window = null;
            _scroll = null;
            _actor = null;
        }
    }

    /// <summary>单位窗口每次刷新属性行时记下自己是哪一扇窗、显示的是谁。</summary>
    [HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitWindowAnchorPatch
    {
        [HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            UnitWindowAnchor.Capture(__instance);
        }
    }
}