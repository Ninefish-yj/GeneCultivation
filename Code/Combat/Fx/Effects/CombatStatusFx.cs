using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatStatusFx
    {
        internal static readonly Dictionary<Actor, Dictionary<string, float>> _attachCd =
            new Dictionary<Actor, Dictionary<string, float>>();
        private const float CD = 0.8f;

        public static void Attach(Actor target, string statusId, float duration)
        {
            if (target == null || !target.isAlive()) return;
            if (World.world == null || World.world.isPaused()) return;

            Sprite glyph;
            Color tint;
            float alpha;
            switch (statusId)
            {
                case "burning":  glyph = CombatFxArt.DetailedFireVortex; tint = new Color(1f, 0.5f, 0.2f);  alpha = 0.55f; break;
                case "frozen":   glyph = CombatFxArt.DetailedIceLotus;   tint = new Color(0.6f, 0.85f, 1f); alpha = 0.7f;  break;
                case "poisoned": glyph = CombatFxArt.DetailedPoisonBloom; tint = new Color(0.4f, 0.8f, 0.3f); alpha = 0.3f;  break;
                default: return;
            }

            float now = Time.unscaledTime;
            if (_attachCd.Count > 256)
            {
                foreach (var k in new List<Actor>(_attachCd.Keys))
                    if (k == null || !k.isAlive()) _attachCd.Remove(k);
            }
            if (_attachCd.TryGetValue(target, out var map))
            {
                if (map.TryGetValue(statusId, out float last) && now - last < CD) return;
                map[statusId] = now;
            }
            else
            {
                _attachCd[target] = new Dictionary<string, float> { { statusId, now } };
            }

            try { SpawnAttach(target, glyph, tint, alpha, duration); }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[CombatStatusFx] " + dsEx.Message); }
        }

        internal static void ClearForActor(Actor target)
        {
            if (target == null) return;
            _attachCd.Remove(target);
        }

        private static void SpawnAttach(Actor target, Sprite art, Color tint, float alpha, float duration)
        {
            if (art == null) return;
            int seed = target != null ? (int)(target.getID() * 131 + 7) : 0;
            float px = 1f / Mathf.Max(1f, art.rect.width);
            float scale = AbilityFx.UnitScale(target);
            var p = CombatFxCore.Spawn(art,
                target.current_position + new Vector2(0f, 0.17f * scale),
                px, duration, FxLayer.Top, 25);
            if (p == null) return;
            p.FollowActor = target;
            p.FollowOffset = new Vector2(0f, 0.17f * scale);
            p.Loop = true;
            p.Spin = 8f + (seed % 3) * 3f;
            float s = 0.85f * scale;
            p.Sized(s, s * 0.9f);
            tint.a = alpha;
            p.Color(tint, new Color(tint.r, tint.g, tint.b, alpha * 0.5f));
        }
    }
}
