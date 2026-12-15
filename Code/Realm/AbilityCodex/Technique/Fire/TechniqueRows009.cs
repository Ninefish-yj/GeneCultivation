namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 涅槃（sprite_009）技巧行表：4 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows009
    {
        internal static readonly TechniqueRow[] All =
        {
            // 涅槃归位：灰烬余烬向本体收拢重聚，火光自余烬回升，最后一圈火环沿地外溢反冲。
            new TechniqueRow(
                "tq_niepan", "涅槃归位", "Nirvana Rebirth",
                "灰烬余烬向本体收拢重聚，火光自余烬回升，最后一圈火环沿地外溢反冲。",
                TechniqueId.Boon, "sprite_009", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFD27A,
                1.00f, 5.00f, 1.20f,
                "burning", 2.0f, 30.0f),

            // 灰生：伤口边缘先焦结成痂，痂下透出橙光，慢慢长合
            new TechniqueRow(
                "tq_huisheng", "灰生", "Ashborn",
                "伤口边缘先焦结成痂，痂下透出橙光，慢慢长合",
                TechniqueId.Boon, "sprite_009", 3, 3,
                AbilityCostKind.Health, 0.05f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFD27A,
                0.90f, 6.00f, 1.00f,
                null, 0.0f, 18.0f),

            // 焚身：全身火一涨，皮肤被烧得发亮，动作明显变快，走过的地面留浅焦印
            new TechniqueRow(
                "tq_fenshen", "焚身", "Burn the Body",
                "全身火一涨，皮肤被烧得发亮，动作明显变快，走过的地面留浅焦印",
                TechniqueId.Boon, "sprite_009", 4, 4,
                AbilityCostKind.Health, 0.10f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFD27A,
                0.60f, 6.00f, 8.00f,
                "rage", 8.0f, 20.0f),

            // 归位：一圈金白的火从脚下摊开成盘，盘面亮而不烫，立于其中的人被一层薄壳护住。
            new TechniqueRow(
                "tq_guiwei", "归位", "Return to Place",
                "一圈金白的火从脚下摊开成盘，盘面亮而不烫，立于其中的人被一层薄壳护住。",
                TechniqueId.Field, "sprite_009", 6, 6,
                AbilityCostKind.Health, 0.15f,
                AbilityEffectKind.Heal, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFFD27A,
                0.90f, 4.40f, 3.00f,
                "shield", 3.0f, 36.0f),


        };
    }
}
