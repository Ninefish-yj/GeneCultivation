
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Code.Core;

namespace Code.UI
{
    public static class InputBlocker
    {
        private static readonly List<Rect> _windowRects = new List<Rect>(4);
        private static bool _patched = false;
        private static int _lastFrameCount = -1;

        public static int DiagnosticsPatchOk;
        public static int DiagnosticsPatchTotal;
        public static string DiagnosticsSnapshot = "n/a";
        private static float _lastDiagTraceTime;


        public static void EndFrame()
        {
            _windowRects.Clear();
            _lastFrameCount = Time.frameCount;
        }

        public static void ReportWindowRect(Rect windowRect)
        {
            if (Time.frameCount != _lastFrameCount)
            {
                _windowRects.Clear();
                _lastFrameCount = Time.frameCount;
            }
            if (windowRect.width > 0)
                _windowRects.Add(windowRect);
        }

        public static bool IsMouseOverModWindow()
        {
            if (Time.frameCount - _lastFrameCount > 1 && _windowRects.Count > 0)
            {
                _windowRects.Clear();
            }

            Vector3 mousePos = Input.mousePosition;
            float guiY = Screen.height - mousePos.y;
            Vector2 guiMouse = new Vector2(mousePos.x, guiY);

            bool hit = false;
            if (_windowRects.Count > 0)
            {
                for (int i = 0; i < _windowRects.Count; i++)
                {
                    if (_windowRects[i].Contains(guiMouse)) { hit = true; break; }
                }
            }

            string firstRect = _windowRects.Count > 0 ? _windowRects[0].ToString("F0") : "-";
            DiagnosticsSnapshot = $"rects={_windowRects.Count} raw=({mousePos.x:F0},{mousePos.y:F0}) gui=({guiMouse.x:F0},{guiMouse.y:F0}) screen=({Screen.width},{Screen.height}) hit={hit} firstRect={firstRect}";
            if (Time.realtimeSinceStartup - _lastDiagTraceTime > 1f)
            {
                _lastDiagTraceTime = Time.realtimeSinceStartup;
                BootTrace.Write("[InputBlocker] " + DiagnosticsSnapshot);
            }

            return hit;
        }

