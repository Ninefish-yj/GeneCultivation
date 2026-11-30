
using System;
using Code.Data;
using Code.Realm;
using HarmonyLib;

namespace Code.Combat
{
    public static class RageSystem
    {
        public const float MaxRage = 100f;

        private const float GainPerAttack = 25f;

        private const float IdleBeforeDecay = 6f;

        private const float DecayPerSecond = 8f;

        public static void OnNormalAttack(Actor pAttacker, Actor pTarget)
        {
            try
            {
                if (pAttacker == null || !pAttacker.isAlive()) return;
                if (pTarget == null || !pTarget.isAlive()) return;
                if (CultivationData.GetRealmTier(pAttacker) <= 0) return;

                ProtoSkill skill = PrototypeSkillTable.ForActor(pAttacker);
                if (skill == null) return;

                float now = UnityEngine.Time.realtimeSinceStartup;
                float rage = Current(pAttacker, now) + GainPerAttack;
                if (rage < MaxRage)
                {
                    CultivationData.SetRage(pAttacker, rage, now);
                    return;
                }

                string reason;
                bool ok = PrototypeSkillTable.CastSpecific(pAttacker, skill, pTarget, out reason);
                CultivationData.SetRage(pAttacker, ok ? 0f : MaxRage, now);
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
            Code.Combat.AI.CombatBrain.OnNormalAttack(attacker, target);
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
            Code.Combat.AI.CombatBrain.OnNormalAttack(attacker, target);
            RageSystem.OnNormalAttack(attacker, target);
        }
    }
}
