using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ParticleFieldDirector
    {
        private static readonly Dictionary<int, ParticleField> _fields = new Dictionary<int, ParticleField>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static int _nextId;

        public static int LiveCount => _fields.Count;

        public static int Attach(Actor actor, ParticleFieldProfile profile, Color color)
        {
            if (actor == null || profile == null) return -1;
            if (!Code.Core.PerfGovernor.ShowUnitAura) return -1;
            if (_fields.Count >= MaxActive()) return -1;

            var field = new ParticleField
            {
                Id = ++_nextId,
                AnchorActor = actor,
                AnchorPoint = actor.current_position,
                Profile = profile,
                Tint = color,
            };
            _fields[field.Id] = field;
            return field.Id;
        }

        public static int AttachPoint(Vector2 point, ParticleFieldProfile profile, Color color)
        {
            if (profile == null) return -1;
            if (_fields.Count >= MaxActive()) return -1;

            var field = new ParticleField
            {
                Id = ++_nextId,
                AnchorActor = null,
                AnchorPoint = point,
                Profile = profile,
                Tint = color,
            };
            _fields[field.Id] = field;
            return field.Id;
        }

        public static void Detach(int id)
        {
            if (id < 0 || !_fields.TryGetValue(id, out var f)) return;
            f.Active = false;
            _fields.Remove(id);
        }

        public static void Tick()
        {
            if (!Code.Core.PerfGovernor.ShowUnitAura)
            {
                if (_fields.Count > 0) Clear();
                return;
            }

            float dt = Time.unscaledDeltaTime;
            _removeBuf.Clear();
            foreach (var kv in _fields)
            {
                if (!kv.Value.Update(dt)) _removeBuf.Add(kv.Key);
            }
            for (int i = 0; i < _removeBuf.Count; i++) _fields.Remove(_removeBuf[i]);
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

            if (pop > 800) return 10;
            if (pop > 400) return 16;
            if (pop > 150) return 24;
            return 32;
        }
    }
}
