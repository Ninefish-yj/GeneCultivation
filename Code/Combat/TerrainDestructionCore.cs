using System;
using System.Collections.Generic;

namespace Code.Combat
{
    public enum TerrainDestructionType
    {
        EnergyStorm = 0,
        DimensionalStrike = 1,
        DivinePunishment = 2,
        Generic = 3,
        FireLava = 4,
        NonThermalImpact = 5
    }

    public enum DestructionShape
    {
        Circle,
        Ring,
        Arc,
        Line,
        Spokes
    }

    public struct TerrainTarget
    {
        public int X;
        public int Y;
        public float Dist;
        public float Norm;
    }

    /// <summary>
    /// 单格破坏前后的可比较快照。只用 object 引用承载主类型/表层/建筑，便于无头单测直接构造。
    /// </summary>
    public struct TerrainTileSnapshot
    {
        public object MainType;
        public object TopType;
        public object Building;
        public float BuildingHealth;
        public bool BuildingAlive;
        public bool BuildingOnRemove;
    }

    /// <summary>单次施放内的格子去重：不跨施放保留，不封格。</summary>
    public sealed class TerrainTileDedup
    {
        private readonly HashSet<long> _seen = new HashSet<long>();

        public int Count => _seen.Count;

        public static long Key(int x, int y)
        {
            return ((long)x << 32) | (uint)y;
        }

        public bool TryAdd(int x, int y)
        {
            return _seen.Add(Key(x, y));
        }

        public void Clear()
        {
            _seen.Clear();
        }
    }

    /// <summary>
    /// 地形破坏的纯逻辑口径：形状、衰减概率、确定性抽样、阈值选择、变化判定。
    /// 不依赖 UnityEngine / WorldBox，供运行时与无头单测共用同一套定义。
    /// </summary>
    public static class TerrainDestructionCore
    {
        public const int DefaultExplodeStrength = 3;
        public const int HeavyExplodeStrength = 4;

        /// <summary>水、雷招式保留地形冲击，不叠加通用爆炸的升温与烧焦效果。</summary>
        public static TerrainDestructionType ForElement(string element)
        {
            switch (element)
            {
                case "fire": return TerrainDestructionType.FireLava;
                case "water":
                case "thunder": return TerrainDestructionType.NonThermalImpact;
                default: return TerrainDestructionType.Generic;
            }
        }

        public static int HeatFor(TerrainDestructionType type)
        {
            switch (type)
            {
                case TerrainDestructionType.NonThermalImpact: return 0;
                case TerrainDestructionType.EnergyStorm: return 25;
                case TerrainDestructionType.DivinePunishment: return 45;
                default: return 10;
            }
        }

        /// <summary>
        /// 按破坏类型选择原版 explodeTile 的 explode_strength。
        /// 原版 TileTypeBase.strength 默认 3（陆地/山体），墙 1~10；3 削普通地形，4 连古代墙一起削，
        /// 但不会误伤 strength 10 的光墙。默认 0 会导致 strength>0 的地形永远不减少。
        /// </summary>
        public static int ExplodeStrengthFor(TerrainDestructionType type)
        {
            switch (type)
            {
                case TerrainDestructionType.DimensionalStrike:
                case TerrainDestructionType.DivinePunishment:
                    return HeavyExplodeStrength;
                default:
                    return DefaultExplodeStrength;
            }
        }

        public static bool StrengthAllows(int tileStrength, int explodeStrength)
        {
            return tileStrength <= explodeStrength;
        }

        /// <summary>形状判定：无 hash jitter，保证位置/形状与施放锚点一致。</summary>
        public static bool InShape(float cx, float cy, int x, int y, float radius,
            DestructionShape shape, float angleDeg, out float dist)
        {
            float dx = x - cx;
            float dy = y - cy;
            dist = (float)Math.Sqrt(dx * dx + dy * dy);
            // 与 MapAction.explodeTile 的 num3 = (int)(30 * (1 - dist/radius)) 早退口径一致：
            // dist >= radius 时原版直接 return false，因此形状边界不纳入目标。
            if (radius <= 0f || dist >= radius) return false;

            switch (shape)
            {
                case DestructionShape.Ring:
                    return dist >= radius * 0.62f;

                case DestructionShape.Line:
                {
                    double ang = angleDeg * Math.PI / 180.0;
                    float ax = (float)Math.Cos(ang);
                    float ay = (float)Math.Sin(ang);
                    float along = dx * ax + dy * ay;
                    float perp = Math.Abs(dx * -ay + dy * ax);
                    return Math.Abs(along) <= radius && perp <= Math.Max(1.2f, radius * 0.16f);
                }

                case DestructionShape.Arc:
                {
                    if (dist < radius * 0.55f) return false;
                    float ang = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                    return Math.Abs(DeltaAngleDeg(ang, angleDeg)) <= 55f;
                }

                case DestructionShape.Spokes:
                {
                    if (dist < radius * 0.18f) return true;
                    float ang = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                    const float seg = 360f / 8f;
                    float off = Repeat(ang + seg * 0.5f, seg) - seg * 0.5f;
                    float widthDeg = Lerp(18f, 5f, Clamp01(dist / radius));
                    return Math.Abs(off) <= widthDeg;
                }

                default:
                    return true;
            }
        }

