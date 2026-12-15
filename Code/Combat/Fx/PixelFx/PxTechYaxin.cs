using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 压薪·Press the Fire（px-tech-yaxin）：Melee·斩掌，薪火律·三阶。
    /// 现象：一掌按上去，掌下压出一圈白热，火被压进对方身体里，从缝里冒出来。
    /// 盲读造型：一大簇火先直立，被一道自上而下的压力线压下去——火头肉眼可见从高变矮、
    /// 横向铺开，边缘挤出向外的短须，末帧维持一摊压扁的亮堆（不熄灭）。
    /// 四拍：起手 0–0.15s 高簇直立 / 下压 0.15–0.45s 压力线压落、火头压扁横铺
    ///      / 主体 0.45–0.70s 两侧挤须与余烬 / 余韵 0.70–0.90s 压扁亮堆维持。
    /// 剪影特征：横向被压扁（高簇 → 矮宽亮堆）。
    /// 造型全自绘：只调 PxFlameBrush / PxEmberBrush / PxCharBrush 与 PxPainter 通用手法。
    /// 136×104、原点 (34,92)、0.9s、30fps、贴地。
    /// </summary>
    public sealed class PxTechYaxin : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yaxin", "压薪·Press the Fire", 136, 104, 34, 92, 0.9f, 30, "ground");

        private const float TallEnd = 0.15f;   // 高簇直立
        private const float PressEnd = 0.45f;  // 压到最扁
        private const float Gone = 0.90f;
        private const float Cx = 44f;          // 火簇中心（局部）

        private struct Tongue
        {
            public float Off, W, TallH, Lean, Seed;
        }

        private struct Whisk
        {
            public float Side, Y, Len, Seed;
        }

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly uint _soot, _char, _ember, _smoke, _press;
        private readonly Tongue[] _tongues;
        private readonly Whisk[] _whisks;
        private float _t;

        public PxTechYaxin(uint[] palette = null, int seed = 7)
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
            _press = PxColor.Hex("#2A120A");

            var r = new PxMath.Rng(seed * 17 + 9);

            // 直立高簇：六舌，居中高、两侧渐矮
            _tongues = new Tongue[6];
            for (int i = 0; i < _tongues.Length; i++)
            {
                float u = (i + 0.5f) / _tongues.Length;
                _tongues[i] = new Tongue
                {
                    Off = (u - 0.5f) * 18f + r.Range(-1.2f, 1.2f),
                    W = 1.7f + 0.6f * r.Next(),
                    TallH = 21f + 11f * (1f - Math.Abs(u - 0.5f) * 1.8f) + 3f * r.Next(),
                    Lean = r.Range(-0.25f, 0.25f),
                    Seed = r.Int(0, 9000)
                };
            }

            // 两侧挤出的短须：左右各三，压下去时横向甩出
            _whisks = new Whisk[6];
            for (int i = 0; i < _whisks.Length; i++)
            {
                _whisks[i] = new Whisk
                {
                    Side = i % 2 == 0 ? 1f : -1f,
                    Y = -1.2f - (i / 2) * 1.4f,
                    Len = r.Range(2.6f, 5.0f),
                    Seed = r.Int(0, 9000)
                };
            }

        }


        public void Update(float dt) { _t += dt; }

        /// <summary>背层：贴地炭痕，随压扁铺宽。</summary>
        public void DrawBack(PxPainter p)
        {
            float pressK = PxMath.Smooth(TallEnd, PressEnd, _t);
            float wf = 1f + 0.95f * pressK;
            PxCharBrush.Patch(p, Cx, 0.5f, 10f * wf, 1.9f, 313, _soot, _char, _ember,
                0.14f + 0.14f * (1f - pressK * 0.5f));
        }

        public void Draw(PxPainter p)
        {
            float pressK = PxMath.Smooth(TallEnd, PressEnd, _t);
            float hf = 1f - 0.80f * pressK;                 // 高度压到 0.20
            float wf = 1f + 0.95f * pressK;                 // 宽度铺到 1.95
            float hold = 1f - 0.25f * PxMath.Smooth(PressEnd, Gone, _t);

            // —— 火簇：直立 → 被压扁横铺 ——
            for (int i = 0; i < _tongues.Length; i++)
            {
                Tongue f = _tongues[i];
                float h = f.TallH * hf;
                if (h < 1.5f) continue;
                // 下压时火头向外倒，读成"被压得横向铺开"
                float outward = f.Off >= 0f ? 1f : -1f;
                float lean = f.Lean + pressK * 0.85f * outward;
                float w = f.W * wf;
                float flick = 0.86f + 0.26f * PxMath.Noise(_t * 6.4f + f.Seed, (int)f.Seed);
                PxFlameBrush.Tongue(p, Cx + f.Off * wf, 0.5f, h * flick, w, lean,
                    (int)f.Seed, _t, _hot, 1f);
            }

            // —— 下压压力线：一道自上而下压到火顶的横压痕 ——
            float barY = -30f + 30f * pressK;
            float halfW = 10f * wf + 2f;
            p.Rect(Cx - halfW, barY, halfW * 2f, 1.6f, _press, 0.92f);
            p.Line(Cx - halfW, barY + 1.6f, Cx + halfW, barY + 1.6f, _hot[3], 0.70f * pressK);
            if (pressK > 0.2f)
            {
                p.Glow(Cx, barY + 1.6f, 5f, _hot[2], 0.30f * pressK);
                p.Dot(Cx, barY + 1.6f, _hot[0], 0.90f * pressK);
            }

            // —— 两侧挤出的短须：压扁时向外横甩 ——
            if (pressK > 0.30f)
            {
                float wk = pressK;
                for (int i = 0; i < 4; i++)
                {
                    Whisk w = _whisks[i];
                    float x0 = Cx + w.Side * 9f * wf;
                    float len = w.Len * wk;
                    p.Line(x0, w.Y, x0 + w.Side * len, w.Y, _hot[3], 0.55f * wk);
                    p.Dot(x0 + w.Side * len, w.Y, _hot[2], 0.45f * wk);
                }
            }

            // —— 压扁亮堆：末帧维持，不熄灭（薄填，留出与高簇的起伏） ——
            float pileK = PxMath.Smooth(PressEnd - 0.05f, PressEnd + 0.08f, _t);
            if (pileK > 0f)
            {
                p.Ellipse(Cx, -1f, 11f * wf, 2.2f, _hot[4], 0.32f * pileK * hold);
                p.Ellipse(Cx, -1.2f, 5.5f * wf, 1.3f, _hot[3], 0.26f * pileK * hold);
                p.Glow(Cx, -2f, 5f, _hot[3], 0.18f * pileK * hold);
            }

            // 压出的余烬 + 一缕暖灰烟
            if (_t > TallEnd)
            {
                for (int i = 0; i < 4; i++)
                {
                    float ex = Cx + (i - 1.5f) * 4f;
                    float age = _t - TallEnd - 0.12f - 0.08f * i;
                    if (age < 0f || age > 0.45f) continue;
                    float k = 1f - age / 0.45f;
                    float lx, ly;
                    PxEmberBrush.Fly(ex, -2f, (i - 1.5f) * 6f, -14f, age, 2f, 10f, out lx, out ly);
                    PxEmberBrush.Ember(p, lx, ly, k, 1f, _spark, 2f);
                }
            }
            if (_t > PressEnd)
            {
                float sk = 1f - PxMath.Smooth(PressEnd, Gone, _t);
                float st = PxMath.Smooth(PressEnd + 0.1f, Gone, _t);
                p.Dot(Cx + 6f, -8f - 4f * st, _smoke, 0.18f * sk);
                p.Dot(Cx + 8f, -11f - 4f * st, _smoke, 0.12f * sk);
            }
        }
    }
}
