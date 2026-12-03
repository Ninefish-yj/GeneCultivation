
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Combat.Fx;

namespace Code.Combat
{
    public enum TerrainDestructionType
    {
        EnergyStorm = 0,
        DimensionalStrike = 1,
        DivinePunishment = 2,
        Generic = 3,
        FireLava = 4
    }

    public enum DestructionShape
    {
        Circle,
        Ring,
        Arc,
        Line,
        Spokes
    }

    public static partial class DSTerrainDestruction
    {
        private static readonly HashSet<long> _recentlyDestroyed = new HashSet<long>();
        private static readonly List<int> _cooldownPruneBuf = new List<int>(64);
        private static long TileKey(int x, int y) => ((long)x << 32) | (uint)y;
        private static float _lastCleanupTime = 0f;
        public static readonly Dictionary<Texture2D, Color32[]> MaskPixelCache = new Dictionary<Texture2D, Color32[]>();
        public static readonly Dictionary<int, float> TerrainCooldown = new Dictionary<int, float>();

        /// <summary>
        /// 世界换绑/清场回收（#386）：清空地形破坏持有的世界相关运行期表，由 CombatFxDirector.ClearAll 接线。
        /// MaskPixelCache 的键为模组图集 Texture2D（HideAndDontSave，随模组生命周期常驻，不随世界销毁），
        /// 跨世界不存在悬空引用；此处仅释放其 CPU 侧像素拷贝备忘，下次遮罩打击时按需重建，图集纹理本身不在销毁范围。
        /// TerrainCooldown / _recentlyDestroyed 为旧世界坐标键，换绑后失效，一并清空，避免旧键滞留到下一轮 60s 自剪窗口。
        /// </summary>
        public static void ClearRuntimeCaches()
        {
            MaskPixelCache.Clear();
            TerrainCooldown.Clear();
            _recentlyDestroyed.Clear();
            _cooldownPruneBuf.Clear();
        }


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

            if (Time.time - _lastCleanupTime > 60f)
            {
                _recentlyDestroyed.Clear();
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
                WorldTile centerTile = World.world.GetTileSimple((int)center.x, (int)center.y);
                if (centerTile == null) return 0;

                TerraformOptions options = BuildTerraformOptions(destructionType);

                int minX = Mathf.Max(0, (int)(center.x - radius));
                int maxX = Mathf.Min(MapBox.width - 1, (int)(center.x + radius));
                int minY = Mathf.Max(0, (int)(center.y - radius));
                int maxY = Mathf.Min(MapBox.height - 1, (int)(center.y + radius));

                for (int x = minX; x <= maxX; x++)
                {
                    for (int y = minY; y <= maxY; y++)
                    {
                        float dist;
                        if (!InShape(center, x, y, radius, shape, angleDeg, out dist)) continue;

                        float adjustedChance = Mathf.Lerp(1f, destructionChance * 0.5f, Mathf.Clamp01(dist / radius));
                        if (random.NextDouble() > adjustedChance) continue;

                        long tileKey = TileKey(x, y);
                        if (_recentlyDestroyed.Contains(tileKey)) continue;

                        WorldTile tile = World.world.GetTileSimple(x, y);
                        if (tile == null) continue;

                        if (ApplyDestructionToTile(tile, destructionType, options, caster))
                        {
                            _recentlyDestroyed.Add(tileKey);
                            destroyedCount++;
                            if (hitTiles.Count < 96) hitTiles.Add(new Vector2(x, y));
                        }
                    }
                }

                if (destroyedCount > 0)
                {
                    try { World.world.resetRedrawTimer(); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                    SpawnDestructionDecals(center, radius, hitTiles, destructionType, shape, angleDeg);
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose($"[地形破坏] DestroyTerrain 异常: {e.Message}");
            }

            return destroyedCount;
        }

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
                    want[j * gw + k] = a0 >= 60;
                }
            }
            for (int j = 1; j < gw - 1; j++)
                for (int k = 1; k < gw - 1; k++)
                {
                    if (want[j * gw + k]) continue;
                    int n2 = (want[(j - 1) * gw + k] ? 1 : 0) + (want[(j + 1) * gw + k] ? 1 : 0)
                           + (want[j * gw + k - 1] ? 1 : 0) + (want[j * gw + k + 1] ? 1 : 0);
                    if (n2 >= 4) want[j * gw + k] = true;
                }
            for (int j = 1; j < gw - 1; j++)
                for (int k = 1; k < gw - 1; k++)
                {
                    if (!want[j * gw + k]) continue;
                    int n3 = (want[(j - 1) * gw + k] ? 1 : 0) + (want[(j + 1) * gw + k] ? 1 : 0)
                           + (want[j * gw + k - 1] ? 1 : 0) + (want[j * gw + k + 1] ? 1 : 0);
                    if (n3 == 0) want[j * gw + k] = false;
                }
            want[icy * gw + icx] = true;

