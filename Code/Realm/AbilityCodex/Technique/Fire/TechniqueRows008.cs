namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 余烬不熄（sprite_008）技巧行表：5 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows008
    {
        internal static readonly TechniqueRow[] All =
        {
            // 余烬折壳：濒死时一层灰壳折下替挡一击，壳面余烬明灭。
            new TechniqueRow(
                "tq_yujin", "余烬折壳", "Ember Shell",
                "濒死时一层灰壳折下替挡一击，壳面余烬明灭。",
                TechniqueId.Boon, "sprite_008", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFB05A,
                0.00f, 1.60f, 4.00f,
                "shield", 4.0f, 18.0f),

            // 埋灰：身上覆上一层灰，灰面下透出几点暗红，人影被灰吃掉一部分
            new TechniqueRow(
                "tq_maihui", "埋灰", "Buried Ash",
                "身上覆上一层灰，灰面下透出几点暗红，人影被灰吃掉一部分",
                TechniqueId.Boon, "sprite_008", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFB05A,
                0.60f, 6.00f, 2.50f,
                "dodge", 2.5f, 12.0f),

            // 拨灰：手往地上一划，灰被拨开，底下露出一道亮红，火顺着划痕窜起来
            new TechniqueRow(
                "tq_bohui", "拨灰", "Stir Ash",
                "手往地上一划，灰被拨开，底下露出一道亮红，火顺着划痕窜起来",
                TechniqueId.Melee, "sprite_008", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFFB05A,
                1.20f, 1.80f, 2.50f,
                "burning", 2.5f, 7.0f),

            // 拾烬：地上的灰烬被吸起来往上飘，落回身上时贴着皮变成一层暗红薄光
            new TechniqueRow(
                "tq_shijin", "拾烬", "Ember Pick",
                "地上的灰烬被吸起来往上飘，落回身上时贴着皮变成一层暗红薄光",
                TechniqueId.Boon, "sprite_008", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFB05A,
                0.60f, 6.00f, 4.00f,
                "shield", 4.0f, 12.0f),

            // 不熄：盘面灰冷，一簇一簇地熄下去又从灰里冒回来，看着像灭了，其实一直在烧。
            new TechniqueRow(
                "tq_buxi", "不熄", "Unending Ember",
                "盘面灰冷，一簇一簇地熄下去又从灰里冒回来，看着像灭了，其实一直在烧。",
                TechniqueId.Field, "sprite_008", 6, 6,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFFB05A,
                1.00f, 5.00f, 4.00f,
                "burning", 4.0f, 28.0f),


        };
    }
}
