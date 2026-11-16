// ============================================================
// 文件: CombatFxArt.Prototype.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 超能专属图元组合、帧动画与缓存
// 说明: 由原 CombatFxArt.cs 按职责拆分，方法体与行为未改动。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        // v0.21.6 超能专属图元组合器：主形态（MainTag）× 副形态（SubTag 点缀）
        // × seed（Id 哈希）× 品质辉光。运行时懒生成 + 调用方缓存（AbilityFx）。
        // 398 超能每超能独立可辨识；同标签超能靠 seed 形变 + 副形态 + 专属色区分。
        // ================================================================

        /// <summary>生成超能专属图元精灵（白膜 alpha，颜色由 AbilityFx.DeriveTint 叠加）。</summary>
        internal static Sprite MakePrototypeGlyph(int idHash, int mainIdx, int subIdx, int tier)
        {
            try
            {
                EnsureInit();
                return Make(64, 64, (x, y) =>
                {
                    float a = GlyphMain(x, y, 64, 64, mainIdx, idHash);
                    if (subIdx >= 0)
                        a = Mathf.Max(a, GlyphSub(x, y, 64, 64, subIdx, idHash) * 0.55f);
                    // 品质辉光：高品阶整体提亮（同超能高品阶更"亮"）
                    if (tier >= 7) a = Mathf.Clamp01(a * 1.15f);
                    return a;
                });
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFxArt] PrototypeGlyph: " + e.Message);
                return null;
            }
        }

        /// <summary>主形态分发（按 PrototypeFx 主标签索引）。</summary>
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

        private static float GlyphMain(int x, int y, int w, int h, int idx, int seed)
        {
            float baseA = GlyphMainBase(x, y, w, h, idx, seed);
            // v0.26.19 复合纹样：元素主符号 + 符文装饰层
            // 对齐原著意象（烈焰符文球/冰晶棱镜/圣光十字/领域光圈等"元素+符文"复合图案），
            // 使超能技能特效从单形状升级为符文复合图案；白色 alpha 叠加，颜色由粒子 Grad 控制。
            return Mathf.Clamp01(baseA + RuneDecoAt(x, y, w, h, seed ^ (idx * 37)) * 0.5f);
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

        private static float GlyphMainBase(int x, int y, int w, int h, int idx, int seed)
        {
            switch (idx)
            {
                case 0:  return GlyphFlameAt(x, y, w, h, seed);       // 火/狂暴/等离子
                case 1:  return GlyphIceCrystalAt(x, y, w, h, seed);  // 冰/减速
                case 2:  return GlyphBoltAt(x, y, w, h, seed);        // 雷/连锁/磁力
                case 3:  return GlyphWindEdgeAt(x, y, w, h, seed);    // 风/多重
                case 4:  return GlyphWaveAt(x, y, w, h, seed);        // 水
                case 5:  return GlyphRockAt(x, y, w, h, seed);        // 土/石化
                case 6:  return GlyphMetalEdgeAt(x, y, w, h, seed);   // 金/破甲
                case 7:  return GlyphHolyRayAt(x, y, w, h, seed);     // 光/净化/祝福
                case 8:  return GlyphShadowArcAt(x, y, w, h, seed);   // 暗/诅咒/恐惧/虚弱
                case 9:  return GlyphBloodDropAt(x, y, w, h, seed);   // 血/吸血/吸能
                case 10: return GlyphBoneScytheAt(x, y, w, h, seed);  // 死亡/衰老/致死
                case 11: return GlyphHeartAt(x, y, w, h, seed);       // 治疗/再生
                case 12: return GlyphEyeAt(x, y, w, h, seed);         // 灵魂/精神
                case 13: return GlyphClawAt(x, y, w, h, seed);        // 召唤
                case 14: return GlyphHourglassAt(x, y, w, h, seed);   // 时缓
                case 15: return GlyphMoonAt(x, y, w, h, seed);        // 睡眠
                case 16: return GlyphToxicAt(x, y, w, h, seed);       // 毒
                case 17: return GlyphVaporAt(x, y, w, h, seed);       // 毒雾/衰老
                case 18: return GlyphChainAt(x, y, w, h, seed);       // 束缚
                case 19: return GlyphWingAt(x, y, w, h, seed);        // 神圣翼/降临
                case 20: return GlyphStarAt(x, y, w, h, seed);        // 暴击/强化
                case 21: return GlyphSigilAt(x, y, w, h, seed);       // 念力/领域/瞬移
                case 22: return GlyphRippleAt(x, y, w, h, seed);      // 击退/溅射/重力
                case 23: return GlyphShieldAt(x, y, w, h, seed);      // 护盾/反射/元素抗
                case 24: return GlyphVineAt(x, y, w, h, seed);        // 自然/藤蔓
                case 25: return GlyphPrismAt(x, y, w, h, seed);       // 结晶/土
                case 26: return GlyphDragonAt(x, y, w, h, seed);      // v0.25.84 龙影（龙裔/神兽/巨兽）
                default: return GlyphStarAt(x, y, w, h, seed);
            }
        }

        /// <summary>副形态点缀（弱化叠加）。</summary>
        private static float GlyphSub(int x, int y, int w, int h, int idx, int seed)
        {
            // 副形态只取主形态库的一个子集（重复部分弱化即可，避免喧宾夺主）
            return GlyphMain(x, y, w, h, idx, seed + 31);
        }

        /// <summary>单帧图元 → 形态演化帧序列（v0.21.8，程序化多帧形态动画）。
        /// 每帧重绘形态：62% 扩散生长 → 峰值(100%, 最亮) → 外扩爆散 → 有序抖动消散
        /// （离中心越远越先碎，残留零星碎片淡出）。不再是"同一张图的几何抖动"。
        /// seed 定抖动相位 → 398 超能消散节奏各异。零素材成本。</summary>
        // ---- v0.27.24 闪退防御：帧序列全局缓存（seed|主形态|副形态|tier 键）----
        // 放置超能单位（CombatBrain 挂常驻 Aura）、战斗命中/贴地/状态特效每次触发都会调
        // MakePrototypeFrames 重建 5 帧 128×128 native 纹理；v0.27.13 分辨率翻倍（64→128）后，
        // 频繁重建在手机端造成 GPU native 内存风暴 → EGL_BAD_ALLOC → 闪退（历史 v0.26.88 同因）。
        // 同一形态键只生成一次，Aura/Status/贴地/命中全链路共享帧序列；上限 1024 清空重建防膨胀。
        private static readonly Dictionary<string, Sprite[]> _prototypeFrameCache = new Dictionary<string, Sprite[]>();
        /// <summary>v0.47.9：图元帧缓存条目数（诊断用）</summary>
        internal static int PrototypeCacheCount => _prototypeFrameCache.Count;

        internal static Sprite[] MakePrototypeFrames(int idHash, int mainIdx, int subIdx, int tier)
        {
            try
            {
                EnsureInit();
                // v0.47.3：把随机种子量化到 2 种取值。
                // 原来 seed 大多按施法者 id 派生（如 CombatMapFx 用 by.getID()*37），
                // 等于"每个施法者一份 5×128×128 纹理"，缓存 1024 满即整体 Clear 重建 →
                // 主线程像素运算 + 5 次 Apply 的成片卡顿。量化后缓存规模只由「形态×tier×2」决定。
                int visualSeed = idHash & 1;
                string cacheKey = visualSeed + "|" + mainIdx + "|" + subIdx + "|" + tier;
                if (_prototypeFrameCache.TryGetValue(cacheKey, out var cached)) return cached;
                // v0.27.13 炸裂升级：64→128 分辨率翻倍，符文/星芒/裂纹细节不再糊（图案函数全部按 w/h 参数化，零硬编码）
                const int S = 128;
                idHash = visualSeed;
                // 1) 基准 alpha 场（含副形态叠加 + 品质辉光，与单帧 MakePrototypeGlyph 同源）
                float[] baseA = new float[S * S];
                for (int y = 0; y < S; y++)
                {
                    for (int x = 0; x < S; x++)
                    {
                        float a = GlyphMain(x, y, S, S, mainIdx, idHash);
                        if (subIdx >= 0)
                            a = Mathf.Max(a, GlyphSub(x, y, S, S, subIdx, idHash) * 0.55f);
                        // v0.25.84 花哨装饰层：主形态外围叠加（弱化 0.5，不喧宾夺主）
                        a = Mathf.Max(a, DecoLayer(x, y, S, S, idHash) * 0.5f);
                        if (tier >= 7) a = Mathf.Clamp01(a * 1.15f);
                        baseA[y * S + x] = a;
                    }
                }
                // 2) 形态演化 5 帧
                const int frames = 5;
                var result = new Sprite[frames];
                for (int f = 0; f < frames; f++)
                {
                    float k = f / (float)(frames - 1);                       // 0..1
                    float scale = k < 0.5f
                        ? Mathf.Lerp(0.62f, 1.0f, k * 2f)                     // 前半：62% 生长到 100%
                        : Mathf.Lerp(1.0f, 1.22f, (k - 0.5f) * 2f);          // 后半：爆散外扩到 122%
                    float alphaMul = k < 0.5f
                        ? Mathf.Lerp(0.55f, 1f, k * 2f)                      // 前半渐强（峰值最亮）
                        : Mathf.Lerp(1f, 0.15f, (k - 0.5f) * 2f);            // 后半渐弱（消散留零星碎片）
                    float jitter = k >= 0.5f ? (k - 0.5f) * 2f : 0f;         // 消散期抖动强度 0→1
                    result[f] = EvolveFrame(baseA, S, scale, alphaMul, jitter, idHash, f);
                }
                if (_prototypeFrameCache.Count > 1024) _prototypeFrameCache.Clear(); // 防膨胀，重建（同 AbilityFx 策略）
                _prototypeFrameCache[cacheKey] = result;
                return result;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFxArt] PrototypeFrames: " + e.Message);
                return null;
            }
        }

        /// <summary>单帧演化采样：逆缩放取基准 alpha；消散期有序抖动（hash 阈值，边缘先消失）。</summary>
        private static Sprite EvolveFrame(float[] baseA, int S, float scale, float alphaMul, float jitter, int seed, int frame)
        {
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color32[S * S];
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
                    px[y * S + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0f, 0f, S, S), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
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

        /// <summary>单帧图元 → 真·帧动画序列（v0.21.6.4 每超能独立帧动画）。
        /// 用户要求"那就生成这么多特效图"——用代码按像素仿射变换生成 count 帧
        /// （呼吸缩放 + 摆动平移 + 旋转漂移），等于为每超能生成独立动画帧，
        /// 零素材成本（不烧 AI 生图额度），CombatFxCore 已支持帧序列播放（Fps 自动 15）。
        /// seed 决定摆动方向/幅度/相位 → 398 超能动画各不相同。
        /// 帧0=原形，后续帧为环绕原形的"形变呼吸"，命中处播完整 4~6 帧=真动画而非一张图。</summary>
        internal static Sprite[] GlyphFrames(Sprite baseSpr, int count, int seed)
        {
            if (baseSpr == null) return null;
            count = Mathf.Clamp(count, 3, 8);
            var tex = baseSpr.texture;
            int w = tex.width, h = tex.height;
            var frames = new Sprite[count];
            // seed 派生节奏参数（幅度/方向/相位）
            float amp = 0.10f + (seed % 4) * 0.025f;          // 摆动幅度 10~17.5%
            int dirX = (seed % 2 == 0) ? 1 : -1;              // 横向摆动方向
            int dirY = ((seed / 2) % 2 == 0) ? 1 : -1;        // 纵向摆动方向
            float phase = (seed % 7) * 0.45f;                 // 相位偏移（弧度步）
            for (int i = 0; i < count; i++)
            {
                // 环绕呼吸：scale 1±amp、摆动 dx/dy ±amp*12px、旋转 ±amp*30°
                float t = (i / (float)(count - 1)) * Mathf.PI * 2f + phase;
                float sc = 1f + Mathf.Sin(t) * amp;
                float dx = Mathf.Cos(t) * amp * 12f * dirX;
                float dy = Mathf.Sin(t * 0.7f) * amp * 8f * dirY;
                float rot = Mathf.Sin(t * 0.8f) * amp * 30f * dirX;
                frames[i] = WarpToSprite(tex, sc, dx, dy, rot);
            }
            return frames;
        }

        /// <summary>像素仿射重采样（逆变换采样，Point 滤波保锐利；旋转绕中心）。</summary>
        private static Sprite WarpToSprite(Texture2D src, float scale, float dx, float dy, float rotDeg)
        {
            int w = src.width, h = src.height;
            var dst = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            float rad = rotDeg * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
            var px = new Color32[w * h];
            float cx = w * 0.5f, cy = h * 0.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = x - cx, v = y - cy;
                    // 逆变换：先逆平移，再逆旋转，再逆缩放
                    float u2 = (u - dx) * cos + (v - dy) * sin;
                    float v2 = -(u - dx) * sin + (v - dy) * cos;
                    u2 /= scale; v2 /= scale;
                    int sx = (int)(u2 + cx);
                    int sy = (int)(v2 + cy);
                    px[y * w + x] = (sx >= 0 && sy >= 0 && sx < w && sy < h)
                        ? src.GetPixel(sx, sy) : new Color32(0, 0, 0, 0);
                }
            }
            dst.SetPixels32(px);
            dst.Apply(false, false);
            return Sprite.Create(dst, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}
