// ============================================================
// 常驻 UI 覆盖层驱动：目前只负责战斗伤害飘字。
// 在模组加载时创建一次，避免绑定到某个窗口的 OnGUI 生命周期。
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
                // v0.48.3：战斗伤害飘字（世界坐标 → 屏幕 IMGUI）
                try { Code.Combat.Fx.CombatDamageNumbers.OnGUI(); } catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
            }
            finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
        }
    }
}
