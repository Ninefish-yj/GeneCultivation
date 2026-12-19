namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        // 火本源论篇章·火之九律（一阶一律，构成一条完整承用链）。
        // 阶是"本源承认的深浅"，与修行境界（1-13）是两条线，只决定显化方式。
        // 六阶以下无领域：本篇九条全部只落点，不含场域展开判定。
        internal static readonly AbilityCodexEntry[] Element =
        {
            new AbilityCodexEntry(
                "sprite_001", "引火", "Ember Touch", AbilitySeries.Element, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFF6A2B,
                0.85f, 2.0f, 2.5f,
                "burning", 3.0f, false,
                "一指点下，凡可燃者皆被认下，命中处留下余温；余温未散时再点一次，上一次没烧完的部分会直接爆开。",
                "一指点出，火从接触处开始算账。",
                "无",
                "湿冷、无燃料处、水中",
                "余温标记由本条自身消费，不跨条目共享",
                "微光一点，落在掌心；然星火既起，燎原之势未可量也。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_002", "薪火", "Self Kindling", AbilitySeries.Element, 2,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandEmber", "HandEmbersFloat", 0xFF8C42,
                0.80f, 3.0f, 6.0f,
                "burning", 4.0f, false,
                "没有柴，就把自己当柴：在脚下铺出一片火场，场内一切持续受灼，烧的是承用者自己的体温。",
                "人站在原地，火从他脚下长出来。",
                "体温与行动力",
                "离场、雨中、水域",
                "火场定点，人走火不灭",
                "燃己为薪，火不久留；然灰烬深处，自有可续之脉。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_003", "焚风", "Burning Wind", AbilitySeries.Element, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandScorch", "HandAsh", 0xFF5E1A,
                1.00f, 4.2f, 3.5f,
                "burning", 3.0f, false,
                "一波推动的灼热气浪：推开人，也带走人的力气；空气与可燃物被一次性抽干。",
                "热浪过境，人退了，劲也没了。",
                "环境：空气、水汽、可燃物",
                "密闭无风处、被火焚过的地界",
                "被焚风吹过的地方短时间内再难点燃",
                "借风而行，一吹即散；其势虽广，其根未深。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_004", "熔骨", "Melt Bone", AbilitySeries.Element, 4,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF3D00,
                1.60f, 1.6f, 1.5f,
                "burning", 2.0f, false,
                "热足够时，阻隔不算阻隔：一线贯入，极短、极窄、极高热，护盾与防具在贯入处一并失效。",
                "一线过去，挡的东西先化。",
                "血",
                "重甲抗热、分散受击",
                "极窄命中，只穿一条线",
                "一线之锐，可破坚壁；惜锋窄而直，难成浩荡之局。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_005", "燎原", "Prairie Fire", AbilitySeries.Element, 5,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandEmbersFloat", 0xFF7A18,
                1.20f, 5.0f, 8.0f,
                "burning", 5.0f, false,
                "一处起火，处处可起火：大范围火场随时间向外索取，地面留下焦土，一片地方几年长不出东西。",
                "火不追人，火换地方。",
                "环境：一片地界的生机",
                "开阔水泽、暴雨、无可燃地界",
                "可燃物不足时转向承用者寿数",
                "一点引千顷，火势自成；然焚地伤本，登顶之路须臾而险。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_006", "心火", "Heart Flame", AbilitySeries.Element, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xFF2E2E,
                1.00f, 2.0f, 10.0f,
                "rage", 10.0f, false,
                "最耐烧的燃料是活人的心：内燃自身，换来一段时间内每一次出手都带火；按年扣，不按伤势扣。",
                "他胸口亮了一下，随后每一下都带火。",
                "寿命（按年计）",
                "冷期、断律期、速杀",
                "熄灭后进入冷期，冷期内不能再承用任何火律",
                "以心为炉，久烧不熄；其火在内，不在于外之大小。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_007", "焚天", "Sky Burn", AbilitySeries.Element, 7,
                AbilityCostKind.Health, 0.12f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandScorch", 0xFF9500,
                1.90f, 6.5f, 3.0f,
                "burning", 6.0f, false,
                "天亦可燃：自上而下的全域灼落，落地即成焦土，人被推开也被点燃。",
                "天上落下来的不是火，是账单。",
                "血与环境同付",
                "地下、深层、隔绝天光处",
                "最容易失律，索取量常超过承用者的账",
                "垂天而落，气象已极；然极易失律，非能自守者莫登。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_008", "余烬不熄", "Undying Ember", AbilitySeries.Element, 8,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandEmbersFloat", "HandEmber", 0xFFB05A,
                1.00f, 2.0f, 12.0f,
                "shield", 12.0f, false,
                "烧尽之后仍有一部分不肯结束：受致命一击时把这一击的大半折成灰，再从灰里收回一部分自己；每次折灰都会少掉一段关于自己的记忆。",
                "他被烧穿了，但灰里还站着一个人。",
                "魂（每次折灰损耗一段记忆）",
                "连续致死、多段爆发、消耗战",
                "折灰只能一次，第二次就真的烧完了",
                "灰中尚存一念，死而复起；此火不争焰，只争不绝。", null, "fire_nine_laws"),

            new AbilityCodexEntry(
                "sprite_009", "涅槃", "Nirvana", AbilitySeries.Element, 9,
                AbilityCostKind.Lifespan, 0.15f,
                AbilityEffectKind.Heal, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFFD27A,
                2.40f, 6.0f, 5.0f,
                "burning", 8.0f, false,
                "火的尽头不是熄灭，是重来：以寿数为薪，全场同时被灼，承用者本人回到完整。",
                "他把剩下的年岁全点了，然后站了起来。",
                "寿数（按十年计）",
                "断律、寿数耗尽、连续施压",
                "不可连用，连用者本源不再承认其存在",
                "火之尽头非灭，乃重来；九律圆成，其潜已尽，其光始明。", null, "fire_nine_laws"),

            // ---- 火系第二传承链·灯芯（fire_lampwick）：低上限短链，链顶 Tier2 → 整链潜力 E 级，与九律 SSS 形成对照 ----
            new AbilityCodexEntry(
                "sprite_010", "灯芯", "Lamp Wick", AbilitySeries.Element, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xFFC24A,
                0.55f, 1.2f, 6.0f,
                "shield", 3.0f, false,
                "把体温拢成一豆灯火：火不向外舔舐，只贴着掌心与器物慢慢烧，替承用者挡下一点寒意与湿气。",
                "他摊开手，掌心多了一粒不晃的灯。",
                "体温（按小时计）",
                "熄灯的风、彻底的无光处",
                "灯芯只照方寸，不照远",
                "芯小而焰稳，守一隅足矣；欲照千里，则非其器。",
                null, "fire_lampwick"),

            new AbilityCodexEntry(
                "sprite_011", "长明", "Everlasting Glow", AbilitySeries.Element, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Field,
                "HandEmbersFloat", "HandRuneGlow", 0xFFD98A,
                0.70f, 2.0f, 10.0f,
                "shield", 10.0f, false,
                "一处灯芯燃稳之后，可引燃油器与墙角，撑成一小片不灭的暖光；光里人不易倒，光只在一室之内。",
                "屋子亮了一整夜，风从窗缝进来也没把它吹灭。",
                "环境：灯油、木料与一处遮风地",
                "暴雨、开阔荒原、无物可燃处",
                "光域固定，离室即散；止于此室，再不外扩",
                "此火不争炽烈，只争久长；器成则止，然一室之内，风雨不侵。",
                null, "fire_lampwick"),
        };
    }
}
