#if UNIT_TESTS
using System;
using System.IO;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    /// <summary>
    /// 维度空间操作卡片反馈自检：
    ///   1. 纯判定 <see cref="DimensionRealmActionFeedback"/>：成功才 Pulse + 完成提示；拒绝两路都不做；
    ///   2. 源码守卫：点击回调里失败分支只弹失败提示，Pulse / 完成通知均挂在反馈决策上，不再无条件执行；
    ///   3. 四张卡（charge / upgrade / bonus / lifeform）一一接到 Manager 调用，CycleBaseBonus 返回 bool，成功/拒绝同样走反馈闸门。
    /// 窗口本体依赖 UnityEngine / 面板实例，无法在纯逻辑集内直测，按规则守口径。
    /// </summary>
    public class DimensionRealmActionFeedbackTests
    {
        // ---------------- 纯判定：操作结果 → 反馈决策 ----------------

        [Fact]
        public void Apply_Success_Pulses_AndNotifiesDone()
        {
            DimensionRealmActionFeedback f = DimensionRealmActionFeedback.Apply(true);
            Assert.True(f.Pulse);
            Assert.True(f.NotifyDone);
        }

        [Fact]
        public void Apply_Rejected_NoPulse_NoDoneNotify()
        {
            DimensionRealmActionFeedback f = DimensionRealmActionFeedback.Apply(false);
            Assert.False(f.Pulse);
            Assert.False(f.NotifyDone);
        }

        // ---------------- 源码守卫：失败路径不弹完成、不 Pulse ----------------

        [Fact]
        public void Click_Rejected_OnlyFailedNotify_PulseAndDoneAreGated()
        {
            string src = ReadActionsSource();

            int successIdx = src.IndexOf("bool success = c.Action != null && c.Action();");
            Assert.True(successIdx > 0, "未找到点击回调的 success 取值");
            int useIdx = src.IndexOf("Event.current.Use();", successIdx);
            Assert.True(useIdx > successIdx);
            string block = src.Substring(successIdx, useIdx - successIdx);

            // 失败提示：只在 !success 分支弹出。
            int failIdx = block.IndexOf("if (!success) Notify(UILocalization.Get(\"dim_window_action_failed\"));");
            Assert.True(failIdx >= 0, "失败分支缺少 dim_window_action_failed 通知");

            // Pulse / 完成通知都必须挂在反馈决策判定之后。
            int pulseGate = block.IndexOf("if (feedback.Pulse)");
            int pulseCall = block.IndexOf("Pulse(c.Key);");
            int doneGate = block.IndexOf("if (feedback.NotifyDone)");
            int doneCall = block.IndexOf("Notify(UILocalization.Get(\"dim_window_action_done\")");
            Assert.True(pulseGate > failIdx && pulseCall > pulseGate, "Pulse 必须由 feedback.Pulse 闸门控制");
            Assert.True(doneGate > pulseGate && doneCall > doneGate, "完成通知必须由 feedback.NotifyDone 闸门控制");

            // 全块内 Pulse 与完成通知各只出现一次，不存在未闸门的无条件调用。
            Assert.Equal(1, CountOccurrences(block, "Pulse(c.Key);"));
            Assert.Equal(1, CountOccurrences(block, "dim_window_action_done"));
            // 旧的无条件 clicks[] 命名已移除。
            Assert.DoesNotContain("clicks[", src);
        }

        [Fact]
        public void Action_Cards_Map_Base_Four_And_World_Entry_Promotion_To_ManagerCalls()
        {
            string src = ReadActionsSource();

            Assert.Contains("DimensionRealmManager.ChargeSpace(space.OwnerId)", src);
            Assert.Contains("DimensionRealmManager.UpgradeSpace(space.OwnerId)", src);
            Assert.Contains("DimensionRealmManager.CreateLifeform(space.OwnerId)", src);
            // CycleBaseBonus 返回 bool：空间不存在/写入失败时返回 false，由反馈闸门决定是否完成。
            Assert.Contains("DimensionRealmManager.CycleBaseBonus(space.OwnerId)", src);

            // 基础四张卡、进入独立世界和主动晋升。返回操作在独立世界的常驻按钮中。
            Assert.Equal(1, CountOccurrences(src, "DimensionRealmManager.ChargeSpace("));
            Assert.Equal(1, CountOccurrences(src, "DimensionRealmManager.UpgradeSpace("));
            Assert.Equal(1, CountOccurrences(src, "DimensionRealmManager.CycleBaseBonus("));
            Assert.Equal(1, CountOccurrences(src, "DimensionRealmManager.CreateLifeform("));
            Assert.Contains("DimensionRealmManager.EnterSpace(space.OwnerId, targetId)", src);
            Assert.DoesNotContain("DimensionRealmManager.ExitSpace(targetId)", src);
            Assert.Contains("!DimensionRealmManager.IsTravelPending", src);
            Assert.Contains("DimensionRealmManager.PreparePromotion(space.OwnerId)", src);
            Assert.Contains("DimensionRealmManager.PerformPromotionRitual(space.OwnerId)", src);
            Assert.Contains("dim_window_enter_space", src);
            Assert.Contains("dim_window_promotion_prepare", src);
        }

        [Fact]
        public void Visit_Always_Offers_A_Return_Without_Requiring_A_Selected_Or_Living_Actor()
        {
            string dir = Path.Combine(RepoRoot(), "Code", "UI");
            string panel = File.ReadAllText(Path.Combine(dir, "AbilityCodexPanel.Frame.cs"));
            string window = File.ReadAllText(Path.Combine(dir, "DimensionRealmWindow.cs"));
            string travel = File.ReadAllText(Path.Combine(dir, "DimensionRealmWindow.Travel.cs"));
            Assert.Contains("DimensionRealmWindow.DrawTravelHud()", panel);
            Assert.Contains("DrawVisitPanel()", window);
            Assert.Contains("DimensionRealmManager.ReturnToMainWorld()", travel);
            Assert.Contains("dim_window_exit_space", travel);
            Assert.DoesNotContain("GetSelectedActor", travel);
            Assert.DoesNotContain("isAlive()", travel);
            Assert.DoesNotContain("GetOwnerActor", travel);
            Assert.DoesNotContain("EnterSpace(", travel);
        }

        [Fact]
        public void Map_Uses_Only_Local_World_Coordinates()
        {
            string map = File.ReadAllText(Path.Combine(RepoRoot(), "Code", "UI", "DimensionRealmWindow.RegionMap.cs"));
            Assert.Contains("region.Width, region.Height", map);
            Assert.Contains("region.GateX, region.GateY", map);
            Assert.Contains("region.AnchorX, region.AnchorY", map);
            Assert.Contains("DimensionRealmManager.Traveler", map);
            Assert.DoesNotContain("MapBox.", map);
            Assert.DoesNotContain("GetMainWorldRegion(", map);
            Assert.DoesNotContain("GetDwellers(", map);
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

        private static string ReadActionsSource()
        {
            return File.ReadAllText(Path.Combine(RepoRoot(), "Code", "UI", "DimensionRealmWindow.Panels.Actions.cs"));
        }

        private static int CountOccurrences(string pText, string pToken)
        {
            int count = 0, idx = 0;
            while ((idx = pText.IndexOf(pToken, idx)) >= 0)
            {
                count++;
                idx += pToken.Length;
            }
            return count;
        }
    }
}
#endif
