#if UNIT_TESTS
using System.Collections.Generic;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// #556 超能概念层纯逻辑核：22 概念字典完整、显式 Key 优先、
    /// 未知 Key 回落系列映射、空 Key 走系列兜底。
    /// </summary>
    public class AbilityCodexConceptTests
    {
        private static AbilityCodexEntry Entry(AbilitySeries pSeries = AbilitySeries.Death, string pConceptKey = null)
        {
            return new AbilityCodexEntry(
                "sprite_999", "测试", "Test", pSeries, 3,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "AtomBeam", null, 0xFF0000u,
                1f, 3f, 1f,
                null, 0f, false,
                "", "", "", "", "",
                pConceptKey);
        }

        [Fact]
        public void Concepts_22Registered_AllFieldsFilled_KeysUnique()
        {
            IReadOnlyList<AbilityCodexConcept> all = AbilityCodexConcepts.All;
            Assert.Equal(22, all.Count);
            HashSet<string> keys = new HashSet<string>();
            foreach (AbilityCodexConcept c in all)
            {
                Assert.False(string.IsNullOrEmpty(c.Key));
                Assert.False(string.IsNullOrEmpty(c.NameZh));
                Assert.False(string.IsNullOrEmpty(c.NameEn));
                Assert.False(string.IsNullOrEmpty(c.Blurb));
                Assert.True(keys.Add(c.Key), "概念 Key 重复: " + c.Key);
            }
        }

        [Fact]
        public void Resolve_ExplicitKey_WinsOverSeries()
        {
            Assert.Equal("fire", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Death, "fire")).Key);
        }

        [Fact]
        public void Resolve_UnknownKey_FallsBackToSeries()
        {
            AbilityCodexConcept resolved = AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Death, "not_a_concept"));
            Assert.NotNull(resolved);
            Assert.Equal("death", resolved.Key);
        }

        [Fact]
        public void Resolve_EmptyKey_UsesSeriesFallback()
        {
            Assert.Equal("beast", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Beast, null)).Key);
            Assert.Equal("fortify", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Body, null)).Key);
            Assert.Equal("insight", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Perception, null)).Key);
            Assert.Equal("psychic", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Mind, null)).Key);
            Assert.Equal("warp", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Space, null)).Key);
            Assert.Equal("spacetime", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Time, null)).Key);
            Assert.Equal("concept", AbilityCodexConcepts.Resolve(Entry(AbilitySeries.Concept, null)).Key);
        }

        [Fact]
        public void Concepts_RemovedKeys_NoLongerResolve()
        {
            Assert.Null(AbilityCodexConcepts.Get("light"));
            Assert.Null(AbilityCodexConcepts.Get("celestial"));
            Assert.Null(AbilityCodexConcepts.Get("myth"));
        }

        [Fact]
        public void Resolve_NullEntry_ReturnsNull()
        {
            Assert.Null(AbilityCodexConcepts.Resolve(null));
        }
    }
}
#endif