            for (int j = 0; j < gw; j++)
            {
                for (int k = 0; k < gw; k++)
                {
                    if (!want[j * gw + k]) continue;
                    int x = cx - ir + k, y = cy - ir + j;
                    if (x < 0 || y < 0 || x >= MapBox.width || y >= MapBox.height) continue;
                    bool edge = maskAlpha[j * gw + k] < 120;
                    if (edge && rnd.NextDouble() > destructionChance) continue;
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
            // 遮罩路径同样接落地演出：本入口不带 shape/angleDeg，拿不到轨迹口径时用 Circle + 0° 安全默认。
            if (count > 0)
            {
                SpawnLandingBurst(center, radius, destructionType, DestructionShape.Circle, 0f);
            }
            return count;
        }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[GeneCultivation] DestroyTerrainMasked: " + ex.Message); }
            return count;
        }
        private static void SpawnDestructionDecals(Vector2 center, float radius, System.Collections.Generic.List<Vector2> tiles,
            TerrainDestructionType destructionType, DestructionShape shape, float angleDeg)
        {
            try
            {
                if (tiles == null || tiles.Count == 0) return;
                int step = Mathf.Max(1, tiles.Count / 40);
                var rnd = new System.Random((int)(center.x * 131 + center.y * 17) + 7);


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

                SpawnLandingBurst(center, radius, destructionType, shape, angleDeg);
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[GeneCultivation] SpawnDestructionDecals: " + ex.Message); }
        }

        // Detail 层统一 Px（与 CombatFxCore 门面内 Detail 粒子、AbilityCodexFx.Detail 同一口径）。
        private const float DetailPx = 1f / 128f;
        // 落地冲击环原 Px=0.09；Px 统一到 DetailPx 后，尺寸系数按 0.09*128 回调，保持原世界尺寸不变。
        private const float RingPxCallback = 0.09f * 128f;

        /// <summary>
        /// 地形破坏落地演出（#439）：贴地冲击环 + 爆尘 + 碎石碎屑；FireLava 追加余烬火星。
        /// 几何口径与本文件 <see cref="InShape"/> 对齐：Line 沿 angleDeg 轴向铺长条轨迹，
        /// Arc 沿 angleDeg 扇区（±55°、径向 0.55r–r）铺扇环，Spokes 沿 8 条径向（内圈 0.18r 起）放射；
        /// Circle 为原地爆发。Ring 在 Code 内无真实调用方，仅预留分支，不主动生成美术。
        /// EnergyStorm/DimensionalStrike/DivinePunishment 重类型无调用方，保留配色占位，不做专色演出。
        /// 门禁：PerfGovernor.FxAllowed；高倍速跳过(AnnualTickManager.IsHighSpeed)；点位走 CombatFxCore.OnScreen 屏裁；图元走对象池门面，不缓存跨帧句柄。
        /// </summary>
        private static void SpawnLandingBurst(Vector2 center, float radius,
            TerrainDestructionType destructionType, DestructionShape shape, float angleDeg)
        {
            try
            {
                if (World.world == null) return;
                if (!Code.Core.PerfGovernor.FxAllowed) return;
                if (Code.Core.AnnualTickManager.IsHighSpeed) return;
                if (!Code.Combat.Fx.CombatFxCore.OnScreen(center, 0.5f)) return;

                // 重类型：Code 内无调用方，不做专色演出（配色占位仍由 GetTerrainBurstPalette 保留）。
                if (destructionType == TerrainDestructionType.EnergyStorm
                    || destructionType == TerrainDestructionType.DimensionalStrike
                    || destructionType == TerrainDestructionType.DivinePunishment) return;

                var palette = GetTerrainBurstPalette(destructionType);
                bool fire = destructionType == TerrainDestructionType.FireLava;
                bool rich = Code.Core.GeneCultivationConfig.EnableRichFx;
                float scale = Mathf.Clamp(radius / 4f, 0.6f, 1.6f);

                switch (shape)
                {
                    case DestructionShape.Line:
                        SpawnLineTrail(center, radius, angleDeg, palette, fire, rich, scale);
                        break;
                    case DestructionShape.Arc:
                        SpawnArcTrail(center, radius, angleDeg, palette, fire, rich, scale);
                        break;
                    case DestructionShape.Spokes:
                        SpawnSpokesTrail(center, radius, palette, fire, rich, scale);
                        break;
                    case DestructionShape.Ring:
                        // 预留：Code 内无真实调用方，不臆造调用点与专属美术。
                        break;
                    default:
                        SpawnCircleBurst(center, palette, fire, rich, scale);
                        break;
                }
            }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[GeneCultivation] SpawnLandingBurst: " + ex.Message); }
        }

        /// <summary>原地爆发：冲击环 + 爆尘 + 碎屑（FireLava 追加余烬）。</summary>
        private static void SpawnCircleBurst(Vector2 center, TerrainBurstPalette palette,
            bool fire, bool rich, float scale)
        {
            SpawnGroundRing(center, palette, scale, 0f, 1f, 1f);

            int dustCount = rich ? 3 : 2;
            for (int i = 0; i < dustCount; i++)
            {
                float ang = UnityEngine.Random.value * Mathf.PI * 2f;
                Vector2 off = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang))
                    * UnityEngine.Random.Range(0.08f, 0.38f) * scale;
                SpawnDustPuff(center + off, palette, scale, 15 + i, null);
            }

