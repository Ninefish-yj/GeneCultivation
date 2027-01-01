#if UNIT_TESTS
using System.Collections.Generic;
using Code.Combat;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    public class TerrainDestructionCoreTests
    {
        private static List<TerrainTarget> Collect(float cx, float cy, float radius, float chance,
            DestructionShape shape = DestructionShape.Circle, float angle = 0f,
            int width = 32, int height = 32, int salt = 7)
        {
            var list = new List<TerrainTarget>();
            TerrainDestructionCore.CollectTargets(cx, cy, radius, chance, shape, angle, width, height, list, salt);
            return list;
        }

        [Theory]
        [InlineData("water", TerrainDestructionType.NonThermalImpact, 0)]
        [InlineData("thunder", TerrainDestructionType.NonThermalImpact, 0)]
        [InlineData("fire", TerrainDestructionType.FireLava, 10)]
        [InlineData("space", TerrainDestructionType.Generic, 10)]
        public void ElementControlsHeatWithoutChangingImpactStrength(string element, TerrainDestructionType expected, int heat)
        {
            TerrainDestructionType type = TerrainDestructionCore.ForElement(element);
            Assert.Equal(expected, type);
            Assert.Equal(heat, TerrainDestructionCore.HeatFor(type));
            Assert.Equal(TerrainDestructionCore.DefaultExplodeStrength, TerrainDestructionCore.ExplodeStrengthFor(type));
        }

        [Fact]
        public void ExplodeStrength_DefaultZeroNeverBreaksNormalTerrain_NewThresholdDoes()
        {
            // 原版 TileTypeBase.strength 默认 3：默认 explode_strength=0 时 strength>0 永不 decrease。
            Assert.False(TerrainDestructionCore.StrengthAllows(3, 0));
            Assert.True(TerrainDestructionCore.StrengthAllows(3, 3));
            Assert.False(TerrainDestructionCore.StrengthAllows(4, 3));
            Assert.True(TerrainDestructionCore.StrengthAllows(4, 4));
            Assert.False(TerrainDestructionCore.StrengthAllows(10, 4));

            Assert.Equal(3, TerrainDestructionCore.ExplodeStrengthFor(TerrainDestructionType.Generic));
            Assert.Equal(3, TerrainDestructionCore.ExplodeStrengthFor(TerrainDestructionType.FireLava));
            Assert.Equal(3, TerrainDestructionCore.ExplodeStrengthFor(TerrainDestructionType.EnergyStorm));
            Assert.Equal(4, TerrainDestructionCore.ExplodeStrengthFor(TerrainDestructionType.DimensionalStrike));
            Assert.Equal(4, TerrainDestructionCore.ExplodeStrengthFor(TerrainDestructionType.DivinePunishment));
        }

        [Fact]
        public void Circle_IsExactNoJitterShape()
        {
            var list = Collect(10f, 10f, 2.1f, 1f);
            // 半径 2 内整数格：中心 1 + 轴 4 + 对角 4 + 轴端 4 = 13。
            Assert.Equal(13, list.Count);
            Assert.Contains(list, t => t.X == 12 && t.Y == 10);
            Assert.Contains(list, t => t.X == 11 && t.Y == 11);
            Assert.DoesNotContain(list, t => t.X == 12 && t.Y == 11);
            Assert.DoesNotContain(list, t => t.X == 12 && t.Y == 12);
            // 无 hash jitter：同坐标多次结果完全一致。
            var again = Collect(10f, 10f, 2.1f, 1f);
            Assert.Equal(list.Count, again.Count);
            for (int i = 0; i < list.Count; i++)
            {
                Assert.Equal(list[i].X, again[i].X);
                Assert.Equal(list[i].Y, again[i].Y);
            }
        }

        [Fact]
        public void Circle_CenterAlwaysHit_EdgeUsesChance_Deterministic()
        {
            var first = Collect(16f, 16f, 4f, 0.25f, salt: 123);
            var second = Collect(16f, 16f, 4f, 0.25f, salt: 123);
            Assert.Contains(first, t => t.X == 16 && t.Y == 16);
            Assert.Equal(first.Count, second.Count);
            for (int i = 0; i < first.Count; i++)
            {
                Assert.Equal(first[i].X, second[i].X);
                Assert.Equal(first[i].Y, second[i].Y);
            }
            // 边缘抽样不是恒满：chance 0.25 时边缘命中率显著低于 1。
            Assert.True(first.Count < Collect(16f, 16f, 4f, 1f, salt: 123).Count);
        }

        [Fact]
        public void ChanceAt_LinearFromCenterToOneToEdgeChance()
        {
            Assert.Equal(1f, TerrainDestructionCore.ChanceAt(0f, 10f, 0.5f), 4);
            Assert.Equal(0.5f, TerrainDestructionCore.ChanceAt(10f, 10f, 0.5f), 4);
            Assert.Equal(0.75f, TerrainDestructionCore.ChanceAt(5f, 10f, 0.5f), 4);
            Assert.Equal(1f, TerrainDestructionCore.ChanceAt(2f, 10f, 1f), 4);
            Assert.Equal(0f, TerrainDestructionCore.ChanceAt(10f, 10f, 0f), 4);
            Assert.Equal(0f, TerrainDestructionCore.ChanceAt(1f, 0f, 0.5f), 4);
        }

        [Fact]
        public void TileRoll_IsDeterministicInUnitRange()
        {
            double a = TerrainDestructionCore.TileRoll(3, 5, 11);
            double b = TerrainDestructionCore.TileRoll(3, 5, 11);
            Assert.Equal(a, b);
            Assert.InRange(a, 0.0, 0.9999999);
            bool sawDifferent = false;
            for (int x = 0; x < 8; x++)
            {
                double r = TerrainDestructionCore.TileRoll(x, 0, 11);
                Assert.InRange(r, 0.0, 0.9999999);
                if (r != a) sawDifferent = true;
            }
            Assert.True(sawDifferent);
        }

        [Fact]
        public void Ring_ExcludesCenterAndOuterEdge()
        {
            var list = Collect(10f, 10f, 4.1f, 1f, DestructionShape.Ring);
            Assert.DoesNotContain(list, t => t.X == 10 && t.Y == 10);
            Assert.Contains(list, t => t.X == 14 && t.Y == 10);
            Assert.DoesNotContain(list, t => t.X == 15 && t.Y == 10);
            Assert.All(list, t => Assert.True(t.Dist >= 4.1f * 0.62f - 1e-3f && t.Dist < 4.1f + 1e-3f));
        }

        [Fact]
        public void Line_FollowsAngleWithoutWobble()
        {
            var horizontal = Collect(10f, 10f, 4.1f, 1f, DestructionShape.Line, 0f);
            Assert.Contains(horizontal, t => t.X == 14 && t.Y == 10);
            Assert.Contains(horizontal, t => t.X == 7 && t.Y == 10);
            Assert.DoesNotContain(horizontal, t => t.X == 10 && t.Y == 13);
            Assert.DoesNotContain(horizontal, t => t.X == 13 && t.Y == 13);

            var vertical = Collect(10f, 10f, 4.1f, 1f, DestructionShape.Line, 90f);
            Assert.Contains(vertical, t => t.X == 10 && t.Y == 14);
            Assert.DoesNotContain(vertical, t => t.X == 13 && t.Y == 10);
        }

        [Fact]
        public void Arc_FollowsAngleAndInnerRadius()
        {
            var list = Collect(10f, 10f, 4.1f, 1f, DestructionShape.Arc, 0f);
            Assert.Contains(list, t => t.X == 14 && t.Y == 10);
            Assert.Contains(list, t => t.X == 13 && t.Y == 10);
            Assert.DoesNotContain(list, t => t.X == 6 && t.Y == 10);
            Assert.DoesNotContain(list, t => t.X == 10 && t.Y == 10);
        }

        [Fact]
        public void Spokes_EightDirectionsNoJitter()
        {
            var list = Collect(10f, 10f, 4.1f, 1f, DestructionShape.Spokes);
            Assert.Contains(list, t => t.X == 14 && t.Y == 10);
            Assert.Contains(list, t => t.X == 10 && t.Y == 14);
            Assert.Contains(list, t => t.X == 12 && t.Y == 12);
            Assert.DoesNotContain(list, t => t.X == 14 && t.Y == 12);
            // 中心区域必含
            Assert.Contains(list, t => t.X == 10 && t.Y == 10);
        }

        [Fact]
        public void CollectTargets_UsesFloatCenterWithoutRounding()
        {
            // 锚点 10.5,10.5 时四格等距（0.707），不应按取整圆心偏移到单格。
            var list = Collect(10.5f, 10.5f, 1.2f, 1f);
            Assert.Equal(4, list.Count);
            Assert.Contains(list, t => t.X == 10 && t.Y == 10);
            Assert.Contains(list, t => t.X == 11 && t.Y == 10);
            Assert.Contains(list, t => t.X == 10 && t.Y == 11);
            Assert.Contains(list, t => t.X == 11 && t.Y == 11);
        }

        [Fact]
        public void CollectTargets_ClipsToMapBoundsAndDeduplicates()
        {
            var list = Collect(1f, 1f, 4f, 1f, width: 4, height: 4);
            Assert.NotEmpty(list);
            Assert.All(list, t => Assert.InRange(t.X, 0, 3));
            Assert.All(list, t => Assert.InRange(t.Y, 0, 3));
            var keys = new HashSet<long>();
            foreach (var t in list) Assert.True(keys.Add(TerrainTileDedup.Key(t.X, t.Y)));
        }

        [Fact]
        public void Dedup_IsPerCastOnly_NotSixtySecondLock()
        {
            var firstCast = new TerrainTileDedup();
            Assert.True(firstCast.TryAdd(10, 20));
            Assert.False(firstCast.TryAdd(10, 20));
            Assert.Equal(1, firstCast.Count);

            // 下一次施放使用新的去重表：同一格立即可以再次生效，绝不 60s 封格。
            var secondCast = new TerrainTileDedup();
            Assert.True(secondCast.TryAdd(10, 20));
            Assert.Equal(1, secondCast.Count);
        }

        [Fact]
        public void Changed_OnlyTrueWhenTerrainOrBuildingActuallyChanges()
        {
            object soil = new object();
            object sand = new object();
            object grass = new object();
            object building = new object();
            object otherBuilding = new object();

            var baseline = new TerrainTileSnapshot { MainType = soil, TopType = null, Building = null };
            Assert.False(TerrainDestructionCore.Changed(baseline, baseline));

            // 只是 setBurned / heat 变化（类型引用与建筑都不变）不算破坏。
            Assert.False(TerrainDestructionCore.Changed(baseline,
                new TerrainTileSnapshot { MainType = soil, TopType = null, Building = null }));

            Assert.True(TerrainDestructionCore.Changed(baseline,
                new TerrainTileSnapshot { MainType = sand, TopType = null, Building = null }));
            Assert.True(TerrainDestructionCore.Changed(
                new TerrainTileSnapshot { MainType = soil, TopType = grass, Building = null },
                baseline));
            Assert.True(TerrainDestructionCore.Changed(baseline,
                new TerrainTileSnapshot { MainType = soil, Building = building, BuildingHealth = 100f, BuildingAlive = true }));

            var withBuilding = new TerrainTileSnapshot
            {
                MainType = soil, Building = building, BuildingHealth = 100f, BuildingAlive = true, BuildingOnRemove = false
            };
            Assert.False(TerrainDestructionCore.Changed(withBuilding, withBuilding));
            Assert.True(TerrainDestructionCore.Changed(withBuilding,
                new TerrainTileSnapshot { MainType = soil, Building = building, BuildingHealth = 60f, BuildingAlive = true, BuildingOnRemove = false }));
            Assert.True(TerrainDestructionCore.Changed(withBuilding,
                new TerrainTileSnapshot { MainType = soil, Building = building, BuildingHealth = 100f, BuildingAlive = false, BuildingOnRemove = false }));
            Assert.True(TerrainDestructionCore.Changed(withBuilding,
                new TerrainTileSnapshot { MainType = soil, Building = building, BuildingHealth = 100f, BuildingAlive = true, BuildingOnRemove = true }));
            Assert.True(TerrainDestructionCore.Changed(withBuilding,
                new TerrainTileSnapshot { MainType = soil, Building = otherBuilding, BuildingHealth = 100f, BuildingAlive = true, BuildingOnRemove = false }));
            Assert.True(TerrainDestructionCore.Changed(withBuilding,
                new TerrainTileSnapshot { MainType = soil, Building = null }));
        }
    }
}
#endif
