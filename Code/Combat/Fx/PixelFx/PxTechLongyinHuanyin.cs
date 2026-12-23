using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 龙吟·环吟（px-tech-longyin_huanyin）：龙吟贴着周身荡开一圈环形声浪，远近之人都按住胸口，
    /// 像被无形之手按住了血气。自绘重做（暗红橙 8 阶，228×150 / 2.6s / 30fps / 贴地）。
    /// 分镜：声源处一记短促实心闷吼核（0–0.18s，三层实心圆）→ 四道竖立厚断环声浪依次荡开：
    /// 环带由四段带缺口的实心厚弧拼成 + 环沿一圈外倾短火舌（锯齿/断口/粗细不均，不是规整矢量椭圆），
    /// 逐圈外扩并先后衰减 → 两道向内收的胸悸弧一明一压（「按住胸口」）→ 余波散成余烬收尾。
    /// 全程实心笔触（a=1 整阶跳变），不用细线椭圆环、不用棋盘网点、不用白色星爆。
    /// </summary>
    public sealed class PxTechLongyinHuanyin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-longyin_huanyin", "龙吟·环吟", 228, 150, 114, 124, 2.6f, 30, "ground");

        private static readonly uint C0 = PxColor.Hex("#100402");
        private static readonly uint C1 = PxColor.Hex("#351106");
        private static readonly uint C2 = PxColor.Hex("#531806");
        private static readonly uint C3 = PxColor.Hex("#922B09");
        private static readonly uint C4 = PxColor.Hex("#D03E0B");
        private static readonly uint C5 = PxColor.Hex("#FF4A0A");
        private static readonly uint C6 = PxColor.Hex("#FFAA7D");
        private static readonly uint C7 = PxColor.Hex("#FFD7BF");
        private static readonly uint[] Spark =
        {
            PxColor.Hex("#FFD7BF"), PxColor.Hex("#FF9535"), PxColor.Hex("#FF4A0A"), PxColor.Hex("#DA3E0C")
        };

        private const float SrcX = 0f, SrcY = -30f;
        private const int Rings = 4;
        private readonly int _seed = 8823;
        private float _t;

        public void Update(float dt) { _t += dt; }

        /// <summary>收束包络：2.05s 起转暗缩矮，末段留一点余波不淡空。</summary>
        private float Settle { get { return 1f - 0.86f * PxMath.Smooth(2.05f, 2.52f, _t); } }

        public void DrawBack(PxPainter p)
        {
            if (_t < 0.03f) return;
            p.Ellipse(0f, 2f, 36f, 4.5f, C1, 1f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < 0.02f) return;
            float settle = Settle;

            DrawCore(p, t);
            DrawRings(p, t, settle);
            DrawThrob(p, t, settle);
            DrawEmbers(p, t);
        }

        /// <summary>起手闷吼核：三层实心圆短促收缩，不炸开。</summary>
        private void DrawCore(PxPainter p, float t)
        {
            if (t > 0.22f) return;
            float q = PxMath.Seg(t, 0f, 0.18f);
            float r = 15f * (1f - q) + 5f * q;
            p.Circle(SrcX, SrcY, r, C3, 1f);
            p.Circle(SrcX, SrcY, r * 0.62f, C5, 1f);
            p.Circle(SrcX, SrcY, r * 0.32f, C7, 1f);
            p.Glow(SrcX, SrcY, r * 2.2f, C5, 0.30f * (1f - q));
        }

        /// <summary>四道厚断环声浪：四段带缺口的实心厚弧 + 环沿外倾短火舌，逐圈外扩衰减。</summary>
        private void DrawRings(PxPainter p, float t, float settle)
        {
            for (int j = 0; j < Rings; j++)
            {
                float t0 = 0.10f + j * 0.12f;
                float age = t - t0;
                if (age <= 0f) continue;
                float q = PxMath.OutCubic(PxMath.Seg(age, 0f, 0.34f));
                if (q <= 0.02f) continue;
                float k = (0.55f + 0.45f * settle) * (1f - 0.25f * j / Rings);
                float rx = (16f + 64f * q) * k;
                float ry = rx * 0.62f;
                uint mid = settle > 0.5f ? C4 : C3;
                uint hot = settle > 0.5f ? C6 : C5;
                // 环带：4~5 段带断口的实心厚弧，弧段起止/长度按圈错位，弧身带低频起伏（不是规整椭圆）
                int segs = 4 + (j & 1);
                float pitch = PxMath.TAU / segs;
                for (int s = 0; s < segs; s++)
                {
                    float h0 = PxStick.H(_seed + j * 17 + 3, s, 11);
                    float h1 = PxStick.H(_seed + j * 19 + 5, s, 13);
                    float a0 = s * pitch + 0.10f + j * 0.07f + 0.16f * (h0 - 0.5f);
                    float a1 = a0 + pitch * (0.58f + 0.20f * h1);
                    WavyBandArc(p, SrcX, SrcY, rx, ry, 0.74f, C2, mid, hot, a0, a1, _seed + j * 13 + s * 7);
                }
                // 环沿 14 根外倾短火舌；按哈希跳过三成，留出断口
                for (int i = 0; i < 14; i++)
                {
                    float ang = PxMath.TAU * i / 14f + j * 0.30f;
                    if (PxStick.H(_seed + j * 31, i, 3) < 0.28f) continue;
                    float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                    float fx = rx * cs, fy = SrcY + ry * sn;
                    float h = (6f + 5f * PxStick.H(_seed, i, 7)) * (1f - 0.35f * q) * settle;
                    if (h < 2.5f) continue;
                    float lean = cs * 3.0f;
                    PxTechFamKit.SolidFlame(p, fx, fy, h, 4.6f, lean, 1.0f, t + i * 0.09f,
                        _seed + 30 + i * 5 + j * 20, C3, C5, C6, 1f);
                }
            }
        }

        /// <summary>胸悸弧：左右两道弧自外向内收、随心跳明灭，像按住胸口。</summary>
        private void DrawThrob(PxPainter p, float t, float settle)
        {
            if (t < 0.45f || settle <= 0.05f) return;
            float q = PxMath.Smooth(0.45f, 0.72f, t);
            float beat = 0.5f + 0.5f * (float)Math.Sin((t - 0.45f) * 10f);
            uint col = beat > 0.5f ? C6 : C5;
            for (int s = -1; s <= 1; s += 2)
            {
                float r = (19f - 7f * q) * (1f - 0.12f * beat);
                float cx = s * 6f;
                // 开口朝外（弧包在胸口两侧，向内压）
                float a0 = s < 0 ? 0.5f * (float)Math.PI : -0.5f * (float)Math.PI;
                float a1 = s < 0 ? 1.5f * (float)Math.PI : 0.5f * (float)Math.PI;
                ThickArc(p, cx, SrcY, r, a0, a1, 2, col);
                ThickArc(p, cx, SrcY, r, a0, a1, 3, C3);
            }
            if (beat > 0.55f) p.Dot(0f, SrcY, C7, 1f);
        }

        /// <summary>环过处震起的余烬 + 笼内缓慢上浮的烬屑。</summary>
        private void DrawEmbers(PxPainter p, float t)
        {
            PxStick.Sparks(p, SrcX, SrcY, t, 0.12f, 0.80f, 14, 0f, PxMath.TAU, 28f, 76f, -16f,
                _seed + 9, Spark, 1f, 1f, 0f);
            if (t < 0.4f) return;
            for (int i = 0; i < 7; i++)
            {
                float life = 0.9f + 0.5f * PxStick.H(_seed, i, 21);
                float cyc = PxMath.Fract(t * 0.9f / life + PxStick.H(_seed, i, 22));
                float bx = -34f + 68f * PxStick.H(_seed, i, 23);
                float x = bx + 6f * cyc + 3f * (float)Math.Sin(cyc * 8f + i);
                float y = -6f - 52f * cyc;
                PxEmberBrush.Ember(p, x, y, (1f - cyc) * Settle, 1.5f, Spark, 0.4f);
            }
        }

        /// <summary>起伏厚弧带：沿椭圆逐像素回调落色，但半径被低频正弦扰动（仿手绘起伏），径向三阶实心，a=1。</summary>
        private static void WavyBandArc(PxPainter p, float cx, float cy, float rx, float ry, float inner,
            uint cOut, uint cMid, uint cHot, float a0, float a1, int seed)
        {
            if (rx < 1.5f || ry < 0.8f || a1 <= a0) return;
            float ph1 = PxStick.H(seed, 3, 5) * PxMath.TAU;
            float ph2 = PxStick.H(seed, 4, 5) * PxMath.TAU;
            float span = a1 - a0;
            const float Over = 1.12f;   // 外扩一圈包住扰动后的最大半径
            p.Ellipse(cx, cy, rx * Over, ry * Over, (d, ang) =>
            {
                float rel = ang - a0;
                while (rel < 0f) rel += PxMath.TAU;
                while (rel >= PxMath.TAU) rel -= PxMath.TAU;
                if (rel > span) return 0u;
                float wob = 1f + 0.070f * (float)Math.Sin(3f * ang + ph1) + 0.042f * (float)Math.Sin(5f * ang + ph2);
                float dd = d * Over;                       // 实际半径（相对 rx/ry）
                if (dd > wob) return 0u;
                float inR = inner * wob;
                if (dd < inR) return 0u;
                // 断口两端弧带收窄（径向内沿外移），中段给满
                float rel01 = rel / span;
                float edge = Math.Min(1f, 0.35f + 1.6f * Math.Min(rel01, 1f - rel01));
                float inS = inR + (1f - edge) * (wob - inR) * 0.45f;
                if (dd < inS) return 0u;
                float q = (dd - inS) / Math.Max(1e-3f, wob - inS);
                if (q < 0.30f) return cHot;
                if (q < 0.68f) return cMid;
                return cOut;
            }, 1f);
        }

        /// <summary>粗厚断弧：逐点落色、径向多层，全部 a=1，无抖动网点。</summary>
        private static void ThickArc(PxPainter p, float cx, float cy, float r, float a0, float a1, int thick, uint col)
        {
            if (r < 1.5f) return;
            int steps = Math.Max(8, (int)(Math.Abs(a1 - a0) * r * 0.9f) + 8);
            for (int i = 0; i <= steps; i++)
            {
                float ang = a0 + (a1 - a0) * i / steps;
                float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
                for (int k = 0; k < thick; k++)
                {
                    float rr = r - k;
                    p.Dot(cx + cs * rr, cy + sn * rr, col, 1f);
                }
            }
        }
    }
}
