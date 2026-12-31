using System;
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 维度系统 v4「虚空底 + 真实地图矩形」技术验证样板：
    /// 扩图重载旧主世界保持、虚空中开辟矩形生成真实地形/可落单位、两区域并排布局、旧档迁移、边界寻路不越虚空。
    /// </summary>
    public class DimensionRealMapTests
    {
        private static DimensionTerrainPalette Palette()
        {
            return new DimensionTerrainPalette
            {
                VoidTileId = "summit", LandTileId = "soil_low", WaterTileId = "shallow_waters",
                ForestTileId = "hills", RockTileId = "mountains"
            };
        }

        private static DimensionRleTerrainMap MakeOldMap(int zonesX, int zonesY)
        {
            // 旧主世界 2×2 zone = 128×128 tile：按坐标造多种真实 tile，验证扩图后逐格保持
            int w = zonesX * 64, h = zonesY * 64;
            var map = new DimensionRleTerrainMap
            {
                ZonesX = zonesX, ZonesY = zonesY,
                TileIds = new List<string> { "soil_low", "hills", "shallow_waters", "mountains", "deep_ocean" },
                TileArray = new int[h][], TileAmounts = new int[h][]
            };
            for (int y = 0; y < h; y++)
            {
                var idx = new List<int>();
                var amt = new List<int>();
                string last = null;
                for (int x = 0; x < w; x++)
                {
                    string id;
                    if (x == 0 || y == 0 || x == w - 1 || y == h - 1) id = "deep_ocean";
                    else if ((x / 7 + y / 5) % 4 == 0) id = "hills";
                    else if (x % 31 == 0 && y % 29 == 0) id = "mountains";
                    else if (y > h / 2 && x < w / 3) id = "shallow_waters";
                    else id = "soil_low";
                    if (id == last) amt[amt.Count - 1]++;
                    else
                    {
                        idx.Add(map.TileIds.IndexOf(id));
                        amt.Add(1);
                        last = id;
                    }
                }
                map.TileArray[y] = idx.ToArray();
                map.TileAmounts[y] = amt.ToArray();
            }
            return map;
        }

        [Fact]
        public void Expand_Reload_Preserves_Entire_Old_MainWorld_TileByTile_And_Fills_Void()
        {
            var old = MakeOldMap(2, 2);
            var world = new WorldDimensionMeta();
            var spaces = new List<UnitDimensionSpace>
            {
                new UnitDimensionSpace { OwnerId = 101, Size = DimensionRealmRules.EmbryoBaseSize }
            };
            bool need = DimensionRealMapRules.LayoutWorld(world, spaces, 128, 128);
            Assert.True(need);
            Assert.Equal(0, world.MainRegion.X); Assert.Equal(0, world.MainRegion.Y);
            Assert.Equal(128, world.MainRegion.Width); Assert.Equal(128, world.MainRegion.Height);
            Assert.True(world.CanvasZonesX * 64 >= 256);
            Assert.True(world.CanvasZonesY * 64 >= 384); // 128 主世界 + 64 隔离 + 120 空间 + 64 底部隔离 -> 384

            var pal = Palette();
            var carves = new List<DimensionRealMapRules.CarveRequest>
            {
                new DimensionRealMapRules.CarveRequest { Region = spaces[0].Region, Seed = spaces[0].Region.TerrainSeed }
            };
            DimensionMapExpansionPlan plan = DimensionRealMapRules.BuildExpansionPlan(
                old, world.CanvasZonesX, world.CanvasZonesY, pal, carves);

            // 旧主世界 128×128 全部逐格保持
            Assert.True(DimensionRealMapRules.VerifyOldCanvasPreserved(old, plan.NewMap, pal));
            var oldRows = DimensionRealMapRules.DecodeRows(old, pal);
            var newRows = DimensionRealMapRules.DecodeRows(plan.NewMap, pal);
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                    Assert.Equal(oldRows[y][x], newRows[y][x]);

            // 新增区域在主世界之外、先铺虚空、空间矩形内生成真实地形（非虚空），隔离带全是虚空
            DimensionSpaceRegion r = spaces[0].Region;
            Assert.False(r.ToRect().Intersects(world.MainRegion));
            Assert.True(r.X >= world.MainRegion.Right + DimensionRealMapRules.VoidGapTiles);
            Assert.True(r.Y >= world.MainRegion.Bottom + DimensionRealMapRules.VoidGapTiles);
            for (int y = 0; y < plan.NewHeightTiles; y++)
            {
                for (int x = 0; x < plan.NewWidthTiles; x++)
                {
                    bool inOld = x < 128 && y < 128;
                    bool inRegion = r.Contains(x, y);
                    if (inOld || inRegion) continue;
                    Assert.Equal("summit", newRows[y][x]); // 主世界矩形之外全部真正虚空，没有 deep_ocean 兜底填充
                }
            }
            int realTiles = 0;
            for (int y = r.Y; y < r.Y + r.Height; y++)
                for (int x = r.X; x < r.X + r.Width; x++)
                    if (newRows[y][x] != "summit") realTiles++;
            Assert.True(realTiles > r.Width * r.Height / 2);
            // 门/锚点落在真实可通行陆地
            Assert.Equal("soil_low", newRows[r.AnchorY][r.AnchorX]);
            Assert.Equal("soil_low", newRows[r.GateY][r.GateX]);
        }

        [Fact]
        public void Expand_Remaps_Flat_Tile_Indices_For_Fire_Frozen_Conway()
        {
            var old = MakeOldMap(2, 2);
            int oldFlat = 40 * 128 + 37; // (37,40) 旧平铺索引
            int newFlat = 40 * 256 + 37;
            var remapped = DimensionRealMapRules.RemapFlatIndices(new List<int> { oldFlat }, new[] { 0 }.Length == 1 ? BuildMap(128, 128, 256) : null, 128 * 128);
            Assert.Equal(newFlat, remapped[0]);
            Assert.Throws<InvalidOperationException>(() => DimensionRealMapRules.RemapFlatIndices(new List<int> { 128 * 128 }, BuildMap(128, 128, 256), 128 * 128));
        }

        private static int[] BuildMap(int oldW, int oldH, int newW)
        {
            var map = new int[oldW * oldH];
            for (int y = 0; y < oldH; y++)
                for (int x = 0; x < oldW; x++)
                    map[y * oldW + x] = y * newW + x;
            return map;
        }

        [Fact]
        public void Layout_Two_Spaces_Are_SideBySide_With_MainWorld_And_Never_Overlap()
        {
            var world = new WorldDimensionMeta();
            var spaces = new List<UnitDimensionSpace>
            {
                new UnitDimensionSpace { OwnerId = 1, Size = 30 },
                new UnitDimensionSpace { OwnerId = 2, Size = 60 },
            };
            DimensionRealMapRules.LayoutWorld(world, spaces, 128, 128);
            DimensionSpaceRegion a = spaces[0].Region, b = spaces[1].Region;
            Assert.False(a.ToRect().Intersects(world.MainRegion));
            Assert.False(b.ToRect().Intersects(world.MainRegion));
            Assert.False(a.ToRect().Intersects(b.ToRect()));
            // 同一真实地图视野：两个空间与主世界都落在画布内，同一坐标系并排
            Assert.True(a.X + a.Width <= world.CanvasZonesX * 64);
            Assert.True(b.X + b.Width <= world.CanvasZonesX * 64);
            Assert.True(b.Y + b.Height <= world.CanvasZonesY * 64);
            Assert.Equal(a.X, b.X);
            Assert.Equal(a.Y + a.Height + DimensionRealMapRules.VoidGapTiles, b.Y);

            // 布局幂等：重复调用不改变任何区域坐标/尺寸
            var snapA = a.Clone(); var snapB = b.Clone(); var main = world.MainRegion.Clone();
            bool needAgain = DimensionRealMapRules.LayoutWorld(world, spaces, world.CanvasZonesX * 64, world.CanvasZonesY * 64);
            Assert.False(needAgain);
            Assert.Equal(snapA.X, a.X); Assert.Equal(snapA.Y, a.Y);
            Assert.Equal(snapB.X, b.X); Assert.Equal(snapB.Y, b.Y);
            Assert.Equal(main.Width, world.MainRegion.Width);
        }

        [Fact]
        public void Space_Expansion_Grows_Only_Right_And_Stays_Disjoint()
        {
            var world = new WorldDimensionMeta();
            var a = new UnitDimensionSpace { OwnerId = 1, Size = 30 };
            var b = new UnitDimensionSpace { OwnerId = 2, Size = 30 };
            DimensionRealMapRules.LayoutWorld(world, new List<UnitDimensionSpace> { a, b }, 128, 128);
            int oldHeightA = a.Region.Height, oldY = a.Region.Y, oldWidthA = a.Region.Width;
            a.Size = 100; // 升档到固化尺寸
            bool need = DimensionRealMapRules.LayoutWorld(world, new List<UnitDimensionSpace> { a, b }, MapWorld(world).x, MapWorld(world).y);
            Assert.True(need);
            Assert.Equal(oldY, a.Region.Y);
            Assert.Equal(oldHeightA, a.Region.Height);
            Assert.True(a.Region.Width > oldWidthA);
            Assert.False(a.Region.ToRect().Intersects(b.Region.ToRect()));
            Assert.True(a.Region.X + a.Region.Width <= world.CanvasZonesX * 64);
        }

        private static (int x, int y) MapWorld(WorldDimensionMeta w) => (w.CanvasZonesX * 64, w.CanvasZonesY * 64);

        [Fact]
        public void Carve_In_Void_Produces_Real_Terrain_And_Units_Can_Stand_On_It()
        {
            var world = new WorldDimensionMeta();
            var s = new UnitDimensionSpace { OwnerId = 5, Size = 60 };
            DimensionRealMapRules.LayoutWorld(world, new List<UnitDimensionSpace> { s }, 128, 128);
            DimensionSpaceRegion r = s.Region;
            var pal = Palette();
            var old = MakeOldMap(2, 2);
            var plan = DimensionRealMapRules.BuildExpansionPlan(old, world.CanvasZonesX, world.CanvasZonesY, pal,
                new List<DimensionRealMapRules.CarveRequest> { new DimensionRealMapRules.CarveRequest { Region = r, Seed = r.TerrainSeed } });
            var rows = DimensionRealMapRules.DecodeRows(plan.NewMap, pal);
            int land = 0, water = 0, forest = 0, rock = 0;
            for (int y = r.Y; y < r.Y + r.Height; y++)
                for (int x = r.X; x < r.X + r.Width; x++)
                {
                    switch (rows[y][x])
                    {
                        case "soil_low": land++; break;
                        case "shallow_waters": water++; break;
                        case "hills": forest++; break;
                        case "mountains": rock++; break;
                        default: Assert.Fail("空间矩形内出现非真实地形: " + rows[y][x]); break;
                    }
                }
            Assert.True(land > 0 && forest > 0);
            Assert.True(water + rock > 0);
            // 主世界矩形之外除该空间矩形外没有 deep_ocean 等默认地形
            Assert.True(DimensionRealMapRules.IsPassableAt(r, r.AnchorX, r.AnchorY));
            Assert.True(DimensionRealMapRules.IsPassableAt(r, r.GateX, r.GateY));
            Assert.False(DimensionRealMapRules.IsPassableAt(r, r.X - 1, r.Y)); // 虚空不可通行
        }

        [Fact]
        public void Boundary_Pathfinding_Never_Leaves_Region_Or_Steps_Into_Void()
        {
            var s = new UnitDimensionSpace { OwnerId = 9, Size = 60 };
            var world = new WorldDimensionMeta();
            DimensionRealMapRules.LayoutWorld(world, new List<UnitDimensionSpace> { s }, 128, 128);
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
            var world = new WorldDimensionMeta();
            DimensionRealMapRules.LayoutWorld(world, new List<UnitDimensionSpace> { s }, 128, 128);
            Assert.NotNull(s.Region);
            Assert.True(s.Region.IsValid);
            Assert.Equal("soil_low", new DimensionTerrainPalette().LandTileId);
        }

        [Fact]
        public void ReLayout_From_Existing_Larger_Canvas_Does_Not_Shrink_Or_Move_Old_MainWorld()
        {
            var world = new WorldDimensionMeta();
            var a = new UnitDimensionSpace { OwnerId = 1, Size = 30 };
            var b = new UnitDimensionSpace { OwnerId = 2, Size = 30 };
            DimensionRealMapRules.LayoutWorld(world, new List<UnitDimensionSpace> { a }, 384, 384);
            Assert.Equal(0, world.MainRegion.X); Assert.Equal(0, world.MainRegion.Y);
            Assert.Equal(384, world.MainRegion.Width); Assert.Equal(384, world.MainRegion.Height);
            int czx = world.CanvasZonesX, czy = world.CanvasZonesY;
            DimensionRealMapRules.LayoutWorld(world, new List<UnitDimensionSpace> { a, b }, 384, 384);
            Assert.Equal(384, world.MainRegion.Width);
            Assert.True(world.CanvasZonesX >= czx && world.CanvasZonesY >= czy);
            Assert.Equal(0, world.MainRegion.X);
            Assert.Equal(0, world.MainRegion.Y);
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
            Assert.Equal(5, constants.Count);
        }

        [Fact]
        public void ModLoad_DataInit_DoesNotLayoutMap_WorldLoadedDoes()
        {
            string root = RepoRoot();
            string source = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.cs"));
            int initStart = source.IndexOf("public static void Init()");
            int initEnd = source.IndexOf("/// <summary>读档/新世界加载", initStart);
            Assert.True(initStart >= 0 && initEnd > initStart);
            string initBody = source.Substring(initStart, initEnd - initStart);
            Assert.DoesNotContain("SyncRegionPresenceAfterLoad", initBody);
            Assert.DoesNotContain("EnsureWorldRegions", initBody);
            int reloadStart = source.IndexOf("public static void ReloadForWorld(string folder)");
            Assert.True(reloadStart > 0);
            string reloadBody = source.Substring(reloadStart, Math.Min(450, source.Length - reloadStart));
            Assert.DoesNotContain("EnsureStagesForEligible", initBody);
            Assert.DoesNotContain("LoadMetaFromDisk", initBody);
            Assert.Contains("LoadMetaFromDisk(folder)", reloadBody);
            Assert.Contains("_layoutPending = true", source.Substring(reloadStart, 650));
            string runtime = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.RealMap.cs"));
            Assert.Contains("_expansion != null || SmoothLoader.isLoading()", runtime);
            Assert.DoesNotContain(".loadData(", runtime);
            Assert.Contains("actor.stopMovement();", runtime);
            Assert.Contains("actor.setCurrentTilePosition(tile);", runtime);
            string expansion = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "Code", "Dimension", "DimensionRealmManager.Expansion.cs"));
            Assert.Contains("SaveManager.saveStatsIn(folder)", expansion);
            Assert.Contains("loadData(snapshot, folder)", expansion);
        }

        [Fact]
        public void EmptyWorld_DoesNotExpand_AndLocksOriginalBounds()
        {
            var world = new WorldDimensionMeta();
            var spaces = new Dictionary<long, UnitDimensionSpace>();
            var layout = new DimensionLayout(world, spaces.Values, 128, 192);
            Assert.False(layout.NeedExpand);
            Assert.Null(world.MainRegion);
            layout.Publish(world, spaces);
            Assert.Equal(128, world.MainRegion.Width);
            Assert.Equal(192, world.MainRegion.Height);
            Assert.Empty(layout.Carves);
        }

        [Fact]
        public void Layout_RejectsCorruptBounds_WithoutReassigningExistingRegions()
        {
            var world = new WorldDimensionMeta { MainRegion = new DimensionMapRect(0, 0, 192, 128) };
            var space = new UnitDimensionSpace { OwnerId = 9, Size = 30, Region = new DimensionSpaceRegion() };
            Assert.Throws<InvalidOperationException>(() => new DimensionLayout(world, Array.Empty<UnitDimensionSpace>(), 128, 128));
            Assert.Throws<InvalidOperationException>(() => new DimensionLayout(world, new[] { space }, 192, 128));
            Assert.Equal(0, space.Region.Width);
        }

        [Fact]
        public void SecondExpansion_OnlyCarvesNewStrip_AndCommitsAfterReload()
        {
            var pal = Palette();
            var old = MakeOldMap(2, 2);
            old.TileIds[0] = "soil_low:grass_low";
            var world = new WorldDimensionMeta();
            var space = new UnitDimensionSpace { OwnerId = 5, Size = 30, PendingEventType = (int)DimensionPendingEvent.SpaceRift };
            var spaces = new Dictionary<long, UnitDimensionSpace> { [5] = space };
            var first = new DimensionLayout(world, spaces.Values, 128, 128);
            var before = DimensionRealMapRules.BuildExpansionPlan(old, first.Canvas.CanvasZonesX, first.Canvas.CanvasZonesY, pal, first.Carves).NewMap;
            Assert.Null(space.Region);
            Assert.Contains("soil_low:grass_low", before.TileIds);
            first.Publish(world, spaces);
            var previous = space.Region.Clone();
            Assert.Equal(previous.AnchorX, space.PendingEventX);
            Assert.True(previous.Carved);
            space.Size = 80;
            var second = new DimensionLayout(world, spaces.Values, before.WidthTiles, before.HeightTiles);
            Assert.True(second.NeedExpand);
            Assert.Equal(previous.Width, space.Region.Width);
            Assert.Equal(previous.X + previous.Width, Assert.Single(second.Carves).CarveFromX);
            var after = DimensionRealMapRules.BuildExpansionPlan(before, second.Canvas.CanvasZonesX, second.Canvas.CanvasZonesY, pal, second.Carves).NewMap;
            Assert.False(DimensionRealMapRules.VerifyOldCanvasPreserved(before, after, pal));
            Assert.True(DimensionRealMapRules.VerifyOldCanvasPreserved(before, after, pal, second.Carves));
            second.Publish(world, spaces);
            Assert.Equal(previous.GateX, space.Region.GateX);
            Assert.Equal(previous.AnchorX, space.Region.AnchorX);
            Assert.Equal(320, space.Region.Width);
            var reload = new DimensionLayout(world, spaces.Values, after.WidthTiles, after.HeightTiles);
            Assert.False(reload.NeedExpand);
            Assert.Empty(reload.Carves);
            Assert.Throws<InvalidOperationException>(() => new DimensionLayout(world, spaces.Values, 128, 128));
        }

        [Fact]
        public void Layout_ReservesRetiredLanes_AndRejectsOverlappingStrips()
        {
            var world = new WorldDimensionMeta { MainRegion = new DimensionMapRect(0, 0, 128, 128), LastLaneBottom = 312 };
            var a = new UnitDimensionSpace { OwnerId = 1, Size = 30 };
            DimensionRealMapRules.LayoutWorld(world, new[] { a }, 384, 384);
            Assert.Equal(376, a.Region.Y);
            var b = new UnitDimensionSpace { OwnerId = 2, Size = 30, Region = a.Region.Clone() };
            b.Region.X += 400;
            Assert.Throws<InvalidOperationException>(() => DimensionRealMapRules.LayoutWorld(world, new[] { a, b }, 384, 384));
        }

        [Fact]
        public void Rle_RejectsMissingRows_InvalidIndices_AndNonPositiveRuns()
        {
            var old = MakeOldMap(1, 1);
            old.TileAmounts[0][0] = 0;
            Assert.Throws<InvalidOperationException>(() => DimensionRealMapRules.DecodeRows(old, Palette()));
            old.TileAmounts[0][0] = 64;
            old.TileArray[0][0] = old.TileIds.Count;
            Assert.Throws<InvalidOperationException>(() => DimensionRealMapRules.DecodeRows(old, Palette()));
            old.TileArray = Array.Empty<int[]>();
            Assert.Throws<InvalidOperationException>(() => DimensionRealMapRules.DecodeRows(old, Palette()));
        }

        [Fact]
        public void Carving_RejectsOccupiedOrOutOfBoundsCells_AndWaterIsNotWalkable()
        {
            var old = MakeOldMap(1, 1);
            var r = new DimensionSpaceRegion { Width = 64, Height = 64 };
            var requests = new[] { new DimensionRealMapRules.CarveRequest { Region = r } };
            Assert.Throws<InvalidOperationException>(() => DimensionRealMapRules.BuildExpansionPlan(old, 2, 2, Palette(), requests));
            r.X = 65;
            Assert.Throws<InvalidOperationException>(() => DimensionRealMapRules.BuildExpansionPlan(old, 2, 2, Palette(), requests));
            Assert.False(DimensionRealMapRules.IsPassable(DimensionRegionTerrain.Water));
            Assert.Throws<ArgumentException>(() => Palette().TerrainFor("unknown", "summit"));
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
