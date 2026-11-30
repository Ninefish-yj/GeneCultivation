using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ForceFieldDirector
    {
        private static readonly Dictionary<int, ForceField> _fields = new Dictionary<int, ForceField>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static int _nextId;

        public static int LiveCount => _fields.Count;

        public static int Attach(Actor actor, ForceFieldKind kind, float radius,
            float strength, float falloff, float life)
        {
            if (actor == null || !actor.isAlive()) return -1;
            if (_fields.Count >= MaxActive()) return -1;
            var f = new ForceField
            {
                Id = ++_nextId,
                Kind = kind,
                AnchorActor = actor,
                AnchorPoint = actor.current_position,
                Radius = Mathf.Max(0.01f, radius),
                Strength = strength,
                Falloff = Mathf.Clamp01(falloff),
                Life = Mathf.Max(0f, life)
            };
            _fields[f.Id] = f;
            return f.Id;
        }

        public static int AttachPoint(Vector2 point, ForceFieldKind kind, float radius,
            float strength, float falloff, float life)
        {
            if (_fields.Count >= MaxActive()) return -1;
            var f = new ForceField
            {
                Id = ++_nextId,
                Kind = kind,
                AnchorActor = null,
                AnchorPoint = point,
                Radius = Mathf.Max(0.01f, radius),
                Strength = strength,
                Falloff = Mathf.Clamp01(falloff),
                Life = Mathf.Max(0f, life)
            };
            _fields[f.Id] = f;
            return f.Id;
        }

        public static void Detach(int id)
        {
            if (id < 0 || !_fields.TryGetValue(id, out var f)) return;
            f.Active = false;
            _fields.Remove(id);
        }

        public static void Tick()
        {
            if (_fields.Count == 0) return;
            float dt = Time.unscaledDeltaTime;
            _removeBuf.Clear();

            foreach (var kv in _fields)
            {
                ForceField f = kv.Value;
                if (f.AnchorActor != null && !f.AnchorActor.isAlive())
                {
                    _removeBuf.Add(kv.Key);
                    continue;
                }
                f.Life -= dt;
                if (f.Life <= 0f)
                {
                    _removeBuf.Add(kv.Key);
                    continue;
                }
                ApplyField(f, dt);
            }

            for (int i = 0; i < _removeBuf.Count; i++) _fields.Remove(_removeBuf[i]);
            _removeBuf.Clear();
        }

        private static void ApplyField(ForceField f, float dt)
        {
            Vector2 center = f.Center;
            var live = CombatFxCore.LiveParticles;
            for (int i = 0; i < live.Count; i++)
            {
                CombatFxParticle p = live[i];
                if (p == null || !p.Alive || !p.RespondToForce) continue;

                Vector2 d = p.Pos - center;
                float dist = d.magnitude;
                if (dist > f.Radius) continue;

                float fall = f.Falloff > 0f ? 1f - f.Falloff * (dist / f.Radius) : 1f;
                fall = Mathf.Clamp01(fall);
                Vector2 dir = dist > 1e-6f ? d / dist : Vector2.zero;

                Vector2 radial;
                switch (f.Kind)
                {
                    case ForceFieldKind.Attract:
                        radial = -dir * f.Strength;
                        break;
                    case ForceFieldKind.GravityWell:
                        radial = -dir * f.Strength;
                        p.VZ -= f.Strength * 0.5f * fall * dt;
                        break;
                    default:
                        radial = dir * f.Strength;
                        break;
                }

                Vector2 add = radial * fall * dt;
                Vector2 newVel = p.Vel + add;
                if (!IsFinite(newVel)) continue;
                p.Vel = newVel;
            }
        }

        public static void Clear()
        {
            _fields.Clear();
            _removeBuf.Clear();
        }

        private static int MaxActive()
        {
            int pop = 0;
            try
            {
                if (World.world != null && World.world.units != null)
                    pop = World.world.units.units_only_alive.Count;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }

            if (pop > 800) return 4;
            if (pop > 300) return 6;
            return 8;
        }

        private static bool IsFinite(Vector2 v)
        {
            return !float.IsNaN(v.x) && !float.IsInfinity(v.x)
                && !float.IsNaN(v.y) && !float.IsInfinity(v.y);
        }
    }
}
