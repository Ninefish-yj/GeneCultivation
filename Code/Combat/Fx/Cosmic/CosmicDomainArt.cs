// ============================================================
// 领域星云·图元烘焙（v1.0.6）
//
// 参考《执道境·诸星绕身》后半段「维度宇宙」：
//   · 深空盘——不是纯黑圆，中心偏蓝紫、外圈发暗，洒着细碎星点；
//   · 星云带——两条反向缓慢旋转的絮状雾带，一紫一青；
//   · 恒星——金白核心、八芒、日冕环；
//   · 星云漩涡——三条对数螺旋臂，紫青渐变；
//   · 流星——亮头 + 渐隐长尾。
//
// 所有贴图只烘焙一次并缓存，运行时按世界直径缩放；ppu = 边长，
// 因此「一张贴图 = 1 世界单位」，与 CelestialArt 同一约定。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class CosmicDomainArt
    {
        private const int DiskSize = 512;
        private const int BandSize = 512;
        private const int StarSize = 256;
        private const int VortexSize = 256;
        private const int MeteorSize = 128;
        private const int DustSize = 16;

        private static readonly Dictionary<int, Sprite> _cache = new Dictionary<int, Sprite>(12);
        private static Texture2D[] _owned = new Texture2D[0];

        private const int KeyDisk = 1;
        private const int KeyStar = 2;
        private const int KeyVortex = 3;
        private const int KeyMeteor = 4;
        private const int KeyDust = 5;
        private const int KeyBandBase = 100;    // +variant

        // ---------------------------------------------------------- 对外 --

        internal static Sprite Disk { get { return Get(KeyDisk, BuildDisk); } }
        internal static Sprite Star { get { return Get(KeyStar, BuildStar); } }
        internal static Sprite Vortex { get { return Get(KeyVortex, BuildVortex); } }
        internal static Sprite Meteor { get { return Get(KeyMeteor, BuildMeteor); } }
        internal static Sprite Dust { get { return Get(KeyDust, BuildDust); } }

        internal static Sprite Band(int pVariant)
        {
            int v = pVariant & 1;
            int key = KeyBandBase + v;
            Sprite cached;
            if (_cache.TryGetValue(key, out cached) && cached != null) return cached;
            Sprite s = BuildBand(v);
            _cache[key] = s;
            return s;
        }

        /// <summary>释放缓存贴图（换世界/销毁时调用）。</summary>
        internal static void Clear()
        {
            _cache.Clear();
            for (int i = 0; i < _owned.Length; i++)
            {
                if (_owned[i] != null) Object.Destroy(_owned[i]);
            }
            _owned = new Texture2D[0];
        }

        private static Sprite Get(int pKey, System.Func<Sprite> pBuild)
        {
            Sprite cached;
            if (_cache.TryGetValue(pKey, out cached) && cached != null) return cached;
            Sprite s = pBuild();
            _cache[pKey] = s;
            return s;
        }

        // ---------------------------------------------------------- 深空盘 --

        private static Sprite BuildDisk()
        {
            const int S = DiskSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;
            var rng = new Rng(0x5EED0001u);

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f - m) / m;
                    float dy = (y + 0.5f - m) / m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r >= 1f) continue;

                    // 暗角而不是黑幕：中心留亮（角色脚下仍要看得清），0.5R 最暗，
                    // 边缘羽化归零。叠在地图上只是"压暗 + 偏蓝"，不是把地图涂黑。
                    float a = 0.22f + 0.20f * Mathf.Sin(r * Mathf.PI);
                    a *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - r) / 0.11f));

                    // 大尺度云斑：三层平滑噪声叠出"星云不是均匀圆"的斑驳感
                    float n = Fbm(dx * 2.7f, dy * 2.7f, 3);
                    a *= 0.72f + 0.52f * n;

                    // 极坐标暗纹：让盘面有缓慢的旋涡走向，而不是一张静态渐变
                    float th = Mathf.Atan2(dy, dx);
                    a *= 0.90f + 0.10f * Mathf.Sin(th * 3f + r * 6.5f);

                    if (a <= 0.004f) continue;
                    float t = Mathf.Clamp01(r * 1.15f);
                    Write(px, S, x, y,
                          Mathf.Lerp(0.055f, 0.022f, t),
                          Mathf.Lerp(0.065f, 0.024f, t),
                          Mathf.Lerp(0.145f, 0.065f, t),
                          a);
                }
            }

            // 星点：内密外疏，少数给点冷色，让深空有"远近"层次
            for (int i = 0; i < 560; i++)
            {
                float rr = 0.06f + 0.90f * Mathf.Pow(rng.Next(), 0.62f);
                float aa = rng.Next() * Mathf.PI * 2f;
                int x = Mathf.RoundToInt(m + Mathf.Cos(aa) * rr * m);
                int y = Mathf.RoundToInt(m + Mathf.Sin(aa) * rr * m);
                float b = 0.30f + 0.70f * rng.Next();
                float tint = rng.Next();
                if (tint < 0.18f) Write(px, S, x, y, 0.72f, 0.80f, 1.00f, b * 0.62f);
                else if (tint < 0.30f) Write(px, S, x, y, 1.00f, 0.86f, 0.66f, b * 0.55f);
                else Write(px, S, x, y, 0.90f, 0.92f, 1.00f, b * 0.50f);
            }
            return Build(px, S);
        }

        // ---------------------------------------------------------- 星云带 --

        private static Sprite BuildBand(int pVariant)
        {
            const int S = BandSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;
            float R = m * 0.96f;
            var rng = new Rng(pVariant == 0 ? 0xB0A0D001u : 0xC0B1E002u);

            float baseAng = pVariant == 0 ? 0.45f : 3.55f;
            float dir = pVariant == 0 ? 1f : -1f;
            Color tint = pVariant == 0
                ? new Color(0.56f, 0.36f, 0.94f)
                : new Color(0.30f, 0.62f, 0.90f);

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f - m) / R;
                    float dy = (y + 0.5f - m) / R;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r >= 1f || r < 0.03f) continue;

                    float th = Mathf.Atan2(dy, dx);
                    // 角度扰动：把规则的对数螺旋掰弯，避免看起来像三条等分的几何臂
                    float wander = (Fbm(dx * 3.4f + 5.0f, dy * 3.4f, 2) - 0.5f) * 1.65f;
                    float thW = th + wander;

                    // 两条对数螺旋臂 + 弥漫云底
                    float best = 0f;
                    for (int arm = 0; arm < 2; arm++)
                    {
                        float spiralA = baseAng + arm * Mathf.PI + dir * Mathf.Log(r + 0.16f) * 2.90f;
                        float d = Mathf.Abs(WrapPi(thW - spiralA)) * r;
                        float w = 0.08f + 0.24f * r;
                        if (d >= w) continue;
                        float k = 1f - d / w;
                        float v = k * k * (3f - 2f * k);
                        if (v > best) best = v;
                    }

                    // 弥漫云底：低频噪声铺满全盘，臂只是"更浓的那几道"
                    float n = Fbm(dx * 3.1f + pVariant * 11f, dy * 3.1f, 4);
                    float cloud = Mathf.Max(0f, (n - 0.46f) * 1.7f);

                    float a = (best * 0.42f + cloud * 0.40f) * (0.50f + 0.50f * (1f - r));
                    a *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - r) / 0.14f));
                    // 中心留空：角色脚下不该被一团雾糊住
                    a *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - 0.13f) / 0.18f));
                    if (a <= 0.004f) continue;

                    float lift = 0.18f * best;
                    Write(px, S, x, y,
                          Mathf.Lerp(tint.r, 0.95f, lift),
                          Mathf.Lerp(tint.g, 0.90f, lift),
                          Mathf.Lerp(tint.b, 1.00f, lift),
                          a);
                }
            }

            // 雾带里再撒一层星点，让"星云"和"星"是同一层东西
            for (int i = 0; i < 220; i++)
            {
                float rr = 0.10f + 0.84f * Mathf.Pow(rng.Next(), 0.7f);
                float aa = rng.Next() * Mathf.PI * 2f;
                int x = Mathf.RoundToInt(m + Mathf.Cos(aa) * rr * R);
                int y = Mathf.RoundToInt(m + Mathf.Sin(aa) * rr * R);
                float b = 0.25f + 0.75f * rng.Next();
                Write(px, S, x, y, 0.92f, 0.94f, 1.00f, b * 0.45f);
            }
            return Build(px, S);
        }

        // ------------------------------------------------------------ 恒星 --

        private static Sprite BuildStar()
        {
            const int S = StarSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - m;
                    float dy = y + 0.5f - m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / m;
                    if (r >= 1f) continue;

                    float glow = Mathf.Pow(1f - r, 2.6f) * 0.64f;
                    float core = r < 0.26f ? Mathf.Pow(1f - r / 0.26f, 1.4f) * 0.85f : 0f;
                    float a = glow + core;
                    if (a <= 0.004f) continue;

                    float warm = Mathf.Clamp01(1f - r / 0.46f);
                    Write(px, S, x, y,
                          Mathf.Lerp(1.00f, 1.00f, warm),
                          Mathf.Lerp(0.74f, 0.93f, warm),
                          Mathf.Lerp(0.38f, 0.74f, warm),
                          a);
                }
            }

            // 八芒：四长四短交替，短芒负责把核心"钉"在视觉中心
            for (int i = 0; i < 8; i++)
            {
                float ang = i * (Mathf.PI / 4f) + 0.06f;
                float len = (i % 2 == 0 ? 0.50f : 0.27f) * m;
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                for (float t = 0.08f; t < 1f; t += 0.003f)
                {
                    float d = len * t;
                    float a = Mathf.Pow(1f - t, 2.2f) * (i % 2 == 0 ? 0.82f : 0.52f);
                    int x = Mathf.RoundToInt(m + ca * d);
                    int y = Mathf.RoundToInt(m + sa * d);
                    Write(px, S, x, y, 1f, 0.95f, 0.80f, a);
                    Write(px, S, x + 1, y, 1f, 0.95f, 0.80f, a * 0.40f);
                }
            }

            // 日冕环：一圈很淡的细环，呼吸时像恒星在"胀缩"
            for (float a2 = 0f; a2 < Mathf.PI * 2f; a2 += 0.0025f)
            {
                float rr = 0.305f + 0.012f * Mathf.Sin(a2 * 11f);
                int x = Mathf.RoundToInt(m + Mathf.Cos(a2) * rr * m);
                int y = Mathf.RoundToInt(m + Mathf.Sin(a2) * rr * m);
                Write(px, S, x, y, 1f, 0.88f, 0.62f, 0.34f);
            }
            return Build(px, S);
        }

        // -------------------------------------------------------- 星云漩涡 --

        private static Sprite BuildVortex()
        {
            const int S = VortexSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f - m) / m;
                    float dy = (y + 0.5f - m) / m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r >= 1f) continue;

                    float th = Mathf.Atan2(dy, dx);
                    float best = 0f;
                    for (int arm = 0; arm < 3; arm++)
                    {
                        float spiralA = arm * (Mathf.PI * 2f / 3f) + Mathf.Log(r + 0.11f) * 2.05f;
                        float d = Mathf.Abs(WrapPi(th - spiralA)) * r;
                        float w = 0.10f + 0.17f * r;
                        if (d >= w) continue;
                        float k = 1f - d / w;
                        if (k > best) best = k * k;
                    }
                    if (best <= 0.002f) continue;

                    float n = Fbm(dx * 4.0f, dy * 4.0f, 3);
                    float a = best * (0.30f + 0.55f * n) * (1f - r * 0.55f);
                    a *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - r) / 0.14f));
                    if (a <= 0.004f) continue;

                    // 内圈偏青白，外圈偏紫
                    float inner = Mathf.Clamp01(1f - r / 0.45f);
                    Write(px, S, x, y,
                          Mathf.Lerp(0.62f, 0.92f, inner),
                          Mathf.Lerp(0.34f, 0.86f, inner),
                          Mathf.Lerp(0.96f, 1.00f, inner),
                          a);
                }
            }

            // 中心亮核
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - m, dy = y + 0.5f - m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / (m * 0.16f);
                    if (r >= 1f) continue;
                    Write(px, S, x, y, 1f, 0.96f, 1f, Mathf.Pow(1f - r, 1.8f) * 0.75f);
                }
            }
            return Build(px, S);
        }

        // ------------------------------------------------------------ 流星 --

        private static Sprite BuildMeteor()
        {
            const int S = MeteorSize;
            var px = new Color32[S * S];
            float headX = S * 0.80f;
            float centerY = S * 0.5f;
            float tailLen = S * 0.66f;

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float d = headX - (x + 0.5f);
                    if (d < 0f || d > tailLen) continue;
                    float t = d / tailLen;
                    float w = Mathf.Lerp(4.6f, 0.5f, t);
                    float dy = Mathf.Abs(y + 0.5f - centerY);
                    if (dy > w) continue;
                    float a = Mathf.Pow(1f - t, 1.7f) * (1f - dy / w);
                    if (a <= 0.004f) continue;
                    Write(px, S, x, y,
                          Mathf.Lerp(1.00f, 1.00f, t),
                          Mathf.Lerp(0.98f, 0.72f, t),
                          Mathf.Lerp(0.90f, 0.40f, t),
                          a);
                }
            }

            // 亮头
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - headX, dy = y + 0.5f - centerY;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / (S * 0.075f);
                    if (r >= 1f) continue;
                    Write(px, S, x, y, 1f, 1f, 0.98f, Mathf.Pow(1f - r, 1.4f));
                }
            }
            return Build(px, S);
        }

        // ------------------------------------------------------------ 星点 --

        private static Sprite BuildDust()
        {
            const int S = DustSize;
            var px = new Color32[S * S];
            float m = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - m, dy = y + 0.5f - m;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / (m * 0.95f);
                    if (r >= 1f) continue;
                    Write(px, S, x, y, 1f, 0.96f, 0.90f, Mathf.Pow(1f - r, 2.2f));
                }
            }
            return Build(px, S);
        }

        // ---------------------------------------------------------- 工具 --

        /// <summary>平滑值噪声（两层 hash 插值），给云斑/絮状结构用。</summary>
        private static float Fbm(float pX, float pY, int pOctaves)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            for (int o = 0; o < pOctaves; o++)
            {
                sum += amp * ValueNoise(pX, pY);
                norm += amp;
                pX *= 2.03f;
                pY *= 2.03f;
                amp *= 0.55f;
            }
            return norm > 0f ? sum / norm : 0f;
        }

        private static float ValueNoise(float pX, float pY)
        {
            int xi = Mathf.FloorToInt(pX), yi = Mathf.FloorToInt(pY);
            float fx = pX - xi, fy = pY - yi;
            float u = fx * fx * (3f - 2f * fx);
            float v = fy * fy * (3f - 2f * fy);
            float a = Hash01(xi * 374761 + yi * 668265);
            float b = Hash01((xi + 1) * 374761 + yi * 668265);
            float c = Hash01(xi * 374761 + (yi + 1) * 668265);
            float d = Hash01((xi + 1) * 374761 + (yi + 1) * 668265);
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        private static float WrapPi(float pA)
        {
            const float tau = Mathf.PI * 2f;
            while (pA > Mathf.PI) pA -= tau;
            while (pA < -Mathf.PI) pA += tau;
            return pA;
        }

        private static void Write(Color32[] pPx, int pSize, int pX, int pY, float pR, float pG, float pB, float pA)
        {
            if (pX < 0 || pY < 0 || pX >= pSize || pY >= pSize) return;
            if (pA <= 0.004f) return;
            int i = pY * pSize + pX;
            if (pPx[i].a >= (byte)Mathf.Clamp(pA * 255f, 0f, 255f)) return;   // 已有更实的像素不覆盖
            pPx[i] = new Color32(
                (byte)Mathf.Clamp(pR * 255f, 0f, 255f),
                (byte)Mathf.Clamp(pG * 255f, 0f, 255f),
                (byte)Mathf.Clamp(pB * 255f, 0f, 255f),
                (byte)Mathf.Clamp(pA * 255f, 0f, 255f));
        }

        private static Sprite Build(Color32[] pPx, int pSize)
        {
            var tex = new Texture2D(pSize, pSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            tex.SetPixels32(pPx);
            tex.Apply(false, false);
            ArrayAdd(tex);
            return Sprite.Create(tex, new Rect(0, 0, pSize, pSize), new Vector2(0.5f, 0.5f),
                pSize, 0, SpriteMeshType.FullRect);
        }

        private static void ArrayAdd(Texture2D pTex)
        {
            var next = new Texture2D[_owned.Length + 1];
            System.Array.Copy(_owned, next, _owned.Length);
            next[_owned.Length] = pTex;
            _owned = next;
        }

        private static float Hash01(int pV)
        {
            unchecked
            {
                uint x = (uint)pV * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }

        /// <summary>确定性线性同余：同一 seed 在任何设备上烘焙出同一套星点。</summary>
        private sealed class Rng
        {
            private uint _s;
            internal Rng(uint pSeed) { _s = pSeed | 1u; }
            internal float Next()
            {
                unchecked
                {
                    _s = _s * 1664525u + 1013904223u;
                    return (_s >> 8) * (1f / 16777216f);
                }
            }
        }
    }
}
