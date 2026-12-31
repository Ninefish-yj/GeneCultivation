using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 神盾（上游 holy/divine-shield）：人物外一圈金色光泡——亮边与一层薄金膜，经纬线像慢转的地球，
    /// 一道光泽扫过泡面，泡面上星芒眨眼、内圈细尘上浮。
    /// 88×84、原点 (44,68)、时长 2.4s 循环、地面背景。
    /// 上游此处含 actor 骨骼与受光层；本移植仅画特效层（光膜、经纬、光边、光池、星芒与浮尘），人物层未移植。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDivineShield : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("divine-shield", "神盾", 88, 84, 44, 68, 2.4f, 30, "ground");

        /// <summary>火系配色变体色阶（暗炭→赭红→铜橙→暖金→白），结构对齐圣光金色阶。</summary>
        public static readonly uint[] FirePalette =
        {
            PxColor.Hex("#2a100c"), PxColor.Hex("#6a2414"), PxColor.Hex("#a83818"), PxColor.Hex("#e86a28"),
            PxColor.Hex("#ffa04a"), PxColor.Hex("#ffd28a"), PxColor.Hex("#fff0c8"), PxColor.Hex("#ffffff")
        };

        /// <summary>火系变体登记元数据（fire-shield）：球网经纬骨架不变，光膜/边线按余烬铜橙着色。</summary>
        public static readonly PxEffectMeta FireMeta = new PxEffectMeta("fire-shield", "余烬护盾", 88, 84, 44, 68, 2.4f, 30, "ground");

        private const float Cy = -22f;
        private const float Tilt = 0.34f;
        private const int N = 4;
        private const float FloorSy = 0.26f;
        private const float T = 2.4f;

        private readonly uint[] _c;
        private readonly float _r;
        private readonly int _seed;
        private float _t;

        public PxDivineShield(uint[] palette = null, float radius = 29f, int seed = 8)
        {
            _c = PxColor.Fit(palette ?? PxHolyLib.Gold, 8);
            _r = radius;
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        // 球面上一点（纬 lat、经 lon），从略高处俯视：屏幕 x/y 与面向我们的深度 z（>0）
        private static void OnSphere(float r, float lat, float lon, out float x, out float y, out float z)
        {
            float X = r * (float)Math.Cos(lat) * (float)Math.Sin(lon);
            float Y = r * (float)Math.Sin(lat);
            float Z = r * (float)Math.Cos(lat) * (float)Math.Cos(lon);
            x = X;
            y = Cy - (Y * (float)Math.Cos(Tilt) - Z * (float)Math.Sin(Tilt));
            z = Y * (float)Math.Sin(Tilt) + Z * (float)Math.Cos(Tilt);
        }

        // 光泽：对角光带每圈扫过一次，随后歇一会儿
        private float Sheen(float t)
        {
            return -1.7f + 3.4f * PxMath.Clamp(PxMath.Fract(t / T) / 0.55f);
        }

        private void Lattice(PxPainter p, bool back)
        {
            float r = _r, phi = (_t / T) * ((float)Math.PI / N), sw = Sheen(_t);
            var seen = new Dictionary<int, float[]>();
            Action<float, float, float> dot = (x, y, z) =>
            {
                if ((z < 0f) != back) return;
                int key = (int)Math.Floor(x) * 1000 + (int)Math.Floor(y);
                float f = Math.Abs(z) / r;
                float q = (x - (y - Cy)) / (r * 1.414f);
                float hot = Math.Abs(q - sw) < 0.12f ? 1f : 0f;
                float[] v;
                if (!seen.TryGetValue(key, out v)) seen[key] = new[] { x, y, f, hot };
                else if (f < v[2]) seen[key] = new[] { x, y, f, hot };
                else v[3] = Math.Max(v[3], hot);
            };

            // 转动的经线
            for (int k = 0; k < 2 * N; k++)
            {
                float lon = phi + (k * (float)Math.PI) / N;
                for (float lat = -(float)Math.PI / 2f; lat <= (float)Math.PI / 2f; lat += 0.7f / r)
                {
                    OnSphere(r, lat, lon, out float x, out float y, out float z);
                    dot(x, y, z);
                }
            }
            // 赤道
            for (float lon = 0f; lon < PxMath.TAU; lon += 0.7f / r)
            {
                OnSphere(r, 0f, lon, out float x, out float y, out float z);
                dot(x, y, z);
            }

            foreach (var v in seen.Values)
            {
                float x = v[0], y = v[1], f = v[2], hot = v[3];
                if (back) p.Blend(x, y, _c[4], 0.32f);
                else if (hot > 0.5f) p.Px(x, y, PxColor.White);
                else if (f < 0.4f) p.Px(x, y, _c[6]);
                else p.Blend(x, y, f < 0.7f ? _c[6] : _c[5], f < 0.7f ? 0.8f : 0.55f);
            }
        }

        private void Film(PxPainter p, bool back)
        {
            float r = _r, sw = Sheen(_t);
            p.Each(-r - 1f, Cy - r - 1f, r + 1f, Cy + r + 1f, (x, y, sx, sy) =>
            {
                float d = (float)Math.Sqrt(x * x + (y - Cy) * (y - Cy)) / r;
                if (d >= 1f) return;
                float q = (x - (y - Cy)) / (r * 1.414f);
                float hot = Math.Max(0f, 1f - Math.Abs(q - sw) / 0.22f);
                float a = (back ? 0.07f : 0.03f) + 0.26f * (float)Math.Pow(d, 6f) + 0.2f * hot * (back ? 0.3f : 1f);
                p.BlendPx(sx, sy, hot > 0.5f && !back ? _c[6] : _c[5], a);
            });
        }

        public void DrawBack(PxPainter p)
        {
            float r = _r, rf = (float)Math.Sqrt(r * r - Cy * Cy);
            Film(p, true);
            Lattice(p, true);
            // 贴地处：亮封的远半圈
            PxHolyLib.Oval(p, 0f, 0f, rf, rf * FloorSy, _c[5], 0.8f, PxHolyLib.Far);
            p.Glow(0f, Cy, r * 1.1f, _c[4], 0.14f);
        }

        public void Draw(PxPainter p)
        {
            float r = _r, rf = (float)Math.Sqrt(r * r - Cy * Cy);
            Film(p, false);
            Lattice(p, false);

            // 光边：受光处（左上）与光泽扫到处最亮
            float sw = Sheen(_t);
            int n = (int)Math.Ceiling(r * PxMath.TAU * 1.4f);
            for (int j = 0; j < n; j++)
            {
                float g = (j / (float)n) * PxMath.TAU;
                float x = (float)Math.Cos(g) * r, y = Cy + (float)Math.Sin(g) * r;
                float q = (x - (y - Cy)) / (r * 1.414f);
                float lit = (float)Math.Cos(g + 2.36f);
                bool hot = Math.Abs(q - sw) < 0.15f;
                p.Dot(x, y, hot || lit > 0.75f ? PxColor.White : lit > -0.2f ? _c[6] : _c[5], 1f);
                p.Dot((float)Math.Cos(g) * (r - 1f), Cy + (float)Math.Sin(g) * (r - 1f), _c[4], 0.35f + 0.3f * lit);
            }
            p.GlowRing(0f, Cy, r, 6f, _c[4], 0.32f);

            // 经线交赤道、在极点收拢处，经纬接住光
            float phi = (_t / T) * ((float)Math.PI / N);
            for (int k = 0; k < 2 * N; k++)
            {
                OnSphere(r, 0f, phi + (k * (float)Math.PI) / N, out float x, out float y, out float z);
                if (z < r * 0.15f) continue;
                p.Px(x, y, PxColor.White);
                if (z > r * 0.45f)
                {
                    int[,] dirs = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
                    for (int d = 0; d < 4; d++) p.Blend(x + dirs[d, 0], y + dirs[d, 1], _c[6], 0.7f);
                }
                p.Glow(x, y, 4f, _c[5], 0.3f);
            }

            OnSphere(r, (float)Math.PI / 2f, 0f, out float px0, out float py0, out float _);
            PxSim.Sparkle(p, px0, py0, 2f + (float)Math.Round(1.5f + 1.5f * (float)Math.Sin((_t / T) * PxMath.TAU * 2f)),
                PxColor.White, _c[6], 0.45f);

            // 两道高光绕边追逐
            for (int k = 0; k < 2; k++)
            {
                float off = k == 0 ? 0f : (float)Math.PI;
                float g = (_t / T) * PxMath.TAU + off + 0.8f;
                PxSim.Sparkle(p, (float)Math.Cos(g) * r, Cy + (float)Math.Sin(g) * r, 2f, PxColor.White, _c[6], 0.4f);
            }

            // 气泡高光：左上一道亮弧、下面一点，右下一点淡的
            for (float g = 3.55f; g < 4.2f; g += 0.04f)
                p.Px((float)Math.Cos(g) * r * 0.74f, Cy + (float)Math.Sin(g) * r * 0.74f,
                    g > 3.7f && g < 4.05f ? PxColor.White : _c[6]);
            p.Px((float)Math.Cos(3.4f) * r * 0.62f, Cy + (float)Math.Sin(3.4f) * r * 0.62f, PxColor.White);
            for (float g = 0.45f; g < 0.8f; g += 0.05f)
                p.Dot((float)Math.Cos(g) * r * 0.8f, Cy + (float)Math.Sin(g) * r * 0.8f, _c[5], 0.6f);

            // 贴地近半圈与一摊光
            PxHolyLib.Oval(p, 0f, 0f, rf, rf * FloorSy, g => Math.Sin(g) > 0.6f ? PxColor.White : _c[6], 1f, PxHolyLib.Near);
            for (int i = -2; i <= 2; i++) p.Glow(i * rf * 0.5f, 0f, 12f, _c[4], 0.18f);

            // 泡面星芒随转动眨眼
            PxPickupLib.Cycle(_t, T, 9, _seed, g => g.Range(0.35f, 0.6f), (age, life, R, i) =>
            {
                OnSphere(r, R.Range(-1.2f, 1.3f), R.Range(0f, PxMath.TAU) + phi, out float x, out float y, out float z);
                float k = (float)Math.Sin((age / life) * (float)Math.PI);
                if (z < 0f) return;
                PxSim.Sparkle(p, x, y, 1f + 2.5f * k * R.Range(0.6f, 1f), PxColor.White, _c[6], 0.45f * k);
            });

            // 泡内上浮的细尘
            PxPickupLib.Cycle(_t, T, 12, _seed + 1, g => g.Range(1.2f, 2.2f), (age, life, R, i) =>
            {
                float x0 = R.Range(-0.7f, 0.7f) * r, u = age / life;
                float x = x0 + (float)Math.Sin(u * 6f + R.Range(0f, 6f)) * 2f;
                float y = Cy + r * 0.75f - u * r * 1.4f;
                if ((float)Math.Sqrt(x * x + (y - Cy) * (y - Cy)) > r - 2f) return;
                p.Dot(x, y, u < 0.5f ? _c[6] : _c[5], (float)Math.Sin(u * (float)Math.PI));
                p.Light(x, y, _c[5], 0.4f * (float)Math.Sin(u * (float)Math.PI));
            });
        }
    }
}