        public static void Patch()
        {
            if (_patched) return;

            try
            {
                var harmony = new Harmony("GeneCultivation.InputBlocker");
                DiagnosticsPatchTotal = 12;
                DiagnosticsPatchOk = 0;

                if (PatchExplicit(harmony,
                    typeof(PlayerControl), "checkClickTouchInspectSelect",
                    nameof(checkClickTouchInspectSelect_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(MoveCamera), "zoomIn",
                    nameof(MoveCamera_zoomIn_Prefix), isPostfix: false)) DiagnosticsPatchOk++;
                if (PatchExplicit(harmony,
                    typeof(MoveCamera), "zoomOut",
                    nameof(MoveCamera_zoomOut_Prefix), isPostfix: false)) DiagnosticsPatchOk++;
                if (PatchExplicit(harmony,
                    typeof(MoveCamera), "zoomInWheel",
                    nameof(MoveCamera_zoomInWheel_Prefix), isPostfix: false)) DiagnosticsPatchOk++;
                if (PatchExplicit(harmony,
                    typeof(MoveCamera), "zoomOutWheel",
                    nameof(MoveCamera_zoomOutWheel_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(MoveCamera), "updateMouseCameraDrag",
                    nameof(MoveCamera_updateMouseCameraDrag_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(PlayerControl), "canInspectWithRightClick",
                    nameof(PlayerControl_canInspectWithRightClick_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(PlayerControl), "checkSquareMultiSelection",
                    nameof(checkSquareMultiSelection_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(PlayerControl), "tryToMoveSelectedUnits",
                    nameof(tryToMoveSelectedUnits_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(PlayerControl), "checkEmptyClick",
                    nameof(checkEmptyClick_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(PlayerControl), "clickedStart",
                    nameof(PlayerControl_clickedStart_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                if (PatchExplicit(harmony,
                    typeof(PlayerControl), "updateTouch",
                    nameof(PlayerControl_updateTouch_Prefix), isPostfix: false)) DiagnosticsPatchOk++;

                _patched = true;
                BootTrace.Write($"[InputBlocker] 挂载自检 ok={DiagnosticsPatchOk}/{DiagnosticsPatchTotal}");
                DSDebug.Verbose("[GeneCultivation] InputBlocker 已激活（click拦截 + MoveCamera滚轮缩放拦截）");
            }
            catch (System.Exception e)
            {
                BootTrace.Write($"[InputBlocker] Patch 异常: {e.Message}");
                DSDebug.Warning($"[GeneCultivation] InputBlocker Patch失败: {e.Message}");
            }
        }

        private static bool PatchExplicit(Harmony harmony, System.Type targetType, string originalMethodName,
            string patchMethodName, bool isPostfix)
        {
            try
            {
                var original = AccessTools.Method(targetType, originalMethodName);
                if (original == null)
                {
                    DSDebug.Warning($"[GeneCultivation] InputBlocker: 找不到原始方法 {targetType.Name}.{originalMethodName}");
                    BootTrace.Write($"[InputBlocker] 缺原始方法 {targetType.Name}.{originalMethodName}");
                    return false;
                }
                var patchMethod = typeof(InputBlocker).GetMethod(patchMethodName,
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                if (patchMethod == null)
                {
                    DSDebug.Warning($"[GeneCultivation] InputBlocker: 找不到补丁方法 {patchMethodName}");
                    BootTrace.Write($"[InputBlocker] 缺补丁方法 {patchMethodName}");
                    return false;
                }
                if (isPostfix)
                    harmony.Patch(original, postfix: new HarmonyMethod(patchMethod));
                else
                    harmony.Patch(original, prefix: new HarmonyMethod(patchMethod));

                var pi = Harmony.GetPatchInfo(original);
                int prefixCount = pi != null && pi.Prefixes != null ? pi.Prefixes.Count : 0;
                if (prefixCount == 0)
                {
                    DSDebug.Warning($"[GeneCultivation] InputBlocker: {targetType.Name}.{originalMethodName} 前缀未生效");
                    BootTrace.Write($"[InputBlocker] 前缀未生效 {targetType.Name}.{originalMethodName}");
                    return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                DSDebug.Warning($"[GeneCultivation] InputBlocker: {targetType.Name}.{originalMethodName} 注册失败 ({ex.GetType().Name}: {ex.Message})，跳过");
                BootTrace.Write($"[InputBlocker] 注册异常 {targetType.Name}.{originalMethodName}: {ex.Message}");
                return false;
            }
        }


        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerControl), "checkClickTouchInspectSelect")]
        private static bool checkClickTouchInspectSelect_Prefix()
        {
            return !IsMouseOverModWindow();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MoveCamera), "zoomIn")]
        private static bool MoveCamera_zoomIn_Prefix() => !IsMouseOverModWindow() && FxBridge.CameraFree;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MoveCamera), "zoomOut")]
        private static bool MoveCamera_zoomOut_Prefix() => !IsMouseOverModWindow() && FxBridge.CameraFree;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MoveCamera), "zoomInWheel")]
        private static bool MoveCamera_zoomInWheel_Prefix() => !IsMouseOverModWindow() && FxBridge.CameraFree;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MoveCamera), "zoomOutWheel")]
        private static bool MoveCamera_zoomOutWheel_Prefix() => !IsMouseOverModWindow() && FxBridge.CameraFree;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MoveCamera), "updateMouseCameraDrag")]
        private static bool MoveCamera_updateMouseCameraDrag_Prefix() => !IsMouseOverModWindow() && FxBridge.CameraFree;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerControl), "canInspectWithRightClick")]
        private static bool PlayerControl_canInspectWithRightClick_Prefix() => !IsMouseOverModWindow();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerControl), "checkSquareMultiSelection")]
        private static bool checkSquareMultiSelection_Prefix() => !IsMouseOverModWindow();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerControl), "tryToMoveSelectedUnits")]
        private static bool tryToMoveSelectedUnits_Prefix() => !IsMouseOverModWindow();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerControl), "checkEmptyClick")]
        private static bool checkEmptyClick_Prefix() => !IsMouseOverModWindow();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerControl), "clickedStart")]
        private static bool PlayerControl_clickedStart_Prefix() => !IsMouseOverModWindow();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(PlayerControl), "updateTouch")]
        private static bool PlayerControl_updateTouch_Prefix() => !IsMouseOverModWindow();
    }
}


