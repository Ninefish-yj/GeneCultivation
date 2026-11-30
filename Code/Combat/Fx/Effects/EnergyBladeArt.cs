
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class EnergyBladeArt
    {
        private const int W = 32;
        private const int H = 64;
        private const int FRAMES = 6;

        private static Sprite[] _frames;

        private static readonly Color Core = new Color(1.00f, 1.00f, 1.00f);
        private static readonly Color Mid = new Color(0.55f, 0.95f, 1.00f);
        private static readonly Color Edge = new Color(0.20f, 0.60f, 1.00f);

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
            float pulse = 0.90f + 0.10f * Mathf.Sin(t * Mathf.PI * 2f);
            float tip = 0.86f + 0.10f * Mathf.Sin(t * Mathf.PI);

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
                float u = y / (float)(H - 1);
                float halfW = Mathf.Sin(Mathf.Pow(u, 0.75f) * Mathf.PI) * 0.34f * tip + 0.04f;
                float wPx = halfW * W;

                for (int x = 0; x < W; x++)
                {
                    float dx = Mathf.Abs(x - cx);

                    float core = Mathf.Clamp01(1f - dx / Mathf.Max(0.6f, wPx * 0.28f));
                    float body = Mathf.Clamp01(1f - dx / Mathf.Max(1f, wPx));
                    float glow = Mathf.Clamp01(1f - dx / Mathf.Max(2f, wPx * 1.9f));
                    glow *= glow * 0.55f;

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
