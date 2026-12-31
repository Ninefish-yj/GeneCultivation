
using System.Collections.Generic;
using ai;
using Code.Data;
using HarmonyLib;
using UnityEngine;

namespace Code.Realm
{
    public static class HighTierFlight
    {
        public const int FLIGHT_MIN_TIER = 11;

        public const float FLY_HEIGHT = 6.0f;

        private const float HEIGHT_LERP_SPEED = 20f;

        private const float FLIGHT_MEMORY = 1.5f;

        private static readonly HashSet<Actor> _highTier = new HashSet<Actor>();

        public static int HighTierCount => _highTier.Count;

        public static bool IsHighTier(Actor a) => a != null && _highTier.Contains(a);

        public static void SyncActor(Actor a, int pTier)
        {
            if (a == null) return;
            try
            {
                if (pTier >= FLIGHT_MIN_TIER) _highTier.Add(a);
                else { _highTier.Remove(a); _flyUntil.Remove(a); }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); }
        }

        public static void Unregister(Actor a)
        {
            if (a == null) return;
            Code.Core.Safe.Run("HighTierFlight", () => { _highTier.Remove(a); });
            Code.Core.Safe.Run("HighTierFlight", () => { _forceSince.Remove(a); });
            Code.Core.Safe.Run("HighTierFlight", () => { _flyUntil.Remove(a); });
        }

        public static void RebuildRegistry()
        {
            try
            {
                _highTier.Clear();
                _forceSince.Clear();
                _flyUntil.Clear();
                if (World.world == null || World.world.units == null) return;
                var units = World.world.units.units_only_alive;
                if (units == null) return;
                for (int i = 0; i < units.Count; i++)
                {
                    Actor a = units[i];
                    if (a == null || !a.isAlive()) continue;
                    if (CultivationData.GetRealmTier(a) >= FLIGHT_MIN_TIER) _highTier.Add(a);
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("HighTierFlight", e); }
        }

        public static float GetFlyHeight(Actor a) => a != null ? a.position_height : 0f;

        public static void MaintainHeight(Actor a, float dt)
        {
            if (a == null || !a.isAlive()) return;
            float delta = FLY_HEIGHT - a.position_height;
            if (Mathf.Abs(delta) > 0.01f)
            {
                float step = Mathf.Min(Mathf.Abs(delta), dt * HEIGHT_LERP_SPEED) * Mathf.Sign(delta);
                a.position_height += step;
            }
            else a.position_height = FLY_HEIGHT;
        }

        private static readonly Dictionary<Actor, float> _forceSince = new Dictionary<Actor, float>();

        private const float MAX_FORCE_SECONDS = 0.45f;

        private static readonly Dictionary<Actor, float> _flyUntil = new Dictionary<Actor, float>();
        private static readonly List<Actor> _flyPruneBuf = new List<Actor>(8);
        private static float _lastFlyPrune = -999f;

        public static void ReleaseOverdueForce(Actor a)
        {
            if (a == null) return;
            if (!a.under_forces) { _forceSince.Remove(a); return; }
            float now = Time.unscaledTime;
            if (!_forceSince.TryGetValue(a, out float since))
            {
                _forceSince[a] = now;
                return;
            }
            if (now - since < MAX_FORCE_SECONDS) return;
            _forceSince.Remove(a);
            try
            {
                a.velocity = Vector3.zero;
                a.under_forces = false;
                a.position_height = FLY_HEIGHT;
                a.dirty_current_tile = true;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); }
        }

        public static bool ShouldFly(Actor a)
        {
            if (a == null || !a.isAlive() || !IsHighTier(a)) return false;
            if (a.has_attack_target) return true;
            return _flyUntil.TryGetValue(a, out float until) && Time.unscaledTime < until;
        }

        public static void MarkCombatFlight(Actor a)
        {
            if (a == null) return;
            Code.Core.Safe.Run("HighTierFlight", () => { _flyUntil[a] = Time.unscaledTime + FLIGHT_MEMORY; });
        }

