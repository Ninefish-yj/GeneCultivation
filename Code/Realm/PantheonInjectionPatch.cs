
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
                    Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Tr("神系回归：上代强者降临新世界（共" + returned + "位）", "Pantheon return: ancient champions descended into the new world (" + returned + ")"));
                }
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("PantheonInjectionPat", ex); }
        }
    }
}
