
using System;
using HarmonyLib;

namespace Code.UI
{
    public static class UnitGeneTabPatches
    {
        private static int _lastRefreshFrame = -1;
        private static long _lastRefreshActorId;

        public static void OnEnable_Postfix(UnitWindow __instance)
        {
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] OnEnable触发";
            Code.Core.Safe.Run("UnitGeneTabPatches", () => { TryRefresh(__instance); });
        }

        public static void ShowInfo_Postfix(UnitWindow __instance)
        {
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] showInfo触发";
            Code.Core.Safe.Run("UnitGeneTabPatches", () => { TryRefresh(__instance); });
        }

        public static void ShowStatsRows_Postfix(UnitWindow __instance)
        {
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] showStatsRows触发";
            Code.Core.Safe.Run("UnitGeneTabPatches", () => { TryRefresh(__instance); });
        }

        public static void OnDisable_Postfix(UnitWindow __instance)
        {
            Code.Core.Safe.Run("UnitGeneTabPatches", () => { UnitGeneTab.ForceDefaultTab(__instance); });
            Code.Core.Safe.Run("UnitGeneTabPatches", () => { UnitGeneTabPanel.Hide(); });
            Code.Core.Safe.Run("UnitGeneTabPatches", () => { UnitOwnStatsRows.ClearOwnRows(); });
        }

        private static void TryRefresh(UnitWindow window)
        {
            try
            {
                Actor actor = UnitWindowIntegration.GetUnitActor(window);
                if (actor == null)
                {
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] TryRefresh actor=null";
                    return;
                }
                if (!actor.isAlive())
                {
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] TryRefresh 单位已死";
                    return;
                }

                int frame = UnityEngine.Time.frameCount;
                long id = 0L;
                Code.Core.Safe.Run("UnitGeneTabPatches", () => { id = actor.getID(); });
                if (frame == _lastRefreshFrame && id != 0L && id == _lastRefreshActorId)
                {
                    Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] TryRefresh 帧去重";
                    return;
                }
                _lastRefreshFrame = frame;
                _lastRefreshActorId = id;

                UnitGeneTab.Refresh(window);
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("UnitGeneTabPatches", ex); }
        }
    }
}
