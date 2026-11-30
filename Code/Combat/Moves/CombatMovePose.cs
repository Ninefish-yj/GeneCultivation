using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Moves
{
    internal sealed class PoseState
    {
        public float OriginX;
        public float OriginY;
        public float PeakX;
        public float PeakY;
        public float Timer;
        public float Dur;
        public int Curve;
        public bool SlamBounce;
        public Vector2[] Track;
    }

    public static class CombatMovePose
    {
        internal static readonly Dictionary<Actor, PoseState> _poses = new Dictionary<Actor, PoseState>();
        private static readonly List<Actor> _deadBuffer = new List<Actor>();

        private static readonly Vector2[] TrackDash = { new Vector2(0f, 0f), new Vector2(0.30f, 1.10f), new Vector2(0.55f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackSwing = { new Vector2(0f, 0f), new Vector2(0.32f, 1f), new Vector2(0.52f, 0.84f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackSlam = { new Vector2(0f, 0f), new Vector2(0.34f, 1f), new Vector2(0.55f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackLift = { new Vector2(0f, 0f), new Vector2(0.42f, 1f), new Vector2(0.76f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackRecoil = { new Vector2(0f, 0f), new Vector2(0.24f, 1f), new Vector2(0.48f, 0.70f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackNudge = { new Vector2(0f, 0f), new Vector2(0.30f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackThrow = { new Vector2(0f, 0f), new Vector2(0.32f, 1f), new Vector2(0.62f, 0.74f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackPull = { new Vector2(0f, 0f), new Vector2(0.36f, 1.05f), new Vector2(0.60f, 0.94f), new Vector2(1f, 0f) };


        public static void Dash(Actor a, Vector2 dir, float dist, float dur = 0.2f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * dist,
                PeakY = 0.12f,
                Timer = dur,
                Dur = dur,
                Curve = 1,
                Track = TrackDash
            });
        }

        public static void Swing(Actor a, Vector2 dir, float dist = 0.22f, float dur = 0.18f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * dist * 0.6f,
                PeakY = 0.08f,
                Timer = dur,
                Dur = dur,
                Curve = 2,
                Track = TrackSwing
            });
        }

        public static void Slam(Actor a, Vector2 dir, float dist, float dur = 0.24f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * dist,
                PeakY = -0.1f,
                Timer = dur,
                Dur = dur,
                Curve = 1,
                SlamBounce = true,
                Track = TrackSlam
            });
        }

        public static void Lift(Actor a, float height = 0.3f, float dur = 0.5f)
        {
            if (a == null) return;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = 0f,
                PeakY = height,
                Timer = dur,
                Dur = dur,
                Curve = 2,
                Track = TrackLift
            });
        }

        public static void Recoil(Actor a, Vector2 dir, float dist = 0.18f, float dur = 0.16f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = -n.x * dist,
                PeakY = 0.05f,
                Timer = dur,
                Dur = dur,
                Curve = 1,
                Track = TrackRecoil
            });
        }

        public static void Nudge(Actor a, Vector2 dir, float dur = 0.12f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * 0.1f,
                PeakY = 0.04f,
                Timer = dur,
                Dur = dur,
                Curve = 1,
                Track = TrackNudge
            });
        }

        public static void GrabPull(Actor a, Vector2 dir, float dist, float dur = 0.22f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * Mathf.Min(dist, 1.4f),
                PeakY = 0.18f,
                Timer = dur,
                Dur = dur,
                Curve = 1,
                Track = TrackPull
            });
        }

        public static void ThrowAway(Actor a, Vector2 dir, float dist, float dur = 0.5f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * Mathf.Min(dist, 2.2f),
                PeakY = 0.55f,
                Timer = dur,
                Dur = dur,
                Curve = 0,
                Track = TrackThrow
            });
        }

        public static bool IsActive(Actor a)
        {
            return a != null && _poses.ContainsKey(a);
        }

        public static void Release(Actor a)
        {
            if (a == null) return;
            if (_poses.TryGetValue(a, out var old))
                a.move_jump_offset = new Vector2(old.OriginX, old.OriginY);
            _poses.Remove(a);
        }


        private static void Apply(Actor a, PoseState s)
        {
            if (_poses.ContainsKey(a)) Restore(a);
            _poses[a] = s;
            a.move_jump_offset = new Vector2(s.OriginX, s.OriginY);
        }

        private static void Restore(Actor a)
        {
            if (_poses.TryGetValue(a, out var old))
                a.move_jump_offset = new Vector2(old.OriginX, old.OriginY);
            _poses.Remove(a);
        }

        public static void Tick(float dt)
        {
            if (_poses.Count == 0) return;
            List<Actor> dead = _deadBuffer;
            dead.Clear();
            foreach (var kv in _poses)
            {
                Actor a = kv.Key;
                PoseState s = kv.Value;
                if (a == null || !a.isAlive())
                {
                    dead.Add(kv.Key);
                    continue;
                }
                s.Timer -= dt;
                float elapsed = s.Dur > 0f ? Mathf.Clamp01(1f - s.Timer / s.Dur) : 1f;
                float k = s.Track != null && s.Track.Length > 1
                    ? SampleTrack(s.Track, elapsed)
                    : CurveEase(1f - elapsed, s.Curve);
                float x = s.OriginX + s.PeakX * k;
                float y = s.OriginY + s.PeakY * k;
                float remain = 1f - elapsed;
                if (s.SlamBounce && remain < 0.12f)
                {
                    float bounce = (0.12f - remain) / 0.12f;
                    y += 0.06f * bounce;
                    x -= s.PeakX * 0.18f * bounce;
                }
                a.move_jump_offset = new Vector2(x, y);
                if (s.Timer <= 0f)
                {
                    a.move_jump_offset = new Vector2(s.OriginX, s.OriginY);
                    dead.Add(kv.Key);
                }
            }
            foreach (var k in dead) _poses.Remove(k);
        }

        internal static float SampleTrack(Vector2[] keys, float t)
        {
            if (keys == null || keys.Length == 0) return 1f;
            if (keys.Length == 1) return keys[0].y;
            t = Mathf.Clamp01(t);
            if (t <= keys[0].x) return keys[0].y;
            for (int i = 1; i < keys.Length; i++)
            {
                if (t <= keys[i].x)
                {
                    float span = keys[i].x - keys[i - 1].x;
                    float f = span > 0.0001f ? (t - keys[i - 1].x) / span : 1f;
                    f = f * f * (3f - 2f * f);
                    return Mathf.Lerp(keys[i - 1].y, keys[i].y, f);
                }
            }
            return keys[keys.Length - 1].y;
        }

        private static float CurveEase(float t, int curve)
        {
            switch (curve)
            {
                case 1: return 1f - Mathf.Pow(1f - t, 2.2f);
                case 2: return t * t * (3f - 2f * t);
                default: return t;
            }
        }

        public static void ClearAll()
        {
            foreach (var kv in _poses)
                if (kv.Key != null)
                    kv.Key.move_jump_offset = new Vector2(kv.Value.OriginX, kv.Value.OriginY);
            _poses.Clear();
        }
    }
}
