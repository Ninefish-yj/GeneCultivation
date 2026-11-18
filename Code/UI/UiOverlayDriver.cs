// ============================================================
// Always-on UI overlay driver for the bound-codex HUD and details window.
// Created once at mod load so the HUD is not tied to another window's OnGUI.
// ============================================================
using UnityEngine;

namespace Code.UI
{
    public class UiOverlayDriver : MonoBehaviour
    {
        private void OnGUI()
        {
            // v0.47.0：常驻 HUD 的 IMGUI 成本归因（窗口全关时也一直在跑）
            long perfT0 = Code.Core.PerfMeter.Begin();
            try
            {
                try { SkillBarHud.OnGUI(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                try { SkillBarWindow.OnGUI(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                // v0.48.3：战斗伤害飘字（世界坐标 → 屏幕 IMGUI）
                try { Code.Combat.Fx.CombatDamageNumbers.OnGUI(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
        }
    }
}
