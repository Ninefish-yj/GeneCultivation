using System.Collections.Generic;
using UnityEngine;
using Code.UI;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        // 原版短按已排除拖动、长按和界面命中。原版在图外没有 WorldTile，直接结束检查。
        private static void InspectOutside(PlayerControl __instance, bool __result)
        {
            if (!__result || _orderedWorlds.Count == 0 || World.world.isAnyPowerSelected() ||
                !InputHelpers.GetMouseButtonUp(0) || __instance.isBusyWithUI() ||
                InputBlocker.IsMouseOverModWindow() || IsTravelPending || SmoothLoader.isLoading()) return;
            Vector2 mouse = __instance.getMousePos();
            int x = Mathf.FloorToInt(mouse.x), y = Mathf.FloorToInt(mouse.y);
            foreach (var world in _orderedWorlds)
                if (world.Bounds.Contains(x, y))
                {
                    InspectAt(world, x - world.Bounds.X, y - world.Bounds.Y);
                    return;
                }
        }

        private static void InspectAt(LiveWorld world, int x, int y)
        {
            foreach (var other in _orderedWorlds)
                if (other != world) other.Orders.Selected = null;

            // 快捷通行只使用明确选中的本图成员，禁止根据另一张图的同号单位发起旅行。
            if (HotkeyLibrary.isHoldingAlt())
            {
                Actor traveler = SelectedUnit.unit;
                if (IsVisiting || traveler == null ||
                    !EnterSpace(world.Space.OwnerId, traveler.getID()))
                    WorldTip.showNow(UILocalization.Get("dim_window_travel_blocked"), false, "top");
                return;
            }

            int units = 0;
            ActorData hit = null, selected = null;
            foreach (var unit in world.SceneUnits())
            {
                if (unit.health <= 0 || unit.transportID > 0) continue;
                units++;
                if (unit.id == world.Orders.Selected) selected = unit;
                if (unit.x == x && unit.y == y) hit = unit;
            }
            if (hit != null)
            {
                bool hostile = hit.id < 0 ? world.Space.Passages.Find(-hit.id).IsRaid :
                    DimensionInvaderRules.IsTemporary(hit);
                world.Orders.Selected = hostile ? (long?)null : hit.id;
                string name = string.IsNullOrEmpty(hit.name) ?
                    LocalizedTextManager.getText(AssetManager.actor_library.get(hit.asset_id).getLocaleID()) : hit.name;
                WorldTip.showNow(string.Format(UILocalization.Get(hostile ? "dim_raid_unit" : "dim_scene_unit"), name, hit.health, hit.level),
                    false, "top", 4f, "#83E3DD");
                return;
            }

            if (selected != null)
            {
                var asset = AssetManager.actor_library.get(selected.asset_id);
                if (asset.is_boat || asset.flying || asset.force_ocean_creature ||
                    asset.getStatsForOverview()["speed"] <= 0 ||
                    !world.Orders.Route(selected.id, world.Grid, selected.x, selected.y, x, y, world.Blocked))
                {
                    WorldTip.showNow(UILocalization.Get("dim_scene_blocked"), false, "top");
                    return;
                }
                world.Orders.Selected = null;
                WorldTip.showNow(string.Format(UILocalization.Get("dim_scene_move"), x, y), false, "top");
                return;
            }
            world.Orders.Selected = null;
            var country = DimensionDiplomacy.CountryAt(world.Map, x, y);
            if (country != null)
            {
                WorldTip.showNow(CountrySummary(world.Map, country), false, "top", 5f, "#83E3DD");
                return;
            }
            // 存档地图名含创建时的语言和主人。按当前归属和语言生成提示，统计口径与场景绘制一致。
            int buildings = 0;
            foreach (var building in world.Map.buildings)
                if (building.state != BuildingState.Removed) buildings++;
            WorldTip.showNow(string.Format(UILocalization.Get("dim_scene_overview"),
                GetOwnerDisplayName(world.Space), units, buildings), false, "top");
        }

        private static string CountrySummary(SavedMap map, KingdomData country)
        {
            string text = string.Format(UILocalization.Get("dim_scene_country"), country.name);
            if (country.allianceID > 0)
            {
                var alliance = map.alliances.Find(a => a.id == country.allianceID);
                if (alliance != null && alliance.died_time <= 0)
                    text += "\n" + string.Format(UILocalization.Get("dim_scene_alliance"), alliance.name);
            }

            // 阵亡数按战事和阵营统计。即使对面有多个王国，同一场只累计一次。
            var opponents = new HashSet<long>();
            long deaths = 0;
            foreach (var war in map.wars)
            {
                if (!DimensionDiplomacy.Active(war)) continue;
                bool attacking = war.list_attackers.Contains(country.id);
                if (!attacking && !war.list_defenders.Contains(country.id)) continue;
                opponents.UnionWith(attacking ? war.list_defenders : war.list_attackers);
                deaths += attacking ? war.dead_attackers : war.dead_defenders;
            }
            var names = new List<string>(2);
            int count = 0;
            foreach (var other in map.kingdoms)
            {
                if (other.died_time > 0 || !opponents.Contains(other.id)) continue;
                if (count++ < 2) names.Add(other.name);
            }
            if (count == 0) return text + "\n" + UILocalization.Get("dim_scene_peace");
            string enemies = string.Join(" · ", names);
            if (count > names.Count) enemies += " +" + (count - names.Count);
            return text + "\n" + string.Format(UILocalization.Get("dim_scene_war"), enemies, deaths);
        }
    }
}
