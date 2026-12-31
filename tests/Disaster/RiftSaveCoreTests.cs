#if UNIT_TESTS
using System.Collections.Generic;
using Code.Core;
using Code.Disaster;
using Xunit;

namespace GeneCultivation.Tests.Disaster
{
    /// <summary>
    /// 裂隙存档纯逻辑（<see cref="BarrierSaveCore"/>）单测：v1 老档兼容、新档字段往返、
    /// 到期回滚判定、Id 计数器恢复与脏数据归一化。地形回滚用字典仿真网格模拟，不依赖真实世界。
    /// </summary>
    public class RiftSaveCoreTests
    {
        private sealed class MockTile
        {
            public string Type;
            public string Top;
            public bool HasBuilding;
        }

        [Fact]
        public void LegacyV1Save_NoRiftFields_NormalizesToEmptySet()
        {
            // v1 sidecar 无裂隙字段：Rifts 为 null / RiftIdCounter 为 0 → 空清单、计数器 0，不报错。
            var set = BarrierSaveCore.NormalizeRiftSet(0, null);
            Assert.Empty(set.Rifts);
            Assert.Equal(0, set.RiftIdCounter);

            // 屏障数值归一化不受裂隙字段缺失影响
            var snap = BarrierSaveCore.Normalize(120f, -1f, true);
            Assert.Equal(100f, snap.Integrity, 3);
            Assert.Equal(0f, snap.DecayRate, 3);
            Assert.True(snap.BrokenApplied);

            // v1 老档 schema 号按基线识别；当前侧已升到 v2
            Assert.Equal(1, SidecarSchema.Normalize(1));
            Assert.Equal(2, BarrierSaveCore.CurrentSchema);
        }

        [Fact]
        public void RiftSet_RoundTrip_AllFieldsPreserved()
        {
            var tiles = new List<BarrierSaveCore.RiftTileRecord>
            {
                new BarrierSaveCore.RiftTileRecord { X = 3, Y = 4, OriginalType = "soil_low", OriginalTop = "forest" },
                new BarrierSaveCore.RiftTileRecord { X = 5, Y = 6, OriginalType = "sand", OriginalTop = "" },
            };
            var rift = BarrierSaveCore.NormalizeRift(5, 12.75f, 33.25f, 22.5f, 40, 7, true, 1.9f, 43, tiles);
            var set = BarrierSaveCore.NormalizeRiftSet(5, new List<BarrierSaveCore.RiftRecord> { rift });

            Assert.Single(set.Rifts);
            var r = set.Rifts[0];
            Assert.Equal(5, r.Id);
            Assert.Equal(12.75f, r.X, 3);
            Assert.Equal(33.25f, r.Y, 3);
            Assert.Equal(22.5f, r.Power, 3);
            Assert.Equal(40, r.BirthYear);
            Assert.Equal(7, r.Duration);
            Assert.True(r.IsActive);
            Assert.Equal(1.9f, r.VisualScale, 3);
            Assert.Equal(43, r.NextPulseTime);

            Assert.Equal(2, r.ModifiedTiles.Count);
            Assert.Equal(3, r.ModifiedTiles[0].X);
            Assert.Equal(4, r.ModifiedTiles[0].Y);
            Assert.Equal("soil_low", r.ModifiedTiles[0].OriginalType);
            Assert.Equal("forest", r.ModifiedTiles[0].OriginalTop);
            Assert.Equal(5, r.ModifiedTiles[1].X);
            Assert.Equal(6, r.ModifiedTiles[1].Y);
            Assert.Equal("sand", r.ModifiedTiles[1].OriginalType);
            Assert.Equal("", r.ModifiedTiles[1].OriginalTop);

            Assert.Equal(5, set.RiftIdCounter);
        }

