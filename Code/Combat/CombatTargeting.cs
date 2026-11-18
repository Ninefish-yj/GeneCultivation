// ============================================================
// 敌友判定统一入口（v0.28.62）
// 之前的散点判断在 "kingdom 为 null（野生/虫族）" 时会直接放行 → 会打到自己人。
// 这里统一：同王国 / 同族野生单位 = 同阵营；是否允许友伤由配置开关决定。
// ============================================================

namespace Code.Combat
{
    public static class CombatTargeting
    {
        /// <summary>是否同阵营（含"都是野生且同一物种"的情况）</summary>
        public static bool SameSide(Actor pA, Actor pB)
        {
            try
            {
                if (pA == null || pB == null || pA == pB) return true;
                if (pA.kingdom != null && pB.kingdom != null) return !pA.kingdom.isEnemy(pB.kingdom);

                // 至少一方无王国（野生/虫族）：同资产视为同族群，不互伤
                if (pA.asset != null && pB.asset != null && pA.asset.id == pB.asset.id) return true;
                // 双方都无王国且非同族 → 视为敌对
                if (pA.kingdom == null && pB.kingdom == null) return false;
                return false;
            }
            catch (System.Exception) { return false; }
        }

        /// <summary>该次伤害是否允许落到目标身上（友伤开关）</summary>
        public static bool CanDamage(Actor pAttacker, Actor pTarget)
        {
            if (pTarget == null || pAttacker == null) return true;
            if (!SameSide(pAttacker, pTarget)) return true;
            return Code.Core.GeneCultivationConfig.EnableFriendlyFire;
        }
    }
}