#if UNIT_TESTS
using Code.Combat.Fx;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>领域记录载体·纯逻辑核：键相等、字段透传、共享实例缓存骨架。</summary>
    public class CodexDomainRecordTests
    {
        private static CodexDomainRecord Record(string pEntryId, int pStage)
        {
            return new CodexDomainRecord(pEntryId, pStage, AbilityFxPattern.Field,
                "AtomBeam", "AtomSpark", CodexFxEnvelope.Default(AbilityFxPattern.Field));
        }

        [Fact]
        public void Key_Equal_SameIdSameStage()
        {
            var a = new CodexDomainKey("elem_water", 2);
            var b = new CodexDomainKey("elem_water", 2);

            Assert.Equal(a, b);
            Assert.True(a == b);
            Assert.False(a != b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void Key_NotEqual_DifferentStage()
        {
            var a = new CodexDomainKey("elem_water", 1);
            var b = new CodexDomainKey("elem_water", 2);

            Assert.NotEqual(a, b);
            Assert.True(a != b);
        }

        [Fact]
        public void Key_NotEqual_DifferentId()
        {
            var a = new CodexDomainKey("elem_water", 1);
            var b = new CodexDomainKey("elem_fire", 1);

            Assert.NotEqual(a, b);
        }

        [Fact]
        public void Record_Passthrough_CarriesEntrySelectionAndEnvelope()
        {
            var envelope = CodexFxEnvelope.Default(AbilityFxPattern.Burst);
            var record = new CodexDomainRecord("elem_water", 3, AbilityFxPattern.Burst,
                "DomainVeil", "AtomSpark", envelope);

            Assert.Equal("elem_water", record.EntryId);
            Assert.Equal(3, record.Stage);
            Assert.Equal("elem_water", record.Key.EntryId);
            Assert.Equal(AbilityFxPattern.Burst, record.Pattern);
            Assert.Equal("DomainVeil", record.Art);
            Assert.Equal("AtomSpark", record.SecondaryArt);
            Assert.Same(envelope, record.Envelope);
        }

        [Fact]
        public void Cache_SharedInstance_SameKeyReturnsExisting()
        {
            CodexDomainRecordCache.Clear();

            var first = Record("elem_water", 1);
            CodexDomainRecordCache.Register(first);

            var duplicate = Record("elem_water", 1);
            CodexDomainRecord returned = CodexDomainRecordCache.Register(duplicate);

            Assert.Same(first, returned);
            Assert.Same(first, CodexDomainRecordCache.Get(first.Key));
            Assert.Equal(1, CodexDomainRecordCache.Count);
        }

        [Fact]
        public void Cache_MissingKey_ReturnsNull()
        {
            CodexDomainRecordCache.Clear();

            Assert.Null(CodexDomainRecordCache.Get(new CodexDomainKey("elem_fire", 2)));
        }

        [Fact]
        public void Cache_DifferentKey_IndependentInstances()
        {
            CodexDomainRecordCache.Clear();

            var water = Record("elem_water", 1);
            var fire = Record("elem_fire", 1);
            CodexDomainRecordCache.Register(water);
            CodexDomainRecordCache.Register(fire);

            Assert.Equal(2, CodexDomainRecordCache.Count);
            Assert.Same(water, CodexDomainRecordCache.Get(water.Key));
            Assert.Same(fire, CodexDomainRecordCache.Get(fire.Key));
        }
    }
}
#endif
