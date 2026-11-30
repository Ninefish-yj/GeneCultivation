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
        private const float InterruptDmgPct = 0.02f;
        private const float InterruptRange = 2.2f;
        private const float ReadThreshold = 0.06f;

        internal class CounterState
        {
            public float Until;
            public Actor Target;
        }

        internal static readonly Dictionary<Actor, float> _readCooldown = new Dictionary<Actor, float>();
        internal static readonly Dictionary<Actor, CounterState> _counters = new Dictionary<Actor, CounterState>();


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
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            _counters[victim] = new CounterState { Until = now + CounterWindow, Target = attacker };
            return BlockMitigate;
        }


        public static void Tick(float dt)
        {
            if (_counters.Count == 0) return;
            float now = Time.unscaledTime;
            List<Actor> done = null;
            var counterKeys = new List<Actor>(_counters.Keys);
            for (int ci = 0; ci < counterKeys.Count; ci++)
            {
                Actor kvKey = counterKeys[ci];
                if (!_counters.TryGetValue(kvKey, out CounterState kvValue)) continue;
                var kv = new System.Collections.Generic.KeyValuePair<Actor, CounterState>(kvKey, kvValue);
                CounterState s = kv.Value;
                if (s == null || s.Target == null || !s.Target.isAlive())
                {
                    if (done == null) done = new List<Actor>();
                    done.Add(kv.Key);
                    continue;
                }
                if (now >= s.Until)
                {
                    if (done == null) done = new List<Actor>();
                    done.Add(kv.Key);
                    continue;
                }
                if (now < s.Until - CounterWindow + CounterTiming) continue;
                if (done == null) done = new List<Actor>();
                done.Add(kv.Key);
                CounterStrike(kv.Key, s.Target);
            }
            if (done != null)
            {
                for (int i = 0; i < done.Count; i++) _counters.Remove(done[i]);
            }
            if (_readCooldown.Count > 0)
            {
                List<Actor> dead = null;
                foreach (var k in _readCooldown.Keys)
                    if (k == null || !k.isAlive()) { if (dead == null) dead = new List<Actor>(); dead.Add(k); }
                if (dead != null) for (int i = 0; i < dead.Count; i++) _readCooldown.Remove(dead[i]);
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
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }


        public static void NotifyCharge(Actor caster, Vector2 pos, int tier)
        {
            if (caster == null || !caster.isAlive() || World.world == null) return;
            WorldTile tile = World.world.GetTileSimple((int)pos.x, (int)pos.y);
            if (tile == null) return;
            var nearby = Code.Core.WorldQuery.SnapshotNearby(tile, 8, InterruptRange, false);
            if (nearby == null) return;
            float now = Time.unscaledTime;
            foreach (Actor foe in nearby)
            {
                if (foe == null || !foe.isAlive() || foe == caster) continue;
                if (!IsGeneBattle(caster, foe)) continue;
                if (!CombatBrain.IsEnemy(caster, foe)) continue;
                if (_readCooldown.TryGetValue(foe, out float cd) && now < cd) continue;
                int ft = CultivationData.GetRealmTier(foe);
                float chance = 0.10f + 0.05f * Mathf.Clamp(ft - tier, 0, 4);
                if (UnityEngine.Random.value > chance) continue;
                _readCooldown[foe] = now + ReadCooldown;
                try { caster.getHit(foe.getMaxHealth() * InterruptDmgPct, false, AttackType.Other, foe, false, false, true); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                Vector2 d = caster.current_position - foe.current_position;
                if (d.sqrMagnitude < 0.0001f) d = new Vector2(1f, 0f);
                try { CombatImpactPose.Force(caster, d, ImpactLevel.Fluster); }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                break;
            }
        }


        public static bool IsGeneBattle(Actor a, Actor b)
        {
            if (a == null || b == null) return false;
            try
            {
                return (CultivationData.IsAscended(a) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(a))
                    && (CultivationData.IsAscended(b) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(b));
            }
            catch (System.Exception) { return false; }
        }
    }
}
