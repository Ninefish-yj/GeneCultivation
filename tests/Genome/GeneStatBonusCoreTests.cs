#if UNIT_TESTS
using System.Collections.Generic;
using System.IO;
using System.Text;
using Code.Realm.Genome;
using Xunit;

namespace GeneCultivation.Tests.Genome
{
    /// <summary>
    /// 基因加成差量计算纯逻辑测试：新增 / 增加 / 下降回退 / 全卸载归零 / 换基因 /
    /// NaN 与负值清洗 / 上限夹取 / 重复 Apply 幂等。
    /// </summary>
    public class GeneStatBonusCoreTests
    {
        private static readonly Dictionary<string, float> Caps = new Dictionary<string, float>
        {
            { "damage", 150f },
            { "armor", 80f },
            { "health", 2000f },
            { "speed", 50f },
            { "intelligence", 60f },
        };

        private static Dictionary<string, float> D(params (string Key, float Value)[] pItems)
        {
            var map = new Dictionary<string, float>();
            foreach (var item in pItems) map[item.Key] = item.Value;
            return map;
        }

        [Fact]
        public void NewBonus_AddedPositive()
        {
            var deltas = GeneStatBonusCore.ComputeDeltas(D(("damage", 10f)), D(), Caps);
            Assert.Equal(1, deltas.Count);
            Assert.Equal(10f, deltas["damage"], 2);
        }

        [Fact]
        public void Increased_PositiveDelta()
        {
            var deltas = GeneStatBonusCore.ComputeDeltas(D(("damage", 15f)), D(("damage", 10f)), Caps);
            Assert.Equal(5f, deltas["damage"], 2);
        }

        [Fact]
        public void Decreased_NegativeDeltaRollsBack()
        {
            var deltas = GeneStatBonusCore.ComputeDeltas(D(("damage", 4f)), D(("damage", 10f)), Caps);
            Assert.Equal(-6f, deltas["damage"], 2);
        }

        [Fact]
        public void AllGenesUnmounted_AllAppliedRolledBack()
        {
            var deltas = GeneStatBonusCore.ComputeDeltas(D(), D(("damage", 10f), ("health", 100f)), Caps);
            Assert.Equal(-10f, deltas["damage"], 2);
            Assert.Equal(-100f, deltas["health"], 2);
        }

        [Fact]
        public void SwappedGene_OldStatRolledBack_NewStatAdded()
        {
            var deltas = GeneStatBonusCore.ComputeDeltas(D(("health", 100f)), D(("damage", 10f)), Caps);
            Assert.Equal(-10f, deltas["damage"], 2);
            Assert.Equal(100f, deltas["health"], 2);
        }

        [Fact]
        public void NaNAndNegativeValues_NormalizedToZero()
        {
            // 期望 NaN 按 0 处理：已落地 10 → 回退 10。
            var deltas = GeneStatBonusCore.ComputeDeltas(
                D(("damage", float.NaN)), D(("damage", 10f)), Caps);
            Assert.Equal(-10f, deltas["damage"], 2);

            // 已落地负值按 0 清洗：期望 20 → 按 +20 落地。
            deltas = GeneStatBonusCore.ComputeDeltas(
                D(("health", 20f)), D(("health", -5f)), Caps);
            Assert.Equal(20f, deltas["health"], 2);
        }

        [Fact]
        public void DesiredOverCap_ClampedBeforeDelta()
        {
            var deltas = GeneStatBonusCore.ComputeDeltas(
                D(("damage", 250f)), D(("damage", 0f)), Caps);
            Assert.Equal(150f, deltas["damage"], 2);
        }

        [Fact]
        public void Reapply_SameValues_NoDelta_Idempotent()
        {
            var applied = D(("damage", 10f), ("speed", 5f));
            var deltas = GeneStatBonusCore.ComputeDeltas(D(("damage", 10f), ("speed", 5f)), applied, Caps);
            Assert.Empty(deltas);
        }

        [Fact]
        public void MissingDesiredKey_IsTreatedAsZero_RolledBack()
        {
            var deltas = GeneStatBonusCore.ComputeDeltas(D(("damage", 5f)), D(("armor", 8f)), Caps);
            Assert.Equal(-8f, deltas["armor"], 2);
            Assert.Equal(5f, deltas["damage"], 2);
        }

        [Fact]
        public void Guard_ApplyAnnualRecomputesAndRollsBack()
        {
            string root = RepoRoot();
            string src = File.ReadAllText(
                Path.Combine(root, "Code", "Realm", "Genome", "GeneStatBonus.cs"), Encoding.UTF8);

            // 不得再因期望为空直接 return 而残留旧加成；差量必须走 Core 计算。
            Assert.DoesNotContain("desired.Count == 0", src);
            Assert.Contains("GeneStatBonusCore.ComputeDeltas", src);
            // Forget 回退时使用负增量。
            Assert.Contains("delta = -kv.Value", src);
        }

        private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string pSource = null)
        {
            if (!string.IsNullOrEmpty(pSource))
            {
                string fromSource = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(pSource) ?? "", "..", ".."));
                if (File.Exists(Path.Combine(fromSource, "ModClass.cs"))) return fromSource;
            }
            string dir = System.AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "Code")) && File.Exists(Path.Combine(dir, "ModClass.cs"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            throw new DirectoryNotFoundException("找不到仓库根（ModClass.cs）");
        }
    }
}
#endif
