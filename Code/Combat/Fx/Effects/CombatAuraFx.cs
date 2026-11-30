using System.Collections.Generic;
using UnityEngine;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public static class CombatAuraFx
    {
        private static readonly List<Actor> _pruneBuf = new List<Actor>(32);
        internal static readonly Dictionary<Actor, bool> _attached = new Dictionary<Actor, bool>();
        internal static readonly Dictionary<Actor, string> _auraKey = new Dictionary<Actor, string>();
        internal static readonly Dictionary<Actor, List<CombatFxParticle>> _auraParts = new Dictionary<Actor, List<CombatFxParticle>>();
        private const int MaxAuras = 128;

        private static float _nextSweep;

        public static void EnsureForAllHighTier(float pNow)
        {
            try
            {
                if (pNow < _nextSweep) return;
                _nextSweep = pNow + 1.5f;
                if (World.world == null || World.world.units == null) return;
                var alive = World.world.units.units_only_alive;
                if (alive == null) return;

                var snapshot = new Actor[alive.Count];
                alive.CopyTo(snapshot, 0);

                int guard = 0;
                foreach (var a in snapshot)
                {
                    if (guard++ > 400) break;
                    if (a == null || !a.isAlive()) continue;
                    int tier = Code.Data.CultivationData.GetRealmTier(a);
                    if (tier < 11) continue;
                    if (_attached != null && _attached.ContainsKey(a)) continue;
                    EnsureAura(a);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        public static void EnsureAura(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;
            AbilityCodexEntry entry = AbilityCodexIdentity.Get(actor);
            if (!Code.Core.PerfGovernor.ShowUnitAura) return;
            if (_attached.ContainsKey(actor))
            {
                string want = AuraKey(actor, entry);
                string had;
                if (_auraKey.TryGetValue(actor, out had) && had == want) return;
                KillAura(actor);
            }
            if (_attached.Count >= MaxAuras) return;
            if (World.world == null || World.world.isPaused()) return;

            try
            {
                if (entry == null)
                {
                    try
                    {
                        float sc0 = AbilityFx.UnitScale(actor);
                        Color tint0 = RealmAuraColor(Code.Data.CultivationData.GetRealmTier(actor));
                        var ring0 = CombatFxCore.Spawn(CombatFxArt.Rings[1], actor.current_position,
                            0.05f, 9999f, FxLayer.Ground, 12);
                        if (ring0 != null)
                        {
                            ring0.Loop = true;
                            ring0.FollowActor = actor;
                            ring0.FollowOffset = new Vector2(0f, 0.08f * sc0);
                            ring0.Stepped(0.62f);
                            ring0.Sized(sc0 * 0.8f, sc0 * 0.8f);
                            ring0.Color(new Color(tint0.r, tint0.g, tint0.b, 0.26f),
                                        new Color(tint0.r, tint0.g, tint0.b, 0.06f));
                            ring0.Spin = -16f;
                            Track(actor, ring0);
                        }
                        SpawnMembrane(actor, sc0, tint0);
                        SpawnTrail(actor, sc0, tint0);
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    _attached[actor] = true;
                    _auraKey[actor] = AuraKey(actor, null);
                    return;
                }

                string auraEl = ElementTraceFx.PrimaryElement(actor);
                Sprite glyph = (auraEl != null ? ElementFxArt.Glyph(auraEl) : null)
                    ?? AbilityCodexArt.Resolve(entry.Art);
                if (glyph == null) return;
                float px = 1f / Mathf.Max(1f, glyph.rect.width);
                float scale = AbilityFx.UnitScale(actor);
                Color tint = AbilityCodexArt.Tint(entry);
                var pos = actor.current_position;


                var ring = CombatFxCore.Spawn(glyph, pos, px, 9999f, FxLayer.Ground, 12);
                if (ring != null)
                {
                    ring.Loop = true;
                    ring.FollowActor = actor;
                    ring.FollowOffset = new Vector2(0f, 0.08f * scale);
                    ring.Stepped(0.62f);
                    ring.Sized(scale * 0.75f, scale * 0.75f);
                    ring.Color(new Color(tint.r, tint.g, tint.b, 0.30f),
                               new Color(tint.r, tint.g, tint.b, 0.08f));
                    ring.Spin = -20f;
                    Track(actor, ring);
                }

                SpawnMembrane(actor, scale, tint);

                SpawnTrail(actor, scale, tint);

                _attached[actor] = true;
                _auraKey[actor] = AuraKey(actor, entry);
            }
            catch (System.Exception dsEx)
            {
                Code.Core.DSDebug.Verbose("[CombatAuraFx] " + dsEx.Message);
            }
        }

        private static string AuraKey(Actor a, AbilityCodexEntry entry)
        {
            try
            {
                int tier = Code.Data.CultivationData.GetRealmTier(a);
                int st = Mathf.RoundToInt(Code.Core.GeneCultivationConfig.MagicCircleStrength * 10f);
                Color el = Code.Combat.Fx.ElementTraceFx.Primary(a);
                string pid = entry != null && !string.IsNullOrEmpty(entry.Id) ? entry.Id : "-";
                return tier + "|" + st + "|"
                    + Mathf.RoundToInt(el.r * 9f) + Mathf.RoundToInt(el.g * 9f) + Mathf.RoundToInt(el.b * 9f)
                    + "|" + (entry != null ? "c:" + pid : "r");
            }
            catch (System.Exception) { return "x"; }
        }

        internal static void ClearForActor(Actor actor)
        {
            if (actor == null) return;
            KillAura(actor);
        }

        private static void KillAura(Actor a)
        {
            try
            {
                List<CombatFxParticle> list;
                if (_auraParts.TryGetValue(a, out list) && list != null)
                {
                    for (int i = 0; i < list.Count; i++) { try { if (list[i] != null) list[i].Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); } }
                    list.Clear();
                }
                _auraParts.Remove(a);
                _attached.Remove(a);
                _auraKey.Remove(a);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void Track(Actor a, CombatFxParticle p)
        {
            if (a == null || p == null) return;
            List<CombatFxParticle> list;
            if (!_auraParts.TryGetValue(a, out list)) { list = new List<CombatFxParticle>(); _auraParts[a] = list; }
            list.Add(p);
        }


        private static readonly Sprite[] _trailShapes =
            { CombatFxArt.AtomRing, CombatFxArt.AtomArc, CombatFxArt.AtomShard };

        private sealed class Membrane
        {
            public Actor A;
            public CombatFxParticle P;
            public Color Tint;
            public float Scale;
            public float Phase;
        }

        private static readonly List<Membrane> _membranes = new List<Membrane>();

        private static void SpawnMembrane(Actor actor, float scale, Color tint)
        {
            try
            {
                if (CombatFxArt.Dust == null || CombatFxArt.Dust.Length == 0) return;
                Sprite sp = CombatFxArt.Dust[CombatFxArt.Dust.Length - 1];
                if (sp == null) return;
                float px = sp.pixelsPerUnit / (100f * Mathf.Max(1f, sp.rect.width));
                var p = CombatFxCore.Spawn(sp, actor.current_position, px, 9999f, FxLayer.Behind, -12);
                if (p == null) return;
                p.FollowActor = actor;
                p.FollowOffset = new Vector2(0f, 0.26f * scale);
                p.Lagged(0.03f);
                float sz = scale * 1.15f;
                p.Sized(sz, sz);
                p.YRatio = 1.2f;
                p.Color(new Color(tint.r, tint.g, tint.b, 0.15f),
                        new Color(tint.r, tint.g, tint.b, 0.06f));
                _membranes.Add(new Membrane
                {
                    A = actor, P = p, Tint = tint, Scale = sz,
                    Phase = UnityEngine.Random.Range(0f, 6.28f)
                });
                Track(actor, p);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void TickMembranes()
        {
            if (_membranes.Count == 0) return;
            float now = UnityEngine.Time.unscaledTime;
            for (int i = _membranes.Count - 1; i >= 0; i--)
            {
                var m = _membranes[i];
                if (m == null || m.P == null || m.A == null || !m.A.isAlive() || !m.P.Alive)
                {
                    _membranes.RemoveAt(i);
                    continue;
                }
                float s = Mathf.Sin(now * 2f + m.Phase);
                float sz = m.Scale * (1f + 0.06f * s);
                m.P.Sized(sz, sz);
                m.P.Color(new Color(m.Tint.r, m.Tint.g, m.Tint.b, 0.13f + 0.03f * s),
                          new Color(m.Tint.r, m.Tint.g, m.Tint.b, 0.05f));
            }
        }

        private static Color RealmAuraColor(int pTier)
        {
            if (pTier >= 13) return new Color(1f, 0.85f, 0.30f);
            if (pTier >= 12) return new Color(0.70f, 0.90f, 1f);
            if (pTier >= 11) return new Color(1f, 0.86f, 0.45f);
            if (pTier >= 9) return new Color(0.62f, 0.80f, 1f);
            return new Color(0.75f, 0.85f, 1f);
        }

        private static void SpawnTrail(Actor actor, float scale, Color tint)
        {
            try
            {
                int count = _trailShapes.Length;
                for (int i = 0; i < count; i++)
                {
                    Sprite sp = _trailShapes[i];
                    if (sp == null) continue;
                    float px = sp.pixelsPerUnit / (100f * Mathf.Max(1f, sp.rect.width));
                    var p = CombatFxCore.Spawn(sp, actor.current_position, px, 9999f, FxLayer.Top, 24 + i);
                    if (p == null) continue;
                    p.Loop = true;
                    p.FollowActor = actor;
                    p.FollowOffset = new Vector2(0f, 0.15f * scale);
                    p.Lagged(0.03f + i * 0.03f);
                    float sz = scale * (0.16f - 0.035f * i);
                    p.Sized(sz, sz);
                    float a = 0.50f - 0.15f * i;
                    p.Color(new Color(tint.r, tint.g, tint.b, a),
                            new Color(tint.r, tint.g, tint.b, a * 0.4f));
                    p.Spin = 12f;
                    Track(actor, p);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void Tick(float pDt)
        {
            TickMembranes();
        }

        public static void Prune()
        {
            if (_attached.Count <= 0) return;
            _pruneBuf.Clear();
            var dead = _pruneBuf;
            foreach (var k in _attached.Keys)
                if (k == null || !k.isAlive()) dead.Add(k);
            for (int i = 0; i < dead.Count; i++)
            {
                try { Code.Realm.Genome.GeneStatBonus.Forget(dead[i]); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                List<CombatFxParticle> parts;
                if (_auraParts.TryGetValue(dead[i], out parts) && parts != null)
                {
                    for (int j = 0; j < parts.Count; j++)
                    {
                        try { if (parts[j] != null) parts[j].Kill(); } catch (System.Exception) { }
                    }
                    parts.Clear();
                }
                _attached.Remove(dead[i]);
                _auraParts.Remove(dead[i]);
                _auraKey.Remove(dead[i]);
            }
        }
    }
}
