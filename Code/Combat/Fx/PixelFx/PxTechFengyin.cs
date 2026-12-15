using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 风引·Wind Draw（px-tech-fengyin）：Ranged·Damage/Beam，焚风律·二阶。
    /// 现象：周围零散的风被收拢引成一束——起手散着几条方向不一的短乱流线，
    /// 中段被拉齐到同一方向、汇成一条 3–4px 宽的主风束（束内快慢不一的细流线，末梢拉长淡尾），
    /// 末段主束侧向偏移带走。
    /// 造型全自绘：风是透明的，只用 1px 流线、短条纹、拖尾与被吹动的暖灰尘点表达；
    /// 禁任何实心色块 / 胶囊 / 柱体。220×80、原点 (24,44)、1.0s、30fps、贴地单发。
    /// </summary>
    public sealed class PxTechFengyin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengyin", "风引·Wind Draw", 220, 80, 24, 44, 1.0f, 30, "ground");

        private const float Form = 0.22f;
        private const float Merge = 0.62f;
        private const float Gone = 1.00f;
        private const float Travel = 170f;

        private struct Stray
        {
            public float Ax, Ay, A0, Len, Seed;
        }

        private struct Strand
        {
            public float Off;     // 束内竖向偏移
            public float Spd;     // 快慢档
            public float Seed;
        }

        private struct Mote
        {
            public float X0, Y0, Vx, Life, Size;
        }

        private readonly uint[] _hot;
        private readonly uint[] _dust;
        private readonly Stray[] _strays;
        private readonly Strand[] _strands;
        private readonly Mote[] _motes;
        private float _t;

        public PxTechFengyin(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFEBC8"), PxColor.Hex("#FFC078"),
                PxColor.Hex("#FF8A38"), PxColor.Hex("#C24E16"), PxColor.Hex("#7A2C0E"),
                PxColor.Hex("#2E1209")
            };
            _hot = PxColor.Fit(pal, 7);
            _dust = PxBrushGust.DustRamp();

            var r = new PxMath.Rng(seed * 29 + 13);

            // 起手散乱短流线：锚点与方向错开，不成束
            _strays = new Stray[6];
            float[] ax = { -4f, 16f, 2f, 20f, 8f, 14f };
            float[] ay = { -24f, -10f, -30f, -18f, -6f, -26f };
            float[] a0 = { 0.9f, -0.7f, 0.35f, -1.2f, 0.15f, -0.3f };
            for (int i = 0; i < _strays.Length; i++)
            {
                _strays[i] = new Stray
                {
                    Ax = ax[i], Ay = ay[i], A0 = a0[i],
                    Len = r.Range(8f, 12f), Seed = r.Int(0, 9000)
                };
            }

            // 主风束内十六条细流线：竖向错开、速度不一
            _strands = new Strand[16];
            for (int i = 0; i < _strands.Length; i++)
            {
                _strands[i] = new Strand
                {
                    Off = (i - 7.5f) * 1.05f,
                    Spd = 0.85f + 0.08f * i,
                    Seed = r.Int(0, 9000)
                };
            }

            // 被风带动的暖灰尘点
            _motes = new Mote[24];
            for (int i = 0; i < _motes.Length; i++)
            {
                _motes[i] = new Mote
                {
                    X0 = r.Range(8f, 80f),
                    Y0 = r.Range(-24f, -6f),
                    Vx = r.Range(16f, 30f),
                    Life = r.Range(0.40f, 0.58f),
                    Size = r.Range(1.0f, 1.6f)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：本条风体全在前层流线表达，背层留空。</summary>
        public void DrawBack(PxPainter p) { }

        /// <summary>前层：散乱流线 → 收拢主束 → 侧向带走；尘点随行。</summary>
        public void Draw(PxPainter p)
        {
            // —— 起手：几条方向不一的短乱流线，各自轻晃 ——
            if (_t < Form)
            {
                float u = _t / Form;
                foreach (var s in _strays)
                {
                    float wob = 0.30f * (float)Math.Sin(_t * 8f + s.Seed);
                    float ang = s.A0 + wob;
                    float x2 = s.Ax + (float)Math.Cos(ang) * s.Len;
                    float y2 = s.Ay + (float)Math.Sin(ang) * s.Len;
                    p.Line(s.Ax, s.Ay, x2, y2, _hot[2], 0.55f + 0.35f * u);
                    p.Dot(s.Ax, s.Ay, _hot[1], 0.6f * u);
                }
            }

            // —— 中段：拉齐成一条主风束，束内流线快慢不一，末梢拉长淡尾 ——
            if (_t >= Form && _t < Merge)
            {
                float u = PxMath.Clamp((_t - Form) / (Merge - Form));
                float headBase = 12f + (Travel - 12f) * PxMath.OutQuad(u);
                p.Glow(14f, -16f, 7f, _hot[3], 0.20f * u);

                // 两道更宽的淡扫痕，把主束的体量托起来（仍是细线，不填色）
                p.Line(headBase - 14f, -20f, headBase, -20f, _dust[0], 0.25f * u);
                p.Line(headBase - 14f, -12f, headBase, -12f, _dust[0], 0.25f * u);

                for (int i = 0; i < _strands.Length; i++)
                {
                    var s = _strands[i];
                    float head = headBase * s.Spd;
                    float y = -16f + s.Off;
                    float wake = 36f + 8f * u;
                    float tail = head - wake;
                    uint col = i == 5 ? _hot[1] : i % 2 == 0 ? _hot[2] : _hot[3];
                    p.Line(tail, y, head, y, col, 0.80f * u);
                    // 束缘两道淡暖边，把束压成 3–4px 宽
                    p.Line(tail, y + 0.8f, head, y + 0.8f, _hot[4], 0.35f * u);
                    p.Line(tail, y - 0.8f, head, y - 0.8f, _hot[4], 0.30f * u);
                    // 末梢被拉长的淡尾
                    p.Line(head - wake * 1.7f, y + 0.5f, tail, y, _dust[0], 0.40f * u);
                }
            }

            // —— 末段：主束侧向偏移，断成几段短条纹散去 ——
            if (_t >= Merge)
            {
                float v = PxMath.Clamp((_t - Merge) / (Gone - Merge));
                float dy = -5f * v;
                float head = Travel - 12f * v;
                float a = 0.75f * (1f - v);
                for (int i = 0; i < _strands.Length; i++)
                {
                    var s = _strands[i];
                    if (i % 3 == 2) continue; // 部分流线先行散掉，不聚成竖条
                    float y = -16f + s.Off + dy;
                    // 每道条纹按序号错开横纵坐标，断成零散短刮痕，不排成块
                    float jx = (i % 5 - 2) * 6f;
                    p.Line(head - 16f + jx, y, head - 11f + jx, y, _hot[4], a);
                    p.Line(head - 5f + jx, y, head - 2f + jx, y, _hot[2], a);
                }
            }

            // 被风带动的尘点：随束向右，略上浮后散
            foreach (var m in _motes)
            {
                float age = _t - 0.12f;
                if (age < 0f || age > m.Life) continue;
                float k = 1f - age / m.Life;
                float x = m.X0 + m.Vx * age;
                float y = m.Y0 - 1.5f * age;
                PxBrushGust.DustMote(p, x, y, k, m.Size, _dust);
            }
        }
    }
}
