// ============================================================
// 文件: AbilityCostEngine.cs
// 职责: 代价守恒——释放图鉴超能时，按条目定义真实扣除生命/体温/感官/环境等。
// 说明: 代价不是文案，必须落到角色状态或血量上。
// ============================================================

using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    public static class AbilityCostEngine
    {
        public static void Pay(Actor pSelf, AbilityCodexEntry pEntry)
        {
            if (pSelf == null || pEntry == null) return;
            if (pEntry.CostKind == AbilityCostKind.None || pEntry.CostValue <= 0f) return;
            try
            {
                switch (pEntry.CostKind)
                {
                    case AbilityCostKind.Health:
                    case AbilityCostKind.Blood:
                    case AbilityCostKind.Soul:
                        LoseHealth(pSelf, pEntry.CostValue);
                        break;
                    case AbilityCostKind.BodyHeat:
                        Slow(pSelf, 1.5f + pEntry.CostValue * 8f);
                        break;
                    case AbilityCostKind.Sense:
                        Stun(pSelf, 0.25f + pEntry.CostValue * 3f);
                        break;
                    case AbilityCostKind.Memory:
                    case AbilityCostKind.Emotion:
                    case AbilityCostKind.Sanity:
                    case AbilityCostKind.Freedom:
                    case AbilityCostKind.Identity:
                        Stun(pSelf, 0.35f + pEntry.CostValue * 3f);
                        break;
                    case AbilityCostKind.Lifespan:
                    case AbilityCostKind.Time:
                        LoseHealth(pSelf, pEntry.CostValue * 0.35f);
                        Slow(pSelf, 2f + pEntry.CostValue * 6f);
                        break;
                    case AbilityCostKind.Environment:
                        Slow(pSelf, 1.2f + pEntry.CostValue * 4f);
                        break;
                    case AbilityCostKind.Fate:
                        Slow(pSelf, 1.5f + pEntry.CostValue * 5f);
                        break;
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[AbilityCost] " + e.Message);
            }

            // v0.59.38 代价账本：即时代价落地后，把这笔账记进《万物有价》三类账户；
            // 欠账跨档触发反噬（血肉/心灵/感官，见 AbilityCostLedger）。
            try { AbilityCostLedger.Charge(pSelf, pEntry); }
            catch (System.Exception e) { DSDebug.Verbose("[AbilityCost] ledger " + e.Message); }
        }

        /// <summary>按最大生命比例扣血（供代价账本的档3致命回索复用）。</summary>
        internal static void LoseHealth(Actor pSelf, float pRatio)
        {
            if (float.IsNaN(pRatio) || float.IsInfinity(pRatio)) return;
            var data = ActorDataAccessor.GetData(pSelf);
            if (data == null) return;
            int maxHp = Mathf.Max(1, (int)pSelf.getMaxHealth());
            int loss = Mathf.Clamp(Mathf.RoundToInt(maxHp * pRatio), 1, Mathf.Max(1, data.health - 1));
            // 走原版 setHealth：统一做 0~最大生命收敛，并触发原生生命变更路径。
            pSelf.setHealth(Mathf.Max(1, data.health - loss));
        }

        private static void Slow(Actor pSelf, float pDuration)
        {
            try { DSStatusManager.SafeAddStatusEffect(pSelf, "slowness", Mathf.Clamp(pDuration, 0.4f, 6f)); }
            catch (System.Exception e) { DSDebug.Verbose("[AbilityCost] slow " + e.Message); }
        }

        private static void Stun(Actor pSelf, float pDuration)
        {
            try { DSStatusManager.SafeAddStatusEffect(pSelf, "stunned", Mathf.Clamp(pDuration, 0.2f, 3f)); }
            catch (System.Exception e) { DSDebug.Verbose("[AbilityCost] stun " + e.Message); }
        }
    }
}
