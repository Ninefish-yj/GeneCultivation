using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 抽薪·Draw the Fuel（px-tech-chouxin）：Hex·抽取，薪火律·四阶。
    /// 现象：对方身上的火被一条亮线抽走，顺线回到自己脚下，火苗在脚边重新立起来。
    /// 盲读造型：对方火簇根部开一道向下/向侧的抽吸通道，亮点沿通道下行；火身从根部
    /// 往上一节节变暗、变矮，末段只剩火头几点在虚；抽回的火在自己脚下重新立起。
    /// 四拍：起手 0–0.15s 通道与牵线成形 / 主体 0.15–1.10s 根部抽吸、火身自下而上熄
    ///      / 落点 1.10–1.30s 脚下火苗立起 / 余韵 1.30–1.60s 小火稳住、余烬散。
    /// 剪影特征：上虚下空（根部抽空，顶部残几点火头）。
    /// 造型全自绘：只调 PxFlameBrush / PxEmberBrush / PxCharBrush 与 PxPainter 通用手法。
    /// 196×100、原点 (26,88)、1.6s、30fps、贴地。
    /// </summary>
    public sealed class PxTechChouxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chouxin", "抽薪·Draw the Fuel", 196, 100, 26, 88, 1.6f, 30, "ground");

        private const float Link = 0.15f;
        private const float DrainEnd = 1.10f;
        private const float RouseEnd = 1.30f;
        private const float Gone = 1.60f;

        private const float Tx = 150f;       // 对方火簇位置（局部）
        private const float ChX = Tx - 14f;  // 通道下端
        private const float ChY = 5f;

        private struct Tongue
        {
            public float Off, W, TallH, Lean, Seed;
        }

        private struct Drop
        {
            public float B0, Life, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly Tongue[] _target;
        private readonly Tongue[] _self;
        private readonly Drop[] _drops;
        private float _t;

        public PxTechChouxin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFE7A8"), PxColor.Hex("#FFC258"),
                PxColor.Hex("#FF9128"), PxColor.Hex("#D05711"), PxColor.Hex("#7E300B"),
                PxColor.Hex("#33110A")
            };
            _hot = PxColor.Fit(pal, 7);
            _spark = new[]
            {
                PxColor.Hex("#FFFBCC"), PxColor.Hex("#FFE07A"),
                PxColor.Hex("#FFA032"), PxColor.Hex("#E8601A")
            };
            _soot = PxColor.Hex("#33110A");
            _char = PxColor.Hex("#241006");
            _ember = PxColor.Hex("#D05711");
            _smoke = PxColor.Hex("#6B5A50");

            var r = new PxMath.Rng(seed * 17 + 11);

            // 对方火簇：五舌，居中最高
            _target = new Tongue[5];
            for (int i = 0; i < _target.Length; i++)
            {
                float u = (i + 0.5f) / _target.Length;
                _target[i] = new Tongue
                {
                    Off = (u - 0.5f) * 16f + r.Range(-1.0f, 1.0f),
                    W = 1.6f + 0.6f * r.Next(),
                    TallH = 17f + 11f * (1f - Math.Abs(u - 0.5f) * 1.8f) + 3f * r.Next(),
                    Lean = r.Range(-0.25f, 0.25f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 自己脚下复燃的一簇
            _self = new Tongue[3];
            for (int i = 0; i < _self.Length; i++)
            {
                float u = (i + 0.5f) / _self.Length;
                _self[i] = new Tongue
                {
                    Off = (u - 0.5f) * 10f,
                    W = 1.6f + 0.5f * r.Next(),
                    TallH = 9f + 4f * r.Next(),
                    Lean = r.Range(-0.3f, 0.3f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 沿抽吸通道下行的亮点
            _drops = new Drop[7];
            for (int i = 0; i < _drops.Length; i++)
                _drops[i] = new Drop
                {
                    B0 = 0.18f + 0.11f * i,
                    Life = 0.50f,
                    Seed = r.Int(0, 9000)
                };
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：对方脚下焦痕（抽完渐冷），自己脚下随复燃回暖。</summary>
        public void DrawBack(PxPainter p)
        {
            float drainU = PxMath.Smooth(Link, DrainEnd, _t);
            PxCharBrush.Patch(p, Tx, 0.5f, 8f, 1.6f, 417, _soot, _char, _ember,
                0.10f * (1f - drainU));

            float heat = 0.10f + 0.30f * PxMath.Smooth(1.05f, RouseEnd, _t);
            PxCharBrush.Patch(p, 0f, 0.5f, 8f, 1.6f, 313, _soot, _char, _ember, heat);
        }

        public void Draw(PxPainter p)
        {
            float drainU = PxMath.Smooth(Link, DrainEnd, _t);
            float linkK = PxMath.Smooth(0f, Link, _t);

            // 牵线（次要）：自己脚下到对方，抽完褪成淡丝
            float lineFade = 1f - PxMath.Smooth(DrainEnd, RouseEnd, _t);
            p.GlowLine(0f, 0f, Tx, 0f, 1.4f, _hot[2], 0.08f * linkK * lineFade);
            p.Line(0f, 0f, Tx, 0f, _hot[4], 0.10f + 0.12f * lineFade);

            // —— 对方火身：从根部往上一节节变暗、变矮 ——
            float alive = 1f - drainU;
            for (int i = 0; i < _target.Length; i++)
            {
                Tongue f = _target[i];
                float h = f.TallH * alive;
                if (h < 1.4f) continue;
                PxFlameBrush.Tongue(p, Tx + f.Off, 0.5f, h, f.W, f.Lean,
                    (int)f.Seed, _t, _hot, 0.8f);
            }

            // 末段：只剩火头几点在虚
            if (drainU > 0.62f)
            {
                float k = (1f - drainU) / 0.38f;
                for (int i = 0; i < _target.Length; i++)
                {
                    Tongue f = _target[i];
                    float top = f.TallH * alive;
                    if (top < 2f) continue;
                    PxEmberBrush.Ember(p, Tx + f.Off, -top, k, 0.9f, _spark, 2f);
                }
            }

            // —— 根部抽吸通道：2–3px 宽，斜向下侧，亮点顺流下行 ——
            if (drainU < 0.95f)
            {
                p.Line(Tx, 0f, ChX, ChY, _hot[4], 0.55f * (1f - drainU * 0.4f));
                p.Line(Tx - 2f, 0.4f, ChX, ChY, _hot[3], 0.35f * (1f - drainU * 0.4f));
            }
            for (int i = 0; i < _drops.Length; i++)
            {
                Drop d = _drops[i];
                float age = _t - d.B0;
                if (age < 0f || age > d.Life) continue;
                float u = age / d.Life;
                float x = Tx + (ChX - Tx) * u;
                float y = 0f + ChY * u;
                float k = 1f - u;
                PxEmberBrush.Ember(p, x, y, k, 1f, _spark, 2f);
                if (u < 0.7f)
                    p.Line(x, y, Tx + (ChX - Tx) * (u + 0.12f), 0f + ChY * (u + 0.12f),
                        _spark[2], 0.4f * k);
            }

            // —— 自己脚下：火苗重新立起 ——
            float rouse = PxMath.Smooth(1.05f, RouseEnd, _t);
            float cool = 1f - PxMath.Smooth(RouseEnd, Gone, _t);
            for (int i = 0; i < _self.Length; i++)
            {
                Tongue f = _self[i];
                float h = (3f + (f.TallH - 3f) * rouse) * cool;
                if (h < 1.4f) continue;
                float flick = 0.88f + 0.24f * PxMath.Noise(_t * 6.0f + f.Seed, (int)f.Seed);
                PxFlameBrush.Tongue(p, f.Off, 0.5f, h * flick, f.W, f.Lean,
                    (int)f.Seed, _t, _hot, 1f);
            }
            if (rouse > 0.5f)
            {
                p.Glow(0f, -1f, 4.5f, _hot[2], 0.30f * rouse * cool);
                p.Dot(0f, -1f, _hot[0], 0.85f * rouse * cool);
            }

            // 收尾余烬与暖灰烟
            if (_t > RouseEnd)
            {
                float k = 1f - PxMath.Smooth(RouseEnd, Gone, _t);
                for (int i = 0; i < 3; i++)
                    PxEmberBrush.Ember(p, (i - 1) * 4f, -2f - i, 0.45f * k, 0.9f, _spark, 2f);
                float st = PxMath.Smooth(RouseEnd + 0.1f, Gone, _t);
                p.Dot(2f, -8f - 4f * st, _smoke, 0.18f * k);
            }
        }
    }
}
