
namespace Code.Combat
{
    public static class CombatTargeting
    {
        public static bool SameSide(Actor pA, Actor pB)
        {
            try
            {
                if (pA == null || pB == null || pA == pB) return true;
                if (pA.kingdom != null && pB.kingdom != null) return !pA.kingdom.isEnemy(pB.kingdom);

                if (pA.asset != null && pB.asset != null && pA.asset.id == pB.asset.id) return true;
                if (pA.kingdom == null && pB.kingdom == null) return false;
                return false;
            }
            catch (System.Exception) { return false; }
        }

        public static bool CanDamage(Actor pAttacker, Actor pTarget)
        {
            if (pTarget == null || pAttacker == null) return true;
            if (!SameSide(pAttacker, pTarget)) return true;
            return Code.Core.GeneCultivationConfig.EnableFriendlyFire;
        }
    }
}