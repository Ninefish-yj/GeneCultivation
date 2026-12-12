using System;
using Code.Core;
using Code.Combat.Fx;
using HarmonyLib;

namespace Code.Combat.Fx
{
    /// <summary>
    /// 把平A接触演出挂到原版攻击动作上。只做视觉，不改伤害与命中判定。
    /// 与副手钩子分开成两类，避免两套逻辑互相牵连。
    /// </summary>
    [HarmonyPatch(typeof(CombatActionLibrary), "attackMeleeAction")]
    public static class StrikeSparkMeleeHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            try { StrikeSpark.OnAttack(pData); }
            catch (Exception ex) { DSDebug.Verbose("[StrikeSpark] melee: " + ex.Message); }
        }
    }

    [HarmonyPatch(typeof(CombatActionLibrary), "attackRangeAction")]
    public static class StrikeSparkRangeHook
    {
        [HarmonyPostfix]
        public static void Postfix(AttackData pData)
        {
            try { StrikeSpark.OnAttack(pData); }
            catch (Exception ex) { DSDebug.Verbose("[StrikeSpark] range: " + ex.Message); }
        }
    }
}
