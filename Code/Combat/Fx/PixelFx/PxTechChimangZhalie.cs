using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炽蟒·炸裂（px-tech-chimang_zhalie）：炽蟒浑身转白，走过之处空气接连炸裂，一道火龙卷贴着地面翻卷而过，沿路寸草不留。
    /// 自绘重做（炽白橙 8 阶，204×136 / 3.0s / 30fps / 贴地）。
    /// 分镜：白亮锐蟒身自左碾过画幅（S 形横掠，浑身透白）→ 它身后沿路径间隔爆出四处实心闷爆
    /// （实心核 + 短焰舌 + 碎火星 + 焦痕，节奏递进）→ 一道贴地火龙卷翻卷跟进（螺旋卷绕火柱/火带，亮芯 + 外侧火舌，卷过处留焦痕）
    /// → 尾段焦痕余烬拖到最后一帧。全程实心落色，不用细线椭圆环、网点填充、白色星爆。
    /// </summary>
    public sealed class PxTechChimangZhalie : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chimang_zhalie", "炽蟒·炸裂", 204, 136, 102, 112, 3f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351006");
        private static readonly uint C2 = PxColor.Hex("#531707");
        private static readonly uint C3 = PxColor.Hex("#92290B");
        private static readonly uint C4 = PxColor.Hex("#D03C0F");
        private static readonly uint C5 = PxColor.Hex("#FF4610");
        private static readonly uint C6 = PxColor.Hex("#FFA97F");
        private static readonly uint C7 = PxColor.Hex("#FFD6C0");
        private static readonly uint CW = PxColor.Hex("#FFFFFF");   // 亮芯纯白（蟒头/脊高光/白热核）
        private static readonly uint[] Spark = {
            PxColor.Hex("#FFD6C0"), PxColor.Hex("#FF9338"), PxColor.Hex("#FF4610"), PxColor.Hex("#DA3C0F") };

        /// <summary>白亮蟒身：暗描边 → 暗腹 → 亮橙身 → 白热脊 → 白芯。</summary>
        private static readonly PxTechFamKit.Ramp SerpWhite = new PxTechFamKit.Ramp(C1, C3, C5, C7, CW);
        private static readonly PxTechFamKit.Ramp SerpCold = new PxTechFamKit.Ramp(C1, C2, C2, C3, C4);
        /// <summary>火龙卷：暗 → 暗红 → 橙身 → 亮脊 → 白芯。</summary>
        private static readonly PxTechFamKit.Ramp Tornado = new PxTechFamKit.Ramp(C0, C2, C3, C5, C7);
        private static readonly PxTechFamKit.Ramp TornadoCold = new PxTechFamKit.Ramp(C0, C1, C2, C3, C4);

        private const float TSerp0 = 0.15f, TSerp1 = 1.05f;
        private const float TTorn0 = 0.90f, TTorn1 = 2.10f;
        private const float TGone0 = 2.35f, TGone1 = 2.92f;
        private readonly int _seed = 6872;
        private float _t;

        public void Update(float dt) { _t += dt; }

        /// <summary>尾段收束（留底量保证末帧可见）。</summary>
        private float Settle { get { return Math.Max(0.15f, 1f - PxMath.Smooth(TGone0, TGone1, _t)); } }
        private bool Dim { get { return Settle < 0.55f; } }

        /// <summary>蟒身铺到的进度 0..1。</summary>
        private float SerpK
        {
            get
            {
                if (_t < TSerp0) return 0f;
                if (_t < TSerp1) return PxMath.OutCubic(PxMath.Seg(_t, TSerp0, TSerp1));
                return 1f;
            }
        }

        /// <summary>火龙卷中心 x：自左贴地翻卷到右。</summary>
        private float TornX
        {
            get
            {
                if (_t < TTorn0) return -24f;
                if (_t < TTorn1) return -24f + 68f * PxMath.OutCubic(PxMath.Seg(_t, TTorn0, TTorn1));
                return 44f;
            }
        }

        /// <summary>四处闷爆：时刻 / 落点 x。</summary>
        private static readonly float[] BurstT = { 0.50f, 0.85f, 1.20f, 1.55f };
        private static readonly float[] BurstX = { -38f, -4f, 30f, 52f };

        public void DrawBack(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float k = Settle;
            // 沿路焦痕：蟒身与龙卷碾过的地面暗斑，随推进铺开
            for (int j = 0; j < 5; j++)
            {
                float fx = -64f + j * 30f;
                float appear = PxMath.Seg(t, 0.30f + j * 0.28f, 0.60f + j * 0.28f);
                if (appear <= 0.02f) continue;
                float dim = 1f - 0.16f * j;
                p.Ellipse(fx, 1f, 17f, 4.4f, C1, 1f);
                if (dim * k > 0.22f) p.Ellipse(fx, 0.6f, 11f, 2.6f, C2, 1f);
            }
            p.Glow(TornX, -6f, 30f, C4, 0.14f * k);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f || Settle <= 0.02f) return;
            DrawSerpent(p, t);
            for (int i = 0; i < BurstT.Length; i++) DrawBurst(p, BurstX[i], t - BurstT[i], i);
            DrawTornado(p, t);
            DrawEmbers(p, t);
        }

        /// <summary>白亮蟒身：S 形横掠，浑身透白，头端白芯最亮；1.6s 后离场。</summary>
        private void DrawSerpent(PxPainter p, float t)
        {
            if (t > 1.60f) return;
            float sk = SerpK;
            if (sk <= 0.02f) return;
            PxTechFamKit.Ramp ramp = Dim ? SerpCold : SerpWhite;
            PxTechFamKit.Serpent(p, SerpPath, 0f, sk, 6.5f, 5.0f, ramp, 1f, 1.2f, 8f, 0f, 10);
            // 蟒头：最前端一颗白亮头团
            if (sk > 0.2f)
            {
                float hx, hy; SerpPath(sk, out hx, out hy);
                p.Circle(hx, hy, 5.5f, Dim ? C3 : C5, 1f);
                p.Circle(hx, hy, 3.6f, Dim ? C4 : C7, 1f);
                p.Circle(hx - 0.4f, hy - 0.5f, 1.6f, C7, 1f);
                p.Dot(hx - 0.6f, hy - 0.8f, Dim ? C7 : CW, 1f);
            }
        }

        /// <summary>蟒身 S 形路径。</summary>
        private static void SerpPath(float u, out float x, out float y)
        {
            x = -70f + 140f * u;
            y = -30f + 8f * (float)Math.Sin(u * PxMath.TAU);
        }

        /// <summary>一处实心闷爆：实心核 + 四根尖短焰舌 + 碎火星；过后只留焦痕。</summary>
        private void DrawBurst(PxPainter p, float bx, float age, int idx)
        {
            // 焦痕在爆点后一直留着
            if (age > 0f)
            {
                p.Ellipse(bx, 1f, 13f, 3.6f, C1, 1f);
                p.Ellipse(bx, 0.6f, 8f, 2.2f, C2, 1f);
            }
            if (age < 0f || age > 0.34f) return;
            float k = 1f - age / 0.34f;
            uint cA = Dim ? C2 : C4, cB = Dim ? C3 : C5, cC = Dim ? C4 : C7;
            p.Circle(bx, -22f, 9.5f * k, cA, 1f);
            p.Circle(bx, -22f, 5.5f * k, cB, 1f);
            if (k > 0.3f) p.Circle(bx, -22f, 2.8f * k, cC, 1f);
            // 五根尖短焰舌
            for (int i = 0; i < 5; i++)
            {
                float ang = i * PxMath.PI * 2f / 5f + 0.4f;
                float tx = bx + (float)Math.Cos(ang) * 7f;
                float ty = -22f + (float)Math.Sin(ang) * 5f;
                PxTechFamKit.SolidFlame(p, tx, ty, 10f * k, 4.5f, (float)Math.Cos(ang) * 3f, 0.8f, _t,
                    _seed + 60 + idx * 5 + i, C3, cB, cC, 1f);
            }
            PxStick.Sparks(p, bx, -22f, _t, BurstT[idx], 0.40f, 7, -2.4f, 0.8f, 24f, 66f, 60f,
                _seed + 80 + idx, Spark, 1f, 1.5f, 0f);
        }

        /// <summary>贴地火龙卷：三条螺旋卷绕火带 + 顶沿高火舌 + 贴地碎焰。</summary>
        private void DrawTornado(PxPainter p, float t)
        {
            float tx = TornX;
            bool active = t >= TTorn0 && t <= 2.30f;
            if (!active) return;
            PxTechFamKit.Ramp ramp = Dim ? TornadoCold : Tornado;
            for (int i = 0; i < 3; i++)
            {
                PxTechFamKit.Serpent(p, (float u, out float x, out float y) => TornPath(i, u, out x, out y, tx),
                    0f, 1f, 4.6f, 3.0f, ramp, 1f, 0f, 6f, i * 1.1f, 8);
            }
            // 顶部散开的高火舌
            for (int i = 0; i < 5; i++)
            {
                float an = i * PxMath.PI * 2f / 5f;
                float fx = tx + 9f * (float)Math.Cos(an);
                float fy = -56f + 4f * (float)Math.Sin(an);
                float h = 16f + 5f * (float)Math.Sin(t * 9f + i * 1.6f);
                PxTechFamKit.SolidFlame(p, fx, fy, h, 7f, 4f * (float)Math.Cos(an), 1.4f, t + i * 0.12f,
                    _seed + 20 + i, C3, C5, C7, 1f);
            }
            // 底部贴地碎焰
            for (int i = 0; i < 6; i++)
            {
                float an = i * PxMath.PI / 3f;
                float fx = tx + 12f * (float)Math.Cos(an);
                float h = 7f + 3f * (float)Math.Sin(t * 10f + i);
                PxTechFamKit.SolidFlame(p, fx, 0.5f, h, 5.5f, 2f * (float)Math.Sin(an), 1f, t + i * 0.1f,
                    _seed + 40 + i, C2, C4, C6, 1f);
            }
            // 龙卷自身火星
            PxStick.Sparks(p, tx, -10f, t, TTorn0, 0.80f, 8, -2.2f, 0.6f, 20f, 60f, 40f,
                _seed + 70, Spark, 0.8f, 1.6f, 0f);
        }

        /// <summary>龙卷螺旋路径：绕轴三带，自贴地向顶卷绕。</summary>
        private void TornPath(int i, float u, out float x, out float y, float tx)
        {
            float phase = i * PxMath.PI * 2f / 3f;
            float ang = phase + _t * 6.0f;
            float r = 8f + 8f * u;
            x = tx + r * (float)Math.Cos(ang);
            y = -54f * u + r * 0.45f * (float)Math.Sin(ang);
        }

        /// <summary>尾段：焦痕间上浮的余烬，拖到最后一帧。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            if (Settle < 0.25f) return;
            for (int i = 0; i < 9; i++)
            {
                float cyc = PxMath.Fract(t * 0.85f + i * 0.13f);
                float ex = -60f + 120f * PxStick.H(_seed, i, 21);
                float ey = -4f - 30f * cyc;
                PxEmberBrush.Ember(p, ex, ey, (1f - cyc) * Settle, 1.4f, Spark, 0.2f);
            }
        }
    }
}
