using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Combat.Fx;
using Code.Combat.Moves;
using Code.Data;
using Code.Realm.AbilityCodex;
using Code.Realm.Prototype;

namespace Code.Combat.AI
{
    public static class CombatBrain
    {
        private const float DecisionInterval = 0.4f;

        private static float CurrentInterval
        {
            get
            {
                switch (Code.Core.PerfGovernor.Current)
                {
                    case Code.Core.PerfGovernor.Tier.UltraLow: return 0.9f;
                    case Code.Core.PerfGovernor.Tier.Minimal: return 0.7f;
                    case Code.Core.PerfGovernor.Tier.Balanced: return 0.5f;
                    default: return DecisionInterval;
                }
            }
        }

        private static float _lastDecision;

        private static bool _attackHookSeen;

        private static readonly Dictionary<Actor, float> _lastMoveAt = new Dictionary<Actor, float>();

        private const float MoveMinInterval = 1.2f;

        private const int MinFightTier = 2;

        public static void Tick(float dt)
        {
            try
            {
                if (World.world == null || World.world.isPaused()) return;
                float now = Time.unscaledTime;
                if (now - _lastDecision < CurrentInterval) return;
                _lastDecision = now;
                if (!_attackHookSeen) RunDecisions();
                EnsureAmbientAuras();
                Code.Combat.Fx.CombatAuraFx.Prune();
                CombatStanceAI.Prune();
                PruneMoveTimes(now);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatBrain] Tick: " + e.Message);
            }
        }

