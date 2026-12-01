using System.Collections.Generic;
using UnityEngine;
using Code.Combat.AI;
using Code.Data;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static class CombatNarrative
    {
        private const float DuelMinTier = 9f;
        private const float DuelMaxDist = 3.5f;
        private const float DuelCooldown = 30f;
        private const float LastStandHpPct = 0.18f;
        private const float LastStandMinTier = 5f;
        private const float LastStandCooldown = 25f;
        private const float FinaleCooldown = 12f;
        private const float RescueHpPct = 0.25f;
        private const float RescueCooldown = 20f;
        private const float RescueRange = 3.0f;
        private const int    RescueMinFoes = 2;

        internal static readonly Dictionary<Actor, float> _cd = new Dictionary<Actor, float>(16);
        private static bool _duelActive;
        private static float _duelEnd;

        public static void OnHit(Actor attacker, Actor victim, float damage)
        {
            if (attacker == null || victim == null || !victim.isAlive()) return;
            if (World.world == null || World.world.isPaused()) return;
            if (!CombatRead.IsGeneBattle(attacker, victim)) return;
            float now = Time.unscaledTime;
            Cleanup(now);
            try { TryStandoff(attacker, victim, now); } catch (System.Exception e) { Log(e); }
            try { TryLastStand(victim, now); }                       catch (System.Exception e) { Log(e); }
            try { TryKillFinale(attacker, victim, damage, now); }     catch (System.Exception e) { Log(e); }
            try { TryGuardianRescue(victim, now); }                   catch (System.Exception e) { Log(e); }
        }


        private static void TryStandoff(Actor attacker, Actor victim, float now)
        {
            if (_duelActive || now < _duelEnd) return;
            if (CultivationData.GetRealmTier(attacker) < DuelMinTier) return;
            if (CultivationData.GetRealmTier(victim) < DuelMinTier) return;
            if (Vector2.Distance(attacker.current_position, victim.current_position) > DuelMaxDist) return;
            if (_cd.TryGetValue(attacker, out float cd) && now < cd) return;

            _cd[attacker] = now + DuelCooldown;
            _duelActive = true;
            _duelEnd = now + 3.2f;

            CombatSpotlight.Focus(attacker, victim, 2.8f);
            CombatFxCinema.SlowMo(0.6f, 0.35f);

            CombatFxDirector.Schedule(1.2f, () =>
            {
                if (attacker == null || victim == null || !attacker.isAlive() || !victim.isAlive()) return;
                Vector2 mid = (attacker.current_position + victim.current_position) * 0.5f;
                CombatFxDirector.Shockwave(mid, 3.2f);
            });

            CombatFxDirector.Schedule(2.4f, () =>
            {
                if (attacker == null || victim == null) return;
                bool aLow = attacker.isAlive() && victim.isAlive()
                    && attacker.getHealth() <= attacker.getMaxHealth() * 0.35f;
                bool vLow = attacker.isAlive() && victim.isAlive()
                    && victim.getHealth() <= victim.getMaxHealth() * 0.35f;
                if (aLow || vLow)
                {
                    Actor low = aLow ? attacker : victim;
                    CombatFxCinema.SlowMo(0.35f, 0.6f);
                    CombatFxDirector.SpellBurst(low, low.current_position,
                        Mathf.Max(CultivationData.GetRealmTier(low), 9));
                }
            });

            CombatFxDirector.Schedule(3.0f, () => _duelActive = false);
        }


        private static void TryLastStand(Actor victim, float now)
        {
            if (victim.getHealth() > victim.getMaxHealth() * LastStandHpPct) return;
            if (CultivationData.GetRealmTier(victim) < LastStandMinTier) return;
            if (_cd.TryGetValue(victim, out float cd) && now < cd) return;
            _cd[victim] = now + LastStandCooldown;

            Vector2 pos = victim.current_position;
            CombatSpotlight.Pulse(victim, 1.1f);
            CombatFxDirector.Shockwave(pos, 2.6f);
            CombatFxDirector.Schedule(0.1f, () =>
            {
                if (victim != null && victim.isAlive()) CombatFxCinema.SlowMo(0.6f, 0.3f);
            });

            WorldTile tile = World.world.GetTileSimple((int)pos.x, (int)pos.y);
            if (tile == null) return;
            var nearby = Code.Core.WorldQuery.SnapshotNearby(tile, 8, 2.2f, false);
            if (nearby == null) return;
            foreach (Actor foe in nearby)
            {
                if (foe == null || !foe.isAlive() || foe == victim) continue;
                if (!CombatBrain.IsEnemy(victim, foe)) continue;
                Vector2 d = foe.current_position - victim.current_position;
                if (d.sqrMagnitude < 0.0001f) d = new Vector2(1f, 0f);
                CombatFxDirector.ActorDash(foe, d.normalized, 1.2f, 0.22f);
            }
        }


        private static void TryKillFinale(Actor attacker, Actor victim, float damage, float now)
        {
            if (damage <= 0f) return;
            float hp = victim.getHealth();
            if (hp - damage > 0f) return;
            if (!(CultivationData.IsAscended(victim) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(victim))) return;
            int at = CultivationData.GetRealmTier(attacker);
            int vt = CultivationData.GetRealmTier(victim);
            if (vt < at && vt < DuelMinTier) return;
            if (_cd.TryGetValue(attacker, out float cd) && now < cd) return;
            _cd[attacker] = now + FinaleCooldown;

            CombatFxCinema.SlowMo(0.5f, 0.55f);
            CombatFxDirector.SpellBurst(attacker, victim.current_position, at);
            CombatSpotlight.Pulse(attacker, 1.2f);
        }


        private static void TryGuardianRescue(Actor victim, float now)
        {
            if (victim.getHealth() > victim.getMaxHealth() * RescueHpPct) return;
            if (!(CultivationData.IsAscended(victim) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(victim))) return;
            if (_cd.TryGetValue(victim, out float cd) && now < cd) return;

            Vector2 pos = victim.current_position;
            WorldTile tile = World.world.GetTileSimple((int)pos.x, (int)pos.y);
            if (tile == null) return;
            var nearby = Code.Core.WorldQuery.SnapshotNearby(tile, 8, RescueRange, false);
            if (nearby == null) return;

            int foeCount = 0;
            foreach (Actor u in nearby)
            {
                if (u == null || !u.isAlive() || u == victim) continue;
                if (CombatBrain.IsEnemy(victim, u)) foeCount++;
            }
            if (foeCount < RescueMinFoes) return;
            _cd[victim] = now + RescueCooldown;

            foreach (Actor u in nearby)
            {
                if (u == null || !u.isAlive() || u == victim) continue;
                if (CombatBrain.IsEnemy(victim, u)) continue;
                if (!(CultivationData.IsAscended(u) || Code.Realm.AbilityCodex.AbilityCodexIdentity.Has(u))) continue;
                Vector2 d = victim.current_position - u.current_position;
                if (d.sqrMagnitude < 0.0001f) d = new Vector2(1f, 0f);
                CombatFxDirector.ActorDash(u, d.normalized, 2.4f, 0.3f);
                CombatFxDirector.Schedule(0.05f, () => CombatSpotlight.Pulse(u, 0.9f));
                CombatFxDirector.Schedule(0.3f, () =>
                {
                    if (u != null && u.isAlive()) CombatFxDirector.Shockwave(u.current_position, 1.8f);
                });
                break;
            }
        }


        private static readonly List<Actor> _cleanupBuf = new List<Actor>(32);
        private static float _lastCleanup = -999f;

        /// <summary>世界重开清场：清空冷却表并复位决斗进行态；解除 _duelActive 的定时回调随 ClearAll 一并丢弃，
        /// 若不在此复位，世界重开后 _duelActive 会永久滞留 true，后续对峙演出被全部挡掉。</summary>
        internal static void Clear()
        {
            _cd.Clear();
            _duelActive = false;
            _duelEnd = 0f;
        }

        private static void Cleanup(float now)
        {
            if (_cd.Count <= 16) return;
            if (now - _lastCleanup < 5f) return;
            _lastCleanup = now;
            _cleanupBuf.Clear();
            foreach (var k in _cd.Keys)
                if (k == null || !k.isAlive() || now > _cd[k] + 60f) _cleanupBuf.Add(k);
            for (int i = 0; i < _cleanupBuf.Count; i++) _cd.Remove(_cleanupBuf[i]);
            _cleanupBuf.Clear();
        }

        private static void Log(System.Exception e)
        {
            Code.Core.DSDebug.Verbose("[CombatNarrative] " + e.Message);
        }
    }
}
