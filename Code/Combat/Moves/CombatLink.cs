using System.Collections.Generic;
using UnityEngine;
using Code.Data;

namespace Code.Combat.Moves
{
    public enum LinkState
    {
        None = 0,
        Launched,
        Down,
        Stunned,
        Grabbed
    }

    internal sealed class LinkEntry
    {
        public LinkState State;
        public float Left;
    }

    public static class CombatLink
    {
        internal static readonly Dictionary<Actor, LinkEntry> _links = new Dictionary<Actor, LinkEntry>();

        private const float WinLaunched = 0.9f;
        private const float WinDown = 1.2f;
        private const float WinStunned = 0.7f;
        private const float WinGrabbed = 1.5f;

        public static LinkState Apply(Actor target, LinkState state, int attackerTier)
        {
            if (target == null || !target.isAlive()) return LinkState.None;
            if (state == LinkState.None) return LinkState.None;
            try
            {
                int defTier = CultivationData.GetRealmTier(target);
                int diff = attackerTier - defTier;
                if (diff < -1) return LinkState.None;
                if (diff <= 0)
                {
                    if (state == LinkState.Launched) state = LinkState.Stunned;
                    else if (state == LinkState.Down) state = LinkState.Stunned;
                    else if (state == LinkState.Stunned) return LinkState.None;
                }
                float win;
                switch (state)
                {
                    case LinkState.Launched: win = WinLaunched; break;
                    case LinkState.Down: win = WinDown; break;
                    case LinkState.Stunned: win = WinStunned; break;
                    default: win = WinGrabbed; break;
                }
                if (diff >= 3) win *= 1.6f;
                if (CultivationData.IsAscended(target)) win *= 0.5f;
                if (state == LinkState.Grabbed && diff < 1 && CultivationData.IsAscended(target))
                    return LinkState.None;
                _links[target] = new LinkEntry { State = state, Left = win };
                return state;
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[CombatLink] apply: " + dsEx.Message);
                return LinkState.None;
            }
        }

        public static LinkState Get(Actor target)
        {
            if (target == null) return LinkState.None;
            LinkEntry e;
            if (!_links.TryGetValue(target, out e)) return LinkState.None;
            return e.State;
        }

        public static bool Is(Actor target, LinkState state)
        {
            return state != LinkState.None && Get(target) == state;
        }

        public static void Tick(float dt)
        {
            if (_links.Count == 0) return;
            List<Actor> dead = null;
            foreach (var kv in _links)
            {
                kv.Value.Left -= dt;
                if (kv.Value.Left <= 0f || kv.Key == null || !kv.Key.isAlive())
                {
                    if (dead == null) dead = new List<Actor>();
                    dead.Add(kv.Key);
                }
            }
            if (dead != null)
                for (int i = 0; i < dead.Count; i++) _links.Remove(dead[i]);
        }

        public static void Clear(Actor target)
        {
            if (target != null) _links.Remove(target);
        }
    }
}
