
using System.Collections.Generic;
using UnityEngine;
using Code.Realm;

namespace Code.Combat.Fx
{
    public static class DomainFieldFx
    {
        // #422 挂账（领域层实机接入，本切片 #425 不落地）：
        // 遍历 CopyActive 时按单位身份 + 段位解析专属领域规格——
        //   AbilityCodexIdentity.Get(a) 取绑定条目、AbilityCodexStages.StageOf(a) 取段位，
        //   经 CodexDomainRecordCache.Get((entryId, stage)) 取领域记录；条目为空或无规格时，
        //   回落现有 ElementTraceFx 元素通用门面（兜底路径保留）。
        // 此处只预留接口位/注释位，不写实机盘片/环/核心编排逻辑。

        private const int MIN_TIER = 6;
        private const int AURA_TAKEOVER_TIER = 11;
        private const float VISUAL_RADIUS = 4f;
        private const float FADE_SECONDS = 1.1f;
        private const float ENTER_SECONDS = 0.4f;
        private const float PULSE_EVERY = 1.6f;
        private const float MOTE_EVERY = 0.45f;
        private const float EDGE_EVERY = 0.5f;

        internal sealed class TrackState
        {
            public Actor Actor;
            public long Id;
            public string Element;
            public float Alpha;
            public float BornAt;
            public bool Suppressed;
            public CombatFxParticle Veil;
            public CombatFxParticle Ring;
            public CombatFxParticle Core;
            public float NextPulse;
            public float NextMote;
            public float NextEdge;
        }

        internal static readonly Dictionary<long, TrackState> _tracked = new Dictionary<long, TrackState>();
        private static readonly List<long> _removeBuf = new List<long>();
        private static readonly List<Actor> _activeBuf = new List<Actor>(64);
        private static readonly HashSet<long> _activeIds = new HashSet<long>();

        public static int LiveCount => _tracked.Count;

        public static void Tick()
        {
            if (!Code.Core.PerfGovernor.ShowUnitAura) { if (_tracked.Count > 0) Clear(); return; }

            DSDomainSystem.CopyActive(_activeBuf);

            _activeIds.Clear();
            foreach (Actor a in _activeBuf)
            {
                if (a == null || !a.isAlive() || a.data == null) continue;
                long id = a.data.id;
                if (id < 0) continue;
                int tier = Code.Data.CultivationData.GetRealmTier(a);
                if (tier < MIN_TIER) continue;
                _activeIds.Add(id);

                if (!_tracked.TryGetValue(id, out TrackState st))
                {
                    if (_tracked.Count >= MaxActive()) continue;
                    st = new TrackState
                    {
                        Actor = a,
                        Id = id,
                        BornAt = Time.unscaledTime
                    };
                    _tracked[id] = st;
                }
            }

            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                TrackState st = kv.Value;
                if (st.Actor == null || !st.Actor.isAlive() || !_activeIds.Contains(st.Id))
                {
                    _removeBuf.Add(st.Id);
                    continue;
                }
                if (!UpdateOne(st)) _removeBuf.Add(st.Id);
            }
            for (int i = 0; i < _removeBuf.Count; i++)
            {
                KillParticles(_tracked[_removeBuf[i]]);
                _tracked.Remove(_removeBuf[i]);
            }
        }

        public static void Clear()
        {
            foreach (var kv in _tracked) KillParticles(kv.Value);
            _tracked.Clear();
            _activeIds.Clear();
        }

