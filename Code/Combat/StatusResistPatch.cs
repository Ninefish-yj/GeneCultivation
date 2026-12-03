
using System;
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

    [HarmonyPatch(typeof(BaseSimObject), "addStatusEffect", new[] { typeof(string), typeof(float), typeof(bool) })]
    public static class StatusResistPatch
    {
        internal static readonly ConditionalWeakTable<Actor, AttackerContext> _lastAttacker =
            new ConditionalWeakTable<Actor, AttackerContext>();

        private sealed class PowerSnapshot
        {
            public float Power;
            public float Time;
            public PowerSnapshot() { }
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
        public static bool Prefix(BaseSimObject __instance, string pID, float pOverrideTimer, bool pColorEffect)
        {
            if (!IsControlStatus(pID)) return true;
            Actor victim = __instance as Actor;
            if (victim == null) return true;

            if (!_lastAttacker.TryGetValue(victim, out var ctx)) return true;
            if (Time.unscaledTime - ctx.Time > 1.5f) { _lastAttacker.Remove(victim); return true; }

            return !ShouldResist(ctx.Attacker, victim);
        }

        internal static bool IsControlStatus(string pID)
        {
            if (string.IsNullOrEmpty(pID)) return false;
            return pID.StartsWith(Code.Core.DSStatusManager.STATUS_ROOTED, StringComparison.Ordinal)
                || pID.IndexOf("stun", StringComparison.OrdinalIgnoreCase) >= 0
                || pID.IndexOf("frozen", StringComparison.OrdinalIgnoreCase) >= 0;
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
