// ============================================================
// 文件: Code/Combat/Fx/Particles/ParticleFieldDirector.cs
// 归属: CombatFx（通用持续粒子场）
// 职责: 所有持续粒子场的注册表与运行时调度——挂单位 / 挂区域、每帧推进、
//       超上限收敛、换世界清理。粒子本体走 CombatFxCore 对象池，此处不重复造池。
// 挂载: 由 CombatFxDirector.Tick() 每帧调用 Tick()；ClearAll() 调用 Clear()。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>通用持续粒子场管理器。</summary>
    public static class ParticleFieldDirector
    {
        private static readonly Dictionary<int, ParticleField> _fields = new Dictionary<int, ParticleField>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static int _nextId;

        /// <summary>当前存活粒子场数量（调试面板只读监控）。</summary>
        public static int LiveCount => _fields.Count;

        /// <summary>挂到单位身上（跟随）。返回场 id；门禁/上限不足时返回 -1。</summary>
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

        /// <summary>挂到固定区域点（大招残留 / 环境异象）。返回场 id；上限不足返回 -1。</summary>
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

        /// <summary>显式移除一个场（其未到期粒子由 Core 自然回收）。</summary>
        public static void Detach(int id)
        {
            if (id < 0 || !_fields.TryGetValue(id, out var f)) return;
            f.Active = false;
            _fields.Remove(id);
        }

        /// <summary>每帧驱动（CombatFxDirector.Tick 调用）。</summary>
        public static void Tick()
        {
            // 常驻光环档位关闭：直接清空，不做遍历。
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

        /// <summary>换世界 / 存档切换 / 换档清空。</summary>
        public static void Clear()
        {
            _fields.Clear();
            _removeBuf.Clear();
        }

        /// <summary>同屏场数上限（按世界人口分档，口径对齐 DomainAuraFx）。</summary>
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
