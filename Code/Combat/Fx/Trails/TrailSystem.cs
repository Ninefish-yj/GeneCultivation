// ============================================================
// 文件: Code/Combat/Fx/Trails/TrailSystem.cs
// 职责: 武器轨迹刀光拖尾。挥击期把锚点喂给 TrailRecorder；每帧对最新一段轨迹生成一枚
//       沿连线拉伸的线段残影（走 CombatFxCore 对象池），收尾后线段在寿命内自然淡出回收。
// 边界: 不做真实骨骼手部采样；锚点取单位位置 + 偏移近似。线段图元不另建池。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>一段运行中的刀光拖尾。</summary>
    internal sealed class TrailInstance
    {
        public int Id;
        public Actor AnchorActor;       // 非空：跟随单位；null：固定锚点
        public Vector2 AnchorPoint;
        public Sprite Art;
        public Color Tint;
        public float Width;             // 线段粗（格）
        public float SegLife;           // 单条线段残影寿命（秒）
        public bool Recording;          // 挥击采样中
        public float FadeTimer;         // 停止采样后的残留计时
        public float RecordTimer;       // 采样剩余时长，到点自动停止采样
        public TrailRecorder Recorder;
        public Vector2 LastPos;
        public bool HasLast;
    }

    /// <summary>刀光拖尾注册表与每帧驱动。</summary>
    public static class TrailSystem
    {
        private const float MinStep = 0.04f;       // 采样最小位移（格），静止不堆点
        private const int DefaultPoints = 10;

        private static readonly Dictionary<int, TrailInstance> _trails = new Dictionary<int, TrailInstance>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static readonly List<Vector2> _pts = new List<Vector2>(DefaultPoints);
        private static int _nextId;

        /// <summary>当前存活拖尾数量（调试面板只读监控）。</summary>
        public static int LiveCount => _trails.Count;

        /// <summary>挂单位拖尾（挥击期跟随武器/单位锚点近似）。返回拖尾 id；失败返回 -1。</summary>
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

        /// <summary>挂固定锚点拖尾。返回拖尾 id；失败返回 -1。</summary>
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

        /// <summary>停止采样（挥击收尾）；已有线段残影在 SegLife 内淡出。</summary>
        public static void Stop(int pId)
        {
            if (pId < 0 || !_trails.TryGetValue(pId, out var t)) return;
            t.Recording = false;
            t.FadeTimer = t.SegLife;
        }

        /// <summary>显式移除一段拖尾。</summary>
        public static void Detach(int pId)
        {
            if (pId < 0 || !_trails.TryGetValue(pId, out var t)) return;
            t.Recording = false;
            _trails.Remove(pId);
        }

        /// <summary>每帧驱动（CombatFxDirector.Tick 调用）。</summary>
        public static void Tick()
        {
            if (_trails.Count == 0) return;
            float dt = Time.unscaledDeltaTime;
            float now = Time.unscaledTime;
            _removeBuf.Clear();

            foreach (var kv in _trails)
            {
                TrailInstance t = kv.Value;

                if (t.AnchorActor != null && !t.AnchorActor.isAlive())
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
                        : t.AnchorPoint;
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

        /// <summary>取 recorder 末两点生成一枚线段残影。</summary>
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

            CombatFxParticle p = CombatFxCore.Spawn(art, mid, 0.1f, t.SegLife, FxLayer.Top, 34);
            if (p == null) return;

            p.Vel = Vector2.zero;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;
            // 颜色两段渐隐：起始不透明 → 末尾淡透
            Color c0 = t.Tint; c0.a = t.Tint.a;
            Color c1 = t.Tint; c1.a = 0f;
            p.Grad = new[] { c0, c1 };

            // 手动位姿：线段沿素材 +x 轴，长度=轨迹段长，宽度=设定粗度；锁定后 Core 不覆盖。
            float texW = Mathf.Max(1f, art.rect.width);
            float texH = Mathf.Max(1f, art.rect.height);
            float ppu = Mathf.Max(1f, art.pixelsPerUnit);
            p.Tr.localScale = new Vector3(len * ppu / texW, t.Width * ppu / texH, 1f);
            p.Rot = ang;
            p.Tr.localRotation = Quaternion.Euler(0f, 0f, ang);
            p.LockTransform = true;
        }

        /// <summary>换世界 / 存档切换 / 换档清空。</summary>
        public static void Clear()
        {
            _trails.Clear();
            _removeBuf.Clear();
            _pts.Clear();
        }
    }
}
