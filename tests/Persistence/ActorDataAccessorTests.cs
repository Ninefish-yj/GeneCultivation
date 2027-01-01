#if UNIT_TESTS
using Code.Data;
using Xunit;

namespace GeneCultivation.Tests
{
    public class ActorDataAccessorTests
    {
        [Fact]
        public void PooledActorReadsItsCurrentRecordWithoutWaitingForTheNextFrame()
        {
            var actor = new Actor();
            ActorData original = actor.data;
            Assert.Same(original, ActorDataAccessor.GetData(actor));
            var next = new ActorData();
            actor.data = next;
            Assert.Same(next, ActorDataAccessor.GetData(actor));
            Assert.Same(actor.stats, ActorDataAccessor.GetStats(actor));
            ActorDataAccessor.SetData(actor, original);
            Assert.Same(original, actor.data);
        }

        [Fact]
        public void ReadsDoNotCreateRecordsOrContainersDuringWorldTransitions()
        {
            Assert.Null(ActorDataAccessor.GetData(null));
            Assert.Null(ActorDataAccessor.GetStats(null));
            var actor = new Actor { data = null };
            Assert.Null(ActorDataAccessor.GetData(actor));
            ActorDataAccessor.SetData(actor, new ActorData());
            Assert.Null(ActorDataAccessor.GetData(actor).custom_data_float);
        }
    }
}
#endif
