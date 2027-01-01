#if UNIT_TESTS
using System.IO;
using System.Runtime.CompilerServices;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    public class CombatBrainBoundsTests
    {
        // 纯逻辑工程不加载 Unity。原版 GetTile 在越界时返回 null，GetTileSimple 直接索引数组。
        private static string BrainSource([CallerFilePath] string source = null) =>
            File.ReadAllText(Path.Combine(Path.GetDirectoryName(source), "..", "..", "Code", "Combat", "AI", "CombatBrain.cs"));

        [Fact]
        public void CameraUsesCheckedMapLookupAndStanceFollowsEngagedTarget()
        {
            string source = BrainSource();
            Assert.DoesNotContain("GetTileSimple(", source);
            Assert.Contains("World.world.GetTile(Mathf.FloorToInt(position.x), Mathf.FloorToInt(position.y))", source);
            Assert.Contains("ActiveTileAt(cam.transform.position)", source);
            Assert.Contains("CombatTargeting.EngagementTarget(unit)", source);
            Assert.DoesNotContain("FindBestEnemy(", source);
        }

        [Fact]
        public void StanceUsesCheckedTargetAndNativePathfinding()
        {
            string source = StanceSource();
            Assert.Contains("GetTile(Mathf.FloorToInt(target.x), Mathf.FloorToInt(target.y))", source);
            Assert.Contains("self.goTo(tile)", source);
            Assert.DoesNotContain("GetTileSimple(", source);
            Assert.DoesNotContain(".Invoke(", source);
        }

        private static string StanceSource([CallerFilePath] string source = null) =>
            File.ReadAllText(Path.Combine(Path.GetDirectoryName(source), "..", "..", "Code", "Combat", "AI", "CombatStanceAI.cs"));

        [Fact]
        public void OffMapCameraOnlySkipsStanceSelection()
        {
            string source = BrainSource();
            Assert.Contains("if (centerTile == null) return;", source);
            Assert.Contains("TechniqueDomainCast.Tick(dt);", source);
            Assert.Contains("TechniqueCombatCast.Tick(dt);", source);
            Assert.Contains("CombatStanceAI.Prune();", source);
        }
    }
}
#endif
