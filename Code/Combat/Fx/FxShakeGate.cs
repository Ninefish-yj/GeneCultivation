
namespace Code.Combat.Fx
{
    internal static class FxShakeGate
    {
        internal static bool Enabled => Code.Core.GeneCultivationConfig.EnableScreenShake;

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
