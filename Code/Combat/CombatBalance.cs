
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat
{
    public static partial class CombatBalance
    {
        internal struct Impulse { public Vector2 Offset; public float Remain; public float Duration; public Vector2 Applied; }
        internal static readonly Dictionary<Actor, Impulse> _impulses = new Dictionary<Actor, Impulse>();
        private static readonly List<Actor> _skirmishKeys = new List<Actor>(64);
        private static readonly List<Actor> _skirmishDead = new List<Actor>(16);

        public static void SkirmishPulse(Actor pAttacker, Actor pVictim, float pStrength = 0.45f)
        {
            try
            {
                if (pAttacker == null || pVictim == null || pAttacker == pVictim) return;
                if (pAttacker.isFlying() || pVictim.isFlying()) return;
                Vector2 dir = pVictim.current_position - pAttacker.current_position;
                if (dir.sqrMagnitude < 0.0001f) dir = Vector2.up;
                dir.Normalize();

                Vector2 backDir = new Vector2(-dir.x, 0f);
                Vector2 pushDir = new Vector2(dir.x, 0f);
                AddImpulse(pAttacker, backDir * pStrength * 1.2f, 0.28f);
                AddImpulse(pVictim, pushDir * pStrength * 0.8f, 0.28f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static void AddImpulse(Actor a, Vector2 offset, float duration)
        {
            try
            {
                if (a == null || !a.isAlive()) return;
                Impulse imp;
                _impulses.TryGetValue(a, out imp);
                imp.Offset += offset;
                imp.Duration = Mathf.Max(0.1f, duration);
                imp.Remain = imp.Duration;
                _impulses[a] = imp;
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        public static void StepSkirmish(float pDt)
        {
            try
            {
                if (_impulses.Count == 0) return;
                List<Actor> dead = _skirmishDead;
                List<Actor> keys = _skirmishKeys;
                dead.Clear();
                keys.Clear();
                keys.AddRange(_impulses.Keys);
                foreach (var a in keys)
                {
                    Impulse imp = _impulses[a];
                    try { if (a != null) a.move_jump_offset -= imp.Applied; } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    if (a == null || !a.isAlive() || imp.Remain <= 0f)
                    {
                        dead.Add(a);
                        continue;
                    }
                    imp.Remain -= pDt;
                    float k = Mathf.Clamp01(imp.Remain / ImpulseDurationSafe(imp));
                    imp.Applied = imp.Offset * (k * k);
                    try { a.move_jump_offset += imp.Applied; } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    _impulses[a] = imp;
                }
                foreach (var a in dead) _impulses.Remove(a);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static float ImpulseDurationSafe(Impulse imp)
        {
            return imp.Duration > 0.01f ? imp.Duration : 0.28f;
        }
        private static float _nextSep;
        private static readonly List<Actor> _buf = new List<Actor>(128);
        internal static readonly Dictionary<Actor, Vector2> _applied = new Dictionary<Actor, Vector2>();
        internal static readonly Dictionary<Actor, Vector2> _pending = new Dictionary<Actor, Vector2>();
        private static Actor[] _snapBuf = new Actor[512];

        public static void StepSeparation(float pNow)
        {
            try
            {
                if (pNow < _nextSep) return;
                _nextSep = pNow + 0.2f;
                if (!Code.Core.WorldSafe.TryGetAliveUnits(out var alive)) return;

                int aliveCount = alive.Count;
                if (_snapBuf.Length < aliveCount)
                {
                    int cap = _snapBuf.Length;
                    while (cap < aliveCount) cap <<= 1;
                    _snapBuf = new Actor[cap];
                }
                alive.CopyTo(_snapBuf, 0);

                foreach (var kv in _applied)
                {
                    try { if (kv.Key != null) kv.Key.move_jump_offset -= kv.Value; }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                _applied.Clear();
                _pending.Clear();

                _buf.Clear();
                for (int i = 0; i < aliveCount; i++)
                {
                    if (_buf.Count >= 96) break;
                    Actor a = _snapBuf[i];
                    if (a == null || !a.isAlive()) continue;
                    _buf.Add(a);
                }

                float minDist = 0.55f;
                for (int i = 0; i < _buf.Count; i++)
                {
                    Actor a = _buf[i];
                    for (int j = i + 1; j < _buf.Count; j++)
                    {
                        Actor b = _buf[j];
                        if (b == null || !b.isAlive()) continue;
                        bool combatA = a.has_attack_target || a.isFighting();
                        bool combatB = b.has_attack_target || b.isFighting();
                        if (!combatA && !combatB) continue;

                        Vector2 d = a.current_position - b.current_position;
                        float dist = d.magnitude;
                        if (dist < 0.0001f) continue;

                        if (a.isFlying() || b.isFlying()) continue;
                        float need = minDist;
                        if (dist >= need) continue;

                        Vector2 push = new Vector2(d.x, 0f);
                        if (push.sqrMagnitude > 0.0001f) push.Normalize();
                        push *= ((need - dist) * 0.5f) * 0.35f;
                        Vector2 na, nb;
                        _pending.TryGetValue(a, out na); _pending[a] = na + push;
                        _pending.TryGetValue(b, out nb); _pending[b] = nb - push;
                    }
                }

                foreach (var kv in _pending)
                {
                    try
                    {
                        if (kv.Key != null && kv.Key.isAlive())
                        {
                            kv.Key.move_jump_offset += kv.Value;
                            _applied[kv.Key] = kv.Value;
                        }
                    }
                    catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