        internal static void PruneDead(HashSet<long> pAliveIds)
        {
            if (_tracked.Count == 0) return;
            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                if (!pAliveIds.Contains(kv.Key)) _removeBuf.Add(kv.Key);
            }
            for (int i = 0; i < _removeBuf.Count; i++)
            {
                TrackState st;
                if (!_tracked.TryGetValue(_removeBuf[i], out st)) continue;
                KillParticles(st);
                _tracked.Remove(_removeBuf[i]);
            }
        }


        private static int MaxActive()
        {
            int pop = 0;
            try { if (World.world != null && World.world.units != null) pop = World.world.units.units_only_alive.Count; }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (pop > 800) return 8;
            if (pop > 400) return 12;
            if (pop > 150) return 18;
            return 24;
        }

        private static bool UpdateOne(TrackState st)
        {
            Actor a = st.Actor;
            if (a == null || !a.isAlive()) return false;

            int tier = Code.Data.CultivationData.GetRealmTier(a);
            if (tier < MIN_TIER) return false;

            bool bookOnly = tier >= AURA_TAKEOVER_TIER;

            st.Suppressed = DSDomainSystem.IsSuppressedCached(a);
            string el = ElementTraceFx.PrimaryElement(a);
            st.Element = el;

            float now = Time.unscaledTime;
            float enter = Mathf.Clamp01((now - st.BornAt) / ENTER_SECONDS);
            st.Alpha = Mathf.MoveTowards(st.Alpha, 1f, Time.deltaTime / FADE_SECONDS);
            float alpha = st.Alpha * enter;
            if (st.Suppressed) alpha *= 0.55f;

            Color c = ElementTraceFx.ColorFor(a, new Color(0.95f, 0.82f, 0.42f));
            Vector2 pos = a.current_position;
            Vector2 jitter = st.Suppressed
                ? new Vector2(Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f))
                : Vector2.zero;

            if (bookOnly)
            {
                KillProgrammatic(st);
                return true;
            }

            if (st.Veil == null || st.Veil.Life <= 0.01f) SpawnVeil(st, c);
            if (st.Ring == null || st.Ring.Life <= 0.01f) SpawnRing(st, c);
            if (st.Core == null || st.Core.Life <= 0.01f) SpawnCore(st, c);

            float diameter = VISUAL_RADIUS * 2f;
            float breathe = 1f + 0.06f * Mathf.Sin(now * 2.3f);

            if (st.Veil != null && st.Veil.Alive)
            {
                st.Veil.Pos = pos;
                st.Veil.Sized(diameter * (0.5f + 0.5f * enter), diameter);
                st.Veil.Color(new Color(c.r, c.g, c.b, 0.12f * alpha), new Color(c.r, c.g, c.b, 0.05f * alpha));
            }
            if (st.Ring != null && st.Ring.Alive)
            {
                st.Ring.Pos = pos + jitter;
                st.Ring.Sized(diameter * (0.5f + 0.5f * enter), diameter);
                st.Ring.Color(new Color(c.r, c.g, c.b, 0.55f * alpha), new Color(c.r, c.g, c.b, 0f));
                st.Ring.Spin = 1.2f;
            }
            if (st.Core != null && st.Core.Alive)
            {
                st.Core.Pos = pos + jitter;
                st.Core.Sized(0.55f * breathe, 0.55f * breathe);
                st.Core.Color(new Color(c.r, c.g, c.b, 0.8f * alpha), new Color(c.r, c.g, c.b, 0f));
            }

            st.NextPulse -= Time.deltaTime;
            if (st.NextPulse <= 0f && alpha > 0.3f && CombatFxCore.OnScreen(pos, 5f))
            {
                st.NextPulse = PULSE_EVERY;
                SpawnPulse(pos, c, alpha);
            }

            st.NextEdge -= Time.deltaTime;
            if (st.NextEdge <= 0f && alpha > 0.3f && CombatFxCore.OnScreen(pos, 5f))
            {
                st.NextEdge = EDGE_EVERY;
                SpawnEdgeSpark(pos, c, alpha);
            }

            st.NextMote -= Time.deltaTime;
            if (st.NextMote <= 0f && alpha > 0.3f && CombatFxCore.OnScreen(pos, 5f))
            {
                st.NextMote = MOTE_EVERY;
                SpawnMote(pos, c, st.Element, alpha);
            }
            return true;
        }

        private static void KillProgrammatic(TrackState st)
        {
            if (st.Veil == null && st.Ring == null && st.Core == null) return;
            try { if (st.Veil != null) st.Veil.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Ring != null) st.Ring.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Core != null) st.Core.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            st.Veil = null;
            st.Ring = null;
            st.Core = null;
        }

        private static void SpawnVeil(TrackState st, Color c)
        {
            try
            {
                Sprite sp = CombatFxArt.DomainVeil;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Actor.current_position, 1f / 100f, 9999f, FxLayer.Ground, 2);
                if (p == null) return;
                p.Sized(VISUAL_RADIUS * 2f, VISUAL_RADIUS * 2f);
                st.Veil = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnEdgeSpark(Vector2 center, Color c, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.AtomSpark;
                if (sp == null) return;
                float ang = Random.Range(0f, Mathf.PI * 2f);
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                Vector2 at = center + dir * VISUAL_RADIUS;
                float turn = Random.value < 0.5f ? 1f : -1f;
                Vector2 tangent = new Vector2(-dir.y, dir.x) * turn;
                var p = CombatFxCore.Spawn(sp, at, 1f / 100f, 0.7f, FxLayer.Ground, 4);
                if (p == null) return;
                p.Sized(0.14f, 0.14f);
                p.Moving(tangent * 1.4f, 0f, 1.5f, 0f);
                p.Color(new Color(c.r, c.g, c.b, 0.75f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnRing(TrackState st, Color c)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1 ? CombatFxArt.Rings[1] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Actor.current_position, 1f / 100f, 9999f, FxLayer.Ground, 3);
                if (p == null) return;
                p.Sized(VISUAL_RADIUS, VISUAL_RADIUS * 2f);
                st.Ring = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnCore(TrackState st, Color c)
        {
            try
            {
                Sprite sp = CombatFxArt.AtomOrb;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Actor.current_position, 1f / 100f, 9999f, FxLayer.Ground, 2);
                if (p == null) return;
                p.Sized(0.55f, 0.55f);
                st.Core = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnPulse(Vector2 center, Color c, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0 ? CombatFxArt.Rings[0] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, center, 1f / 100f, 0.9f, FxLayer.Ground, 3);
                if (p == null) return;
                p.Sized(0.5f, VISUAL_RADIUS * 2.2f);
                p.Color(new Color(c.r, c.g, c.b, 0.5f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnMote(Vector2 center, Color c, string element, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.AtomSpark;
                if (sp == null) return;
                float side = Random.value < 0.5f ? -1f : 1f;
                Vector2 at = center + new Vector2(side * VISUAL_RADIUS * 0.5f, Random.Range(-0.2f, 0.3f));
                var p = CombatFxCore.Spawn(sp, at, 1f / 100f, 0.6f, FxLayer.Ground, 4);
                if (p == null) return;
                p.Sized(0.15f, 0.15f);
                float vertical = MoteVertical(element);
                p.Moving(new Vector2(side * 0.3f, vertical * 1.2f), 0f, 2f, 0f);
                p.Color(new Color(c.r, c.g, c.b, 0.8f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static float MoteVertical(string element)
        {
            switch (element)
            {
                case "fire":
                case "light":
                case "wind":
                case "thunder":
                case "spirit":
                    return 1f;
                case "earth":
                case "water":
                case "wood":
                case "metal":
                case "dark":
                case "blood":
                case "ice":
                case "machine":
                    return -1f;
                default:
                    return 0.3f;
            }
        }

        private static void KillParticles(TrackState st)
        {
            if (st.Veil == null && st.Ring == null && st.Core == null) return;
            try { if (st.Veil != null) st.Veil.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Ring != null) st.Ring.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Core != null) st.Core.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            st.Veil = null;
            st.Ring = null;
            st.Core = null;
        }
    }
}
