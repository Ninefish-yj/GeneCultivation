using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 延烧·Creeping Burn（px-tech-yanshao）：火线蛇形匍匐特效。
    /// 母题：头一道火线沿地皮蛇形蜿蜒匍匐，明暗不均的余烬带在身后铺开；扑出瞬间白闪定格（Impact 冲击帧 + 震屏 + 贴地环扫 + 火星）
    /// → 前锋继续一节节推进，蛇形起伏不断 → 到头定格，火锋塌尽，焦面余温与细烟渐冷，收尾淡出。
    /// 现象保留：一道火线贴地往前爬，爬过的地方留下烧焦的地皮，前锋还在分叉；
    /// 整条带明暗不均（有的节是暗红余烬、有的节还冒着新亮头）。
    /// 单位本身姿态由 ActorPosture 姿态控制器驱动，本特效只画蛇形火线、节点火舌、火锋分叉、余烬带、细烟、冲击帧、火星烬屑等纯特效形状。
    /// 240×104、原点 (18,82)、2.4s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechYanshao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanshao", "延烧·Creeping Burn", 240, 104, 18, 82, 2.4f, 30, "ground");

        private const float Ignite = 0.14f;
        private const float RunEnd = 1.70f;
        private const float Gone = 2.40f;
        private const float Reach = 180f;
        private const float LungeAt = 0.28f;
        private const int Nodes = 7;

        private struct Node
        {
            public float X, T0, H, Ember;
            public int Seed;
        }

        private struct Ember
        {
            public float X0, Y0, Vx, Vy, B0, Life;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _charCol, _emberCol, _smoke;
        private readonly Node[] _nodes;
        private readonly Ember[] _embers;
        private readonly int _seed;
        private float _t;

        public PxTechYanshao(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF6D0"), PxColor.Hex("#FFDE96"), PxColor.Hex("#FFAE4E"),
                PxColor.Hex("#FF7A22"), PxColor.Hex("#C93C0C"), PxColor.Hex("#8A2808"),
                PxColor.Hex("#341007")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFF8C8"), PxColor.Hex("#FFDC7E"),
                PxColor.Hex("#FFA040"), PxColor.Hex("#E2560F")
            };
            _soot = PxColor.Hex("#3A2418");
            _charCol = PxColor.Hex("#170B06");
            _emberCol = PxColor.Hex("#B03A10");
            _smoke = PxColor.Hex("#6B5A50");
            _seed = seed * 17 + 5;

            var r = new PxMath.Rng(seed * 17 + 5);

            // 7 个推进节点：沿火线等距排开，错相点燃；Ember 决定塌后余烬明暗（明暗不均）
            _nodes = new Node[Nodes];
            for (int i = 0; i < Nodes; i++)
            {
                float u = (i + 0.5f) / Nodes;
                _nodes[i] = new Node
                {
                    X = 6f + u * (Reach - 12f),
                    T0 = Ignite + u * (RunEnd - Ignite - 0.20f),
                    H = 8f + 4.5f * r.Next(),
                    Ember = r.Range(0.35f, 1f),
                    Seed = r.Int(0, 90000)
                };
            }

            _embers = new Ember[10];
            for (int i = 0; i < _embers.Length; i++)
            {
                _embers[i] = new Ember
                {
                    X0 = r.Range(6f, Reach * 0.8f),
                    Y0 = -r.Range(0.5f, 2.5f),
                    Vx = r.Range(2f, 12f),
                    Vy = -r.Range(12f, 28f),
                    B0 = Ignite + 0.20f + 1.30f * (i / (_embers.Length - 1f)),
                    Life = r.Range(0.40f, 0.70f)
                };
            }
        }

        private float FrontAt(float t)
        {
            if (t <= Ignite) return -4f;
            float u = PxMath.Clamp((t - Ignite) / (RunEnd - Ignite));
            float creep = 1f + 0.025f * (PxMath.Noise(t * 5.2f, 41) - 0.5f);
            return -4f + (Reach + 4f) * PxMath.OutQuad(u) * creep;
        }

        private float IgniteAt(float x)
        {
            float e = PxMath.Clamp((x + 4f) / (Reach + 4f));
            float u = 1f - (float)Math.Sqrt(Math.Max(0f, 1f - e));
            return Ignite + u * (RunEnd - Ignite);
        }

        /// <summary>蛇形匍匐的横向起伏：x 处火线偏离地皮中线的纵向位移。</summary>
        private static float WeaveY(float x, float t)
        {
            return 4.0f * (float)Math.Sin(PxMath.TAU * x / 34f + 0.6f * t);
        }

        public void Update(float dt) { _t += dt; }

        // ======================= 背层：蛇形焦黑余烬带、细烟 =======================

        public void DrawBack(PxPainter p)
        {
            float front = FrontAt(_t);
            if (front < 0f) return;
            float settle = 1f - PxMath.Smooth(RunEnd, Gone, _t) * 0.55f;

            // 蛇形余烬带：沿线逐格铺炭斑，节与节明暗斑驳；不在带上铺活火
            for (float x = 2f; x <= front; x += 4f)
            {
                float age = _t - IgniteAt(x);
                if (age < 0f) continue;
                float heat = PxMath.Clamp(1f - age / 1.40f) * settle;
                float wy = WeaveY(x, _t);
                PxCharBrush.Patch(p, x, wy, 4.5f, 1.7f, (int)(x * 13f),
                    _soot, _charCol, _emberCol, heat);
                if (PxMath.Noise(x * 0.31f, 713) > 0.86f)
                    p.Dot(x, wy, _emberCol, 0.55f * heat);
            }

            // 节点塌落后各自的余烬点：亮度按节点 Ember 错开
            foreach (var n in _nodes)
            {
                float age = _t - n.T0;
                if (age < 0.35f) continue;
                float k = PxMath.Clamp(1f - (age - 0.35f) / 1.10f) * n.Ember * settle;
                if (k <= 0.05f) continue;
                p.Dot(n.X, WeaveY(n.X, _t), _emberCol, 0.6f * k);
                if (n.Ember > 0.7f) p.Dot(n.X + 1.5f, WeaveY(n.X, _t) + 1f, _soot, 0.5f * k);
            }

            // 烧过 0.3s 后冒细烟（暖灰，不许发青）
            if (_t > Ignite + 0.30f)
            {
                for (float x = 8f; x <= front - 6f; x += 18f)
                {
                    float age = _t - IgniteAt(x);
                    if (age < 0.30f || age > 1.5f) continue;
                    float k = PxMath.Clamp(1f - (age - 0.30f) / 1.2f) * settle;
                    PxBrushWildfire.SmokeWisp(p, x, WeaveY(x, _t), (age - 0.30f) / 1.2f, k,
                        311 + (int)x, _smoke);
                }
            }
        }

        // ======================= 前层：蛇形火线、前锋、余烬 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;
            float front = FrontAt(t);
            float live = 1f - PxMath.Smooth(RunEnd, Gone, t);

            PxStick.Shake(t, LungeAt, 0.28f, 2.2f, _seed + 21, out float shx, out float shy);

            // 起手：一处小燃点
            if (t < Ignite + 0.16f)
            {
                float k = PxMath.Clamp(1f - t / (Ignite + 0.16f));
                p.Glow(0f, -1f, 7f + 8f * (1f - k), _hot[3], 0.5f * k);
                p.Dot(0f, -1f, _hot[0], 0.9f * k);
                p.Dot(-1f, -1f, _hot[1], 0.7f * k);
            }

            // 蛇形火线亮带：沿起伏曲线逐段连线，已烧片区连成一道蜿蜒亮线
            if (front > 0f)
            {
                for (float x = 2f; x < front; x += 4f)
                {
                    float age = t - IgniteAt(x);
                    if (age < 0f) continue;
                    float k = PxMath.Clamp(1f - age / 1.10f) * live;
                    float y0 = WeaveY(x, t), y1 = WeaveY(x + 4f, t);
                    p.Line(x, y0, x + 4f, y1, _hot[3], 0.55f * k);
                    p.Line(x, y0 - 1.2f, x + 4f, y1 - 1.2f, _hot[4], 0.32f * k);
                }
            }

            // 节点亮头：被点着后 0.4s 内顶起短火舌，随后交还给余烬带
            foreach (var n in _nodes)
            {
                float age = t - n.T0;
                if (age < 0f || age > 0.42f) continue;
                float k = PxMath.Bump(age, 0f, 0.42f);
                float hh = n.H * k;
                if (hh < 1.8f) continue;
                float wy = WeaveY(n.X, t);
                PxFlameBrush.Tongue(p, n.X, wy, hh, 2.2f, 0.35f, n.Seed, t, _hot, 0.8f);
                p.Glow(n.X, wy - 2f, 7f, _hot[3], 0.22f * k);
            }

            // 当前火锋：3–5px 宽的亮头 + 朝前短舌与一束分叉
            if (t > Ignite - 0.02f && t < RunEnd + 0.30f)
            {
                float fire = PxMath.Clamp(1f - PxMath.Smooth(RunEnd, RunEnd + 0.30f, t));
                float hh = 8f + 4f * (0.5f + 0.5f * PxMath.Noise(t * 8.4f, 71));
                float fy = WeaveY(front, t);

                p.Dot(front, fy, _hot[0], 0.95f * fire);
                p.Dot(front - 1.4f, fy, _hot[1], 0.75f * fire);
                p.Dot(front + 1.2f, fy - 1.5f, _hot[2], 0.55f * fire);
                p.Glow(front, fy - 3f, 11f, _hot[3], 0.26f * fire);

                PxFlameBrush.Tongue(p, front, fy, hh, 2.3f, 1.0f, 211, t, _hot, 1f);
                for (int i = 0; i < 2; i++)
                {
                    float off = (i == 0 ? -1f : 1f) * 3.0f;
                    float h = hh * (0.55f + 0.4f * PxMath.Noise(t * 7.1f + i * 2.3f, 51 + i));
                    PxFlameBrush.Tongue(p, front + off * 0.5f, fy, h, 1.9f,
                        1.25f * (i == 0 ? -1f : 1f), 233 + i * 17, t, _hot, 0.5f);
                }
            }

            // 扑出瞬间冲击定格（白闪锯齿 + 放射，爆点跟前段火锋）
            PxStick.Impact(p, front * 0.30f + shx, -10f + shy, t, LungeAt, 22f, 0.70f,
                PxColor.White, _hot[2], _hot[1], _seed + 31, 9, 0.22f);

            // 前锋甩出的火星
            PxStick.Sparks(p, front, -2f, t, LungeAt, 0.70f, 22, -0.30f, 1.30f, 40f, 150f, 260f,
                _seed + 41, _spark, 1f, 1.4f, -1f);

            // 前锋烬屑：被右侧来风带偏，逐颗变暗
            foreach (var e in _embers)
            {
                float age = t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 8f, -8f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3f);
            }

            // 收尾：余烬带几点暗红
            if (t > RunEnd + 0.20f)
            {
                float k = PxMath.Clamp(1f - (t - RunEnd - 0.20f) / 0.40f);
                foreach (var n in _nodes)
                    p.Dot(n.X, WeaveY(n.X, t), _emberCol, 0.5f * k * n.Ember);
            }
        }
    }
}
