
using System;
using HarmonyLib;
using Code.Core;

namespace Code.Combat
{
    [HarmonyPatch(typeof(CombatActionLibrary), "attackRangeAction")]
    public static class OffhandRangeFireHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            TryFireOffhandFrom(pData);
        }

        private static void TryFireOffhandFrom(AttackData pData)
        {
            try
            {
                Actor attacker = Code.Data.SimObjectAccess.GetActor(pData.initiator);
                if (attacker == null || !attacker.isAlive()) return;
                if (pData.target == null) return;
                OffhandWeaponSystem.TryFireOffhand(attacker, pData.target);
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[GeneCultivation] 副手远程开火异常: " + ex.Message);
            }
        }
    }

    [HarmonyPatch(typeof(CombatActionLibrary), "attackMeleeAction")]
    public static class OffhandMeleeFireHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            try
            {
                Actor attacker = Code.Data.SimObjectAccess.GetActor(pData.initiator);
                if (attacker == null || !attacker.isAlive()) return;
                if (pData.target == null) return;
                OffhandWeaponSystem.TryFireOffhand(attacker, pData.target);
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[GeneCultivation] 副手近战开火异常: " + ex.Message);
            }
        }
    }
}
