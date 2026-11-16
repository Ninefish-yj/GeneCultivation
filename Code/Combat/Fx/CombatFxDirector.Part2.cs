// ============================================================
// 文件: CombatFxDirector.Part2.cs
// 职责: CombatFxDirector 拖影与招式演出分部（v0.48.1 机械拆分）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        /// <summary>v0.28.25：动画"smear 拖影"——位移路线上叠 2~3 个沿运动方向倾斜的本体残影</summary>
        public static void Smear(Actor a, Vector2 from, Vector2 to, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                Vector2 d = to - from;
                if (d.sqrMagnitude < 0.04f) return;
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);
                for (int i = 0; i < 3; i++)
                {
                    float k = 1f - i * 0.3f;
                    Vector2 p = Vector2.Lerp(from, to, k);
                    if (!CanFull(p)) continue;
                    var p2 = CombatFxCore.Spawn(s, p + new Vector2(0f, FxAnchors.BodyCenterOffset), 1f / ppu, 0.14f + 0.05f * i, FxLayer.Behind, 2);
                    if (p2 == null) continue;
                    p2.Rot = ang;
                    p2.Color(new Color(tint.r, tint.g, tint.b, 0.45f * k), new Color(tint.r, tint.g, tint.b, 0f));
                    p2.Sized(scale * (1f + 0.1f * i), scale * (0.85f));
                }
            }
            catch (Exception) { }
        }

        /// <summary>单位剪影残影（Ghost/Afterimage）：单位当前精灵做半透明淡出幻影。
        /// 与 DashStrike 的光点拖影不同——这是"单位本体形状"的残影，突进/闪现最出效果。</summary>
        public static void Afterimage(Actor a, Vector2 pos, float alpha, float life, Color tint)
        {
            try
            {
                if (a == null || a.asset == null) return;
                if (!CanFull(pos)) return;
                EnsureArt();
                Sprite s = UnitSprite(a);
                if (s == null) return;
                float ppu = s.pixelsPerUnit > 1f ? s.pixelsPerUnit : 100f;
                float px = 1f / ppu;
                float scale = Mathf.Max(0.3f, (float)a.asset.actor_size / 13f);   // 与 AbilityFx 同口径
                pos.y += FxAnchors.BodyCenterOffset;                                                     // 身体中心对齐
                var p = CombatFxCore.Spawn(s, pos, px, life, FxLayer.Behind, 3);
                if (p == null) return;
                p.Color(new Color(tint.r, tint.g, tint.b, alpha), new Color(tint.r, tint.g, tint.b, 0f));
                p.Sized(scale, scale);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] Afterimage: " + e.Message);
            }
        }

        /// <summary>位移残影链：沿路径撒 count 个残影（近实远虚），突进/闪现类招式的"掠过感"。</summary>
        public static void AfterimageTrail(Actor a, Vector2 from, Vector2 to, int count, float alpha, Color tint)
        {
            try
            {
                if (a == null || count <= 0) return;
                float dist = Vector2.Distance(from, to);
                if (dist < 0.35f) return;
                int n = Mathf.Min(count, 5);
                for (int i = 0; i < n; i++)
                {
                    float t = 1f - (float)i / n;
                    Vector2 p = Vector2.Lerp(from, to, t);
                    Afterimage(a, p, alpha * (0.22f + 0.78f * t), 0.3f + 0.18f * t, tint);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] AfterimageTrail: " + e.Message);
            }
        }

        /// <summary>速度线（CineKit.SpeedLines）：沿打击方向拉出细长光线并反向掠动，冲击速度感。
        /// White 1×1 拉伸 + YRatio 压扁成细条，Rot 定向，Moving 反向制造"高速掠过"。</summary>
        public static void SpeedLines(Vector2 center, Vector2 dir, int n, float life, Color c)
        {
            try
            {
                if (n <= 0) return;
                if (!CanFull(center)) return;
                EnsureArt();
                Vector2 d = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
                Vector2 side = new Vector2(-d.y, d.x);
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f;
                int count = Mathf.Min(n, 10);
                for (int i = 0; i < count; i++)
                {
                    float off = ((i / (float)count) - 0.5f) * 0.5f;   // 垂直方向散布（世界单位）
                    Vector2 p0 = center + side * off - d * UnityEngine.Random.Range(0f, 0.45f);
                    var ln = CombatFxCore.Spawn(CombatFxArt.White, p0, 1f, life * UnityEngine.Random.Range(0.7f, 1.1f), FxLayer.Over, 4);
                    if (ln == null) continue;
                    ln.Color(c, new Color(c.r, c.g, c.b, 0f));
                    ln.Sized(0.55f + UnityEngine.Random.Range(0f, 0.3f), 0.1f);   // X 长度 0.55~0.85 世界单位
                    ln.YRatio = 0.16f;                                             // Y 压扁成细条
                    ln.Rot = ang;
                    ln.Moving(-d * (6f + UnityEngine.Random.Range(0f, 3f)), 0f, 2.5f, 0f);  // 朝反向掠过
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SpeedLines: " + e.Message);
            }
        }

        // ----------------------------------------------------- 御剑剑气斩（v0.18.70）--

        /// <summary>
        /// 御剑剑气斩：攻击者→目标中点横扫月牙剑弧（旋转扫过，修仙剑光），
        /// 再向目标飞射 2 道剑气。适配 MultiShot/Execute 等斩系标签，
        /// 纯特效模拟不碰 AI，与 DashStrike 同级门禁。
        /// </summary>
        public static void SlashArc(Actor attacker, Vector2 targetPos)
        {
            // v0.28.26：真·新月刀光图元（MangaSlash），角度对齐攻击方向
            try
            {
                Vector2 _sd = targetPos - AnchorOf(attacker, attacker.current_position);
                if (_sd.sqrMagnitude > 0.0001f)
                    CombatFxManga.Slash(targetPos, Mathf.Atan2(_sd.y, _sd.x) * Mathf.Rad2Deg, ElementTraceFx.ColorFor(attacker, TierColor(Code.Data.CultivationData.GetRealmTier(attacker))), Code.Data.CultivationData.GetRealmTier(attacker));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try
            {
                EnsureArt();
                if (attacker == null) return;
                Vector2 from = AnchorOf(attacker, attacker.current_position);
                if (!CanFull(targetPos) || !CanFull(from)) return;
                Vector2 dir = targetPos - from;
                float dist = dir.magnitude;
                if (dist < 0.5f) dist = 1f;
                dir /= dist;
                Vector2 mid = (from + targetPos) * 0.5f;
                // v0.18.91：剑弧/剑气对准身体中心高度（脚底+0.17），不再悬在头顶
                mid.y += FxAnchors.BodyCenterOffset;
                // v0.28.37：剑气取攻击者原素色（冰=青、火=橙、雷=紫）
                Color c = ElementTraceFx.ColorFor(attacker, new Color(0.82f, 0.93f, 1f));
                float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                // v0.27.60 漫画斩击：主弧用 MangaSlash（粗月牙+尾部速度线），2 段叠扫（大→小）
                for (int i = 0; i < 2; i++)
                {
                    float t = i / 2f;
                    var arc = CombatFxCore.Spawn(CombatFxArt.MangaSlash, mid, 0.08f, 0.3f - t * 0.1f, FxLayer.Over, 32);
                    if (arc == null) continue;
                    arc.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.13f, 0.05f);
                    arc.Rot = baseAng - 90f + (t - 0.5f) * 70f;     // 弧面朝向目标，从一侧扫向另一侧
                    arc.Spin = (1f - t) * 55f;
                }
                // 旧版 Slash 补第 3 段细弧（保留厚度感）
                var arc3 = CombatFxCore.Spawn(CombatFxArt.Slash, mid, 0.08f, 0.2f, FxLayer.Over, 32);
                if (arc3 != null)
                {
                    arc3.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.13f, 0.05f);
                    arc3.Rot = baseAng - 90f + 35f;
                    arc3.Spin = 25f;
                }
                // v0.27.60 漫画速度线（斩击轨迹尾流，贴斩击方向）
                var sl = CombatFxCore.Spawn(CombatFxArt.MangaSpeedLines[1], mid, 0.07f, 0.25f, FxLayer.Behind, 4);
                if (sl != null)
                {
                    sl.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.10f, 0.16f);
                    sl.Rot = baseAng + 90f;
                    sl.Spin = 20f;
                }
                // 剑气飞射：2 道 Blade 朝目标（从身体中上部飞出）
                Vector2 origin = from + new Vector2(0f, FxAnchors.BodyCenterOffset);
                for (int i = 0; i < 2; i++)
                {
                    Vector2 off = new Vector2(dir.y, -dir.x) * (i == 0 ? -0.35f : 0.35f);
                    Vector2 bFrom = origin + off;
                    Vector2 bDir = targetPos - bFrom;
                    if (bDir.magnitude < 0.2f) bDir = dir;
                    var blade = CombatFxCore.Spawn(CombatFxArt.Blade, bFrom, 0.1f, 0.42f, FxLayer.Over, 35);
                    if (blade == null) continue;
                    blade.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.042f, 0.016f)
                         .Moving(bDir.normalized * (Mathf.Max(0.6f, bDir.magnitude) / 0.4f), 0f, 1.2f, 0f);
                    blade.Rot = Mathf.Atan2(bDir.y, bDir.x) * Mathf.Rad2Deg - 90f;
                }
                CombatFxSound.Play(CombatFxSound.Whoosh, mid);
                // v0.28.39：地形破坏顺着刀光——扇形弧，不再是一个圆
                try
                {
                    int st = Code.Data.CultivationData.GetRealmTier(attacker);
                    if (st >= 5) Code.Combat.DSTerrainDestruction.DestroyTerrain(mid, 2.2f + st * 0.12f, 0.22f,
                        Code.Combat.TerrainDestructionType.Generic, attacker, Code.Combat.DestructionShape.Arc, baseAng);
                }
                catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] SlashArc: " + e.Message);
            }
        }

        // ----------------------------------------------------- 震地重击（v0.18.70）--

        /// <summary>
        /// 震地重击：命中点击停定帧 + 地面放射裂纹 + 粗冲击波环 + 碎石飞溅。
        /// 适配 Knockback/Gravity/Petrify 等重击系标签。
        /// </summary>
        public static void GroundSlam(Actor attacker, Vector2 targetPos)
        {
            try
            {
                EnsureArt();
                if (attacker == null) return;
                if (!CanFull(targetPos)) return;
                Color c = new Color(0.96f, 0.84f, 0.58f);           // 大地土黄
                // 击停（重击定帧）
                CombatFxHitStop.Request(targetPos, 0.1f);
                // 地面裂纹（贴地 Behind 层，淡出）
                CombatFxCore.Spawn(CombatFxArt.Crack, targetPos, 0.09f, 0.7f, FxLayer.Behind, 2)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.089f, 0.056f);
                // v0.27.60 漫画碎裂纹（护甲碎裂感，贴地）
                CombatFxCore.Spawn(CombatFxArt.MangaShatter, targetPos, 0.09f, 0.6f, FxLayer.Behind, 3)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.06f, 0.10f);
                // v0.27.60 漫画爆裂星芒（重击核心）
                CombatFxCore.Spawn(CombatFxArt.MangaBurstStar, targetPos, 0.09f, 0.4f, FxLayer.Over, 29)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.14f, 0.14f);
                // 粗冲击波环（扩张淡出）
                CombatFxCore.Spawn(CombatFxArt.Shocks[2], targetPos, 0.09f, 0.55f, FxLayer.Over, 30)
                    .Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.12f, 0.26f);
                // 碎石飞溅（4 块，抛物线）
                for (int i = 0; i < 4; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float spd = UnityEngine.Random.Range(3f, 6f);
                    CombatFxCore.Spawn(CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)],
                        targetPos, 0.1f, 0.55f, FxLayer.Top, 40)
                        .Color(c, new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.05f, 0.02f)
                        .Moving(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * spd, UnityEngine.Random.Range(2f, 4f), 2f, -4f);
                }
                CombatFxSound.Play(CombatFxSound.DropImpact, targetPos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] GroundSlam: " + e.Message);
            }
        }

        // ----------------------------------------------------- 雷法电链（v0.18.70）--

        /// <summary>
        /// 雷法电链：命中处放射 2~3 道锯齿电弧（短闪电，表现溅射连锁）。
        /// 适配 Chain 标签（引擎已实现 30% 溅射伤害，这里是溅射的视觉呈现）。
        /// 纯视觉方案，不遍历单位（避免依赖不确定的原版遍历 API）。
        /// </summary>
        public static void ChainArc(Actor victim)
        {
            try
            {
                EnsureArt();
                if (victim == null || !victim.isAlive()) return;
                Vector2 pos = AnchorOf(victim, victim.current_position);
                if (!CanFull(pos)) return;
                // v0.18.91：电弧从身体中心放射（脚底+0.17），原贴脚底弧光被地面截断
                pos.y += FxAnchors.BodyCenterOffset;
                Color c = new Color(0.55f, 0.82f, 1f);              // 雷蓝
                int arcs = 2 + UnityEngine.Random.Range(0, 2);
                for (int i = 0; i < arcs; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float len = UnityEngine.Random.Range(1.5f, 2.6f);
                    Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    // 每道电弧拆 2 段（中段抖动，贴合 Zap 折线观感）
                    Vector2 mid = pos + dir * len * 0.5f + new Vector2(
                        UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(-0.4f, 0.4f));
                    SpawnZap(pos, mid, c);
                    SpawnZap(mid, pos + dir * len, c);
                }
                // v0.27.60 卡通闪电主雷（粗锯齿+分支，垂直劈落点缀）
                var bolt = CombatFxCore.Spawn(CombatFxArt.ToonBolt, pos, 0.09f, 0.25f, FxLayer.Over, 37);
                if (bolt != null)
                {
                    bolt.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(0.10f, 0.22f);
                    bolt.Rot = UnityEngine.Random.Range(0f, 360f);
                }
                CombatFxSound.Play(CombatFxSound.HitMetal, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] ChainArc: " + e.Message);
            }
        }

        /// <summary>单道锯齿电弧：Zap 图元旋转朝向连线（宽=线长，高≈0.35 世界单位）。</summary>
        private static void SpawnZap(Vector2 from, Vector2 to, Color c)
        {
            Vector2 d = to - from;
            float dist = Mathf.Max(0.3f, d.magnitude);
            Vector2 dir = d / dist;
            var zap = CombatFxCore.Spawn(CombatFxArt.Zap, (from + to) * 0.5f, 0.09f, 0.22f, FxLayer.Over, 36);
            if (zap == null) return;
            zap.Color(c, new Color(c.r, c.g, c.b, 0f)).Sized(dist / 9f, dist * 0.05f);
            zap.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        }

        // ----------------------------------------------------- 领域展开（v0.18.70）--

        /// <summary>
        /// 领域展开：符文法阵环（旋转扩散 2 波）+ 圆周 4 根光柱（Blade 竖条，半透明）
        /// + 中心光斑。范围技能释放时调用，尺寸=影响范围（半透明不挡视野）。
        /// </summary>
        public static void DomainCircle(Vector2 pos, float radius, Color c, int pTier = 0)
        {
            try
            {
                EnsureArt();
                if (!CanFull(pos)) return;
                if (radius < 0.5f) radius = 0.5f;
            // v0.28.2：法阵强度（0=关 1=弱 2=标准）；弱档整体缩小 + 更淡，且视觉半径封顶 14 格防糊屏
            float circleStrength = Code.Core.GeneCultivationConfig.MagicCircleStrength;
            if (circleStrength <= 0.01f) return;
            if (radius > 14f) radius = 14f;
            float alpha = circleStrength >= 1.5f ? 1f : 0.55f;
                // 中心光斑（快速扩散淡出；v0.26.18 ×2）
                CombatFxCore.Spawn(CombatFxArt.Burst, pos, 0.08f, 0.5f, FxLayer.Behind, 3)
                    .Color(new Color(c.r, c.g, c.b, 0.4f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.38f, radius * 0.112f);
                // v0.27.60 漫画集中线背景（领域威压放射线，淡）
                CombatFxCore.Spawn(CombatFxArt.MangaFocusLines, pos, 0.08f, 0.5f, FxLayer.Behind, 4)
                    .Color(new Color(c.r, c.g, c.b, 0.25f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(radius * 0.5f, radius * 0.6f);
                // v0.28.29：三层叠加法阵（外圈缓转 + 内层反旋 + 轴向拉伸），优先用外部贴图 ui/fx_circle.png
                Sprite circleSprite = CombatFxArt.CustomCircle != null ? CombatFxArt.CustomCircle : CombatFxArt.DivineCircle;
                float baseScale = radius * (circleStrength >= 1.5f ? 0.95f : 0.78f);
                // v0.28.48：法阵层数/形态按阶位（低阶只有细环，高阶才叠到三层 + 地面纹路）
                int layers = pTier <= 5 ? 2 : 3;
                if (pTier > 0)
                {
                    try { ElementSigilFx.Show(pos, null, c, pTier, 1.1f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                }
                for (int layer = 0; layer < layers; layer++)
                {
                    var ring = CombatFxCore.Spawn(circleSprite, pos, 1f / 256f, 0.95f, layer == 0 ? FxLayer.Over : FxLayer.Ground, 26 - layer);
                    if (ring == null) continue;
                    float la = (layer == 0 ? 0.85f : 0.32f) * alpha;
                    ring.Color(new Color(c.r, c.g, c.b, la), new Color(c.r, c.g, c.b, 0f));
                    ring.Sized(baseScale * (1f + layer * 0.12f), baseScale * (1f + layer * 0.12f) * (1f - layer * 0.18f));
                    ring.Rot = layer * 12f;
                    ring.Spin = (layer == 1 ? -18f : 22f);
                }
                // 环外金色电弧
                for (int i = 0; i < 5; i++)
                {
                    float aa = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 bp2 = pos + new Vector2(Mathf.Cos(aa), Mathf.Sin(aa)) * baseScale * 0.42f;
                    var bolt = CombatFxCore.Spawn(CombatFxArt.ToonBolt, bp2, 0.09f, 0.26f, FxLayer.Top, 80);
                    if (bolt == null) continue;
                    bolt.Rot = aa * Mathf.Rad2Deg;
                    bolt.Color(new Color(1f, 0.95f, 0.7f, 0.9f), new Color(c.r, c.g, c.b, 0f));
                    bolt.Sized(baseScale * 0.30f, baseScale * 0.42f);
                }
                // v0.28.2 环上粒子：把"实心大圆"改成"细环 + 沿环流动的粒子"，减少挡视野
            int ringMotes = circleStrength >= 1.5f ? 12 : 8;
            for (int i = 0; i < ringMotes; i++)
            {
                float a = (Mathf.PI * 2f / ringMotes) * i;
                Vector2 start = pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius * 0.45f;
                Vector2 tangent = new Vector2(-Mathf.Sin(a), Mathf.Cos(a));
                var mote = CombatFxCore.Spawn(CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)],
                    start, 0.1f, 0.5f + UnityEngine.Random.Range(0f, 0.2f), FxLayer.Over, 28);
                if (mote == null) continue;
                mote.Color(new Color(c.r, c.g, c.b, 0.85f), new Color(c.r, c.g, c.b, 0f))
                    .Sized(0.05f * alpha, 0.02f)
                    .Moving(tangent * (2.2f + radius * 0.12f), 0f, 2.5f, 0f);
            }
            // 圆周 4 根光柱（Blade 竖条，半透明；v0.26.18 外移+加粗 ×2）
                for (int i = 0; i < 4; i++)
                {
                    float a = 45f + i * 90f;
                    Vector2 bp = pos + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * radius * 1.24f;
                    var beam = CombatFxCore.Spawn(CombatFxArt.Blade, bp, 0.08f, 0.7f, FxLayer.Behind, 4);
                    if (beam == null) continue;
                    beam.Color(new Color(c.r, c.g, c.b, 0.32f), new Color(c.r, c.g, c.b, 0f))
                             .Sized(radius * 0.12f, radius * 0.04f);
                    beam.Rot = a;                                    // Blade 横向 → 旋转成竖/斜光柱
                }
                CombatFxSound.Play(CombatFxSound.Powerup, pos);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] DomainCircle: " + e.Message);
            }
        }

    }
}
