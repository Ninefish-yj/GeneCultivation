// ============================================================
// 战斗数值表（纯函数）
// 职责: 境界档位的特效/伤害/地形半径，以及基因属性换算常量
// 说明: 单位推挤与交手位移保留在 CombatBalance.cs
// ============================================================

using UnityEngine;

namespace Code.Combat
{
    public static partial class CombatBalance
    {
        public struct TierDef
        {
            public float FxScale;
            public float TerrainRadius;
            public float DamageRadius;
        }

        public static readonly TierDef[] Tiers = Build();

        private static TierDef[] Build()
        {
            var list = new TierDef[13];
            for (int i = 0; i < 13; i++)
            {
                int tier = i + 1;
                // v0.38.8：伤害/破坏半径不再是独立公式，而是从"演出实际画多大"反推
                float fx = VisualRadius(tier);
                list[i] = new TierDef
                {
                    FxScale = 0.85f + (tier - 1) * (0.50f / 12f),
                    DamageRadius = fx * 1.90f,   // 略大于视觉环（打到环外一点点，手感不空）
                    TerrainRadius = fx * 1.35f   // 破坏范围 = 视觉环，纹理遮罩再按 alpha 收缩
                };
            }
            return list;
        }

        /// <summary>
        /// v0.38.8: 一次施法的"视觉半径"（格）——与 FxComposition.Cast 的收束环终点一致：
        ///   s = 0.8 + tier * 0.06，环终点 = 1.2 * s
        /// 伤害/破坏都由它派生，避免"特效一小圈、判定半个屏幕"。
        /// </summary>
        public static float VisualRadius(int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            float s = 0.8f + t * 0.06f;
            return s * 1.2f;
        }

        /// <summary>v0.38.8: 冲击波（重击/受击）的视觉半径，用于大范围判定。</summary>
        public static float VisualRadiusHeavy(int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            float s = 0.55f + t * 0.05f;
            return s * 1.9f;
        }

        public static TierDef Of(int pTier)
        {
            return Tiers[Mathf.Clamp(pTier, 1, 13) - 1];
        }
    }

    /// <summary>
    /// v0.34.7：基因 base_stats 的换算系数（原先是散落在注册器里的魔数）。
    /// 语义：机制基因的 EffectValue 是"效果点"，这里定义 1 效果点折算成多少原版属性。
    /// </summary>
    public static class GeneStats
    {
        /// <summary>生命效果点 → 原版 health（血量基数大，1 点折算 10）</summary>
        public const float HealthPerPoint = 10f;
        /// <summary>减伤效果点 → 原版 armor（减伤不等价护甲，按半量折算）</summary>
        public const float ArmorPerReduction = 0.5f;
        /// <summary>吸血效果点 → 原版 lifesteal（1 点 = 1%，即 0.01）</summary>
        public const float LifestealPerPoint = 0.01f;
        /// <summary>本质基因：攻击向统一加成</summary>
        public const float EssenceDamage = 5f;
        /// <summary>本质基因：生存向统一加成</summary>
        public const float EssenceHealth = 50f;
        /// <summary>本质基因：速度向统一加成</summary>
        public const float EssenceSpeed = 3f;
        /// <summary>本质基因：防御向统一加成</summary>
        public const float EssenceArmor = 4f;
        /// <summary>本质基因：特殊向统一加成</summary>
        public const float EssenceIntelligence = 3f;
        /// <summary>特殊能力型机制基因的可见副属性（避免面板空白）</summary>
        public const float SpecialAbilityVisibleStat = 3f;
    }
}