        public static void OnNormalAttack(Actor self, Actor enemy)
        {
            _attackHookSeen = true;
            try
            {
                if (World.world == null || World.world.isPaused()) return;
                if (self == null || !self.isAlive()) return;
                if (enemy == null || !enemy.isAlive() || enemy == self) return;

                int tier = CultivationData.GetRealmTier(self);
                if (tier < MinFightTier) return;
                // #408 无身份（未绑定图鉴超能）单位全禁模组招式，只保留原版普攻；不再因高境界放行回退招。
                if (!AbilityCodexIdentity.Has(self)) return;

                float now = Time.unscaledTime;
                float last;
                if (_lastMoveAt.TryGetValue(self, out last) && now - last < MoveMinInterval) return;

                if (DecideFor(self, enemy)) _lastMoveAt[self] = now;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatBrain] OnNormalAttack: " + e.Message);
            }
        }

        private static void PruneMoveTimes(float now)
        {
            if (_lastMoveAt.Count == 0) return;
            List<Actor> dead = null;
            foreach (var kv in _lastMoveAt)
            {
                if (kv.Key == null || !kv.Key.isAlive() || now - kv.Value > 30f)
                {
                    if (dead == null) dead = new List<Actor>();
                    dead.Add(kv.Key);
                }
            }
            if (dead == null) return;
            for (int i = 0; i < dead.Count; i++) _lastMoveAt.Remove(dead[i]);
        }

        private static void RunDecisions()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            WorldTile centerTile = World.world.GetTileSimple(
                (int)cam.transform.position.x, (int)cam.transform.position.y);
            if (centerTile == null) return;
            var units = Code.Core.WorldQuery.SnapshotNearby(centerTile, 24, 60f, false);
            if (units == null) return;

            int budget = 0;
            foreach (Actor unit in units)
            {
                if (++budget > 80) break;
                if (unit == null || !unit.isAlive()) continue;
                if (CultivationData.GetRealmTier(unit) < MinFightTier) continue;
                // #408 无身份单位全禁模组招式，视野决策循环同样不放行。
                if (!AbilityCodexIdentity.Has(unit)) continue;
                DecideFor(unit, null);
            }
        }

        private static void EnsureAmbientAuras()
        {
            if (!Code.Core.GeneCultivationConfig.EnableUnitAura) return;
            try
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                WorldTile centerTile = World.world.GetTileSimple(
                    (int)cam.transform.position.x, (int)cam.transform.position.y);
                if (centerTile == null) return;
                var units = Code.Core.WorldQuery.SnapshotNearby(centerTile, 24, 60f, false);
                if (units == null) return;

                int budget = 0;
                foreach (Actor unit in units)
                {
                    if (++budget > 80) break;
                    if (unit == null || !unit.isAlive()) continue;
                    if (CultivationData.GetRealmTier(unit) < 11) continue;
                    Code.Combat.Fx.CombatAuraFx.EnsureAura(unit);
                }
                Code.Combat.Fx.CombatAuraFx.Prune();
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[EnsureAmbientAuras] " + e.Message);
            }
        }

        private static bool DecideFor(Actor self, Actor enemy)
        {
            int enemyCount;
            Actor nearest = FindBestEnemy(self, out enemyCount);
            if (enemy == null || !enemy.isAlive() || enemy == self) enemy = nearest;
            if (enemy == null) return false;

            if (Code.Realm.DSDomainSystem.IsMoveLocked(self)) return false;

            // #408 纵深兜底：无身份单位不进入任何模组选招回退池。
            if (!AbilityCodexIdentity.Has(self)) return false;

            CombatStanceAI.AdjustStance(self, enemy);
            AbilityCodexEntry codex = AbilityCodexIdentity.Get(self);
            int realmTierSelf = CultivationData.GetRealmTier(self);
            CombatMove move = CombatMoveRegistry.PickForCodex(codex, realmTierSelf);
            if (move == null)
                move = CombatMoveRegistry.FallbackFor(codex, realmTierSelf);
            if (move == null) return false;

            int tierSelf = realmTierSelf;
            LinkState enemyLink = CombatLink.Get(enemy);
            if (enemyLink != LinkState.None)
            {
                CombatMove finisher = CombatMoveRegistry.LinkFinisherFor(enemyLink, tierSelf);
                if (finisher != null && CombatMoveDirector.CanUse(self, finisher))
                {
                    bool fleeWants = CombatThreat.WantsFlee(self, enemy);
                    move = finisher;
                    if (!fleeWants) goto DistanceCheck;
                }
            }
            else if (enemyCount < 3 && UnityEngine.Random.value < 0.22f)
            {
                float d = Vector2.Distance(self.current_position, enemy.current_position);
                if (d < 2.6f)
                {
                    CombatMove grapple = CombatMoveRegistry.GrappleFor(tierSelf);
                    if (grapple != null && CombatMoveDirector.CanUse(self, grapple)) move = grapple;
                    else
                    {
                        CombatMove launcher = CombatMoveRegistry.LauncherFor(tierSelf);
                        if (launcher != null && CombatMoveDirector.CanUse(self, launcher)) move = launcher;
                    }
                }
            }

            if (enemyCount >= 3)
            {
                CombatMove aoe = PickAoEFor(self, codex, realmTierSelf);
                if (aoe != null && CombatMoveDirector.CanUse(self, aoe)) move = aoe;
            }
            else if (CombatThreat.WantsFlee(self, enemy))
            {
                CombatMove heal = PickHealFor(self, codex, realmTierSelf);
                if (heal != null && CombatMoveDirector.CanUse(self, heal)) move = heal;
            }

            if (CombatThreat.WantsUltimate(self, enemy))
            {
                CombatMove ult = PickUltimateFor(self, codex, realmTierSelf);
                if (ult != null && CombatMoveDirector.CanUse(self, ult)) move = ult;
            }

            if (!CombatMoveDirector.CanUse(self, move)) return false;

        DistanceCheck:
            float dist = Vector2.Distance(self.current_position, enemy.current_position);
            if (move.Kind == MoveKind.Slash || move.Kind == MoveKind.Strike || move.Kind == MoveKind.Lunge)
            {
                if (dist > 4.5f) return false;
            }
            if (move.Kind == MoveKind.Beam && dist < 1.2f) return false;

            CombatMoveDirector.Execute(move, self, enemy, codex);
            return true;
        }

        private static CombatMove PickAoEFor(Actor self, AbilityCodexEntry codex, int realmTier)
        {
            CombatMove tagged = CombatMoveRegistry.PickCompatible(codex, realmTier,
                MoveKind.Domain, MoveKind.Blast, MoveKind.Chain);
            if (tagged != null) return tagged;
            if (codex != null) return null;
            CombatMove thunder = CombatMoveRegistry.Get("mv_thunder_judge");
            if (thunder != null && CombatMoveDirector.CanUse(self, thunder)) return thunder;
            CombatMove mind = CombatMoveRegistry.Get("mv_mind_storm");
            if (mind != null && CombatMoveDirector.CanUse(self, mind)) return mind;
            return null;
        }

        private static CombatMove PickHealFor(Actor self, AbilityCodexEntry codex, int realmTier)
        {
            CombatMove tagged = CombatMoveRegistry.PickCompatible(codex, realmTier,
                MoveKind.Heal, MoveKind.Buff);
            if (tagged != null) return tagged;
            if (codex != null) return null;
            CombatMove regen = CombatMoveRegistry.Get("mv_regen_field");
            if (regen != null && CombatMoveDirector.CanUse(self, regen)) return regen;
            CombatMove guard = CombatMoveRegistry.Get("mv_steel_guard");
            if (guard != null && CombatMoveDirector.CanUse(self, guard)) return guard;
            return null;
        }

        private static Actor FindBestEnemy(Actor self, out int enemyCount)
        {
            enemyCount = 0;
            WorldTile selfTile = World.world.GetTileSimple((int)self.current_position.x, (int)self.current_position.y);
            if (selfTile == null) return null;
            var nearby = Code.Core.WorldQuery.SnapshotNearby(selfTile, 8, 10f, false);
            if (nearby == null) return null;
            Actor best = null;
            float bestDist = float.MaxValue;
            foreach (Actor a in nearby)
            {
                if (a == null || !a.isAlive() || a == self) continue;
                if (!IsEnemy(self, a)) continue;
                enemyCount++;
                float d = Vector2.Distance(self.current_position, a.current_position);
                if (d < bestDist) { bestDist = d; best = a; }
            }
            return best;
        }

        public static bool IsEnemy(Actor a, Actor b)
        {
            try
            {
                if (a.kingdom != null && b.kingdom != null)
                {
                    if (a.kingdom.isEnemy(b.kingdom)) return true;
                    if (ReferenceEquals(a.kingdom, b.kingdom)) return false;
                }
                if (IsHighTier(a) && IsHighTier(b) && !ReferenceEquals(a.kingdom, b.kingdom)) return true;
                return a.kingdom != b.kingdom;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsHighTier(Actor x)
        {
            return x != null && CultivationData.GetRealmTier(x) >= Code.Core.GeneCultivationConfig.HighTierAggroTier;
        }

        private static CombatMove PickUltimateFor(Actor self, AbilityCodexEntry codex, int realmTier)
        {
            CombatMove ult = CombatMoveRegistry.PickClimaxFor(codex, realmTier);
            if (ult != null) return ult;
            if (codex != null) return null;
            if (realmTier >= 11) return CombatMoveRegistry.Get("mv_fate_verdict");
            if (realmTier >= 10) return CombatMoveRegistry.Get("mv_holy_judgment");
            if (realmTier >= 9) return CombatMoveRegistry.Get("mv_space_tear");
            return null;
        }
    }
}
