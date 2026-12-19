using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 单位本体的动作补间：把「蓄力回拉 → 前探出手 → 顿住 → 收步」这类动作曲线
    /// 叠加到原版的 move_jump_offset 上（纯表现偏移，不改逻辑坐标、不动寻路与碰撞）。
    /// 与 CombatImpactPose（受击姿态）、CombatBalance（击退冲量）共用同一通道，
    /// 三家都按「先减自己上次写入的量、再加新的量」的增量方式写，互不覆盖。
    /// </summary>
    public static class ActorMotion
    {
        public const float MeleeWind = 0.05f;
        public const float MeleeHit = 0.09f;
        public const float MeleeHold = 0.06f;
        public const float MeleeBack = 0.18f;

        public const float JukeOut = 0.10f;
        public const float JukeHold = 0.05f;
        public const float JukeBack = 0.22f;

        public const float SlashDist = 0.50f;
        public const float BurstDist = 0.36f;
        public const float JukeDist = 0.42f;

        internal sealed class Motion
        {
            public MotionKind Kind;
            public Vector2 Peak;
            public Vector2 Applied;
            public float T;
            public float Total;
        }

        public enum MotionKind
        {
            Strike = 0,
            Juke = 1
        }

        internal static readonly Dictionary<Actor, Motion> _motions = new Dictionary<Actor, Motion>(32);
        private static readonly List<Actor> _finished = new List<Actor>(8);

        /// <summary>近战：朝 dir 方向做一次出手动作（回拉蓄力、前探、顿住、收步）。</summary>
        public static void Strike(Actor pActor, Vector2 pDir, float pDist)
        {
            Begin(pActor, MotionKind.Strike, pDir, pDist);
        }

        /// <summary>位移/闪身：朝 dir 方向窜一步再回位。</summary>
        public static void Juke(Actor pActor, Vector2 pDir, float pDist)
        {
            Begin(pActor, MotionKind.Juke, pDir, pDist);
        }

        private static void Begin(Actor pActor, MotionKind pKind, Vector2 pDir, float pDist)
        {
            if (pActor == null || !pActor.isAlive()) return;
            float dx = pDir.x, dy = pDir.y;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < 0.0001f) { dx = 1f; dy = 0f; }
            else { dx /= len; dy /= len; }
            if (pDist < 0f) pDist = 0f;
            if (pDist > 1.2f) pDist = 1.2f;

            Motion old;
            if (_motions.TryGetValue(pActor, out old) && old != null)
            {
                // 上一段还没收完：先把自己写过的量拿掉，再起新动作。
                Code.Core.Safe.Run("ActorMotion", () => { pActor.move_jump_offset -= old.Applied; });
            }

            Motion m = new Motion();
            m.Kind = pKind;
            m.Peak = new Vector2(dx * pDist, dy * pDist);
            m.Applied = Vector2.zero;
            m.T = 0f;
            m.Total = pKind == MotionKind.Strike
                ? MotionCurve.StrikeTotal(MeleeWind, MeleeHit, MeleeHold, MeleeBack)
                : MotionCurve.JukeTotal(JukeOut, JukeHold, JukeBack);
            _motions[pActor] = m;
        }

        public static bool IsPlaying(Actor pActor)
        {
            return pActor != null && _motions.ContainsKey(pActor);
        }

        /// <summary>取消某个单位的动作并归还它写过的偏移。</summary>
        public static void Cancel(Actor pActor)
        {
            if (pActor == null) return;
            Motion m;
            if (_motions.TryGetValue(pActor, out m))
            {
                if (m != null) { Code.Core.Safe.Run("ActorMotion", () => { pActor.move_jump_offset -= m.Applied; });}
                _motions.Remove(pActor);
            }
        }

        public static void Tick(float dt)
        {
            if (_motions.Count == 0 || dt <= 0f) return;
            float step = Mathf.Min(dt, 0.05f);
            _finished.Clear();

            foreach (KeyValuePair<Actor, Motion> kv in _motions)
            {
                Actor a = kv.Key;
                Motion m = kv.Value;
                if (a == null || !a.isAlive() || m == null)
                {
                    _finished.Add(a);
                    continue;
                }

                m.T += step;
                float k;
                if (m.Kind == MotionKind.Strike)
                    k = MotionCurve.Strike(m.T, MeleeWind, MeleeHit, MeleeHold, MeleeBack);
                else
                    k = MotionCurve.Juke(m.T, JukeOut, JukeHold, JukeBack);

                Vector2 want = new Vector2(m.Peak.x * k, m.Peak.y * k);
                Vector2 delta = want - m.Applied;
                if (delta.x != 0f || delta.y != 0f)
                {
                    Code.Core.Safe.Run("ActorMotion", () => { a.move_jump_offset += delta; });
                    m.Applied = want;
                }

                if (m.T >= m.Total) _finished.Add(a);
            }

            for (int i = 0; i < _finished.Count; i++)
            {
                Actor a = _finished[i];
                if (a == null) continue;
                Motion m;
                if (_motions.TryGetValue(a, out m))
                {
                    if (m != null && a.isAlive())
                    {
                        Code.Core.Safe.Run("ActorMotion", () => { a.move_jump_offset -= m.Applied; });
                    }
                    _motions.Remove(a);
                }
            }
            _finished.Clear();
        }

        public static void ClearAll()
        {
            foreach (KeyValuePair<Actor, Motion> kv in _motions)
            {
                if (kv.Key != null && kv.Value != null)
                {
                    Code.Core.Safe.Run("ActorMotion", () => { kv.Key.move_jump_offset -= kv.Value.Applied; });
                }
            }
            _motions.Clear();
            _finished.Clear();
        }
    }
}