// ============================================================
// 程序化特效图元库（v0.19.12）
// 参考 unit_gifs 自生成路线：战斗特效全部程序化自生成，不依赖原版素材拼凑。
// 每个主标签有符合大众认知意象的专属图元（火=火苗/冰=冰晶/毒=毒滴/血=血滴/治疗=心…），
// 帧尺寸 64×64 对齐原版特效帧（effects/projectiles），PPU 100（世界宽由 Style 缩放控制）。
// 单一职责：只产白底 alpha Sprite（染色交给 AbilityFx 的标签基准色×id 哈希派生），
// 与 CombatFxArt（核心基元）分离，避免单文件膨胀。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>程序化标签意象图元：白底 Sprite，运行时懒生成缓存。</summary>
    public static class CombatFxGlyphs
    {
        public const int SIZE = 64;

        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string glyphId)
        {
            if (Cache.TryGetValue(glyphId, out var sp)) return sp;
            var fn = Resolve(glyphId);
            if (fn == null) return null;
            // v0.25.99 战神级图案用 128px 大图元（12 芒星/符文环等细节在 64px 会糊）
            bool big = glyphId == "art_glyph_wararray" || glyphId == "art_glyph_starburst" || glyphId == "art_glyph_impactrift";
            sp = big ? MakeEx(fn, 128) : Make(fn);
            Cache[glyphId] = sp;
            return sp;
        }

        private static Func<int, int, float> Resolve(string id)
        {
            switch (id)
            {
                case "art_glyph_fire":       return G_Fire;
                case "art_glyph_ice":        return G_Snowflake;
                case "art_glyph_poison":     return G_Poison;
                case "art_glyph_blood":      return G_Blood;
                case "art_glyph_heart":      return G_Heart;
                case "art_glyph_shield":     return G_Shield;
                case "art_glyph_star":       return G_Star;
                case "art_glyph_scythe":     return G_Scythe;
                case "art_glyph_moon":       return G_Moon;
                case "art_glyph_eye":        return G_Eye;
                case "art_glyph_vine":       return G_Vine;
                case "art_glyph_bone":       return G_Bone;
                case "art_glyph_magnet":     return G_Magnet;
                case "art_glyph_claw":       return G_Claw;
                case "art_glyph_cross":      return G_Cross;
                case "art_glyph_ghost":      return G_Ghost;
                case "art_glyph_rings":      return G_Rings;
                case "art_glyph_hourglass":  return G_Hourglass;
                case "art_glyph_lightning":  return G_Thunder;
                case "art_glyph_water":      return G_Water;
                case "art_glyph_wind":       return G_Wind;
                case "art_glyph_earth":      return G_Earth;
                case "art_glyph_metal":      return G_Metal;
                case "art_glyph_holy":       return G_Light;
                case "art_glyph_shadow":     return G_Shadow;
                case "art_glyph_impact":     return G_Impact;
                case "art_glyph_pulse":      return G_Pulse;
                // v0.25.99 战神级程序化图案（华丽大场面）
                case "art_glyph_wararray":   return G_WarArray(SIZE);    // 11 阶：十二芒星+内环+16 符文点
                case "art_glyph_wararray_12": return G_WarArray2(SIZE);  // 12 阶：双环+六芒星+符文带
                case "art_glyph_wararray_13": return G_WarArray3(SIZE);  // 13 阶：十六芒+三环+辐条+核心菱
                case "art_glyph_starburst":  return G_StarBurst(SIZE);   // 八芒闪电+双环
                case "art_glyph_impactrift": return G_ImpactRift(SIZE);  // 爆心+三冲击环+裂纹
            case "art_glyph_hexseal": return G_HexSeal(SIZE);       // v0.35.5: hex seal for deep awakening
            case "art_glyph_spacetear": return G_SpaceTear(SIZE);    // v0.33.1：空间撕裂（纵向锯齿缝 + 内黑外辉 + 碎屑内吸）
                default:                     return null;
            }
        }

        /// <summary>按像素 alpha 生成白底精灵（PPU 100：世界宽 = size 由 Style 控制）。</summary>
        private static Sprite Make(Func<int, int, float> alpha)
        {
            var tex = new Texture2D(SIZE, SIZE, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear
            };
            Color32[] px = new Color32[SIZE * SIZE];
            for (int y = 0; y < SIZE; y++)
            {
                for (int x = 0; x < SIZE; x++)
                {
                    float a = Mathf.Clamp01(alpha(x, y));
                    px[y * SIZE + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0f, 0f, SIZE, SIZE), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        // ---------------------------------------------------------- 基元 --

        private static float Dist(float x, float y, float cx, float cy)
            => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));

        private static float RingAlpha(float d, float r, float inner, float outer)
        {
            float lo = r * inner, hi = r * outer;
            if (d < lo || d > hi) return 0f;
            if (d < lo + 1f) return d - lo;
            if (d > hi - 1f) return hi - d;
            return 1f;
        }

        private static float DotAlpha(float d, float r)
            => Mathf.Clamp01(r - d);

        private static float BarAlpha(float ux, float half)
            => Mathf.Clamp01(half + 0.5f - Mathf.Abs(ux));

        // ---------------------------------------------------------- 意象图元 --

        /// <summary>火：外焰环 + 内核，意象=燃烧。</summary>
        private static float G_Fire(int x, int y)
        {
            float d = Dist(x, y, 32f, 34f);
            float a = RingAlpha(d, 24f, 0.42f, 0.56f) * 0.85f;
            a = Mathf.Max(a, DotAlpha(Dist(x, y, 32f, 30f), 7f) * 0.95f);
            return a;
        }

        /// <summary>冰晶：六角雪花（三线+端点叉），意象=霜冻。</summary>
        private static float G_Snowflake(int x, int y)
        {
            float a = 0f;
            for (int i = 0; i < 3; i++)
            {
                float ang = i * Mathf.PI / 3f;
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                float dx = (x - 32f) * ca + (y - 32f) * sa;
                float dy = -(x - 32f) * sa + (y - 32f) * ca;
                a = Mathf.Max(a, BarAlpha(dy, 0.7f) * Mathf.Clamp01(1f - Mathf.Abs(dx) / 20f));
                if (Mathf.Abs(dx - 13f) < 6f)
                    a = Mathf.Max(a, BarAlpha(dy + 2f, 0.5f) * 0.6f * Mathf.Clamp01(1f - Mathf.Abs(dx - 13f) / 6f));
            }
            return a;
        }

        /// <summary>毒：毒滴 + 气泡，意象=毒液。</summary>
        private static float G_Poison(int x, int y)
        {
            float a = DotAlpha(Dist(x, y, 36f, 36f), 8f) * 0.9f;
            a = Mathf.Max(a, RingAlpha(Dist(x, y, 25f, 26f), 5f, 0.4f, 0.85f) * 0.8f);
            a = Mathf.Max(a, RingAlpha(Dist(x, y, 43f, 26f), 3.5f, 0.3f, 0.85f) * 0.6f);
            return a;
        }

        /// <summary>血：血滴（尖滴形），意象=嗜血。</summary>
        private static float G_Blood(int x, int y)
        {
            float a = 0f;
            float dx = Mathf.Abs(x - 32f), dy = y - 36f;
            if (dy > 0f && Mathf.Abs(dx) <= 9f - dy * 0.35f) a = 1f;      // 下尖
            if (Dist(x, y, 32f, 26f) <= 8f) a = 1f;                       // 上圆
            return a;
        }

        /// <summary>心：双圆 + 尖底，意象=治疗/再生。</summary>
        private static float G_Heart(int x, int y)
        {
            float a = 0f;
            if (Dist(x, y, 27f, 27f) <= 7f) a = 1f;
            if (Dist(x, y, 37f, 27f) <= 7f) a = 1f;
            float dx = x - 32f, dy = y - 40f;
            if (dy > 0f && Mathf.Abs(dx) <= 12f - dy * 0.45f) a = 1f;
            return a;
        }

        /// <summary>盾：上圆下尖盾形，意象=护盾/元素抗性。</summary>
        private static float G_Shield(int x, int y)
        {
            float a = 0f;
            if (Dist(x, y, 32f, 27f) <= 13f) a = 1f;
            float dx = Mathf.Abs(x - 32f), dy = y - 38f;
            if (dy >= 0f && Mathf.Abs(dx) <= 13f - dy * 0.6f) a = 1f;
            if (a > 0f && Dist(x, y, 32f, 27f) <= 6f) a = 0.55f;          // 内纹
            return a;
        }

        /// <summary>星：五角星，意象=暴击/多重。</summary>
        private static float G_Star(int x, int y)
        {
            float d = Dist(x, y, 32f, 32f);
            if (d > 24f) return 0f;
            float theta = Mathf.Atan2(y - 32f, x - 32f) + Mathf.PI / 2f;
            float sector = theta % (Mathf.PI * 2f / 5f);
            if (sector > Mathf.PI / 5f) sector -= Mathf.PI * 2f / 5f;
            if (sector < -Mathf.PI / 5f) sector += Mathf.PI * 2f / 5f;
            float rad = 24f * (0.62f + 0.38f * (1f - Mathf.Abs(sector) / (Mathf.PI / 5f)));
            return d <= rad ? 1f : 0f;
        }

        /// <summary>镰刀：弧刃 + 柄，意象=致死/斩杀。</summary>
        private static float G_Scythe(int x, int y)
        {
            float a = RingAlpha(Dist(x, y, 44f, 30f), 18f, 0.55f, 0.75f) * 0.9f;
            float dx = x - 46f, dy = y - 52f;
            if (Mathf.Abs(dx) <= 1.2f && dy >= -16f && dy <= 0f) a = 1f;
            return a;
        }

        /// <summary>月牙：弯月，意象=睡眠。</summary>
        private static float G_Moon(int x, int y)
        {
            float a = RingAlpha(Dist(x, y, 34f, 32f), 16f, 0.45f, 0.62f) * 0.9f;
            if (Dist(x, y, 30f, 32f) <= 12f) a = 0f;
            return a;
        }

        /// <summary>眼：圆环+瞳，意象=灵魂/凝视。</summary>
        private static float G_Eye(int x, int y)
        {
            float a = RingAlpha(Dist(x, y, 32f, 32f), 13f, 0.45f, 0.85f) * 0.9f;
            a = Mathf.Max(a, DotAlpha(Dist(x, y, 32f, 32f), 4f) * 1f);
            return a;
        }

        /// <summary>藤蔓：三波浪线，意象=束缚/缠绕。</summary>
        private static float G_Vine(int x, int y)
        {
            float a = 0f;
            for (int i = 0; i < 3; i++)
            {
                float baseY = 22f + i * 8f;
                if (Mathf.Abs(y - (baseY + Mathf.Sin(x * 0.15f + i * 2f) * 3f)) <= 3f)
                    a = Mathf.Max(a, 0.9f);
            }
            return a;
        }

        /// <summary>骨：竖骨+两端结节，意象=衰老/虚弱。</summary>
        private static float G_Bone(int x, int y)
        {
            float a = 0f;
            if (Mathf.Abs(x - 32f) <= 2f && Mathf.Abs(y - 32f) <= 16f) a = 1f;
            if (Dist(x, y, 27f, 19f) <= 5f) a = 1f;
            if (Dist(x, y, 37f, 19f) <= 5f) a = 1f;
            if (Dist(x, y, 27f, 45f) <= 5f) a = 1f;
            if (Dist(x, y, 37f, 45f) <= 5f) a = 1f;
            return a;
        }

        /// <summary>U 磁铁，意象=磁力。</summary>
        private static float G_Magnet(int x, int y)
        {
            float a = 0f;
            float dx = Mathf.Abs(x - 32f), dy = y - 32f;
            if (dx <= 5f && dy >= 0f && dy <= 18f) a = 1f;
            if (dx <= 14f && dy >= -8f && dy <= 0f) a = 1f;
            if (Dist(x, y, 32f, 14f) <= 5f) a = 1f;
            return a;
        }

        /// <summary>爪印：三爪弧，意象=召唤兽。</summary>
        private static float G_Claw(int x, int y)
        {
            float a = 0f;
            for (int i = -1; i <= 1; i++)
            {
                float cx = 30f + i * 10f;
                if (Dist(x, y, cx, 36f) <= 6f && y >= 34f) a = 1f;
            }
            return a;
        }

        /// <summary>十字：净化光十字。</summary>
        private static float G_Cross(int x, int y)
        {
            float a = 0f;
            if (Mathf.Abs(x - 32f) <= 2.5f && Mathf.Abs(y - 32f) <= 13f) a = 1f;
            if (Mathf.Abs(y - 32f) <= 2.5f && Mathf.Abs(x - 32f) <= 13f) a = 1f;
            return a;
        }

        /// <summary>虚影：环+内影，意象=闪避/隐身/幻象/分身/瞬移。</summary>
        private static float G_Ghost(int x, int y)
        {
            float a = RingAlpha(Dist(x, y, 32f, 32f), 18f, 0.55f, 0.72f) * 0.8f;
            a = Mathf.Max(a, DotAlpha(Dist(x, y, 32f, 32f), 5f) * 0.6f);
            return a;
        }

        /// <summary>冲击环：双环，意象=溅射/声波/震动/击退/重力/念力。</summary>
        private static float G_Rings(int x, int y)
        {
            float d = Dist(x, y, 32f, 32f);
            float a = RingAlpha(d, 24f, 0.55f, 0.66f) * 0.9f;
            a = Mathf.Max(a, RingAlpha(d, 24f, 0.82f, 0.90f) * 0.65f);
            return a;
        }

        /// <summary>沙漏：上下锥+束腰，意象=时缓。</summary>
        private static float G_Hourglass(int x, int y)
        {
            float a = 0f;
            float dx = Mathf.Abs(x - 32f);
            if (Mathf.Abs(y - 32f) <= 20f && dx <= 12f - (Mathf.Abs(y - 32f)) * 0.18f) a = 0.85f;
            return a;
        }

        /// <summary>闪电：Z 折线，意象=雷/麻痹。</summary>
        private static float G_Thunder(int x, int y)
        {
            float a = 0f;
            float[][] seg = {
                new float[]{ 40f, 22f, 26f, 34f },
                new float[]{ 26f, 34f, 40f, 40f },
                new float[]{ 40f, 40f, 24f, 52f },
            };
            foreach (var s in seg)
                a = Mathf.Max(a, SegmentAlpha(x, y, s[0], s[1], s[2], s[3], 2.2f));
            return a;
        }

        /// <summary>水：波纹+水滴，意象=水。</summary>
        private static float G_Water(int x, int y)
        {
            float d = Dist(x, y, 32f, 32f);
            float a = RingAlpha(d, 26f, 0.55f, 0.62f) * 0.9f;
            a = Mathf.Max(a, RingAlpha(d, 26f, 0.78f, 0.85f) * 0.7f);
            float dx = x - 32f, dy = y - 32f;
            if (dy > 0f && d <= 9f && Mathf.Abs(dx) <= 6f - dy * 0.5f) a = Mathf.Max(a, 0.95f);
            return a;
        }

        /// <summary>风：三斜刃，意象=风刃。</summary>
        private static float G_Wind(int x, int y)
        {
            float a = 0f;
            for (int i = -1; i <= 1; i++)
            {
                float ang = i * 0.5f;
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                float dx = (x - 32f) * ca + (y - 32f) * sa;
                float dy = -(x - 32f) * sa + (y - 32f) * ca;
                a = Mathf.Max(a, BarAlpha(dy, 1.2f) * Mathf.Clamp01(1f - Mathf.Abs(dx) / 24f));
            }
            return a;
        }

        /// <summary>土：菱形土块+裂纹，意象=土/石化。</summary>
        private static float G_Earth(int x, int y)
        {
            float dx = Mathf.Abs(x - 32f), dy = Mathf.Abs(y - 32f);
            float a = Mathf.Clamp01(1f - (dx + dy) / 21f) * 0.95f;
            a = Mathf.Max(a, BarAlpha(x - 30f, 0.5f) * Mathf.Clamp01(1f - Mathf.Abs(y - 34f) / 12f) * 0.8f);
            return a;
        }

        /// <summary>金：斜刃条，意象=金属刃/破甲。</summary>
        private static float G_Metal(int x, int y)
        {
            float dx = x - 32f, dy = y - 32f;
            float ux = (dx - dy) * 0.7071f;
            float uy = (dx + dy) * 0.7071f;
            float a = BarAlpha(uy, 2.2f) * Mathf.Clamp01(1f - Mathf.Abs(ux) / 24f);
            a = Mathf.Max(a, BarAlpha(uy + 6f, 1.0f) * Mathf.Clamp01(1f - Mathf.Abs(ux - 8f) / 14f) * 0.7f);
            return a;
        }

        /// <summary>圣光：光芒星+中心圆，意象=光明。</summary>
        private static float G_Light(int x, int y)
        {
            float d = Dist(x, y, 32f, 32f);
            float a = Mathf.Max(DotAlpha(d, 7f), RingAlpha(d, 14f, 0.55f, 0.68f) * 0.6f);
            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                float dx = (x - 32f) * ca + (y - 32f) * sa;
                float dy = -(x - 32f) * sa + (y - 32f) * ca;
                a = Mathf.Max(a, BarAlpha(dy, 0.9f) * Mathf.Clamp01(1f - Mathf.Abs(dx - 17f) / 9f) * 0.85f);
            }
            return a;
        }

        /// <summary>暗影：弧+拖尾+眼，意象=暗影/诅咒。</summary>
        private static float G_Shadow(int x, int y)
        {
            float a = RingAlpha(Dist(x, y, 32f, 36f), 24f, 0.60f, 0.68f) * 0.8f;
            a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(x - 32f) / 16f) * Mathf.Clamp01(1f - (y - 40f) / 14f) * 0.5f);
            a = Mathf.Max(a, DotAlpha(Dist(x, y, 32f, 32f), 6f) * 0.9f);
            return a;
        }

        /// <summary>命中闪光：实心圆+外晕，意象=普通打击。</summary>
        private static float G_Impact(int x, int y)
        {
            float d = Dist(x, y, 32f, 32f);
            float a = DotAlpha(d, 6f);
            a = Mathf.Max(a, RingAlpha(d, 16f, 0.35f, 0.5f) * 0.5f);
            return a;
        }

        /// <summary>脉冲：呼吸圆环，意象=领域/威压。</summary>
        private static float G_Pulse(int x, int y)
        {
            float d = Dist(x, y, 32f, 32f);
            float a = RingAlpha(d, 28f, 0.55f, 0.66f) * 0.8f;
            a = Mathf.Max(a, RingAlpha(d, 28f, 0.85f, 0.92f) * 0.5f);
            return a;
        }

        // ---------------------------------------------------------- 工具 --

        private static float SegmentAlpha(int x, int y, float x1, float y1, float x2, float y2, float w)
        {
            float dx = x2 - x1, dy = y2 - y1;
            float len2 = dx * dx + dy * dy;
            if (len2 < 0.001f) return 0f;
            float t = ((x - x1) * dx + (y - y1) * dy) / len2;
            t = Mathf.Clamp01(t);
            float px = x1 + t * dx, py = y1 + t * dy;
            return Mathf.Clamp01(w + 0.5f - Dist(x, y, px, py));
        }

        // ---------------------------------------------------------- v0.25.99 战神级图案 --

        private static Sprite MakeEx(Func<int, int, float> alpha, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear
            };
            Color32[] px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float a = Mathf.Clamp01(alpha(x, y));
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>战神法阵：十二芒星 + 符文环 + 火焰纹（华丽主图案，金红染色）。</summary>
        private static Func<int, int, float> G_WarArray(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.94f) return 0f;
                float theta = Mathf.Atan2(dy, dx);
                float a = 0f;
                // 1) 核心实心
                a = Mathf.Max(a, Mathf.Clamp01(R * 0.16f + 1f - d) * 0.9f);
                // 2) 十二芒星（12 扇区尖角，中心 0.72R → 边界 0.46R）
                float sec = theta % (Mathf.PI * 2f / 12f);
                if (sec > Mathf.PI / 12f) sec -= Mathf.PI * 2f / 12f;
                if (sec < -Mathf.PI / 12f) sec += Mathf.PI * 2f / 12f;
                float t12 = Mathf.Abs(sec) / (Mathf.PI / 12f);
                float rad = R * (0.72f * (1f - 0.36f * t12));
                if (d <= rad) a = Mathf.Max(a, 0.85f);
                if (Mathf.Abs(d - rad) < 1.4f) a = Mathf.Max(a, 1f);      // 星缘高亮
                // 3) 符文点（v0.28.31：去掉最外层 0.87R 圆环，只留内环 + 16 符文菱形）
                if (Mathf.Abs(d - 0.80f * R) < 1.2f) a = Mathf.Max(a, 0.7f);
                float sec16 = theta % (Mathf.PI * 2f / 16f);
                if (sec16 > Mathf.PI / 16f) sec16 -= Mathf.PI * 2f / 16f;
                if (sec16 < -Mathf.PI / 16f) sec16 += Mathf.PI * 2f / 16f;
                float rm = 0.835f * R;
                float dm = Mathf.Sqrt((d - rm) * (d - rm) + (sec16 * rm) * (sec16 * rm));
                if (dm < 3.2f) a = Mathf.Max(a, 1f);                      // 符文菱形
                // 4) 火焰纹（0.30R，8 波正弦扰动波浪环）
                float wob = 0.30f * R + Mathf.Sin(theta * 8f) * 0.06f * R;
                if (Mathf.Abs(d - wob) < 1.8f) a = Mathf.Max(a, 0.95f);
                return a;
            };
        }

        /// <summary>v0.28.40：12 阶法阵——双环 + 六芒星 + 18 段符文带（花纹与 11 阶明显不同）</summary>
        private static Func<int, int, float> G_WarArray2(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.95f) return 0f;
                float th = Mathf.Atan2(dy, dx);
                float a = 0f;
                // 双外环
                if (Mathf.Abs(d - 0.90f * R) < 1.3f) a = Mathf.Max(a, 0.95f);
                if (Mathf.Abs(d - 0.84f * R) < 1.0f) a = Mathf.Max(a, 0.70f);
                // 18 段符文带（长短交替）
                float seg = Mathf.PI * 2f / 18f;
                float k = (th + Mathf.PI) / seg;
                int idx = Mathf.FloorToInt(k);
                float kf = k - idx;
                if (d > 0.72f * R && d < 0.84f * R)
                {
                    float half = (idx % 3 == 0) ? 0.42f : 0.24f;
                    if (Mathf.Abs(kf - 0.5f) < half) a = Mathf.Max(a, 0.85f);
                }
                // 六芒星（正反三角，细线）
                float R6 = 0.52f * R;
                for (int tri = 0; tri < 2; tri++)
                {
                    float off = tri == 0 ? 0f : Mathf.PI / 3f;
                    for (int i = 0; i < 3; i++)
                    {
                        float a1 = off + i * Mathf.PI * 2f / 3f, a2 = off + (i + 1) * Mathf.PI * 2f / 3f;
                        float x1 = c + Mathf.Cos(a1) * R6, y1 = c + Mathf.Sin(a1) * R6;
                        float x2 = c + Mathf.Cos(a2) * R6, y2 = c + Mathf.Sin(a2) * R6;
                        a = Mathf.Max(a, SegmentAlpha(x, y, x1, y1, x2, y2, 1.0f));
                    }
                }
                // 核心细环
                if (Mathf.Abs(d - 0.16f * R) < 1.0f) a = Mathf.Max(a, 0.8f);
                return a;
            };
        }

        /// <summary>v0.28.40：13 阶法阵——十六芒 + 三环 + 12 条辐条 + 核心菱（最华丽的一档）</summary>
        private static Func<int, int, float> G_WarArray3(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.96f) return 0f;
                float th = Mathf.Atan2(dy, dx);
                float a = 0f;
                // 三环
                if (Mathf.Abs(d - 0.93f * R) < 1.4f) a = Mathf.Max(a, 1f);
                if (Mathf.Abs(d - 0.86f * R) < 1.0f) a = Mathf.Max(a, 0.75f);
                if (Mathf.Abs(d - 0.74f * R) < 1.0f) a = Mathf.Max(a, 0.60f);
                // 16 芒（尖角放射，0.30R~0.74R）
                float step16 = Mathf.PI * 2f / 16f;
                float k16 = (th + Mathf.PI) / step16;
                float f16 = Mathf.Abs(k16 - Mathf.Floor(k16) - 0.5f) * 2f;    // 0 中心 → 1 边
                float rayR = Mathf.Lerp(0.74f, 0.44f, f16) * R;
                if (d <= rayR) a = Mathf.Max(a, 0.55f);
                if (Mathf.Abs(d - rayR) < 1.2f) a = Mathf.Max(a, 0.95f);
                // 12 条辐条（环外短刺）
                float step12 = Mathf.PI * 2f / 12f;
                float k12 = (th + Mathf.PI) / step12;
                float f12 = Mathf.Abs(k12 - Mathf.Floor(k12) - 0.5f) * 2f;
                if (d > 0.74f * R && d < 0.93f * R && f12 > 0.86f) a = Mathf.Max(a, 0.9f);
                // 核心菱形
                float diamond = Mathf.Abs(dx) + Mathf.Abs(dy);
                if (Mathf.Abs(diamond - 0.13f * R) < 1.2f) a = Mathf.Max(a, 0.95f);
                if (d < 0.022f * R) a = Mathf.Max(a, 1f);
                return a;
            };
        }
        /// <summary>星爆：核心 + 八道闪电折线 + 双扩散环 + 光点（登神/10 阶+光柱）。</summary>
        private static Func<int, int, float> G_StarBurst(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.95f) return 0f;
                float theta = Mathf.Atan2(dy, dx);
                float a = 0f;
                a = Mathf.Max(a, Mathf.Clamp01(R * 0.16f + 1f - d) * 1f); // 核心
                if (Mathf.Abs(d - 0.45f * R) < 1.4f) a = Mathf.Max(a, 0.85f);
                if (Mathf.Abs(d - 0.62f * R) < 1.2f) a = Mathf.Max(a, 0.65f);
                for (int i = 0; i < 8; i++)                              // 八道闪电折线
                {
                    float a0 = i * Mathf.PI * 2f / 8f + Mathf.PI / 8f;
                    float mid = R * 0.55f, off = (i % 2 == 0 ? 1f : -1f) * R * 0.09f;
                    float x1 = c + Mathf.Cos(a0) * R * 0.16f, y1 = c + Mathf.Sin(a0) * R * 0.16f;
                    float x2 = c + Mathf.Cos(a0) * mid - Mathf.Sin(a0) * off, y2 = c + Mathf.Sin(a0) * mid + Mathf.Cos(a0) * off;
                    float x3 = c + Mathf.Cos(a0) * R * 0.88f, y3 = c + Mathf.Sin(a0) * R * 0.88f;
                    a = Mathf.Max(a, SegmentAlpha(x, y, x1, y1, x2, y2, 1.6f) * 0.95f);
                    a = Mathf.Max(a, SegmentAlpha(x, y, x2, y2, x3, y3, 1.6f) * 0.95f);
                }
                for (int i = 0; i < 10; i++)                             // 光点
                {
                    float ang = i * 1.3f;
                    float rr = R * (0.25f + (i % 5) * 0.13f);
                    if (Dist(x, y, c + Mathf.Cos(ang) * rr, c + Mathf.Sin(ang) * rr) < 1.5f) a = Mathf.Max(a, 1f);
                }
                return a;
            };
        }

        /// <summary>毁灭冲击：爆心 + 三冲击环（外环缺口锯齿）+ 八条裂纹（真神级掀地）。</summary>
        private static Func<int, int, float> G_ImpactRift(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.97f) return 0f;
                float theta = Mathf.Atan2(dy, dx);
                float a = 0f;
                a = Mathf.Max(a, Mathf.Clamp01(R * 0.12f + 1.5f - d) * 1f); // 爆心
                if (Mathf.Abs(d - 0.38f * R) < 1.6f) a = Mathf.Max(a, 0.8f);
                if (Mathf.Abs(d - 0.62f * R) < 1.2f) a = Mathf.Max(a, 0.6f);
                float sec8 = theta % (Mathf.PI * 2f / 8f);                 // 外环每 45° 域边缘缺口
                if (sec8 > Mathf.PI / 4f) sec8 -= Mathf.PI * 2f / 8f;
                if (sec8 < -Mathf.PI / 4f) sec8 += Mathf.PI * 2f / 8f;
                if (Mathf.Abs(sec8) < Mathf.PI / 4f * 0.72f && Mathf.Abs(d - 0.85f * R) < 2.4f) a = Mathf.Max(a, 0.9f);
                for (int i = 0; i < 8; i++)                               // 八条裂纹
                {
                    float a0 = i * Mathf.PI * 2f / 8f;
                    float rB = R * (0.62f + (i % 3) * 0.1f);
                    float x1 = c + Mathf.Cos(a0) * R * 0.12f, y1 = c + Mathf.Sin(a0) * R * 0.12f;
                    float x2 = c + Mathf.Cos(a0) * rB, y2 = c + Mathf.Sin(a0) * rB;
                    a = Mathf.Max(a, SegmentAlpha(x, y, x1, y1, x2, y2, 1f) * 0.8f);
                }
                return a;
            };
        }

        /// <summary>v0.33.1：空间撕裂——纵向锯齿缝，边缘外辉、缝内透明（黑），两侧带向内收的折痕。</summary>
        private static Func<int, int, float> G_SpaceTear(int size)
        {
            float c = size * 0.5f;
            // 锯齿缝的 x 偏移（按 y 采样，越靠中越宽）
            float[] seam = new float[16];
            for (int i = 0; i < seam.Length; i++)
            {
                float u = (float)i / (seam.Length - 1);
                seam[i] = (i % 2 == 0 ? 1f : -1f) * (0.06f + 0.10f * u) * size * 0.5f;
            }
            return (x, y) =>
            {
                float dy = y - c;
                float u = Mathf.Clamp01((dy + c) / size);           // 0 底 → 1 顶
                int i0 = Mathf.Clamp(Mathf.FloorToInt(u * (seam.Length - 1)), 0, seam.Length - 1);
                float sx = c + seam[i0];
                float d = Mathf.Abs(x - sx);
                float width = Mathf.Lerp(size * 0.02f, size * 0.05f, Mathf.Sin(u * Mathf.PI));  // 中段最宽
                if (d < width) return 0f;                            // 缝内：完全透明（"虚空"）
                float a = 0f;
                if (d < width + 1.6f) a = 0.95f;                     // 紧贴缝口的高光
                else if (d < width + 4.5f) a = Mathf.Lerp(0.55f, 0.12f, (d - width - 1.6f) / 2.9f);
                // 两侧折痕：短横刺向缝里
                float fold = Mathf.Abs(Mathf.Repeat((dy + c) / (size * 0.09f), 1f) - 0.5f);
                if (fold < 0.08f && d > width + 1f && d < size * 0.42f)
                {
                    float k = 1f - (d - width) / (size * 0.42f);
                    a = Mathf.Max(a, 0.22f * k);
                }
                return a;
            };
        }


        /// <summary>v0.35.5: hexagon seal - outer hexagon + inner hexagon + 6 rune ticks + core dot.</summary>
        private static Func<int, int, float> G_HexSeal(int size)
        {
            float c = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > c * 0.98f) return 0f;
                float ang = Mathf.Atan2(dy, dx);
                // hexagon distance field: max over 6 normals
                float hex = 0f;
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI / 3f;
                    float v = Mathf.Abs(dx * Mathf.Cos(a) + dy * Mathf.Sin(a));
                    if (v > hex) hex = v;
                }
                float a2 = 0f;
                // outer hexagon edge (thick)
                float edge = c * 0.82f;
                if (Mathf.Abs(hex - edge) < 1.6f) a2 = 0.95f;
                // inner hexagon (thin)
                if (Mathf.Abs(hex - edge * 0.62f) < 1.1f) a2 = Mathf.Max(a2, 0.55f);
                // 6 rune ticks between the two hexagons
                float seg = Mathf.PI * 2f / 6f;
                float k = (ang + Mathf.PI) / seg;
                float kf = k - Mathf.Floor(k);
                if (hex > edge * 0.66f && hex < edge * 0.78f && Mathf.Abs(kf - 0.5f) < 0.10f) a2 = Mathf.Max(a2, 0.85f);
                // core
                if (d < c * 0.10f) a2 = Mathf.Max(a2, 0.9f);
                else if (d < c * 0.16f) a2 = Mathf.Max(a2, 0.35f);
                return a2;
            };
        }

    }
}