        public static void PruneFlightMemory()
        {
            float now = Time.unscaledTime;
            if (now - _lastFlyPrune < 5f) return;
            _lastFlyPrune = now;
            if (_flyUntil.Count == 0) return;
            _flyPruneBuf.Clear();
            foreach (var kv in _flyUntil)
            {
                if (kv.Value <= now) _flyPruneBuf.Add(kv.Key);
            }
            for (int i = 0; i < _flyPruneBuf.Count; i++) _flyUntil.Remove(_flyPruneBuf[i]);
            _flyPruneBuf.Clear();
        }

        public static void EnsureFlying(Actor a)
        {
            if (a == null || !a.isAlive()) return;
            Code.Core.Safe.Run("HighTierFlight", () => { if (!a.isFlying()) a.setFlying(true); });
        }

        public static void EnsureGrounded(Actor a)
        {
            if (a == null || !a.isAlive()) return;
            Code.Core.Safe.Run("HighTierFlight", () => { if (a.isFlying()) a.setFlying(false); });
        }

        public static bool IsAirborne(Actor a)
        {
            return a != null && a.isAlive() && a.isFlying() && a.position_height > 0.10f;
        }

        public static void ClearEnvironmentStatuses(Actor pActor)
        {
            try
            {
                if (pActor == null || !pActor.isAlive()) return;
                if (CultivationData.GetRealmTier(pActor) < FLIGHT_MIN_TIER) return;
                foreach (string statusId in new[] { "drowning", "burning", "on_fire", "burned", "lava" })
                {
                    try
                    {
                        if (pActor.hasStatus(statusId)) pActor.finishStatusEffect(statusId);
                    }
                    catch (System.Exception e) { Code.Core.Safe.Report("HighTierFlight", e); }
                }
            }
            catch (System.Exception e) { Code.Core.Safe.Report("HighTierFlight", e); }
        }

