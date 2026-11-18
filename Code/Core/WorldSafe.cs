using System.Collections.Generic;
using UnityEngine;

namespace Code.Core
{
    /// <summary>
    /// 世界安全访问器
    /// 集中封装World.world.units.units_only_alive的安全访问，避免散落null检查
    /// v0.45.37：解决世界未加载时崩溃的问题
    /// </summary>
    public static class WorldSafe
    {
        /// <summary>
        /// 安全获取所有存活单位列表
        /// 三层null检查：World.world / World.world.units / units_only_alive
        /// </summary>
        /// <param name="units">输出：存活单位列表，失败时为null</param>
        /// <returns>成功获取返回true，否则返回false</returns>
        public static bool TryGetAliveUnits(out List<Actor> units)
        {
            units = null;
            try
            {
                var world = World.world;
                if (world == null) return false;

                var wu = world.units;
                if (wu == null) return false;

                units = wu.units_only_alive;
                return units != null;
            }
            catch (System.Exception)
            {
                units = null;
                return false;
            }
        }

        /// <summary>
        /// 安全获取世界对象（MapBox类型）
        /// </summary>
        public static MapBox GetWorld()
        {
            try
            {
                return World.world;
            }
            catch (System.Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 世界是否已加载
        /// </summary>
        public static bool IsWorldLoaded()
        {
            try
            {
                return World.world != null && World.world.units != null;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 安全获取存活单位数量
        /// </summary>
        public static int GetAliveCount()
        {
            if (TryGetAliveUnits(out var units))
            {
                return units.Count;
            }
            return 0;
        }
    }
}
