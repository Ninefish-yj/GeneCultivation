using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>虚空裂隙程序化帧集：破开、常驻循环、收拢三段共用一套运行时贴图。</summary>
    internal sealed class RiftCrackFrameSet
    {
        internal Sprite[] Open;
        internal Sprite[] Hold;
        internal Sprite[] Close;
        internal float OpenFps;
        internal float HoldFps;
        internal float CloseFps;
        internal float PixelsPerUnit;
    }

    /// <summary>
    /// 把 <see cref="RiftCrackPainter"/> 的像素缓冲封装成 Unity Sprite：首次取用时烘焙三段帧并缓存，
    /// 之后所有虚空裂隙共用同一批贴图；不读取 GameResources 帧书。
    /// </summary>
    internal static class RiftCrackFrames
    {
        private const int OpenFrameCount = 12;
        private const int HoldFrameCount = 8;
        private const int CloseFrameCount = 12;
        private const float OpenFps = 24f;
        private const float HoldFps = 8f;
        private const float CloseFps = 16f;
        private const float PixelsPerUnit = 64f;
        private const float OpenSeconds = 0.5f;
        private const float CloseSeconds = 0.75f;

        private static RiftCrackFrameSet _cached;
        private static readonly List<Texture2D> Textures = new List<Texture2D>();
        private static readonly List<Sprite> Sprites = new List<Sprite>();

        internal static RiftCrackFrameSet Get()
        {
            if (_cached != null) return _cached;

            var set = new RiftCrackFrameSet
            {
                Open = new Sprite[OpenFrameCount],
                Hold = new Sprite[HoldFrameCount],
                Close = new Sprite[CloseFrameCount],
                OpenFps = OpenFps,
                HoldFps = HoldFps,
                CloseFps = CloseFps,
                PixelsPerUnit = PixelsPerUnit
            };

            for (int i = 0; i < OpenFrameCount; i++)
            {
                float k = (i + 1) / (float)OpenFrameCount;
                float open = EaseOut(k);
                float alpha = Smooth(Mathf.Clamp01(k / 0.35f));
                float t = 10.85f + OpenSeconds * k;
                set.Open[i] = Bake("rift_open_" + i, t, open, alpha);
            }

            for (int i = 0; i < HoldFrameCount; i++)
            {
                float t = 11.4f + i / HoldFps;
                set.Hold[i] = Bake("rift_hold_" + i, t, 1f, 1f);
            }

            for (int i = 0; i < CloseFrameCount; i++)
            {
                float k = i / (float)(CloseFrameCount - 1);
                float open = 1f - k * k * k;
                float alpha = 1f - k;
                float t = 13.5f + CloseSeconds * k;
                set.Close[i] = Bake("rift_close_" + i, t, open, alpha);
            }

            _cached = set;
            return set;
        }

        private static Sprite Bake(string pName, float t, float open, float alpha)
        {
            byte[] rgba = new byte[RiftCrackPainter.PixelBytes];
            RiftCrackPainter.Render(rgba, t, open, alpha);

            int w = RiftCrackPainter.Width;
            int h = RiftCrackPainter.Height;
            Color32[] pixels = new Color32[w * h];
            for (int row = 0; row < h; row++)
            {
                int srcRow = row * w * 4;
                int dstRow = (h - 1 - row) * w;
                for (int x = 0; x < w; x++)
                {
                    int s = srcRow + x * 4;
                    pixels[dstRow + x] = new Color32(rgba[s], rgba[s + 1], rgba[s + 2], rgba[s + 3]);
                }
            }

            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = pName,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            Textures.Add(tex);

            Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f),
                PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = pName;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            Sprites.Add(sprite);
            return sprite;
        }

        private static float EaseOut(float u)
        {
            u = Mathf.Clamp01(u);
            float inv = 1f - u;
            return 1f - inv * inv * inv;
        }

        private static float Smooth(float u)
        {
            return u * u * (3f - 2f * u);
        }
    }
}
