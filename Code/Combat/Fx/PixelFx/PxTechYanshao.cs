using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 延烧·Creeping Burn（px-tech-yanshao）：Field·Damage/Wave，燎原律·三阶。
    /// 现象：一道火线贴地往前爬，爬过的地方留下烧焦的地皮，前锋还在分叉。
    /// 四拍：起手 0–0.14s 一处小燃点 → 主体 0.14–1.70s 火锋沿地皮一节节逐格推进，
    ///      7 个推进节点先后被点着：每节先是刚燃起的亮头短舌，后面接上一段暗红余烬带，
    ///      整条带明暗不均（有的节是暗红余烬、有的节还冒着新亮头）→ 定帧 1.70s 到头 →
    ///      余韵 1.70–2.40s 火锋塌尽，焦面余温与细烟渐冷。
    /// 造型全自绘：PxFlameBrush / PxCharBrush / PxEmberBrush / PxBrushWildfire 与
    /// PxPainter 通用手法；不借任何上游特效几何与时序。240×104、原点 (18,82)、2.4s、30fps。
    /// </summary>
    public sealed class PxTechYanshao : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanshao", "延烧·Creeping Burn", 240, 104, 18, 82, 2.4f, 30, "ground");

        private const float Ignite = 0.14f;
        private const float RunEnd = 1.70f;
        private const float Gone = 2.40f;
        private const float Reach = 180f;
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
        private readonly uint _soot, _charCol, _emberCol, _bed, _smoke;
        private readonly Node[] _nodes;
        private readonly Ember[] _embers;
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
            _bed = PxColor.Hex("#4A1809");
            _smoke = PxColor.Hex("#6B5A50");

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

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：连续的焦黑余烬带（5px 高），节与节明暗斑驳；不在带上铺活火。</summary>
        public void DrawBack(PxPainter p)
        {
            float front = FrontAt(_t);
            if (front < 0f) return;
            float settle = 1f - PxMath.Smooth(RunEnd, Gone, _t) * 0.55f;

            for (float x = 2f; x <= front; x += 1.5f)
            {
                float age = _t - IgniteAt(x);
                if (age < 0f) continue;
                float heat = PxMath.Clamp(1f - age / 1.40f) * settle;
                for (int row = 0; row <= 4; row++)
                {
                    float y = -row;
                    float h = PxMath.Noise(x * 0.31f + row * 1.7f, 713 + row);
                    uint c = h < 0.42f ? _bed : h < 0.75f ? _soot : _charCol;
                    p.Blend(x, y, c, 0.72f);
                    if (h > 0.86f) p.Dot(x, y, _emberCol, 0.55f * heat);
                    else if (row == 0 && heat > 0.4f) p.Dot(x, y, _bed, 0.4f * heat);
                }
            }

            // 节点塌落后各自的余烬点：亮度按节点 Ember 错开
            foreach (var n in _nodes)
            {
                float age = _t - n.T0;
                if (age < 0.35f) continue;
                float k = PxMath.Clamp(1f - (age - 0.35f) / 1.10f) * n.Ember * settle;
                if (k <= 0.05f) continue;
                p.Dot(n.X, -0.5f, _emberCol, 0.6f * k);
                if (n.Ember > 0.7f) p.Dot(n.X + 1.5f, -1f, _soot, 0.5f * k);
            }

            // 烧过 0.3s 后冒细烟
            if (_t > Ignite + 0.30f)
            {
                for (float x = 8f; x <= front - 6f; x += 18f)
                {
                    float age = _t - IgniteAt(x);
                    if (age < 0.30f || age > 1.5f) continue;
                    float k = PxMath.Clamp(1f - (age - 0.30f) / 1.2f) * settle;
                    PxBrushWildfire.SmokeWisp(p, x, -1f, (age - 0.30f) / 1.2f, k, 311 + (int)x, _smoke);
                }
            }
        }

        /// <summary>前层：起手燃点、节点亮头短舌、当前火锋亮头与分叉、烬屑。</summary>
        public void Draw(PxPainter p)
        {
            float front = FrontAt(_t);
            float live = 1f - PxMath.Smooth(RunEnd, Gone, _t);

            // 起手：一处小燃点
            if (_t < Ignite + 0.16f)
            {
                float k = PxMath.Clamp(1f - _t / (Ignite + 0.16f));
                p.Glow(0f, -1f, 7f + 8f * (1f - k), _hot[3], 0.5f * k);
                p.Dot(0f, -1f, _hot[0], 0.9f * k);
                p.Dot(0f - 1f, -1f, _hot[1], 0.7f * k);
            }

            // 节点亮头：被点着后 0.4s 内顶起短火舌，随后交还给余烬带
            foreach (var n in _nodes)
            {
                float age = _t - n.T0;
                if (age < 0f || age > 0.42f) continue;
                float k = PxMath.Bump(age, 0f, 0.42f);
                float h = n.H * k;
                if (h < 1.8f) continue;
                PxFlameBrush.Tongue(p, n.X, -0.5f, h, 2.2f, 0.35f, n.Seed, _t, _hot, 0.8f);
                p.Glow(n.X, -2f, 7f, _hot[3], 0.22f * k);
            }

            // 当前火锋：3–5px 宽的亮头 + 朝前短舌与一束分叉
            if (_t > Ignite - 0.02f && _t < RunEnd + 0.30f)
            {
                float fire = PxMath.Clamp(1f - PxMath.Smooth(RunEnd, RunEnd + 0.30f, _t));
                float hh = 8f + 4f * (0.5f + 0.5f * PxMath.Noise(_t * 8.4f, 71));

                p.Dot(front, -1f, _hot[0], 0.95f * fire);
                p.Dot(front - 1.4f, -1f, _hot[1], 0.75f * fire);
                p.Dot(front + 1.2f, -1.5f, _hot[2], 0.55f * fire);
                p.Glow(front, -3f, 11f, _hot[3], 0.26f * fire);

                PxFlameBrush.Tongue(p, front, -0.5f, hh, 2.3f, 1.0f, 211, _t, _hot, 1f);
                for (int i = 0; i < 2; i++)
                {
                    float off = (i == 0 ? -1f : 1f) * 3.0f;
                    float h = hh * (0.55f + 0.4f * PxMath.Noise(_t * 7.1f + i * 2.3f, 51 + i));
                    PxFlameBrush.Tongue(p, front + off * 0.5f, -0.5f, h, 1.9f,
                        1.25f * (i == 0 ? -1f : 1f), 233 + i * 17, _t, _hot, 0.5f);
                }
            }

            // 前锋甩出的烬屑
            foreach (var e in _embers)
            {
                float age = _t - e.B0;
                if (age < 0f || age > e.Life) continue;
                float k = 1f - age / e.Life;
                float x, y;
                PxEmberBrush.Fly(e.X0, e.Y0, e.Vx, e.Vy, age, 8f, -8f, out x, out y);
                PxEmberBrush.Ember(p, x, y, k, 1f + 0.6f * k, _spark, 3f);
            }

            // 收尾：余烬带几点暗红
            if (_t > RunEnd + 0.20f)
            {
                float k = PxMath.Clamp(1f - (_t - RunEnd - 0.20f) / 0.40f);
                foreach (var n in _nodes)
                    p.Dot(n.X, -0.5f, _emberCol, 0.5f * k * n.Ember);
            }
        }
    }
}
