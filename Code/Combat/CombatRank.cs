
using System;
using Code.UI;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Combat
{
    public static class CombatRank
    {
        private static System.Reflection.FieldInfo _attackedByField;
        private static System.Reflection.MethodInfo _getAttackedByMethod;
        private static bool _reflectionResolved;

        private static void ResolveReflection()
        {
            if (_reflectionResolved) return;
            _reflectionResolved = true;
            try
            {
                _attackedByField = typeof(Actor).GetField("attackedBy",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatRank", __safeEx); }
            try
            {
                _getAttackedByMethod = typeof(Actor).GetMethod("GetAttackedBy",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatRank", __safeEx); }
        }

        public static float GetDamageReduction(int defenderTier, int attackerTier)
        {
            if (defenderTier <= 0 || attackerTier <= 0) return 0f;
            int diff = defenderTier - attackerTier;
            if (diff <= 0) return 0f;

            float reduction = diff * 0.15f;
            return Mathf.Clamp(reduction, 0f, 0.85f);
        }


        public static void ApplyCombatRankProtection(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            int tier = CultivationData.GetRealmTier(actor);
            if (tier <= 0) return;

            float currentHp = GetActorHp(actor);
            float lastHp = CultivationData.GetLastHp(actor);

            if (lastHp < 0)
            {
                CultivationData.SetLastHp(actor, currentHp);
                return;
            }

            float hpLoss = lastHp - currentHp;
            if (hpLoss <= 0)
            {
                CultivationData.SetLastHp(actor, currentHp);
                return;
            }

            BaseSimObject attackerObj = null;
            ResolveReflection();
            try
            {
                if (_attackedByField != null) attackerObj = _attackedByField.GetValue(actor) as BaseSimObject;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatRank", __safeEx); }
            if (attackerObj == null)
            {
                try
                {
                    if (_getAttackedByMethod != null) attackerObj = _getAttackedByMethod.Invoke(actor, null) as BaseSimObject;
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatRank", __safeEx); }
            }
            if (attackerObj == null)
            {
                CultivationData.SetLastHp(actor, currentHp);
                return;
            }

            Actor attacker = attackerObj.a as Actor;
            if (attacker == null)
            {
                CultivationData.SetLastHp(actor, currentHp);
                return;
            }

            int attackerTier = CultivationData.GetRealmTier(attacker);
            float reduction = GetDamageReduction(tier, attackerTier);

            if (reduction > 0f)
            {
                float recovered = hpLoss * reduction;
                HealActor(actor, recovered);
                CultivationData.SetDamageReduction(actor, reduction);

                if (AnnualTickManager.PerformanceDiagnosticsEnabled && reduction > 0.3f)
                {
                    DSDebug.Verbose(string.Format("[GeneCultivation] 位格防护: {0}({1}阶) 受到 {2}({3}阶) 攻击，衰减{4:F0}%，回复{5:F0}血量",
                        actor.getName(), tier, attacker.getName(), attackerTier, reduction * 100, recovered));
                }
            }

            CultivationData.SetLastHp(actor, GetActorHp(actor));
        }

        private static float GetActorHp(Actor actor)
        {
            if (actor == null) return 0f;
            try { return actor.getHealth(); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatRank", __safeEx); return 0f; }
        }

        private static void HealActor(Actor actor, float amount)
        {
            if (actor == null || amount <= 0 || !actor.isAlive()) return;
            try
            {
                int current = actor.getHealth();
                int maxHp = actor.getMaxHealth();
                int newHp = Mathf.Min(current + (int)amount, maxHp);
                actor.setHealth(newHp);
            }
            catch (System.Exception dsEx) { Code.Core.Safe.Report("CombatRank", dsEx); }
        }

    }
}

