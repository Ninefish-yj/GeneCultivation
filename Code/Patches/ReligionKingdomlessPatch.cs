
using System;
using System.Reflection;
using HarmonyLib;

namespace Code.Patches
{
    [HarmonyPatch(typeof(Religion), nameof(Religion.newReligion))]
    internal static class ReligionKingdomlessPatch
    {
        private static MethodInfo _generateMeta;
        private static MethodInfo _generateName;

        private static bool Prefix(Religion __instance, Actor pActor, WorldTile pTile, bool pAddDefaultTraits)
        {
            if (pActor == null || pActor.kingdom != null) return true;

            try
            {
                var data = __instance.data;
                data.creator_name = pActor.getName();
                data.creator_id = pActor.getID();
                data.creator_species_id = pActor.asset != null ? pActor.asset.id : string.Empty;

                if (pActor.subspecies != null)
                {
                    data.creator_subspecies_name = pActor.subspecies.name;
                    data.creator_subspecies_id = pActor.subspecies.getID();
                }

                data.creator_clan_id = -1L;
                data.creator_clan_name = string.Empty;
                data.creator_kingdom_id = -1L;
                data.creator_kingdom_name = string.Empty;

                if (pActor.city != null)
                {
                    data.creator_city_name = pActor.city.name;
                    data.creator_city_id = pActor.city.getID();
                }

                if (_generateMeta == null)
                    _generateMeta = AccessTools.Method(typeof(Religion), nameof(Religion.generateNewMetaObject), new[] { typeof(bool) });
                if (_generateName == null)
                    _generateName = AccessTools.Method(typeof(Religion), nameof(Religion.generateName), new[] { typeof(Actor) });

                _generateMeta?.Invoke(__instance, new object[] { pAddDefaultTraits });
                _generateName?.Invoke(__instance, new object[] { pActor });

                if (__instance.books != null) __instance.books.setMeta(null, null, __instance);

                pActor.setReligion(__instance);
                Code.Core.Safe.Run("ReligionKingdomlessP", () => { __instance.listUnit(pActor); });

                Code.Core.Safe.Run("ReligionKingdomlessP", () => { Code.Realm.ReligionRecallRite.AttachTo(__instance); });
                Code.Core.DSDebug.Verbose("[创教] 无王国创教成功：" + __instance.name + "（创建者 " + pActor.getName() + "）");
                return false;
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("ReligionKingdomlessP", e);
                return true;
            }
        }
    }
}
