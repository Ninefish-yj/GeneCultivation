#if UNIT_TESTS
using System.Linq;
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionSceneBrushTests
    {
        [Fact]
        public void OnePressCannotPaintAnotherWorldOrHome()
        {
            var a = new DimensionMapRect(256, 0, 64, 64);
            var b = new DimensionMapRect(320, 0, 64, 64);
            var brush = new DimensionSceneBrush();
            Assert.True(brush.Capture(a, 1, true));
            Assert.False(brush.Capture(b, 2, false));
            Assert.False(brush.Capture(null, 3, false));
            Assert.True(brush.Capture(null, 4, true));
            Assert.False(brush.Capture(a, 5, false));
            Assert.True(brush.Capture(b, 6, true));
        }

        [Fact]
        public void InterruptedDragCannotJoinSeparatedPoints()
        {
            var bounds = new DimensionMapRect(64, 0, 64, 64);
            var brush = new DimensionSceneBrush();
            brush.Capture(bounds, 10, true);
            Assert.Single(brush.Stroke("sand", 0, 0, 0, true));
            brush.Capture(bounds, 11, false);
            var cells = brush.Stroke("sand", 5, 0, 0, true).ToList();
            Assert.Contains((5, 0), cells);
            Assert.Contains((2, 0), cells);
            brush.Capture(null, 12, false);
            brush.Capture(bounds, 13, false);
            Assert.Equal((10, 0), Assert.Single(brush.Stroke("sand", 10, 0, 0, true)));
            brush.Capture(bounds, 16, false);
            Assert.Equal((20, 0), Assert.Single(brush.Stroke("sand", 20, 0, 0, true)));
            brush.Capture(bounds, 17, true);
            Assert.Single(brush.Stroke("sand", 30, 0, 0, true));
            Assert.Single(brush.Stroke("hills", 40, 0, 0, true));
            Assert.Single(brush.Stroke("hills", 42, 0, 0, false));
        }

        [Theory]
        [InlineData("pit_deep_ocean", "deep_ocean")]
        [InlineData("pit_close_ocean", "close_ocean")]
        [InlineData("pit_shallow_waters", "shallow_waters")]
        [InlineData("sand", "sand")]
        [InlineData("soil_low", "soil_low")]
        [InlineData("soil_high", "soil_high")]
        [InlineData("hills", "hills")]
        [InlineData("mountains", "mountains")]
        [InlineData("summit", "summit")]
        public void NativeTileToolsWritePersistentTerrain(string tool, string expected)
        {
            Assert.Equal(expected, DimensionSceneBrush.DrawTile(tool));
            Assert.True(DimensionSceneBrush.EditableGround(expected));
        }

        [Fact]
        public void GrassNeedsBareSoilAndSpecialTilesRemainIntact()
        {
            Assert.Equal("soil_low:grass_low", DimensionSceneBrush.SeedGrass("soil_low"));
            Assert.Equal("soil_high:grass_high", DimensionSceneBrush.SeedGrass("soil_high"));
            Assert.Equal("deep_ocean", DimensionSceneBrush.SeedGrass("deep_ocean"));
            foreach (string id in new[] { "soil_low:wall_iron", "snow_block", "lava0", "border_water" })
            {
                Assert.False(DimensionSceneBrush.EditableGround(id));
                Assert.Null(DimensionSceneBrush.DrawTile(id));
                Assert.Equal(id, DimensionSceneBrush.SeedGrass(id));
            }
        }

        private static DimensionSceneTerrainTools TerrainTools()
        {
            var tools = new DimensionSceneTerrainTools();
            tools.RegisterGround("soil_low", "soil_high", "sand", false);
            tools.RegisterGround("soil_high", "hills", "soil_low", false);
            tools.RegisterGround("hills", "mountains", "soil_high", false);
            tools.RegisterGround("mountains", "summit", "hills", false);
            tools.RegisterGround("summit", "", "mountains", false);
            tools.RegisterGround("sand", "soil_low", "pit_shallow_waters", false);
            tools.RegisterGround("shallow_waters", "sand", "pit_shallow_waters", true);
            tools.RegisterGround("pit_shallow_waters", "sand", "pit_close_ocean", false);
            tools.RegisterGround("pit_close_ocean", "pit_shallow_waters", "pit_deep_ocean", false);
            tools.RegisterGround("pit_deep_ocean", "pit_close_ocean", "", false);
            tools.RegisterSeed("seeds_grass", "grass_low", "grass_high");
            tools.RegisterSeed("seeds_jungle", "jungle_low", "jungle_high");
            return tools;
        }

        [Fact]
        public void SeedsUseRegisteredLowAndHighLayersAndNeverReplaceSpecialTiles()
        {
            var tools = TerrainTools();
            Assert.True(tools.HasSeed("seeds_jungle"));
            Assert.False(tools.HasSeed("fertilizer_plants"));
            Assert.Equal("soil_low:jungle_low", tools.Apply("seeds_jungle", "soil_low:grass_low", null));
            Assert.Equal("soil_high:jungle_high", tools.Apply("seeds_jungle", "soil_high", null));
            Assert.Equal("soil_high:grass_high", tools.Apply("seeds_grass", "soil_high:jungle_high", null));
            foreach (string id in new[] { "sand", "hills", "shallow_waters", "soil_low:wall_iron",
                "soil_high:tnt", "soil_low:jungle_high", "border_water", "lava0" })
                Assert.Equal(id, tools.Apply("seeds_jungle", id, null));
            Assert.Equal("soil_low:wall_iron", tools.Apply("finger", "soil_low:wall_iron", "soil_low"));
            Assert.Equal("soil_low:wall_iron", tools.Apply("shovel_minus", "soil_low:wall_iron", null));
        }

        [Fact]
        public void ElevationRemovesOverlayFirstAndBucketDrainsWaterToItsActualPit()
        {
            var tools = TerrainTools();
            Assert.Equal("soil_high", tools.Apply("spade", "soil_high:jungle_high", null));
            Assert.Equal("soil_low", tools.Apply("shovel_plus", "soil_low:grass_low", null));
            Assert.Equal("soil_low", tools.Apply("shovel_minus", "soil_low:jungle_low", null));
            Assert.Equal("soil_high", tools.Apply("shovel_plus", "soil_low", null));
            Assert.Equal("sand", tools.Apply("shovel_minus", "soil_low", null));
            Assert.Equal("summit", tools.Apply("shovel_plus", "summit", null));
            Assert.Equal("pit_deep_ocean", tools.Apply("shovel_minus", "pit_deep_ocean", null));
            Assert.Equal("pit_shallow_waters", tools.Apply("bucket", "shallow_waters", null));
            Assert.Equal("pit_shallow_waters", tools.Apply("bucket", "pit_shallow_waters", null));
            Assert.Equal("shallow_waters", tools.Apply("spade", "shallow_waters", null));
        }

        [Theory]
        [InlineData("wall_order", true, false, false)]
        [InlineData("wall_evil", false, false, false)]
        [InlineData("wall_ancient", false, false, false)]
        [InlineData("wall_wild", false, true, false)]
        [InlineData("wall_green", false, true, true)]
        [InlineData("wall_iron", false, false, false)]
        [InlineData("wall_light", false, false, false)]
        public void WallToolsRespectNativeRemovalFlagsAndDoNotCopyWalls(string top, bool pickaxe, bool axe, bool sickle)
        {
            var tools = TerrainTools();
            tools.RegisterWall(top, true, pickaxe, axe, sickle);
            Assert.True(tools.HasWall(top));
            string id = tools.Apply(top, "soil_high:jungle_high", null);
            Assert.Equal("soil_high:" + top, id);
            Assert.False(tools.Editable(id));
            Assert.Equal(id, tools.Apply("finger", id, "sand"));
            Assert.Equal(id, tools.Apply("shovel_minus", id, null));
            Assert.Equal(id, tools.Apply("seeds_grass", id, null));
            Assert.Equal("soil_high", tools.Apply("demolish", id, null));
            Assert.Equal(pickaxe ? "soil_high" : id, tools.Apply("pickaxe", id, null));
            Assert.Equal(axe ? "soil_high" : id, tools.Apply("axe", id, null));
            Assert.Equal(sickle ? "soil_high" : id, tools.Apply("sickle", id, null));
            Assert.Equal(axe, tools.Editable(id, "axe"));
            Assert.False(tools.Editable("soil_high:tnt", "demolish"));
            Assert.Equal("soil_high:tnt", tools.Apply(top, "soil_high:tnt", null));
            Assert.Equal("soil_low:grass_low", tools.Apply("demolish", "soil_low:grass_low", null));
        }

        [Fact]
        public void WallBlocksMovementAndRegrowthAcrossReloadUntilRemoved()
        {
            var map = SoilMap();
            var tools = TerrainTools();
            tools.RegisterWall("wall_order", true, true, false, false);
            var grid = new DimensionLiveGrid(map, id => id == "soil_high");
            var other = new DimensionLiveGrid(map, id => id == "soil_high");
            var ecology = new DimensionEcology(grid, 17, (_, _) => { });
            ecology.Set(0, 0, DimensionEcology.HighGrass);
            ecology.Set(1, 0, tools.Apply("wall_order", grid.Get(1, 0), null));
            ecology.Set(0, 1, tools.Apply("wall_order", grid.Get(0, 1), null));
            ecology.Advance(0, 5, _ => { });
            Assert.Equal(0, grid.NextCell(0, 1, 1, 17));
            Assert.True(other.CanStand(1, 0));
            grid.WriteTo(map);
            var loaded = new DimensionLiveGrid(map, id => id == "soil_high");
            Assert.False(loaded.CanStand(1, 0));
            Assert.False(loaded.CanStand(0, 1));
            var resumed = new DimensionEcology(loaded, 17, (_, _) => { });
            resumed.Set(1, 0, tools.Apply("pickaxe", loaded.Get(1, 0), null));
            Assert.Equal("soil_high", loaded.Get(1, 0));
            Assert.Equal(1, loaded.NextCell(0, 1, 1, 17));
            resumed.Advance(5, 6, _ => { });
            Assert.Equal(DimensionEcology.HighGrass, loaded.Get(1, 0));
            Assert.False(loaded.CanStand(0, 1));
        }

        [Fact]
        public void FingerAndShovelStateCannotLeakBetweenGesturesOrMaps()
        {
            var brush = new DimensionSceneBrush();
            var a = new DimensionMapRect(256, 0, 64, 64);
            var b = new DimensionMapRect(320, 0, 64, 64);
            Assert.True(brush.Capture(a, 1, true));
            Assert.Equal("soil_low:jungle_low", brush.BeginTool("finger", "soil_low:jungle_low"));
            Assert.False(brush.Capture(b, 2, false));
            Assert.True(brush.Capture(a, 3, false));
            Assert.Equal("soil_low:jungle_low", brush.BeginTool("finger", "sand"));
            Assert.True(brush.Capture(b, 4, true));
            Assert.Null(brush.BeginTool("finger", null));
            Assert.Null(brush.BeginTool("finger", "sand"));
            Assert.True(brush.Capture(b, 5, true));
            Assert.Equal("sand", brush.BeginTool("finger", "sand"));
            brush.BeginTool("shovel_minus", "sand");
            Assert.True(brush.FirstStep(75));
            Assert.False(brush.FirstStep(75));
            Assert.True(brush.FirstStep(76));
            brush.Capture(a, 6, true);
            brush.BeginTool("shovel_minus", "sand");
            Assert.True(brush.FirstStep(75));
        }

        [Fact]
        public void SpawnListsChooseOneEligibleCandidateWithoutUsingTheSingleId()
        {
            string Eligible(string id) => id == "human" || id == "orc" || id == "elf" ? id : null;
            Assert.Equal("human", DimensionScenePlacement.Choose("human", null, 1, 1, Eligible));
            Assert.Equal("elf", DimensionScenePlacement.Choose("elf", new string[0], 2, 2, Eligible));
            Assert.Null(DimensionScenePlacement.Choose("human", new[] { "dragon" }, 1, 1, Eligible));
            var choices = new[] { "orc", "dragon", "elf" };
            var selected = new HashSet<string>();
            for (int i = 1; i < 20; i++)
            {
                string unit = DimensionScenePlacement.Choose("human", choices, 1, i, Eligible);
                Assert.Equal(unit, DimensionScenePlacement.Choose("human", choices, 1, i, Eligible));
                selected.Add(unit);
            }
            Assert.True(selected.SetEquals(new[] { "orc", "elf" }));
        }

        [Fact]
        public void RepeatedPlacementUsesFreeNeighborsOnlyAndCannotWrapOrCrossBarriers()
        {
            var grid = new DimensionLiveGrid(SoilMap(), tile => tile == "soil_high");
            var occupied = new HashSet<int>();
            bool Allowed(int x, int y) => x != 62 || y != 0;
            int? Place(int x, int y, bool repeat) =>
                DimensionScenePlacement.Landing(grid, x, y, repeat, occupied, Allowed);
            Assert.Equal(63, Place(63, 0, false));
            occupied.Add(63);
            Assert.Null(Place(63, 0, false));
            Assert.Equal(127, Place(63, 0, true));
            occupied.Add(127);
            Assert.Null(Place(63, 0, true));
            Assert.Null(Place(62, 0, true));
            occupied.Remove(127);
            grid.Set(63, 1, "deep_ocean");
            Assert.Null(Place(63, 1, true));
            Assert.Null(Place(63, 0, true));
        }

        private static DimensionRleTerrainMap SoilMap()
        {
            var map = new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = new List<string> { "soil_high" },
                TileArray = new int[64][], TileAmounts = new int[64][]
            };
            for (int y = 0; y < map.HeightTiles; y++)
            {
                map.TileArray[y] = new[] { 0 };
                map.TileAmounts[y] = new[] { map.WidthTiles };
            }
            return map;
        }

        [Fact]
        public void PaintedBiomeSurvivesRleReloadWithoutChangingTheOtherGrid()
        {
            var map = SoilMap();
            var other = new DimensionLiveGrid(map, _ => true);
            var painted = new DimensionLiveGrid(map, _ => true);
            var ecology = new DimensionEcology(painted, 3, (_, _) => { });
            var tools = TerrainTools();
            ecology.Set(63, 63, tools.Apply("seeds_jungle", painted.Get(63, 63), null));
            ecology.Set(62, 63, tools.Apply("finger", painted.Get(62, 63), painted.Get(63, 63)));
            painted.WriteTo(map);
            var restored = new DimensionLiveGrid(map, _ => true);
            Assert.Equal("soil_high:jungle_high", restored.Get(63, 63));
            Assert.Equal("soil_high:jungle_high", restored.Get(62, 63));
            Assert.Equal("soil_high", restored.Get(61, 63));
            Assert.Equal("soil_high", other.Get(63, 63));
        }
    }
}
#endif
