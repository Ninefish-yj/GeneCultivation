
using System;
using Code.Data;
using HarmonyLib;

namespace Code.Combat
{
    public static class RageSystem
    {
        public const float MaxRage = RageSystemCore.MaxRage;

        /// <summary>普通攻击累积怒气。超能是修炼途径，不主动施放：怒满只封顶，不再自动放超能；
        /// 消费方由招式/技巧层通过 <see cref="TrySpend"/> 接入。</summary>
        public static void OnNormalAttack(Actor pAttacker, Actor pTarget)
        {
            try
            {
                if (pAttacker == null || !pAttacker.isAlive()) return;
                if (pTarget == null || !pTarget.isAlive()) return;
                if (CultivationData.GetRealmTier(pAttacker) <= 0) return;

                float now = UnityEngine.Time.realtimeSinceStartup;
                float rage = RageSystemCore.ApplyDecay(Current(pAttacker, now) + RageSystemCore.GainPerAttack, 0f);
                CultivationData.SetRage(pAttacker, rage, now);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("Rage", e); }
        }

        public static float Current(Actor pActor, float pNow)
        {
            float value = CultivationData.GetRage(pActor);
            if (value <= 0f) return 0f;
            float idle = pNow - CultivationData.GetRageTime(pActor);
            return RageSystemCore.ApplyDecay(value, idle);
        }

        /// <summary>
        /// 尝试支付一笔怒气代价。代价 ≤ 0 视为不消耗、恒成功；不足则拒绝且不改写已有怒气。
        /// 成功后扣减并刷新闲置计时（本次出手视为活跃）。<paramref name="pRemaining"/> 为扣减后的剩余怒气。
        /// </summary>
        public static bool TrySpend(Actor pActor, float pCost, float pNow, out float pRemaining)
        {
            pRemaining = 0f;
            if (pCost <= 0f)
            {
                pRemaining = Current(pActor, pNow);
                return true;
            }
            if (pActor == null || !pActor.isAlive()) return false;
            float current = Current(pActor, pNow);
            if (!RageSystemCore.CanSpend(current, pCost)) return false;
            pRemaining = RageSystemCore.Spend(current, pCost);
            CultivationData.SetRage(pActor, pRemaining, pNow);
            return true;
        }
    }

    [HarmonyPatch(typeof(CombatActionLibrary), nameof(CombatActionLibrary.attackRangeAction))]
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

    [HarmonyPatch(typeof(CombatActionLibrary), nameof(CombatActionLibrary.attackMeleeAction))]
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
