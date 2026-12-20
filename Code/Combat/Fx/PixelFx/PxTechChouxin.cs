using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 抽薪·Draw the Fuel（px-tech-chouxin）：纯特效形状层。
    /// 抽丝火绳（暖光晕外层 + 橙红中绳 + 白热芯线 + 丝头亮核 + 顺丝亮点）、远端火簇抽虚残火头与暖灰烟、
    /// 拽回小冲击白闪、脚下火苗立起、脚边零星余烬；单位本身姿态由 ActorPosture 姿态控制器驱动，本层不再绘制自绘单位剪影。
    /// 196×100、原点 (26,88)、1.6s、30fps、贴地。
    /// </summary>
    public sealed class PxTechChouxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chouxin", "抽薪·Draw the Fuel", 196, 100, 26, 88, 1.6f, 30, "ground");

        private const float Dur = 1.60f;
        private const float Link = 0.15f;       // 火丝成形
        private const float ExtendEnd = 0.55f;  // 丝头抽到远端
        private const float YankAt = 0.82f;      // 回拽起手
        private const float PullEnd = 1.08f;     // 火核拉回脚边
        private const float RouseEnd = 1.12f;    // 脚下火苗立稳
        private const float Tx = 150f;          // 远端火簇位置（局部）
        private const float Hx = 10f;           // 出手锚点（局部）
        private const float Hy = -18f;

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke;
        private readonly uint _white;
        private readonly int _seed;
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
            _white = PxColor.White;
            _seed = seed * 17 + 11;
        }

        public void Update(float dt) { _t += dt; }

        /// <summary>火丝丝头当前 x：抽出 → 绷紧 → 回拽拉回。</summary>
        private float TipX()
        {
            if (_t < Link) return Hx;
            if (_t < ExtendEnd)
            {
                float u = PxMath.Seg(_t, Link, ExtendEnd);
                return Hx + (Tx - Hx) * PxMath.OutCubic(u);
            }
            if (_t < YankAt) return Tx;
            if (_t < PullEnd)
            {
                float u = PxMath.Seg(_t, YankAt, PullEnd);
                return Tx + (Hx - Tx) * PxStick.EaseT(PxStick.Ease.Snap, u);
            }
            return Hx;
        }

        // ======================= 背层：焦痕底 =======================

        public void DrawBack(PxPainter p)
        {
            // 远端火簇脚下焦痕：抽完渐冷
            float drainU = PxMath.Smooth(Link, YankAt, _t);
            PxCharBrush.Patch(p, Tx, 0.5f, 8f, 1.6f, 417, _soot, _char, _ember, 0.10f * (1f - drainU));

            // 自己脚下随复燃回暖
            float heat = 0.10f + 0.30f * PxMath.Smooth(1.00f, RouseEnd, _t);
            PxCharBrush.Patch(p, 0f, 0.5f, 8f, 1.6f, 313, _soot, _char, _ember, heat);
        }

        // ======================= 前层：火丝 + 残火复燃 =======================

        public void Draw(PxPainter p)
        {
            float t = _t;

            PxStick.Shake(t, YankAt, 0.22f, 1.6f, _seed + 21, out float shx, out float shy);

            DrawThread(p, t, shx, shy);
            DrawRemoteFlame(p, t);

            // 拽回瞬间小冲击白闪
            PxStick.Impact(p, 6f + shx, -12f + shy, t, YankAt, 18f, 0.90f, _white, _hot[2], _hot[1], _seed + 31, 8, 0.18f);

            DrawOwnFlame(p, t);
            DrawPullEmbers(p, t);
        }

        /// <summary>抽丝火绳：暖光晕外层 + 橙红中绳 + 白热芯线，丝头一颗亮核；两端亮点顺丝走。</summary>
        private void DrawThread(PxPainter p, float t, float shx, float shy)
        {
            if (t < Link || t > PullEnd + 0.05f) return;
            float tip = TipX();
            float a = 1f - PxMath.Seg(t, PullEnd, PullEnd + 0.10f);
            float x0 = Hx + shx, y0 = Hy + shy;
            float x1 = tip, y1 = Hy + shy;

            p.GlowLine(x0, y0, x1, y1, 1.8f, _hot[2], 0.30f * a);
            p.Line(x0, y0, x1, y1, _hot[4], 0.55f * a);
            p.Line(x0, y0 - 1f, x1, y1 - 1f, _hot[3], 0.40f * a);
            p.Line(x0, y0, x1, y1, _hot[1], 0.75f * a);

            // 丝头亮核
            p.Glow(x1, y1, 4.5f, _hot[2], 0.45f * a);
            p.Dot(x1, y1, _hot[0], Math.Min(1f, 0.9f * a));

            // 顺丝外走的亮点（抽出段）
            const int N = 7;
            for (int i = 0; i < N; i++)
            {
                float b0 = 0.18f + 0.045f * i;
                float age = t - b0;
                if (age < 0f || age > 0.34f) continue;
                float k = 1f - age / 0.34f;
                float u = age / 0.34f;
                float x = Hx + (Tx - Hx) * u;
                PxEmberBrush.Ember(p, x, Hy, k, 1.0f, _spark, 0.5f);
            }

            // 顺丝回拽的亮点（回拽段）
            for (int i = 0; i < N; i++)
            {
                float b0 = YankAt + 0.030f * i;
                float age = t - b0;
                if (age < 0f || age > 0.24f) continue;
                float k = 1f - age / 0.24f;
                float u = age / 0.24f;
                float x = Tx + (Hx - Tx) * u;
                PxEmberBrush.Ember(p, x, Hy, k, 1.1f, _spark, 0.5f);
            }
        }

        /// <summary>远端火簇：被抽得自下而上变暗变矮，末段只剩几点残火头；拽完熄火留暖灰烟。</summary>
        private void DrawRemoteFlame(PxPainter p, float t)
        {
            float drainU = PxMath.Smooth(Link, YankAt, t);
            float alive = 1f - drainU;

            // 五舌火簇，居中最高
            const int N = 5;
            for (int i = 0; i < N; i++)
            {
                float u = (i + 0.5f) / N;
                float off = (u - 0.5f) * 16f;
                float tall = 17f + 11f * (1f - Math.Abs(u - 0.5f) * 1.8f);
                float h = tall * alive;
                if (h < 1.4f) continue;
                float lean = PxStick.HS(_seed, i, 3) * 0.25f;
                PxFlameBrush.Tongue(p, Tx + off, 0.5f, h, 1.8f, lean, _seed + 100 + i, t, _hot, 0.8f);
            }

            // 末段：只剩火头几点在虚
            if (drainU > 0.62f)
            {
                float k = (1f - drainU) / 0.38f;
                for (int i = 0; i < N; i++)
                {
                    float u = (i + 0.5f) / N;
                    float off = (u - 0.5f) * 16f;
                    float tall = 17f + 11f * (1f - Math.Abs(u - 0.5f) * 1.8f);
                    float top = tall * alive;
                    if (top < 2f) continue;
                    PxEmberBrush.Ember(p, Tx + off, -top, k, 0.9f, _spark, 2f);
                }
            }

            // 拽完：远端两点暖灰烟
            if (t > YankAt)
            {
                float st = PxMath.Smooth(YankAt, PullEnd, t);
                float k = 1f - PxMath.Seg(PullEnd, Dur, t);
                p.Dot(Tx - 3f, -6f - 4f * st, _smoke, 0.18f * k);
                p.Dot(Tx + 3f, -8f - 5f * st, _smoke, 0.15f * k);
            }
        }

        /// <summary>自己脚下：火苗随回拽立起稳住，余温散后渐冷。</summary>
        private void DrawOwnFlame(PxPainter p, float t)
        {
            float rouse = PxMath.Smooth(1.00f, RouseEnd, t);
            float cool = 1f - PxMath.Seg(RouseEnd, Dur, t);
            const int N = 3;
            for (int i = 0; i < N; i++)
            {
                float u = (i + 0.5f) / N;
                float off = (u - 0.5f) * 10f;
                float tall = 9f + 4f * PxStick.H(_seed, i, 7);
                float h = (3f + (tall - 3f) * rouse) * cool;
                if (h < 1.4f) continue;
                float flick = 0.88f + 0.24f * PxMath.Noise(t * 6.0f + i, _seed + i);
                float lean = PxStick.HS(_seed, i, 9) * 0.30f;
                PxFlameBrush.Tongue(p, off, 0.5f, h * flick, 1.7f, lean, _seed + 200 + i, t, _hot, 1f);
            }
            if (rouse > 0.5f)
            {
                p.Glow(0f, -1f, 4.5f, _hot[2], 0.30f * rouse * cool);
                p.Dot(0f, -1f, _hot[0], 0.85f * rouse * cool);
            }
        }

        /// <summary>余韵：脚边零星余烬，收尾淡出（留一点残烬不画全空）。</summary>
        private void DrawPullEmbers(PxPainter p, float t)
        {
            if (t < RouseEnd) return;
            float k = Math.Max(0.06f, 1f - PxMath.Seg(RouseEnd + 0.10f, Dur, t));
            for (int i = 0; i < 3; i++)
                PxEmberBrush.Ember(p, (i - 1) * 4f, -2f - i, 0.45f * k, 0.9f, _spark, 2f);
        }
    }
}
