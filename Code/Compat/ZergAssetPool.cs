// ============================================================
// v0.36.3: generic zerg asset fallback + locale top-up
//   The zerg mod was rebuilt ("重构") and its actor ids changed
//   (e.g. zerg_armored_unit, zerg_ultar_unit, ExMutalisk ...).
//   Our fixed per-lineage tables only knew the old names, so
//   evolution could resolve to null and look "not adapted".
//
//   Here we add a version-agnostic fallback: scan the actor
//   library for zerg-ish ids, sort them by health and bucket
//   them into the 10 evolution tiers. No implementation is
//   copied from the zerg mod - we only read asset ids/stats.
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Compat
{
    internal static class ZergAssetPool
    {
        private static List<ActorAsset> _pool;
        private static float _builtAt = -999f;

        private static readonly string[] KnownNames =
        {
            "Larva", "Drone", "Zergling", "Broodling", "Baneling", "Roach",
            "Hydralisk", "Mutalisk", "Corruptor", "Ultralisk", "Infestor",
            "SwarmHost", "Viper", "Overlord", "Overseer", "Changeling", "Queen"
        };

        private static bool ZergLike(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return false;
            if (pId.IndexOf("zerg", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            for (int i = 0; i < KnownNames.Length; i++)
                if (string.Equals(pId, KnownNames[i], StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static float HpOf(ActorAsset pAsset)
        {
            try
            {
                var s = pAsset?.base_stats;
                if (s == null) return 0f;
                return s["health"];
            }
            catch (Exception) { return 0f; }
        }

        /// <summary>Zerg-ish actor assets, weakest first. Rebuilt at most every 30s of world time.</summary>
        public static List<ActorAsset> All()
        {
            float now = Time.realtimeSinceStartup;
            if (_pool != null && now - _builtAt < 30f) return _pool;
            _builtAt = now;
            var list = new List<ActorAsset>();
            try
            {
                var lib = AssetManager.actor_library;
                if (lib == null) return _pool = list;
                var all = lib.list;
                if (all == null) return _pool = list;
                for (int i = 0; i < all.Count; i++)
                {
                    var a = all[i];
                    if (a == null) continue;
                    if (!ZergLike(a.id)) continue;
                    // never evolve into the queen / overlord line or non-combat castes
                    string id = a.id ?? "";
                    if (id.IndexOf("queen", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    if (id.IndexOf("overlord", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    if (id.IndexOf("overseer", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    if (id.IndexOf("egg", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    if (id.IndexOf("tumor", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    list.Add(a);
                }
            }
            catch (Exception) { }
            try { list.Sort((x, y) => HpOf(x).CompareTo(HpOf(y))); } catch (Exception) { }
            _pool = list;
            return list;
        }

        /// <summary>Pick a target for the given tier (1..10) that differs from the current asset.</summary>
        public static ActorAsset Pick(int pTier, ActorAsset pCurrent)
        {
            var pool = All();
            if (pool == null || pool.Count == 0) return null;
            int last = pool.Count - 1;
            int idx = Mathf.Clamp(Mathf.RoundToInt((Mathf.Clamp(pTier, 1, 10) - 1) / 9f * last), 0, last);
            var pick = pool[idx];
            if (pCurrent != null && pick == pCurrent && pool.Count > 1)
                pick = pool[Mathf.Clamp(idx + (idx < last ? 1 : -1), 0, last)];
            return pick;
        }
    }
}
