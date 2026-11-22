// ============================================================
// 招式动作·姿态编排层（v0.21.5）
// 单一职责：让单位本体做出"非原版"的战斗动作（突进/腾空/下砸/后坐/挥击抖身）。
//
// 实现原理（原版 0.51.x 反编译核实）：
//   —— 单位渲染位置 = current_position + move_jump_offset（Actor.calculateMainSprite
//      用 move_jump_offset.y>0 判跳跃动画），该偏移由原版跳跃系统驱动；
//   —— 我们复用同一字段做"视觉动作偏移"：行为树/寻路/AI 完全无感（不读它决策），
//      纯表现层——符合全模组"纯表现不碰原版 AI"原则；
//   —— 招式结束时平滑回归 0，单位回到行为树管辖的原位。
//
// 与 CombatMoveDirector 的关系：Director 负责"编排特效+地形+音效"，
// 本层只负责"单位本体的动作姿态"——两者组合 = 完整招式演出。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>单个单位的动作姿态状态。</summary>
    internal sealed class PoseState
    {
        /// <summary>水平偏移起点。</summary>
        public float OriginX;
        /// <summary>垂直偏移起点。</summary>
        public float OriginY;
        /// <summary>水平峰值偏移。</summary>
        public float PeakX;
        /// <summary>垂直峰值偏移。</summary>
        public float PeakY;
        /// <summary>剩余时长。</summary>
        public float Timer;
        /// <summary>总时长。</summary>
        public float Dur;
        /// <summary>动画曲线（0=线性 1=先快后慢 2=先慢后快）。</summary>
        public int Curve;
        /// <summary>是否有下砸回弹（下砸动作的落地顿挫）。</summary>
        public bool SlamBounce;
        /// <summary>
        /// v0.59.21：分段时间轨（x = 归一化时间 0..1，y = 位移幅度倍率）。
        /// 为空时退回旧的单段行为（起手瞬间到峰值、再缓回原点）——那等于原地瞬移一次，
        /// 位移到 1 格以上时肉眼可见"闪一下"。给上轨道后本体是"冲出去 → 过冲 → 收回来"。
        /// </summary>
        public Vector2[] Track;
    }

    public static class CombatMovePose
    {
        internal static readonly Dictionary<Actor, PoseState> _poses = new Dictionary<Actor, PoseState>();
        private static readonly List<Actor> _deadBuffer = new List<Actor>();

        // ------------------------------------------------------ 姿态轨 --
        // 复用数组，动作触发时零分配。语义：t=0 起始位，t=1 必须回 0（否则姿态结束时单位会瞬移回原点）。
        private static readonly Vector2[] TrackDash = { new Vector2(0f, 0f), new Vector2(0.30f, 1.10f), new Vector2(0.55f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackSwing = { new Vector2(0f, 0f), new Vector2(0.32f, 1f), new Vector2(0.52f, 0.84f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackSlam = { new Vector2(0f, 0f), new Vector2(0.34f, 1f), new Vector2(0.55f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackLift = { new Vector2(0f, 0f), new Vector2(0.42f, 1f), new Vector2(0.76f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackRecoil = { new Vector2(0f, 0f), new Vector2(0.24f, 1f), new Vector2(0.48f, 0.70f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackNudge = { new Vector2(0f, 0f), new Vector2(0.30f, 1f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackThrow = { new Vector2(0f, 0f), new Vector2(0.32f, 1f), new Vector2(0.62f, 0.74f), new Vector2(1f, 0f) };
        private static readonly Vector2[] TrackPull = { new Vector2(0f, 0f), new Vector2(0.36f, 1.05f), new Vector2(0.60f, 0.94f), new Vector2(1f, 0f) };

        // ------------------------------------------------------ 对外动作 --

        /// <summary>突进（水平前冲 + 轻微腾身）：斩/突进系。</summary>
        public static void Dash(Actor a, Vector2 dir, float dist, float dur = 0.2f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * dist,
                PeakY = 0.12f,          // 起跳瞬间的腾身（视觉）
                Timer = dur,
                Dur = dur,
                Curve = 1,              // 先快后慢：冲刺感
                Track = TrackDash       // v0.59.21：冲出带 10% 过冲再回位
            });
        }

        /// <summary>挥击抖身（水平小位移 + 身体后带）：斩/刃系。</summary>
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
                Curve = 2,              // 先慢后快：蓄力挥出
                Track = TrackSwing
            });
        }

        /// <summary>重击下砸（前压 + 落地回弹）：重击/震地系。</summary>
        public static void Slam(Actor a, Vector2 dir, float dist, float dur = 0.24f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * dist,
                PeakY = -0.1f,          // 下压（砸向地面）
                Timer = dur,
                Dur = dur,
                Curve = 1,
                SlamBounce = true,      // 触底回弹顿挫
                Track = TrackSlam
            });
        }

        /// <summary>腾空（领域/大招蓄势）：垂直抬升悬浮。</summary>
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
                Curve = 2,              // 先慢后快：缓缓升空
                Track = TrackLift       // 升 → 悬浮 → 落
            });
        }

        /// <summary>后坐（光束/爆裂反冲）：沿反方向小位移。</summary>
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

        /// <summary>轻击点刺（极小位移，用于低阶试探招）。</summary>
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

        /// <summary>v0.21.28 擒拿拉拽：目标被超能拽向攻击者（藤蔓缠拉/念力抓取）。
        /// dir=朝向攻击者方向，dist=拉近距离（纯表现位移）。</summary>
        public static void GrabPull(Actor a, Vector2 dir, float dist, float dur = 0.22f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * Mathf.Min(dist, 1.4f),
                PeakY = 0.18f,          // 被拽起一点（脱离地面感）
                Timer = dur,
                Dur = dur,
                Curve = 1,
                Track = TrackPull
            });
        }

        /// <summary>v0.21.28 摔投抛出：目标被背向抛离（擒拿收尾，砸向远处）。</summary>
        public static void ThrowAway(Actor a, Vector2 dir, float dist, float dur = 0.5f)
        {
            if (a == null || dir.sqrMagnitude < 0.0001f) return;
            Vector2 n = dir.normalized;
            Apply(a, new PoseState
            {
                OriginX = a.move_jump_offset.x,
                OriginY = a.move_jump_offset.y,
                PeakX = n.x * Mathf.Min(dist, 2.2f),
                PeakY = 0.55f,          // 抛高（抛物线感的峰值）
                Timer = dur,
                Dur = dur,
                Curve = 0,
                Track = TrackThrow      // 抛起 → 顶点 → 坠落（原来是从顶点开始线性掉）
            });
        }

        /// <summary>该单位是否正在攻击姿态中（受击反应互斥用）。</summary>
        public static bool IsActive(Actor a)
        {
            return a != null && _poses.ContainsKey(a);
        }

        /// <summary>强制释放该单位的攻击姿态（受击优先：被打飞时不再维持攻击动作）。</summary>
        public static void Release(Actor a)
        {
            if (a == null) return;
            if (_poses.TryGetValue(a, out var old))
                a.move_jump_offset = new Vector2(old.OriginX, old.OriginY);
            _poses.Remove(a);
        }

        // ------------------------------------------------------ 内部 --

        private static void Apply(Actor a, PoseState s)
        {
            if (_poses.ContainsKey(a)) Restore(a);       // 先还原旧姿态
            _poses[a] = s;
            // v0.59.27：起手写原点而不是峰值。姿态层现在每帧跑，下一次 Tick 就会按轨道采样，
            // 而原来先置峰值要等下一次 Tick 才纠正——中间那几帧就是"闪一下"（v0.59.21 想消掉的）。
            // 轨道的 t=0 采样值恒为 0，所以写原点与 Tick 的第一帧一致。
            a.move_jump_offset = new Vector2(s.OriginX, s.OriginY);
        }

        private static void Restore(Actor a)
        {
            if (_poses.TryGetValue(a, out var old))
                a.move_jump_offset = new Vector2(old.OriginX, old.OriginY);
            _poses.Remove(a);
        }

        /// <summary>每帧驱动：姿态衰减 + 清除死亡单位（由 CombatFxFramePatch 调用）。
        /// v0.59.27：改为每帧驱动后不再每帧 new List，改用复用缓冲（PERF.md 零分配要求）。</summary>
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
                // v0.59.21：按"已过时间"采样（旧版用剩余时间，等于起手瞬间就在峰值）
                float elapsed = s.Dur > 0f ? Mathf.Clamp01(1f - s.Timer / s.Dur) : 1f;
                float k = s.Track != null && s.Track.Length > 1
                    ? SampleTrack(s.Track, elapsed)
                    : CurveEase(1f - elapsed, s.Curve);
                float x = s.OriginX + s.PeakX * k;
                float y = s.OriginY + s.PeakY * k;
                float remain = 1f - elapsed;
                if (s.SlamBounce && remain < 0.12f)
                {
                    // 落地回弹顿挫：触底瞬间反向小弹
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

        /// <summary>
        /// 时间轨采样：x = 时间(0..1)、y = 幅度倍率。段内 smoothstep，避免折线在拐点"一顿"。
        /// </summary>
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

        /// <summary>姿态动画曲线。</summary>
        private static float CurveEase(float t, int curve)
        {
            switch (curve)
            {
                case 1: return 1f - Mathf.Pow(1f - t, 2.2f);   // 先快后慢
                case 2: return t * t * (3f - 2f * t);          // smoothstep（先慢后快-中段最快）
                default: return t;                              // 线性
            }
        }

        /// <summary>世界销毁/存档切换：清空全部姿态。</summary>
        public static void ClearAll()
        {
            foreach (var kv in _poses)
                if (kv.Key != null)
                    kv.Key.move_jump_offset = new Vector2(kv.Value.OriginX, kv.Value.OriginY);
            _poses.Clear();
        }
    }
}
