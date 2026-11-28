// ============================================================
// 文件: Code/Combat/Fx/Fields/ForceFieldDirector.cs
// 职责: Fx 物理场注册表与每帧施力。只对带 RespondToForce 标记的 Fx 粒子施力，
//       不改原版单位、不做伤害；与 ParticleFieldDirector 并列——后者吐视觉粒子，前者对已有粒子施力。
// 挂载: CombatFxDirector.Tick() 每帧调用 Tick()；ClearAll() 调用 Clear()。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>Fx 物理场管理器。</summary>
    public static class ForceFieldDirector
    {
        private static readonly Dictionary<int, ForceField> _fields = new Dictionary<int, ForceField>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static int _nextId;

        /// <summary>当前存活物理场数量（调试面板只读监控）。</summary>
        public static int LiveCount => _fields.Count;

        /// <summary>挂到跟随单位身上的力场。返回场 id；门禁/上限不足返回 -1。</summary>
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

        /// <summary>挂到固定区域点的力场。返回场 id；上限不足返回 -1。</summary>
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

        /// <summary>显式移除一个场。</summary>
        public static void Detach(int id)
        {
            if (id < 0 || !_fields.TryGetValue(id, out var f)) return;
            f.Active = false;
            _fields.Remove(id);
        }

        /// <summary>每帧驱动：寿命衰减 + 对场内受力粒子施加径向力。</summary>
        public static void Tick()
        {
            if (_fields.Count == 0) return;
            float dt = Time.unscaledDeltaTime;
            _removeBuf.Clear();

            foreach (var kv in _fields)
            {
                ForceField f = kv.Value;
                // 挂单位场：单位死亡即回收，不持有已销毁世界的引用。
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

        /// <summary>对一枚场内受力粒子施加力场加速度增量。</summary>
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
                    default: // Repel
                        radial = dir * f.Strength;
                        break;
                }

                Vector2 add = radial * fall * dt;
                Vector2 newVel = p.Vel + add;
                if (!IsFinite(newVel)) continue; // 异常保留上一帧速度，不写入
                p.Vel = newVel;
            }
        }

        /// <summary>换世界 / 存档切换 / 换档清空。</summary>
        public static void Clear()
        {
            _fields.Clear();
            _removeBuf.Clear();
        }

        /// <summary>同屏力场上限（短时异象场，数量远少于常驻光环）。</summary>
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
