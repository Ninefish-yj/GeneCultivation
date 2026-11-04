// ============================================================
// 基因原素 · 地面血脉纹路（v0.28.38）
// 每个原素一组"线稿花纹"，只画在地面层（Ground），不叠火焰/粒子，
// 避免挡住战斗主体与其它特效。
//   火=裂纹分叉  冰=六角雪花  雷=折线雷纹  木=藤蔓螺旋
//   土=方格网    金=刃形十字  水=三重波纹  风=弧线束
//   光=放射芒    暗=月牙链    空间=同心轨    灵=双螺旋
//   血=滴状脉络  机=齿轮齿
// 全部运行时程序化生成，无外部素材。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ElementSigilFx
    {
        private const int Size = 128;
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        private static Sprite Get(string pElement)
        {
            if (string.IsNullOrEmpty(pElement)) return null;
            Sprite sp;
            if (_cache.TryGetValue(pElement, out sp)) return sp;
            sp = Build(pElement);
            _cache[pElement] = sp;
            return sp;
        }

        private static Sprite Build(string pElement)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float a = Mathf.Clamp01(Alpha(pElement, x, y));
                    px[y * Size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private static float Alpha(string id, int x, int y)
        {
            const float C = (Size - 1) * 0.5f;
            const float R = (Size - 1) * 0.5f * 0.94f;
            float dx = x - C, dy = y - C;
            float d = Mathf.Sqrt(dx * dx + dy * dy) / R;
            float ang = Mathf.Atan2(dy, dx);
            float w = 0.012f;   // 线宽（归一化）

            switch (id)
            {
                case "fire":
                    {
                        // 放射裂纹 + 分叉
                        float a = 0f;
                        for (int i = 0; i < 6; i++)
                        {
                            float ba = i * Mathf.PI * 2f / 6f + 0.2f;
                            float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, ba * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                            if (da < w * 3f && d < 0.92f) a = Mathf.Max(a, 1f - d * 0.4f);
                        }
                        if (Mathf.Abs(d - 0.55f) < w) a = Mathf.Max(a, 0.7f);
                        return a;
                    }
                case "ice":
                    {
                        // 六角雪花 + 内六边形
                        float a = 0f;
                        for (int i = 0; i < 6; i++)
                        {
                            float ba = i * Mathf.PI / 3f;
                            float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, ba * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                            if (da < w * 2.4f && d < 0.9f) a = Mathf.Max(a, 0.9f);
                        }
                        if (Mathf.Abs(d - 0.72f) < w) a = Mathf.Max(a, 0.8f);
                        return a;
                    }
                case "thunder":
                    {
                        float a = 0f;
                        for (int i = 0; i < 4; i++)
                        {
                            float ba = i * Mathf.PI * 0.5f + 0.4f;
                            float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, ba * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                            if (da < w * 4f && d < 0.88f) a = Mathf.Max(a, Mathf.Abs(Mathf.Sin(d * 22f)) > 0.6f ? 1f : 0.25f);
                        }
                        if (Mathf.Abs(d - 0.80f) < w) a = Mathf.Max(a, 0.7f);
                        return a;
                    }
                case "wood":
                    {
                        // 双螺旋藤蔓
                        float a = 0f;
                        for (int s = 0; s < 2; s++)
                        {
                            if (d < 0.9f)
                            {
                                float expected = (d * 6.2f + s * Mathf.PI) % (Mathf.PI * 2f);
                                float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, expected * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                                if (da < w * 3f) a = Mathf.Max(a, 0.9f);
                            }
                        }
                        if (Mathf.Abs(d - 0.9f) < w) a = Mathf.Max(a, 0.6f);
                        return a;
                    }
                case "earth":
                    {
                        float a = 0f;
                        float gx = Mathf.Repeat(dx / R, 0.25f), gy = Mathf.Repeat(dy / R, 0.25f);
                        if (Mathf.Abs(gx) < w * 1.4f || Mathf.Abs(gy) < w * 1.4f) a = 0.7f;
                        if (Mathf.Abs(d - 0.88f) < w) a = Mathf.Max(a, 0.8f);
                        return a;
                    }
                case "metal":
                    {
                        float a = 0f;
                        for (int i = 0; i < 4; i++)
                        {
                            float ba = i * Mathf.PI * 0.5f;
                            float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, ba * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                            if (da < w * 2f && d < 0.85f) a = Mathf.Max(a, Mathf.Abs(Mathf.Sin(d * 9f)) > 0.5f ? 1f : 0.3f);
                        }
                        if (Mathf.Abs(d - 0.6f) < w) a = Mathf.Max(a, 0.8f);
                        return a;
                    }
                case "water":
                    {
                        float a = 0f;
                        for (int i = 0; i < 3; i++)
                        {
                            float rr = 0.35f + i * 0.24f;
                            if (Mathf.Abs(d - rr - 0.03f * Mathf.Sin(ang * 6f)) < w * 1.6f) a = 1f - i * 0.22f;
                        }
                        return a;
                    }
                case "wind":
                    {
                        float a = 0f;
                        for (int i = 0; i < 4; i++)
                        {
                            float rr = 0.3f + i * 0.18f;
                            float wob = rr + 0.04f * Mathf.Sin(ang * 5f + i);
                            if (Mathf.Abs(d - wob) < w * 1.5f && Mathf.Abs(Mathf.Sin(ang * 2f)) > 0.15f) a = 0.9f;
                        }
                        return a;
                    }
                case "light":
                    {
                        float a = 0f;
                        for (int i = 0; i < 12; i++)
                        {
                            float ba = i * Mathf.PI / 6f;
                            float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, ba * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                            if (da < w * 1.8f && d > 0.25f && d < 0.92f) a = Mathf.Max(a, 1f);
                        }
                        if (Mathf.Abs(d - 0.25f) < w) a = Mathf.Max(a, 0.9f);
                        return a;
                    }
                case "dark":
                    {
                        // 逆月牙链
                        float a = 0f;
                        for (int i = 0; i < 3; i++)
                        {
                            float ba = i * Mathf.PI * 2f / 3f;
                            float cx = C + Mathf.Cos(ba) * R * 0.5f, cy = C + Mathf.Sin(ba) * R * 0.5f;
                            float dcx = x - cx, dcy = y - cy;
                            float dd = Mathf.Sqrt(dcx * dcx + dcy * dcy) / (R * 0.26f);
                            if (Mathf.Abs(dd - 1f) < 0.12f && dcx * Mathf.Cos(ba) + dcy * Mathf.Sin(ba) < 0f) a = 0.9f;
                        }
                        return a;
                    }
                case "space":
                    {
                        float a = 0f;
                        if (Mathf.Abs(d - 0.9f) < w) a = 0.9f;
                        if (Mathf.Abs(d - 0.62f) < w * 0.9f) a = 0.75f;
                        if (Mathf.Abs(d - 0.34f) < w * 0.8f) a = 0.6f;
                        if (d < w * 2f) a = 1f;
                        return a;
                    }
                case "spirit":
                    {
                        float a = 0f;
                        for (int s = 0; s < 2; s++)
                        {
                            float expected = (d * 5.2f + s * Mathf.PI) % (Mathf.PI * 2f);
                            float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, expected * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                            if (da < w * 2.6f && d < 0.85f) a = 0.85f;
                        }
                        return a;
                    }
                case "blood":
                    {
                        float a = 0f;
                        for (int i = 0; i < 5; i++)
                        {
                            float ba = i * Mathf.PI * 2f / 5f + 0.3f;
                            float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, ba * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                            if (da < w * 2.2f && d < 0.75f) a = Mathf.Max(a, 1f - d * 0.6f);
                            // 滴状端点
                            float ex = C + Mathf.Cos(ba) * R * 0.75f, ey = C + Mathf.Sin(ba) * R * 0.75f;
                            float dex = x - ex, dey = y - ey;
                            if (Mathf.Sqrt(dex * dex + dey * dey) < R * 0.045f) a = 1f;
                        }
                        return a;
                    }
                case "machine":
                    {
                        // 齿轮齿
                        float a = 0f;
                        float teeth = 16f;
                        float k = (ang + Mathf.PI) / (Mathf.PI * 2f) * teeth;
                        float kf = k - Mathf.Floor(k);
                        float outer = 0.86f + (kf < 0.5f ? 0.05f : 0f);
                        if (Mathf.Abs(d - outer) < w * 1.6f) a = 0.95f;
                        if (Mathf.Abs(d - 0.66f) < w) a = 0.8f;
                        if (d < w * 2f) a = 1f;
                        return a;
                    }
                default:
                    {
                        if (Mathf.Abs(d - 0.85f) < w * 1.5f) return 0.7f;
                        return 0f;
                    }
            }
        }

        /// <summary>v0.28.47：无原素时的阶位纹路（1~13 各不同）</summary>
        private static string TierSigilId(int pTier)
        {
            switch (Mathf.Clamp(pTier, 1, 13))
            {
                case 1: return "space";
                case 2: return "wind";
                case 3: return "earth";
                case 4: return "water";
                case 5: return "wood";
                case 6: return "ice";
                case 7: return "metal";
                case 8: return "thunder";
                case 9: return "spirit";
                case 10: return "dark";
                case 11: return "light";
                case 12: return "machine";
                default: return "blood";
            }
        }
        /// <summary>在地面淡入一圈原素血脉纹路（不叠火焰，不挡其它特效）</summary>
        public static void Show(Vector2 pPos, string pElement, Color pColor, int pTier, float pLife = 0.9f)
        {
            try
            {
                // v0.28.47：允许无原素——按阶位取不同纹路（13 阶 13 种底纹）
                if (string.IsNullOrEmpty(pElement)) pElement = TierSigilId(pTier);
                if (!CombatFxCore.OnScreen(pPos, 0.8f)) return;
                Sprite sp = Get(pElement);
                if (sp == null) return;
                int t = Mathf.Clamp(pTier, 1, 13);
                float scale = 1.8f + t * 0.10f;
                var p = FxEase.SpawnFadeIn(sp, pPos, 1f / Size, pLife, FxLayer.Ground, 8,
                    new Color(pColor.r, pColor.g, pColor.b, 0.55f), scale * 0.92f, scale);
                if (p != null) p.Spin = 6f;
            }
            catch (System.Exception) { }
        }
    }
}