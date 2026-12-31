#if UNIT_TESTS
using System.IO;
using System.Reflection;
using Code.Combat;
using Code.Combat.Duel;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// 决斗结束还原计划单测：存活分支回血+复位+清目标；死亡分支复位+清目标+清残留控制状态，
    /// 且死亡分支恒不规划复活。另覆盖受控状态识别（复用 StatusControlRules）与 RestoreOne 源码守卫
    /// （不再 early-return 跳过死亡单位）。
    /// </summary>
    public class DuelRestorePlanTests
    {
        [Fact]
        public void AlivePlan_KeepsOriginalLogic_NoStatusClear_NoRevive()
        {
            var plan = DuelRestorePlan.For(true);
            Assert.True(plan.ClearAttackTarget);
            Assert.True(plan.HealToOriginal);
            Assert.True(plan.ResetPosition);
            Assert.False(plan.ClearResidualControlStatus);
            Assert.False(plan.Revive);
        }

        [Fact]
        public void DeadPlan_ResetsPositionAndClearsControl_DoesNotRevive()
        {
            var plan = DuelRestorePlan.For(false);
            Assert.True(plan.ClearAttackTarget);
            Assert.True(plan.ResetPosition);
            Assert.True(plan.ClearResidualControlStatus);
            Assert.False(plan.HealToOriginal);
            Assert.False(plan.Revive);
        }

        [Theory]
        [InlineData("ds_rooted", true)]
        [InlineData("ds_rooted_fire", true)]
        [InlineData("ds_rooted_water", true)]
        [InlineData("stunned", true)]
        [InlineData("STUNNED", true)]
        [InlineData("frozen", true)]
        [InlineData("burning", false)]
        [InlineData("poisoned", false)]
        [InlineData("rage", false)]
        [InlineData("shield", false)]
        [InlineData("dodge", false)]
        [InlineData("slow", false)]
        [InlineData("slowness", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void ControlStatus_RecognizedBySharedRules(string statusId, bool expected)
        {
            Assert.Equal(expected, StatusControlRules.IsControlStatus(statusId));
        }

        [Fact]
        public void RestoreOne_DoesNotEarlyReturnOnDeadActor()
        {
            string service = ReadServiceSource();
            int start = service.IndexOf("private static void RestoreOne(");
            Assert.True(start >= 0, "未找到 RestoreOne");
            int next = service.IndexOf("private static void ClearResidualControlStatus(", start);
            Assert.True(next > start, "未找到 ClearResidualControlStatus");
            string body = service.Substring(start, next - start);
            // 死亡单位不再被 !pActor.isAlive() 直接 return 跳过
            Assert.DoesNotContain("!pActor.isAlive()", body);
            // 还原动作由计划驱动，且死亡分支有残留控制状态清理入口
            Assert.Contains("DuelRestorePlan.For(", body);
            Assert.Contains("ClearResidualControlStatus", body);
        }

        private static string ReadServiceSource()
        {
            DirectoryInfo dir = new DirectoryInfo(Assembly.GetExecutingAssembly().Location);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "Code", "Combat", "Duel", "DuelArenaService.cs");
                if (File.Exists(candidate)) return File.ReadAllText(candidate, System.Text.Encoding.UTF8);
                dir = dir.Parent;
            }
            throw new FileNotFoundException("找不到 DuelArenaService.cs");
        }
    }
}
#endif
