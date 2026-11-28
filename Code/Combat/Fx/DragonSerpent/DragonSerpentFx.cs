// ============================================================
// 文件: DragonSerpent/DragonSerpentFx.cs
// 职责: 程序化样条光龙注册表与每帧驱动。在单位/锚点上方盘旋一条发光长身虚影：
//       身体由沿样条相邻节点拉伸的光束线段串成，头部为光球，鬃毛为后掠细丝。
// 边界: 全部图元走 CombatFxCore 对象池；不建独立 GameObject，不依赖手绘帧书。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>程序化样条光龙编排器（挂 CombatFxDirector.Tick 驱动）。</summary>
    public static class DragonSerpentFx
    {
        private const int DefaultSegments = 16;
        private const float DefaultLife = 2.2f;

        private static readonly Dictionary<int, DragonSerpentInstance> _dragons = new Dictionary<int, DragonSerpentInstance>();
        private static readonly List<int> _removeBuf = new List<int>();
        private static int _nextId;

        /// <summary>当前存活光龙数量（调试面板只读监控）。</summary>
        public static int LiveCount => _dragons.Count;

        /// <summary>在单位处升起一条光龙。返回实例 id；单位死亡 / 池满返回 -1。</summary>
        public static int Start(Actor actor, Color bodyColor, Color headColor, float life = DefaultLife)
        {
            if (actor == null || !actor.isAlive()) return -1;
            Vector2 anchor = FxAnchors.Of(actor, actor.current_position)
                             + new Vector2(0f, FxAnchors.BodyCenterOffset);
            return SpawnInstance(actor, anchor, bodyColor, headColor, life);
        }

        /// <summary>在固定锚点升起一条光龙。返回实例 id；池满返回 -1。</summary>
        public static int StartPoint(Vector2 anchor, Color bodyColor, Color headColor, float life = DefaultLife)
            => SpawnInstance(null, anchor, bodyColor, headColor, life);

        private static int SpawnInstance(Actor actor, Vector2 anchor, Color bodyColor, Color headColor, float life)
        {
            var inst = new DragonSerpentInstance(DefaultSegments)
            {
                Id = ++_nextId,
                AnchorActor = actor,
                AnchorPoint = anchor,
                BodyColor = bodyColor,
                HeadColor = headColor,
                Life = Mathf.Max(0.5f, life),
                Turns = 1.6f,
                BaseRadius = 0.85f,
                SpinSpeed = 0.9f,
                WaveSpeed = 2.2f,
                Flatten = 0.6f
            };
            if (!CreateParticles(inst)) return -1;
            _dragons[inst.Id] = inst;
            return inst.Id;
        }

        // ----------------------------------------------------- 粒子生成 --

        private static bool CreateParticles(DragonSerpentInstance inst)
        {
            inst.ComputeNodes(inst.AnchorPoint);
            Sprite beam = CombatFxArt.AtomBeam;
            Sprite orb = CombatFxArt.AtomOrb;
            Sprite strand = CombatFxArt.AtomStrand;

            for (int i = 0; i < inst.Body.Length; i++)
            {
                CombatFxParticle p = CombatFxCore.Spawn(beam, (inst.Nodes[i] + inst.Nodes[i + 1]) * 0.5f,
                    0.1f, inst.Life, FxLayer.Cine, 30);
                if (p == null) { ReleaseInstance(inst); return false; }
                Configure(p);
                inst.Body[i] = p;
            }

            inst.Head = CombatFxCore.Spawn(orb, inst.Nodes[inst.Segments - 1], 0.1f, inst.Life, FxLayer.Cine, 31);
            if (inst.Head == null) { ReleaseInstance(inst); return false; }
            Configure(inst.Head);

            for (int m = 0; m < inst.Mane.Length; m++)
            {
                inst.Mane[m] = CombatFxCore.Spawn(strand, inst.Nodes[inst.Segments - 1], 0.1f, inst.Life, FxLayer.Cine, 29);
                if (inst.Mane[m] == null) { ReleaseInstance(inst); return false; }
                Configure(inst.Mane[m]);
            }
            ApplyPose(inst);
            return true;
        }

        /// <summary>共享初始化：关闭物理 / 跟随，Cine 层叠加发光。</summary>
        private static void Configure(CombatFxParticle p)
        {
            p.Vel = Vector2.zero;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;
            p.FollowActor = null;
            p.Cine = true;
            p.BlendMode = FxBlend.Additive;
            p.AnchorBone = FxAnchor.Center;
        }

        // ----------------------------------------------------- 每帧驱动 --

        /// <summary>每帧驱动（CombatFxDirector.Tick 调用）。</summary>
        public static void Tick()
        {
            if (_dragons.Count == 0) return;
            float dt = Time.unscaledDeltaTime;
            _removeBuf.Clear();

            foreach (var kv in _dragons)
            {
                DragonSerpentInstance inst = kv.Value;

                if (inst.AnchorActor != null && !inst.AnchorActor.isAlive())
                {
                    ReleaseInstance(inst);
                    _removeBuf.Add(kv.Key);
                    continue;
                }

                inst.Age += dt;
                if (inst.Age >= inst.Life)
                {
                    ReleaseInstance(inst);
                    _removeBuf.Add(kv.Key);
                    continue;
                }

                Vector2 anchor = inst.AnchorActor != null
                    ? FxAnchors.Of(inst.AnchorActor, inst.AnchorActor.current_position)
                      + new Vector2(0f, FxAnchors.BodyCenterOffset)
                    : inst.AnchorPoint;
                inst.ComputeNodes(anchor);
                ApplyPose(inst);
            }

            for (int i = 0; i < _removeBuf.Count; i++) _dragons.Remove(_removeBuf[i]);
            _removeBuf.Clear();
        }

        /// <summary>按当前样条节点重定位身体 / 头 / 鬃毛。</summary>
        private static void ApplyPose(DragonSerpentInstance inst)
        {
            float env = inst.Envelope;
            Sprite beam = CombatFxArt.AtomBeam;
            Sprite strand = CombatFxArt.AtomStrand;

            // 身体线段：尾细透 → 头粗亮，颜色由体色过渡到头色
            for (int i = 0; i < inst.Body.Length; i++)
            {
                CombatFxParticle p = inst.Body[i];
                if (p == null) continue;
                float u = (float)i / inst.Body.Length;
                Color col = Color.Lerp(inst.BodyColor, inst.HeadColor, u);
                col.a *= Mathf.Lerp(0.55f, 0.95f, u) * env;
                SetEnvelopeColor(p, col);
                LayoutSegment(p, beam, inst.Nodes[i], inst.Nodes[i + 1],
                    0.045f * (0.35f + 0.65f * u));
            }

            // 头部光球
            CombatFxParticle head = inst.Head;
            if (head != null)
            {
                SetEnvelopeColor(head, inst.HeadColor);
                head.Pos = inst.Nodes[inst.Segments - 1];
                Sprite orb = CombatFxArt.AtomOrb;
                float texW = Mathf.Max(1f, orb.rect.width);
                float ppu = Mathf.Max(1f, orb.pixelsPerUnit);
                float diam = 0.22f;
                head.Tr.localScale = new Vector3(diam * ppu / texW, diam * ppu / texW, 1f);
                head.LockTransform = true;
            }

            // 鬃毛：沿头部切线后掠张开三根细丝
            Vector2 hp = inst.Nodes[inst.Segments - 1];
            Vector2 prev = inst.Nodes[inst.Segments - 2];
            float baseAng = Mathf.Atan2(hp.y - prev.y, hp.x - prev.x) + Mathf.PI;
            float[] spreads = { -0.35f, 0f, 0.35f };
            for (int m = 0; m < inst.Mane.Length; m++)
            {
                CombatFxParticle p = inst.Mane[m];
                if (p == null) continue;
                float ang = baseAng + spreads[m];
                Vector2 tip = hp + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 0.12f;
                Color col = inst.BodyColor;
                col.a *= 0.5f * env;
                SetEnvelopeColor(p, col);
                LayoutSegment(p, strand, hp, tip, 0.014f);
            }
        }

        /// <summary>线段沿图元 +x 轴拉伸：中点 / 角度 / 长度 / 宽度，锁定后 Core 不覆盖。</summary>
        private static void LayoutSegment(CombatFxParticle p, Sprite art, Vector2 a, Vector2 b, float width)
        {
            Vector2 d = b - a;
            float len = Mathf.Max(1e-4f, d.magnitude);
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            p.Pos = (a + b) * 0.5f;
            p.Vel = Vector2.zero;
            p.Gravity = 0f;
            p.Drag = 0f;
            p.Bounce = -1f;

            float texW = Mathf.Max(1f, art.rect.width);
            float texH = Mathf.Max(1f, art.rect.height);
            float ppu = Mathf.Max(1f, art.pixelsPerUnit);
            p.Tr.localScale = new Vector3(len * ppu / texW, width * ppu / texH, 1f);
            p.Rot = ang;
            p.Tr.localRotation = Quaternion.Euler(0f, 0f, ang);
            p.LockTransform = true;
        }

        /// <summary>三段生命渐变：透明 → 实色 → 透明（首尾缓入缓出）。</summary>
        private static void SetEnvelopeColor(CombatFxParticle p, Color color)
        {
            Color c0 = color; c0.a = 0f;
            Color c1 = color;
            Color c2 = color; c2.a = 0f;
            p.Grad = new[] { c0, c1, c2 };
        }

        // ----------------------------------------------------- 清理 --

        private static void ReleaseInstance(DragonSerpentInstance inst)
        {
            for (int i = 0; i < inst.Body.Length; i++) { Kill(inst.Body[i]); inst.Body[i] = null; }
            Kill(inst.Head); inst.Head = null;
            for (int m = 0; m < inst.Mane.Length; m++) { Kill(inst.Mane[m]); inst.Mane[m] = null; }
        }

        private static void Kill(CombatFxParticle p) { if (p != null) p.Kill(); }

        /// <summary>换世界 / 存档切换 / 换档清空。</summary>
        public static void Clear()
        {
            foreach (var kv in _dragons) ReleaseInstance(kv.Value);
            _dragons.Clear();
            _removeBuf.Clear();
        }
    }
}
