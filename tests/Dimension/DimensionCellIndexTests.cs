#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionCellIndexTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(63)]
        [InlineData(64)]
        [InlineData(65)]
        [InlineData(511)]
        [InlineData(1089)]
        public void EveryRankMatchesSortedSetAfterRepeatedEdits(int capacity)
        {
            var cells = new DimensionCellIndex(capacity);
            var expected = new SortedSet<int>();
            var random = new Random(153);
            Assert.Throws<ArgumentOutOfRangeException>(() => cells.At(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => cells.Set(capacity, true));
            for (int round = 0; round < 12; round++)
            {
                for (int i = capacity - 1; i >= 0; i--)
                {
                    int cell = round == 0 || round == 11 ? i : random.Next(capacity);
                    bool present = round == 0 || round != 11 && random.Next(2) == 1;
                    cells.Set(cell, present);
                    cells.Set(cell, present);
                    if (present) expected.Add(cell); else expected.Remove(cell);
                }
                Assert.Equal(expected.Count, cells.Count);
                int rank = 0;
                foreach (int cell in expected) Assert.Equal(cell, cells.At(rank++));
                Assert.Throws<ArgumentOutOfRangeException>(() => cells.At(cells.Count));
            }
        }

        [Fact]
        public void EightyYearsOfGrowthAndSamplingSurviveRepeatedMidTickReloads()
        {
            var map = new DimensionRleTerrainMap
            {
                ZonesX = 3, ZonesY = 2, TileIds = new List<string> { "soil_low" },
                TileArray = new int[128][], TileAmounts = new int[128][]
            };
            for (int y = 0; y < map.HeightTiles; y++)
            {
                map.TileArray[y] = new[] { 0 };
                map.TileAmounts[y] = new[] { map.WidthTiles };
            }
            var original = new DimensionLiveGrid(map, _ => true);
            var restored = new DimensionLiveGrid(map, _ => true);
            var first = new List<int>();
            var second = new List<int>();
            DimensionEcology Create(DimensionLiveGrid grid, List<int> log) =>
                new DimensionEcology(grid, -135, (x, y) => log.Add(y * grid.Width + x), i => i % 113 == 1);
            var continuous = Create(original, first);
            var reloaded = Create(restored, second);
            continuous.Set(96, 64, DimensionEcology.Grass);
            reloaded.Set(96, 64, DimensionEcology.Grass);
            const double start = 12345.125;
            continuous.Advance(start, start + 4800, _ => { });
            for (int cycle = 0; cycle < 8; cycle++)
            {
                double from = start + 600 * cycle;
                reloaded.Advance(from, from, _ => { });
                reloaded.Advance(from, from + 600, _ => { });
                restored.WriteTo(map);
                restored = new DimensionLiveGrid(map, _ => true);
                reloaded = Create(restored, second);
            }
            Assert.Equal(19201, first.Count);
            Assert.Equal(first, second);
            var sorted = new SortedSet<int>(first);
            int rank = 0;
            foreach (int cell in sorted)
            {
                Assert.Equal(cell, reloaded.GrasslandAt((uint)rank));
                rank++;
            }
            Assert.Equal(continuous.GrasslandAt(uint.MaxValue), reloaded.GrasslandAt(uint.MaxValue));
        }
    }
}
#endif
