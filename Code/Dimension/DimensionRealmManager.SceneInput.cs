using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private static readonly DimensionSceneBrush _sceneBrush = new DimensionSceneBrush();
        private static readonly DimensionMapRect _outsideMaps = new DimensionMapRect();
        private static readonly HashSet<int> _sceneOccupied = new HashSet<int>();
        private static DimensionSceneTerrainTools _sceneTerrain;
        private static float _nextSceneNotice;

        private static void InstallSceneInput()
        {
            var prefix = new HarmonyMethod(typeof(DimensionRealmManager), nameof(RouteSceneClick))
                { priority = Priority.First };
            var harmony = new Harmony("GeneCultivation.DimensionSceneInput");
            harmony.Patch(AccessTools.Method(typeof(PlayerControl), "clickedStart"), prefix: prefix);
            harmony.Patch(AccessTools.Method(typeof(PlayerControl), "checkClickTouchInspectSelect"),
                postfix: new HarmonyMethod(typeof(DimensionRealmManager), nameof(InspectOutside)));
        }

        internal static void SceneToolUnavailable() => SceneToolNotice("dim_scene_power_unavailable");

        private static void SceneToolNotice(string key)
        {
            if (Time.realtimeSinceStartup < _nextSceneNotice) return;
            _nextSceneNotice = Time.realtimeSinceStartup + 2f;
            WorldTip.showNow(Code.UI.UILocalization.Get(key), false, "top");
        }

        // 首次在维度内用笔时原版 DropsLibrary.linkAssets 已完成。只登记成对的生物群系地表，
        // 不调用会向主世界投放物件、修改单位亚种或改写地块的原版落地回调。
        private static DimensionSceneTerrainTools ReadSceneTerrainTools()
        {
            var tools = new DimensionSceneTerrainTools();
            foreach (var tile in AssetManager.tiles.list)
                if (DimensionSceneBrush.EditableGround(tile.id))
                    tools.RegisterGround(tile.id, tile.increase_to_id, tile.decrease_to_id, tile.ocean);
            foreach (var drop in AssetManager.drops.list)
            {
                if (!drop.id.StartsWith("seeds_", System.StringComparison.Ordinal)) continue;
                var low = drop.cached_drop_type_low;
                var high = drop.cached_drop_type_high;
                if (low == null || high == null || low.id != drop.drop_type_low || high.id != drop.drop_type_high ||
                    string.IsNullOrEmpty(low.biome_id) || low.biome_id != high.biome_id ||
                    !low.can_be_biome || !high.can_be_biome || !low.can_be_removed_with_spade || !high.can_be_removed_with_spade ||
                    !low.allowed_to_be_finger_copied || !high.allowed_to_be_finger_copied) continue;
                tools.RegisterSeed(drop.id, low.id, high.id);
            }
            return tools;
        }

        // 原版 updateControls 已判定按键、镜头拖动和工具。仅在图外接管其后续地块命中。
        private static bool RouteSceneClick(PlayerControl __instance)
        {
            if (_orderedWorlds.Count == 0 || SmoothLoader.isLoading() || _loading != null) return true;
            Vector2 mouse = __instance.getMousePos();
            int x = Mathf.FloorToInt(mouse.x), y = Mathf.FloorToInt(mouse.y);
            bool home = x >= 0 && y >= 0 && x < MapBox.width && y < MapBox.height;
            LiveWorld target = null;
            if (!home)
                foreach (var world in _orderedWorlds)
                    if (world.Bounds.Contains(x, y)) { target = world; break; }
            bool blocked = target != null && (__instance.isBusyWithUI() ||
                Code.UI.InputBlocker.IsMouseOverModWindow() || World.world.isGameplayControlsLocked());
            // null 专指主图，在空隙或窗口起笔也不能拖入任意地图。
            DimensionMapRect hit = home ? null : blocked ? _outsideMaps : target?.Bounds ?? _outsideMaps;
            bool pressed = __instance.first_click || InputHelpers.GetMouseButtonDown(0);
            bool captured = _sceneBrush.Capture(hit, Time.frameCount, pressed);
            if (home && captured) return true;

            // 原版的笔划缓存只能保存主图坐标。离开主图即截断，防止拖回时跨图连线。
            __instance.already_used_power = true;
            __instance._last_click.Set(-1, -1);
            __instance.first_pressed_tile = null;
            __instance.first_pressed_type = null;
            __instance.first_pressed_top_type = null;
            __instance.first_click = false;
            if (captured && target != null && !blocked)
                ApplyScenePower(__instance, target, x - target.Bounds.X, y - target.Bounds.Y, pressed);
            return false; // 维度、空隙和跨图拖动均已处理，禁止原版再次取主图地块。
        }

        private static void ApplyScenePower(PlayerControl control, LiveWorld world, int x, int y, bool pressed)
        {
            GodPower power = World.world.selected_buttons.selectedButton.godPower;
            if (power.requires_premium && !Config.hasPremium)
            {
                ScrollWindow.showWindow("steam");
                return;
            }
            if (power.id == "inspect")
            {
                if (pressed) InspectAt(world, x, y);
                return;
            }
            bool spawn = power.type == PowerActionType.PowerSpawnActor;
            var tools = _sceneTerrain ??= ReadSceneTerrainTools();
            bool seed = power.type == PowerActionType.PowerSpawnSeeds && tools.HasSeed(power.drop_id);
            bool draw = power.type == PowerActionType.PowerDrawTile;
            string paint = draw ? DimensionSceneBrush.DrawTile(power.tile_type) : null;
            if (!spawn && !seed && !(draw && (paint != null || DimensionSceneTerrainTools.Special(power.id))))
            {
                SceneToolUnavailable();
                return;
            }
            if (power.click_interval > 0f)
            {
                if (control._click_timer >= 0f)
                {
                    control._click_timer -= World.world.delta_time;
                    return;
                }
                control._click_timer = power.click_interval;
            }
            _sceneOccupied.Clear();
            foreach (var actor in world.SceneUnits())
                if (actor.health > 0) _sceneOccupied.Add(actor.x + actor.y * world.Grid.Width);
            if (spawn)
            {
                var grid = world.Grid;
                int? landing = DimensionScenePlacement.Landing(grid, x, y, !pressed, _sceneOccupied,
                    (px, py) => SceneCellEditable(world, px, py));
                if (landing.HasValue)
                    DimensionSceneSpawn.Place(world.Map, power, landing.Value % grid.Width,
                        landing.Value / grid.Width, world.Space.Region.TerrainSeed);
                else SceneToolNotice("dim_scene_blocked");
                return;
            }

            string source = world.Grid.Get(x, y);
            string sample = _sceneBrush.BeginTool(power.id, tools.Editable(source) ? source : null);
            if (power.id == "finger")
            {
                if (sample == null)
                {
                    SceneToolNotice("dim_scene_blocked");
                    return;
                }
                paint = sample;
            }
            string tool = seed ? power.drop_id : power.id;
            BrushData brush = Brush.get(string.IsNullOrEmpty(power.force_brush) ? Config.current_brush : power.force_brush);
            foreach (var point in _sceneBrush.Stroke(power.id, x, y, brush.size, brush.continuous && power.draw_lines))
                foreach (var pixel in brush.pos)
                {
                    int px = point.x + pixel.x, py = point.y + pixel.y;
                    if (px < 0 || py < 0 || px >= world.Grid.Width || py >= world.Grid.Height ||
                        _sceneOccupied.Contains(px + py * world.Grid.Width) || !SceneCellEditable(world, px, py) ||
                        !_sceneBrush.FirstStep(px + py * world.Grid.Width)) continue;
                    world.Ecology.Set(px, py, tools.Apply(tool, world.Grid.Get(px, py), paint));
                }
        }

        private static bool SceneCellEditable(LiveWorld world, int x, int y) =>
            (x != world.Space.Region.GateX || y != world.Space.Region.GateY) &&
            (x != world.Space.Region.AnchorX || y != world.Space.Region.AnchorY) &&
            !world.HasBuilding(x, y) && !world.HasProtectedTile(x, y) && _sceneTerrain.Editable(world.Grid.Get(x, y));
    }
}
