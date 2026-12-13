
using System;
using Code.Data;
using HarmonyLib;

namespace Code.Combat
{
    public static class RageSystem
    {
        public const float MaxRage = 100f;

        private const float GainPerAttack = 25f;

        private const float IdleBeforeDecay = 6f;

        private const float DecayPerSecond = 8f;

        /// <summary>普通攻击累积怒气。超能是修炼途径，不主动施放：怒满只封顶，不再自动放超能；
        /// 消费方留给后续招式/技巧层接入。</summary>
        public static void OnNormalAttack(Actor pAttacker, Actor pTarget)
        {
            try
            {
                if (pAttacker == null || !pAttacker.isAlive()) return;
                if (pTarget == null || !pTarget.isAlive()) return;
                if (CultivationData.GetRealmTier(pAttacker) <= 0) return;

                float now = UnityEngine.Time.realtimeSinceStartup;
                float rage = Current(pAttacker, now) + GainPerAttack;
                if (rage > MaxRage) rage = MaxRage;
                CultivationData.SetRage(pAttacker, rage, now);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[怒气] " + e.Message);
            }
        }

        public static float Current(Actor pActor, float pNow)
        {
            float value = CultivationData.GetRage(pActor);
            if (value <= 0f) return 0f;
            float idle = pNow - CultivationData.GetRageTime(pActor);
            if (idle > IdleBeforeDecay)
                value -= (idle - IdleBeforeDecay) * DecayPerSecond;
            if (value < 0f) value = 0f;
            else if (value > MaxRage) value = MaxRage;
            return value;
        }
    }

    [HarmonyPatch(typeof(CombatActionLibrary), "attackRangeAction")]
    public static class RageRangeAttackHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            Actor attacker = SimObjectAccess.GetActor(pData.initiator);
            Actor target = pData.target as Actor;
            RageSystem.OnNormalAttack(attacker, target);
        }
    }

    [HarmonyPatch(typeof(CombatActionLibrary), "attackMeleeAction")]
    public static class RageMeleeAttackHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            Actor attacker = SimObjectAccess.GetActor(pData.initiator);
            Actor target = pData.target as Actor;
            RageSystem.OnNormalAttack(attacker, target);
        }
    }
}
