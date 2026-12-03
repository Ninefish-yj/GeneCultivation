
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class DomainAuraFx
    {
        // #422 挂账（领域层实机接入，本切片 #425 不落地）：
        // 光环遍历同样按单位身份 + 段位解析专属领域规格——
        //   AbilityCodexIdentity.Get(a) 取绑定条目、AbilityCodexStages.StageOf(a) 取段位，
        //   经 CodexDomainRecordCache.Get((entryId, stage)) 取领域记录；条目为空或无规格时，
        //   回落现有 ElementTraceFx 元素通用门面（兜底路径保留）。
        // 此处只预留接口位/注释位，不写实机光环/环绕件编排逻辑。

        private const int MIN_TIER = 11;
        private const float COMBAT_MEMORY = 3.5f;
        private const float FADE_SECONDS = 1.1f;
        private const float SCAN_INTERVAL = 0.8f;
        private const float PULSE_EVERY = 1.2f;
        private const float MOTE_EVERY = 0.4f;
        private const float RADIUS_TILES = 4f;

        internal sealed class TrackState
        {
            public Actor Actor;
            public long Id;
            public int Tier;
            public string Element;
            public float CombatUntil;
            public float Alpha;
            public float NextPulse;
            public float NextMote;
            public Vector2 Anchor;
            public CombatFxParticle Disk;
            public CombatFxParticle Ring;
        }

        internal static readonly Dictionary<long, TrackState> _tracked = new Dictionary<long, TrackState>();
        private static readonly List<long> _removeBuf = new List<long>();
        private static float _nextScan;

        public static int LiveCount => _tracked.Count;

        public static void Track(Actor actor)
        {
            if (actor == null || actor.data == null) return;
            long id = actor.data.id;
            if (id < 0) return;
            TrackState st;
            if (!_tracked.TryGetValue(id, out st))
            {
                if (_tracked.Count >= MaxActive()) return;
                int tier = Code.Data.CultivationData.GetRealmTier(actor);
                if (tier < MIN_TIER) return;
                st = new TrackState { Actor = actor, Id = id, Tier = tier, Anchor = actor.current_position };
                _tracked[id] = st;
            }
            st.CombatUntil = Time.unscaledTime + COMBAT_MEMORY;
        }

        public static void Tick()
        {
            if (!Code.Core.PerfGovernor.ShowUnitAura) { if (_tracked.Count > 0) Clear(); return; }

            float now = Time.unscaledTime;
            ScanWorld(now);

            if (_tracked.Count == 0) return;

            _removeBuf.Clear();
            foreach (var kv in _tracked)
            {
                if (!UpdateOne(kv.Value, now)) _removeBuf.Add(kv.Key);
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
            _nextScan = 0f;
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

        internal static void ClearForActor(Actor actor)
        {
            if (actor == null || actor.data == null) return;
            long id = actor.data.id;
            TrackState st;
            if (!_tracked.TryGetValue(id, out st)) return;
            KillParticles(st);
            _tracked.Remove(id);
        }


        private static int MaxActive()
        {
            int pop = 0;
            try { if (World.world != null && World.world.units != null) pop = World.world.units.units_only_alive.Count; } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            if (pop > 800) return 8;
            if (pop > 400) return 12;
            if (pop > 150) return 18;
            return 24;
        }

        private static void ScanWorld(float now)
        {
            if (now < _nextScan) return;
            _nextScan = now + SCAN_INTERVAL;
            if (World.world == null || World.world.units == null) return;
            if (_tracked.Count >= MaxActive()) return;

            try
            {
                var units = World.world.units.units_only_alive;
                if (units == null) return;
                for (int i = 0; i < units.Count && _tracked.Count < MaxActive(); i++)
                {
                    Actor a = units[i];
                    if (a == null || !a.isAlive() || a.data == null) continue;
                    long id = a.data.id;
                    if (id < 0 || _tracked.ContainsKey(id)) continue;
                    int tier = Code.Data.CultivationData.GetRealmTier(a);
                    if (tier < MIN_TIER) continue;
                    if (!CombatFxCore.OnScreen(a.current_position, 4f)) continue;
                    if (!a.isFighting()) continue;
                    var st = new TrackState { Actor = a, Id = id, Tier = tier, CombatUntil = now + COMBAT_MEMORY, Anchor = a.current_position };
                    _tracked[id] = st;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static bool UpdateOne(TrackState st, float now)
        {
            if (st.Actor == null || !st.Actor.isAlive()) return false;

            int tier = Code.Data.CultivationData.GetRealmTier(st.Actor);
            if (tier < MIN_TIER) return false;

            bool fighting = st.Actor.isFighting() || now < st.CombatUntil;
            float targetAlpha = fighting ? 1f : 0f;
            st.Alpha = Mathf.MoveTowards(st.Alpha, targetAlpha, Time.deltaTime / FADE_SECONDS);
            if (!fighting && st.Alpha <= 0.01f) return false;

            float stay = RADIUS_TILES * 0.85f;
            if ((st.Actor.current_position - st.Anchor).sqrMagnitude > stay * stay)
            {
                KillParticles(st);
                st.Anchor = st.Actor.current_position;
            }

            if (st.Disk == null || st.Disk.Life <= 0.01f)
            {
                SpawnDisk(st, tier);
                if (st.Disk == null) return true;
            }
            if (st.Ring == null || st.Ring.Life <= 0.01f)
            {
                SpawnRing(st, tier);
            }

            string element = ElementTraceFx.PrimaryElement(st.Actor);
            if (tier != st.Tier || element != st.Element)
            {
                KillParticles(st);
                st.Tier = tier;
                st.Element = element;
                return true;
            }

            Color c = ElementTraceFx.ColorFor(st.Actor, new Color(0.95f, 0.82f, 0.42f));
            float breathe = 1f + 0.03f * Mathf.Sin(now * 2.1f);

            if (st.Disk != null && st.Disk.Alive)
            {
                float diskAlpha = 0.22f * st.Alpha * breathe;
                st.Disk.Color(new Color(c.r, c.g, c.b, diskAlpha));
                st.Disk.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
            }
            if (st.Ring != null && st.Ring.Alive)
            {
                float ringAlpha = 0.6f * st.Alpha;
                st.Ring.Color(new Color(c.r, c.g, c.b, ringAlpha), new Color(c.r, c.g, c.b, 0f));
                st.Ring.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
                st.Ring.Spin = 1.5f;
            }

            st.NextPulse -= Time.deltaTime;
            if (st.NextPulse <= 0f && st.Alpha > 0.3f && CombatFxCore.OnScreen(st.Actor.current_position, 5f))
            {
                st.NextPulse = PULSE_EVERY;
                SpawnPulse(st.Anchor, c, st.Alpha);
            }

            st.NextMote -= Time.deltaTime;
            if (st.NextMote <= 0f && st.Alpha > 0.3f && CombatFxCore.OnScreen(st.Actor.current_position, 5f))
            {
                st.NextMote = MOTE_EVERY;
                SpawnMote(st.Anchor, c);
            }
            return true;
        }

        private static void SpawnDisk(TrackState st, int tier)
        {
            try
            {
                Sprite sp = ElementSigilFx.GetSprite(st.Element ?? "", tier);
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Anchor, 1f / 160f, 9999f, FxLayer.Ground, 5);
                if (p == null) return;
                p.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
                st.Disk = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnRing(TrackState st, int tier)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 1 ? CombatFxArt.Rings[1] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, st.Anchor, 1f / 100f, 9999f, FxLayer.Ground, 6);
                if (p == null) return;
                p.Sized(RADIUS_TILES * 2f, RADIUS_TILES * 2f);
                p.Spin = 1.5f;
                st.Ring = p;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnPulse(Vector2 center, Color c, float alpha)
        {
            try
            {
                Sprite sp = CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 0 ? CombatFxArt.Rings[0] : null;
                if (sp == null) return;
                var p = CombatFxCore.Spawn(sp, center, 1f / 100f, 0.9f, FxLayer.Ground, 7);
                if (p == null) return;
                p.Sized(0.5f, RADIUS_TILES * 2.2f);
                p.Color(new Color(c.r, c.g, c.b, 0.5f * alpha), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void SpawnMote(Vector2 center, Color c)
        {
            try
            {
                float side = Random.value < 0.5f ? -1f : 1f;
                Vector2 at = center + new Vector2(side * RADIUS_TILES * 0.5f, Random.Range(-0.2f, 0.3f));
                var p = CombatFxCore.Spawn(CombatFxArt.Rings != null && CombatFxArt.Rings.Length > 2 ? CombatFxArt.Rings[2] : null, at, 1f / 100f, 0.6f, FxLayer.Ground, 8);
                if (p == null) return;
                p.Sized(0.15f, 0.15f);
                p.Moving(new Vector2(side * 0.3f, 1.2f), 0f, 2f);
                p.Color(new Color(c.r, c.g, c.b, 0.8f), new Color(c.r, c.g, c.b, 0f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void KillParticles(TrackState st)
        {
            try { if (st.Disk != null) st.Disk.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try { if (st.Ring != null) st.Ring.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            st.Disk = null;
            st.Ring = null;
        }
    }
}
