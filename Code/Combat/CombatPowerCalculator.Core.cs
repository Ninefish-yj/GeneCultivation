
using System;
using UnityEngine;

namespace Code.Combat
{
    public static partial class CombatPowerCalculator
    {
        private const float ATTACK_SPEED = 10f;

        private const float BATTLE_TIME = 10f;

        private const float TOTAL_ATTACKS = ATTACK_SPEED * BATTLE_TIME;

        private const double SCALE = 70.0;

        public static float CalculateFromSnapshot(float maxHealth, float damage, float attackSpeed, float armor, float healing)
        {
            return CalculateCore(maxHealth, damage, attackSpeed, armor, healing);
        }

        private static float CalculateCore(float maxHealth, float damage, float attackSpeed, float armor, float healing)
        {
            if (maxHealth <= 0f || damage <= 0f) return 0f;

            float speedNorm = Mathf.Clamp(attackSpeed / 100f, 0f, 1.5f);

            float output = damage * (speedNorm * TOTAL_ATTACKS);

            float armorMul = 1f + Mathf.Max(0f, armor) / 100f;
            float ehp = maxHealth * armorMul + Mathf.Max(0f, healing) * BATTLE_TIME;

            double raw = (double)output * ehp;
            if (raw <= 0d) return 0f;
            return (float)Math.Sqrt(raw / SCALE);
        }
    }
}
