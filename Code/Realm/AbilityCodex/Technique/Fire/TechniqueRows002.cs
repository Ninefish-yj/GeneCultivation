namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 薪火（sprite_002）技巧行表：7 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows002
    {
        internal static readonly TechniqueRow[] All =
        {
            // 养火环：脚下一圈温养环火，每节拍向外舔一圈小火舌。
            new TechniqueRow(
                "tq_yanghuo", "养火环", "Kindling Ward",
                "脚下一圈温养环火，每节拍向外舔一圈小火舌。",
                TechniqueId.Field, "sprite_002", 1, 1,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF7A18,
                0.30f, 2.00f, 3.00f,
                "burning", 1.6f, 8.0f),

            // 添薪：手插进脚下火里一搅，火苗整簇抬高、烧得更旺，火星往上窜
            new TechniqueRow(
                "tq_tianxin", "添薪", "Stoke",
                "手插进脚下火里一搅，火苗整簇抬高、烧得更旺，火星往上窜",
                TechniqueId.Boon, "sprite_002", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFF7A18,
                0.60f, 6.00f, 12.00f,
                "rage", 12.0f, 14.0f),

            // 守薪：一圈余烬从脚边卷上身前，贴成一层薄亮的壳，壳面火星明灭
            new TechniqueRow(
                "tq_shouxin", "守薪", "Keep the Flame",
                "一圈余烬从脚边卷上身前，贴成一层薄亮的壳，壳面火星明灭",
                TechniqueId.Boon, "sprite_002", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFF7A18,
                0.80f, 6.00f, 6.00f,
                "shield", 6.0f, 16.0f),

            // 压薪：一掌按上去，掌下压出一圈白热，火被压进对方身体里，从缝里冒出来
            new TechniqueRow(
                "tq_yaxin", "压薪", "Pressed Fuel",
                "一掌按上去，掌下压出一圈白热，火被压进对方身体里，从缝里冒出来",
                TechniqueId.Melee, "sprite_002", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandEmber", "HandScorch", 0xFF7A18,
                1.60f, 1.40f, 3.00f,
                "burning", 3.0f, 8.0f),

            // 灼环：一圈火从脚下推出去，扫过之处同时被烧，推完就散。
            new TechniqueRow(
                "tq_zhuohuan", "灼环", "Scorch Ring",
                "一圈火从脚下推出去，扫过之处同时被烧，推完就散。",
                TechniqueId.Field, "sprite_002", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF7A18,
                0.90f, 1.90f, 6.00f,
                "burning", 3.0f, 10.0f),

            // 抽薪：对方身上的火被一条亮线抽走，顺线回到自己脚下，火苗在脚边重新立起来
            new TechniqueRow(
                "tq_chouxin", "抽薪", "Draw Fuel",
                "对方身上的火被一条亮线抽走，顺线回到自己脚下，火苗在脚边重新立起来",
                TechniqueId.Hex, "sprite_002", 4, 4,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandScorch", "HandRuneGlow", 0xFF7A18,
                0.80f, 1.60f, 4.00f,
                "weakened", 4.0f, 10.0f),

            // 续薪：脚下焦土盘铺开，盘面火苗一簇簇往上抬，外圈火被往里续，站在里面的火势越来
            new TechniqueRow(
                "tq_xuxin", "续薪", "Feed the Fire",
                "脚下焦土盘铺开，盘面火苗一簇簇往上抬，外圈火被往里续，站在里面的火势越来越旺。",
                TechniqueId.Field, "sprite_002", 6, 6,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF7A18,
                1.00f, 5.20f, 4.00f,
                "burning", 3.0f, 32.0f),


        };
    }
}