        public static bool ImmuneToEnvironment(Actor pDefender)
        {
            try
            {
                return pDefender != null && pDefender.isAlive()
                    && CultivationData.GetRealmTier(pDefender) >= FLIGHT_MIN_TIER;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); return false; }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.updateFall))]
    public static class FlightFallPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static bool Prefix(Actor __instance)
        {
            try
            {
                if (HighTierFlight.HighTierCount == 0) return true;
                if (__instance == null || !__instance.isAlive()) return true;
                if (!HighTierFlight.IsHighTier(__instance)) return true;

                float dt = World.world != null ? (float)World.world.elapsed : 0f;
                if (HighTierFlight.ShouldFly(__instance))
                {
                    Code.Core.Safe.Run("HighTierFlight", () => { HighTierFlight.ReleaseOverdueForce(__instance); });
                    Code.Core.Safe.Run("HighTierFlight", () => { HighTierFlight.MaintainHeight(__instance, dt); });
                    Code.Core.Safe.Run("HighTierFlight", () => { HighTierFlight.EnsureFlying(__instance); });
                    return false;
                }
                HighTierFlight.EnsureGrounded(__instance);
                return true;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); return true; }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.updateParallelChecks))]
    public static class FlightParallelCheckPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static void Prefix(Actor __instance)
        {
            try
            {
                if (HighTierFlight.HighTierCount == 0) return;
                if (__instance == null || !__instance.isAlive()) return;
                if (!HighTierFlight.IsHighTier(__instance)) return;
                HighTierFlight.PruneFlightMemory();
                if (__instance.has_attack_target) HighTierFlight.MarkCombatFlight(__instance);
                if (!HighTierFlight.ShouldFly(__instance)) return;
                float dt = World.world != null ? (float)World.world.elapsed : 0f;
                HighTierFlight.MaintainHeight(__instance, dt);
                HighTierFlight.EnsureFlying(__instance);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); }
        }
    }

    [HarmonyPatch(typeof(ActorMove), nameof(ActorMove.goTo))]
    public static class FlightGoToPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static bool Prefix(Actor pActor, WorldTile pTileTarget, ref ExecuteEvent __result)
        {
            try
            {
                if (pActor == null || pTileTarget == null) return true;
                if (HighTierFlight.HighTierCount == 0) return true;
                if (!pActor.isAlive() || !HighTierFlight.ShouldFly(pActor)) return true;

                pActor.clearOldPath();
                if (pActor.current_path == null) return true;
                pActor.current_path.Add(pTileTarget);
                __result = ExecuteEvent.True;
                return false;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); return true; }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.isHovering))]
    internal static class ActorHoverPatch
    {
        private static void Postfix(Actor __instance, ref bool __result)
        {
            try
            {
                if (HighTierFlight.HighTierCount == 0) return;
                if (__result || __instance == null || !__instance.isAlive()) return;
                if (!HighTierFlight.ShouldFly(__instance)) return;
                __result = false;
            }
            catch (System.Exception e) { Code.Core.Safe.Report("HighTierFlight", e); }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.b1_checkUnderForce))]
    public static class FlightBehaviourPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static bool Prefix(Actor __instance)
        {
            try
            {
                if (HighTierFlight.HighTierCount == 0) return true;
                if (__instance == null || !__instance.isAlive()) return true;
                if (!HighTierFlight.ShouldFly(__instance)) return true;
                if (__instance.under_forces) __instance.skipBehaviour();
                return false;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); return true; }
        }
    }

    [HarmonyPatch(typeof(Actor), nameof(Actor.tryToAttack))]
    public static class FlightMeleeReachPatch
    {
        private const float ReachSlack = 0.4f;

        private static int _depth;
        private static Actor _self;
        private static float _selfHeight, _selfHitbox;
        private static Actor _target;
        private static float _targetHeight, _targetHitbox;

        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        public static void Prefix(Actor __instance, BaseSimObject pTarget, bool pDoChecks)
        {
            _depth++;
            if (_depth > 6) Restore();
            if (_depth > 1) return;
            try
            {
                if (!pDoChecks || __instance == null || pTarget == null) return;
                if (HighTierFlight.HighTierCount == 0) return;

                if (HighTierFlight.ShouldFly(__instance) && __instance.position_height > 0f)
                {
                    _self = __instance;
                    _selfHeight = __instance.position_height;
                    _selfHitbox = __instance.hitbox_bonus_height;
                    __instance.position_height = 0f;
                    __instance.hitbox_bonus_height = GroundHeightOf(__instance);
                }

                Actor target = pTarget as Actor;
                if (target == null || !target.isAlive() || target.position_height <= 0f) return;
                if (!HighTierFlight.ShouldFly(target)) return;

                float reach = __instance.getAttackRange() + target.stats["size"] + ReachSlack;
                if (Toolbox.SquaredDistVec2Float(__instance.current_position, target.current_position) >= reach * reach)
                    return;

                _target = target;
                _targetHeight = target.position_height;
                _targetHitbox = target.hitbox_bonus_height;
                target.position_height = 0f;
                target.hitbox_bonus_height = GroundHeightOf(target);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); Restore(); }
        }

        [HarmonyFinalizer]
        public static System.Exception Finalizer(System.Exception __exception)
        {
            if (_depth > 0) _depth--;
            if (_depth == 0) Restore();
            return __exception;
        }

        private static float GroundHeightOf(Actor a)
        {
            return a.asset != null && a.asset.default_height > 0f ? a.asset.default_height : 2f;
        }

        private static void Restore()
        {
            try
            {
                if (_self != null)
                {
                    _self.position_height = _selfHeight;
                    _self.hitbox_bonus_height = _selfHitbox;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); }
            try
            {
                if (_target != null)
                {
                    _target.position_height = _targetHeight;
                    _target.hitbox_bonus_height = _targetHitbox;
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("HighTierFlight", __safeEx); }
            _self = null;
            _target = null;
            _depth = 0;
        }
    }
}
