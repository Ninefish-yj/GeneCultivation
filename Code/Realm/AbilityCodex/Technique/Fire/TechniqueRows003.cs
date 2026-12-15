namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 焚风（sprite_003）技巧行表：8 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows003
    {
        internal static readonly TechniqueRow[] All =
        {
            // 焚风卷：一道灼风卷过，目标被推后，周身火风撕扯。
            new TechniqueRow(
                "tq_fenfeng", "焚风卷", "Blazing Gust",
                "一道灼风卷过，目标被推后，周身火风撕扯。",
                TechniqueId.Ranged, "sprite_003", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "AtomBeam", 0xFF5E1A,
                0.45f, 1.80f, 0.60f,
                "weakened", 2.5f, 6.0f),

            // 焚风刃：压缩的一道热风刃离手，落点目标气息一滞、动作发沉。
            new TechniqueRow(
                "tq_fengren", "焚风刃", "Gust Lash",
                "压缩的一道热风刃离手，落点目标气息一滞、动作发沉。",
                TechniqueId.Ranged, "sprite_003", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF5E1A,
                0.25f, 1.20f, 0.50f,
                "weakened", 2.5f, 5.0f),

            // 风引：一道极细的风线拉直穿过去，被穿过的东西表面瞬间干裂起皮
            new TechniqueRow(
                "tq_fengyin", "风引", "Winddraw",
                "一道极细的风线拉直穿过去，被穿过的东西表面瞬间干裂起皮",
                TechniqueId.Ranged, "sprite_003", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF5E1A,
                0.70f, 1.20f, 2.00f,
                "slowness", 2.0f, 6.0f),

            // 风口：落点空气被压出一个旋，尘土与烬屑绕圈打转，风丝贴地横向抽
            new TechniqueRow(
                "tq_fengkou", "风口", "Gale Gate",
                "落点空气被压出一个旋，尘土与烬屑绕圈打转，风丝贴地横向抽",
                TechniqueId.Field, "sprite_003", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF5E1A,
                0.70f, 3.20f, 3.00f,
                "slowness", 3.0f, 10.0f),

            // 灰步：被焚风抽干的那一片空气还在，借它一步跨开，落脚处留灰。
            new TechniqueRow(
                "tq_huibu", "灰步", "Ash Step",
                "被焚风抽干的那一片空气还在，借它一步跨开，落脚处留灰。",
                TechniqueId.Mobility, "sprite_003", 4, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandAsh", "HandEmber", 0xFF5E1A,
                0.60f, 1.80f, 0.40f,
                "weakened", 2.0f, 6.0f),

            // 风裂：一道细风刃贴地抽过，目标身上甲片被抽出一道白痕，边缘翻起碎屑
            new TechniqueRow(
                "tq_fenglie", "风裂", "Windrend",
                "一道细风刃贴地抽过，目标身上甲片被抽出一道白痕，边缘翻起碎屑",
                TechniqueId.Hex, "sprite_003", 4, 4,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandScorch", "HandRuneGlow", 0xFF5E1A,
                0.70f, 1.80f, 4.00f,
                "weakened", 4.0f, 12.0f),

            // 逆风：身后地面被风压出一道弧痕，人顺着风滑开半步，原地留一圈扬尘
            new TechniqueRow(
                "tq_nifeng", "逆风", "Upwind",
                "身后地面被风压出一道弧痕，人顺着风滑开半步，原地留一圈扬尘",
                TechniqueId.Mobility, "sprite_003", 4, 4,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandAsh", "HandEmber", 0xFF5E1A,
                0.60f, 1.60f, 2.00f,
                "dodge", 2.0f, 12.0f),

            // 焦风：一片地皮被抽干压实，火贴地矮伏全被吹向一侧，尘与烬屑横着抽走，进去的人脚
            new TechniqueRow(
                "tq_jiaofeng", "焦风", "Searing Wind",
                "一片地皮被抽干压实，火贴地矮伏全被吹向一侧，尘与烬屑横着抽走，进去的人脚下发涩。",
                TechniqueId.Field, "sprite_003", 6, 6,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF5E1A,
                1.00f, 5.60f, 3.50f,
                "slowness", 3.0f, 30.0f),


        };
    }
}
