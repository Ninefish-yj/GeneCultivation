// ============================================================
// 文件: DSTerrainDestruction.Blast.cs
// 职责: 地形破坏执行——破坏规模推算、爆炸/沟壑/熔岩注册与冷却
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Combat
{
    public static partial class DSTerrainDestruction
    {
        /// <summary>境界 tier → 基础破坏深度（0..4）。按《基因修炼》13 档境界体系设计：
        /// 深度语义 = 烧焦(1) → 炸坑降格(2) → 地裂(3) → 岩浆/崩裂(4)；
        /// 13 档差异化由「深度 × 13 档范围乘子 × 岩浆阈值(11 阶起)」共同实现，每档可感知递进。</summary>
        public static int ForceForTier(int tier)
        {
            // v0.21.15 门槛下调+力度提升（用户反馈"境界太高/力度不够"）：
            //   凡/玄 4 阶起即有焦痕（不再是 6 阶前完全无破坏），6 阶起炸坑、9 阶地裂、11 阶岩浆、13 阶天地崩裂
            if (tier >= 13) return 4;   // 13 超神：天地崩裂
            if (tier >= 11) return 4;   // 11-12 登神/真神：焚山煮海（岩浆起步，force 顶格）
            if (tier >= 9) return 3;    // 9-10 圣体：地裂（force 3=深烧焦+降格，无岩浆——岩浆 11 阶才解锁）
            if (tier >= 6) return 2;    // 6-8 灵体/使徒：炸坑
            if (tier >= 4) return 1;    // 4-5 突变者/玄体：焦痕
            return 0;                   // 1-3 凡体聚气：不动大地
        }

        /// <summary>最终破坏力（基础 + 轻重调整，夹到 0..4）。</summary>
        public static int FinalForce(int tier, DestructionScale scale, int extra = 0)
        {
            int f = ForceForTier(tier);
            switch (scale)
            {
                case DestructionScale.Light: f--; break;
                case DestructionScale.Heavy: f++; break;
                case DestructionScale.Ultimate: f += 2; break;
            }
            return Mathf.Clamp(f + extra, 0, 4);
        }

        /// <summary>13 档境界 → 破坏半径乘子（每档递增，1-3 聚气无破坏）。
        /// 差异化：4-5 焦痕 1.05→1.15；6-8 炸坑 1.25→1.45；9-10 地裂 1.55→1.70；
        /// 11 登神 1.85 → 12 真神 2.00 → 13 超神 2.20（天地崩裂，clamp 16 格上限）。</summary>
        private static readonly float[] TierRadiusMul =
        {
            1.00f, 1.00f, 1.00f,   // 1-3 凡体
            1.05f, 1.15f,          // 4-5 突变者/玄体
            1.25f, 1.35f, 1.45f,   // 6-8 灵体/使徒
            1.55f, 1.70f,          // 9-10 圣体
            1.85f, 2.00f, 2.20f    // 11-13 登神/真神/超神
        };

        /// <summary>影响范围缩放：13 档境界乘子与轻重共同决定（半径随档位每档递增）。</summary>
        private static float ScaleRadius(int tier, DestructionScale scale, float baseR)
        {
            float k = scale == DestructionScale.Light ? 0.7f : scale == DestructionScale.Heavy ? 1.3f : 1.8f;
            float tierK = TierRadiusMul[Mathf.Clamp(tier - 1, 0, 12)];
            return Mathf.Clamp(baseR * tierK * k, 0.6f, 16f);
        }

        /// <summary>岩浆解锁门槛：11 阶（登神）起才岩浆化——9-10 圣体地裂但不动地火，符合世界观。</summary>
        // ============================================================
        // v0.26.82：我们打出来的岩浆登记 + 自然冷却
        // 问题：地形破坏把大片陆地变岩浆，战后没人修，世界变成岩浆海；
        // 处理：记录我们自己造的岩浆地块，N 年后自动冷却回陆地（可配 0 = 不冷却）
        // ============================================================
        private struct LavaRecord { public int X; public int Y; public double Time; }
        private static readonly System.Collections.Generic.List<LavaRecord> _ourLava = new System.Collections.Generic.List<LavaRecord>();

        /// <summary>登记一块"我们造的岩浆"（供自然冷却回收）</summary>
        private static void RegisterOurLava(WorldTile pTile)
        {
            try
            {
                if (pTile == null || World.world == null) return;
                _ourLava.Add(new LavaRecord { X = pTile.pos.x, Y = pTile.pos.y, Time = World.world.getCurWorldTime() });
                if (_ourLava.Count > 4000) _ourLava.RemoveRange(0, 1000);   // 防无限增长
            }
            catch (Exception) { }
        }

        /// <summary>年度冷却：把超过年限的自家岩浆冷却回陆地。年限来自配置 LavaCoolYears（0 = 不冷却）</summary>
        public static int CoolOldLava()
        {
            int cooled = 0;
            try
            {
                if (World.world == null || _ourLava.Count == 0) return 0;
                float years = Code.Core.GeneCultivationConfig.LavaCoolYears;
                if (years <= 0f) return 0;
                double now = World.world.getCurWorldTime();
                double limit = years * 60.0;   // 1 年 = 60 秒游戏时间
                for (int i = _ourLava.Count - 1; i >= 0; i--)
                {
                    var rec = _ourLava[i];
                    if (now - rec.Time < limit) continue;
                    _ourLava.RemoveAt(i);
                    try
                    {
                        var tile = World.world.GetTileSimple(rec.X, rec.Y);
                        if (tile == null) continue;
                        if (tile.Type != null && !tile.Type.liquid) continue;   // 已被别的机制改过就不动
                        try { LavaHelper.coolDownLava(tile); } catch (Exception) { }
                        try { LavaHelper.removeLava(tile); } catch (Exception) { }
                        cooled++;
                    }
                    catch (Exception) { }
                }
                if (cooled > 0) Code.Core.DSDebug.Verbose($"[地形冷却] 已冷却 {cooled} 块岩浆（年限 {years:F0} 年）");
            }
            catch (Exception e) { Code.Core.DSDebug.Verbose("[地形冷却] 跳过: " + e.Message); }
            return cooled;
        }

        private static bool MagmaUnlocked(int tier) { return tier >= 11; }

        /// <summary>
        /// 圆形破坏（Blast）：force≥1 才动手；force 2+ 炸坑降格，3+ 地裂，4 二次降格（"陆地打没"）；
        /// 岩浆化需 fire 且 force≥3 且境界≥11（登神解锁地火）。keep 为施法者脚下——只烧焦、绝不挖/岩浆（保护立足）。
        /// </summary>
        public static int Blast(Actor by, Vector2 at, float baseRadius, DestructionScale scale,
            Vector2? keep = null, bool fire = true, int extra = 0)
        {
            if (World.world == null) return 0;
            int tier = by != null ? Code.Data.CultivationData.GetRealmTier(by) : 0;
            int force = FinalForce(tier, scale, extra);
            if (force <= 0) return 0;
            float r = ScaleRadius(tier, scale, baseRadius);
            int count = 0;
            int minX = Mathf.Max(0, (int)(at.x - r));
            int maxX = Mathf.Min(MapBox.width - 1, (int)(at.x + r));
            int minY = Mathf.Max(0, (int)(at.y - r));
            int maxY = Mathf.Min(MapBox.height - 1, (int)(at.y + r));
            bool magma = fire && force >= 3 && MagmaUnlocked(tier);
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (Vector2.Distance(at, new Vector2(x, y)) > r) continue;
                    // 边缘衰减：轻击只在近中心动手
                    float edge = 1f - Vector2.Distance(at, new Vector2(x, y)) / r;
                    if (force <= 1 && UnityEngine.Random.value > 0.4f + edge * 0.6f) continue;
                    if (keep.HasValue && Vector2.Distance(keep.Value, new Vector2(x, y)) < 1.2f) continue;
                    if (ApplyForceToTile(x, y, force, magma)) count++;
                }
            }
            if (count > 0)
            {
                try { World.world.resetRedrawTimer(); } catch { }
                Quake(force, at);
            }
            return count;
        }

        /// <summary>
        /// 直线裂缝（Furrow）：从 a 到 b 沿线裂开成沟壑（十字采样，宽≈width），
        /// 土/空间/重击系专属。keep 脚下保护。
        /// </summary>
        public static int Furrow(Actor by, Vector2 a, Vector2 b, float width, DestructionScale scale,
            Vector2? keep = null, int extra = 0)
        {
            if (World.world == null) return 0;
            int tier = by != null ? Code.Data.CultivationData.GetRealmTier(by) : 0;
            int force = FinalForce(tier, scale, extra);
            if (force <= 0) return 0;
            float w = Mathf.Clamp(width * (tier >= 13 ? 1.7f : tier >= 11 ? 1.4f : tier >= 9 ? 1.25f : 1f), 0.5f, 6f);
            Vector2 dir = b - a;
            float dist = dir.magnitude;
            if (dist < 0.5f) dist = 1f;
            dir /= dist;
            int steps = Mathf.CeilToInt(dist / w);
            bool magma = force >= 3 && MagmaUnlocked(tier);
            int count = 0;
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = a + dir * (w * i);
                for (int ox = -1; ox <= 1; ox++)
                {
                    for (int oy = -1; oy <= 1; oy++)
                    {
                        if (ox != 0 && oy != 0) continue;   // 十字采样成线
                        int x = (int)(p.x + ox);
                        int y = (int)(p.y + oy);
                        if (x < 0 || y < 0 || x >= MapBox.width || y >= MapBox.height) continue;
                        if (keep.HasValue && Vector2.Distance(keep.Value, new Vector2(x, y)) < 1.2f) continue;
                        // 裂缝主体比 Blast 深一档（开沟），岩浆随 force
                        if (ApplyForceToTile(x, y, Mathf.Max(1, force), magma)) count++;
                    }
                }
            }
            if (count > 0)
            {
                try { World.world.resetRedrawTimer(); } catch { }
                Quake(force, a);
            }
            return count;
        }

        private static float _lastQuakeReal;       // v0.25.83 震屏间隔门禁（真实时间）
        private static float _lastQuakeIntensity; // v0.25.83 间隔内已震强度（更强才替换）

        /// <summary>相机震动（Quake）：按破坏力分级，只有进入镜头附近才震。</summary>
        public static void Quake(int force, Vector2 at)
        {
            if (World.world == null || force <= 0) return;
            if (!Code.Combat.Fx.FxShakeGate.Enabled) return;   // v0.59.27：屏幕震动总闸关闭
            try
            {
                Camera cam = Camera.main;
                if (cam == null) return;
                Vector3 sp = cam.WorldToScreenPoint(new Vector3(at.x, at.y, 0f));
                if (sp.z < 0f || sp.x < -200f || sp.x > Screen.width + 200f ||
                    sp.y < -200f || sp.y > Screen.height + 200f) return;
                float intensity = 0.1f + force * 0.14f;      // 0.1→0.66，重击才明显
                float duration = 0.14f + force * 0.18f;      // 0.14→0.86s
                // v0.25.83：0.45s 间隔门禁——群战/连招/多次地形破坏不再连续震屏；
                // 间隔内仅当新震动更强才替换（保留重击震感，过滤小震刷屏）。
                float now = UnityEngine.Time.realtimeSinceStartup;
                if (now - _lastQuakeReal < 0.45f)
                {
                    if (intensity <= _lastQuakeIntensity) return;
                    _lastQuakeIntensity = intensity;
                    _lastQuakeReal = now;
                    Code.Combat.Fx.FxShakeGate.Request(duration, 0.04f, intensity);
                    return;
                }
                _lastQuakeReal = now;
                _lastQuakeIntensity = intensity;
                Code.Combat.Fx.FxShakeGate.Request(duration, 0.04f, intensity);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[地形破坏] Quake 异常: " + e.Message);
            }
        }

        /// <summary>对单格按力度应用破坏（force 2+ 降格、3+ 岩浆、4 二次降格）。
        /// v0.45.17：加深破坏深度——force=1边缘也降格、force=2降两次、force=3降两次</summary>
        private static bool ApplyForceToTile(int x, int y, int force, bool magma)
        {
            WorldTile tile = World.world.GetTileSimple(x, y);
            if (tile == null || !IsTileRenderSafe(tile)) return false;
            try { if (!MapAction.checkTileDamageGaiaCovenant(tile, true)) return false; } catch { return false; }
            if (tile.Type != null && tile.Type.liquid) return false;
            bool changed = false;
            if (force >= 1)
            {
                try
                {
                    // 轻量烧焦（不带 shake：震动由 Blast/Furrow 统一 Quake 触发）
                    // v0.45.17：加热从8+force*4调到12+force*5（折中：比原来高但不太高）
                    TerraformOptions opt = new TerraformOptions
                    {
                        explode_tile = true,
                        damage_buildings = true,
                        add_burned = true,
                        add_heat = 12 + force * 5
                    };
                    MapAction.explodeTile(tile, 0f, 1f, tile, opt);
                    changed = true;
                }
                catch { }
            }
            // v0.45.17：force=1 边缘格小概率降格（让4-5阶也能看到坑；20%折中）
            if (force >= 1 && CanDecrease(tile) && UnityEngine.Random.value < 0.20f)
            {
                try { MapAction.decreaseTile(tile, false, "flash"); tile = RefreshTileRef(tile); changed = true; } catch { }
            }
            if (force >= 2 && CanDecrease(tile))
            {
                try { MapAction.decreaseTile(tile, false, "flash"); tile = RefreshTileRef(tile); changed = true; } catch { }
            }
            // v0.45.17：force=3 也降两次（原来只降一次，不够深）
            if (force >= 3 && tile != null && CanDecrease(tile))
            {
                try { MapAction.decreaseTile(tile, false, "flash"); tile = RefreshTileRef(tile); changed = true; } catch { }
            }
            if (magma && tile != null && IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.45f)
            {
                try { LavaHelper.addLava(tile); RegisterOurLava(tile); changed = true; } catch { }
            }
            if (force >= 4 && tile != null && CanDecrease(tile))
            {
                try { MapAction.decreaseTile(tile, false, "flash"); changed = true; } catch { }
            }
            return changed;
        }
    }
}
