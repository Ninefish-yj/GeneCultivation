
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
            try { TryRefresh(__instance); } catch { }
        }

        public static void ShowInfo_Postfix(UnitWindow __instance)
        {
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] showInfo触发";
            try { TryRefresh(__instance); } catch { }
        }

        public static void ShowStatsRows_Postfix(UnitWindow __instance)
        {
            Code.Realm.Genome.GenomeBridgeDiag.P3Diag = "[P3] showStatsRows触发";
            try { TryRefresh(__instance); } catch { }
        }

        public static void OnDisable_Postfix(UnitWindow __instance)
        {
            try { UnitGeneTab.ForceDefaultTab(__instance); } catch { }
            try { UnitGeneTabPanel.Hide(); } catch { }
            try { UnitOwnStatsRows.ClearOwnRows(); } catch { }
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
                try { id = actor.getID(); } catch { }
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
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] UnitGeneTabPatches 异常: " + ex.Message);
            }
        }
    }
}
