// ============================================================
// 战力计算核心（纯函数）
// 职责: 快照口径的开方压缩公式，不依赖 Actor / UI / 存档
// 说明: Actor 实例入口与 stats 读取保留在 CombatPowerCalculator.cs
// ============================================================

using System;
using UnityEngine;

namespace Code.Combat
{
    public static partial class CombatPowerCalculator
    {
        /// <summary>攻速上限语义：每秒攻击次数</summary>
        private const float ATTACK_SPEED = 10f;

        /// <summary>模拟战斗时长（秒）</summary>
        private const float BATTLE_TIME = 10f;

        /// <summary>总攻击次数 = 攻速 × 时长</summary>
        private const float TOTAL_ATTACKS = ATTACK_SPEED * BATTLE_TIME;

        /// <summary>开方压缩校准常数：普通人类战士 raw≈6.93e5 → √(raw/SCALE)≈100</summary>
        private const double SCALE = 70.0;

        /// <summary>
        /// 计算单位战力（stats 快照，供存档/无实例场景复用；不含 GE——快照无 GE 数据）。
        /// </summary>
        public static float CalculateFromSnapshot(float maxHealth, float damage, float attackSpeed, float armor, float healing)
        {
            return CalculateCore(maxHealth, damage, attackSpeed, armor, healing);
        }

        /// <summary>核心计算（纯函数，开方压缩防膨胀）</summary>
        private static float CalculateCore(float maxHealth, float damage, float attackSpeed, float armor, float healing)
        {
            if (maxHealth <= 0f || damage <= 0f) return 0f;

            // 攻速归一化：原版 attack_speed 为相对值（人类 60~70），/100 后乘 10 次/秒
            float speedNorm = Mathf.Clamp(attackSpeed / 100f, 0f, 1.5f);

            // 总输出 = 单次伤害 × 总攻击次数
            float output = damage * (speedNorm * TOTAL_ATTACKS);

            // 有效生命 = 生命 × 护甲乘区 + 回血 × 战斗时长
            float armorMul = 1f + Mathf.Max(0f, armor) / 100f;
            float ehp = maxHealth * armorMul + Mathf.Max(0f, healing) * BATTLE_TIME;

            double raw = (double)output * ehp;
            if (raw <= 0d) return 0f;
            return (float)Math.Sqrt(raw / SCALE);
        }
    }
}
