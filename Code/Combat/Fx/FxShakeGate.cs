// ============================================================
// 文件: FxShakeGate.cs
// 职责: 相机震屏统一入口（v0.59.27）。
// 说明: 本模组所有相机震动都经此门面请求，由配置 EnableScreenShake 总闸拦截；
//       关闭时不调用 World.world.startShake。只控相机震屏，不影响单位/建筑自身受击抖动。
// 签名: MapBox.startShake(pDuration, pInterval, pIntensity, pShakeX, pShakeY)（反编译 MapBox.cs:1596，public）。
// ============================================================

namespace Code.Combat.Fx
{
    internal static class FxShakeGate
    {
        /// <summary>总闸是否开启（供不走 World.startShake 的自研震屏组件在调用点判断）。</summary>
        internal static bool Enabled => Code.Core.GeneCultivationConfig.EnableScreenShake;

        /// <summary>
        /// 请求一次相机震屏。开关关闭、世界未就绪或调用异常时静默跳过。
        /// </summary>
        /// <param name="duration">震动时长（秒）</param>
        /// <param name="interval">震动间隔（秒，原版默认 0.01）</param>
        /// <param name="intensity">震动强度</param>
        /// <param name="shakeX">是否横向震动（默认否）</param>
        /// <param name="shakeY">是否纵向震动（默认是）</param>
        internal static void Request(float duration, float interval, float intensity,
            bool shakeX = false, bool shakeY = true)
        {
            try
            {
                if (!Enabled) return;
                if (World.world == null) return;
                World.world.startShake(duration, interval, intensity, shakeX, shakeY);
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[CombatFx] 相机震屏: " + e.Message);
            }
        }
    }
}
