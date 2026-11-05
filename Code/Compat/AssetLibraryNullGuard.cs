// ============================================================
// 防崩溃补丁（v0.28.65）
// 现场崩溃栈：
//   AssetLibrary`1.get(null) → ArgumentNullException("key")
//   ← Kingdom.getFounderSpecies ← getActorAsset ← getElementBackground
//   ← ArmyBanner.setupBanner（选中单位时刷出）
// 原因：某些王国（例如模组创建的野生虫群王国）的 original_actor_asset 为空，
//       get() 直接拿 null 查字典就抛异常。
// 处理：给 AssetLibrary<ActorAsset>.get 加前缀守卫，空 key 直接返回 null。
// 只兜底空值，不改变任何正常查询行为。
// ============================================================

using HarmonyLib;

namespace Code.Compat
{
    [HarmonyPatch]
    public static class AssetLibraryNullGuard
    {
        [HarmonyPatch(typeof(AssetLibrary<ActorAsset>), "get")]
        [HarmonyPrefix]
        public static bool GetPrefix(string pID, ref ActorAsset __result)
        {
            if (!string.IsNullOrEmpty(pID)) return true;
            __result = null;
            return false;
        }
    }
}