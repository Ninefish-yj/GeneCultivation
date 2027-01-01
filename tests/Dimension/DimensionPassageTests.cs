#if UNIT_TESTS
using System;
using System.IO;
using System.Runtime.CompilerServices;
using Code.Dimension;
using Newtonsoft.Json;
using Xunit;

namespace GeneCultivation.Tests
{
    public sealed class DimensionPassageTests
    {
        private const int Month = DimensionEcology.StepsPerMonth;

        [Fact]
        public void SaveMidTripPreservesIdentityPositionClockAndRotation()
        {
            var space = new UnitDimensionSpace { OwnerId = 31, Residents = { 42 } };
            var schedule = space.Passages;
            Assert.Equal(31L, schedule.Candidate(10, space.OwnerId, space.Residents));
            var trip = schedule.Start(31, 5, 8, 10);
            trip.X = 9;
            Assert.Equal(-31L, trip.SceneId);
            Assert.Throws<InvalidOperationException>(() => schedule.Start(31, 1, 1, 11));
            var loaded = JsonConvert.DeserializeObject<UnitDimensionSpace>(JsonConvert.SerializeObject(space));
            var next = loaded.Passages;
            var visitor = Assert.Single(next.Active);
            Assert.Equal((31L, 9, 8), (visitor.ActorId, visitor.X, visitor.Y));
            Assert.Equal(10 + Month, visitor.ReturnTick);
            Assert.Null(next.Candidate(visitor.ReturnTick, loaded.OwnerId, loaded.Residents));
            next.Finish(visitor, visitor.ReturnTick);
            Assert.Empty(next.Active);
            Assert.Null(next.Candidate(visitor.ReturnTick + Month - 1, loaded.OwnerId, loaded.Residents));
            Assert.Equal(42L, next.Candidate(visitor.ReturnTick + Month, loaded.OwnerId, loaded.Residents));
        }

        [Fact]
        public void OldSaveStartsEmptyAndRecallOnlyRemovesOneVisitor()
        {
            var space = JsonConvert.DeserializeObject<UnitDimensionSpace>("{\"OwnerId\":8}");
            var trips = space.Passages;
            Assert.Empty(trips.Active);
            var first = trips.Start(8, 1, 1, 50);
            var second = trips.Start(9, 2, 3, 51);
            trips.Finish(second, 52);
            Assert.Same(first, Assert.Single(trips.Active));
            Assert.Null(trips.Find(9));
            Assert.Throws<InvalidOperationException>(() => trips.Finish(second, 53));
        }

        [Fact]
        public void ReturnCancelsOnlyThisVisitorsRoute()
        {
            var orders = new DimensionOrders { Selected = -12 };
            orders.Forget(12);
            Assert.Equal(-12L, orders.Selected);
            orders.Forget(-12);
            Assert.Null(orders.Selected);
        }

        private static string Source(string file, [CallerFilePath] string test = "") =>
            File.ReadAllText(Path.Combine(Path.GetDirectoryName(test), "..", "..", "Code", "Dimension", file));

        [Fact]
        public void UnitPassagesNeverLoadMapsOrAddDuplicateActors()
        {
            var source = Source("DimensionRealmManager.Passages.cs");
            Assert.Contains("public static bool EnterSpace(", source);
            Assert.DoesNotContain("_requested =", source);
            Assert.DoesNotContain(".loadData(", source);
            Assert.DoesNotContain("actors_data.Add", source);
            Assert.Contains("UpdateVisitors(tick)", Source("DimensionRealmManager.LiveWorld.cs"));
        }
    }
}
#endif
