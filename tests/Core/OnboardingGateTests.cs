#if UNIT_TESTS
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    /// <summary>一次性引导门：未提示过可取走，取走后重复触发不再弹；清空后可再次取走。</summary>
    public class OnboardingGateTests
    {
        [Fact]
        public void FirstTime_TakeReturnsTrue_Once()
        {
            OnboardingGate.ResetForTests();
            Assert.True(OnboardingGate.ShouldShow(OnboardingGate.KeyFirstWorld));
            Assert.True(OnboardingGate.Take(OnboardingGate.KeyFirstWorld));
            Assert.False(OnboardingGate.ShouldShow(OnboardingGate.KeyFirstWorld));
            Assert.False(OnboardingGate.Take(OnboardingGate.KeyFirstWorld));
        }

        [Fact]
        public void DistinctKeys_Independent()
        {
            OnboardingGate.ResetForTests();
            Assert.True(OnboardingGate.Take(OnboardingGate.KeyFirstWorld));
            Assert.True(OnboardingGate.ShouldShow(OnboardingGate.KeyFirstCodex));
            Assert.True(OnboardingGate.Take(OnboardingGate.KeyFirstCodex));
        }

        [Fact]
        public void EmptyOrNullKey_NeverShown()
        {
            OnboardingGate.ResetForTests();
            Assert.False(OnboardingGate.ShouldShow(null));
            Assert.False(OnboardingGate.ShouldShow(""));
            Assert.False(OnboardingGate.Take(null));
            Assert.False(OnboardingGate.Take(""));
        }

        [Fact]
        public void MarkShown_RecordsKey()
        {
            OnboardingGate.ResetForTests();
            OnboardingGate.MarkShown("k");
            Assert.False(OnboardingGate.ShouldShow("k"));
            Assert.Contains("k", OnboardingGate.ShownSnapshot());
        }

        [Fact]
        public void ResetForTests_ClearsAll()
        {
            OnboardingGate.ResetForTests();
            OnboardingGate.Take(OnboardingGate.KeyFirstWorld);
            OnboardingGate.Take(OnboardingGate.KeyFirstCodex);
            OnboardingGate.ResetForTests();
            Assert.True(OnboardingGate.ShouldShow(OnboardingGate.KeyFirstWorld));
            Assert.Empty(OnboardingGate.ShownSnapshot());
        }
    }
}
#endif
