
using System;
using UnityEngine;

namespace Code.Combat
{
    public static partial class CombatPowerCalculator
    {
        public static float Calculate(Actor actor)
        {
            if (actor == null || Code.Data.ActorDataAccessor.GetStats(actor) == null) return 0f;

            try
            {
                float baseDamage = GetStat(actor, "damage");
                float baseHealth = actor.getMaxHealth();
                float baseAttackSpeed = GetStat(actor, "attack_speed");
                float baseArmor = GetStat(actor, "armor");
                float baseHealing = GetStat(actor, "healing");

                float geDamage = Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                float geHealth = Code.Core.GeneEnergyCalculator.GetHealthBonus(actor);
                float geArmor = Code.Core.GeneEnergyCalculator.GetArmorBonus(actor);
                float geSpeed = Code.Core.GeneEnergyCalculator.GetAttackSpeedBonus(actor);

                float damage = baseDamage + geDamage;
                float health = baseHealth + geHealth;
                float armor = baseArmor + geArmor;
                float healing = baseHealing;
                float attackSpeed = Code.Core.AttackSpeedUtil.GetPowerRatingAttackSpeed(baseAttackSpeed, geSpeed);

                return CalculateCore(health, damage, attackSpeed, armor, healing);
            }
            catch (System.Exception ex)
            {
                Code.Core.Safe.Report("CombatPowerCalculato", ex);
                return 0f;
            }
        }

        private static float GetStat(Actor actor, string id)
        {
            try
            {
                var stats = Code.Data.ActorDataAccessor.GetStats(actor);
                if (stats != null && stats.hasStat(id)) return stats[id];
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatPowerCalculato", __safeEx); }
            return 0f;
        }
    }
}
