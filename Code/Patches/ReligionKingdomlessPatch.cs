// ============================================================
// 文件: Code/Patches/ReligionKingdomlessPatch.cs
// 职责: 让"无王国"的高阶单位也能创教。
//
// 原版 Religion.newReligion(Actor, WorldTile, bool) 里直接写：
//   data.creator_kingdom_id = pActor.kingdom.getID();   // kingdom 为 null → NullReferenceException
//   data.creator_kingdom_name = pActor.kingdom.name;
// 但宗教数据本身并不要求王国：ReligionData.creator_kingdom_id 默认 -1、creator_kingdom_name 默认空，
// Religion.kingdoms 也是独立的"加入该宗教的王国"列表（可以为空）。
// 所以这里只接管"无王国"这一种情况：自己填 creator_* 字段，再调用原版受保护的
// generateNewMetaObject / generateName，把创建者设为信徒，最后返回 false 跳过原方法。
// 有王国的单位仍走原版逻辑（Prefix 返回 true）。
// ============================================================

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
            // 有王国 / actor 为空：交给原版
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

                // 无王国/无氏族：保持默认空值（-1 / 空串）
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
                    _generateMeta = AccessTools.Method(typeof(Religion), "generateNewMetaObject", new[] { typeof(bool) });
                if (_generateName == null)
                    _generateName = AccessTools.Method(typeof(Religion), "generateName", new[] { typeof(Actor) });

                _generateMeta?.Invoke(__instance, new object[] { pAddDefaultTraits });
                _generateName?.Invoke(__instance, new object[] { pActor });

                if (__instance.books != null) __instance.books.setMeta(null, null, __instance);

                // 绑定创建者：setReligion 会写 actor.data.religion 并让宗教统计刷新
                pActor.setReligion(__instance);
                // 至少一个信徒，避免宗教因"无单位"被原版当作空对象回收
                try { __instance.listUnit(pActor); } catch (Exception) { }

                try { Code.Realm.ReligionRecallRite.AttachTo(__instance); } catch (Exception) { }
                Code.Core.DSDebug.Verbose("[创教] 无王国创教成功：" + __instance.name + "（创建者 " + pActor.getName() + "）");
                return false;
            }
            catch (Exception e)
            {
                // 任何一步失败都回退原版（原版会 NRE，但由调用方的 try/catch 兜住，不会崩游戏）
                Code.Core.DSDebug.Warning("[创教] 无王国创教失败，回退原版: " + e.Message);
                return true;
            }
        }
    }
}
