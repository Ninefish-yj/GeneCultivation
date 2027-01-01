using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    // WorldLawAsset.toggle 和 getOption 会写活动主图，维度只读写自己的存档选项。
    internal static class DimensionLaws
    {
        internal static PlayerOptionData Option(SavedMap map, WorldLawAsset law)
        {
            var option = map.worldLaws.list.Find(entry => entry.name == law.id);
            if (option == null) throw new InvalidDataException("维度缺少世界法则 " + law.id);
            return option;
        }

        internal static IEnumerable<WorldLawAsset> Supported()
        {
            yield return WorldLawLibrary.world_law_animals_spawn;
            yield return WorldLawLibrary.world_law_animals_babies;
            yield return WorldLawLibrary.world_law_hunger;
            yield return WorldLawLibrary.world_law_old_age;
            yield return WorldLawLibrary.world_law_civ_babies;
            yield return WorldLawLibrary.world_law_civ_limit_population_100;
            yield return WorldLawLibrary.world_law_kingdom_expansion;
            yield return WorldLawLibrary.world_law_civ_army;
            yield return WorldLawLibrary.world_law_diplomacy;
        }
    }

    public static partial class DimensionRealmManager
    {
        internal static IEnumerable<(WorldLawAsset law, bool enabled)> LocalLaws(UnitDimensionSpace space)
        {
            if (IsTravelPending || !_liveWorlds.TryGetValue(space, out var world)) yield break;
            foreach (var law in DimensionLaws.Supported())
                yield return (law, DimensionLaws.Option(world.Map, law).boolVal);
        }

        internal static bool ToggleLocalLaw(UnitDimensionSpace space, WorldLawAsset law)
        {
            if (IsTravelPending || !_liveWorlds.TryGetValue(space, out var world))
            {
                NotifyMinor("dim_window_travel_blocked");
                return false;
            }
            world.ToggleLaw(law);
            return true;
        }

        private sealed partial class LiveWorld
        {
            internal void ToggleLaw(WorldLawAsset law)
            {
                var option = DimensionLaws.Option(Map, law);
                option.boolVal = !option.boolVal;
                if (!option.boolVal && law == WorldLawLibrary.world_law_diplomacy)
                    DimensionDiplomacy.StopWars(Map, Map.mapStats.world_time);
                Revision++;
            }
        }
    }
}
