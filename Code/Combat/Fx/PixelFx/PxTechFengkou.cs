using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 风口·Gust Mouth（px-tech-fengkou）：Field·Debuff，焚风律·三阶。
    /// 现象：风口张开、气往里灌——先出现一个空洞（周围被拉弯的流线围出空洞感，
    /// 不画实心黑洞），随后流线从四周朝洞口收，穿过去后在对侧被吹散成一片短刮痕。
    /// 造型全自绘：风是透明的，只用 1px 流线、弯弧、短刮痕与暖灰尘点表达；
    /// 禁实心黑洞 / 色块 / 涡盘。220×104、原点 (60,80)、2.2s、30fps、贴地。
    /// </summary>
    public sealed class PxTechFengkou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fengkou", "风口·Gust Mouth", 220, 104, 60, 80, 2.2f, 30, "ground");

        private const float Form = 0.30f;
        private const float InEnd = 1.30f;
        private const float Gone = 2.20f;
        private const float Cx = 40f;    // 洞口中心
        private const float Cy = -18f;
        private const float Rring = 11f;
        private const float Rout = 38f;
        private const float Rfar = 22f;

        private struct Ray
        {
            public float Theta;
            public float Seed;
        }

        private struct Mote
        {
            public float Theta, Rad, Size, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _dust;
        private readonly Ray[] _rays;
        private readonly Mote[] _motes;
        private float _t;

        public PxTechFengkou(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#FFFFFF"), PxColor.Hex("#FFEBC8"), PxColor.Hex("#FFC078"),
                PxColor.Hex("#FF8A38"), PxColor.Hex("#C24E16"), PxColor.Hex("#7A2C0E"),
                PxColor.Hex("#2E1209")
            };
            _hot = PxColor.Fit(pal, 7);
            _dust = PxBrushGust.DustRamp();

            var r = new PxMath.Rng(seed * 19 + 5);

            // 四周收进洞口的流线：角度均匀铺开，带错开抖动
            _rays = new Ray[22];
            for (int i = 0; i < _rays.Length; i++)
            {
                _rays[i] = new Ray
                {
                    Theta = i / (float)_rays.Length * PxMath.TAU + r.Range(-0.12f, 0.12f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 被气流卷着往洞口旋的尘点
            _motes = new Mote[24];
            for (int i = 0; i < _motes.Length; i++)
            {
                _motes[i] = new Mote
                {
                    Theta = r.Range(0f, PxMath.TAU),
                    Rad = r.Range(18f, 32f),
                    Size = r.Range(1.0f, 1.7f),
                    Seed = r.Int(0, 9000)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>背层：本条风体全在前层流线表达，背层留空。</summary>
        public void DrawBack(PxPainter p) { }

        /// <summary>洞口环上一段弯弧：切线方向的短流线，围出中空感。</summary>
        private void RingArc(PxPainter p, float theta, float env, uint col, float a)
        {
            float px = 0f, py = 0f;
            for (int s = 0; s <= 5; s++)
            {
                float th = theta - 0.30f + 0.60f * s / 5f;
                float x = Cx + (float)Math.Cos(th) * Rring;
                float y = Cy + (float)Math.Sin(th) * Rring * 0.55f;
                if (s > 0) p.Line(px, py, x, y, col, a * env);
                px = x; py = y;
            }
        }

        public void Draw(PxPainter p)
        {
            // 环带包络：起手亮出，灌满后随余韵收淡
            float env;
            if (_t <= Form) env = _t / Form;
            else if (_t < InEnd) env = 1f;
            else env = 1f - PxMath.Clamp((_t - InEnd) / (Gone - InEnd));

            // —— 洞口：一圈被拉弯的流线围出中空，中心不填色 ——
            for (int i = 0; i < 16; i++)
            {
                float th = i / 16f * PxMath.TAU + 0.2f;
                RingArc(p, th, env, i % 2 == 0 ? _hot[3] : _dust[0], 0.60f);
            }

            // —— 四周流线朝洞口收，穿过去后在对侧散成短刮痕 ——
            if (_t > Form)
            {
                float u = PxMath.Clamp((_t - Form) / (InEnd - Form));
                foreach (var ray in _rays)
                {
                    float dx = (float)Math.Cos(ray.Theta);
                    float dy = (float)Math.Sin(ray.Theta) * 0.55f;
                    // 收进段：外沿 → 洞口
                    float approach = Rout * (1f - 0.72f * u);
                    float ax = Cx + dx * Rout, ay = Cy + dy * Rout;
                    float px = Cx + dx * approach, py = Cy + dy * approach;
                    p.Line(ax, ay, px, py, _hot[3], 0.55f * u * env);
                    // 伴生一条偏角的淡副线，加厚流线
                    float dx2 = (float)Math.Cos(ray.Theta + 0.07f);
                    float dy2 = (float)Math.Sin(ray.Theta + 0.07f) * 0.55f;
                    p.Line(Cx + dx2 * Rout, Cy + dy2 * Rout,
                        Cx + dx2 * approach, Cy + dy2 * approach, _dust[0], 0.30f * u * env);

                    // 对侧散出段：洞口 → 远侧，断成短刮痕
                    float bx = Cx - dx * Rfar, by = Cy - dy * Rfar;
                    float mx = Cx - dx * Rfar * 0.5f, my = Cy - dy * Rfar * 0.5f;
                    if (u > 0.35f)
                    {
                        float ea = (u - 0.35f) / 0.65f;
                        p.Line(Cx, Cy, mx, my, _hot[2], 0.40f * ea * env);
                        if (PxMath.Rand((int)ray.Seed, 3, 1) > 0.25f)
                            p.Line(mx, my, bx, by, _dust[0], 0.35f * ea * env);
                    }
                }
            }

            // —— 尘点：绕着洞口旋进，余韵落回地面 ——
            foreach (var m in _motes)
            {
                float age = Math.Max(0f, _t - Form);
                float ang = m.Theta + 1.6f * age;
                float rad = m.Rad * (1f - 0.55f * PxMath.Clamp(age / 1.0f));
                float x = Cx + (float)Math.Cos(ang) * rad;
                float y = Cy + (float)Math.Sin(ang) * rad * 0.55f;
                if (_t > InEnd) y = PxMath.Lerp(y, 0.5f, PxMath.Clamp((_t - InEnd) / 0.6f));
                float k = env;
                PxBrushGust.DustMote(p, x, y, k, m.Size, _dust);
            }
        }
    }
}
