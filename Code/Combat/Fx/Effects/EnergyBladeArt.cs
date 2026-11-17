// ============================================================
// 文件: Code/Combat/Fx/EnergyBladeArt.cs
// 职责: 能量刃投射物的**程序化帧**（不依赖缺失的 effects/projectiles/ds_energy_blade 贴图）
// 形态: 细长刃形 + 白芯 + 青色辉光，6 帧轻微脉动/尖端收放
// 用法: VirtualWeaponSystem 在专属贴图帧加载失败时直接取这里，再不行才回退原版 arrow
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class EnergyBladeArt
    {
        private const int W = 32;
        private const int H = 64;
        private const int FRAMES = 6;

        private static Sprite[] _frames;

        // 色彩：白芯 → 青 → 蓝
        private static readonly Color Core = new Color(1.00f, 1.00f, 1.00f);
        private static readonly Color Mid = new Color(0.55f, 0.95f, 1.00f);
        private static readonly Color Edge = new Color(0.20f, 0.60f, 1.00f);

        /// <summary>取能量刃投射物帧（首次调用生成，之后复用）</summary>
        public static Sprite[] GetFrames()
        {
            if (_frames != null) return _frames;

            var list = new Sprite[FRAMES];
            for (int f = 0; f < FRAMES; f++)
            {
                list[f] = BuildFrame(f);
            }
            _frames = list;
            return _frames;
        }

        private static Sprite BuildFrame(int frame)
        {
            float t = FRAMES > 1 ? frame / (float)(FRAMES - 1) : 0f;
            float pulse = 0.90f + 0.10f * Mathf.Sin(t * Mathf.PI * 2f);      // 亮度脉动
            float tip = 0.86f + 0.10f * Mathf.Sin(t * Mathf.PI);             // 刃尖收放

            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[W * H];
            float cx = (W - 1) * 0.5f;

            for (int y = 0; y < H; y++)
            {
                float u = y / (float)(H - 1);                 // 0=尾部 1=刃尖
                // 刃身宽度：尾部窄、中后段最宽、尖端收成针
                float halfW = Mathf.Sin(Mathf.Pow(u, 0.75f) * Mathf.PI) * 0.34f * tip + 0.04f;
                float wPx = halfW * W;

                for (int x = 0; x < W; x++)
                {
                    float dx = Mathf.Abs(x - cx);

                    // 白芯：很窄
                    float core = Mathf.Clamp01(1f - dx / Mathf.Max(0.6f, wPx * 0.28f));
                    // 主体：青色
                    float body = Mathf.Clamp01(1f - dx / Mathf.Max(1f, wPx));
                    // 辉光：超出刃身一圈快速衰减
                    float glow = Mathf.Clamp01(1f - dx / Mathf.Max(2f, wPx * 1.9f));
                    glow *= glow * 0.55f;

                    // 纵向：尾部收束、尖端淡出
                    float tail = Mathf.Clamp01(u / 0.12f);
                    float head = Mathf.Clamp01((1f - u) / 0.10f);
                    float vMask = Mathf.Min(tail, head);

                    float a = Mathf.Clamp01((core + body * 0.85f + glow) * vMask * pulse);
                    if (a <= 0.004f) { px[y * W + x] = new Color32(255, 255, 255, 0); continue; }

                    Color c = Color.Lerp(Color.Lerp(Edge, Mid, body), Core, core);
                    px[y * W + x] = new Color32(
                        (byte)Mathf.Clamp(255f * c.r, 0f, 255f),
                        (byte)Mathf.Clamp(255f * c.g, 0f, 255f),
                        (byte)Mathf.Clamp(255f * c.b, 0f, 255f),
                        (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255f));
                }
            }

            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0f, 0f, W, H), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}
