using System.Reflection;
using HarmonyLib;
using Code.Data;
using Code.Realm;

namespace Code.Combat
{
    /// <summary>
    /// 纪元主宰加成结算入口。
    /// 原版属性表没有护甲（防御）倍率通道，防御 +20% 在受击入口按特质/状态判定，
    /// 承伤 ×(1 - 0.20)；攻击 +20%、速度 +10% 走特质原生倍率通道
    /// （multiplier_damage / multiplier_speed，见 TraitManager 注册分支）。
    /// </summary>
    [HarmonyPatch]
    public static class EraDominatorCombatPatch
    {
        public static bool Prepare()
        {
            return ResolveGetHit7() != null || ResolveGetHit5() != null;
        }

        public static MethodBase TargetMethod()
        {
            return ResolveGetHit7() ?? ResolveGetHit5();
        }

        private static MethodBase ResolveGetHit7()
        {
            return AccessTools.Method(typeof(Actor), nameof(Actor.getHit), new[]
            {
                typeof(float), typeof(bool), typeof(AttackType), typeof(BaseSimObject),
                typeof(bool), typeof(bool), typeof(bool)
            });
        }

        private static MethodBase ResolveGetHit5()
        {
            return AccessTools.Method(typeof(Actor), nameof(Actor.getHit), new[]
            {
                typeof(float), typeof(bool), typeof(AttackType), typeof(BaseSimObject), typeof(bool)
            });
        }

        [HarmonyPrefix]
        [HarmonyPriority(Priority.Normal)]
        public static void Prefix(Actor __instance, ref float pDamage, BaseSimObject pAttacker)
        {
            try
            {
                if (pDamage <= 0f || float.IsNaN(pDamage) || float.IsInfinity(pDamage)) return;
                if (__instance != null && RealmJudge.IsDominator(__instance))
                {
                    pDamage *= EraDominatorCore.DamageTakenMultiplier;
                }
            }
            catch (System.Exception dsEx)
            { Code.Core.Safe.Report("EraDominatorCombatPatch", dsEx); }
        }
    }
}
