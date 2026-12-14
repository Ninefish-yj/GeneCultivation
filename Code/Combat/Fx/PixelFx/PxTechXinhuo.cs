using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心火燃血·Heartfire（px-tech-xinhuo）：胸口一颗自绘像素心——上双瓣、下收尖，
    /// lub 重拍鼓胀放大到 1.15× 并提亮到亮红，dub 轻拍收紧回落暗红；两拍之后再燃一次，
    /// 心尖转白热、外扩一圈暖光。无笼框、无立柱。
    /// 造型全部自绘：心形轮廓由本条心形隐式曲线逐像素判定，色阶按"离边缘的深度"分档
    /// （1px 暗描边 → 亮红 → 白热），不借用任何上游特效几何。
    /// 112×100、原点 (56,88)、2.4s、30fps、贴地。
    /// </summary>
    public sealed class PxTechXinhuo : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-xinhuo", "心火燃血·Heartfire",
            112, 100, 56, 88, 2.4f, 30, "ground");

        private const float CY = -44f;
        private const float RX = 15.5f;
        private const float RY = 14.5f;
        private const float Duration = 2.4f;

        // [拍点, 强度, 是否重拍]：lub 0.10/1.30，dub 0.30/1.50
        private static readonly float[][] Beats =
        {
            new[] { 0.10f, 1f, 1f }, new[] { 0.30f, 0.5f, 0f },
            new[] { 1.30f, 1f, 1f }, new[] { 1.50f, 0.5f, 0f }
        };

        private static readonly int[] Order =
        {
            6, 5, 4, 3, 2, 1, 0
        };

        private readonly uint[] _hot;
        private readonly uint[] _spark;
        private readonly List<float[]> _motes = new List<float[]>();
        private float _t;

        public PxTechXinhuo() : this(null, 35) { }

        public PxTechXinhuo(uint[] palette = null, int seed = 7)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1E0503"), PxColor.Hex("#4E0C07"), PxColor.Hex("#8E1A10"),
                PxColor.Hex("#C42A14"), PxColor.Hex("#E85526"), PxColor.Hex("#FF8A4A"),
                PxColor.Hex("#FFD8B4"), PxColor.White
            };
            // hot-first：0 白热 → 末位暗红
            _hot = PxColor.HotFirst(PxColor.Fit(pal, 8));
            _spark = new[]
            {
                PxColor.Hex("#FFF3A6"), PxColor.Hex("#FFE26B"),
                PxColor.Hex("#FF8A2A"), PxColor.Hex("#F2561D")
            };

            var r = new PxMath.Rng(seed * 41 + 13);
            for (int i = 0; i < 10; i++)
                _motes.Add(new[] { r.Range(-16f, 16f), r.Range(0.35f, 1.15f), r.Range(-5f, 5f), r.Range(22f, 40f) });
        }

        public void Update(float dt)
        {
            _t += dt;
        }

        /// <summary>当前帧的心核缩放与提亮：重拍鼓胀、轻拍回落。</summary>
        private void Beat(out float scale, out float heat, out float heavy)
        {
            float up = 0f, upLight = 0f, h = 0f;
            foreach (var b in Beats)
            {
                float age = _t - b[0];
                if (age < 0f) continue;
                // 快涨（0.055s）慢落（0.22s）
                float env = age < 0.055f ? PxMath.Smooth(0f, 0.055f, age) : 1f - PxMath.Smooth(0.055f, 0.26f, age);
                env = Math.Max(0f, env) * b[1];
                if (b[2] > 0.5f) { up += env; h = Math.Max(h, env); }
                else upLight += env;
            }
            scale = 1f + 0.18f * PxMath.Clamp(up) + 0.07f * PxMath.Clamp(upLight);
            heat = PxMath.Clamp(0.10f + 0.80f * h + 0.35f * upLight);
            heavy = PxMath.Clamp(h);
        }

        public void DrawBack(PxPainter p)
        {
            float scale, heat, heavy;
            Beat(out scale, out heat, out heavy);
            float r = RX * scale;
            p.Glow(0f, CY, r * 1.9f, _hot[4], 0.05f + 0.06f * heat);
            p.Glow(0f, CY, r * 1.05f, _hot[3], 0.05f + 0.06f * heavy);
        }

        public void Draw(PxPainter p)
        {
            float scale, heat, heavy;
            Beat(out scale, out heat, out heavy);

            DrawHeart(p, CY, scale, heat);

            // 两拍之后：心尖转白热，外扩一圈暖光
            if (_t >= 1.58f)
            {
                float a = _t - 1.58f;
                float tipK = PxMath.Clamp(1f - a / 0.65f);
                if (tipK > 0f)
                {
                    p.Glow(0f, CY + RY * scale * 0.55f, 7f + 3f * tipK, PxColor.White, 0.5f * tipK);
                    p.Dot(0f, CY + RY * scale * 0.62f, PxColor.White, 0.9f * tipK);
                }
                float rr = 17f + 20f * PxMath.OutCubic(PxMath.Clamp(a / 0.5f));
                float rk = PxMath.Clamp(1f - a / 0.75f);
                if (rk > 0f)
                {
                    int steps = 46;
                    for (int i = 0; i < steps; i++)
                    {
                        float ang = i / (float)steps * PxMath.TAU;
                        float x = (float)Math.Cos(ang) * rr;
                        float y = CY + (float)Math.Sin(ang) * rr * 0.92f;
                        p.Dot(x, y, _hot[3], 0.55f * rk * (0.6f + 0.4f * PxMath.Noise(i * 0.7f, 55)));
                    }
                    p.Glow(0f, CY, rr * 0.9f, _hot[4], 0.10f * rk);
                }
            }

            // 几点余烬上浮
            for (int i = 0; i < _motes.Count; i++)
            {
                var m = _motes[i];
                float drop = m[1];
                float age = PxMath.Wrap(_t - drop, Duration);
                float life = 0.9f;
                if (age > life) continue;
                float k = 1f - age / life;
                float x = m[0] + m[2] * age;
                float y = CY + 6f - m[3] * age;
                PxEmberBrush.Ember(p, x, y, k, 1f, _spark, m[2] * 0.4f);
            }
        }

        /// <summary>像素心：按心形隐式曲线判定内部，再按"离边缘深度"堆色阶。</summary>
        private void DrawHeart(PxPainter p, float cy, float scale, float heat)
        {
            float rx = RX * scale, ry = RY * scale;
            int x0 = (int)Math.Floor(-rx * 1.25f), x1 = (int)Math.Ceiling(rx * 1.25f);
            int y0 = (int)Math.Floor(cy - ry * 1.15f), y1 = (int)Math.Ceiling(cy + ry * 1.15f);
            int w = x1 - x0 + 1, h = y1 - y0 + 1;
            var inside = new bool[w, h];
            for (int iy = 0; iy < h; iy++)
            {
                for (int ix = 0; ix < w; ix++)
                {
                    // 2x2 子采样取多数：把隐式曲线的硬阈值磨圆，避免直方隆顶
                    int hit = 0;
                    for (int sy = 0; sy < 2; sy++)
                    {
                        for (int sx = 0; sx < 2; sx++)
                        {
                            float X = (x0 + ix + 0.25f + 0.5f * sx) / rx;
                            float Y = -(y0 + iy + 0.25f + 0.5f * sy - cy) / ry;
                            float a = X * X + Y * Y - 1f;
                            if (a * a * a - X * X * Y * Y * Y < 0f) hit++;
                        }
                    }
                    inside[ix, iy] = hit >= 2;
                }
            }

            // 由外向内的深度：贴外缘 1，往内逐层加深（BFS 距离变换，最多 6 层）
            var depth = new int[w, h];
            var queue = new Queue<int>();
            for (int iy = 0; iy < h; iy++)
                for (int ix = 0; ix < w; ix++)
                    depth[ix, iy] = inside[ix, iy] ? 0 : -1;
            for (int iy = 0; iy < h; iy++)
            {
                for (int ix = 0; ix < w; ix++)
                {
                    if (!inside[ix, iy]) continue;
                    bool edge = ix == 0 || iy == 0 || ix == w - 1 || iy == h - 1
                                || !inside[ix - 1, iy] || !inside[ix + 1, iy]
                                || !inside[ix, iy - 1] || !inside[ix, iy + 1];
                    if (edge) { depth[ix, iy] = 1; queue.Enqueue(iy * w + ix); }
                }
            }
            while (queue.Count > 0)
            {
                int cur = queue.Dequeue();
                int cy2 = cur / w, cx2 = cur % w;
                int nd = Math.Min(6, depth[cx2, cy2] + 1);
                for (int k = 0; k < 4; k++)
                {
                    int nx = cx2 + (k == 0 ? -1 : k == 1 ? 1 : 0);
                    int ny = cy2 + (k == 2 ? -1 : k == 3 ? 1 : 0);
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h || !inside[nx, ny]) continue;
                    if (depth[nx, ny] == 0) { depth[nx, ny] = nd; queue.Enqueue(ny * w + nx); }
                }
            }

            int maxD = 1;
            for (int iy = 0; iy < h; iy++)
                for (int ix = 0; ix < w; ix++)
                    if (depth[ix, iy] > maxD) maxD = depth[ix, iy];
            int heatLift = Math.Min(3, (int)Math.Round(heat * 3f));

            for (int iy = 0; iy < h; iy++)
            {
                for (int ix = 0; ix < w; ix++)
                {
                    if (!inside[ix, iy]) continue;
                    float nd = depth[ix, iy] / (float)maxD;
                    int px = x0 + ix, py = y0 + iy;
                    // 按"离边界的相对深度"分档：1px 暗描边 → 深红 → 亮红 → 橙 → 白热核
                    int idx;
                    if (nd < 0.15f) idx = 6;        // 1px 暗红描边
                    else if (nd < 0.55f) idx = 5;   // 深红
                    else if (nd < 0.82f) idx = 4;   // 亮红
                    else idx = 4 - heatLift;        // 深核：心跳时提到橙→白热
                    // 心尖收窄处留一点暗，避免糊成一团亮块
                    float v = (py - cy) / ry;
                    if (v > 0.66f && nd > 0.5f) idx += 1;
                    p.Px(px, py, _hot[PxMath.ClampInt(idx, 0, _hot.Length - 1)]);
                }
            }
        }
    }
}