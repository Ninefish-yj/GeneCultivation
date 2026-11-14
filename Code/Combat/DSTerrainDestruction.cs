// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Combat
{
    /// <summary>
    /// 地形破坏类型枚举
    /// </summary>
    public enum TerrainDestructionType
    {
        /// <summary>能量风暴型：烧焦+点火+加热+移除龙卷风</summary>
        EnergyStorm = 0,
        /// <summary>维度打击型：降低高度+移除液体+生成坑洞</summary>
        DimensionalStrike = 1,
        /// <summary>神罚型：全屏烧焦+点火+屏幕震动+加热</summary>
        DivinePunishment = 2,
        /// <summary>通用型：烧焦+少量加热</summary>
        Generic = 3,
        /// <summary>火系型：打出去地面直接变岩浆（v0.44.3）</summary>
        FireLava = 4
    }

    /// <summary>
    /// 地形破坏系统（重制版）
    /// 使用原版游戏的 TerraformOptions 和 MapAction API
    /// </summary>
    /// <summary>v0.28.39：破坏形状——让地形破坏顺着特效走，而不是永远一个圆</summary>
    public enum DestructionShape
    {
        Circle,   // 圆形（爆炸）
        Ring,     // 环带（领域/冲击波）
        Arc,      // 扇形弧（斩击）
        Line,     // 直线（突进/光束）
        Spokes    // 放射辐条（碎片风暴）
    }

    public static class DSTerrainDestruction
    {
        // 地形破坏的冷却时间（避免频繁破坏同一区域）
        // v0.47.0：键从 "x_y" 字符串改为 long 位组合——原来每格每击都拼一次字符串 + 哈希，
        // 一次半径 16 的破坏就是上千次字符串分配。
        private static readonly HashSet<long> _recentlyDestroyed = new HashSet<long>();
        private static readonly List<int> _cooldownPruneBuf = new List<int>(64);
        private static long TileKey(int x, int y) => ((long)x << 32) | (uint)y;
        private static float _lastCleanupTime = 0f;
        // v0.28.76：遮罩像素缓存 + 位置冷却（避免每击 GetPixels32 拖垮帧率与粒子预算）
        public static readonly Dictionary<Texture2D, Color32[]> MaskPixelCache = new Dictionary<Texture2D, Color32[]>();
        public static readonly Dictionary<int, float> TerrainCooldown = new Dictionary<int, float>();

        // ============================================================
        // 公共接口
        // ============================================================

        /// <summary>
        /// 在指定位置周围破坏地形
        /// </summary>
        /// <param name="center">中心位置</param>
        /// <param name="radius">破坏半径（格）</param>
        /// <param name="destructionChance">每个地块的破坏概率（0-1）</param>
        /// <param name="destructionType">破坏类型</param>
        /// <param name="caster">施法者（用于敌友判断和盖亚契约）</param>
        /// <returns>破坏的地块数量</returns>
        public static int DestroyTerrain(
            Vector2 center,
            float radius,
            float destructionChance,
            TerrainDestructionType destructionType = TerrainDestructionType.Generic,
            Actor caster = null,
            DestructionShape shape = DestructionShape.Circle,
            float angleDeg = 0f)
        {
            if (World.world == null || radius <= 0f || destructionChance <= 0f) return 0;

            // 清理过期的冷却记录（每60秒清理一次）
            if (Time.time - _lastCleanupTime > 60f)
            {
                _recentlyDestroyed.Clear();
                // v0.47.3：TerrainCooldown 原来只增不减（长时间高倍速挂机会线性涨），
                // 这里顺手把 60 秒前的条目一起清掉（值是 realtimeSinceStartup 时间戳）。
                if (TerrainCooldown.Count > 0)
                {
                    float nowT = Time.realtimeSinceStartup;
                    _cooldownPruneBuf.Clear();
                    foreach (var kv in TerrainCooldown)
                        if (nowT - kv.Value > 60f) _cooldownPruneBuf.Add(kv.Key);
                    for (int i = 0; i < _cooldownPruneBuf.Count; i++) TerrainCooldown.Remove(_cooldownPruneBuf[i]);
                    _cooldownPruneBuf.Clear();
                }
                _lastCleanupTime = Time.time;
            }

            int destroyedCount = 0;
            var hitTiles = new System.Collections.Generic.List<Vector2>(64);
            System.Random random = new System.Random();

            try
            {
                // 获取中心地块
                WorldTile centerTile = World.world.GetTileSimple((int)center.x, (int)center.y);
                if (centerTile == null) return 0;

                // 构建地形改造配置
                TerraformOptions options = BuildTerraformOptions(destructionType);

                // 遍历范围内的地块
                int minX = Mathf.Max(0, (int)(center.x - radius));
                int maxX = Mathf.Min(MapBox.width - 1, (int)(center.x + radius));
                int minY = Mathf.Max(0, (int)(center.y - radius));
                int maxY = Mathf.Min(MapBox.height - 1, (int)(center.y + radius));

                for (int x = minX; x <= maxX; x++)
                {
                    for (int y = minY; y <= maxY; y++)
                    {
                        // v0.28.39：形状判定（圆/环/扇形/直线/辐条）
                        float dist;
                        if (!InShape(center, x, y, radius, shape, angleDeg, out dist)) continue;

                        // 概率检查（中心地块必破，边缘线性递减）
                        float adjustedChance = Mathf.Lerp(1f, destructionChance * 0.5f, Mathf.Clamp01(dist / radius));
                        if (random.NextDouble() > adjustedChance) continue;

                        // 冷却检查
                        long tileKey = TileKey(x, y);
                        if (_recentlyDestroyed.Contains(tileKey)) continue;

                        // 获取地块
                        WorldTile tile = World.world.GetTileSimple(x, y);
                        if (tile == null) continue;

                        // 应用地形破坏
                        if (ApplyDestructionToTile(tile, destructionType, options, caster))
                        {
                            _recentlyDestroyed.Add(tileKey);
                            destroyedCount++;
                            // v0.28.57：记录实际破坏点，供逐格裂纹 decal 使用
                            if (hitTiles.Count < 96) hitTiles.Add(new Vector2(x, y));
                        }
                    }
                }

                // 重置重绘计时器（让地形变化立即显示）
                if (destroyedCount > 0)
                {
                    try { World.world.resetRedrawTimer(); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                    // v0.27.17 地形裂口（用户反馈"破坏地形没有裂口就纯打一块地方"）：贴地放射裂纹特效 + 真实降格裂缝
                    SpawnDestructionDecals(center, radius, hitTiles);   // v0.28.57：逐格贴地裂纹（跟随破坏形状）
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose($"[地形破坏] DestroyTerrain 异常: {e.Message}");
            }

            return destroyedCount;
        }

        /// <summary>v0.27.17 地形裂口：破坏后中心贴地放射裂纹特效 + 沿 6 方向把外圈地块降格形成真实裂缝。
        /// 效果：重击地面"啪"地放射裂开，不再是纯打一块地方；程序化图案零素材成本。</summary>
        /// <summary>v0.28.64：**按特效纹理破坏**——直接采样该特效精灵的 alpha 作为破坏遮罩，
        /// 所以地面的破坏图案与画面上看到的光效形状完全一致（不再用几何形状近似）。
        /// 纹理不可读时回退为圆形。</summary>
        public static int DestroyTerrainMasked(UnityEngine.Sprite mask, Vector2 center, float radius,
            float destructionChance, TerrainDestructionType destructionType = TerrainDestructionType.Generic,
            Actor caster = null)
        {
            int count = 0;
            try
            {
                if (mask == null || mask.texture == null) return DestroyTerrain(center, radius, destructionChance, destructionType, caster);

                Texture2D tex = mask.texture;
                int w = tex.width, h = tex.height;
                Color32[] px = null;
                if (!MaskPixelCache.TryGetValue(tex, out px)) { try { px = tex.GetPixels32(); } catch (System.Exception) { px = null; } if (px != null) MaskPixelCache[tex] = px; }
                if (px == null || px.Length < w * h)
                    return DestroyTerrain(center, radius, destructionChance, destructionType, caster);

            var options0 = BuildTerraformOptions(destructionType);
            int ir = Mathf.CeilToInt(radius);
            int cx = Mathf.RoundToInt(center.x), cy = Mathf.RoundToInt(center.y);
            var rnd = new System.Random((int)(center.x * 131 + center.y * 17));
            var options = options0;
            // v0.28.73：先算"应毁集合"，再做连通化处理（补洞 + 去孤岛），保证破坏是连成一片的
            int gw = ir * 2 + 1;
            var want = new bool[gw * gw];
            var maskAlpha = new byte[gw * gw];
            int icx = ir, icy = ir;
            for (int j = 0; j < gw; j++)
            {
                for (int k = 0; k < gw; k++)
                {
                    int wx = cx - ir + k, wy = cy - ir + j;
                    if (wx < 0 || wy < 0 || wx >= MapBox.width || wy >= MapBox.height) continue;
                    float dx0 = wx - center.x, dy0 = wy - center.y;
                    float dist0 = Mathf.Sqrt(dx0 * dx0 + dy0 * dy0);
                    if (dist0 > radius) continue;
                    float u0 = 0.5f + dx0 / (radius * 2f);
                    float v0 = 0.5f + dy0 / (radius * 2f);
                    if (u0 < 0f || u0 > 1f || v0 < 0f || v0 > 1f) continue;
                    int mx0 = Mathf.Clamp((int)(u0 * (w - 1)), 0, w - 1);
                    int my0 = Mathf.Clamp((int)(v0 * (h - 1)), 0, h - 1);
                    byte a0 = px[my0 * w + mx0].a;
                    maskAlpha[j * gw + k] = a0;
                    want[j * gw + k] = a0 >= 60;   // 固定阈值：不做随机，避免碎片化
                }
            }
            // 补洞：被 4 邻域包围的空格补上（保证没有"洞"）
            for (int j = 1; j < gw - 1; j++)
                for (int k = 1; k < gw - 1; k++)
                {
                    if (want[j * gw + k]) continue;
                    int n2 = (want[(j - 1) * gw + k] ? 1 : 0) + (want[(j + 1) * gw + k] ? 1 : 0)
                           + (want[j * gw + k - 1] ? 1 : 0) + (want[j * gw + k + 1] ? 1 : 0);
                    if (n2 >= 4) want[j * gw + k] = true;
                }
            // 去孤岛：只有 0 个已毁邻居的格子不毁（避免单点噪点）
            for (int j = 1; j < gw - 1; j++)
                for (int k = 1; k < gw - 1; k++)
                {
                    if (!want[j * gw + k]) continue;
                    int n3 = (want[(j - 1) * gw + k] ? 1 : 0) + (want[(j + 1) * gw + k] ? 1 : 0)
                           + (want[j * gw + k - 1] ? 1 : 0) + (want[j * gw + k + 1] ? 1 : 0);
                    if (n3 == 0) want[j * gw + k] = false;
                }
            // 中心保底：核心格必毁
            want[icy * gw + icx] = true;

            for (int j = 0; j < gw; j++)
            {
                for (int k = 0; k < gw; k++)
                {
                    if (!want[j * gw + k]) continue;
                    int x = cx - ir + k, y = cy - ir + j;
                    if (x < 0 || y < 0 || x >= MapBox.width || y >= MapBox.height) continue;
                    bool edge = maskAlpha[j * gw + k] < 120;
                    if (edge && rnd.NextDouble() > destructionChance) continue;   // 只有边缘格才随机
                    long key0 = TileKey(x, y);
                    if (_recentlyDestroyed.Contains(key0)) continue;
                    WorldTile tile0 = World.world.GetTileSimple(x, y);
                    if (tile0 == null) continue;
                    if (ApplyDestructionToTile(tile0, destructionType, options, caster))
                    {
                        _recentlyDestroyed.Add(key0);
                        count++;
                    }
                }
            }
            return count;
        }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[GeneCultivation] DestroyTerrainMasked: " + ex.Message); }
            return count;
        }
        /// <summary>v0.28.57：逐格贴地裂纹——按"实际被破坏的格子"铺 decal，
        /// 所以图案一定跟着特效/破坏形状走；尺寸 = 1 格，不再出现整屏蜘蛛网。</summary>
        private static void SpawnDestructionDecals(Vector2 center, float radius, System.Collections.Generic.List<Vector2> tiles)
        {
            try
            {
                if (tiles == null || tiles.Count == 0) return;
                var rnd = new System.Random((int)(center.x * 131 + center.y * 17));
                int step = Mathf.Max(1, tiles.Count / 40);   // 最多 40 个 decal，控制粒子数
                for (int i = 0; i < tiles.Count; i += step)
                {
                    Vector2 p = tiles[i];
                    WorldTile t = World.world != null ? World.world.GetTileSimple((int)p.x, (int)p.y) : null;
                    string typeId = (t != null && t.Type != null) ? t.Type.id : "";

                    // 裂纹本体：按距中心比例决定深浅（越中心越深），颜色取自地块
                    // v0.45.17：裂纹更黑更明显（原来alpha 0.45-0.8，现在0.6-1.0）
                    float k = Mathf.Clamp01(1f - Vector2.Distance(center, p) / Mathf.Max(0.5f, radius));
                    Color crackCol = new Color(0.1f, 0.08f, 0.07f, 0.6f + 0.4f * k);
                    var crack = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.Crack, p,
                        1f / 96f, 0.55f + 0.25f * k, Code.Combat.Fx.FxLayer.Ground, 6);
                    if (crack != null)
                    {
                        crack.Rot = rnd.Next(0, 360);
                        // v0.45.17：裂纹尺寸更大（原来0.85-1.1，现在1.1-1.5）
                        crack.Sized(1.1f + 0.4f * k, 1.1f + 0.4f * k);
                        crack.Color(crackCol, new Color(crackCol.r, crackCol.g, crackCol.b, 0f));
                    }

                    // v0.39.5：余烬不再由地形装饰生成（时机不对，像"被火系打了"）→ 移到火系施法（FxComposition.Cast）
            }

            // 真实下陷裂纹：3 方向、长度 ≤2（原来 6 方向×3 太长太乱）
                // v0.28.62：焦黑渐变——边缘一圈暗色，制造"被烧穿"的塌陷感
                // v0.45.17：焦痕圈更大更黑（折中：radius*1.0-1.5，alpha 0.5）
                var charred = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.AnimRing, center,
                    1f / 96f, 1.2f, Code.Combat.Fx.FxLayer.Ground, 4);
                if (charred != null)
                {
                    charred.Sized(radius * 1.0f, radius * 1.5f);
                    charred.Color(new Color(0.05f, 0.04f, 0.035f, 0.5f), new Color(0.08f, 0.06f, 0.05f, 0f));
                }

                // v0.28.62：熔岩发光裂缝——被烧成熔岩的格子铺暖色辉光，贴合地面而不是漂浮
                for (int i = 0; i < tiles.Count; i += Mathf.Max(1, step * 2))
                {
                    Vector2 tp = tiles[i];
                    WorldTile wt = World.world != null ? World.world.GetTileSimple((int)tp.x, (int)tp.y) : null;
                    string tid = (wt != null && wt.Type != null) ? wt.Type.id : "";
                    if (!(tid.Contains("lava") || tid.Contains("magma") || tid.Contains("fire"))) continue;
                    var glow = Code.Combat.Fx.CombatFxCore.Spawn(Code.Combat.Fx.CombatFxArt.Glint, tp, 1f / 32f, 1.5f, Code.Combat.Fx.FxLayer.Ground, 12);
                    if (glow != null)
                    {
                        glow.Sized(1.15f, 0.95f);
                        glow.Color(new Color(1f, 0.55f, 0.16f, 0.75f), new Color(0.85f, 0.16f, 0.03f, 0.35f));
                    }
                }

                int crackLen = Mathf.Clamp(Mathf.RoundToInt(radius * 0.25f), 1, 2);
                for (int di = 0; di < 3; di++)
                {
                    float ang = di * Mathf.PI * 2f / 3f + (float)(rnd.NextDouble() - 0.5) * 0.2f;
                    for (int len = 1; len <= crackLen; len++)
                    {
                        int cx = (int)Mathf.Round(center.x + Mathf.Cos(ang) * len);
                        int cy = (int)Mathf.Round(center.y + Mathf.Sin(ang) * len);
                        if (cx < 0 || cy < 0 || cx >= MapBox.width || cy >= MapBox.height) continue;
                        long key = TileKey(cx, cy);
                        if (_recentlyDestroyed.Contains(key)) continue;
                        WorldTile tt = World.world.GetTileSimple(cx, cy);
                        if (tt == null || !IsTileRenderSafe(tt) || (tt.Type != null && tt.Type.liquid)) continue;
                        try { MapAction.decreaseTile(tt, false, "flash"); _recentlyDestroyed.Add(key); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                }
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[GeneCultivation] SpawnDestructionDecals: " + ex.Message); }
        }
        /// <summary>
        /// 在施法者周围破坏地形（便捷方法）
        /// </summary>
                // ============================================================
        // 内部方法
        // ============================================================

        // ============================================================
        // 渲染安全校验（v0.19.14 崩溃修复）
        // 原版 WorldTilemap.renderTile → getVariation 依赖 tile.Type.sprites / main_type.sprites；
        // 若图形缺失返回 null，TilemapExtended.redraw → SetTiles 数组含 null →
        // Unity 2022.3.60f1 RefreshTile → NativeArray.CopySafe(source=null) → ArgumentNullException 周期崩溃。
        // 所有破坏步骤前先校验，避免把 tile 弄进"类型有效但图形缺失"的渲染死区。
        // ============================================================

        /// <summary>
        /// tile 是否处于可安全渲染状态（Type/main_type 及对应 sprites 均非空）。
        /// 任一图形缺失即为渲染死区，禁止继续破坏。
        /// </summary>
        private static bool IsTileRenderSafe(WorldTile tile)
        {
            if (tile == null) return false;
            try
            {
                if (tile.Type == null) return false;
                if (tile.Type.sprites == null) return false;
                if (tile.main_type != null && tile.main_type.sprites == null) return false;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// tile 是否还能继续降格（有 decrease_to 且非液体，避免降到"无图形"边界）。
        /// </summary>
        private static bool CanDecrease(WorldTile tile)
        {
            if (!IsTileRenderSafe(tile)) return false;
            if (tile.Type.liquid) return false;
            if (tile.Type.decrease_to == null) return false;
            return true;
        }

        /// <summary>
        /// 从世界重新取该格最新 tile（explodeTile/decreaseTile 后原引用数据可能已变化）。
        /// </summary>
        private static WorldTile RefreshTileRef(WorldTile tile)
        {
            if (tile == null) return null;
            try { return World.world.GetTileSimple(tile.pos.x, tile.pos.y); }
            catch (Exception) { return tile; }
        }

        /// <summary>
        /// 构建地形改造配置
        /// v0.18.77：爆炸化——explode_tile 炸树/炸坑、damage_buildings 炸全部建筑（原版 applyTileDamage 处理），
        /// damage>0 对单位造成爆炸伤害。旧版只烧焦+加热(damage=0)，树/非城市建筑/坑都不破坏，配不上炫特效。
        /// </summary>
        private static TerraformOptions BuildTerraformOptions(TerrainDestructionType type)
        {
            TerraformOptions options = new TerraformOptions();
            options.apply_force = false;   // v0.30.6：不要爆炸推力，否则施法者会被自己的破坏弹飞
            options.explode_tile = true;        // 炸树/炸可爆地块/炸坑
            options.damage_buildings = true;    // 炸建筑（含非城市建筑）
            options.add_burned = true;          // 烧焦
            options.shake = true;               // 屏幕震动（视觉匹配）
            options.shake_duration = 0.5f;
            options.shake_interval = 0.04f;
            options.shake_intensity = 0.35f;    // v0.18.88 上调（大破坏配大震动）

            switch (type)
            {
                case TerrainDestructionType.EnergyStorm:
                    // 能量风暴：烧焦+点火+加热+移除龙卷风+爆炸伤害（v0.18.88 伤害/加热上调）
                    options.set_fire = true;
                    options.add_heat = 25;
                    options.remove_tornado = true;
                    options.lightning_effect = false;
                    options.damage = 50;
                    break;

                case TerrainDestructionType.DimensionalStrike:
                    // 维度打击：烧焦+少量加热+爆炸伤害（高度变化在ApplyDestructionToTile中处理；v0.18.88 上调）
                    options.add_heat = 10;
                    options.damage = 90;
                    break;

                case TerrainDestructionType.DivinePunishment:
                    // 神罚：烧焦+点火+强加热+高爆炸伤害（v0.18.88 大幅上调，匹配超神级特效）
                    options.set_fire = true;
                    options.add_heat = 45;
                    options.damage = 160;
                    break;

                case TerrainDestructionType.Generic:
                default:
                    // 通用型：烧焦+少量加热+基础爆炸伤害（v0.18.88 上调）
                    options.add_heat = 10;
                    options.damage = 20;
                    break;
            }

            return options;
        }

        /// <summary>
        /// 对单个地块应用破坏效果
        /// </summary>
        /// <summary>v0.28.39：形状命中判定（返回 dist 用于概率衰减）</summary>
        private static bool InShape(Vector2 center, int x, int y, float radius, DestructionShape shape, float angleDeg, out float dist)
        {
            Vector2 p = new Vector2(x, y);
            Vector2 d = p - center;
            dist = d.magnitude;
            // v0.28.42：边缘哈希抖动——让破坏轮廓像"撕裂"，不是规整几何
            int hsh = ((x * 73856093) ^ (y * 19349663)) & 255;
            int hsh2 = ((x * 83492791) ^ (y * 19349663)) & 63;
            // v0.28.47：两层噪声（粗 ±11% + 细 ±4%），破坏轮廓更像自然崩裂
            float jitter = 1f + (hsh / 255f - 0.5f) * 0.22f + (hsh2 / 63f - 0.5f) * 0.08f;
            if (radius <= 0f) return false;
            switch (shape)
            {
                case DestructionShape.Ring:
                    return dist <= radius * jitter && dist >= radius * 0.62f * jitter;
                case DestructionShape.Line:
                    {
                        float ang = angleDeg * Mathf.Deg2Rad;
                        Vector2 axis = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                        float along = Vector2.Dot(d, axis);
                        float perp = Mathf.Abs(d.x * -axis.y + d.y * axis.x);
                        return Mathf.Abs(along) <= radius * jitter && perp <= Mathf.Max(1.2f, radius * 0.16f) * jitter;
                    }
                case DestructionShape.Arc:
                    {
                        if (dist > radius * jitter || dist < radius * 0.55f) return false;
                        float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                        return Mathf.Abs(Mathf.DeltaAngle(ang, angleDeg)) <= 55f;
                    }
                case DestructionShape.Spokes:
                    {
                        if (dist > radius * jitter) return false;
                        if (dist < radius * 0.18f) return true;
                        float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                        float seg = 360f / 8f;
                        float off = Mathf.Repeat(ang + seg * 0.5f, seg) - seg * 0.5f;
                        // v0.28.47：辐条内宽外窄 + 角度抖动（尖端散开）
                        float widthDeg = Mathf.Lerp(18f, 5f, dist / radius) * jitter;
                        float wobble = (hsh2 - 31) * 0.06f;
                        return Mathf.Abs(off + wobble) <= widthDeg;
                    }
                default:
                    return dist <= radius * jitter;
            }
        }
        private static bool ApplyDestructionToTile(
            WorldTile tile,
            TerrainDestructionType destructionType,
            TerraformOptions options,
            Actor caster)
        {
            if (tile == null) return false;

            // v0.28.77：默认保护建筑/资源；v0.29.6：12/13 阶的神罚与维度打击可摧毁建筑
            try
            {
                if (tile.building != null || tile.hasBuilding())
                {
                    bool canBreak = destructionType == TerrainDestructionType.DivinePunishment
                                 || destructionType == TerrainDestructionType.DimensionalStrike;
                    if (canBreak && tile.building != null)
                    {
                        try { tile.building.getHit(9999f); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                    return false;
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            try
            {
                // 盖亚契约检查（保护某些地块不被破坏）
                try
                {
                    if (!MapAction.checkTileDamageGaiaCovenant(tile, true))
                    {
                        return false;
                    }
                }
                catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }

                // 跳过液体地块（海洋等）
                if (tile.Type != null && tile.Type.liquid)
                {
                    // 维度打击可以移除液体
                    if (destructionType == TerrainDestructionType.DimensionalStrike)
                    {
                        try { MapAction.removeLiquid(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                    }
                    else
                    {
                        return false;
                    }
                }

                // v0.19.14 渲染安全门：图形缺失的 tile 不做任何破坏（见 IsTileRenderSafe 注释）
                if (!IsTileRenderSafe(tile))
                {
                    Code.Core.DSDebug.Verbose("[地形破坏] 跳过渲染不安全地块: " + tile.pos.x + "," + tile.pos.y);
                    return false;
                }

                // 应用地形破坏（v0.18.77：原版 explodeTile 中心格全强度——
                // 单位爆炸伤害 + 炸树(explodable) + 炸坑(decreaseTile) + 烧焦 + 随机火）
                MapAction.explodeTile(tile, 0f, 1f, tile, options);

                // v0.44.3：火系破坏——打出去地面变岩浆
                // v0.44.4：限制岩浆生成——只有中高阶才出，且概率30%，避免打久了世界全变岩浆海
                if (destructionType == TerrainDestructionType.FireLava)
                {
                    // 5阶以下不生成岩浆，只是烧焦
                    int tier = Code.Data.CultivationData.GetRealmTier(caster);
                    if (tier >= 5 && UnityEngine.Random.value < 0.3f)
                    {
                        try { LavaHelper.addLava(tile, "lava3"); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                }

                // 建筑伤害（explodeTile 只炸液体建筑；applyTileDamage 的 damage_buildings 逻辑手动补，含非城市建筑）
                if (options.damage_buildings && tile.hasBuilding() && tile.building.isAlive())
                {
                    try { tile.building.getHit(options.damage); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                }

                // 固定点火（参考西幻世界：fire_timestamp + setFireData）
                if (options.set_fire && tile.Type != null && !tile.Type.liquid)
                {
                    try { tile.data.fire_timestamp = World.world.getCurWorldTime(); tile.setFireData(true); } catch { }
                }

                // 加热
                if (options.add_heat != 0)
                {
                    try { World.world.heat.addTile(tile, options.add_heat); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                }

                // 移除龙卷风
                if (options.remove_tornado)
                {
                    try { MapAction.tryRemoveTornadoFromTile(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                }

                // 应用特定类型的额外效果
                switch (destructionType)
                {
                    case TerrainDestructionType.DimensionalStrike:
                        // 维度打击：降低地块高度（v0.19.6 连续两次降格=陆地打没，露沙/水）
                        // v0.19.14：每步降格前重新取格并校验——还能降才降，杜绝把 tile 降进渲染死区
                        if (CanDecrease(tile))
                        {
                            try { MapAction.decreaseTile(tile, false, "flash"); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                            tile = RefreshTileRef(tile);
                        }
                        if (tile != null && CanDecrease(tile))
                        {
                            try { MapAction.decreaseTile(tile, false, "flash"); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                            tile = RefreshTileRef(tile);
                        }
                        // 维度打击：部分地块涌出岩浆（v0.19.6 真神级"打出岩浆"观感；v0.19.14 排除液体与渲染死区）
                        if (tile != null && IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.4f)
                        {
                            try { LavaHelper.addLava(tile); RegisterOurLava(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 岩浆化失败: " + ex.Message); }
                        }
                        break;

                    case TerrainDestructionType.DivinePunishment:
                        // 神罚：额外加热
                        try { World.world.heat.addTile(tile, 10); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                        // v0.19.6 超神神罚：陆地打没 + 高概率岩浆化（打出岩浆）
                        // v0.19.14：降格前校验
                        if (CanDecrease(tile))
                        {
                            try { MapAction.decreaseTile(tile, false, "flash"); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                            tile = RefreshTileRef(tile);
                        }
                        if (tile != null && IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.55f)
                        {
                            try { LavaHelper.addLava(tile); RegisterOurLava(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 岩浆化失败: " + ex.Message); }
                        }
                        break;

                    case TerrainDestructionType.EnergyStorm:
                        // v0.19.6 登神能量风暴：部分地块岩浆化（能量宣泄灼烧大地成岩浆）
                        // v0.19.14：排除液体与渲染死区
                        if (IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.3f)
                        {
                            try { LavaHelper.addLava(tile); RegisterOurLava(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 岩浆化失败: " + ex.Message); }
                        }
                        break;
                }

                return true;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose($"[地形破坏] ApplyDestructionToTile 异常: {e.Message}");
                return false;
            }
        }

        // ============================================================
        // v0.21.0 顶级破坏增强（分级力度 + 圆形岩浆坑 + 直线裂缝 + 脚下保护）
        // 破坏力分级机制思路（境界×招式轻重→破坏力分级，
        // 重击才炸坑、终极才出岩浆），API 组合/参数/流程均为本项目原创。
        // ============================================================

        /// <summary>招式轻重（与招式编排语义一致，独立定义避免跨命名空间耦合）。</summary>
        public enum DestructionScale { Light = 0, Heavy = 1, Ultimate = 2 }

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
                    World.world.startShake(duration, 0.04f, intensity);
                    return;
                }
                _lastQuakeReal = now;
                _lastQuakeIntensity = intensity;
                World.world.startShake(duration, 0.04f, intensity);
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
                try { LavaHelper.addLava(tile); changed = true; } catch { }
            }
            if (force >= 4 && tile != null && CanDecrease(tile))
            {
                try { MapAction.decreaseTile(tile, false, "flash"); changed = true; } catch { }
            }
            return changed;
        }
    }
}
