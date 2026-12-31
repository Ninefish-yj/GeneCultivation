#if UNIT_TESTS
using System;
using System.IO;
using Code.Realm.AbilityCodex;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 施放准备钩子（OnPrepare）否决闸自检：
    ///   1. 纯判定 <see cref="AbilityPrepareGate"/>：异常 / false 返回值一律否决，true 放行；
    ///   2. 源码守卫：Cast 中 OnPrepare 异常走否决分支（上报异常、写 pReason、return false），
    ///      <c>AbilityCostEngine.Pay</c> 不在异常路径之后继续执行，不扣费、不进入释放 / 蓄力流程。
    /// 运行时依赖 Actor / UnityEngine，无法在纯逻辑集内直测 Cast 本体，按规则守口径。
    /// </summary>
    public class AbilityPrepareGateTests
    {
        // ---------------- 纯判定：钩子结果 → 放行 / 否决 ----------------

        [Fact]
        public void Exception_IsRejected_WithPrepareFailedReason()
        {
            AbilityPrepareGate.Verdict v = AbilityPrepareGate.Evaluate(false, new Exception("准备钩子炸了"));
            Assert.True(v.Reject);
            Assert.Equal(PrepareRejectReason.PrepareFailed, v.Reason);
        }

        [Fact]
        public void FalseResult_IsRejected_WithConditionsNotMetReason()
        {
            AbilityPrepareGate.Verdict v = AbilityPrepareGate.Evaluate(false, null);
            Assert.True(v.Reject);
            Assert.Equal(PrepareRejectReason.ConditionsNotMet, v.Reason);
        }

        [Fact]
        public void TrueResult_Continues_NoReason()
        {
            AbilityPrepareGate.Verdict v = AbilityPrepareGate.Evaluate(true, null);
            Assert.False(v.Reject);
            Assert.Null(v.Reason);
        }

        // ---------------- 源码守卫：Cast 异常路径不扣费 ----------------

        [Fact]
        public void Cast_OnPrepareException_RejectsBeforePay_NoResourceDeducted()
        {
            string body = CastBody();

            int prepareIdx = body.IndexOf("system.OnPrepare(ctx)");
            int payIdx = body.IndexOf("AbilityCostEngine.Pay(");
            Assert.True(prepareIdx > 0, "未找到 OnPrepare 调用");
            Assert.True(payIdx > prepareIdx, "Pay 必须位于 OnPrepare 判定之后（正常路径才扣费）");

            // 否决分支（OnPrepare 到 Pay 之间）：异常被捕获并上报、写入玩家可见失败原因、return false。
            string rejectSegment = body.Substring(prepareIdx, payIdx - prepareIdx);
            Assert.Contains("prepareError = ex;", rejectSegment);
            Assert.Contains("Code.Core.Safe.Report(\"AbilitySystem\", prepareError)", rejectSegment);
            Assert.Contains("pReason =", rejectSegment);
            Assert.Contains("return false;", rejectSegment);

            // 异常路径之后不再有第二个 Pay 调用：否决即不扣任何资源。
            int secondPay = rejectSegment.IndexOf("AbilityCostEngine.Pay(", 20);
            Assert.True(secondPay < 0, "否决分支内不得再调用 AbilityCostEngine.Pay");
        }

        // ---------------- 基础设施 ----------------

        private static string RepoRoot()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "GameResources")) && Directory.Exists(Path.Combine(dir, "Code"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            throw new DirectoryNotFoundException("找不到仓库根（GameResources / Code）");
        }

        private static string CastBody()
        {
            string src = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "Realm", "AbilityCodex", "Runtime", "AbilitySystemManager.cs"));
            int start = src.IndexOf("public static bool Cast(");
            Assert.True(start > 0, "未找到 AbilitySystemManager.Cast");
            int open = src.IndexOf('{', start);
            int depth = 0;
            for (int i = open; i < src.Length; i++)
            {
                if (src[i] == '{') depth++;
                else if (src[i] == '}')
                {
                    depth--;
                    if (depth == 0) return src.Substring(start, i - start + 1);
                }
            }
            throw new Exception("Cast 方法花括号未配对");
        }
    }
}
#endif
