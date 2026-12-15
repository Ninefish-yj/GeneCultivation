namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 心火（sprite_006）技巧行表：6 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows006
    {
        internal static readonly TechniqueRow[] All =
        {
            // 心火燃血：胸口一颗光核随心跳搏动，燃血提气。
            new TechniqueRow(
                "tq_xinhuo", "心火燃血", "Heartfire",
                "胸口一颗光核随心跳搏动，燃血提气。",
                TechniqueId.Boon, "sprite_006", 1, 1,
                AbilityCostKind.Health, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFF2E2E,
                0.00f, 1.40f, 2.50f,
                "rage", 10.0f, 10.0f),

            // 心焰：拳面掠过处空气烧出一小段白痕，痕迹自己往回卷一下才散
            new TechniqueRow(
                "tq_xinyan", "心焰", "Heart Flame",
                "拳面掠过处空气烧出一小段白痕，痕迹自己往回卷一下才散",
                TechniqueId.Melee, "sprite_006", 2, 2,
                AbilityCostKind.Health, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFF2E2E,
                1.30f, 1.50f, 2.50f,
                "burning", 2.5f, 5.0f),

            // 血沸：体表血光一涨，皮肤下红脉短暂透出，热气把衣角掀起来
            new TechniqueRow(
                "tq_xuefei", "血沸", "Blood Boil",
                "体表血光一涨，皮肤下红脉短暂透出，热气把衣角掀起来",
                TechniqueId.Boon, "sprite_006", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFF2E2E,
                0.60f, 6.00f, 8.00f,
                "rage", 8.0f, 12.0f),

            // 平心：胸中红光沉下去，绕身的热雾向内收成一条紧亮的光边，然后熄灭
            new TechniqueRow(
                "tq_pingxin", "平心", "Still Mind",
                "胸中红光沉下去，绕身的热雾向内收成一条紧亮的光边，然后熄灭",
                TechniqueId.Boon, "sprite_006", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Utility, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFF2E2E,
                0.00f, 6.00f, 0.80f,
                null, 0.0f, 15.0f),

            // 焚念：目标胸口的影子像被点着，动作一僵，身上的火反而更旺
            new TechniqueRow(
                "tq_fennian", "焚念", "Burn the Thought",
                "目标胸口的影子像被点着，动作一僵，身上的火反而更旺",
                TechniqueId.Hex, "sprite_006", 4, 4,
                AbilityCostKind.Health, 0.05f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandScorch", "HandRuneGlow", 0xFF2E2E,
                0.90f, 1.80f, 4.00f,
                "weakened", 4.0f, 14.0f),

            // 心炉：深红的火收在盘心，一胀一缩像在跳，火簇都往中间聚，中间那团最亮，边上只剩
            new TechniqueRow(
                "tq_xinlu", "心炉", "Heart Furnace",
                "深红的火收在盘心，一胀一缩像在跳，火簇都往中间聚，中间那团最亮，边上只剩零星。",
                TechniqueId.Field, "sprite_006", 6, 6,
                AbilityCostKind.Health, 0.12f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF2E2E,
                1.00f, 4.60f, 4.00f,
                "burning", 3.5f, 30.0f),


        };
    }
}
