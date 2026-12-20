using System;

namespace Code.Core
{
    /// <summary>
    /// 攻速数值的统一封装（P1-2 纯重构，不改变现有数值结果）。
    ///
    /// 反编译口径：`attack_speed` 是每秒攻击次数基数，值越大越快；
    /// `Actor.getAttackCooldown() = 1 / stats["attack_speed"]`，它不是“攻击间隔加法”。
    ///
    /// 当前落地口径（沿用既有行为，待实机验证后再决定是否切换原版 `multiplier_attack_speed` 通道）：
    ///   1. 阶位/觉醒/状态/共鸣特质的攻速加成仍走 `attack_speed` 基础加法位（见 TraitManager 注册的 BaseStats）；
    ///   2. 基因能量攻速加成 = GeneEnergyCalculator.GetAttackSpeedBonus(actor)；
    ///      面板/属性实际生效的百分比 = min(0.5, 加成 * 0.1)，属性写回 = min(40, 基础 * (1 + 百分比))；
    ///   3. 战力评分沿用“基础攻速 + 原始基因能量攻速加成”的线性入参，不走上面的百分比通道；
    ///   4. 上限 40 为历史值（原版 BaseStatsLibrary normalize 上限为 10），
    ///      是否对齐或改挂 `multiplier_attack_speed` 需要实机对照验证，禁止在无实测依据时反向改值。
    /// </summary>
    public static class AttackSpeedUtil
    {
        public const string STAT_KEY = "attack_speed";

        /// <summary>基因能量攻速加成写入属性时的历史上限（见类注释第 4 条）。</summary>
        public const float MAX_ATTACK_SPEED = 40f;

        /// <summary>基因能量攻速原始加成换算为百分比的系数。</summary>
        public const float GENE_PERCENT_SCALE = 0.1f;

        /// <summary>基因能量攻速百分比加成的封顶值（50%）。</summary>
        public const float MAX_GENE_PERCENT_BONUS = 0.5f;

        /// <summary>基因能量攻速加成 → 实际生效的百分比（已封顶 0.5）。</summary>
        public static float GetGenePercentBonus(float rawGeneBonus)
        {
            if (rawGeneBonus <= 0f) return 0f;
            float pct = rawGeneBonus * GENE_PERCENT_SCALE;
            return pct > MAX_GENE_PERCENT_BONUS ? MAX_GENE_PERCENT_BONUS : pct;
        }

        /// <summary>把基因能量攻速加成写回后的 attack_speed（与历史 Applier 公式逐项一致）。</summary>
        public static float ApplyGeneBonus(float baseAttackSpeed, float rawGeneBonus)
        {
            if (rawGeneBonus <= 0f) return baseAttackSpeed;
            float newAttackSpeed = baseAttackSpeed * (1f + GetGenePercentBonus(rawGeneBonus));
            if (newAttackSpeed > MAX_ATTACK_SPEED) newAttackSpeed = MAX_ATTACK_SPEED;
            return newAttackSpeed;
        }

        /// <summary>战力评分口径的攻速入参（基础加法位 + 原始基因能量攻速加成，保持不变）。</summary>
        public static float GetPowerRatingAttackSpeed(float baseAttackSpeed, float rawGeneBonus)
        {
            return baseAttackSpeed + rawGeneBonus;
        }
    }
}