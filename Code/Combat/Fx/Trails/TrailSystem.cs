using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal sealed class TrailInstance
    {
        public int Id;
        public Actor AnchorActor;
        public CombatFxParticle AnchorParticle;
        public int AnchorParticleGen;
        public Vector2 AnchorPoint;
        public Sprite Art;
        public Color Tint;
        public float Width;
        public float SegLife;
        public int Order = 34;
        public bool Recording;
        public float FadeTimer;
        public float RecordTimer;
        public TrailRecorder Recorder;
        public Vector2 LastPos;
        public bool HasLast;
    }

    public static class TrailSystem
    {
        private const float MinStep = 0.04f;
        private const int DefaultPoints = 10;

        private static readonly Dictionary<int, TrailInstance> _trails = new Dictionary<int, TrailInstance>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static readonly List<Vector2> _pts = new List<Vector2>(DefaultPoints);
        private static int _nextId;

        public static int LiveCount => _trails.Count;

        public static int Start(Actor pActor, Sprite pArt, Color pTint, float pWidth, float pSegLife, float pRecordDur)
        {
            if (pActor == null || !pActor.isAlive()) return -1;
            var t = new TrailInstance
            {
                Id = ++_nextId,
                AnchorActor = pActor,
                AnchorPoint = pActor.current_position,
                Art = pArt ?? CombatFxArt.AtomBeam,
                Tint = pTint,
                Width = Mathf.Max(0.02f, pWidth),
                SegLife = Mathf.Max(0.05f, pSegLife),
                Recording = true,
                RecordTimer = Mathf.Max(0.05f, pRecordDur),
                Recorder = new TrailRecorder(DefaultPoints)
            };
            _trails[t.Id] = t;
            return t.Id;
        }

        public static int StartPoint(Vector2 pPoint, Sprite pArt, Color pTint, float pWidth, float pSegLife, float pRecordDur)
        {
            var t = new TrailInstance
            {
                Id = ++_nextId,
                AnchorActor = null,
                AnchorPoint = pPoint,
                Art = pArt ?? CombatFxArt.AtomBeam,
                Tint = pTint,
                Width = Mathf.Max(0.02f, pWidth),
                SegLife = Mathf.Max(0.05f, pSegLife),
                Recording = true,
                RecordTimer = Mathf.Max(0.05f, pRecordDur),
                Recorder = new TrailRecorder(DefaultPoints)
            };
            _trails[t.Id] = t;
            return t.Id;
        }

        public static int StartParticle(CombatFxParticle pParticle, Sprite pArt, Color pTint, float pWidth, float pSegLife, float pRecordDur)
        {
            if (pParticle == null || !pParticle.Alive) return -1;
            var t = new TrailInstance
            {
                Id = ++_nextId,
                AnchorParticle = pParticle,
                AnchorParticleGen = pParticle.Generation,
                AnchorPoint = pParticle.Pos,
                Art = pArt ?? CombatFxArt.AtomBeam,
                Tint = pTint,
                Width = Mathf.Max(0.02f, pWidth),
                SegLife = Mathf.Max(0.05f, pSegLife),
                Order = 31,
                Recording = true,
                RecordTimer = Mathf.Max(0.05f, pRecordDur),
                Recorder = new TrailRecorder(DefaultPoints)
            };
            _trails[t.Id] = t;
            return t.Id;
        }

        public static void Stop(int pId)
        {
            if (pId < 0 || !_trails.TryGetValue(pId, out var t)) return;
            t.Recording = false;
            t.FadeTimer = t.SegLife;
        }

        public static void Detach(int pId)
        {
            if (pId < 0 || !_trails.TryGetValue(pId, out var t)) return;
            t.Recording = false;
            _trails.Remove(pId);
        }

        public static void Tick()
        {
            if (_trails.Count == 0) return;
            float dt = Time.unscaledDeltaTime;
            float now = Time.unscaledTime;
            _removeBuf.Clear();

            foreach (var kv in _trails)
            {
                TrailInstance t = kv.Value;

                if ((t.AnchorActor != null && !t.AnchorActor.isAlive())
                    || (t.AnchorParticle != null && (!t.AnchorParticle.Alive
                        || !t.AnchorParticle.IsCurrent(t.AnchorParticleGen))))
                {
                    _removeBuf.Add(kv.Key);
                    continue;
                }

                if (t.Recording)
                {
                    t.RecordTimer -= dt;
                    if (t.RecordTimer <= 0f) Stop(t.Id);
                    Vector2 anchor = t.AnchorActor != null
                        ? FxAnchors.Of(t.AnchorActor, t.AnchorActor.current_position)
                        : (t.AnchorParticle != null ? t.AnchorParticle.Pos : t.AnchorPoint);
                    if (!t.HasLast || (anchor - t.LastPos).sqrMagnitude >= MinStep * MinStep)
                    {
                        t.Recorder.Sample(anchor, now);
                        t.LastPos = anchor;
                        t.HasLast = true;
                        SpawnLatestSegment(t);
                    }
                }
                else
                {
                    t.FadeTimer -= dt;
                    if (t.FadeTimer <= 0f) _removeBuf.Add(kv.Key);
                }
            }

            for (int i = 0; i < _removeBuf.Count; i++) _trails.Remove(_removeBuf[i]);
            _removeBuf.Clear();
        }

        private static void SpawnLatestSegment(TrailInstance t)
        {
            if (t.Recorder.Count < 2) return;
            t.Recorder.GetOrdered(_pts);
            Vector2 a = _pts[_pts.Count - 2];
            Vector2 b = _pts[_pts.Count - 1];
            Vector2 d = b - a;
            float len = d.magnitude;
            if (len < 1e-4f) return;

            Sprite art = t.Art != null ? t.Art : CombatFxArt.AtomBeam;
            Vector2 mid = (a + b) * 0.5f;
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

            CombatFxParticle p = CombatFxCore.Spawn(art, mid, 0.1f, t.SegLife, FxLayer.Top, t.Order);
            if (p == null) return;

            p.Vel = Vector2.zero;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;
            Color c0 = t.Tint; c0.a = t.Tint.a;
            Color c1 = t.Tint; c1.a = 0f;
            p.Grad = new[] { c0, c1 };

            float texW = Mathf.Max(1f, art.rect.width);
            float texH = Mathf.Max(1f, art.rect.height);
            float ppu = Mathf.Max(1f, art.pixelsPerUnit);
            p.Tr.localScale = new Vector3(len * ppu / texW, t.Width * ppu / texH, 1f);
            p.Rot = ang;
            p.Tr.localRotation = Quaternion.Euler(0f, 0f, ang);
            p.LockTransform = true;
        }

        public static void Clear()
        {
            _trails.Clear();
            _removeBuf.Clear();
            _pts.Clear();
        }
    }
}
