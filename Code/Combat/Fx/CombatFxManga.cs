// ============================================================
// 战斗表现层 · 漫画/动画语法（v0.28.24）
// 目标：让命中/施法读起来像"分镜"，而不是单纯的粒子喷发。
//   PanelFlash —— 漫画式"白闪 + 放射集中线 + 双层冲击环"（一帧定格的强冲击）
//   Emphasis   —— 强调记号：锯齿/刃光/星芒叠出"拟声词块"的形状（不依赖字体）
//   Sparkle    —— 施法前的动画式"キラ"星芒（环绕闪烁）
//   Swoosh     —— 冲刺/位移的空气刃（沿运动方向拉长）
// 全部走 CombatFxCore 池化粒子，无新贴图、无字体依赖。
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class CombatFxManga
    {
        // ---- v0.28.26：把图库里"画好但从没上场"的动漫图元接进战斗 ----
        // 这些图元（MangaSlash / MangaPunchStar / MangaFlame / MangaIceBurst / ToonBolt /
        // MangaShatter / MangaBeam / MangaRingSpeed / SpeedStar / MangaPoof / Halftone）
        // 之前 10/17 是从未被引用的死资源，所以观感一直像"通用粒子"。

        /// <summary>命中主图元：拳击星 / 爆星（按伤害与境界抬升）</summary>
        public static void HitStar(Vector2 pos, Color c, int tier, float damage)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 0.6f)) return;
                int t = Mathf.Clamp(tier, 1, 13);
                bool heavy = damage >= 1200f || t >= 11;
                // v0.28.35：优先用逐帧动画爆星（形状随时间变化，不再是一张静态图）
                Sprite[] anim = CombatFxArt.AnimBurst;
                var p = anim != null && anim.Length > 0
                    ? CombatFxCore.Spawn(anim, pos, 1f / 96f, heavy ? 0.42f : 0.30f, FxLayer.Top, 96)
                    : CombatFxCore.Spawn(heavy ? CombatFxArt.MangaBurstStar : CombatFxArt.MangaPunchStar, pos, 0.1f, heavy ? 0.22f : 0.16f, FxLayer.Top, 96);
                if (p == null) return;
                p.Spin = UnityEngine.Random.Range(-40f, 40f);
                p.Color(new Color(1f, 1f, 1f, 0.95f), new Color(c.r, c.g, c.b, 0f));
                p.Sized(heavy ? 1.1f + t * 0.05f : 0.7f + t * 0.03f, heavy ? 2.0f + t * 0.08f : 1.2f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>斩击：真正的新月刀光图元（MangaSlash），替代通用 Slash</summary>
        public static void Slash(Vector2 pos, float angleDeg, Color c, int tier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 0.8f)) return;
                int t = Mathf.Clamp(tier, 1, 13);
                Sprite[] anim2 = CombatFxArt.AnimSlash;
                var p = anim2 != null && anim2.Length > 0
                    ? CombatFxCore.Spawn(anim2, pos, 1f / 96f, 0.28f, FxLayer.Top, 95)
                    : CombatFxCore.Spawn(CombatFxArt.MangaSlash, pos, 0.1f, 0.2f, FxLayer.Top, 95);
                if (p == null) return;
                p.Rot = angleDeg + UnityEngine.Random.Range(-6f, 6f);
                p.Spin = UnityEngine.Random.Range(-30f, 30f);
                p.Color(new Color(1f, 1f, 1f, 0.9f), new Color(c.r, c.g, c.b, 0f));
                p.Sized(0.6f + t * 0.03f, 1.4f + t * 0.06f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>按原素选图元：火→MangaFlame、冰→MangaIceBurst、雷→ToonBolt，其它→爆星</summary>
        public static void ElementBurst(Vector2 pos, Color c, int tier, string elementId)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 0.8f)) return;
                int t = Mathf.Clamp(tier, 1, 13);
                Sprite sprite = CombatFxArt.MangaPunchStar;
                string id = elementId == null ? string.Empty : elementId.ToLowerInvariant();
                if (id.Contains("fire") || id.Contains("flame") || id.Contains("lava")) sprite = CombatFxArt.MangaFlame;
                else if (id.Contains("ice") || id.Contains("frost") || id.Contains("water")) sprite = CombatFxArt.MangaIceBurst;
                else if (id.Contains("thunder") || id.Contains("lightning") || id.Contains("zap")) sprite = CombatFxArt.ToonBolt;

                // v0.28.38：元素爆点缩小并挪到底层，避免火焰图元糊住主体与地面法阵
                var p = CombatFxCore.Spawn(sprite, pos, 0.09f, 0.24f, FxLayer.Behind, 60);
                if (p == null) return;
                p.Spin = UnityEngine.Random.Range(-60f, 60f);
                p.Color(new Color(c.r, c.g, c.b, 0.55f), new Color(c.r, c.g, c.b, 0f));
                p.Sized(0.45f + t * 0.02f, 1.05f + t * 0.05f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>地形/重击碎裂：MangaShatter（碎片状冲击）</summary>
        public static void Shatter(Vector2 pos, Color c, float radius)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 1f)) return;
                var p = CombatFxCore.Spawn(CombatFxArt.MangaShatter, pos, 0.1f, 0.34f, FxLayer.Ground, 60);
                if (p == null) return;
                p.Spin = UnityEngine.Random.Range(-90f, 90f);
                p.Color(new Color(c.r, c.g, c.b, 0.9f), new Color(c.r, c.g, c.b, 0f));
                p.Sized(0.6f, Mathf.Clamp(radius * 0.55f, 1.2f, 7f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>高阶光束：MangaBeam（竖长光柱，登神/远程）</summary>
        public static void Beam(Vector2 pos, Color c, int tier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 1f)) return;
                int t = Mathf.Clamp(tier, 1, 13);
                // v0.28.69：光束细化——细芯 + 半透明外柱（原来 0.7+ 太粗）
                var core = CombatFxCore.Spawn(CombatFxArt.MangaBeam, pos, 0.1f, 0.22f, FxLayer.Behind, 94);
                if (core != null)
                {
                    core.Color(new Color(1f, 1f, 1f, 0.95f), new Color(c.r, c.g, c.b, 0f));
                    core.Sized(0.22f + t * 0.012f, 0.6f + t * 0.03f);
                }
                var p = CombatFxCore.Spawn(CombatFxArt.MangaBeam, pos, 0.1f, 0.3f, FxLayer.Behind, 92);
                if (p != null)
                {
                    p.Color(new Color(c.r, c.g, c.b, 0.5f), new Color(c.r, c.g, c.b, 0f));
                    p.Sized(0.42f + t * 0.025f, 1.5f + t * 0.08f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        /// <summary>闪现/位移消失：MangaPoof（团状烟）+ SpeedStar（速度星）</summary>
        public static void Poof(Vector2 pos, Color c)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 0.8f)) return;
                var p = CombatFxCore.Spawn(CombatFxArt.MangaPoof, pos, 0.12f, 0.28f, FxLayer.Behind, 34);
                if (p != null)
                    p.Color(new Color(1f, 1f, 1f, 0.7f), new Color(c.r, c.g, c.b, 0f)).Sized(0.8f, 1.8f);
                var s = CombatFxCore.Spawn(CombatFxArt.SpeedStar, pos, 0.1f, 0.24f, FxLayer.Top, 36);
                if (s != null)
                    s.Color(new Color(1f, 1f, 1f, 0.9f), new Color(c.r, c.g, c.b, 0f)).Sized(0.5f, 0.05f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>领域/结界底纹：Halftone（网点）代替纯色环</summary>
        public static void HalftoneFloor(Vector2 pos, Color c, float radius)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 1f)) return;
                var p = CombatFxCore.Spawn(CombatFxArt.Halftone, pos, 0.1f, 0.9f, FxLayer.Ground, 20);
                if (p == null) return;
                p.Spin = 12f;
                p.Color(new Color(c.r, c.g, c.b, 0.5f), new Color(c.r, c.g, c.b, 0f));
                p.Sized(0.3f, Mathf.Clamp(radius * 0.5f, 1.2f, 6f));
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>漫画式冲击：白闪 + 集中线 + 双层环（只在高伤害/高阶触发）</summary>
        public static void PanelFlash(Vector2 pos, Color c, int tier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 1f)) return;
                int t = Mathf.Clamp(tier, 1, 13);

                // 1) 白闪：一帧级短白，盖住命中点（夸张的"戛"感）
                CombatFxCore.Spawn(CombatFxArt.White, pos, 0.5f, 0.07f, FxLayer.Cine, 90)
                .Color(new Color(1f, 1f, 1f, 0.42f), new Color(1f, 1f, 1f, 0f))   // v0.28.69：白闪减淡
                .Sized(1.6f + t * 0.10f, 0.9f + t * 0.06f);

                // 2) 集中线：一圈放射短线，快速拉长淡出（漫画速度线）
                int rays = 6 + Mathf.Min(6, t);   // v0.28.57：减少集中线数量
                for (int i = 0; i < rays; i++)
                {
                    float a = (Mathf.PI * 2f / rays) * i + UnityEngine.Random.Range(-0.08f, 0.08f);
                    Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    var line = CombatFxCore.Spawn(CombatFxArt.Blade, pos + dir * 0.15f, 0.12f,
                        0.16f + UnityEngine.Random.Range(0f, 0.06f), FxLayer.Top, 88);
                    if (line == null) continue;
                    line.Rot = a * Mathf.Rad2Deg - 90f;
                    line.Color(new Color(c.r, c.g, c.b, 0.9f), new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.05f, 0.9f + t * 0.04f)   // v0.28.57：线长收短
                        .Moving(dir * (7f + t * 0.6f), 0f, 9f, 0f);
                }

                // 3) 双层冲击环：内层快、外层慢（动画的"咚"+余波）
                var ring = CombatFxCore.Spawn(CombatFxArt.Shocks[UnityEngine.Random.Range(0, CombatFxArt.Shocks.Length)],
                    pos, 0.1f, 0.34f, FxLayer.Over, 70);
                if (ring != null)
                    ring.Color(new Color(c.r, c.g, c.b, 0.95f), new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.5f, 3.4f + t * 0.25f);
                Sprite[] anim3 = CombatFxArt.AnimRing;
                var ring2 = anim3 != null && anim3.Length > 0
                    ? CombatFxCore.Spawn(anim3, pos, 1f / 96f, 0.55f, FxLayer.Ground, 68)
                    : CombatFxCore.Spawn(CombatFxArt.Rings[UnityEngine.Random.Range(0, CombatFxArt.Rings.Length)],
                        pos, 0.1f, 0.6f, FxLayer.Ground, 68);
                if (ring2 != null)
                    ring2.Color(new Color(c.r, c.g, c.b, 0.55f), new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.8f, 5.2f + t * 0.35f);
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>强调记号：锯齿 + 刃光 + 星芒叠出"拟声词块"（漫画拟音区的替代）</summary>
        public static void Emphasis(Vector2 pos, Color c, int tier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 1f)) return;
                int t = Mathf.Clamp(tier, 1, 13);

                // 锯齿主笔（斜向，短促）
                for (int i = 0; i < 2 + Mathf.Min(3, t / 5); i++)
                {
                    var zap = CombatFxCore.Spawn(CombatFxArt.Zap, pos + new Vector2(
                        UnityEngine.Random.Range(-0.2f, 0.2f), UnityEngine.Random.Range(-0.15f, 0.25f)),
                        0.14f, 0.22f, FxLayer.Top, 92);
                    if (zap == null) continue;
                    zap.Rot = UnityEngine.Random.Range(-35f, 35f);
                    zap.Spin = UnityEngine.Random.Range(-90f, 90f);
                    zap.Color(new Color(1f, 1f, 1f, 0.95f), new Color(c.r, c.g, c.b, 0f))
                        .Sized(1.1f + t * 0.07f, 0.7f);
                }

                // 刃光横切（"シャ"）
                var slash = CombatFxCore.Spawn(CombatFxArt.Slash, pos, 0.1f, 0.2f, FxLayer.Top, 94);
                if (slash != null)
                {
                    slash.Rot = UnityEngine.Random.Range(-25f, 25f);
                    slash.Color(new Color(c.r, c.g, c.b, 0.9f), new Color(1f, 1f, 1f, 0f))
                        .Sized(0.5f, 2.8f + t * 0.12f);
                }

                // 星芒点（キラ）
                for (int i = 0; i < 3; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    Vector2 p = pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * UnityEngine.Random.Range(0.25f, 0.7f);
                    CombatFxCore.Spawn(CombatFxArt.Glint, p, 0.1f, 0.3f, FxLayer.Top, 90)
                        .Color(new Color(1f, 1f, 0.95f, 0.9f), new Color(1f, 1f, 1f, 0f))
                        .Sized(0.18f, 0.02f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>施法前星芒：动画里"蓄力发光"的キラ感（围绕单位缓慢上浮）</summary>
        public static void Sparkle(Vector2 pos, Color c, int tier)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pos, 0.6f)) return;
                int n = 3 + Mathf.Min(4, Mathf.Clamp(tier, 1, 13) / 4);
                for (int i = 0; i < n; i++)
                {
                    float a = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                    float r = UnityEngine.Random.Range(0.2f, 0.55f);
                    Vector2 p = pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                    var s = CombatFxCore.Spawn(CombatFxArt.Glint, p, 0.1f,
                        0.45f + UnityEngine.Random.Range(0f, 0.25f), FxLayer.Over, 40);
                    if (s == null) continue;
                    s.Spin = UnityEngine.Random.Range(60f, 160f);
                    s.Color(new Color(1f, 1f, 1f, 0.95f), new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.22f, 0.05f)
                        .Moving(new Vector2(0f, 0.5f), 0.2f, 0.8f, 0f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>冲刺/位移的空气刃：沿方向拉长的白色刃状拖尾</summary>
        public static void Swoosh(Vector2 from, Vector2 to, Color c)
        {
            try
            {
                Vector2 d = to - from;
                if (d.sqrMagnitude < 0.0001f) return;
                Vector2 dir = d.normalized;
                float len = d.magnitude;
                int n = Mathf.Clamp(Mathf.RoundToInt(len * 1.5f), 2, 8);
                for (int i = 0; i < n; i++)
                {
                    Vector2 p = from + d * ((i + 0.5f) / n);
                    if (!CombatFxCore.OnScreen(p, 0.4f)) continue;
                    var w = CombatFxCore.Spawn(CombatFxArt.WindArc, p, 0.1f, 0.28f, FxLayer.Behind, 30);
                    if (w == null) continue;
                    w.Rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    w.Color(new Color(1f, 1f, 1f, 0.6f), new Color(c.r, c.g, c.b, 0f))
                        .Sized(0.7f + len * 0.15f, 0.25f)
                        .Moving(dir * (3f + len), 0f, 4f, 0f);
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