        [Fact]
        public void RestoredRift_OnExpiry_RestoresOriginalTypes_SkipsBuildingsAndMatching()
        {
            // 仿真网格：存档后地形已是裂隙后状态；到期回滚按存档原始类型写回。
            var grid = new Dictionary<(int, int), MockTile>
            {
                [(10, 20)] = new MockTile { Type = "void_terrain", Top = null, HasBuilding = false },
                [(11, 20)] = new MockTile { Type = "void_terrain", Top = null, HasBuilding = true },
                [(12, 20)] = new MockTile { Type = "sand", Top = null, HasBuilding = false },
            };

            var tiles = new List<BarrierSaveCore.RiftTileRecord>
            {
                new BarrierSaveCore.RiftTileRecord { X = 10, Y = 20, OriginalType = "soil_low", OriginalTop = "forest" },
                new BarrierSaveCore.RiftTileRecord { X = 11, Y = 20, OriginalType = "soil_low", OriginalTop = null },
                new BarrierSaveCore.RiftTileRecord { X = 12, Y = 20, OriginalType = "sand", OriginalTop = "" },
            };
            var rift = BarrierSaveCore.NormalizeRift(7, 10.5f, 20.5f, 18f, 42, 5, true, 1.4f, 44, tiles);
            var set = BarrierSaveCore.NormalizeRiftSet(7, new List<BarrierSaveCore.RiftRecord> { rift });

            // 模拟到期回滚：与 RestoreRiftVisualEffect 同口径判定，命中则写回原类型 id。
            foreach (var tile in set.Rifts[0].ModifiedTiles)
            {
                if (!grid.TryGetValue((tile.X, tile.Y), out var current)) continue;
                if (BarrierSaveCore.ShouldRestoreTile(tile, current.Type, current.Top, current.HasBuilding))
                {
                    current.Type = tile.OriginalType;
                    current.Top = string.IsNullOrEmpty(tile.OriginalTop) ? null : tile.OriginalTop;
                }
            }

            // 无建筑且类型不同 → 回滚为原类型 / 原顶层
            Assert.Equal("soil_low", grid[(10, 20)].Type);
            Assert.Equal("forest", grid[(10, 20)].Top);
            // 已有建筑 → 保留裂隙后地形，不回滚
            Assert.Equal("void_terrain", grid[(11, 20)].Type);
            // 已与原类型一致 → 跳过
            Assert.Equal("sand", grid[(12, 20)].Type);
        }

        [Fact]
        public void IdCounter_RecoveredFromMaxId_WhenStoredCounterMissing()
        {
            var records = new List<BarrierSaveCore.RiftRecord>
            {
                new BarrierSaveCore.RiftRecord { Id = 3 },
                new BarrierSaveCore.RiftRecord { Id = 7 },
                new BarrierSaveCore.RiftRecord { Id = 2 },
            };

            // 存档计数器缺失（<=0）→ 由清单最大 Id 恢复
            var recovered = BarrierSaveCore.NormalizeRiftSet(0, records);
            Assert.Equal(7, recovered.RiftIdCounter);

            // 存档显式计数器优先
            var explicitCounter = BarrierSaveCore.NormalizeRiftSet(9, records);
            Assert.Equal(9, explicitCounter.RiftIdCounter);
        }

        [Fact]
        public void CorruptOrEmptyData_DoesNotThrow()
        {
            var records = new List<BarrierSaveCore.RiftRecord>
            {
                null,
                new BarrierSaveCore.RiftRecord
                {
                    Id = -4, X = -1f, Y = float.NaN, Power = float.NaN, BirthYear = -2,
                    Duration = 0, IsActive = false, VisualScale = 99f, NextPulseTime = -1, ModifiedTiles = null,
                },
                new BarrierSaveCore.RiftRecord
                {
                    Id = 1, X = 2f, Y = 3f, Power = -5f, BirthYear = 5, Duration = -3, VisualScale = -1f,
                    ModifiedTiles = new List<BarrierSaveCore.RiftTileRecord>
                    {
                        new BarrierSaveCore.RiftTileRecord { X = -1, Y = -2, OriginalType = "   ", OriginalTop = null },
                    },
                },
            };

            var set = BarrierSaveCore.NormalizeRiftSet(-1, records);

            // null 条目跳过；脏值逐条归一化，不抛异常
            Assert.Equal(2, set.Rifts.Count);
            Assert.Equal(1, set.RiftIdCounter);

            var bad = set.Rifts[0];
            Assert.Equal(0, bad.Id);
            Assert.Equal(0f, bad.X, 3);
            Assert.Equal(1f, bad.Power, 3);
            Assert.Equal(0, bad.BirthYear);
            Assert.Equal(1, bad.Duration);
            Assert.Equal(2.6f, bad.VisualScale, 3);
            Assert.Equal(0, bad.NextPulseTime);
            Assert.Empty(bad.ModifiedTiles);

            var ok = set.Rifts[1];
            Assert.Equal(1f, ok.Power, 3);
            Assert.Equal(1, ok.Duration);
            Assert.Equal(0.8f, ok.VisualScale, 3);
            Assert.Equal(0, ok.ModifiedTiles[0].X);
            Assert.Equal(0, ok.ModifiedTiles[0].Y);
            Assert.Equal("", ok.ModifiedTiles[0].OriginalType);
            Assert.Equal("", ok.ModifiedTiles[0].OriginalTop);
        }

        [Theory]
        [InlineData("soil_low", "forest", "void_terrain", null, false, true)]
        [InlineData("soil_low", "forest", "soil_low", "forest", false, false)]
        [InlineData("soil_low", null, "void_terrain", null, true, false)]
        [InlineData("", null, "void_terrain", null, false, false)]
        public void ShouldRestoreTile_Rules(string origType, string origTop, string curType, string curTop,
            bool hasBuilding, bool expect)
        {
            var tile = new BarrierSaveCore.RiftTileRecord { OriginalType = origType, OriginalTop = origTop };
            Assert.Equal(expect, BarrierSaveCore.ShouldRestoreTile(tile, curType, curTop, hasBuilding));
        }
    }
}
#endif
