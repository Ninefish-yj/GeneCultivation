using System;
using Code.Realm.AbilityCodex;

namespace Code.Combat.AI
{
    public enum CombatStance
    {
        Ranged,
        Melee,
        Control
    }

    public static class CombatStyle
    {
        public static CombatStance StanceOf(AbilityCodexEntry entry)
        {
            if (entry == null) return CombatStance.Melee;

            switch (entry.EffectKind)
            {
                case AbilityEffectKind.Control:
                case AbilityEffectKind.Debuff:
                case AbilityEffectKind.Dot:
                    if (entry.Radius >= 2.5f
                        || entry.Pattern == AbilityFxPattern.Field
                        || entry.Pattern == AbilityFxPattern.Wave)
                        return CombatStance.Control;
                    return CombatStance.Melee;
            }

            switch (entry.Pattern)
            {
                case AbilityFxPattern.Projectile:
                case AbilityFxPattern.Beam:
                case AbilityFxPattern.Chain:
                case AbilityFxPattern.Wave:
                case AbilityFxPattern.Field:
                case AbilityFxPattern.Summon:
                    return CombatStance.Ranged;
                case AbilityFxPattern.Buff:
                case AbilityFxPattern.Slash:
                case AbilityFxPattern.Attach:
                case AbilityFxPattern.Burst:
                    return entry.Radius >= 4f ? CombatStance.Ranged : CombatStance.Melee;
                default:
                    return CombatStance.Melee;
            }
        }

        public static bool IsRanged(Actor by)
        {
            try
            {
                return StanceOf(AbilityCodexIdentity.Get(by)) == CombatStance.Ranged;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static float IdealDistance(CombatStance stance)
        {
            switch (stance)
            {
                case CombatStance.Ranged: return 4f;
                case CombatStance.Control: return 3f;
                default: return 0.6f;
            }
        }
    }
}
