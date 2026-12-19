using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙（2026-12 东方火龙样板特效，v4 火焰缎带炎龙）：不画鳞片与腿，整条龙是一条连续流畅的火焰缎带——
    /// 龙首在右上朝右下俯冲（楔形长吻、微张上下颌＋尖牙、狭长金目、角鬃向后上方炸开的火焰鹿角、颊鬃、两条火焰长须、鼻息）；
    /// 躯干由样条中线＋随弧长平滑变化法向半宽的扫掠构成（颈粗→身中段舒展→尾细），外弧一侧长出大小交替、向后倒的焰舌，
    /// 尾部收成三缕分叉火焰飘带；主体色内芯亮黄 #ffe76a → 橙 #ff9e2e → 橙红 #f2541d → 边缘暗红 #a01a14，
    /// 整体外圈 2px 深红黑 #2a0808 硬描边＋内侧压暗，四周飘散红色火星焰屑，并带龙口喷息。
    /// 配色以橙红/赤红为主（#f2541d/#d42a1a 占大面积），亮黄 #ffe76a 只留中线窄脊光带与焰舌前缘。
    /// 画布 320×260（竖向 C 弯），原点 (0,0) 局部=画布；3.2s 循环、30fps；纯 PxPainter 逐像素，无 UnityEngine 依赖。
    /// </summary>
    public sealed class PxFireDragon : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 260;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-dragon", "火龙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float Tau = (float)(Math.PI * 2.0);
        private const int RibN = 180;
        private const float BaseAng = 0.6435f;   // 龙首朝向：右下 37°
        private const float HeadOx = 204f;
        private const float HeadOy = 74f;

        // 色板（收敛火焰色阶 + 深红黑描边）
        private static readonly uint OUT = PxColor.Hex("#2a0808");
        private static readonly uint SHADE = PxColor.Hex("#7a1410");
        private static readonly uint DKR = PxColor.Hex("#a01a14");
        private static readonly uint DEEP = PxColor.Hex("#c22a1a");
        private static readonly uint RED = PxColor.Hex("#f2541d");
        private static readonly uint ORA = PxColor.Hex("#ff9e2e");
        private static readonly uint YEL = PxColor.Hex("#ffe76a");
        private static readonly uint HOT = PxColor.Hex("#fff6b8");
        private static readonly uint WHT = PxColor.Hex("#ffffff");
        private static readonly uint IVORY = PxColor.Hex("#fff0c4");

        // 躯干中线（局部=画布坐标；从颈根→尾尖）：颈向右上扬起→左上折→左侧下行→中段回勾→左下摆尾
        private static readonly float[][] Ctrl =
        {
            new[] { 206f, 76f }, new[] { 186f, 60f }, new[] { 158f, 52f }, new[] { 124f, 54f }, new[] { 100f, 72f },
            new[] { 90f, 98f }, new[] { 102f, 124f }, new[] { 132f, 136f }, new[] { 164f, 142f }, new[] { 184f, 162f },
            new[] { 180f, 188f }, new[] { 158f, 204f }, new[] { 128f, 212f }, new[] { 98f, 218f }, new[] { 72f, 228f }
        };

        // 半宽随弧长占比 ss 的平滑变化：颈粗 9.5 → 上胸 14.5 → 中段 12.5 → 尾 1.2
        private static readonly float[][] WidthKeys =
        {
            new[] { 0f, 9.5f }, new[] { 0.10f, 12.4f }, new[] { 0.22f, 14.6f }, new[] { 0.36f, 14.2f }, new[] { 0.50f, 12.6f },
            new[] { 0.62f, 10.6f }, new[] { 0.74f, 8.2f }, new[] { 0.84f, 5.6f }, new[] { 0.92f, 3.3f }, new[] { 1f, 1.2f }
        };

        // 外弧焰舌：{弧长占比, 长度倍率, 基半宽系数, 相位}
        private static readonly float[][] Tongues =
        {
            new[] { 0.055f, 11f, 0.34f, 0.3f }, new[] { 0.100f, 26f, 0.62f, 1.1f }, new[] { 0.155f, 12f, 0.36f, 2.0f },
            new[] { 0.205f, 29f, 0.68f, 2.9f }, new[] { 0.260f, 13f, 0.38f, 3.8f }, new[] { 0.310f, 27f, 0.64f, 4.7f },
            new[] { 0.365f, 12f, 0.36f, 5.6f }, new[] { 0.420f, 26f, 0.62f, 6.4f }, new[] { 0.475f, 12f, 0.34f, 7.3f },
            new[] { 0.530f, 24f, 0.58f, 8.2f }, new[] { 0.585f, 11f, 0.32f, 9.0f }, new[] { 0.640f, 22f, 0.54f, 9.9f },
            new[] { 0.695f, 10f, 0.30f, 10.8f }, new[] { 0.750f, 19f, 0.48f, 11.7f }, new[] { 0.805f, 9f, 0.28f, 12.6f },
            new[] { 0.860f, 15f, 0.40f, 13.5f }, new[] { 0.905f, 8f, 0.24f, 14.2f }
        };

        // 尾端三缕分叉火焰飘带：{偏转角, 长度, 基半宽, 弯曲, 相位}
        private static readonly float[][] Streamers =
        {
            new[] { -0.30f, 46f, 4.6f, -0.55f, 0.4f }, new[] { 0.04f, 54f, 5.4f, 0.10f, 2.3f }, new[] { 0.42f, 44f, 4.2f, 0.62f, 4.1f }
        };

        // 龙首火焰鹿角＋鬃毛（头部局部坐标 u=前、v=侧；每行：{基半宽, u0,v0, u1,v1, ...}）
        private static readonly float[][] Antlers =
        {
            new[] { 6.4f, -2f, -8f, -16f, -17f, -30f, -22f, -45f, -21f },
            new[] { 4.2f, -11f, -14f, -16f, -28f, -18f, -40f },
            new[] { 3.8f, -30f, -22f, -40f, -26f, -48f, -26f },
            new[] { 4.4f, 2f, -6f, 7f, -19f, 8f, -34f },
            new[] { 6.0f, -2f, 8f, -14f, 18f, -27f, 24f, -38f, 26f },
            new[] { 3.8f, -9f, 15f, -9f, 30f, -6f, 42f },
            new[] { 3.6f, -27f, 24f, -36f, 31f, -44f, 38f },
            new[] { 4.0f, 2f, 7f, 6f, 20f, 3f, 34f },
            new[] { 4.6f, 0f, -2f, -15f, -5f, -28f, -3f },
            new[] { 4.2f, 0f, 2f, -13f, 8f, -25f, 13f },
            new[] { 4.6f, 4f, 14f, -7f, 21f, -19f, 25f, -30f, 24f },
            new[] { 4.2f, 4f, -14f, -7f, -21f, -19f, -24f, -30f, -22f }
        };

        // 两条火焰长须（头部局部坐标）
        private static readonly float[][] Whiskers =
        {
            new[] { 3.4f, 52f, -3f, 66f, -9f, 80f, -18f, 83f, -30f, 72f, -42f, 56f, -48f },
            new[] { 3.2f, 44f, 16f, 58f, 25f, 74f, 33f, 92f, 36f, 106f, 30f }
        };

        private static readonly float[][] UPPER =
        {
            new[] { 8f, -14f }, new[] { 20f, -11.5f }, new[] { 36.8f, -8.9f }, new[] { 51.2f, -6.2f }, new[] { 63.2f, -3.8f }, new[] { 71.6f, -1.8f },
            new[] { 73.4f, 0.6f }, new[] { 70.4f, 3.0f }, new[] { 60.8f, 4.4f }, new[] { 48.8f, 5.4f }, new[] { 34.4f, 6.6f }, new[] { 22.4f, 8.8f },
            new[] { 10f, 12f }, new[] { 2f, 13f }, new[] { -6f, 11f }, new[] { -10f, 3f }, new[] { -10f, -5f }, new[] { -4f, -11f }
        };
        private static readonly float[][] LOWER =
        {
            new[] { 4f, 13f }, new[] { 18f, 13.5f }, new[] { 34f, 15.2f }, new[] { 48f, 18f }, new[] { 58f, 21.2f }, new[] { 62f, 25f },
            new[] { 56f, 28.6f }, new[] { 44f, 27.4f }, new[] { 28f, 24f }, new[] { 10f, 20f }, new[] { 2f, 17f }
        };
        private static readonly float[][] CAVITY =
        {
            new[] { 18f, 8.8f }, new[] { 34.4f, 6.6f }, new[] { 50f, 5.2f }, new[] { 66f, 3.0f }, new[] { 70f, 2.4f },
            new[] { 68f, 10.2f }, new[] { 56f, 17f }, new[] { 42f, 15.6f }, new[] { 26f, 12.5f }, new[] { 18f, 11f }
        };
        private static readonly float[][] TONGUE =
        {
            new[] { 19f, 9.8f }, new[] { 30f, 8.4f }, new[] { 40f, 8.4f }, new[] { 44f, 11f }, new[] { 36f, 13.6f }, new[] { 22f, 11.6f }
        };
        private static readonly float[][] BROW =
        {
            new[] { 6f, -10f }, new[] { 16f, -13.6f }, new[] { 28f, -13.4f }, new[] { 38f, -10.4f }, new[] { 44f, -6.2f }, new[] { 36f, -8.2f },
            new[] { 26f, -10.2f }, new[] { 14f, -10.2f }, new[] { 6f, -8.0f }
        };
        private static readonly float[][] BROW_SPIKE =
        {
            new[] { 38f, -10.6f }, new[] { 28f, -15.6f }, new[] { 11f, -23f }, new[] { 21f, -13.4f }, new[] { 31f, -8.6f }
        };
        private static readonly float[][][] UPPER_TEETH =
        {
            new[] { new[] { 26.6f, 6.8f }, new[] { 31.4f, 7.0f }, new[] { 29.4f, 11.6f } },
            new[] { new[] { 38f, 5.2f }, new[] { 44.6f, 5.9f }, new[] { 42.3f, 13.4f } },
            new[] { new[] { 48.8f, 4.6f }, new[] { 55.4f, 4.2f }, new[] { 53.6f, 12.6f } },
            new[] { new[] { 59.6f, 3.6f }, new[] { 65.6f, 2.9f }, new[] { 63.9f, 10.4f } }
        };
        private static readonly float[][][] LOWER_TEETH =
        {
            new[] { new[] { 30.2f, 14.4f }, new[] { 35.6f, 14.9f }, new[] { 32.9f, 9.0f } },
            new[] { new[] { 41.6f, 16.8f }, new[] { 48.8f, 18.0f }, new[] { 45.4f, 9.4f } },
            new[] { new[] { 51.8f, 19.2f }, new[] { 58.4f, 21.4f }, new[] { 55.0f, 12.4f } }
        };
        private static readonly float[][] RIDGE_V =
        {
            new[] { 8f, -2.6f }, new[] { 16f, -2.6f }, new[] { 22.4f, -1.6f }, new[] { 34.4f, -1.1f }, new[] { 48.8f, -1.0f }, new[] { 60.8f, -0.6f }, new[] { 70.4f, -0.2f }, new[] { 73.4f, 1.0f }
        };
        private static readonly float[][] LIP_V =
        {
            new[] { 22.4f, 8.8f }, new[] { 34.4f, 6.6f }, new[] { 48.8f, 5.4f }, new[] { 60.8f, 4.4f }, new[] { 70.4f, 3.0f }, new[] { 73.4f, 0.6f }
        };
        private static readonly float[][] TOP_V =
        {
            new[] { 16f, -12.5f }, new[] { 20f, -11.5f }, new[] { 34f, -9.5f }, new[] { 46f, -7f }, new[] { 56f, -4.5f }, new[] { 63f, -2.2f }, new[] { 64.5f, 0.6f }
        };

        private readonly uint[] _buf = new uint[FrameW * FrameH];
        private byte[] _mask = new byte[FrameW * FrameH];
        private byte[] _next = new byte[FrameW * FrameH];

        private readonly float[] _bx = new float[RibN];
        private readonly float[] _by = new float[RibN];
        private readonly float[] _sx = new float[RibN];
        private readonly float[] _sy = new float[RibN];
        private readonly float[] _tx = new float[RibN];
        private readonly float[] _ty = new float[RibN];
        private readonly float[] _nx = new float[RibN];
        private readonly float[] _ny = new float[RibN];
        private readonly float[] _wd = new float[RibN];
        private readonly float[] _cum = new float[RibN];
        private readonly sbyte[] _os = new sbyte[RibN];
        private float _total;

        private readonly uint[] _hot;
        private readonly float[] _emX = new float[34];
        private readonly float[] _emY = new float[34];
        private readonly float[] _emP = new float[34];
        private readonly float[] _emS = new float[34];
        private readonly float[] _emZ = new float[34];

        private float _t;
        private float _hfx, _hfy, _hrx, _hry, _hhx, _hhy;
        private float _life, _breathK;

        public PxFireDragon()
        {
            _hot = PxFireLib.HotFirst(new[]
            {
                PxColor.Hex("#4a1712"), PxColor.Hex("#8a1f17"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
            });
            BuildBase();
            uint s = 20261219u;
            for (int i = 0; i < _emX.Length; i++)
            {
                s = s * 1664525u + 1013904223u; _emX[i] = 22f + (s >> 8) % 276;
                s = s * 1664525u + 1013904223u; _emY[i] = 26f + (s >> 8) % 194;
                s = s * 1664525u + 1013904223u; _emP[i] = ((s >> 8) & 1023) / 1024f;
                s = s * 1664525u + 1013904223u; _emS[i] = 0.65f + ((s >> 8) & 255) / 255f * 0.9f;
                s = s * 1664525u + 1013904223u; _emZ[i] = ((s >> 8) & 1) == 0 ? 1f : 2f;
            }
        }

        public void Update(float dt) { _t = (_t + dt) % Duration; }

        public void DrawBack(PxPainter p) { }

        // ============================ 基础几何 / 工具 ============================

        private static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }

        private static float Smooth(float x)
        {
            x = Clamp01(x);
            return x * x * (3f - 2f * x);
        }

        private static float Win(float u, float a, float b, float c, float d)
        {
            if (u <= a || u >= d) return 0f;
            if (u < b) return Smooth((u - a) / (b - a));
            if (u <= c) return 1f;
            return Smooth((d - u) / (d - c));
        }

        private static float Catmull(float p0, float p1, float p2, float p3, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        private static bool InPoly(float[][] poly, float x, float y)
        {
            bool inside = false;
            int n = poly.Length;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                float xi = poly[i][0], yi = poly[i][1], xj = poly[j][0], yj = poly[j][1];
                if (((yi > y) != (yj > y)) && (x < (xj - xi) * (y - yi) / (yj - yi) + xi)) inside = !inside;
            }
            return inside;
        }

        private static float Keys(float[][] keys, float x)
        {
            if (x <= keys[0][0]) return keys[0][1];
            for (int i = 1; i < keys.Length; i++)
            {
                if (x <= keys[i][0])
                {
                    float a = keys[i - 1][0], b = keys[i][0];
                    float f = (x - a) / Math.Max(1e-5f, b - a);
                    return keys[i - 1][1] + (keys[i][1] - keys[i - 1][1]) * f;
                }
            }
            return keys[keys.Length - 1][1];
        }

        private static uint Mix(uint a, uint b, float k)
        {
            int r = (int)((a & 255u) * (1f - k) + (b & 255u) * k);
            int g = (int)(((a >> 8) & 255u) * (1f - k) + ((b >> 8) & 255u) * k);
            int bl = (int)(((a >> 16) & 255u) * (1f - k) + ((b >> 16) & 255u) * k);
            return 0xFF000000u | ((uint)(bl & 255) << 16) | ((uint)(g & 255) << 8) | (uint)(r & 255);
        }

        // ============================ 躯干缎带 ============================

        private void BuildBase()
        {
            int n = Ctrl.Length;
            for (int i = 0; i < RibN; i++)
            {
                float f = i / (float)(RibN - 1) * (n - 1);
                int seg = Math.Min(n - 2, (int)f);
                float lt = f - seg;
                int i0 = Math.Max(0, seg - 1), i3 = Math.Min(n - 1, seg + 2);
                _bx[i] = Catmull(Ctrl[i0][0], Ctrl[seg][0], Ctrl[seg + 1][0], Ctrl[i3][0], lt);
                _by[i] = Catmull(Ctrl[i0][1], Ctrl[seg][1], Ctrl[seg + 1][1], Ctrl[i3][1], lt);
            }
        }

        private void BuildRibbon(float ph, float uT)
        {
            // 1) 行波横向位移（幅度随 ss 增大、颈部锚定）
            for (int i = 0; i < RibN; i++)
            {
                int j = Math.Min(RibN - 1, i + 1), k = Math.Max(0, i - 1);
                float btx = _bx[j] - _bx[k], bty = _by[j] - _by[k];
                float bl = (float)Math.Sqrt(btx * btx + bty * bty) + 1e-5f;
                float bnx = -bty / bl, bny = btx / bl;
                float ss = i / (float)(RibN - 1);
                float amp = (1.8f + 3.4f * ss) * Math.Min(1f, ss / 0.12f) * (float)Math.Sin(Tau * (1.25f * ss - uT));
                _sx[i] = _bx[i] + bnx * amp;
                _sy[i] = _by[i] + bny * amp;
            }
            // 2) 弧长
            _cum[0] = 0f;
            for (int i = 1; i < RibN; i++)
                _cum[i] = _cum[i - 1] + (float)Math.Sqrt((_sx[i] - _sx[i - 1]) * (_sx[i] - _sx[i - 1]) + (_sy[i] - _sy[i - 1]) * (_sy[i] - _sy[i - 1]));
            _total = _cum[RibN - 1];
            // 3) 切线 / 法线 / 曲率外侧 / 半宽
            for (int i = 0; i < RibN; i++)
            {
                int j = Math.Min(RibN - 1, i + 1), k = Math.Max(0, i - 1);
                float tx = _sx[j] - _sx[k], ty = _sy[j] - _sy[k];
                float l = (float)Math.Sqrt(tx * tx + ty * ty) + 1e-5f;
                tx /= l; ty /= l;
                _tx[i] = tx; _ty[i] = ty;
                _nx[i] = -ty; _ny[i] = tx;
                int a = Math.Max(0, i - 2), b = Math.Min(RibN - 1, i + 2);
                float dtx = _tx[b] - _tx[a], dty = _ty[b] - _ty[a];
                float cross = tx * dty - ty * dtx;
                _os[i] = (sbyte)(cross >= 0f ? -1 : 1);
                float ss = _cum[i] / _total;
                _wd[i] = Keys(WidthKeys, ss) * (1f + 0.045f * (float)Math.Sin(ph * 2f - ss * 4f));
            }
        }

        private void SampleRib(float ss, out float x, out float y, out float tx, out float ty, out float nx, out float ny, out float os, out float w)
        {
            float f = Clamp01(ss) * (RibN - 1);
            int i = Math.Min(RibN - 2, (int)f);
            float lt = f - i;
            x = _sx[i] + (_sx[i + 1] - _sx[i]) * lt;
            y = _sy[i] + (_sy[i + 1] - _sy[i]) * lt;
            tx = _tx[i] + (_tx[i + 1] - _tx[i]) * lt;
            ty = _ty[i] + (_ty[i + 1] - _ty[i]) * lt;
            float l = (float)Math.Sqrt(tx * tx + ty * ty) + 1e-5f;
            tx /= l; ty /= l;
            nx = -ty; ny = tx;
            os = _os[i];
            w = _wd[i] + (_wd[i + 1] - _wd[i]) * lt;
        }

        private void DrawRibbon(uint[] buf, float ph)
        {
            for (int py = 14; py < 252; py++)
            {
                for (int px = 28; px < 240; px++)
                {
                    int best = 0;
                    float bd = float.MaxValue;
                    for (int i = 0; i < RibN; i += 5)
                    {
                        float ddx = px - _sx[i], ddy = py - _sy[i];
                        float d = ddx * ddx + ddy * ddy;
                        if (d < bd) { bd = d; best = i; }
                    }
                    int lo = Math.Max(0, best - 5), hi = Math.Min(RibN - 1, best + 5);
                    for (int i = lo; i <= hi; i++)
                    {
                        float ddx = px - _sx[i], ddy = py - _sy[i];
                        float d = ddx * ddx + ddy * ddy;
                        if (d < bd) { bd = d; best = i; }
                    }
                    float ddx2 = px - _sx[best], ddy2 = py - _sy[best];
                    float lat = ddx2 * _nx[best] + ddy2 * _ny[best];
                    float w = _wd[best];
                    if (Math.Abs(lat) > w) continue;
                    float s = _cum[best] + ddx2 * _tx[best] + ddy2 * _ty[best];
                    if (s < 0f || s > _total) continue;
                    float qo = lat * _os[best] / w;
                    float flow = (float)Math.Sin(s * 0.24f + ph * 2f + 1.3f * (float)Math.Sin(s * 0.05f - ph));
                    float flow2 = (float)Math.Sin(s * 0.11f - ph * 3f + lat * 0.22f);
                    float q = qo + 0.06f * flow + 0.05f * flow2;
                    uint c;
                    if (q < -0.84f) c = DKR;
                    else if (q < -0.62f) c = DEEP;
                    else if (q < -0.32f) c = RED;
                    else if (q < -0.15f) c = ORA;
                    else if (q < 0.08f) c = flow > 0.76f ? HOT : YEL;
                    else if (q < 0.20f) c = ORA;
                    else if (q < 0.52f) c = RED;
                    else if (q < 0.76f) c = DEEP;
                    else c = DKR;
                    int idx = py * FrameW + px;
                    buf[idx] = c;
                    _mask[idx] = 1;
                }
            }
        }

        // ============================ 火焰尖锥（焰舌/角鬃/须/尾缕） ============================

        /// <summary>沿折线画一根锥形火焰：核心亮→中橙→外红，tipStart 之后整体转冷色（尖端转红）。</summary>
        private void PaintSpine(uint[] buf, float[] xs, float[] ys, float[] hw, int n, uint cCore, uint cMid, uint cEdge, uint cTip, float tipStart)
        {
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            for (int i = 0; i < n; i++)
            {
                float m = hw[i] + 1.5f;
                if (xs[i] - m < x0) x0 = xs[i] - m;
                if (ys[i] - m < y0) y0 = ys[i] - m;
                if (xs[i] + m > x1) x1 = xs[i] + m;
                if (ys[i] + m > y1) y1 = ys[i] + m;
            }
            int ix0 = Math.Max(0, (int)x0), iy0 = Math.Max(0, (int)y0);
            int ix1 = Math.Min(FrameW - 1, (int)x1), iy1 = Math.Min(FrameH - 1, (int)y1);
            for (int py = iy0; py <= iy1; py++)
            {
                for (int px = ix0; px <= ix1; px++)
                {
                    float bestD = float.MaxValue, bestH = 0f, bestA = 0f;
                    for (int i = 0; i < n - 1; i++)
                    {
                        float ax = xs[i], ay = ys[i], bx = xs[i + 1], by = ys[i + 1];
                        float dx = bx - ax, dy = by - ay;
                        float l2 = dx * dx + dy * dy + 1e-5f;
                        float t = ((px - ax) * dx + (py - ay) * dy) / l2;
                        t = t < 0f ? 0f : t > 1f ? 1f : t;
                        float qx = ax + dx * t - px, qy = ay + dy * t - py;
                        float d2 = qx * qx + qy * qy;
                        if (d2 < bestD)
                        {
                            bestD = d2;
                            bestH = hw[i] + (hw[i + 1] - hw[i]) * t;
                            bestA = (i + t) / (n - 1);
                        }
                    }
                    float h = bestH;
                    if (h < 0.3f) continue;
                    float dist = (float)Math.Sqrt(bestD);
                    if (dist > h) continue;
                    float r = dist / h;
                    bool tip = bestA > tipStart;
                    uint c;
                    if (r < 0.25f) c = tip ? cMid : cCore;
                    else if (r < 0.56f) c = tip ? cEdge : cMid;
                    else if (r < 0.82f) c = tip ? cTip : cEdge;
                    else c = cTip;
                    int idx = py * FrameW + px;
                    buf[idx] = c;
                    _mask[idx] = 1;
                }
            }
        }

        private void DrawTailStreamers(uint[] buf, float ph)
        {
            SampleRib(0.88f, out float x, out float y, out float tx, out float ty, out float nx, out float ny, out float os, out float w);
            float a0 = (float)Math.Atan2(ty, tx);
            const int N = 12;
            float[] xs = new float[N], ys = new float[N], hw = new float[N];
            for (int k = 0; k < Streamers.Length; k++)
            {
                float[] sp = Streamers[k];
                float ang0 = a0 + sp[0];
                float len = sp[1] * (1f + 0.08f * (float)Math.Sin(ph + sp[4]));
                float cx = x + nx * os * 0.5f * (k - 1), cy = y + ny * os * 0.5f * (k - 1);
                for (int j = 0; j < N; j++)
                {
                    float a = j / (float)(N - 1);
                    float ang = ang0 + sp[3] * a * a + 0.20f * a * (float)Math.Sin(ph + a * 2.6f + sp[4]);
                    if (j > 0)
                    {
                        cx += (float)Math.Cos(ang) * len / (N - 1);
                        cy += (float)Math.Sin(ang) * len / (N - 1);
                    }
                    xs[j] = cx; ys[j] = cy;
                    hw[j] = sp[2] * (float)Math.Pow(1f - a, 1.15f) + 0.4f;
                }
                PaintSpine(buf, xs, ys, hw, N, YEL, ORA, RED, DKR, 0.42f);
            }
        }

        private void DrawTongues(uint[] buf, float ph)
        {
            const int N = 9;
            float[] xs = new float[N], ys = new float[N], hw = new float[N];
            for (int k = 0; k < Tongues.Length; k++)
            {
                float[] sp = Tongues[k];
                SampleRib(sp[0], out float x, out float y, out float tx, out float ty, out float nx, out float ny, out float os, out float w);
                float ox = nx * os, oy = ny * os;
                float ws = Math.Min(1.12f, Math.Max(0.5f, w / 12f));
                float len = sp[1] * ws * (0.9f + 0.12f * (float)Math.Sin(ph * 2f + sp[3]));
                float wb = sp[2] * w * (0.9f + 0.1f * (float)Math.Sin(ph * 2f + 1f + sp[3]));
                float cx = x + ox * (w - 1.8f), cy = y + oy * (w - 1.8f);
                for (int j = 0; j < N; j++)
                {
                    float a = j / (float)(N - 1);
                    float dx = tx * (0.62f + 0.38f * a) + ox * (0.82f * (1f - 0.82f * a));
                    float dy = ty * (0.62f + 0.38f * a) + oy * (0.82f * (1f - 0.82f * a));
                    float dl = (float)Math.Sqrt(dx * dx + dy * dy) + 1e-5f;
                    dx /= dl; dy /= dl;
                    if (j > 0)
                    {
                        cx += dx * len / (N - 1);
                        cy += dy * len / (N - 1);
                    }
                    float wob = 0.9f * a * (float)Math.Sin(ph * 2f + j * 0.55f + sp[3]);
                    xs[j] = cx + ox * wob;
                    ys[j] = cy + oy * wob;
                    hw[j] = wb * (float)Math.Pow(1f - a, 1.05f) + 0.35f;
                }
                PaintSpine(buf, xs, ys, hw, N, YEL, ORA, RED, DKR, 0.66f);
            }
        }

        // ============================ 龙首 ============================

        private void HeadFrame(float ph, float breath)
        {
            float ang = BaseAng + 0.032f * (float)Math.Sin(ph) + 0.05f * breath;
            _hfx = (float)Math.Cos(ang);
            _hfy = (float)Math.Sin(ang);
            _hrx = -_hfy;
            _hry = _hfx;
            _hhx = HeadOx + 1.4f * (float)Math.Sin(ph + 0.5f) + 1.6f * breath;
            _hhy = HeadOy + 1.6f * (float)Math.Sin(ph * 2f) - 1.2f * breath;
        }

        private void HMap(float u, float v, out float x, out float y)
        {
            x = _hhx + _hfx * u + _hrx * v;
            y = _hhy + _hfy * u + _hry * v;
        }

        private void DrawHeadFlames(uint[] buf, float ph, bool whiskers)
        {
            float[][] defs = whiskers ? Whiskers : Antlers;
            const int N = 11;
            float[] xs = new float[N], ys = new float[N], hw = new float[N];
            for (int k = 0; k < defs.Length; k++)
            {
                float[] row = defs[k];
                int cp = (row.Length - 1) / 2;
                float w0 = row[0];
                for (int j = 0; j < N; j++)
                {
                    float f = j / (float)(N - 1) * (cp - 1);
                    int seg = Math.Min(cp - 2, (int)f);
                    float lt = f - seg;
                    int i0 = Math.Max(0, seg - 1), i3 = Math.Min(cp - 1, seg + 2);
                    float u = Catmull(row[1 + i0 * 2], row[1 + seg * 2], row[1 + (seg + 1) * 2], row[1 + i3 * 2], lt);
                    float v = Catmull(row[2 + i0 * 2], row[2 + seg * 2], row[2 + (seg + 1) * 2], row[2 + i3 * 2], lt);
                    float a = j / (float)(N - 1);
                    float wob = (whiskers ? 2.6f : 1.5f) * a * (float)Math.Sin(ph * 2f + k * 1.37f + j * (whiskers ? 0.52f : 0.32f));
                    if (!whiskers)
                    {
                        u = 2f + (u - 2f) * 1.30f;
                        v = v * (v > 0f ? 1.08f : 1.14f);
                    }
                    HMap(u, v + wob, out xs[j], out ys[j]);
                    hw[j] = w0 * (float)Math.Pow(1f - a, 0.85f) + 0.55f;
                }
                if (whiskers) PaintSpine(buf, xs, ys, hw, N, YEL, ORA, RED, DKR, 0.50f);
                else PaintSpine(buf, xs, ys, hw, N, YEL, ORA, RED, DKR, 0.55f);
            }
        }

        private void DrawHead(uint[] buf, float ph)
        {
            for (int py = 20; py <= 168; py++)
            {
                for (int px = 144; px <= 306; px++)
                {
                    float dx = px - _hhx, dy = py - _hhy;
                    float u = dx * _hfx + dy * _hfy;
                    float v = dx * _hrx + dy * _hry;
                    if (u < -14f || u > 78f || v < -26f || v > 32f) continue;
                    uint c = EvalHead(u, v);
                    if (c == 0u) continue;
                    int idx = py * FrameW + px;
                    buf[idx] = c;
                    _mask[idx] = 1;
                }
            }
        }

        private uint EvalHead(float u, float v)
        {
            // 眉骨尖刺（压在眼上的粗眉骨）
            if (InPoly(BROW_SPIKE, u, v)) return DKR;
            // 狭长细目：菱形细缝眼（粗眼眶 + 金虹膜 + 竖瞳 + 高光）
            float e1 = u - 27.5f, e2 = v + 5.0f;
            float a1 = e1 * 0.992f + e2 * 0.125f;
            float a2 = -e1 * 0.125f + e2 * 0.992f;
            float ex2_ = Math.Abs(a1) / 10.6f + Math.Abs(a2) / 4.2f;
            if (ex2_ <= 1f)
            {
                float ir = Math.Abs(a1) / 9.0f + Math.Abs(a2) / 3.0f;
                if (ir <= 1f)
                {
                    if (Math.Abs(a1) < 1.1f && Math.Abs(a2) < 2.9f) return OUT;
                    if (a1 < -3.2f && a1 > -5.8f && a2 > -0.1f && a2 < 1.6f) return WHT;
                    if (Math.Abs(a1) / 7.4f + Math.Abs(a2) / 1.7f <= 1f) return HOT;
                    return YEL;
                }
                return OUT;
            }
            // 牙：上颌尖牙向下、下颌尖牙向上（先于颌体判定，露在口腔深色背景上）
            for (int i = 0; i < UPPER_TEETH.Length; i++) if (InPoly(UPPER_TEETH[i], u, v)) return IVORY;
            for (int i = 0; i < LOWER_TEETH.Length; i++) if (InPoly(LOWER_TEETH[i], u, v)) return WHT;
            // 鼻孔
            float nx = (u - 67.5f) / 2.0f, ny = (v + 0.2f) / 1.2f;
            if (nx * nx + ny * ny <= 1f) return OUT;
            if (nx * nx + ny * ny <= 3.0f && v < -0.8f) return HOT;
            // 上颌 / 颅骨
            if (ex2(u, v) <= 1f || InPoly(UPPER, u, v)) return UpperColor(u, v, ex2(u, v) <= 1f);
            // 下颌
            if (InPoly(LOWER, u, v))
            {
                if (v > 25.5f || u > 60f) return DKR;
                float edgeT = 13f + (u - 4f) * 0.10f;
                if (u > 4f && u < 34f && Math.Abs(v - edgeT) < 1.0f) return ORA;
                return RED;
            }
            // 口腔（暗色）＋口内舌焰
            if (InPoly(CAVITY, u, v))
            {
                if (InPoly(TONGUE, u, v)) return u < 30f ? ORA : DEEP;
                return u < 24f ? SHADE : OUT;
            }
            return 0u;
        }

        private uint UpperColor(float u, float v, bool inSkull)
        {
            if (!inSkull)
            {
                float lip = Keys(LIP_V, u);
                if (v > lip - 1.7f) return DKR;
            }
            // 粗眉骨（压暗眉脊 + 上缘橙金边）
            if (InPoly(BROW, u, v))
            {
                if (v < -11.6f || (u > 36f && u < 43f && v < -8.8f)) return ORA;
                return SHADE;
            }
            // 额顶暗纹（折弧压出龙首骨相）
            if (inSkull && Math.Abs(v) < 9f)
            {
                float e1 = 2f + 2.4f * (float)Math.Cos(v * 0.38f);
                if (Math.Abs(u - e1) < 0.8f) return DKR;
                float e2 = 10f + 2.2f * (float)Math.Cos(v * 0.42f);
                if (Math.Abs(u - e2) < 0.7f && Math.Abs(v) < 8f) return DKR;
            }
            if (inSkull)
            {
                if (ex2(u, v) > 0.72f) return DKR;
            }
            // 鼻梁棱线高光（额顶贯通到吻端的窄脊光带）
            if (u > 8f && u < 71f)
            {
                float rv = Keys(RIDGE_V, u);
                float dr = Math.Abs(v - rv);
                if (dr < 0.8f) return YEL;
                if (dr < 2.2f) return ORA;
            }
            if (!inSkull)
            {
                float lip = Keys(LIP_V, u);
                // 吻部鳞褶（横向暗弧线）
                float f1 = 39f + 1.3f * (float)Math.Cos((v + 2f) * 0.55f);
                if (Math.Abs(u - f1) < 0.7f && v > -8f && v < lip - 2f) return DKR;
                float f2 = 50f + 1.1f * (float)Math.Cos((v + 1.5f) * 0.6f);
                if (Math.Abs(u - f2) < 0.6f && v > -6.5f && v < lip - 2f) return DKR;
                float f3 = 60f + 0.9f * (float)Math.Cos((v + 1f) * 0.7f);
                if (Math.Abs(u - f3) < 0.6f && v > -5f && v < lip - 2f) return DKR;
            }
            if (u < 12f && v > 10.5f) return DKR;
            return RED;
        }

        private static float ex2(float u, float v)
        {
            float ex = (u - 8f) / 16f, ey = v / 11.8f;
            return ex * ex + ey * ey;
        }

        // ============================ 描边 / 压暗 / 输出 ============================

        private void FinalizeOutline()
        {
            const int W = FrameW, H = FrameH;
            // 内侧一道压暗：贴着空像素的轮廓内缘与深红黑混合
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    if (_mask[i] == 0) continue;
                    bool edge = (x == 0 || _mask[i - 1] == 0 || x == W - 1 || _mask[i + 1] == 0 || y == 0 || _mask[i - W] == 0 || y == H - 1 || _mask[i + W] == 0);
                    if (edge) _buf[i] = Mix(_buf[i], OUT, 0.45f);
                }
            }
            // 2px 深红黑硬描边（8 邻域膨胀两轮）
            byte[] cur = _mask, nxt = _next;
            for (int pass = 0; pass < 2; pass++)
            {
                Array.Copy(cur, nxt, W * H);
                for (int y = 0; y < H; y++)
                {
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        if (cur[i] != 0) continue;
                        bool touch = false;
                        for (int dy = -1; dy <= 1 && !touch; dy++)
                        {
                            int yy = y + dy;
                            if (yy < 0 || yy >= H) continue;
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int xx = x + dx;
                                if (xx < 0 || xx >= W) continue;
                                if (cur[yy * W + xx] != 0) { touch = true; break; }
                            }
                        }
                        if (touch)
                        {
                            nxt[i] = 1;
                            _buf[i] = OUT;
                        }
                    }
                }
                byte[] tmp = cur; cur = nxt; nxt = tmp;
            }
            _mask = cur;
            _next = nxt;
        }

        private void ClearBuf()
        {
            Array.Clear(_buf, 0, _buf.Length);
            Array.Clear(_mask, 0, _mask.Length);
            Array.Clear(_next, 0, _next.Length);
        }

        // ============================ 主绘制 ============================

        public void Draw(PxPainter p)
        {
            float uT = _t / Duration;
            float ph = Tau * uT;
            _life = Smooth(uT / 0.07f) * Smooth((1f - uT) / 0.10f);
            _breathK = Win(uT, 0.34f, 0.42f, 0.72f, 0.84f);

            ClearBuf();
            BuildRibbon(ph, uT);
            HeadFrame(ph, _breathK);

            DrawTailStreamers(_buf, ph);
            DrawTongues(_buf, ph);
            DrawRibbon(_buf, ph);
            DrawHeadFlames(_buf, ph, false);
            DrawHead(_buf, ph);
            DrawHeadFlames(_buf, ph, true);
            FinalizeOutline();

            // 逐像素输出（Fade 做起势/收势的 Bayer 点阵淡入淡出）
            p.Fade = _life;
            for (int y = 0; y < FrameH; y++)
            {
                for (int x = 0; x < FrameW; x++)
                {
                    uint c = _buf[y * FrameW + x];
                    if (c != 0u) p.Px(x, y, c);
                }
            }
            p.Fade = 1f;

            // 躯干/龙首暖光（写入光照缓冲）
            uint glow = PxColor.Rgb(255, 120, 40);
            for (int i = 0; i < RibN; i += 6)
                p.Add((int)_sx[i], (int)_sy[i], glow, 0.016f * _life);
            p.Add((int)_hhx, (int)_hhy, glow, 0.05f * _life);

            DrawBreath(p, ph, uT);
            DrawEmbers(p, ph, uT);
        }

        private static readonly float[] BreathAng = { -0.245f, -0.115f, 0.015f, 0.135f, 0.250f };
        private static readonly float[] BreathLen = { 54f, 70f, 86f, 68f, 50f };
        private static readonly float[] BreathWid = { 5.2f, 6.8f, 8.0f, 6.6f, 4.8f };
        private static readonly float[] BreathCurl = { 0.34f, 0.18f, -0.05f, -0.20f, -0.36f };

        /// <summary>
        /// 龙息：从龙口向右下喷出的五股独立锥形火舌（口部收窄→向前扩张→卷曲收尖），
        /// 边缘撕裂跳动、尖端分叉并碎成火星；色阶外缘暗红→橙红→橙→内芯窄条白黄（亮芯 ≤ 火舌宽度 1/3）。
        /// </summary>
        private void DrawBreath(PxPainter p, float ph, float uT)
        {
            float bk = _breathK;
            if (bk <= 0.01f) return;
            HMap(71f, 8f, out float mx, out float my);
            float baseA = BaseAng + 0.30f + 0.04f * (float)Math.Sin(ph * 2f);
            float grow = 0.30f + 0.70f * bk;
            p.Fade = _life;
            p.Add((int)(mx + (float)Math.Cos(baseA) * 24f), (int)(my + (float)Math.Sin(baseA) * 24f), PxColor.Rgb(255, 140, 46), 0.10f * bk * _life);

            const int N = 18;
            float[] xs = new float[N], ys = new float[N];
            int[] order = { 0, 4, 1, 3, 2 };
            for (int oi = 0; oi < order.Length; oi++)
            {
                int k = order[oi];
                float off = (k - 2) * 0.9f;
                float pxn = -(float)Math.Sin(baseA), pyn = (float)Math.Cos(baseA);
                float sx = mx + pxn * off, sy = my + pyn * off;
                float ang0 = baseA + BreathAng[k];
                float len = BreathLen[k] * grow * (0.84f + 0.16f * (float)Math.Sin(ph * 2f + k * 1.1f));
                float cx = sx, cy = sy;
                for (int j = 0; j < N; j++)
                {
                    float a = j / (float)(N - 1);
                    float ang = ang0 + BreathCurl[k] * a * a * 1.5f + 0.11f * a * (float)Math.Sin(ph * 2f + k * 1.7f + a * 4.5f);
                    if (j > 0)
                    {
                        cx += (float)Math.Cos(ang) * len / (N - 1);
                        cy += (float)Math.Sin(ang) * len / (N - 1);
                    }
                    xs[j] = cx; ys[j] = cy;
                }
                float maxw = BreathWid[k] * (0.72f + 0.28f * bk) * (0.85f + 0.15f * (float)Math.Sin(ph * 2f + k * 2.3f));
                DrawBreathTongue(p, xs, ys, N, maxw, k * 2.13f + 0.7f, ph);
                // 分叉尖端：越大股的火舌越在 60% 处裂出两条卷尖小叉
                if (k == 2 || k == 1 || k == 3)
                {
                    for (int f = -1; f <= 1; f += 2)
                    {
                        float[] fx = new float[8]; float[] fy = new float[8];
                        int st = (int)(N * 0.58f);
                        float fa = ang0 + BreathCurl[k] * 0.34f + f * (0.30f + 0.06f * (float)Math.Sin(ph * 2f + k + f));
                        float fx0 = xs[st], fy0 = ys[st];
                        float flen = len * (0.40f + 0.06f * (float)Math.Sin(ph * 2f + k * 3f + f * 2f));
                        for (int j = 0; j < 8; j++)
                        {
                            float a = j / 7f;
                            float ang = fa + f * 0.18f * a + 0.12f * a * (float)Math.Sin(ph * 2f + j + k);
                            if (j > 0)
                            {
                                fx0 += (float)Math.Cos(ang) * flen / 7f;
                                fy0 += (float)Math.Sin(ang) * flen / 7f;
                            }
                            fx[j] = fx0; fy[j] = fy0;
                        }
                        DrawBreathTongue(p, fx, fy, 8, maxw * 0.56f, k * 2.13f + f * 1.9f + 3.1f, ph);
                    }
                }
            }
            // 细碎火粒（沿喷息方向抛散，逐渐升腾熄灭）
            for (int i = 0; i < 16; i++)
            {
                float fp = uT * 3.3f + i * 0.137f;
                fp -= (float)Math.Floor(fp);
                float da = baseA + ((i % 5) - 2) * 0.075f;
                float dist = (5f + fp * 84f) * grow;
                float side = (float)Math.Sin(i * 2.7f + ph * 2f) * (1.5f + fp * 9f);
                float fx = mx + (float)Math.Cos(da) * dist - (float)Math.Sin(da) * side;
                float fy = my + (float)Math.Sin(da) * dist + (float)Math.Cos(da) * side - fp * fp * 9f;
                uint c = i % 4 == 0 ? HOT : i % 4 == 1 ? YEL : i % 4 == 2 ? ORA : RED;
                float al = bk * (1f - fp * 0.75f);
                p.Dot(fx, fy, c, al);
                if ((i & 3) == 0) p.Dot(fx + 1f, fy, c, al * 0.7f);
            }
            p.Fade = 1f;
        }

        private void DrawBreathTongue(PxPainter p, float[] xs, float[] ys, int n, float maxw, float seed, float ph)
        {
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            for (int i = 0; i < n; i++)
            {
                float m = maxw + 3f;
                if (xs[i] - m < x0) x0 = xs[i] - m;
                if (ys[i] - m < y0) y0 = ys[i] - m;
                if (xs[i] + m > x1) x1 = xs[i] + m;
                if (ys[i] + m > y1) y1 = ys[i] + m;
            }
            int ix0 = Math.Max(0, (int)x0), iy0 = Math.Max(0, (int)y0);
            int ix1 = Math.Min(FrameW - 1, (int)x1), iy1 = Math.Min(FrameH - 1, (int)y1);
            for (int py = iy0; py <= iy1; py++)
            {
                for (int px = ix0; px <= ix1; px++)
                {
                    float bestD = float.MaxValue, bestA = 0f;
                    for (int i = 0; i < n - 1; i++)
                    {
                        float ax = xs[i], ay = ys[i], bx = xs[i + 1], by = ys[i + 1];
                        float dx = bx - ax, dy = by - ay;
                        float l2 = dx * dx + dy * dy + 1e-5f;
                        float t = ((px - ax) * dx + (py - ay) * dy) / l2;
                        t = t < 0f ? 0f : t > 1f ? 1f : t;
                        float qx = ax + dx * t - px, qy = ay + dy * t - py;
                        float d2 = qx * qx + qy * qy;
                        if (d2 < bestD) { bestD = d2; bestA = (i + t) / (n - 1); }
                    }
                    float a = bestA;
                    float expand = 0.26f + 0.74f * Smooth(a / 0.30f);
                    float taper = a > 0.48f ? (float)Math.Pow(1f - (a - 0.48f) / 0.52f, 0.72f) : 1f;
                    float h = maxw * expand * taper * (1f + 0.16f * (float)Math.Sin(a * 21f - ph * 4f + seed));
                    if (h < 0.35f) continue;
                    float dist = (float)Math.Sqrt(bestD);
                    if (dist > h) continue;
                    // 尖端撕裂：边缘被正弦咬出缺口
                    if (a > 0.66f)
                    {
                        float tear = (float)Math.Sin(a * 39f - ph * 6f + seed * 2.7f);
                        if (tear > 0.30f && dist > h * 0.42f) continue;
                    }
                    float r = dist / h;
                    uint c;
                    if (a < 0.64f)
                    {
                        if (r < 0.13f) c = HOT;
                        else if (r < 0.24f) c = YEL;
                        else if (r < 0.50f) c = ORA;
                        else if (r < 0.76f) c = RED;
                        else c = DKR;
                    }
                    else
                    {
                        if (r < 0.32f) c = ORA;
                        else if (r < 0.64f) c = RED;
                        else c = DKR;
                    }
                    p.Px(px, py, c);
                }
            }
        }

        private void DrawEmbers(PxPainter p, float ph, float uT)
        {
            p.Fade = _life;
            for (int i = 0; i < _emX.Length; i++)
            {
                float uu = uT * _emS[i] + _emP[i];
                uu -= (float)Math.Floor(uu);
                float x = _emX[i] + 7f * (float)Math.Sin(ph + _emP[i] * Tau) + 10f * (_emP[i] - 0.5f) * uu;
                float y = _emY[i] - uu * 16f;
                uint c = (i % 4) == 0 ? ORA : (i % 4) == 1 ? RED : (i % 4) == 2 ? DEEP : DKR;
                float al = 0.55f + 0.4f * (float)Math.Sin(ph * 2f + i);
                p.Dot(x, y, c, al);
                if (_emZ[i] > 1.5f)
                {
                    p.Dot(x + 1f, y, c, al);
                    p.Dot(x, y + 1f, c, al * 0.7f);
                }
            }
            p.Fade = 1f;
        }
    }
}