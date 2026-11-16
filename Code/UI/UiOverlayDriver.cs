// ============================================================
// v0.38.0: always-on UI overlay driver
//   The HUD (7-slot skill bar) and the skill library used to be
//   drawn from AbilityCodexPanel.OnGUI, which only runs while the
//   codex window is open - so the bar "existed but never showed".
//   This driver has its own OnGUI and is created once at mod load.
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
                // v0.40.x：主动技能按钮栏暂时禁用（用户反馈不需要了）
                // try { Code.Realm.ActiveSkills.ActiveSkillBarHud.OnGUI(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
        }
    }
}
