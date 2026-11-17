// ============================================================
// 文件: CombatFxArt.Prototype.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 超能专属图元组合、帧动画与缓存
// 说明: 5 帧形态演化、单纹理帧条与按字节预算回收的帧缓存。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>超能主形态（与 AbilityFxSpec / 缓存键的 0~26 索引一一对应）。</summary>
    public enum GlyphShape
    {
        Flame = 0,        // 火/狂暴/等离子
        IceCrystal = 1,   // 冰/减速
        Bolt = 2,         // 雷/连锁/磁力
        WindEdge = 3,     // 风/多重
        Wave = 4,         // 水
        Rock = 5,         // 土/石化
        MetalEdge = 6,    // 金/破甲
        HolyRay = 7,      // 光/净化/祝福
        ShadowArc = 8,    // 暗/诅咒/恐惧/虚弱
        BloodDrop = 9,    // 血/吸血/吸能
        BoneScythe = 10,  // 死亡/衰老/致死
        Heart = 11,       // 治疗/再生
        Eye = 12,         // 灵魂/精神
        Claw = 13,        // 召唤
        Hourglass = 14,   // 时缓
        Moon = 15,        // 睡眠
        Toxic = 16,       // 毒
        Vapor = 17,       // 毒雾/衰老
        Chain = 18,       // 束缚
        Wing = 19,        // 神圣翼/降临
        Star = 20,        // 暴击/强化
        Sigil = 21,       // 念力/领域/瞬移
        Ripple = 22,      // 击退/溅射/重力
        Shield = 23,      // 护盾/反射/元素抗
        Vine = 24,        // 自然/藤蔓
        Prism = 25,       // 结晶/土
        Dragon = 26,      // 龙影（龙裔/神兽/巨兽）
        Count = 27
    }

    internal static partial class CombatFxArt
    {
        // v0.21.6 超能专属图元组合器：主形态（MainTag）× 副形态（SubTag 点缀）
        // × seed（Id 哈希）× 品质辉光。运行时懒生成 + 统一缓存（CombatFxArt）。
        // 398 超能每超能独立可辨识；同标签超能靠 seed 形变 + 副形态 + 专属色区分。
        // ================================================================

        /// <summary>v0.25.84 龙影：侧龙头轮廓（吻/颅/颈/下颌）+ 双角 + 鬃毛 + 眼 + 獠牙。</summary>
        private static float GlyphDragonAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            // 侧龙头闭合轮廓
            a = Mathf.Max(a, SegGlow(x, y, cx - 18f, cy + 4f, cx - 5f, cy - 12f, 4.5f));  // 吻上部
            a = Mathf.Max(a, SegGlow(x, y, cx - 5f, cy - 12f, cx + 3f, cy - 21f, 4.5f));  // 颅顶
            a = Mathf.Max(a, SegGlow(x, y, cx + 3f, cy - 21f, cx + 15f, cy + 2f, 4f));    // 后颈
            a = Mathf.Max(a, SegGlow(x, y, cx + 15f, cy + 2f, cx - 15f, cy + 6f, 3.5f));  // 下颌
            // 双角后仰
            a = Mathf.Max(a, SegGlow(x, y, cx - 2f, cy - 19f, cx - 10f, cy - 28f, 2.5f));
            a = Mathf.Max(a, SegGlow(x, y, cx + 5f, cy - 20f, cx - 3f, cy - 30f, 2.5f));
            // 鬃毛放射（3~4 根）
            int mane = 3 + (seed % 2);
            for (int i = 0; i < mane; i++)
            {
                float ex = cx + 18f + i * 4f, ey = cy - 2f - i * 7f;
                a = Mathf.Max(a, SegGlow(x, y, cx + 13f, cy - 2f, ex, ey, 2.2f));
            }
            // 眼（横亮线）与獠牙
            a = Mathf.Max(a, SegGlow(x, y, cx - 9f, cy - 2f, cx - 5f, cy - 2f, 1.6f));
            a = Mathf.Max(a, SegGlow(x, y, cx - 13f, cy + 5f, cx - 11f, cy + 12f, 1.8f));
            return Mathf.Clamp01(a);
        }

        /// <summary>v0.25.84 花里胡哨装饰层：主形态外围按 seed 叠 芒刺环 / 四角饰 / 星芒边，
        /// 让专属图元从"单符号"变成"复合华丽图案"（复杂装饰观感）。</summary>
        private static float DecoLayer(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            int style = seed % 3;
            float a = 0f;
            if (style == 0)
            {
                // 芒刺环：8 根径向短刃围核心
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI * 2f / 8f + (seed % 7) * 0.11f;
                    float bx = cx + Mathf.Cos(ang) * 16f, by = cy + Mathf.Sin(ang) * 16f;
                    float ex = cx + Mathf.Cos(ang) * 25f, ey = cy + Mathf.Sin(ang) * 25f;
                    a = Mathf.Max(a, SegGlow(x, y, bx, by, ex, ey, 1.6f));
                }
            }
            else if (style == 1)
            {
                // 四角饰：对角线对称短刃（X 形芒）
                a = Mathf.Max(a, SegGlow(x, y, cx - 24f, cy - 24f, cx - 13f, cy - 13f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx + 13f, cy + 13f, cx + 24f, cy + 24f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx + 24f, cy - 24f, cx + 13f, cy - 13f, 2.2f));
                a = Mathf.Max(a, SegGlow(x, y, cx - 13f, cy + 13f, cx - 24f, cy + 24f, 2.2f));
            }
            else
            {
                // 星芒边：外圈 6 个短亮星点（稀疏）
                for (int i = 0; i < 6; i++)
                {
                    if (Hash(x, y, seed + i * 13, 0.4f) < 0.5f) continue;
                    float ang = i * Mathf.PI * 2f / 6f;
                    float px = cx + Mathf.Cos(ang) * 23f, py = cy + Mathf.Sin(ang) * 23f;
                    a = Mathf.Max(a, SegGlow(x, y, px, py - 2f, px, py + 2f, 1.8f));
                }
            }
            return a;
        }

        private static float GlyphMain(int x, int y, int w, int h, GlyphShape shape, int seed)
        {
            float baseA = GlyphMainBase(x, y, w, h, shape, seed);
            // v0.26.19 复合纹样：元素主符号 + 符文装饰层
            // 对齐原著意象（烈焰符文球/冰晶棱镜/圣光十字/领域光圈等"元素+符文"复合图案），
            // 使超能技能特效从单形状升级为符文复合图案；白色 alpha 叠加，颜色由粒子 Grad 控制。
            return Mathf.Clamp01(baseA + RuneDecoAt(x, y, w, h, seed ^ ((int)shape * 37)) * 0.5f);
        }

        /// <summary>符文装饰层（v0.26.19）：按 seed 分流 3 种符文纹路——
        /// 风格0 符点环+放射符线 / 风格1 内切六芒符纹+外细环 / 风格2 复合符文环（双环+对角符线+中心光点）。</summary>
        private static float RuneDecoAt(int x, int y, int w, int h, int seed)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            int style = Mathf.Abs(seed) % 3;
            float a = 0f;
            if (style == 0)
            {
                // 符点环：圆周 8 符点 + 4 向放射符线（能量型：火/雷/光/暗）
                float ringR = r * 0.84f;
                if (Mathf.Abs(dist - ringR) < 1.6f)
                {
                    float ang = Mathf.Atan2(dy, dx);
                    float step = Mathf.PI * 2f / 8f;
                    float k = ang / step;
                    float kf = k - Mathf.Floor(k);
                    float edge = 1f - Mathf.Abs(dist - ringR) / 1.6f;
                    if (Mathf.Min(kf, 1f - kf) * step < 0.22f) a = Mathf.Max(a, edge);
                    else a = Mathf.Max(a, edge * 0.35f);
                }
                for (int i = 0; i < 4; i++)
                {
                    float ang = i * Mathf.PI / 2f + 0.35f;
                    float ex = cx + Mathf.Cos(ang) * r * 0.9f, ey = cy + Mathf.Sin(ang) * r * 0.9f;
                    a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 1.1f) * 0.5f);
                }
            }
            else if (style == 1)
            {
                // 内切符纹：外细环 + 六芒星线（晶型：冰/土/金/水晶）
                if (Mathf.Abs(dist - r * 0.86f) < 1.2f)
                    a = Mathf.Max(a, 1f - Mathf.Abs(dist - r * 0.86f) / 1.2f);
                float R = r * 0.6f;
                for (int i = 0; i < 3; i++)
                {
                    float ang = i * Mathf.PI * 2f / 3f + 0.1f;
                    float ex1 = cx + Mathf.Cos(ang) * R, ey1 = cy + Mathf.Sin(ang) * R;
                    float ex2 = cx + Mathf.Cos(ang + Mathf.PI) * R, ey2 = cy + Mathf.Sin(ang + Mathf.PI) * R;
                    a = Mathf.Max(a, SegGlow(x, y, ex1, ey1, ex2, ey2, 1.0f) * 0.45f);
                }
            }
            else
            {
                // 复合符文环：双环 + 对角符线 + 中心光点（领域/法阵/时空型）
                if (Mathf.Abs(dist - r * 0.8f) < 1.3f)
                    a = Mathf.Max(a, 1f - Mathf.Abs(dist - r * 0.8f) / 1.3f);
                if (Mathf.Abs(dist - r * 0.48f) < 1.0f)
                    a = Mathf.Max(a, (1f - Mathf.Abs(dist - r * 0.48f) / 1.0f) * 0.5f);
                for (int i = 0; i < 4; i++)
                {
                    float ang = i * Mathf.PI / 2f + Mathf.PI / 4f;
                    float ex = cx + Mathf.Cos(ang) * r * 0.8f, ey = cy + Mathf.Sin(ang) * r * 0.8f;
                    a = Mathf.Max(a, SegGlow(x, y, cx, cy, ex, ey, 0.9f) * 0.4f);
                }
                if (dist < 2.5f) a = Mathf.Max(a, 0.5f);
            }
            return Mathf.Clamp01(a);
        }

        private const int GlyphShapeCount = (int)GlyphShape.Count;

        /// <summary>形态索引守卫：越界时记录一次并退回安全值，避免静默回退成星形。</summary>
        private static GlyphShape NormalizeShape(GlyphShape shape, GlyphShape fallback)
        {
            int v = (int)shape;
            if (v >= 0 && v < GlyphShapeCount) return shape;
            Code.Core.DSDebug.Verbose("[CombatFxArt] 图元形态越界: " + v + " → " + fallback);
            return fallback;
        }

        /// <summary>副形态守卫：负数或越界 → 无副形态。</summary>
        private static GlyphShape? NormalizeSubShape(GlyphShape? shape)
        {
            if (!shape.HasValue) return null;
            int v = (int)shape.Value;
            if (v >= 0 && v < GlyphShapeCount) return shape;
            Code.Core.DSDebug.Verbose("[CombatFxArt] 副形态越界: " + v + " → 无");
            return null;
        }

        private static float GlyphMainBase(int x, int y, int w, int h, GlyphShape shape, int seed)
        {
            switch (shape)
            {
                case GlyphShape.Flame: return GlyphFlameAt(x, y, w, h, seed);            // 火/狂暴/等离子
                case GlyphShape.IceCrystal: return GlyphIceCrystalAt(x, y, w, h, seed);  // 冰/减速
                case GlyphShape.Bolt: return GlyphBoltAt(x, y, w, h, seed);              // 雷/连锁/磁力
                case GlyphShape.WindEdge: return GlyphWindEdgeAt(x, y, w, h, seed);      // 风/多重
                case GlyphShape.Wave: return GlyphWaveAt(x, y, w, h, seed);              // 水
                case GlyphShape.Rock: return GlyphRockAt(x, y, w, h, seed);              // 土/石化
                case GlyphShape.MetalEdge: return GlyphMetalEdgeAt(x, y, w, h, seed);    // 金/破甲
                case GlyphShape.HolyRay: return GlyphHolyRayAt(x, y, w, h, seed);        // 光/净化/祝福
                case GlyphShape.ShadowArc: return GlyphShadowArcAt(x, y, w, h, seed);    // 暗/诅咒/恐惧/虚弱
                case GlyphShape.BloodDrop: return GlyphBloodDropAt(x, y, w, h, seed);    // 血/吸血/吸能
                case GlyphShape.BoneScythe: return GlyphBoneScytheAt(x, y, w, h, seed);  // 死亡/衰老/致死
                case GlyphShape.Heart: return GlyphHeartAt(x, y, w, h, seed);            // 治疗/再生
                case GlyphShape.Eye: return GlyphEyeAt(x, y, w, h, seed);                // 灵魂/精神
                case GlyphShape.Claw: return GlyphClawAt(x, y, w, h, seed);              // 召唤
                case GlyphShape.Hourglass: return GlyphHourglassAt(x, y, w, h, seed);    // 时缓
                case GlyphShape.Moon: return GlyphMoonAt(x, y, w, h, seed);              // 睡眠
                case GlyphShape.Toxic: return GlyphToxicAt(x, y, w, h, seed);            // 毒
                case GlyphShape.Vapor: return GlyphVaporAt(x, y, w, h, seed);            // 毒雾/衰老
                case GlyphShape.Chain: return GlyphChainAt(x, y, w, h, seed);            // 束缚
                case GlyphShape.Wing: return GlyphWingAt(x, y, w, h, seed);              // 神圣翼/降临
                case GlyphShape.Star: return GlyphStarAt(x, y, w, h, seed);              // 暴击/强化
                case GlyphShape.Sigil: return GlyphSigilAt(x, y, w, h, seed);            // 念力/领域/瞬移
                case GlyphShape.Ripple: return GlyphRippleAt(x, y, w, h, seed);          // 击退/溅射/重力
                case GlyphShape.Shield: return GlyphShieldAt(x, y, w, h, seed);          // 护盾/反射/元素抗
                case GlyphShape.Vine: return GlyphVineAt(x, y, w, h, seed);              // 自然/藤蔓
                case GlyphShape.Prism: return GlyphPrismAt(x, y, w, h, seed);            // 结晶/土
                case GlyphShape.Dragon: return GlyphDragonAt(x, y, w, h, seed);          // 龙影
                default: return GlyphStarAt(x, y, w, h, seed);
            }
        }

        /// <summary>副形态点缀（弱化叠加）。</summary>
        private static float GlyphSub(int x, int y, int w, int h, GlyphShape shape, int seed)
        {
            // 副形态只取主形态库的一个子集（重复部分弱化即可，避免喧宾夺主）
            return GlyphMain(x, y, w, h, shape, seed + 31);
        }

        // ---- v0.48.5 帧序列：5 帧形态演化（62% 生长 → 峰值 → 爆散 → 有序消散）----
        // 每组合 5 帧 128×128 打包进 1 张 128×640 纹理（纹理对象 5→1）。
        // 预算按字节；超预算只回收"当前无存活粒子引用"的条目，不再整体 Clear
        // （旧策略清字典后调用方仍持 Sprite 引用，纹理不会释放，反而会重复生成）。
        private const int ProtoSize = 128;
        private const int ProtoFrameCount = 5;
        private const long ProtoCacheBudget = 64L * 1024 * 1024; // 64 MB

        private static readonly Dictionary<string, Sprite[]> _prototypeFrameCache = new Dictionary<string, Sprite[]>();
        private static readonly Dictionary<string, Texture2D> _prototypeFrameTex = new Dictionary<string, Texture2D>();
        private static readonly Queue<string> _prototypeFrameOrder = new Queue<string>();
        private static long _prototypeFrameBytes;

        /// <summary>生成/复用超能帧序列（按形态+品质分档缓存，失败返回 null）。</summary>
        internal static Sprite[] MakePrototypeFrames(int idHash, GlyphShape mainShape, GlyphShape? subShape, int tier)
        {
            try
            {
                EnsureInit();
                int visualSeed = idHash & 1;
                // v0.48.5：形态守卫——非法枚举值统一退回星形/无副形态
                mainShape = NormalizeShape(mainShape, GlyphShape.Star);
                subShape = NormalizeSubShape(subShape);
                // v0.48.5：品质只分"普通/高阶"两档，避免 tier 0~9 各生成一份完全相同的纹理
                int tierBoost = tier >= 7 ? 1 : 0;
                int subKey = subShape.HasValue ? (int)subShape.Value : -1;
                string cacheKey = visualSeed + "|" + (int)mainShape + "|" + subKey + "|" + tierBoost;
                if (_prototypeFrameCache.TryGetValue(cacheKey, out var cached)) return cached;

                const int S = ProtoSize;
                // 1) 基准 alpha 场（含副形态叠加 + 品质辉光）
                float[] baseA = new float[S * S];
                for (int y = 0; y < S; y++)
                {
                    for (int x = 0; x < S; x++)
                    {
                        float a = GlyphMain(x, y, S, S, mainShape, visualSeed);
                        if (subShape.HasValue)
                            a = Mathf.Max(a, GlyphSub(x, y, S, S, subShape.Value, visualSeed) * 0.55f);
                        a = Mathf.Max(a, DecoLayer(x, y, S, S, visualSeed) * 0.5f);
                        if (tierBoost != 0) a = Mathf.Clamp01(a * 1.15f);
                        baseA[y * S + x] = a;
                    }
                }
                // 2) 5 帧形态演化，纵向打包进同一张纹理
                var tex = new Texture2D(S, S * ProtoFrameCount, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                var px = new Color32[S * S * ProtoFrameCount];
                for (int f = 0; f < ProtoFrameCount; f++)
                {
                    float k = f / (float)(ProtoFrameCount - 1);
                    float scale = k < 0.5f
                        ? Mathf.Lerp(0.62f, 1.0f, k * 2f)
                        : Mathf.Lerp(1.0f, 1.22f, (k - 0.5f) * 2f);
                    float alphaMul = k < 0.5f
                        ? Mathf.Lerp(0.55f, 1f, k * 2f)
                        : Mathf.Lerp(1f, 0.15f, (k - 0.5f) * 2f);
                    float jitter = k >= 0.5f ? (k - 0.5f) * 2f : 0f;
                    EvolveFrameInto(px, baseA, S, f, scale, alphaMul, jitter, visualSeed, f);
                }
                tex.SetPixels32(px);
                tex.Apply(false, false);

                var result = new Sprite[ProtoFrameCount];
                for (int f = 0; f < ProtoFrameCount; f++)
                    result[f] = Sprite.Create(tex, new Rect(0f, f * S, S, S),
                        new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);

                _prototypeFrameCache[cacheKey] = result;
                _prototypeFrameTex[cacheKey] = tex;
                _prototypeFrameOrder.Enqueue(cacheKey);
                _prototypeFrameBytes += (long)S * S * ProtoFrameCount * 4;
                TrimPrototypeCache();
                return result;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFxArt] PrototypeFrames: " + e.Message);
                return null;
            }
        }

        /// <summary>按字节预算回收最旧的帧序列；仍被存活粒子引用的条目跳过。</summary>
        private static void TrimPrototypeCache()
        {
            if (_prototypeFrameBytes <= ProtoCacheBudget) return;
            int guard = _prototypeFrameOrder.Count;
            while (_prototypeFrameBytes > ProtoCacheBudget && guard-- > 0 && _prototypeFrameOrder.Count > 0)
            {
                string key = _prototypeFrameOrder.Dequeue();
                if (!_prototypeFrameCache.TryGetValue(key, out var frames)) continue;
                if (CombatFxCore.IsFramesLive(frames))
                {
                    _prototypeFrameOrder.Enqueue(key);   // 正在播放：保留，下次再试
                    continue;
                }
                _prototypeFrameCache.Remove(key);
                if (_prototypeFrameTex.TryGetValue(key, out var tex))
                {
                    _prototypeFrameTex.Remove(key);
                    if (tex != null) UnityEngine.Object.Destroy(tex);
                }
                _prototypeFrameBytes -= (long)ProtoSize * ProtoSize * ProtoFrameCount * 4;
            }
        }

        /// <summary>把第 frameOffset 帧写入打包像素缓冲：逆缩放取基准 alpha；消散期有序抖动。</summary>
        private static void EvolveFrameInto(Color32[] dst, float[] baseA, int S, int frameOffset,
            float scale, float alphaMul, float jitter, int seed, int frame)
        {
            int dstBase = frameOffset * S * S;
            float cx = S * 0.5f, cy = S * 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float u = (x - cx) / scale + cx;
                    float v = (y - cy) / scale + cy;
                    int sx = (int)u, sy = (int)v;
                    float a = 0f;
                    if (sx >= 0 && sy >= 0 && sx < S && sy < S) a = baseA[sy * S + sx];
                    // 有序抖动消散：离中心越远越先散（hash 阈值），残留像素稍降亮
                    if (jitter > 0f && a > 0f)
                    {
                        float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / (S * 0.5f);
                        float th = jitter * (0.35f + dist * 0.65f);
                        if (FrameHash(x, y, frame, seed) < th) a = 0f;
                        else a *= (1f - jitter * 0.5f);
                    }
                    a = Mathf.Clamp01(a * alphaMul);
                    dst[dstBase + y * S + x] = ShadePixel(x, y, S, S, a);
                }
            }
        }

        /// <summary>确定性 0..1 哈希（x,y,帧,seed → 抖动阈值，同一超能帧序列可复现）。</summary>
        private static float FrameHash(int x, int y, int f, int seed)
        {
            unchecked
            {
                int h = seed * 374761393 + x * 668265263 + y * (-2048144777) + f * (-1028477379);
                h = (h ^ (h >> 13)) * 1274126177;
                h = h ^ (h >> 16);
                return (h & 0x7fffffff) % 997 / 997f;
            }
        }
    }
}
