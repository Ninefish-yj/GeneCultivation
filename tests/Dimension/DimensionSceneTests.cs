#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionSceneTests
    {
        [Fact]
        public void FirstWorldIsCenteredOutsideHomeAndRemovingItRestoresCameraBounds()
        {
            var world = new DimensionMapRect(0, 0, 128, 128);
            var scene = DimensionSceneLayout.Arrange(256, 256, new[] { world });
            Assert.True(world.X >= 256 + DimensionSceneLayout.Gap);
            Assert.Equal(64, world.Y);
            Assert.Equal((world.Right, 256), (scene.Right, scene.Bottom));
            var camera = new DimensionCameraBounds(256, 256, scene.Right, scene.Bottom);
            Assert.False(camera.OutsideHome(255.5f, 255.5f));
            Assert.True(camera.OutsideHome(256, world.Y));
            Assert.False(world.Contains(world.X - 1, world.Y));
            Assert.True(world.Contains(world.X, world.Y));
            Assert.False(world.Contains(world.Right, world.Y));
            Assert.Equal((255, 64), camera.HomeTile(world.X, world.Y));
            Assert.Equal((128f, 128f), camera.SavePosition(world.X, world.Y));

            var empty = DimensionSceneLayout.Arrange(256, 256, Array.Empty<DimensionMapRect>());
            Assert.False(new DimensionCameraBounds(256, 256, empty.Right, empty.Bottom).Extended);
        }

        [Fact]
        public void MixedSizesAndTallWorldsFitInViewWithoutOverlapping()
        {
            var home = new DimensionMapRect(0, 0, 256, 256);
            var worlds = new[]
            {
                new DimensionMapRect(0, 0, 192, 64),
                new DimensionMapRect(0, 0, 64, 128),
                new DimensionMapRect(0, 0, 128, 320),
                new DimensionMapRect(0, 0, 64, 64)
            };
            var scene = DimensionSceneLayout.Arrange(home.Width, home.Height, worlds);
            var camera = new DimensionCameraBounds(home.Width, home.Height, scene.X, scene.Y, scene.Right, scene.Bottom);
            for (int i = 0; i < worlds.Length; i++)
            {
                var world = worlds[i];
                Assert.False(home.Intersects(world));
                Assert.True(scene.Contains(world.X, world.Y));
                Assert.True(scene.Contains(world.Right - 1, world.Bottom - 1));
                Assert.True(camera.OutsideHome(world.X, world.Y));
                for (int j = 0; j < i; j++) Assert.False(worlds[j].Intersects(world));
            }
            Assert.NotEqual(worlds[0].X, worlds[1].X);
            Assert.True(scene.X < 0 && scene.Y < 0);
            foreach (float aspect in new[] { 0.5f, 3f })
            {
                float height = 2 * camera.ZoomLimit(1, aspect);
                Assert.True(height >= scene.Height && height * aspect >= scene.Width);
            }
        }

        [Fact]
        public void StarsSurroundHomeAndInsertingAnEarlierOwnerPreservesPositions()
        {
            var worlds = new List<DimensionMapRect>();
            for (int i = 0; i < 96; i++)
                worlds.Add(new DimensionMapRect(0, 0, 64 * (1 + i % 3), 64 * (1 + i % 4)));
            var bounds = DimensionSceneLayout.Arrange(384, 256, worlds);
            Assert.True(bounds.X < 0 && bounds.Y < 0 && bounds.Right > 384 && bounds.Bottom > 256);
            var previous = worlds.ConvertAll(w => w.Clone());
            worlds.Insert(0, new DimensionMapRect(0, 0, 128, 128));
            DimensionSceneLayout.Arrange(384, 256, worlds);
            for (int i = 0; i < previous.Count; i++)
                Assert.Equal((previous[i].X, previous[i].Y), (worlds[i + 1].X, worlds[i + 1].Y));
            worlds.Add(new DimensionMapRect(0, 0, 384, 256));
            for (int i = 0; i < worlds.Count; i++)
            {
                var r = worlds[i];
                const int gap = DimensionSceneLayout.Gap;
                var padded = new DimensionMapRect(r.X - gap, r.Y - gap, r.Width + 2 * gap, r.Height + 2 * gap);
                for (int j = 0; j < i; j++) Assert.False(padded.Intersects(worlds[j]));
            }
        }

        [Fact]
        public void ExpansionKeepsRemainingOrdersAtTheSameCoordinates()
        {
            var small = new DimensionLiveGrid(SoilMap(), _ => true);
            var orders = new DimensionOrders { Selected = 7 };
            Assert.True(orders.Route(7, small, 5, 3, 5, 6, _ => false));
            Assert.Equal(5 + 64 * 4, orders.Step(7, 5 + 64 * 3, small, _ => false));
            var wider = SoilMap();
            wider.ZonesX = 2;
            foreach (var row in wider.TileAmounts) row[0] = 128;
            var expanded = new DimensionLiveGrid(wider, _ => true);
            orders.RemapWidth(64, 128);
            Assert.Equal(7L, orders.Selected);
            Assert.Equal(2, orders.Remaining(7));
            Assert.Equal(5 + 128 * 5, orders.Step(7, 5 + 128 * 4, expanded, _ => false));
            Assert.Equal(5 + 128 * 6, orders.Step(7, 5 + 128 * 5, expanded, _ => false));
        }

        [Fact]
        public void OnlyEditedRowsAreReencodedAndRetainPaletteOrder()
        {
            var terrain = SoilMap();
            var grid = new DimensionLiveGrid(terrain, _ => true);
            var untouched = terrain.TileArray[2];
            grid.Set(5, 5, "hills");
            grid.Set(2, 1, "soil_low:grass_low");
            grid.WriteChangedRows(terrain, new HashSet<int> { 5, 1 });
            Assert.Same(untouched, terrain.TileArray[2]);
            Assert.Equal(new[] { "soil_low", "soil_low:grass_low", "hills" }, terrain.TileIds);
            var restored = new DimensionLiveGrid(terrain, _ => true);
            Assert.Equal("hills", restored.Get(5, 5));
            Assert.Equal("soil_low:grass_low", restored.Get(2, 1));
        }

        private static DimensionRleTerrainMap SoilMap()
        {
            var map = new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = new List<string> { "soil_low" },
                TileArray = new int[64][], TileAmounts = new int[64][]
            };
            for (int y = 0; y < map.HeightTiles; y++)
            {
                map.TileArray[y] = new[] { 0 };
                map.TileAmounts[y] = new[] { map.WidthTiles };
            }
            return map;
        }

        private static DimensionLiveGrid Grid(DimensionRleTerrainMap map) =>
            new DimensionLiveGrid(map, id => id == "soil_low");

        [Fact]
        public void MovementUsesLocalObstaclesAndStopsIfTerrainChanges()
        {
            var grid = Grid(SoilMap());
            var orders = new DimensionOrders();
            grid.Set(1, 0, "deep_ocean");
            Assert.False(orders.Route(7, grid, 0, 0, -1, 0, _ => false));
            Assert.False(orders.Route(7, grid, 0, 0, 2, 0, i => i == 64));
            Assert.True(orders.Route(7, grid, 0, 0, 2, 0, _ => false));
            Assert.Null(orders.Step(8, 0, grid, _ => false));
            Assert.Null(new DimensionOrders().Step(7, 0, grid, _ => false));
            Assert.Equal(64, orders.Step(7, 0, grid, _ => false));
            grid.Set(1, 1, "mountains");
            Assert.Equal(64, orders.Step(7, 64, grid, _ => false));
            Assert.Null(orders.Step(7, 64, grid, _ => false));
        }

        [Fact]
        public void HomeClockAdvancesOnceAcrossPauseRepeatedSaveAndReturn()
        {
            double home = 500, last = 42;
            var ecology = new DimensionEcology(Grid(SoilMap()), 7, (_, _) => { });
            var ticks = new List<long>();
            foreach (double now in new[] {42d, 42.25, 42.25, 42.75, 43, 43})
            {
                double next = home + DimensionEcology.Elapsed(last, now);
                ecology.Advance(home, next, ticks.Add);
                home = next;
                last = now;
            }
            Assert.Equal(501d, home);
            Assert.Equal(new long[] {2001, 2002, 2003, 2004}, ticks);
            Assert.Throws<InvalidOperationException>(() => DimensionEcology.Elapsed(43, 42));
        }

        [Fact]
        public void WildlifeUsesOnlyUnoccupiedGrassAndRebuildsTheSameHabitatAfterReload()
        {
            var map = SoilMap();
            var grid = Grid(map);
            var ecology = new DimensionEcology(grid, 34, (_, _) => { }, cell => cell == 2);
            Assert.Null(ecology.GrasslandAt(0));
            ecology.Set(2, 0, DimensionEcology.Grass);
            Assert.Null(ecology.GrasslandAt(0));
            ecology.Set(5, 0, DimensionEcology.Grass);
            ecology.Set(1, 0, "soil_high:grass_high");
            Assert.Equal(1, ecology.GrasslandAt(0));
            Assert.Equal(5, ecology.GrasslandAt(1));
            ecology.Set(5, 0, "shallow_waters");
            Assert.Equal(1, ecology.GrasslandAt(1));
            ecology.Advance(0, 10, _ => { });
            grid.WriteTo(map);
            var loaded = new DimensionEcology(Grid(map), 34, (_, _) => { }, cell => cell == 2);
            for (uint sample = 0; sample < 50; sample++)
                Assert.Equal(ecology.GrasslandAt(sample), loaded.GrasslandAt(sample));
        }

        [Fact]
        public void EachLocalClockCrossesMonthBoundariesExactlyOnceIncludingPauseAndReload()
        {
            var monthly = new List<long>();
            void Step(long tick)
            {
                if (tick % DimensionEcology.StepsPerMonth == 0) monthly.Add(tick / DimensionEcology.StepsPerMonth);
            }
            var world = new DimensionEcology(Grid(SoilMap()), 12, (_, _) => { });
            world.Advance(4.75, 5, Step);
            world.Advance(5, 5, Step);
            world.Advance(5, 14.9, Step);
            var restored = new DimensionEcology(Grid(SoilMap()), 12, (_, _) => { });
            restored.Advance(14.9, 20, Step);
            Assert.Equal(new long[] { 1, 2, 3, 4 }, monthly);
        }

        [Fact]
        public void SeededHillsAndWaterFormContinuousTerrainAcrossAnExpansion()
        {
            var space = new UnitDimensionSpace { OwnerId = 18, Size = 30 };
            var region = DimensionLayout.Ensure(space);
            var palette = new DimensionTerrainPalette();
            var first = DimensionLayout.BuildTerrain(region, palette);
            var grid = Grid(first);
            int changes = 0, water = 0, mountain = 0;
            for (int y = 0; y < grid.Height; y++)
                for (int x = 0; x < grid.Width; x++)
                {
                    string tile = grid.Get(x, y);
                    if (tile == "mountains") mountain++;
                    if (tile == "shallow_waters") water++;
                    if (x > 0 && tile != grid.Get(x - 1, y)) changes++;
                }
            Assert.True(mountain > 0 && water > 0);
            Assert.True(changes < grid.Width * grid.Height / 4);
            space.Size = 48;
            var larger = DimensionLayout.Ensure(space);
            var grown = Grid(DimensionLayout.BuildTerrain(larger, palette, first));
            var direct = Grid(DimensionLayout.BuildTerrain(larger, palette));
            for (int y = 0; y < larger.Height; y++)
                for (int x = 0; x < larger.Width; x++) Assert.Equal(direct.Get(x, y), grown.Get(x, y));
        }

        [Fact]
        public void AnchorSeedGrowsOnlyInTheEditedWorld()
        {
            var region = DimensionLayout.Ensure(new UnitDimensionSpace { OwnerId = 18, Size = 30 });
            var map = DimensionLayout.BuildTerrain(region, new DimensionTerrainPalette(), null);
            var first = Grid(map);
            var second = Grid(map);
            var edits = new List<(int, int)>();
            var otherEdits = new List<(int, int)>();
            var a = new DimensionEcology(first, region.TerrainSeed, (x, y) => edits.Add((x, y)));
            var b = new DimensionEcology(second, region.TerrainSeed, (x, y) => otherEdits.Add((x, y)));
            a.Set(region.AnchorX, region.AnchorY, DimensionEcology.Grass);
            a.Advance(0, 0.25, _ => { });
            b.Advance(0, 0.25, _ => { });
            Assert.Equal(2, edits.Count);
            Assert.Empty(otherEdits);
            foreach (var (x, y) in edits)
            {
                Assert.Equal(DimensionEcology.Grass, first.Get(x, y));
                Assert.Equal("soil_low", second.Get(x, y));
            }
        }

        [Fact]
        public void ProtectedCellsNeverJoinTheGrowthFrontier()
        {
            var grid = Grid(SoilMap());
            var ecology = new DimensionEcology(grid, 4, (x, y) => { }, cell => cell == 1 || cell == 64);
            ecology.Set(0, 0, DimensionEcology.Grass);
            ecology.Advance(0, 60, _ => { });
            Assert.Equal("soil_low", grid.Get(1, 0));
            Assert.Equal("soil_low", grid.Get(0, 1));
            Assert.Equal("soil_low", grid.Get(1, 1));
        }

        [Fact]
        public void CornerGrowthRespectsWaterAndClearingGrassRemovesTheFrontier()
        {
            var grid = Grid(SoilMap());
            var edits = new List<(int, int)>();
            var ecology = new DimensionEcology(grid, 7, (x, y) => edits.Add((x, y)));
            ecology.Set(0, 0, DimensionEcology.Grass);
            ecology.Set(1, 0, "shallow_waters");
            ecology.Advance(0, 0.25, _ => { });
            Assert.Equal((0, 1), edits[2]);
            ecology.Set(0, 0, "soil_low");
            ecology.Set(0, 1, "soil_low");
            edits.Clear();
            ecology.Advance(0.25, 5, _ => { });
            Assert.Empty(edits);
            Assert.Equal("shallow_waters", grid.Get(1, 0));
        }

        [Fact]
        public void PauseAndDifferentFrameStepsPreserveGrowthAndMovementTicks()
        {
            var map = SoilMap();
            var fastEdits = new List<(int, int)>();
            var slowEdits = new List<(int, int)>();
            var fastTicks = new List<long>();
            var slowTicks = new List<long>();
            var fast = new DimensionEcology(Grid(map), 41, (x, y) => fastEdits.Add((x, y)));
            var slow = new DimensionEcology(Grid(map), 41, (x, y) => slowEdits.Add((x, y)));
            fast.Set(32, 32, DimensionEcology.Grass);
            slow.Set(32, 32, DimensionEcology.Grass);
            fast.Advance(0, 4, fastTicks.Add);
            for (int i = 0; i < 32; i++)
            {
                slow.Advance(i / 8.0, i / 8.0, slowTicks.Add);
                slow.Advance(i / 8.0, (i + 1) / 8.0, slowTicks.Add);
            }
            Assert.Equal(17, fastEdits.Count);
            Assert.Equal(16, fastTicks.Count);
            Assert.Equal(fastEdits, slowEdits);
            Assert.Equal(fastTicks, slowTicks);
        }

        [Fact]
        public void ReloadAfterEditingRebuildsTheSameGrowthFrontierBetweenTicks()
        {
            var map = SoilMap();
            var grid = Grid(map);
            var expected = new List<(int, int)>();
            var actual = new List<(int, int)>();
            var original = new DimensionEcology(grid, -72, (x, y) => expected.Add((x, y)));
            original.Set(32, 32, DimensionEcology.Grass);
            original.Advance(0, 2.125, _ => { });
            original.Set(32, 32, "shallow_waters");
            original.Set(2, 2, DimensionEcology.Grass);
            grid.WriteTo(map);
            expected.Clear();

            var loaded = Grid(map);
            var resumed = new DimensionEcology(loaded, -72, (x, y) => actual.Add((x, y)));
            original.Advance(2.125, 6.25, _ => { });
            resumed.Advance(2.125, 6.25, _ => { });
            Assert.Equal(17, expected.Count);
            Assert.Equal(expected, actual);
            for (int y = 0; y < grid.Height; y++)
                for (int x = 0; x < grid.Width; x++)
                    Assert.Equal(grid.Get(x, y), loaded.Get(x, y));
        }
    }
}
#endif
