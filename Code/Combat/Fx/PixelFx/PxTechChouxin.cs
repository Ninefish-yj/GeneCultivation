using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 抽薪·Draw the Fuel（px-tech-chouxin）：抽丝拉回火·WorldBox 单位逐帧动作重做。
    /// 关键姿态链：站立右臂前伸（预备）→ 收手抱胸蓄势（预兆）
    /// → 手臂猛甩向右、一根火丝自手边抽出（发力：臂伸直、身子前探，2~3 帧到位）
    /// → 火丝拉到最长绷紧（远端火簇抽虚成几点残火头）
    /// → 往回一拽：手臂收臂回弹（OutBack），火丝拖着火核拉回脚边，拽回瞬间小冲击白闪 + 轻震屏
    /// → 脚下火苗立起稳住、余烬散（余韵淡出）。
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

        // WorldBox 单位骨架关键姿态：u, hx, hy, lean, aL1, aL2, aR1, aR2, lL1, lL2, lR1, lR2, scale
        private static readonly float[] PoseKeys =
        {
            0.000f, 0f, -14f, 6f, -28f, -10f, 72f, 4f, -6f, 8f, 6f, -8f, 1.00f,  // 站立前伸
            0.100f, 0f, -12f, -8f, -40f, -14f, 22f, -72f, -10f, 14f, 10f, -14f, 0.96f, // 收手蓄势
            0.240f, 0f, -14f, 15f, -52f, -16f, 86f, 6f, -8f, 10f, 8f, -10f, 1.08f, // 甩出臂伸直
            0.420f, 0f, -13f, 17f, -48f, -14f, 78f, 10f, -8f, 10f, 8f, -10f, 1.04f, // 丝到最长
            0.520f, 0f, -11f, -13f, -30f, -12f, -22f, -80f, -14f, 18f, 14f, -18f, 0.94f, // 回拽收臂
            0.680f, 0f, -15f, 2f, -26f, -10f, 36f, -38f, -6f, 8f, 6f, -8f, 1.00f,  // 拽回定格
            0.820f, 0f, -15f, 3f, -22f, -8f, 22f, -6f, -6f, 8f, 6f, -8f, 1.00f,   // 垂臂回稳
            1.000f, 0f, -15f, 3f, -22f, -8f, 22f, -6f, -6f, 8f, 6f, -8f, 0.98f,
        };

        // 体温（0 灰 → 1 白热）：甩出渐热 → 拽回到顶 → 冷却
        private static readonly float[] HeatKeys =
        {
            0.000f, 0.20f, 0.100f, 0.30f, 0.240f, 0.65f, 0.420f, 0.55f,
            0.520f, 0.90f, 0.680f, 0.70f, 0.820f, 0.35f, 1.000f, 0.05f
        };

        private static readonly float[] AlphaKeys =
        {
            0.000f, 0.50f, 0.100f, 0.80f, 0.240f, 1.00f, 0.600f, 0.95f,
            0.850f, 0.55f, 0.940f, 0.20f, 1.000f, 0.00f
        };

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

        private static uint HeatColor(uint[] hot, float heat)
        {
            if (heat < 0.30f) return PxColor.Mix(hot[6], hot[5], heat / 0.30f);
            if (heat < 0.60f) return PxColor.Mix(hot[5], hot[4], (heat - 0.30f) / 0.30f);
            if (heat < 0.86f) return PxColor.Mix(hot[4], hot[2], (heat - 0.60f) / 0.26f);
            return PxColor.Mix(hot[2], hot[0], (heat - 0.86f) / 0.14f);
        }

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

        // ======================= 前层：火丝 + WorldBox 单位 + 残火复燃 =======================

        public void Draw(PxPainter p)
        {
            float t = _t, u = t / Dur;
            float heat = PxStick.Key(u, PxStick.Ease.InOut, HeatKeys);
            float alpha = PxStick.Key(u, PxStick.Ease.InOut, AlphaKeys);

            PxStick.Shake(t, YankAt, 0.22f, 1.6f, _seed + 21, out float shx, out float shy);

            DrawThread(p, t, shx, shy);
            DrawRemoteFlame(p, t);

            // 姿态残影（smear）：甩出与回拽两个发力段各留 2~3 个错位骨架淡影
            float sm = PxMath.Seg(u, 0.180f, 0.230f) * (1f - PxMath.Seg(u, 0.300f, 0.400f))
                     + PxMath.Seg(u, 0.480f, 0.520f) * (1f - PxMath.Seg(u, 0.560f, 0.660f));
            sm = Math.Min(1f, sm);
            if (sm > 0.01f)
                PxStick.Smear(p, u, 0.070f, 3, 0.50f, uu => DrawFigureLayer(p, uu, 0.85f * sm, heat * 0.85f + 0.12f, shx, shy));

            if (alpha > 0.01f) DrawFigureLayer(p, u, alpha, heat, shx, shy);

            // 拽回瞬间小冲击白闪
            PxStick.Impact(p, 6f + shx, -12f + shy, t, YankAt, 18f, 0.90f, _white, _hot[2], _hot[1], _seed + 31, 8, 0.18f);

            DrawOwnFlame(p, t);
            DrawPullEmbers(p, t);
        }

        /// <summary>画一层骨架（heat 定色：灰 → 暗红 → 橙 → 白热）。</summary>
        private void DrawFigureLayer(PxPainter p, float u, float alpha, float heat, float shx, float shy)
        {
            PxStick.Figure pose = PxStick.SamplePose(u, PoseKeys);
            pose.Hx += shx;
            pose.Hy += shy;
            uint body = HeatColor(_hot, heat);
            uint core = heat > 0.45f ? (heat > 0.82f ? _hot[0] : _hot[1]) : 0u;
            PxStick.DrawFigure(p, pose, body, core, alpha, 2);
            if (heat > 0.50f)
                p.Glow(pose.Hx, pose.Hy - 6f * pose.Scale, 12f * pose.Scale, _hot[2], 0.20f * alpha);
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
