// ============================================================
// 高阶位特权：飞行 + 环境免疫（v0.26.116）
// 问题：11 阶（登神级）以上仍然不会飞，会溺水、会被岩浆烧。
// 做法：
//   · 飞行：反射调用原版 Actor.setFlying(true)（公开行为里就是这么做的）
//   · 岩浆/火焰/溺水：原版这些伤害走 getHit 且 attacker 为 null，
//     在 GetHit_Prefix 里把 11 阶+ 的"无来源伤害"直接归零
//   · 年度兜底：重新置飞 + 清 drowning / burning 状态
// ============================================================

using System.Reflection;
using Code.Data;

namespace Code.Realm
{
    public static class HighTierFlight
    {
        /// <summary>多少阶起获得飞行 + 环境免疫</summary>
        public const int FLIGHT_MIN_TIER = 11;

        private static MethodInfo _setFlying;
        private static bool _setFlyingSearched;

        /// <summary>让单位保持飞行（取不到方法时静默跳过）</summary>
        public static void EnsureFlying(Actor pActor)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return;
                if (CultivationData.GetRealmTier(pActor) < FLIGHT_MIN_TIER) return;
                if (!_setFlyingSearched)
                {
                    _setFlyingSearched = true;
                    _setFlying = typeof(Actor).GetMethod("setFlying",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                }
                if (_setFlying == null) return;
                _setFlying.Invoke(pActor, new object[] { true });
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[高阶飞行] 设置失败: " + e.Message);
            }
        }

        /// <summary>清掉溺水/燃烧类状态（11 阶+）</summary>
        public static void ClearEnvironmentStatuses(Actor pActor)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return;
                if (CultivationData.GetRealmTier(pActor) < FLIGHT_MIN_TIER) return;
                foreach (string statusId in new[] { "drowning", "burning", "on_fire", "burned", "lava" })
                {
                    try
                    {
                        if (pActor.hasStatus(statusId)) pActor.finishStatusEffect(statusId);
                    }
                    catch (System.Exception) { }
                }
            }
            catch (System.Exception) { }
        }

        /// <summary>是否应当免疫"无来源环境伤害"（溺水/岩浆/燃烧等）</summary>
        public static bool ImmuneToEnvironment(Actor pDefender)
        {
            try
            {
                return pDefender != null && pDefender.isAlive()
                    && CultivationData.GetRealmTier(pDefender) >= FLIGHT_MIN_TIER;
            }
            catch (System.Exception) { return false; }
        }
    }
}