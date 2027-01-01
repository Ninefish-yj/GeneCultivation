using System;

namespace Code.Combat
{
    /// <summary>
    /// 伤害结算链纯函数（无 UnityEngine / Actor 依赖，可在无头单测里直接跑）。
    /// 结算顺序与 <see cref="AbilityStatusPatch.getHit"/> 前缀一致：格挡倍率 → 境界差缩放 → 受击反应倍率。
    /// 各函数只做「倍率合法性校验 + 乘算」，不读写单位状态；Actor 侧封装仍留在 AbilityStatusPatch。
    /// </summary>
    public static class DamageChain
    {
        // 原版船炮只有 0.5 的暴击加成，船体没有普通单位的基础暴击倍率。
        // AttackData 向零取整后会把整次炮击乘成 0。保留本次伤害掷值，不额外放大。
        public static float CannonCriticalMultiplier(string attack, float multiplier)
        {
            return attack == "boat_cannonball" && multiplier > 0f && multiplier < 1f ? 1f : multiplier;
        }

        /// <summary>
        /// 格挡倍率应用。非法倍率（NaN / Infinity / 负值 / 大于 1）视为不格挡，原值返回；
        /// 合法倍率乘进当前伤害（进整条乘算链，后续加算的虚武 / 副手伤害同样被压在格挡后）。
        /// </summary>
        public static float ApplyBlockMul(float pDamage, float pMul)
        {
            if (pDamage <= 0f) return pDamage;
            if (float.IsNaN(pMul) || float.IsInfinity(pMul)) return pDamage;
            if (pMul < 0f || pMul > 1f) return pDamage;
            return pDamage * pMul;
        }

        /// <summary>境界差缩放结果：<see cref="Damage"/> 为缩放后伤害；<see cref="PiercingDamageReduction"/> 为高境真伤标记（跳过原版护甲减免）。</summary>
        public sealed class RealmScale
        {
            public float Damage;
            public bool PiercingDamageReduction;
        }

        /// <summary>
        /// 境界差缩放（口径：双方都已飞升才生效；配置开关关闭时整段跳过）。
        /// diff = attackerTier - defenderTier：
        ///   diff &gt; 0：伤害 ×2^(diff/2)；attackerTier≥13 且 defenderTier≤12 再 ×5；并标记真伤（跳过原版护甲减免）。
        ///   diff &lt; 0：伤害 ×max(0.01, 1 − 0.2×(−diff))；defenderTier≥13 且 attackerTier≤12 再 ×0.05；再封顶 defenderMaxHp×0.005。
        ///   diff = 0：原样。
        /// </summary>
        public static RealmScale ApplyRealmSuppression(float pDamage, int pAttackerTier, int pDefenderTier,
            bool pBothAscended, float pDefenderMaxHp, bool pEnabled)
        {
            var result = new RealmScale { Damage = pDamage, PiercingDamageReduction = false };
            if (!pEnabled || !pBothAscended) return result;
            if (pDamage <= 0f) return result;

            int diff = pAttackerTier - pDefenderTier;
            if (diff == 0) return result;

            if (diff > 0)
            {
                result.Damage = pDamage * (float)Math.Pow(2.0, diff / 2.0);
                if (pAttackerTier >= 13 && pDefenderTier <= 12) result.Damage *= 5f;
                result.PiercingDamageReduction = true;
            }
            else
            {
                float factor = Math.Max(0.01f, 1f - 0.2f * (-diff));
                result.Damage = pDamage * factor;
                if (pDefenderTier >= 13 && pAttackerTier <= 12) result.Damage *= 0.05f;
                if (pDefenderMaxHp > 0f && result.Damage > pDefenderMaxHp * 0.005f)
                    result.Damage = pDefenderMaxHp * 0.005f;
            }
            return result;
        }

        /// <summary>
        /// 受击反应倍率应用。NaN / Infinity 忽略（原值返回）；合法倍率先钳到 [0,1] 再乘算。
        /// </summary>
        public static float ApplyStruckMul(float pDamage, float pStrkMul)
        {
            if (pDamage <= 0f) return pDamage;
            if (float.IsNaN(pStrkMul) || float.IsInfinity(pStrkMul)) return pDamage;
            if (pStrkMul < 0f) pStrkMul = 0f;
            else if (pStrkMul > 1f) pStrkMul = 1f;
            return pDamage * pStrkMul;
        }
    }
}
