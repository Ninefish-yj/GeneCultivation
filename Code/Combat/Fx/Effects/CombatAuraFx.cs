using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 单位常驻光环链路已整体下线（去法阵化收口）：不再为高阶单位挂常驻地面环、元素字环或随身拖尾。
    /// 本类仅保留遗留句柄的清理接线（死亡清场、静态字典清理、Prune），避免下线前已挂上的旧句柄残留。
    /// </summary>
    public static class CombatAuraFx
    {
        /// <summary>光环句柄登记：粒子句柄 + 捕获时刻的代际快照；句柄被回收复用后旧快照与新代际不符，
        /// 此时放弃对该旧引用的 Kill，避免误杀池化复用后的新特效。</summary>
        internal sealed class AuraPart
        {
            public CombatFxParticle P;
            public int Gen;
        }

        private static readonly List<Actor> _pruneBuf = new List<Actor>(32);
        internal static readonly Dictionary<Actor, bool> _attached = new Dictionary<Actor, bool>();
        internal static readonly Dictionary<Actor, string> _auraKey = new Dictionary<Actor, string>();
        internal static readonly Dictionary<Actor, List<AuraPart>> _auraParts = new Dictionary<Actor, List<AuraPart>>();

        internal static void ClearForActor(Actor actor)
        {
            if (actor == null) return;
            KillAura(actor);
        }

        private static void KillAura(Actor a)
        {
            try
            {
                List<AuraPart> list;
                if (_auraParts.TryGetValue(a, out list) && list != null)
                {
                    for (int i = 0; i < list.Count; i++) { try { if (list[i] != null && list[i].P != null && list[i].P.IsCurrent(list[i].Gen)) list[i].P.Kill(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); } }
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
            List<AuraPart> list;
            if (!_auraParts.TryGetValue(a, out list)) { list = new List<AuraPart>(); _auraParts[a] = list; }
            list.Add(new AuraPart { P = p, Gen = p.Generation });
        }

        public static void Tick(float pDt)
        {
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
                List<AuraPart> parts;
                if (_auraParts.TryGetValue(dead[i], out parts) && parts != null)
                {
                    for (int j = 0; j < parts.Count; j++)
                    {
                        try { if (parts[j] != null && parts[j].P != null && parts[j].P.IsCurrent(parts[j].Gen)) parts[j].P.Kill(); } catch (System.Exception) { }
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
