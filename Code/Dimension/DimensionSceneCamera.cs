using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace Code.Dimension
{
    /// <summary>放宽原版镜头的移动范围，主世界的尺寸和地块索引保持原值。</summary>
    internal static class DimensionSceneCamera
    {
        private static DimensionCameraBounds _bounds;
        private static float _homeZoom;
        private static bool _installed;
        private static bool Active => _bounds.Extended && _bounds.Width == MapBox.width &&
            _bounds.Height == MapBox.height && !SmoothLoader.isLoading();

        internal static bool CanFocusHome => Config.game_loaded && !SmoothLoader.isLoading() &&
            MoveCamera.instance != null && MapBox.width > 0 && MapBox.height > 0;

        internal static bool CanFocusSpace => CanFocusHome && Active;

        internal static void FocusHome() => Focus(new Rect(0, 0, MapBox.width, MapBox.height));

        internal static void Focus(Rect frame)
        {
            MoveCamera camera = MoveCamera.instance;
            // 停止跟随和拖动惯性，保留选中的单位。正交缩放取能容纳整张地图的视野半高，四边留白。
            MoveCamera.clearFocusUnitOnly();
            camera._move_velocity = Vector2.zero;
            camera.transform.position = new Vector3(frame.center.x, frame.center.y, camera.transform.position.z);
            camera.forceZoom(0.55f * Mathf.Max(frame.height, frame.width / camera.main_camera.aspect));
        }

        internal static void Install()
        {
            if (_installed) return;
            var harmony = new Harmony("GeneCultivation.DimensionSceneCamera");
            harmony.Patch(AccessTools.Method(typeof(MoveCamera), "cameraToBounds"),
                transpiler: new HarmonyMethod(typeof(DimensionSceneCamera), nameof(UseSceneBounds)));
            harmony.Patch(AccessTools.Method(typeof(MoveCamera), "resetZoom"),
                postfix: new HarmonyMethod(typeof(DimensionSceneCamera), nameof(OnZoomReset)));
            harmony.Patch(AccessTools.Method(typeof(ZoneCamera), "getZoneWithinCamera"),
                postfix: new HarmonyMethod(typeof(DimensionSceneCamera), nameof(ClipHomeZone)));
            harmony.Patch(AccessTools.Method(typeof(SavedMap), nameof(SavedMap.create)),
                postfix: new HarmonyMethod(typeof(DimensionSceneCamera), nameof(SaveHomeCamera)));
            _installed = true;
        }

        internal static void SetBounds(int minX, int minY, int maxX, int maxY)
        {
            var next = new DimensionCameraBounds(MapBox.width, MapBox.height, minX, minY, maxX, maxY);
            if (!next.Extended)
            {
                Reset();
                return;
            }
            if (next.MinX == _bounds.MinX && next.MinY == _bounds.MinY &&
                next.MaxX == _bounds.MaxX && next.MaxY == _bounds.MaxY && Active) return;
            MoveCamera camera = MoveCamera.instance;
            if (!_bounds.Extended) _homeZoom = camera.orthographic_size_max;
            _bounds = next;
            ApplyBounds(camera);
        }

        internal static void Reset()
        {
            if (!_bounds.Extended) return;
            bool wasActive = Active;
            _bounds = default;
            MoveCamera camera = MoveCamera.instance;
            if (camera == null) return;
            camera.orthographic_size_max = _homeZoom;
            if (wasActive) ApplyBounds(camera);
        }

        private static void OnZoomReset(MoveCamera __instance)
        {
            // 分辨率变化时原版会按主地图重算上限，加载新档时沿用新档的值。
            _homeZoom = __instance.orthographic_size_max;
            if (Active) ApplyBounds(__instance);
        }

        private static void ApplyBounds(MoveCamera camera)
        {
            float limit = _bounds.ZoomLimit(_homeZoom, camera.main_camera.aspect);
            camera.orthographic_size_max = limit;
            if (camera.getTargetZoom() > limit) camera.setTargetZoom(limit);
            Vector3 p = camera.transform.position;
            if (p.x != ClampX(p.x, 0f, MapBox.width) || p.y != ClampY(p.y, 0f, MapBox.height))
            {
                p.x = MapBox.width * 0.5f;
                p.y = MapBox.height * 0.5f;
                camera.transform.position = p;
            }
        }

        private static float ClampX(float value, float min, float max) =>
            Active ? _bounds.ClampX(value) : Mathf.Clamp(value, min, max);

        private static float ClampY(float value, float min, float max) =>
            Active ? _bounds.ClampY(value) : Mathf.Clamp(value, min, max);

        // 原版 cameraToBounds 分别以 0 和 MapBox.width/height 为界。仅替换对应两次浮点 Clamp，
        // 保留拖动、惯性、Z 坐标和名称刷新顺序，主世界地块始终使用原始宽高。
        private static IEnumerable<CodeInstruction> UseSceneBounds(IEnumerable<CodeInstruction> instructions)
        {
            var width = AccessTools.Field(typeof(MapBox), nameof(MapBox.width));
            var height = AccessTools.Field(typeof(MapBox), nameof(MapBox.height));
            var clamp = AccessTools.Method(typeof(Mathf), nameof(Mathf.Clamp),
                new[] { typeof(float), typeof(float), typeof(float) });
            string axis = null;
            int x = 0, y = 0;
            foreach (CodeInstruction il in instructions)
            {
                if (il.opcode == OpCodes.Ldsfld && (Equals(il.operand, width) || Equals(il.operand, height)))
                {
                    axis = Equals(il.operand, width) ? nameof(ClampX) : nameof(ClampY);
                }
                else if (axis != null && il.opcode == OpCodes.Call && Equals(il.operand, clamp))
                {
                    if (axis == nameof(ClampX)) x++; else y++;
                    il.operand = AccessTools.Method(typeof(DimensionSceneCamera), axis);
                    axis = null;
                }
                yield return il;
            }
            if (x != 1 || y != 1 || axis != null) throw new InvalidOperationException("无法识别原版相机移动边界");
        }

        // 四角都在主图外时，原版会把主图所有区块标记可见。限制取样到最近的主图边缘区块。
        private static void ClipHomeZone(int __0, int __1, float __2, ref TileZone __result)
        {
            if (!Active) return;
            Camera camera = World.world.camera;
            Vector3 center = camera.transform.position;
            if (!_bounds.OutsideHome(center.x, center.y)) return;
            Vector3 p = camera.ViewportToWorldPoint(new Vector3(__0, __1, camera.nearClipPlane));
            var tile = _bounds.HomeTile((int)p.x, (int)p.y + (int)(__2 * 8f));
            __result = World.world.GetTile(tile.x, tile.y).zone;
        }

        // 原版存档即使脱离模组也必须能在主图打开。只改快照，自动保存期间不移动现场镜头。
        private static void SaveHomeCamera(SavedMap __instance)
        {
            if (!Active) return;
            var p = _bounds.SavePosition(__instance.camera_pos_x, __instance.camera_pos_y);
            __instance.camera_pos_x = p.x;
            __instance.camera_pos_y = p.y;
            __instance.camera_zoom = Math.Min(__instance.camera_zoom, _homeZoom);
        }
    }
}
