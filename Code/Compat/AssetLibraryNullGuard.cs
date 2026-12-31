
using HarmonyLib;

namespace Code.Compat
{
    [HarmonyPatch]
    public static class AssetLibraryNullGuard
    {
        [HarmonyPatch(typeof(AssetLibrary<ActorAsset>), nameof(AssetLibrary<ActorAsset>.get))]
        [HarmonyPrefix]
        public static bool GetPrefix(string pID, ref ActorAsset __result)
        {
            if (!string.IsNullOrEmpty(pID)) return true;
            __result = null;
            return false;
        }
    }
}