using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Combat.Moves;

namespace Code.Combat.AI
{
    public static class CombatRead
    {
        private const float CounterWindow = 0.45f;
        private const float CounterTiming = 0.10f;
        private const float ReadCooldown = 2.5f;
        private const float BlockChanceBase = 0.18f;
        private const float BlockChancePerTier = 0.07f;
        private const float BlockMitigate = 0.60f;
        private const float CounterDmgPct = 0.04f;
        private const float ReadThreshold = 0.06f;

        internal class CounterState
        {
            public float Until;
            public Actor Target;
        }

        internal static readonly Dictionary<Actor, float> _readCooldown = new Dictionary<Actor, float>();
        internal static readonly Dictionary<Actor, CounterState> _counters = new Dictionary<Actor, CounterState>();
        private static readonly List<Actor> _counterKeys = new List<Actor>(32);
        private static readonly List<Actor> _finishedCounters = new List<Actor>(16);
        private static readonly List<Actor> _deadCooldowns = new List<Actor>(16);


        public static float TryBlock(Actor victim, Actor attacker, float damage, float maxHp)
        {
            if (victim == null || attacker == null || victim == attacker) return 1f;
            if (!IsGeneBattle(victim, attacker)) return 1f;
            int vt = CultivationData.GetRealmTier(victim);
            int at = CultivationData.GetRealmTier(attacker);
            if (vt < at) return 1f;
            if (damage / Mathf.Max(1f, maxHp) < ReadThreshold) return 1f;

            float now = Time.unscaledTime;
            if (_readCooldown.TryGetValue(victim, out float cd) && now < cd) return 1f;

            float chance = BlockChanceBase + BlockChancePerTier * Mathf.Clamp(vt - at, 0, 4);
            if (UnityEngine.Random.value > chance) return 1f;

            _readCooldown[victim] = now + ReadCooldown;
            Vector2 dir = victim.current_position - attacker.current_position;
            if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
            dir.Normalize();
            try { CombatImpactPose.Force(victim, dir, ImpactLevel.Stagger); }
            catch (System.Exception e) { Code.Core.Safe.Report("CombatRead", e); }
            _counters[victim] = new CounterState { Until = now + CounterWindow, Target = attacker };
            return BlockMitigate;
        }


        public static void Tick(float dt)
        {
            if (_counters.Count == 0) return;
            float now = Time.unscaledTime;
            _counterKeys.Clear();
            _finishedCounters.Clear();
            foreach (Actor key in _counters.Keys) _counterKeys.Add(key);
            for (int ci = 0; ci < _counterKeys.Count; ci++)
            {
                Actor kvKey = _counterKeys[ci];
                if (!_counters.TryGetValue(kvKey, out CounterState kvValue)) continue;
                CounterState s = kvValue;
                if (s == null || s.Target == null || !s.Target.isAlive())
                {
                    _finishedCounters.Add(kvKey);
                    continue;
                }
                if (now >= s.Until)
                {
                    _finishedCounters.Add(kvKey);
                    continue;
                }
                if (now < s.Until - CounterWindow + CounterTiming) continue;
                _finishedCounters.Add(kvKey);
                CounterStrike(kvKey, s.Target);
            }
            for (int i = 0; i < _finishedCounters.Count; i++) _counters.Remove(_finishedCounters[i]);
            _counterKeys.Clear();
            _finishedCounters.Clear();
            if (_readCooldown.Count > 0)
            {
                _deadCooldowns.Clear();
                foreach (var k in _readCooldown.Keys)
                    if (k == null || !k.isAlive()) _deadCooldowns.Add(k);
                for (int i = 0; i < _deadCooldowns.Count; i++) _readCooldown.Remove(_deadCooldowns[i]);
                _deadCooldowns.Clear();
            }
        }

        private static void CounterStrike(Actor self, Actor target)
        {
            if (self == null || !self.isAlive()) return;
            try
            {
                float dmg = self.getMaxHealth() * CounterDmgPct;
                target.getHit(dmg, false, AttackType.Other, self, false, false, true);
                Vector2 dir = target.current_position - self.current_position;
                if (dir.sqrMagnitude < 0.0001f) dir = new Vector2(1f, 0f);
                dir.Normalize();
                CombatImpactPose.Force(target, dir, ImpactLevel.Stagger);
            }
            catch (System.Exception e) { Code.Core.Safe.Report("CombatRead", e); }
        }


        public static bool IsGeneBattle(Actor a, Actor b)
        {
            if (a == null || b == null) return false;
            try
            {
                return (CultivationData.IsAscended(a) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(a))
                    && (CultivationData.IsAscended(b) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(b));
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("CombatRead", __safeEx); return false; }
        }
    }
}
