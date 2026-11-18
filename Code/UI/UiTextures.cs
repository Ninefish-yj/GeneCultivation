// ============================================================
// 文件: Code/UI/UiTextures.cs
// 职责: 纯色/圆角/圆形的程序化 Texture2D 工厂（白色，由 GUI.color 染色）。
// ============================================================

using UnityEngine;

namespace Code.UI
{
    public static class UiTextures
    {
public static Texture2D Solid(int width, int height, Color color)
        {
            Texture2D tex = new Texture2D(width, height);
            Color[] pixels = new Color[width * height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

public static Texture2D RoundedRect(int w, int h, float radiusFrac, Color color)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float radius = Mathf.Max(1f, Mathf.Min(w, h) * radiusFrac);
            Color[] px = new Color[w * h];
            float innerW = w / 2f - radius, innerH = h / 2f - radius;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float cx = x + 0.5f - w / 2f;
                    float cy = y + 0.5f - h / 2f;
                    float dx = Mathf.Max(Mathf.Abs(cx) - innerW, 0f);
                    float dy = Mathf.Max(Mathf.Abs(cy) - innerH, 0f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    px[y * w + x] = new Color(color.r, color.g, color.b, color.a * alpha);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

public static Texture2D Circle(int size, Color color)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = size / 2f;
            Color[] px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - r) * (x + 0.5f - r) + (y + 0.5f - r) * (y + 0.5f - r));
                    float alpha = Mathf.Clamp01(r - d + 0.5f);
                    px[y * size + x] = new Color(color.r, color.g, color.b, color.a * alpha);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }
    }
}
