// ============================================================
// 文件: AbilityFx.Part2.cs
// 职责: AbilityFx 机械拆分第 2 部分（v0.48.0）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Realm.Prototype;

namespace Code.Combat.Fx
{
    public static partial class AbilityFx
    {
        private static void SpawnAttach(Sprite[] glyph, Actor target, float scale, Color tint, int seed)
        {
            try
            {
                if (target == null || !target.isAlive()) return;
                var p = CombatFxCore.Spawn(glyph,
                    target.current_position + new Vector2(0f, 0.17f * scale),
                    1f / 64f, 1.2f, FxLayer.Top, 26);
                if (p == null) return;
                p.FollowActor = target;
                p.FollowOffset = new Vector2(0f, 0.17f * scale);
                p.Loop = true;   // 状态持续期间环绕
                p.Sized(0.15f * scale, 0.19f * scale);
                p.Spin = ((seed % 2 == 0) ? 1f : -1f) * (1.1f + (seed % 3) * 0.3f);
                p.Color(new Color(tint.r, tint.g, tint.b, 0.75f), new Color(tint.r, tint.g, tint.b, 0f));
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] attach: " + dsEx.Message); }
        }

        /// <summary>贴地领域展开（v0.21.27 Kind=2）：大扩散环 + 超能形态中心 + 二次冲击——
        /// 领域/结界/火海/雷云/重力场等"区域型"超能的贴地场感（地形响应走 CombatMapFx）。</summary>
        private static void SpawnField(Sprite[] glyph, Vector2 pos, float scale, Color tint, int seed)
        {
            try
            {
                Vector2 center = pos + new Vector2(0f, 0.06f * scale);
                // 中心形态（贴地，弱光）
                var core = CombatFxCore.Spawn(glyph, center, 1f / 64f, 0.8f, FxLayer.Behind, 24);
                if (core != null)
                {
                    core.Sized(0.34f * scale, 0.3f * scale);
                    core.Spin = ((seed % 2 == 0) ? 1f : -1f) * 0.6f;
                    core.Color(new Color(tint.r, tint.g, tint.b, 0.45f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // 扩散环（领域边界，缓慢放大）
                var ring = CombatFxCore.Spawn(CombatFxArt.Rings[seed % CombatFxArt.Rings.Length],
                    center, 1f / 64f, 1.0f, FxLayer.Over, 28);
                if (ring != null)
                {
                    ring.Sized(0.3f * scale, 1.3f * scale);
                    ring.Color(new Color(tint.r, tint.g, tint.b, 0.6f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // v0.27.16 领域法阵外层：反旋符文环（与主扩散环反旋，双层领域感）
                var deco = CombatFxCore.Spawn(CombatFxArt.RuneRing, center, 1f / 64f, 0.9f, FxLayer.Over, 26);
                if (deco != null)
                {
                    deco.Sized(1.1f * scale, 1.1f * scale);
                    deco.Spin = -0.5f;
                    deco.Color(new Color(1f, 1f, 1f, 0.42f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // 贴地星点（区域内能量涌动）
                for (int i = 0; i < 5; i++)
                {
                    float ang = i * Mathf.PI * 2f / 5f + (seed % 7) * 0.15f;
                    float dist = (0.35f + (seed + i * 11) % 5 * 0.07f) * scale;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * dist,
                        1f / 64f, 0.6f, FxLayer.Over, 27);
                    if (st != null)
                    {
                        st.Sized(0.08f * scale, 0.08f * scale);
                        st.Color(new Color(tint.r, tint.g, tint.b, 0.7f), new Color(tint.r, tint.g, tint.b, 0f));
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] field: " + dsEx.Message); }
        }

        /// <summary>召唤展开（v0.21.27 Kind=3）：旋转召唤环 + 中心形态浮现 + 上浮星尘——
        /// 召唤/唤灵/傀儡/兽群等"从虚空中来"的观感。</summary>
        private static void SpawnSummon(Sprite[] glyph, Vector2 pos, float scale, Color tint, int seed)
        {
            try
            {
                Vector2 center = pos + new Vector2(0f, 0.08f * scale);
                // 召唤环（双环反向旋转）
                for (int r = 0; r < 2; r++)
                {
                    var rg = CombatFxCore.Spawn(CombatFxArt.Rings[(seed + r) % CombatFxArt.Rings.Length],
                        center, 1f / 64f, 0.7f, FxLayer.Over, 28 + r);
                    if (rg != null)
                    {
                        rg.Sized((0.24f + r * 0.08f) * scale, (0.24f + r * 0.08f) * scale);
                        rg.Spin = (r == 0 ? 1f : -1f) * (1.6f + (seed % 3) * 0.4f);
                        rg.Color(new Color(tint.r, tint.g, tint.b, 0.65f), new Color(tint.r, tint.g, tint.b, 0f));
                    }
                }
                // 中心浮现形态（由小变大）
                var core = CombatFxCore.Spawn(glyph, center, 1f / 64f, 0.6f, FxLayer.Top, 30);
                if (core != null)
                {
                    core.Sized(0.12f * scale, 0.22f * scale);
                    core.Spin = ((seed % 2 == 0) ? 1f : -1f) * 0.8f;
                    core.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // 上浮星尘（召唤物升起的能量）
                for (int i = 0; i < 4; i++)
                {
                    float ang = ((seed + i * 29) % 360) * Mathf.Deg2Rad;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center, 1f / 64f, 0.5f, FxLayer.Over, 29);
                    if (st == null) continue;
                    st.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (0.35f * scale);
                    st.Sized(0.06f * scale, 0.06f * scale);
                    st.Color(new Color(tint.r, tint.g, tint.b, 0.8f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] summon: " + dsEx.Message); }
        }

        /// <summary>强化/Buff 特效（v0.21.27 Kind=5 防守）：自身光环 + 上浮专属粒子——
        /// 治愈/护盾/狂化/再生/净化等增益超能的"能量灌注自身"观感。</summary>
        private static void SpawnBuff(Sprite[] glyph, Actor self, float scale, Color tint, int seed)
        {
            try
            {
                if (self == null || !self.isAlive()) return;
                Vector2 center = FlyAnchor(self) + new Vector2(0f, 0.17f * scale);
                for (int i = 0; i < 6; i++)
                {
                    float ang = ((seed + i * 53) % 360) * Mathf.Deg2Rad;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center, 1f / 64f, 0.5f, FxLayer.Top, 26);
                    if (st == null) continue;
                    st.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (0.4f * scale);
                    st.Sized(0.06f * scale, 0.06f * scale);
                    st.Color(new Color(tint.r, tint.g, tint.b, 0.85f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] buff: " + dsEx.Message); }
        }

        /// <summary>专属图元命中爆（真·粒子爆，非贴图）。
        /// v0.21.6.2 用户验收"这就是贴图"——单帧整图扩散+旋转观感仍是"一张图"，
        /// 重做为：中心核心闪光（0.14s）+ 8~10 片同形态碎片八方飞散（Vel 径向外抛 +
        /// Spin 高速自旋 + 尺寸收缩 + 专属色淡出）——"超能形态炸开成碎屑"的粒子爆，
        /// 命中处不再存在可辨认的整张图。</summary>
        private static void SpawnGlyphBurst(Sprite[] glyph, Vector2 pos, float scale, Color tint, int seed, int kind = 0, int tier = 0)
        {
            try
            {
                // v0.21.22 超能语义差异化：seed 派生「尺寸系数 + 爆发风格」——
                // 同标签超能（20 个火系等）命中爆尺寸/密度不同：业火=狂放猛爆、星火=收敛小爆，
                // 每个超能攻击瞬间形态可辨，不再"20 个火系一个样"
                float sizeVar = 0.8f + (seed % 4) * 0.175f;   // 4 档：0.8 / 0.975 / 1.15 / 1.325
                int style = seed % 3;                        // 0=狂放(碎片多) 1=扩散(环大) 2=锐利(线长)
                // v0.25.84 花里胡哨：演出尺寸随阶位分级放大（1 阶 1.0 → 13 阶 1.65），
                // 高品阶命中爆明显更大更有压迫感（"大场面"的基础）
                float tierScale = 1f + Mathf.Min(0.65f, tier * 0.05f);
                Vector2 center = pos + new Vector2(0f, 0.08f * scale);
                // ================================================================
                // v0.21.14 五层命中爆（打击感层次）：
                //   白闪冲击帧 → Burst 爆星 → 超能核心 → 小星飞散 → 冲击环 → 碎片+火花+速度线
                // 零素材、全程序化；观感密度从 3 层升到 7 层，命中瞬间有"爆开"的力度
                // ================================================================
                // ① 白闪冲击帧：命中瞬间全白高亮（0.07s，闪点不构成贴图）
                var flash = CombatFxCore.Spawn(CombatFxArt.White, center, 1f / 64f, 0.07f, FxLayer.Top, 40);
                if (flash != null)
                {
                    flash.Sized(0.2f * scale * tierScale, 0.05f * scale * tierScale);
                    flash.Color(new Color(1f, 1f, 1f, 0.95f), new Color(1f, 1f, 1f, 0f));
                }
                // ② Burst 爆星：标志性爆星元素（大而短，白→专属色）
                var burst = CombatFxCore.Spawn(CombatFxArt.Burst, center, 1f / 64f, 0.3f, FxLayer.Over, 38);
                if (burst != null)
                {
                    burst.Sized(0.34f * scale * sizeVar * tierScale, 0.12f * scale * sizeVar * tierScale);
                    burst.Spin = ((seed % 2 == 0) ? 1f : -1f) * (2.2f + (seed % 3) * 0.4f);
                    burst.Color(new Color(1f, 1f, 1f, 0.95f),
                                new Color(tint.r, tint.g, tint.b, 0.6f),
                                new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ③ 超能核心 · 程序化帧动画（v0.21.29 恢复，多帧演化非贴图）
                //    —— glyph 是多帧数组（5 帧：62%生长→100%峰值→122%爆散→抖动消散），
                //       CombatFxCore.Spawn(frames) 自动 15fps 逐帧播放 = 真·逐帧动画
                //       （px.ToSprite 通道，零素材零额度）。
                //    —— v0.21.25 移除的是"单帧整图贴 0.45s"（贴图感根源）；多帧动画核心才是
                //       用户要的"每超能专属帧动画"。尺寸 0.5×scale≈0.45 世界宽（贴合目标体型，
                //       同原版素材级，不是大冰块）。Kind 差异化节奏：
                //       0 爆发=标准快散 0.4s；2 领域=慢扩 0.55s 且更淡；4 附着=渗入贴体 0.5s 更小。
                float coreLife = kind == 2 ? 0.55f : (kind == 4 ? 0.5f : 0.4f);
                float coreW = (kind == 4 ? 0.42f : 0.5f) * scale * sizeVar * tierScale;
                float coreH = coreW;
                var core = CombatFxCore.Spawn(glyph, center, 1f / 64f, coreLife, FxLayer.Top, 39);
                if (core != null)
                {
                    core.Sized(coreW, coreH);
                    core.Spin = ((seed % 2 == 0) ? 1f : -1f) * (0.6f + (seed % 3) * 0.25f);  // 缓旋（动画内旋）
                    float coreAlpha = kind == 2 ? 0.5f : 0.9f;
                    core.Color(new Color(tint.r, tint.g, tint.b, coreAlpha),
                               new Color(tint.r, tint.g, tint.b, 0f));
                }
                // v0.25.84 花哨复合装饰：核心外圈旋转符文环 + 双星芒（复杂图案）
                var decoRing = CombatFxCore.Spawn(CombatFxArt.RuneRing, center, 1f / 64f, 0.42f, FxLayer.Top, 30);
                if (decoRing != null)
                {
                    decoRing.Sized(0.78f * scale * tierScale, 0.78f * scale * tierScale);
                    decoRing.Spin = ((seed % 2 == 0) ? 1f : -1f) * (1.6f + (seed % 3) * 0.5f);
                    decoRing.Color(new Color(1f, 1f, 1f, 0.55f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                var decoStar = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                    center, 1f / 64f, 0.4f, FxLayer.Top, 32);
                if (decoStar != null)
                {
                    decoStar.Sized(0.1f * scale * tierScale, 0.05f * scale * tierScale);
                    decoStar.Spin = 3f;
                    decoStar.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0.5f));
                }
                // ④ 小星飞散：HitStars 4~6 颗随机方向（短命点缀）
                int stars = 4 + (seed % 3);
                for (int i = 0; i < stars; i++)
                {
                    float ang = ((seed + i * 13) % 360) * Mathf.Deg2Rad;
                    float spd = (0.7f + (seed % 4) * 0.12f) * scale;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[seed % CombatFxArt.HitStars.Length],
                        center, 1f / 64f, 0.3f, FxLayer.Top, 34);
                    if (st == null) continue;
                    st.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * spd;
                    st.Spin = ((i % 2 == 0) ? 1f : -1f) * (3f + (seed % 4) * 0.5f);
                    st.Sized(0.07f * scale, 0.015f * scale);
                    st.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ⑤ 冲击环：1 环向外扩散（Sized 0.28→0.75×scale，白→专属色淡出）
                var ring = CombatFxCore.Spawn(CombatFxArt.Rings[seed % CombatFxArt.Rings.Length],
                    center, 1f / 64f, 0.32f, FxLayer.Over, 30);
                if (ring != null)
                {
                    // v0.21.22 扩散型（style 1）：环向外张更大，同标签超能里"领域感"差异
                    float ringOut = style == 1 ? 1.05f : 0.75f;
                    ring.Sized(0.28f * scale, ringOut * scale);
                    ring.Color(new Color(1f, 1f, 1f, 0.7f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ⑥ 碎片溅射：8~10 片同形态小图元向八方飞散（粒子爆主体，加大 0.06→0.08）
                // v0.21.22 狂放型（style 0）：碎片更多更远（猛爆观感）
                int shards = (style == 0 ? 12 : 8) + (seed % 3);
                for (int i = 0; i < shards; i++)
                {
                    float ang = i * Mathf.PI * 2f / shards + ((seed % 7) * 0.13f);
                    float speed = (0.5f + ((seed + i * 3) % 5) * 0.09f) * scale;
                    var s = CombatFxCore.Spawn(glyph, center, 1f / 64f, 0.4f, FxLayer.Top, 33);
                    if (s == null) continue;
                    s.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * speed;
                    s.Spin = ((i % 2 == 0) ? 1f : -1f) * (1.8f + (seed % 5) * 0.3f);
                    s.Sized(0.08f * scale, 0.015f * scale);
                    s.Color(new Color(tint.r, tint.g, tint.b, 0.85f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // ⑦ 火花点缀 + 速度线：热感粒子四散；2 条短刃向随机方向拉长（冲击拖尾）
                SpawnHitSparks(center, scale, tint, seed);
                for (int li = 0; li < 2; li++)
                {
                    float ang = ((seed + 41 + li * 97) % 360) * Mathf.Deg2Rad;
                    var ln = CombatFxCore.Spawn(CombatFxArt.Slash, center, 1f / 64f, 0.22f, FxLayer.Over, 31);
                    if (ln == null) continue;
                    ln.Vel = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (0.9f * scale);
                    ln.Spin = ang;
                    // v0.21.22 锐利型（style 2）：斩击线更长（锋锐观感）
                    ln.Sized((style == 2 ? 0.8f : 0.55f) * scale, 0.18f * scale);
                    ln.Color(new Color(1f, 1f, 1f, 0.85f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] glyph burst: " + dsEx.Message); }
        }

        /// <summary>全屏爆炸波：大扩散冲击环（登神+大招电影化）。
        /// Shocks[0] 帧宽 64，世界宽 = px×64×size；px 取 1/64 → 宽 = size 世界单位。
        /// 真神 6×scale≈2.6 世界单位、登神 3.6×scale≈1.6，明显大于命中环(0.35)的"掀地"级演出。</summary>
        /// <summary>v0.25.84 顶级·爆裂环阵（7 阶+）：双环扩散 + 8 星爆 + 速度线雨。</summary>
        private static void SpawnRingBurst(Vector2 pos, float scale, Color tint, int tier)
        {
            try
            {
                Vector2 c = pos + new Vector2(0f, 0.08f * scale);
                // v0.27.17 程序化爆点法阵：瞬时展开（0.22s 一闪，Sized 放大），替代 v0.27.16 觉醒级持续法阵（性能重）；
                // 觉醒时刻已轻量化，此复杂四层图案仅作战斗大招瞬时爆点（大场面爆点程序化特效）
                var arr = CombatFxCore.Spawn(CombatFxArt.MegaBurst, c, 1f / 128f, 0.22f, FxLayer.Over, 30);
                if (arr != null)
                {
                    arr.Sized(1.5f * scale, 1.5f * scale);          // 爆点法阵直径≈1.5×单位宽（瞬时放大展开）
                    arr.Spin = 0f;                                  // 瞬时不持续自旋（省性能）
                    arr.Color(new Color(1f, 1f, 1f, 0.95f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                for (int r = 0; r < 2; r++)
                {
                    var ring = CombatFxCore.Spawn(CombatFxArt.Rings[r % CombatFxArt.Rings.Length],
                        c, 1f / 64f, 0.45f + r * 0.12f, FxLayer.Over, 29);
                    if (ring == null) continue;
                    ring.Sized((0.9f + r * 0.55f) * scale, (0.32f + r * 0.16f) * scale);
                    ring.Color(new Color(1f, 1f, 1f, 0.8f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI * 2f / 8f + ((StableSeed("rb" + i) % 360) * Mathf.Deg2Rad);
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[i % CombatFxArt.HitStars.Length],
                        c, 1f / 64f, 0.5f, FxLayer.Top, 40);
                    if (st == null) continue;
                    st.Sized(0.07f * scale, 0.03f * scale);
                    st.Moving(new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (3f + tier * 0.3f), 0f, 2f, 0f);
                    st.Color(tint);
                }
                for (int i = 0; i < 4; i++)
                {
                    float ang = ((StableSeed("rl" + i) % 360) * Mathf.Deg2Rad);
                    var ln = CombatFxCore.Spawn(CombatFxArt.Slash, c, 1f / 64f, 0.25f, FxLayer.Over, 31);
                    if (ln == null) continue;
                    ln.Sized(0.5f * scale, 0.02f * scale);
                    ln.Rot = ang * Mathf.Rad2Deg;
                    ln.Color(new Color(1f, 1f, 1f, 0.7f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] RingBurst: " + dsEx.Message); }
        }

        /// <summary>v0.25.84 顶级·光柱星爆（10 阶+）：冲天光柱 + 全屏环 + 星雨，大场面。</summary>
        private static void SpawnHeavenBlast(Vector2 pos, float scale, Color tint, int tier)
        {
            try
            {
                Vector2 c = pos + new Vector2(0f, 0.2f * scale);
                // v0.25.99 星爆图案（程序化八芒闪电+双环，登神/10 阶+光柱地面盘）
                var sb = CombatFxCore.Spawn(CombatFxGlyphs.Get("art_glyph_starburst"), pos, 1f / 128f, 0.7f, FxLayer.Over, 29);
                if (sb != null)
                {
                    sb.Sized(2.4f * scale, 2.4f * scale);
                    sb.Spin = -0.5f;                                // 反向慢旋
                    sb.Color(new Color(1f, 1f, 1f, 0.95f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                // v0.27.17 光柱演出删除：v0.27.16 双层反旋符文光柱属"觉醒级持续大场面"，性能重且用户否决；
                // 保留星爆+扩散环+星雨作为瞬时爆点（大场面爆点程序化特效）
                var wring = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos, 1f / 64f, 0.7f, FxLayer.Over, 27);
                if (wring != null)
                {
                    wring.Sized(2.2f * scale, 0.12f * scale);
                    wring.Color(new Color(1f, 1f, 1f, 0.75f), new Color(tint.r, tint.g, tint.b, 0f));
                }
                for (int i = 0; i < 12; i++)
                {
                    float ang = i * Mathf.PI * 2f / 12f;
                    float dist = 0.3f + (i % 4) * 0.16f;
                    var st = CombatFxCore.Spawn(CombatFxArt.HitStars[i % CombatFxArt.HitStars.Length],
                        pos + new Vector2(Mathf.Cos(ang) * dist * scale, 0.08f * scale + Mathf.Sin(ang) * dist * scale),
                        1f / 64f, 0.5f, FxLayer.Top, 40);
                    if (st == null) continue;
                    st.Sized(0.05f * scale, 0.025f * scale);
                    st.Color(new Color(1f, 1f, 1f, 0.9f), new Color(tint.r, tint.g, tint.b, 0.6f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] HeavenBlast: " + dsEx.Message); }
        }

        private static void SpawnShockWave(Vector2 pos, float worldWidth, Color tint)
        {
            if (CombatFxArt.Shocks == null || CombatFxArt.Shocks.Length == 0) return;
            var w = CombatFxCore.Spawn(new[] { CombatFxArt.Shocks[0] }, pos, 1f / 64f, 0.5f, FxLayer.Top, 40);
            if (w != null)
            {
                // v0.21.30 尺寸重标：px=1/64 → 世界宽=1.5625×size；目标掀地环 2.6→1.4 世界单位（真神级）
                w.Sized(0.276f * worldWidth, 0.15f * worldWidth);
                w.Spin = 0f;
                w.Color(new Color(tint.r, tint.g, tint.b, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
            }
        }

        /// <summary>火花点缀：4 片热感粒子，径向四散 + 收缩淡出（与碎片错开时长，叠加密度）。</summary>
        /// <summary>v0.27.17 海水蒸发：命中水面时蒸汽腾起 + 白雾环扩散 + 水面白化沸腾。
        /// "高温命中水面蒸发"表现；沿用 GlyphVapor 蒸汽团 / Rings 白环 / WaterWave 水波图元。</summary>
        private static void SpawnWaterEvaporate(Vector2 pos, float scale, Color tint)
        {
            try
            {
                // 蒸汽柱：雾团上飘并放大淡出
                var steam = CombatFxCore.Spawn(CombatFxArt.GlyphVapor, pos, 1f / 64f, 0.9f, FxLayer.Top, 25);
                if (steam != null)
                {
                    steam.Sized(scale * 0.5f, scale * 1.6f);
                    steam.Vel = new Vector2(0f, scale * 0.6f);
                    steam.Color(new Color(0.9f, 0.95f, 1f, 0.85f), new Color(0.9f, 0.95f, 1f, 0f));
                }
                // 白雾环：贴水扩散
                var mist = CombatFxCore.Spawn(CombatFxArt.Rings[0], pos, 1f / 64f, 0.6f, FxLayer.Over, 26);
                if (mist != null)
                {
                    mist.Sized(scale * 0.3f, scale * 0.7f);
                    mist.Color(new Color(0.9f, 0.95f, 1f, 0.6f), new Color(0.9f, 0.95f, 1f, 0f));
                }
                // 水面白化：水波沸腾
                var boil = CombatFxCore.Spawn(CombatFxArt.WaterWave, pos, 1f / 64f, 0.5f, FxLayer.Over, 24);
                if (boil != null)
                {
                    boil.Sized(scale * 0.4f, scale * 0.9f);
                    boil.Color(new Color(1f, 1f, 1f, 0.7f), new Color(1f, 1f, 1f, 0f));
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[AbilityFx] WaterEvaporate: " + dsEx.Message); }
        }

        private static void SpawnHitSparks(Vector2 pos, float scale, Color tint, int seed)
        {
            if (CombatFxArt.Sparks == null || CombatFxArt.Sparks.Length == 0) return;
            for (int i = 0; i < 4; i++)
            {
                float ang = (i * 90f + (seed % 40) * 2.5f) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var sp = CombatFxCore.Spawn(new[] { CombatFxArt.Sparks[seed % CombatFxArt.Sparks.Length] },
                    pos + dir * 0.05f, 1f / 64f, 0.28f, FxLayer.Top, 34);
                if (sp != null)
                {
                    sp.Sized(0.05f * scale, 0.015f * scale);
                    sp.Vel = dir * (0.35f + (seed % 3) * 0.12f);
                    sp.Spin = ((seed + i) % 2 == 0 ? 1f : -1f) * 2.2f;
                    sp.Color(new Color(tint.r, tint.g, tint.b, 0.9f), new Color(tint.r, tint.g, tint.b, 0f));
                }
            }
        }


        /// <summary>地面类特效：贴地扩散（领域/气象/神兽威压/大爆炸/符环）。
        /// 大众认知：领域、海啸、龙威、雷劫是"地/天级演出"，特效应贴地扩散而不是悬在单位头顶。</summary>
        private static bool IsGroundFx(string id)
        {
            if (id == null) return false;
            return id.Contains("vortex") || id.Contains("magma") || id.Contains("eldenring")
                || id.Contains("constellation") || id.Contains("powerchords") || id.Contains("kabooms")
                || id.Contains("explosion") || id == "vfx_bighit" || id == "vfx_tentacles"
                || id == "vfx_worm" || id == "vfx_wheel" || id == "vfx_hyperspeed"
                || id.StartsWith("art_rune");
        }


        /// <summary>投射物：自 from 飞向 to（FaceVel 朝向 + 自旋），飞行 0.4s 恰好到点。
        /// v0.18.69：px=1/帧宽归一化（世界尺寸=Size 参数，不再随素材帧宽漂移）；起点从单位身体中部飞出。
        /// v0.18.92：投射体颜色跟随超能专属派生色。
        /// v0.21.2：飞行 0.26s→0.4s（近战距离也能看清弹道；原太快"瞬移到目标"被当成贴脸炸）。</summary>
        private static void SpawnProjectile(PrototypeDef def, Vector2 from, Vector2 to, float scale, Color tint)
        {
            // v0.21.9 弹体程序化：不再用素材图（纯程序化）。按超能形态生成
            // 形态演化帧循环飞行（生长→峰值→爆散 循环 = 弹体脉动飞行），命中处 SpawnGlyphBurst 衔接爆散。
            if (def == null || string.IsNullOrEmpty(def.Id)) return;
            // v0.21.44 投射物走超能级规格形态（对齐攻击/防守路径）：避免小类火/冰
            // 回退到火苗/冰晶整图（0/1）——禁用后火/冰效果走原版状态机制
            AbilityFxSpec spec = LookupSpec(def);
            int gIdx = spec != null ? spec.GlyphIdx : -1;
            var frames = PrototypeFramesFor(def, gIdx);
            if (frames == null || frames.Length == 0) return;
            Vector2 dir = to - from;
            float dist = Mathf.Max(0.5f, dir.magnitude);
            dir /= dist;
            float fly = 0.4f;
            float frameW = frames[0].rect.width;
            if (frameW <= 0f) frameW = 128f;
            float px = 1f / frameW;
            // v0.18.91：起点从单位身体中心飞出（脚底+0.17×体型），原 0.3×scale 在头顶
            var p = CombatFxCore.Spawn(frames, from + new Vector2(0f, 0.17f * scale), px, fly, FxLayer.Top, 34);
            if (p == null) return;
            p.Loop = true;   // v0.21.9 弹体循环播形态演化帧（飞行中脉动，命中处 burst 衔接）
            Color tc = tint;
            // v0.21.6.2 尺寸定标（反编译 ProjectileAsset/ProjectileLibrary 实锤）：
            //   原版投射物 scale_target=0.075~0.2（弹丸级）、scale_start=0.035~0.1，
            //   飞行从小变大。此前 0.34→0.22 = 1.4 倍单位宽（比原版大 2~4 倍）且方向相反。
            //   修正 0.1→0.16（命中时≈0.64 倍单位宽，弹丸级）。
            p.Sized(0.1f * scale, 0.16f * scale)
             .Color(new Color(tc.r, tc.g, tc.b, 0.7f), new Color(tc.r, tc.g, tc.b, 0f))
             .Moving(dir * (dist / fly), 0f, 0.5f, 0f);
            p.FaceVel = true;
            p.Spin = UnityEngine.Random.Range(4f, 8f);
        }

        /// <summary>
        // v0.21.46 移除 SpawnFx()：含 EffectsLibrary.spawn("fx_*") 原版特效图调用，
        // 且无任何调用方（死代码）。全模组特效统一走 CombatFxCore.Spawn 程序化图元。
    }
}
