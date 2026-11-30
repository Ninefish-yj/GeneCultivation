
using System;
using Code;
using Code.UI;
using Code.Core;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;
using HarmonyLib;
using Code.Dimension;
using Code.Sect;
using Code.Combat.Fx;

namespace Code.Core
{

    public class CultivationStats
    {
        public int TotalCultivators;
        public int MortalRealm;
        public int CultivatorRealm;
        public int SanctuaryCount;
        public int Demigod;
        public int TrueGod;
        public float TotalTurbulence;
        public float AverageTurbulence;
    }

    [HarmonyPatch(typeof(Actor), "updateAge")]
    public static class ActorUpdateAgePatch
    {
        private static int _patchCallCount = 0;
        private static int _patchExceptionCount = 0;
        static void Postfix(object __instance)
        {
            try
            {
                PerfMeter.Count(PerfMeter.Section.AgeHook);
                _patchCallCount++;
                if (_patchCallCount <= 10)
                {
                    DSDebug.Verbose($"[GeneCultivation] updateAge Patch触发 #{_patchCallCount}");
                }

                Actor actor = __instance as Actor;
                if (actor != null)
                {
                    AnnualTickManager.QueueAgeTick(actor);
                }
            }
            catch (System.Exception e)
            {
                if (_patchExceptionCount < 20)
                {
                    _patchExceptionCount++;
                DSDebug.Warning("[GeneCultivation] updateAge Patch异常: " + e.Message);
                }
            }
        }
    }
}
