
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace Code.UI
{
    [HarmonyPatch]
    public static class FavoritesDedupPatch
    {
        public static bool Prepare()
        {
            return AccessTools.Method(typeof(WindowFavorites), "getObjects", System.Type.EmptyTypes) != null;
        }

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(WindowFavorites), "getObjects", System.Type.EmptyTypes);
        }

        private static void Postfix(WindowFavorites __instance, ref List<Actor> __result)
        {
            if (__result == null || __result.Count <= 1) return;
            try
            {
                var seen = new HashSet<string>();
                var deduped = new List<Actor>();
                foreach (var actor in __result)
                {
                    if (actor == null)
                    {
                        deduped.Add(actor);
                        continue;
                    }
                    string name = actor.getName();
                    if (string.IsNullOrEmpty(name))
                    {
                        deduped.Add(actor);
                        continue;
                    }
                    if (seen.Add(name)) deduped.Add(actor);
                }
                if (deduped.Count != __result.Count)
                {
                    __result = deduped;
                    Traverse.Create(__instance).Field("_temp_list_actor").SetValue(deduped);
                }
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 收藏夹去重失败: " + e.Message);
            }
        }
    }
}
