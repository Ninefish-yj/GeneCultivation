using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class DragonSerpentFx
    {
        private const int DefaultSegments = 16;
        private const float DefaultLife = 2.2f;

        private sealed class Entry
        {
            public DragonSerpentState State;
            public DragonSerpentRig Rig;
        }

        private static readonly Dictionary<int, Entry> _dragons = new Dictionary<int, Entry>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static int _nextId;

        public static int LiveCount => _dragons.Count;

        public static int Start(Actor actor, Color bodyColor, Color headColor, float life = DefaultLife)
        {
            if (actor == null || !actor.isAlive()) return -1;
            Vector2 anchor = FxAnchors.Of(actor, actor.current_position)
                             + new Vector2(0f, FxAnchors.BodyCenterOffset);
            return SpawnInstance(actor, anchor, bodyColor, headColor, life);
        }

        public static int StartPoint(Vector2 anchor, Color bodyColor, Color headColor, float life = DefaultLife)
            => SpawnInstance(null, anchor, bodyColor, headColor, life);

        private static int SpawnInstance(Actor actor, Vector2 anchor, Color bodyColor, Color headColor, float life)
        {
            var state = new DragonSerpentState(DefaultSegments, 1.6f, 0.85f, 0.9f, 2.2f, 0.6f, life, bodyColor, headColor)
            {
                AnchorActor = actor,
                AnchorPoint = anchor
            };
            var rig = new DragonSerpentRig(state.Segments);
            if (!CreateParticles(state, rig)) return -1;
            int id = ++_nextId;
            _dragons[id] = new Entry { State = state, Rig = rig };
            return id;
        }


        private static bool CreateParticles(DragonSerpentState state, DragonSerpentRig rig)
        {
            state.ComputeNodes(state.AnchorPoint);
            Sprite beam = CombatFxArt.AtomBeam;
            Sprite orb = CombatFxArt.AtomOrb;
            Sprite strand = CombatFxArt.AtomStrand;

            for (int i = 0; i < rig.Body.Length; i++)
            {
                CombatFxParticle p = CombatFxCore.Spawn(beam, (state.Nodes[i] + state.Nodes[i + 1]) * 0.5f,
                    0.1f, state.Life, FxLayer.Cine, 30);
                if (p == null) { ReleaseRig(rig); return false; }
                Configure(p);
                rig.Body[i] = p;
                rig.BodyGen[i] = p.Generation;
            }

            rig.Head = CombatFxCore.Spawn(orb, state.Nodes[state.Segments - 1], 0.1f, state.Life, FxLayer.Cine, 31);
            if (rig.Head == null) { ReleaseRig(rig); return false; }
            Configure(rig.Head);
            rig.HeadGen = rig.Head.Generation;

            for (int m = 0; m < rig.Mane.Length; m++)
            {
                rig.Mane[m] = CombatFxCore.Spawn(strand, state.Nodes[state.Segments - 1], 0.1f, state.Life, FxLayer.Cine, 29);
                if (rig.Mane[m] == null) { ReleaseRig(rig); return false; }
                Configure(rig.Mane[m]);
                rig.ManeGen[m] = rig.Mane[m].Generation;
            }
            ApplyPose(state, rig);
            return true;
        }

        private static void Configure(CombatFxParticle p)
        {
            p.Vel = Vector2.zero;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;
            p.FollowActor = null;
            p.Cine = true;
            p.BlendMode = FxBlend.Additive;
            p.AnchorBone = FxAnchor.Center;
        }


        public static void Tick()
        {
            if (_dragons.Count == 0) return;
            float dt = Time.unscaledDeltaTime;
            _removeBuf.Clear();

            foreach (var kv in _dragons)
            {
                Entry entry = kv.Value;
                DragonSerpentState state = entry.State;

                if (state.AnchorActor != null && !state.AnchorActor.isAlive())
                {
                    ReleaseRig(entry.Rig);
                    _removeBuf.Add(kv.Key);
                    continue;
                }

                state.Age += dt;
                if (state.Age >= state.Life)
                {
                    ReleaseRig(entry.Rig);
                    _removeBuf.Add(kv.Key);
                    continue;
                }

                Vector2 anchor = state.AnchorActor != null
                    ? FxAnchors.Of(state.AnchorActor, state.AnchorActor.current_position)
                      + new Vector2(0f, FxAnchors.BodyCenterOffset)
                    : state.AnchorPoint;
                state.ComputeNodes(anchor);
                ApplyPose(state, entry.Rig);
            }

            for (int i = 0; i < _removeBuf.Count; i++) _dragons.Remove(_removeBuf[i]);
            _removeBuf.Clear();
        }

        private static void ApplyPose(DragonSerpentState state, DragonSerpentRig rig)
        {
            float env = state.Envelope;
            Sprite beam = CombatFxArt.AtomBeam;
            Sprite strand = CombatFxArt.AtomStrand;

            for (int i = 0; i < rig.Body.Length; i++)
            {
                CombatFxParticle p = rig.Body[i];
                if (p == null || !p.IsCurrent(rig.BodyGen[i])) continue;
                float u = (float)i / rig.Body.Length;
                Color col = Color.Lerp(state.BodyColor, state.HeadColor, u);
                col.a *= Mathf.Lerp(0.55f, 0.95f, u) * env;
                SetEnvelopeColor(p, col);
                LayoutSegment(p, beam, state.Nodes[i], state.Nodes[i + 1],
                    0.045f * (0.35f + 0.65f * u));
            }

            CombatFxParticle head = rig.Head;
            if (head != null && head.IsCurrent(rig.HeadGen))
            {
                SetEnvelopeColor(head, state.HeadColor);
                head.Pos = state.Nodes[state.Segments - 1];
                Sprite orb = CombatFxArt.AtomOrb;
                float texW = Mathf.Max(1f, orb.rect.width);
                float ppu = Mathf.Max(1f, orb.pixelsPerUnit);
                float diam = 0.22f;
                head.Tr.localScale = new Vector3(diam * ppu / texW, diam * ppu / texW, 1f);
                head.LockTransform = true;
            }

            Vector2 hp = state.Nodes[state.Segments - 1];
            Vector2 prev = state.Nodes[state.Segments - 2];
            float baseAng = Mathf.Atan2(hp.y - prev.y, hp.x - prev.x) + Mathf.PI;
            float[] spreads = { -0.35f, 0f, 0.35f };
            for (int m = 0; m < rig.Mane.Length; m++)
            {
                CombatFxParticle p = rig.Mane[m];
                if (p == null || !p.IsCurrent(rig.ManeGen[m])) continue;
                float ang = baseAng + spreads[m];
                Vector2 tip = hp + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 0.12f;
                Color col = state.BodyColor;
                col.a *= 0.5f * env;
                SetEnvelopeColor(p, col);
                LayoutSegment(p, strand, hp, tip, 0.014f);
            }
        }

        private static void LayoutSegment(CombatFxParticle p, Sprite art, Vector2 a, Vector2 b, float width)
        {
            Vector2 d = b - a;
            float len = Mathf.Max(1e-4f, d.magnitude);
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            p.Pos = (a + b) * 0.5f;
            p.Vel = Vector2.zero;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;

            float texW = Mathf.Max(1f, art.rect.width);
            float texH = Mathf.Max(1f, art.rect.height);
            float ppu = Mathf.Max(1f, art.pixelsPerUnit);
            p.Tr.localScale = new Vector3(len * ppu / texW, width * ppu / texH, 1f);
            p.Rot = ang;
            p.Tr.localRotation = Quaternion.Euler(0f, 0f, ang);
            p.LockTransform = true;
        }

        private static void SetEnvelopeColor(CombatFxParticle p, Color color)
        {
            Color c0 = color; c0.a = 0f;
            Color c1 = color;
            Color c2 = color; c2.a = 0f;
            p.Grad = new[] { c0, c1, c2 };
        }


        private static void ReleaseRig(DragonSerpentRig rig)
        {
            for (int i = 0; i < rig.Body.Length; i++) { Kill(rig.Body[i], rig.BodyGen[i]); rig.Body[i] = null; }
            Kill(rig.Head, rig.HeadGen); rig.Head = null;
            for (int m = 0; m < rig.Mane.Length; m++) { Kill(rig.Mane[m], rig.ManeGen[m]); rig.Mane[m] = null; }
        }

        // 仅当代际仍匹配时才 Kill：句柄已被回收复用给新特效时，不得把新特效误杀。
        private static void Kill(CombatFxParticle p, int gen) { if (p != null && p.IsCurrent(gen)) p.Kill(); }

        public static void Clear()
        {
            foreach (var kv in _dragons) ReleaseRig(kv.Value.Rig);
            _dragons.Clear();
            _removeBuf.Clear();
        }
    }
}
