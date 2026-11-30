
using HarmonyLib;

namespace Code.Realm
{
    [HarmonyPatch(typeof(MapBox), "finishMakingWorld")]
    public static class PantheonInjectionPatch
    {
        private const int INJECT_COUNT = 2;

        [HarmonyPostfix]
        public static void Postfix()
        {
            try
            {
                if (World.world == null) return;
                int returned = TrueGodManager.ReturnGodToWorld(INJECT_COUNT);
                if (returned > 0)
                {
                    Code.Core.DSNotificationManager.NotifyInfo("神系回归：上代强者降临新世界（共" + returned + "位）");
                }
            }
            catch (System.Exception ex)
            {
                Code.Core.DSDebug.Warning("[GeneCultivation] 神系回归注入异常: " + ex.Message);
            }
        }
    }
}
