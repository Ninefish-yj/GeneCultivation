
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using Code.Data;

namespace Code.Combat
{
    public sealed class AttackerContext
    {
        public Actor Attacker;
        public float Time;
        public AttackerContext() { }
        public AttackerContext(Actor attacker, float time) { Attacker = attacker; Time = time; }
    }

    /// <summary>
    /// 状态抗性：拦截原版受控状态（定身 / 眩晕 / 冰冻）的挂载，按攻防境界差概率抵抗。
    /// 原版重载链（反编译 BaseSimObject.cs:100-110）：
    /// <c>addStatusEffect(string, float, bool)</c> 先经 AssetManager.status.get 解析出 StatusAsset，
    /// 再调用虚拟的 <c>addStatusEffect(StatusAsset, float, bool)</c>；Actor 重写该重载后再 base 调用。
    /// 因此前缀挂在 StatusAsset 重载上即可同时覆盖「字符串 id 入口」与「直接传资产入口」，
    /// 一次挂载只做一次判定，不存在两个前缀对同一次调用双重随机判定。
    /// </summary>
    [HarmonyPatch(typeof(BaseSimObject), nameof(BaseSimObject.addStatusEffect), new[] { typeof(StatusAsset), typeof(float), typeof(bool) })]
    public static class StatusResistPatch
    {
        internal static readonly ConditionalWeakTable<Actor, AttackerContext> _lastAttacker =
            new ConditionalWeakTable<Actor, AttackerContext>();

        private sealed class PowerSnapshot
        {
            public float Power;
            public float Time;
        }

        private static readonly ConditionalWeakTable<Actor, PowerSnapshot> _powerCache =
            new ConditionalWeakTable<Actor, PowerSnapshot>();
        private const float PowerCacheSeconds = 2f;

        private static float GetPower(Actor actor)
        {
            PowerSnapshot snap = _powerCache.GetOrCreateValue(actor);
            float now = Time.unscaledTime;
            if (snap.Time <= 0f || now - snap.Time > PowerCacheSeconds)
            {
                snap.Power = CombatPowerCalculator.Calculate(actor);
                snap.Time = now;
            }
            return snap.Power;
        }

        public static void RecordAttacker(Actor victim, Actor attacker)
        {
            if (victim == null || attacker == null) return;
            AttackerContext ctx = _lastAttacker.GetOrCreateValue(victim);
            ctx.Attacker = attacker;
            ctx.Time = Time.unscaledTime;
        }

        [HarmonyPrefix]
        public static bool Prefix(BaseSimObject __instance, StatusAsset pStatusAsset, float pOverrideTimer, bool pColorEffect)
        {
            string statusId = pStatusAsset != null ? pStatusAsset.id : null;
            if (!StatusControlRules.IsControlStatus(statusId)) return true;
            Actor victim = __instance as Actor;
            if (victim == null) return true;

            if (!_lastAttacker.TryGetValue(victim, out var ctx)) return true;
            if (Time.unscaledTime - ctx.Time > 1.5f) { _lastAttacker.Remove(victim); return true; }

            return !ShouldResist(ctx.Attacker, victim);
        }

        internal static bool IsControlStatus(string pID)
        {
            return StatusControlRules.IsControlStatus(pID);
        }

        internal static bool ShouldResist(Actor attacker, Actor victim)
        {
            if (attacker == null || victim == null) return false;
            int atk = CultivationData.GetRealmTier(attacker);
            int def = CultivationData.GetRealmTier(victim);
            if (def >= atk + 2) return true;
            if (def >= atk + 1) return UnityEngine.Random.value < 0.5f;

            if (def <= 0 && atk <= 1)
            {
                float attackPower = GetPower(attacker);
                float victimPower = GetPower(victim);
                if (attackPower > 1f && victimPower > 1f)
                {
                    if (victimPower >= attackPower * 3f) return true;
                    if (victimPower >= attackPower * 1.8f) return UnityEngine.Random.value < 0.5f;
                }
            }
            return false;
        }
    }
}