        /// <summary>中心必中（1.0），边缘为 destructionChance，随距离线性衰减。</summary>
        public static float ChanceAt(float dist, float radius, float destructionChance)
        {
            if (radius <= 0f) return 0f;
            float edge = Clamp01(destructionChance);
            float norm = Clamp01(dist / radius);
            return 1f + (edge - 1f) * norm;
        }

        /// <summary>确定性、可复现的 [0,1) 抽样，替代每次 new System.Random()。</summary>
        public static double TileRoll(int x, int y, int salt)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393) + (uint)(y * 668265263) + (uint)(salt * 362437) + 1013904223u;
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFFu) / 16777216.0;
            }
        }

        public static bool ShouldAttempt(int x, int y, float dist, float radius,
            float destructionChance, int salt)
        {
            if (radius <= 0f || dist >= radius) return false;
            float chance = ChanceAt(dist, radius, destructionChance);
            if (chance >= 1f) return true;
            if (chance <= 0f) return false;
            return TileRoll(x, y, salt) < chance;
        }

        /// <summary>按形状收集本次施放的目标格（已去重、已抽样），一次施放只调用一次。</summary>
        public static int CollectTargets(float cx, float cy, float radius, float destructionChance,
            DestructionShape shape, float angleDeg, int width, int height,
            List<TerrainTarget> results, int salt)
        {
            if (results == null) return 0;
            results.Clear();
            if (radius <= 0f || width <= 0 || height <= 0) return 0;

            int minX = Math.Max(0, (int)Math.Floor(cx - radius));
            int maxX = Math.Min(width - 1, (int)Math.Ceiling(cx + radius));
            int minY = Math.Max(0, (int)Math.Floor(cy - radius));
            int maxY = Math.Min(height - 1, (int)Math.Ceiling(cy + radius));

            var dedup = new TerrainTileDedup();
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    float dist;
                    if (!InShape(cx, cy, x, y, radius, shape, angleDeg, out dist)) continue;
                    if (!ShouldAttempt(x, y, dist, radius, destructionChance, salt)) continue;
                    if (!dedup.TryAdd(x, y)) continue;

                    results.Add(new TerrainTarget
                    {
                        X = x,
                        Y = y,
                        Dist = dist,
                        Norm = radius > 0f ? Clamp01(dist / radius) : 0f
                    });
                }
            }
            return results.Count;
        }

        /// <summary>只有主类型/表层/建筑实际变化（或建筑受伤、死亡、进入拆除）才算生效。</summary>
        public static bool Changed(TerrainTileSnapshot before, TerrainTileSnapshot after)
        {
            if (!ReferenceEquals(before.MainType, after.MainType)) return true;
            if (!ReferenceEquals(before.TopType, after.TopType)) return true;
            if (!ReferenceEquals(before.Building, after.Building)) return true;
            if (before.Building != null)
            {
                if (before.BuildingHealth != after.BuildingHealth) return true;
                if (before.BuildingAlive != after.BuildingAlive) return true;
                if (!before.BuildingOnRemove && after.BuildingOnRemove) return true;
            }
            return false;
        }

        public static float Repeat(float value, float length)
        {
            if (length <= 0f) return 0f;
            float r = value % length;
            return r < 0f ? r + length : r;
        }

        public static float DeltaAngleDeg(float a, float b)
        {
            float d = Repeat(a - b + 180f, 360f) - 180f;
            return d;
        }

        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * Clamp01(t);
        }

        public static float Clamp01(float v)
        {
            if (v < 0f) return 0f;
            if (v > 1f) return 1f;
            return v;
        }
    }
}
