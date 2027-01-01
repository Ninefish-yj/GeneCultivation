#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionRealMapTests
    {
        private static DimensionTerrainPalette Palette() => new DimensionTerrainPalette();

        private static DimensionRleTerrainMap Terrain(DimensionSpaceRegion r, DimensionRleTerrainMap old = null)
            => DimensionLayout.BuildTerrain(r, Palette(), old);

        private static string[][] Rows(DimensionRleTerrainMap map) => DimensionRealMapRules.DecodeRows(map, Palette());

        [Theory]
        [InlineData(256, 64, 2, 2, true)]
        [InlineData(128, 128, 4, 1, true)]
        [InlineData(128, 128, 2, 2, false)]
        [InlineData(256, 128, 2, 2, false)]
        public void OnlyEqualAreaShapeChangesNeedAnExtraTileReset(int width, int height, int x, int y, bool reset)
        {
            Assert.Equal(reset, DimensionRealMapRules.NeedsShapeReset(width, height, x, y));
        }

        [Fact]
        public void TravelSnapshotRestoresOriginalTerrainOnlyOnAffectedRows()
        {
            var map = Terrain(DimensionLayout.Ensure(new UnitDimensionSpace { OwnerId = 5, Size = 1 }));
            var untouched = map.TileArray[1];
            var before = Rows(map);
            Assert.True(DimensionLayout.RestoreTemporaryTerrain(map, new[]
            {
                (0, 0, "soil_low:grass_low"), (0, 0, "lava3"), (63, 0, "deep_ocean")
            }));
            var after = Rows(map);
            Assert.Equal("soil_low:grass_low", after[0][0]);
            Assert.Equal("deep_ocean", after[0][63]);
            Assert.Equal(before[0][1..63], after[0][1..63]);
            Assert.Same(untouched, map.TileArray[1]);
            Assert.False(DimensionLayout.RestoreTemporaryTerrain(map, Array.Empty<(int, int, string)>()));
            Assert.Throws<InvalidOperationException>(() =>
                DimensionLayout.RestoreTemporaryTerrain(map, new[] { (0, 64, "deep_ocean") }));
        }

        [Theory]
        [InlineData(1, 64)]
        [InlineData(30, 128)]
        [InlineData(60, 256)]
        [InlineData(100, 448)]
        public void EachWorldStartsAtZeroAndIsZoneAligned(int size, int expected)
        {
            var space = new UnitDimensionSpace { OwnerId = 1, Size = size };
            var local = DimensionLayout.Ensure(space);
            Assert.Same(local, space.Region);
            Assert.True(local.Carved);
            Assert.Equal(DimensionLayout.LocalLayoutVersion, local.LayoutVersion);
            Assert.Equal((0, 0, expected, expected), (local.X, local.Y, local.Width, local.Height));
            Assert.Equal((expected / 4, expected / 2), (local.GateX, local.GateY));
            Assert.Equal((expected / 2, expected / 2), (local.AnchorX, local.AnchorY));
        }

        [Fact]
        public void IndependentWorldsShareLocalCoordinatesButNoTerrainOrMainMapState()
        {
            var a = new UnitDimensionSpace { OwnerId = 2, Size = 30 };
            var b = new UnitDimensionSpace { OwnerId = 3, Size = 30 };
            var first = DimensionLayout.Ensure(a);
            var second = DimensionLayout.Ensure(b);
            Assert.Equal((first.X, first.Y), (second.X, second.Y));
            Assert.NotEqual(first.TerrainSeed, second.TerrainSeed);
            var mapA = Terrain(first);
            var mapB = Terrain(second);
            Assert.NotSame(mapA.TileArray[0], mapB.TileArray[0]);
            Assert.NotEqual(Rows(mapA)[0], Rows(mapB)[0]);
            a.Size = 100;
            DimensionLayout.Ensure(a);
            Assert.Same(second, b.Region);
            Assert.Equal(128, b.Region.Width);
            string layout = Source("DimensionLayout.cs");
            Assert.DoesNotContain("WorldDimensionMeta", layout);
            Assert.DoesNotContain("MapBox", layout);
            Assert.DoesNotContain("World.world", layout);
        }

        [Fact]
        public void NewTerrainIsDeterministicAndTheGateAndAnchorAreWalkable()
        {
            var r = DimensionLayout.Ensure(new UnitDimensionSpace { OwnerId = 14, Size = 30 });
            var map = Terrain(r);
            var rows = Rows(map);
            Assert.Equal(2, map.ZonesX);
            Assert.Equal(2, map.ZonesY);
            Assert.Contains("soil_low", map.TileIds);
            Assert.Contains("shallow_waters", map.TileIds);
            Assert.Contains("hills", map.TileIds);
            Assert.Contains("mountains", map.TileIds);
            Assert.Contains("deep_ocean", map.TileIds);
            Assert.Contains("close_ocean", map.TileIds);
            Assert.Contains("sand", map.TileIds);
            Assert.DoesNotContain("summit", map.TileIds);
            var again = Rows(Terrain(r));
            for (int y = 0; y < rows.Length; y++) Assert.Equal(rows[y], again[y]);
            for (int y = r.GateY - 1; y <= r.GateY + 1; y++)
                for (int x = r.GateX - 1; x <= r.AnchorX + 1; x++)
                    Assert.Equal("soil_low", rows[y][x]);
            Assert.False(DimensionRealMapRules.IsPassable(DimensionRegionTerrain.Water));
            Assert.False(DimensionRealMapRules.IsPassable(DimensionRegionTerrain.Rock));
            Assert.False(DimensionRealMapRules.IsPassableAt(r, -1, r.GateY));
            Assert.Throws<ArgumentException>(() => Palette().TerrainFor("unknown", "summit"));
        }

        [Fact]
        public void NewTerrainHasLayeredWaterAndCoastWhileExpansionKeepsOldRows()
        {
            var region = DimensionLayout.Ensure(new UnitDimensionSpace { OwnerId = 712, Size = 60 });
            var initial = Terrain(region);
            var rows = Rows(initial);
            Assert.Contains("deep_ocean", initial.TileIds);
            Assert.Contains("close_ocean", initial.TileIds);
            Assert.Contains("sand", initial.TileIds);
            Assert.Contains("mountains", initial.TileIds);
            Assert.Contains("soil_low", initial.TileIds);
            var firstOldRow = initial.TileArray[30];
            region.Width = region.Height = 320;
            var grown = Rows(Terrain(region, initial));
            for (int y = 0; y < rows.Length; y++) Assert.Equal(rows[y], grown[y][..rows[y].Length]);
            Assert.Same(firstOldRow, initial.TileArray[30]);
            Assert.Equal("soil_low", grown[region.GateY][region.GateX]);
            Assert.Equal("soil_low", grown[region.GateY][region.AnchorX]);
        }

        [Fact]
        public void GrowingOneWorldPreservesAllExistingTilesAndLandmarksIncludingAfterInheritance()
        {
            var space = new UnitDimensionSpace { OwnerId = 4, Size = 30 };
            var old = DimensionLayout.Ensure(space);
            var saved = Terrain(old);
            saved.TileIds[0] = "soil_low:grass_low";
            saved.TileIds[1] = "summit";
            var before = Rows(saved);
            space.OwnerId = 5;
            space.Size = 60;
            var region = DimensionLayout.Ensure(space);
            Assert.Equal(old.TerrainSeed, region.TerrainSeed);
            Assert.Equal((old.GateX, old.GateY, old.AnchorX, old.AnchorY),
                (region.GateX, region.GateY, region.AnchorX, region.AnchorY));
            Assert.NotNull(DimensionRealMapRules.FindPathInRegion(region, region.GateX, region.GateY, region.AnchorX, region.AnchorY));
            var after = Rows(Terrain(region, saved));
            Assert.Equal(256, after.Length);
            Assert.Equal(256, after[0].Length);
            for (int y = 0; y < old.Height; y++)
                Assert.Equal(before[y], after[y][..old.Width]);
            Assert.Equal(Palette().TileIdFor(DimensionRealMapRules.TerrainAt(region, 240, 200)), after[200][240]);
            Assert.Equal(128, saved.WidthTiles);
            Assert.Equal(128, saved.HeightTiles);
            space.Size = 30;
            Assert.Equal(256, DimensionLayout.Ensure(space).Width);
        }

        [Fact]
        public void LegacyCoordinatesAndPendingEventAreTranslatedExactlyOnce()
        {
            var old = new DimensionSpaceRegion
            {
                X = 448, Y = 832, Width = 400, Height = 120,
                GateX = 478, GateY = 892, AnchorX = 508, AnchorY = 892,
                TerrainSeed = 47, Carved = true
            };
            var space = new UnitDimensionSpace
            {
                OwnerId = 9, Size = 100, Region = old, PendingEventType = 1,
                PendingEventX = 807, PendingEventY = 849, Energy = 169f
            };
            for (int i = 0; i < 2; i++)
            {
                var local = DimensionLayout.Ensure(space);
                Assert.Equal((0, 0, 448, 448), (local.X, local.Y, local.Width, local.Height));
                Assert.Equal((30, 60, 60, 60), (local.GateX, local.GateY, local.AnchorX, local.AnchorY));
                Assert.Equal(47, local.TerrainSeed);
                Assert.Equal((359f, 17f), (space.PendingEventX, space.PendingEventY));
                Assert.Equal(169f, space.Energy);
            }
            Assert.Equal((448, 832), (old.X, old.Y));
        }

        [Fact]
        public void PendingEventBeforeRealMapsUsesTheLocalAnchor()
        {
            var s = new UnitDimensionSpace { OwnerId = 11, Size = 30, PendingEventType = 1 };
            var local = DimensionLayout.Ensure(s);
            Assert.Equal((float)local.AnchorX, s.PendingEventX);
            Assert.Equal((float)local.AnchorY, s.PendingEventY);
        }

        [Fact]
        public void ExtractLegacyCopiesOnlyTheSelectedRectangleAcrossRleBoundaries()
        {
            var source = Terrain(DimensionLayout.Ensure(new UnitDimensionSpace { OwnerId = 2, Size = 60 }));
            source.TileIds = new List<string> { "deep_ocean", "hills", "soil_low:grass_low", "summit" };
            for (int y = 0; y < source.HeightTiles; y++)
            {
                source.TileArray[y] = new[] { 0, 1, 2, 3, 0 };
                source.TileAmounts[y] = new[] { 100, 40, 54, 54, 8 };
            }
            var old = new DimensionSpaceRegion { X = 128, Y = 128, Width = 120, Height = 120, TerrainSeed = 4 };
            DimensionRealMapRules.RefreshLandmarks(old);
            var local = DimensionLayout.Ensure(new UnitDimensionSpace { Region = old, OwnerId = 2, Size = 30 });
            var extracted = DimensionLayout.ExtractLegacy(source, old, local, Palette());
            var actual = Rows(extracted);
            var original = Rows(source);
            for (int y = 0; y < old.Height; y++)
                Assert.Equal(original[old.Y + y][old.X..(old.X + old.Width)], actual[y][..old.Width]);
            Assert.DoesNotContain("deep_ocean", extracted.TileIds);
            Assert.Contains("soil_low:grass_low", extracted.TileIds);
            Assert.Equal("summit", actual[119][119]);
            Assert.Equal(Palette().TileIdFor(DimensionRealMapRules.TerrainAt(local, 120, 0)), actual[0][120]);
            Assert.Equal(Palette().TileIdFor(DimensionRealMapRules.TerrainAt(local, 0, 120)), actual[120][0]);
            Assert.Equal(256, source.WidthTiles);
            Assert.Equal("deep_ocean", original[0][0]);
            Assert.Equal(128, extracted.WidthTiles);
            old.Y++;
            old.Height = 128;
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.ExtractLegacy(source, old, local, Palette()));
        }

        [Fact]
        public void ExpandingDimensionRemapsFireFrozenAndConwayIndicesWithoutChangingSource()
        {
            var ids = new List<int> { 0, 63, 64, 129, 8191 };
            Assert.Equal(new[] { 0, 63, 128, 257, 16319 }, DimensionLayout.RemapIndices(ids, 64, 128, 128));
            Assert.Equal(8191, ids[4]);
            Assert.Empty(DimensionLayout.RemapIndices(null, 64, 128, 128));
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.RemapIndices(new List<int> { -1 }, 64, 128, 128));
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.RemapIndices(new List<int> { 8192 }, 64, 128, 128));
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.RemapIndices(ids, 64, 128, 32));
        }

        [Theory]
        [InlineData(1, 0, 0)]
        [InlineData(1, 64, 0)]
        [InlineData(1, 0, 64)]
        [InlineData(1, int.MaxValue, 64)]
        [InlineData(1, 64, int.MaxValue)]
        [InlineData(2, 64, 64)]
        [InlineData(3, 0, 0)]
        public void LayoutVersionAndOriginMustAgreeBeforePublishing(int version, int x, int y)
        {
            var old = new DimensionSpaceRegion
            {
                LayoutVersion = version, X = x, Y = y, Width = 64, Height = 64,
                GateX = x, GateY = y, AnchorX = x, AnchorY = y, Carved = true
            };
            var space = new UnitDimensionSpace { OwnerId = 9, Region = old };
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.Ensure(space));
            Assert.Same(old, space.Region);
        }

        [Fact]
        public void CannotExtractAWorldFromTheMainOriginOrFromOutOfBounds()
        {
            var local = DimensionLayout.Ensure(new UnitDimensionSpace { OwnerId = 2, Size = 30 });
            var main = Terrain(local);
            var old = new DimensionSpaceRegion { Width = 64, Height = 64 };
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.ExtractLegacy(main, old, local, Palette()));
            old.X = 64;
            old.Y = 65;
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.ExtractLegacy(main, old, local, Palette()));
            old.Y = 64;
            old.X = 65;
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.ExtractLegacy(main, old, local, Palette()));
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.ExtractLegacy(main, local, local, Palette()));
        }

        [Fact]
        public void LegacyEventOutsideOriginalRegionCannotBeReinterpretedAsAnExpansionTile()
        {
            var old = new DimensionSpaceRegion { X = 128, Y = 128, Width = 120, Height = 120 };
            DimensionRealMapRules.RefreshLandmarks(old);
            var space = new UnitDimensionSpace
            {
                OwnerId = 9, Region = old, Size = 60, PendingEventType = 1, PendingEventX = 248, PendingEventY = 156
            };
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.Ensure(space));
            Assert.Same(old, space.Region);
            Assert.Equal(248f, space.PendingEventX);
        }

        [Fact]
        public void RejectsInvalidRegionsAndDamagedSavedTerrain()
        {
            var invalid = new DimensionSpaceRegion { LayoutVersion = 2, Width = 64, Height = 64, GateX = 64 };
            var space = new UnitDimensionSpace { OwnerId = 5, Size = 16, Region = invalid };
            Assert.Throws<InvalidOperationException>(() => DimensionLayout.Ensure(space));
            Assert.Same(invalid, space.Region);
            var r = DimensionLayout.Ensure(new UnitDimensionSpace { OwnerId = 5, Size = 16 });
            var old = Terrain(r);
            old.TileAmounts[0][0] = 0;
            Assert.Throws<InvalidOperationException>(() => Terrain(r, old));
            old.TileAmounts[0][0] = 64;
            old.TileArray[0][0] = old.TileIds.Count;
            Assert.Throws<InvalidOperationException>(() => Terrain(r, old));
            old.TileArray = Array.Empty<int[]>();
            Assert.Throws<InvalidOperationException>(() => Terrain(r, old));
            r.Width++;
            Assert.Throws<InvalidOperationException>(() => Terrain(r));
            r.Width--;
            r.X = 1;
            Assert.Throws<InvalidOperationException>(() => Terrain(r));
        }

        [Fact]
        public void Boundary_Pathfinding_Never_Leaves_Region_Or_Steps_Into_Void()
        {
            var s = new UnitDimensionSpace { OwnerId = 9, Size = 60 };
            DimensionLayout.Ensure(s);
            DimensionSpaceRegion r = s.Region;
            var path = DimensionRealMapRules.FindPathInRegion(r, r.GateX, r.GateY, r.AnchorX, r.AnchorY);
            Assert.NotNull(path);
            Assert.True(path.Count >= 2);
            foreach (int[] p in path)
            {
                Assert.True(r.Contains(p[0], p[1]));
                Assert.True(DimensionRealMapRules.IsPassableAt(r, p[0], p[1]));
            }
            for (int i = 1; i < path.Count; i++)
            {
                int dx = Math.Abs(path[i][0] - path[i - 1][0]);
                int dy = Math.Abs(path[i][1] - path[i - 1][1]);
                Assert.Equal(1, dx + dy);
            }
            // 目标在矩形外（如虚空）直接拒绝，不允许跨出边界
            Assert.Throws<InvalidOperationException>(() =>
                DimensionRealMapRules.FindPathInRegion(r, r.AnchorX, r.AnchorY, r.X - 1, r.AnchorY));
        }

        [Fact]
        public void Migration_From_V3_Virtual_MiniMap_Preserves_Wallet_And_Clears_Grid_Idempotently()
        {
            var s = new UnitDimensionSpace { OwnerId = 11, Size = 30, Energy = 1234f };
            s.Map = new DimensionSpaceMap { Width = 10, Height = 10, StoredEnergy = 66, Terrain = new byte[100], Feature = new byte[100], EnergyYield = new byte[100] };
            s.Region = null;
            Assert.True(DimensionRealMapRules.MigrateLegacyMiniMap(s));
            Assert.Null(s.Map);
            Assert.Equal(1300f, s.Energy, 2);
            // 第二次调用幂等，不再加钱
            Assert.False(DimensionRealMapRules.MigrateLegacyMiniMap(s));
            Assert.Equal(1300f, s.Energy, 2);
            DimensionLayout.Ensure(s);
            Assert.NotNull(s.Region);
            Assert.True(s.Region.IsValid);
            Assert.Equal("soil_low", new DimensionTerrainPalette().LandTileId);
        }

        [Fact]
        public void RuntimePalette_OnlyUses_RealVanillaTileIds()
        {
            var pal = new DimensionTerrainPalette();
            foreach (string id in DimensionTerrainPalette.RequiredTileIds)
                Assert.True(DimensionVanillaTileIds.IsKnown(id), "非原版 tile id: " + id);
            foreach (string id in new[] { pal.VoidTileId, pal.LandTileId, pal.WaterTileId, pal.ForestTileId, pal.RockTileId })
                Assert.True(DimensionVanillaTileIds.IsKnown(id), "调色板含非原版 tile id: " + id);

            string root = RepoRoot();
            string source = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.RealMap.cs"));
            var literals = System.Text.RegularExpressions.Regex.Matches(source, @"RequireTileId\(""([^""]+)""");
            foreach (System.Text.RegularExpressions.Match m in literals)
                Assert.True(DimensionVanillaTileIds.IsKnown(m.Groups[1].Value), "RequireTileId 非原版 id: " + m.Groups[1].Value);
            var constants = System.Text.RegularExpressions.Regex.Matches(source, @"RequireTileId\(DimensionTerrainPalette\.Default\w+TileId");
            Assert.Equal(DimensionTerrainPalette.RequiredTileIds.Length, constants.Count);
        }

        private static string Source(string file) => File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Dimension", file));

        [Fact]
        public void InitDoesNotLoadOrModifyHomeAndCollapseUsesTheScheduledLoader()
        {
            string source = Source("DimensionRealmManager.cs");
            int start = source.IndexOf("public static void Init()");
            int reload = source.IndexOf("public static void ReloadForWorld(string folder)");
            Assert.True(start >= 0 && reload > start);
            string init = source[start..reload];
            Assert.DoesNotContain("EnsureStagesForEligible(", init);
            Assert.DoesNotContain("LoadMetaFromDisk(", init);
            Assert.DoesNotContain("EnsureWorldRegions(", init);
            Assert.Contains("LoadMetaFromDisk(folder)", source[reload..]);
            string runtime = Source("DimensionRealmManager.RealMap.cs");
            Assert.Contains("DimensionLayout.Ensure(", runtime);
            Assert.Contains("SmoothLoader.isLoading()", runtime);
            Assert.Contains("ProcessTravel(", runtime);
            Assert.DoesNotContain("ExpandMapAndReload", runtime);
            Assert.DoesNotContain("CarveRegionStripLive", runtime);
            Assert.DoesNotContain(".loadData(", runtime);
            Assert.DoesNotContain("new SavedMap(", runtime);
            Assert.Contains(".loadData(", Source("DimensionRealmManager.Travel.cs"));
            string travel = Source("DimensionRealmManager.Travel.cs");
            Assert.Contains("!IsVisiting && _world.Collapsed.Count > 0", travel);
            Assert.Contains("target = PrepareAccretion(load)", travel);
            Assert.True(travel.IndexOf("MapBox.width != load.Width") < travel.IndexOf("_world.Collapsed.RemoveRange"));
            string collapse = Source("DimensionRealmManager.Spaces.cs");
            Assert.True(collapse.IndexOf("QueueAccretion(pSpace)") >= 0);
            Assert.True(collapse.IndexOf("QueueAccretion(pSpace)") < collapse.IndexOf("_spaces.Remove(oldOwnerId)"));
            string merge = Source("DimensionRealmManager.Accretion.cs");
            Assert.Contains("DimensionTerrainTransfer.Apply(", merge);
            Assert.Contains("DimensionEntityTransfer.Apply(", merge);
            Assert.Contains("DimensionLayout.BuildTerrain(", Source("DimensionRealmManager.Worlds.cs"));
        }

        private static string RepoRoot()
        {
            var dir = new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null && !System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "GeneCultivation.csproj")))
                dir = dir.Parent;
            if (dir == null) throw new System.InvalidOperationException("找不到仓库根");
            return dir.FullName;
        }

    }
}
#endif