            int debrisCount = rich ? 4 : 2;
            for (int i = 0; i < debrisCount; i++)
            {
                float ang = UnityEngine.Random.value * Mathf.PI * 2f;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                SpawnDebrisChunk(center, palette, scale, 42 + i, dir);
            }

            if (fire) SpawnEmbers(center, palette, scale, rich);
        }

        /// <summary>Line 轨迹：沿 angleDeg 轴向铺长条尘屑，环沿轴向拉伸标记走向（带宽对齐 InShape.Line）。</summary>
        private static void SpawnLineTrail(Vector2 center, float radius, float angleDeg,
            TerrainBurstPalette palette, bool fire, bool rich, float scale)
        {
            float ang = angleDeg * Mathf.Deg2Rad;
            Vector2 axis = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            Vector2 side = new Vector2(-axis.y, axis.x);
            float halfW = Mathf.Max(1.2f, radius * 0.16f);

            SpawnGroundRing(center, palette, scale, angleDeg - 90f, 2.4f, 0.55f);

            int dustCount = rich ? 4 : 3;
            for (int i = 0; i < dustCount; i++)
            {
                float t = dustCount == 1 ? 0f : Mathf.Lerp(-radius, radius, i / (float)(dustCount - 1));
                Vector2 pos = center + axis * (t + UnityEngine.Random.Range(-0.2f, 0.2f) * scale)
                    + side * UnityEngine.Random.Range(-halfW, halfW) * 0.5f;
                SpawnDustPuff(pos, palette, scale, 15 + i, axis * 0.15f + new Vector2(0f, 0.25f));
            }

            int debrisCount = rich ? 4 : 2;
            for (int i = 0; i < debrisCount; i++)
            {
                float t = debrisCount == 1 ? 0f : Mathf.Lerp(-radius, radius, i / (float)(debrisCount - 1));
                Vector2 pos = center + axis * t + side * UnityEngine.Random.Range(-halfW, halfW) * 0.5f;
                Vector2 dir = (axis * UnityEngine.Random.Range(-0.6f, 0.6f)
                    + side * UnityEngine.Random.Range(-0.8f, 0.8f)).normalized;
                SpawnDebrisChunk(pos, palette, scale, 42 + i, dir);
            }

            if (fire) SpawnEmbers(center, palette, scale, rich);
        }

        /// <summary>Arc 扇环：沿 angleDeg ±55°、径向 0.55r–r 铺尘屑，碎屑沿径向向外。</summary>
        private static void SpawnArcTrail(Vector2 center, float radius, float angleDeg,
            TerrainBurstPalette palette, bool fire, bool rich, float scale)
        {
            const float ArcHalfDeg = 55f;
            SpawnGroundRing(center, palette, scale, 0f, 1f, 1f);

            int dustCount = rich ? 5 : 3;
            for (int i = 0; i < dustCount; i++)
            {
                float a = (angleDeg + UnityEngine.Random.Range(-ArcHalfDeg, ArcHalfDeg)) * Mathf.Deg2Rad;
                float rad = radius * UnityEngine.Random.Range(0.55f, 1f);
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                SpawnDustPuff(center + dir * rad, palette, scale, 15 + i, dir * 0.15f + new Vector2(0f, 0.25f));
            }

            int debrisCount = rich ? 4 : 2;
            for (int i = 0; i < debrisCount; i++)
            {
                float a = (angleDeg + UnityEngine.Random.Range(-ArcHalfDeg, ArcHalfDeg)) * Mathf.Deg2Rad;
                float rad = radius * UnityEngine.Random.Range(0.55f, 1f);
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                SpawnDebrisChunk(center + dir * rad, palette, scale, 42 + i, dir);
            }

            if (fire) SpawnEmbers(center, palette, scale, rich);
        }

        /// <summary>Spokes 放射：8 条径向（内圈 0.18r 起）铺尘屑，碎屑沿各条径线向外弹出。</summary>
        private static void SpawnSpokesTrail(Vector2 center, float radius,
            TerrainBurstPalette palette, bool fire, bool rich, float scale)
        {
            const int SpokeCount = 8;
            SpawnGroundRing(center, palette, scale, 0f, 1f, 1f);

            for (int s = 0; s < SpokeCount; s++)
            {
                float a = s * Mathf.PI * 2f / SpokeCount;
                Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float rad = radius * UnityEngine.Random.Range(0.18f, 1f);
                bool dustSlot = s % 2 == 0 || rich;
                if (dustSlot) SpawnDustPuff(center + dir * rad, palette, scale, 15 + s, dir * 0.15f + new Vector2(0f, 0.25f));
                SpawnDebrisChunk(center + dir * rad, palette, scale, 42 + s, dir);
            }

            if (fire) SpawnEmbers(center, palette, scale, rich);
        }

        /// <summary>贴地冲击环（Shocks 既有数组，Ground 层）；rotDeg 为 Z 旋转，length/width 为拉伸系数。</summary>
        private static void SpawnGroundRing(Vector2 pos, TerrainBurstPalette palette, float scale,
            float rotDeg, float lengthScale, float widthScale)
        {
            if (CombatFxArt.Shocks == null || CombatFxArt.Shocks.Length == 0) return;
            int shockIdx = Mathf.Min(1, CombatFxArt.Shocks.Length - 1);
            var ring = CombatFxCore.Spawn(CombatFxArt.Shocks[shockIdx], pos, DetailPx, 0.55f,
                FxLayer.Ground, 10);
            if (ring == null) return;
            ring.Color(palette.Ring, new Color(palette.Ring.r, palette.Ring.g, palette.Ring.b, 0f));
            ring.Sized(0.14f * RingPxCallback * scale, 0.34f * RingPxCallback * scale);
            ring.Rot = rotDeg;
            ring.Stretch(lengthScale, widthScale);
        }

        /// <summary>爆尘柔点（Dust 既有数组，Ground 层），缓慢上浮铺散；drift 为轨迹方向漂移分量，缺省全向。</summary>
        private static void SpawnDustPuff(Vector2 pos, TerrainBurstPalette palette, float scale,
            int order, Vector2? drift)
        {
            if (CombatFxArt.Dust == null || CombatFxArt.Dust.Length == 0) return;
            Sprite dust = CombatFxArt.Dust[UnityEngine.Random.Range(0, CombatFxArt.Dust.Length)];
            var p = CombatFxCore.Spawn(dust, pos, DetailPx,
                0.9f * UnityEngine.Random.Range(0.9f, 1.45f), FxLayer.Ground, order);
            if (p == null) return;
            p.Delay = UnityEngine.Random.value * 0.06f;
            p.Sized(0.12f * scale, 0.34f * scale);
            Vector2 mv = drift.HasValue
                ? drift.Value + new Vector2(UnityEngine.Random.Range(-0.15f, 0.15f), UnityEngine.Random.Range(0.1f, 0.3f))
                : new Vector2(UnityEngine.Random.Range(-0.2f, 0.2f), UnityEngine.Random.Range(0.15f, 0.42f));
            p.Moving(mv, 0f, 1.4f, 0f);
            p.Color(new Color(palette.Dust.r, palette.Dust.g, palette.Dust.b, palette.Dust.a),
                new Color(palette.Dust.r, palette.Dust.g, palette.Dust.b, 0f));
        }

        /// <summary>碎石碎屑（Debris 既有数组，Over 层）：沿 dir 弹出、旋转、受重力下坠。</summary>
        private static void SpawnDebrisChunk(Vector2 pos, TerrainBurstPalette palette, float scale,
            int order, Vector2 dir)
        {
            if (CombatFxArt.Debris == null || CombatFxArt.Debris.Length == 0) return;
            Sprite debris = CombatFxArt.Debris[UnityEngine.Random.Range(0, CombatFxArt.Debris.Length)];
            var p = CombatFxCore.Spawn(debris, pos, DetailPx,
                0.55f * UnityEngine.Random.Range(0.8f, 1.3f), FxLayer.Over, order);
            if (p == null) return;
            p.Delay = UnityEngine.Random.value * 0.04f;
            p.Sized(0.10f * scale, 0.03f * scale);
            p.Moving(dir * UnityEngine.Random.Range(1.5f, 3.4f) * Mathf.Max(0.5f, scale), 0f, 1.8f, 9f);
            p.Color(new Color(palette.Debris.r, palette.Debris.g, palette.Debris.b, palette.Debris.a),
                new Color(palette.Debris.r, palette.Debris.g, palette.Debris.b, 0f));
            p.Spin = UnityEngine.Random.Range(-200f, 200f);
        }

        /// <summary>FireLava 余烬火星（Sparks 既有数组，Over 层，Additive）：小火点上浮飘散，暖色渐隐。</summary>
        private static void SpawnEmbers(Vector2 center, TerrainBurstPalette palette, float scale, bool rich)
        {
            if (CombatFxArt.Sparks == null || CombatFxArt.Sparks.Length == 0) return;
            int count = rich ? 3 : 2;
            for (int i = 0; i < count; i++)
            {
                float ang = UnityEngine.Random.value * Mathf.PI * 2f;
                Vector2 off = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang))
                    * UnityEngine.Random.Range(0.1f, 0.5f) * Mathf.Max(0.5f, scale);
                Sprite spark = CombatFxArt.Sparks[UnityEngine.Random.Range(0, CombatFxArt.Sparks.Length)];
                var p = CombatFxCore.Spawn(spark, center + off, DetailPx,
                    UnityEngine.Random.Range(0.4f, 0.7f), FxLayer.Over, 46 + i);
                if (p == null) continue;
                p.Delay = UnityEngine.Random.value * 0.05f;
                p.Sized(0.05f * scale, 0.02f * scale);
                p.Moving(new Vector2(UnityEngine.Random.Range(-0.15f, 0.15f), UnityEngine.Random.Range(0.3f, 0.6f)),
                    0f, 0.8f, -0.1f);
                p.Color(palette.Ember, new Color(palette.Ember.r, palette.Ember.g, palette.Ember.b, 0f));
                p.Blend(FxBlend.Additive);
                p.Spin = UnityEngine.Random.Range(-120f, 120f);
            }
        }

        /// <summary>
        /// 落地演出按 type 的配色映射：Generic 中性土石色，FireLava 暖橙 + 余烬；
        /// EnergyStorm/DimensionalStrike/DivinePunishment 为重类型预留条目，本轮不触发，待批量分化时再定专色。
        /// </summary>
        private static TerrainBurstPalette GetTerrainBurstPalette(TerrainDestructionType destructionType)
        {
            switch (destructionType)
            {
                case TerrainDestructionType.FireLava:
                    return new TerrainBurstPalette
                    {
                        Ring = new Color(1f, 0.55f, 0.16f, 0.55f),
                        Dust = new Color(0.95f, 0.45f, 0.12f, 0.30f),
                        Debris = new Color(0.85f, 0.35f, 0.08f, 0.80f),
                        Ember = new Color(1f, 0.72f, 0.22f, 0.85f)
                    };
                case TerrainDestructionType.EnergyStorm:
                case TerrainDestructionType.DimensionalStrike:
                case TerrainDestructionType.DivinePunishment:
                    return new TerrainBurstPalette
                    {
                        Ring = new Color(0.78f, 0.72f, 0.58f, 0.50f),
                        Dust = new Color(0.72f, 0.66f, 0.52f, 0.26f),
                        Debris = new Color(0.62f, 0.56f, 0.44f, 0.80f),
                        Ember = new Color(0.78f, 0.72f, 0.58f, 0.70f)
                    };
                case TerrainDestructionType.Generic:
                default:
                    return new TerrainBurstPalette
                    {
                        Ring = new Color(0.78f, 0.72f, 0.58f, 0.55f),
                        Dust = new Color(0.72f, 0.66f, 0.52f, 0.30f),
                        Debris = new Color(0.62f, 0.56f, 0.44f, 0.80f),
                        Ember = new Color(0.90f, 0.85f, 0.70f, 0.70f)
                    };
            }
        }

        private struct TerrainBurstPalette
        {
            public Color Ring;
            public Color Dust;
            public Color Debris;
            public Color Ember;
        }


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

        private static bool CanDecrease(WorldTile tile)
        {
            if (!IsTileRenderSafe(tile)) return false;
            if (tile.Type.liquid) return false;
            if (tile.Type.decrease_to == null) return false;
            return true;
        }

        private static WorldTile RefreshTileRef(WorldTile tile)
        {
            if (tile == null) return null;
            try { return World.world.GetTileSimple(tile.pos.x, tile.pos.y); }
            catch (Exception) { return tile; }
        }

        private static TerraformOptions BuildTerraformOptions(TerrainDestructionType type)
        {
            TerraformOptions options = new TerraformOptions();
            options.apply_force = false;
            options.explode_tile = true;
            options.damage_buildings = true;
            options.add_burned = true;
            options.shake = true;
            options.shake_duration = 0.5f;
            options.shake_interval = 0.04f;
            options.shake_intensity = 0.35f;

            switch (type)
            {
                case TerrainDestructionType.EnergyStorm:
                    options.set_fire = true;
                    options.add_heat = 25;
                    options.remove_tornado = true;
                    options.lightning_effect = false;
                    options.damage = 50;
                    break;

                case TerrainDestructionType.DimensionalStrike:
                    options.add_heat = 10;
                    options.damage = 90;
                    break;

                case TerrainDestructionType.DivinePunishment:
                    options.set_fire = true;
                    options.add_heat = 45;
                    options.damage = 160;
                    break;

                case TerrainDestructionType.Generic:
                default:
                    options.add_heat = 10;
                    options.damage = 20;
                    break;
            }

            return options;
        }

        private static bool InShape(Vector2 center, int x, int y, float radius, DestructionShape shape, float angleDeg, out float dist)
        {
            Vector2 p = new Vector2(x, y);
            Vector2 d = p - center;
            dist = d.magnitude;
            int hsh = ((x * 73856093) ^ (y * 19349663)) & 255;
            int hsh2 = ((x * 83492791) ^ (y * 19349663)) & 63;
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
                try
                {
                    if (!MapAction.checkTileDamageGaiaCovenant(tile, true))
                    {
                        return false;
                    }
                }
                catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }

                if (tile.Type != null && tile.Type.liquid)
                {
                    if (destructionType == TerrainDestructionType.DimensionalStrike)
                    {
                        try { MapAction.removeLiquid(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                    }
                    else
                    {
                        return false;
                    }
                }

                if (!IsTileRenderSafe(tile))
                {
                    Code.Core.DSDebug.Verbose("[地形破坏] 跳过渲染不安全地块: " + tile.pos.x + "," + tile.pos.y);
                    return false;
                }

                MapAction.explodeTile(tile, 0f, 1f, tile, options);

                if (destructionType == TerrainDestructionType.FireLava)
                {
                    int tier = Code.Data.CultivationData.GetRealmTier(caster);
                    if (tier >= 5 && UnityEngine.Random.value < 0.3f)
                    {
                        try { LavaHelper.addLava(tile, "lava3"); RegisterOurLava(tile); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                }

                if (options.damage_buildings && tile.hasBuilding() && tile.building.isAlive())
                {
                    try { tile.building.getHit(options.damage); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                }

                if (options.set_fire && tile.Type != null && !tile.Type.liquid)
                {
                    try { tile.data.fire_timestamp = World.world.getCurWorldTime(); tile.setFireData(true); } catch { }
                }

                if (options.add_heat != 0)
                {
                    try { World.world.heat.addTile(tile, options.add_heat); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                }

                if (options.remove_tornado)
                {
                    try { MapAction.tryRemoveTornadoFromTile(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
                }

                switch (destructionType)
                {
                    case TerrainDestructionType.DimensionalStrike:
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
                        if (tile != null && IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.4f)
                        {
                            try { LavaHelper.addLava(tile); RegisterOurLava(tile); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 岩浆化失败: " + ex.Message); }
                        }
                        break;

                    case TerrainDestructionType.DivinePunishment:
                        try { World.world.heat.addTile(tile, 10); } catch (Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 操作失败: " + ex.Message); }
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


        public enum DestructionScale { Light = 0, Heavy = 1, Ultimate = 2 }

    }
}
