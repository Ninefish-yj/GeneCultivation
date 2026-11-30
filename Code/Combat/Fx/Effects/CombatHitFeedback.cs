using Code.Combat.Moves;
using Code.Data;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public static class CombatHitFeedback
    {
        public static void Reaction(Actor attacker, Actor victim, float rawDamage, bool cosmetic)
        {
            if (!cosmetic || attacker == null || victim == null) return;
            if (!(CultivationData.IsAscended(attacker) || AbilityCodexIdentity.Has(attacker))) return;
            if (!(CultivationData.IsAscended(victim) || AbilityCodexIdentity.Has(victim))) return;

            float maxHp = victim.getMaxHealth();
            try { CombatImpactPose.OnHit(victim, attacker, rawDamage, maxHp); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Impact] " + e.Message); }
            try { CombatFxFeel.OnHit(victim, attacker, rawDamage, maxHp); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[Feel] " + e.Message); }
        }

        public static void Impact(Actor attacker, Actor victim, float finalDamage, bool cosmetic)
        {
            if (!cosmetic || attacker == null || victim == null) return;

            if (CultivationData.IsAscended(attacker))
            {
                try { CombatFxDirector.HitImpact(victim, finalDamage); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[GeneCultivation] 命中演出失败: " + e.Message); }

                int attackerTier = CultivationData.GetRealmTier(attacker);
                try { CombatFxDirector.HitShake(finalDamage, attackerTier); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[GeneCultivation] 命中震屏失败: " + e.Message); }
            }

            try { CombatNarrative.OnHit(attacker, victim, finalDamage); }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[GeneCultivation] 叙事演出失败: " + e.Message); }
        }
    }
}
