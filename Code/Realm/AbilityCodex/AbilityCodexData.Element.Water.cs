namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        // 水之本源论篇章·水之九律（元素系第二支「水系」九律样板）。
        // 九律彼此并列、无先后高下：本源只把其中一条放到承用者身上，九条各自独立成条、互不进化（各为独立单条目链），
        // 不能从一条律进化成另一条律；条目自带品质皆为「九律」（封顶 10 阶），Tier 1~9 只是初始强度档位，不代表承用先后。
        // 与修行境界（1-13）是两条线，只决定显化方式。
        // 六阶以下无领域：本篇九条全部只落点/只凭条目自身显化，领域场由 AbilityDomainRegistry 统一补齐（dm_sprite_137..145）。
        // 自进化口径：每条超能皆可自身在品质封顶内原地逐阶 +1；同源组（water_spring 等）只是并列独立超能，不互为进化阶段。
        // 水系其余同源组与 1 条水主已按样板分批展开：水主（sprite_146）+ 泉脉组（sprite_147..152）见 .Water.Sample.cs，其余 120 条待逐组补齐。
        internal static readonly AbilityCodexEntry[] ElementWater =
        {
            new AbilityCodexEntry(
                "sprite_137", "引露", "Dew Touch", AbilitySeries.Element, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDew", "WaterRipple", 0x7FC8F2,
                0.85f, 2.0f, 2.5f,
                "slowness", 3.0f, false,
                "一指点下，凡含湿者皆应，命中处留下一道水痕；水痕未干时再点一次，上一次没化开的湿意会一并荡开。",
                "一指点出，凉意从接触处渗进去。",
                "无",
                "燥地、烈焰中、彻底干透的器物",
                "水痕标记由本条自身消费，不跨条目共享",
                "一滴初凝，未成流势；然涓滴所向，自有汇川之日。", "九律", "water_law_01"),

            new AbilityCodexEntry(
                "sprite_138", "汇流", "Gathering Flow", AbilitySeries.Element, 2,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "WaterStream", "WaterRipple", 0x5FB4E6,
                0.80f, 3.0f, 6.0f,
                "slowness", 4.0f, false,
                "无泉可引，便以自身为泉：在脚下铺出一片浅流，场内一切持续被浸，耗的是承用者自己的体温。",
                "人站在原地，水从他脚边漫出来。",
                "体温与行动力",
                "离场、高热、火场",
                "浅流定点，人走水不散",
                "以身为源，其流不长；然既开一渠，后可引江河。", "九律", "water_law_02"),

            new AbilityCodexEntry(
                "sprite_139", "渗蚀", "Seeping Corrosion", AbilitySeries.Element, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterCurrent", 0x4A96D2,
                1.00f, 4.2f, 3.5f,
                "weakened", 3.0f, false,
                "一波渗着寒意的水汽：推开人，也把人的力气一点点泡软；空气与器物里的干气被一次性吸尽。",
                "潮气过境，人退了，劲也散了。",
                "环境：空气、干土、器物",
                "密闭干燥处、被火烘透的地界",
                "被蚀流泡过的地方短时间内再难生热",
                "借湿成势，其形尚散；漫过之处，余寒久不散。", "九律", "water_law_03"),

            new AbilityCodexEntry(
                "sprite_140", "潜针", "Drowning Needle", AbilitySeries.Element, 4,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterNeedle", "WaterCurrent", 0x3375BF,
                1.60f, 1.6f, 1.5f,
                "slow", 2.0f, false,
                "水够密时，阻隔不算阻隔：一线极细水刃贯入，极短、极窄、极沉，护盾与甲片在贯入处一并被浸透。",
                "一线过去，挡的东西先软。",
                "血",
                "重甲、分散受击",
                "极窄命中，只穿一条线",
                "一线穿坚，其锋极窄；然滴水穿石，所争者不在宽。", "九律", "water_law_04"),

            new AbilityCodexEntry(
                "sprite_141", "漫潮", "Spreading Tide", AbilitySeries.Element, 5,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "WaterTide", "WaterRipple", 0x2C63A8,
                1.20f, 5.0f, 8.0f,
                "slowness", 5.0f, false,
                "一水既潮，四方皆潮：大范围浅潮随时间向外漫开，地面留下淤泥，一片地方很久踩不实。",
                "水不追人，水换地方漫。",
                "环境：一片地界的干实",
                "高燥坡地、烈日、无可漫之处",
                "干土不足时转向承用者寿数",
                "潮过留淤，其势已阔；然浸地太深，恐伤根本。", "九律", "water_law_05"),

            new AbilityCodexEntry(
                "sprite_142", "沉渊", "Abyssal Pressure", AbilitySeries.Element, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterRipple", 0x245596,
                1.00f, 2.0f, 10.0f,
                "shield", 10.0f, false,
                "最沉的水，压在活人身上：在体内聚成一渊，换来一段时间内每一次出手都带沉劲；按年扣，不按伤势扣。",
                "他肩头一沉，随后每一下都像压着万钧。",
                "寿命（按年计）",
                "燥热、断律、速杀",
                "水枯后进入涸期，涸期内不能再承用任何水律",
                "渊藏于身，其压自沉；能负此重者，方见深流。", "九律", "water_law_06"),

            new AbilityCodexEntry(
                "sprite_143", "倾天", "Skyfall Deluge", AbilitySeries.Element, 7,
                AbilityCostKind.Health, 0.12f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x1E4A88,
                1.90f, 6.5f, 3.0f,
                "slowness", 6.0f, false,
                "天亦可倾：自上而下的全域大潮栽落，落地即成泥沼，人被冲开也被浸住。",
                "天上倒下来的不是雨，是账单。",
                "血与环境同付",
                "地下、深层、隔绝天光处",
                "最容易枯律，索取量常超过承用者的账",
                "倾天而落，其威极盛；然其索太急，最易失律。", "九律", "water_law_07"),

            new AbilityCodexEntry(
                "sprite_144", "回澜", "Returning Wave", AbilitySeries.Element, 8,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterRipple", 0x3B7FC0,
                1.00f, 2.0f, 12.0f,
                "shield", 12.0f, false,
                "流尽之后仍有一脉不肯断绝：受致命一击时把这一击的大半卸进水里，再从退潮里收回一部分自己；每次回澜都会少掉一段关于自己的记忆。",
                "他被冲散了，但潮退后岸上还站着一个人。",
                "魂（每次回澜损耗一段记忆）",
                "连续致死、多段爆发、消耗战",
                "回澜只能一次，第二次就真的流尽了",
                "澜退人在，其命悬一线；此术不复再得，慎之。", "九律", "water_law_08"),

            new AbilityCodexEntry(
                "sprite_145", "归墟", "Return to the Deep", AbilitySeries.Element, 9,
                AbilityCostKind.Lifespan, 0.15f,
                AbilityEffectKind.Heal, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterTide", 0x8FD0F0,
                2.40f, 6.0f, 5.0f,
                "slowness", 8.0f, false,
                "水的尽头不是干涸，是回归：以寿数为引，全场同时沉没，承用者本人回到完整。",
                "他把剩下的年岁全沉了底，然后站了起来。",
                "寿数（按十年计）",
                "断律、寿数耗尽、连续施压",
                "不可连用，连用者本源不再承认其存在",
                "万流终归于墟；九律既满，其量已极，其渊始静。", "九律", "water_law_09"),
        };
    }
}