namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 12 批，19 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows031
    {
        internal static readonly TechniqueRow[] All =
        {
            // 身法技 · 水翼·翔空：水翼一展，承用者贴着湿气腾身滑出，半空中只留下两道渐渐散开的水线。
            new TechniqueRow(
                "tq_yi_xiangkong", "水翼·翔空", "Water Wing: Glide",
                "水翼一展，承用者贴着湿气腾身滑出，半空中只留下两道渐渐散开的水线。",
                TechniqueId.Mobility, "sprite_278", 7, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterMist", "WaterCurrent", 0x6FC4F0,
                1.8f, 3.0f, 1.8f,
                "dodge", 2.4f, 8.0f),

            // 特征技 · 水翼·落羽：水翼急扇，翼上水珠如羽般洒下，沾地成网，把落在网里的人一道道绊住。
            new TechniqueRow(
                "tq_yi_luoyu", "水翼·落羽", "Water Wing: Falling Feathers",
                "水翼急扇，翼上水珠如羽般洒下，沾地成网，把落在网里的人一道道绊住。",
                TechniqueId.Ranged, "sprite_278", 7, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterMist", "WaterCurrent", 0x59B6E8,
                2.3f, 3.4f, 2.4f,
                "ds_rooted", 2.6f, 10.0f),

            // 护体技 · 水翼·垂翼护：双翼合拢垂落，在身前披成一层水膜，来袭之力落在膜上只滑开一道水纹。
            new TechniqueRow(
                "tq_yi_chuyihu", "水翼·垂翼护", "Water Wing: Folded Guard",
                "双翼合拢垂落，在身前披成一层水膜，来袭之力落在膜上只滑开一道水纹。",
                TechniqueId.Boon, "sprite_278", 8, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterCurrent", 0x7FD0F5,
                2.0f, 2.8f, 3.2f,
                "shield", 3.0f, 12.0f),

            // 终结技 · 水翼·翼斩：双翼并作一刃自高处斜斩而落，水光一闪，落处地面裂开一道长沟，沟里蓄满寒水。
            new TechniqueRow(
                "tq_yi_yizhan", "水翼·翼斩", "Water Wing: Wing Cleave",
                "双翼并作一刃自高处斜斩而落，水光一闪，落处地面裂开一道长沟，沟里蓄满寒水。",
                TechniqueId.Melee, "sprite_278", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterMist", "WaterCurrent", 0x4FA8E0,
                2.6f, 4.0f, 2.6f,
                "weakened", 3.2f, 15.0f),

            // 普攻起手 · 水幕·垂帘：他袖口一抖，垂下一道水帘笔直压去，帘线过处湿气浸骨，人被压得半步难移。
            new TechniqueRow(
                "tq_mu_chuilian", "水幕·垂帘", "Water Curtain: Hanging Veil",
                "他袖口一抖，垂下一道水帘笔直压去，帘线过处湿气浸骨，人被压得半步难移。",
                TechniqueId.Ranged, "sprite_279", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterMist", "WaterTide", 0x7FD0F5,
                2.3f, 3.4f, 2.2f,
                "slowness", 2.4f, 5.0f),

            // 控制技 · 水幕·障目：水幕贴着目标罩下，贴身绕了一圈，人在幕里看不清脚下，走一步绊一步。
            new TechniqueRow(
                "tq_mu_zhangmu", "水幕·障目", "Water Curtain: Blinding Veil",
                "水幕贴着目标罩下，贴身绕了一圈，人在幕里看不清脚下，走一步绊一步。",
                TechniqueId.Hex, "sprite_279", 8, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterMist", "WaterTide", 0x7FD0F5,
                2.1f, 3.8f, 2.8f,
                "slowness", 2.8f, 10.0f),

            // 护体技 · 水幕·隔影：他在身前身后各垂一重水幕，身影在幕中时隐时现，来招落下时已偏了分寸。
            new TechniqueRow(
                "tq_mu_geying", "水幕·隔影", "Water Curtain: Shroud Screen",
                "他在身前身后各垂一重水幕，身影在幕中时隐时现，来招落下时已偏了分寸。",
                TechniqueId.Boon, "sprite_279", 8, 6,
                AbilityCostKind.BodyHeat, 0.07f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterTide", 0x8FD8F8,
                2.2f, 3.8f, 3.4f,
                "shield", 3.4f, 11.0f),

            // 变化技 · 水幕·叠帘：数重水幕次第垂落，层层相压，幕下之人衣服湿透贴在身上，手脚越来越沉。
            new TechniqueRow(
                "tq_mu_dielian", "水幕·叠帘", "Water Curtain: Layered Falls",
                "数重水幕次第垂落，层层相压，幕下之人衣服湿透贴在身上，手脚越来越沉。",
                TechniqueId.Hex, "sprite_279", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterTide", 0x6FC4F0,
                2.0f, 4.0f, 2.6f,
                "weakened", 2.6f, 9.0f),

            // 终结技 · 水幕·合幕：四面水幕齐齐向内合拢，把幕中之人裹在当中，水沿腿漫上，越收越紧，再动不得。
            new TechniqueRow(
                "tq_mu_hemu", "水幕·合幕", "Water Curtain: Close the Veil",
                "四面水幕齐齐向内合拢，把幕中之人裹在当中，水沿腿漫上，越收越紧，再动不得。",
                TechniqueId.Hex, "sprite_279", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "WaterMist", "WaterTide", 0x4FA8E0,
                2.75f, 4.6f, 3.4f,
                "ds_rooted", 3.0f, 16.0f),

            // 普攻起手 · 水牢·合围：浑水自四面向中合围，浪头相撞时溅起人高的水花，打在腿上便挪不开步。
            new TechniqueRow(
                "tq_lao_hewei", "水牢·合围", "Water Prison: Encircle",
                "浑水自四面向中合围，浪头相撞时溅起人高的水花，打在腿上便挪不开步。",
                TechniqueId.Melee, "sprite_280", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterTide", 0x3E7FC4,
                2.5f, 3.8f, 2.4f,
                "slowness", 2.8f, 6.0f),

            // 控制技 · 水牢·锁脉：水牢四壁向内一收，数道水线顺着经脉缠上，被锁的人周身一紧，动弹不得。
            new TechniqueRow(
                "tq_lao_suomai", "水牢·锁脉", "Water Prison: Seal the Meridian",
                "水牢四壁向内一收，数道水线顺着经脉缠上，被锁的人周身一紧，动弹不得。",
                TechniqueId.Hex, "sprite_280", 9, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterAbyss", "WaterTide", 0x3E7FC4,
                2.4f, 4.2f, 3.2f,
                "ds_rooted", 3.2f, 11.0f),

            // 特征技 · 水牢·夺水：牢壁微微一摄，把目标身边与体内之水硬抽出来，水线垂回牢中；人随水干，力气也跟着虚了。
            new TechniqueRow(
                "tq_lao_duoshui", "水牢·夺水", "Water Prison: Siphon",
                "牢壁微微一摄，把目标身边与体内之水硬抽出来，水线垂回牢中；人随水干，力气也跟着虚了。",
                TechniqueId.Ranged, "sprite_280", 9, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "WaterAbyss", "WaterTide", 0x3E7FC4,
                2.4f, 4.0f, 3.0f,
                "weakened", 3.2f, 12.0f),

            // 变化技 · 水牢·溺沉：牢中水位缓缓升高，漫过胸口，人在水里越沉越慢，每一次抬手都要多费一分气力。
            new TechniqueRow(
                "tq_lao_nichen", "水牢·溺沉", "Water Prison: Slow Submersion",
                "牢中水位缓缓升高，漫过胸口，人在水里越沉越慢，每一次抬手都要多费一分气力。",
                TechniqueId.Hex, "sprite_280", 10, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterTide", 0x2F6CB4,
                2.3f, 4.2f, 2.8f,
                "slowness", 2.8f, 10.0f),

            // 终结技 · 水牢·封渊：水牢骤然收紧，水压一并压低，牢中之人连同积水被硬生生冻在原地，再无声息。
            new TechniqueRow(
                "tq_lao_fengyuan", "水牢·封渊", "Water Prison: Abyss Seal",
                "水牢骤然收紧，水压一并压低，牢中之人连同积水被硬生生冻在原地，再无声息。",
                TechniqueId.Hex, "sprite_280", 11, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterTide", 0x1F4E92,
                2.85f, 4.8f, 3.8f,
                "frozen", 3.2f, 18.0f),

            // 普攻起手 · 万水听令·百川来朝：他抬手一招，四面八方水线应令而来，在身前汇成一股，笔直贯向目标。
            new TechniqueRow(
                "tq_ling_baichuan", "万水听令·百川来朝", "All Waters Obey: Hundred Rivers Pay Court",
                "他抬手一招，四面八方水线应令而来，在身前汇成一股，笔直贯向目标。",
                TechniqueId.Ranged, "sprite_281", 9, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterVoidsea", "WaterDeluge", 0xBFF4FF,
                2.6f, 4.2f, 2.6f,
                "slowness", 3.0f, 6.0f),

            // 特征技 · 万水听令·水军成阵：水头应令而起，一列列立成阵势，随他指处压去，水阵过处人立不稳、步步泥泞。
            new TechniqueRow(
                "tq_ling_shuijun", "万水听令·水军成阵", "All Waters Obey: Host of Waters",
                "水头应令而起，一列列立成阵势，随他指处压去，水阵过处人立不稳、步步泥泞。",
                TechniqueId.Summon, "sprite_281", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterVoidsea", "WaterDeluge", 0x9FE0FF,
                2.5f, 5.0f, 4.0f,
                "slowness", 3.2f, 16.0f),

            // 控制技 · 万水听令·万川回卷：万道水线落地卷回，围着目标层层盘定，把一片地都泡成泽国，踏入者寸步难移。
            new TechniqueRow(
                "tq_ling_wanchuan", "万水听令·万川回卷", "All Waters Obey: Waters Roll Back",
                "万道水线落地卷回，围着目标层层盘定，把一片地都泡成泽国，踏入者寸步难移。",
                TechniqueId.Hex, "sprite_281", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterDeluge", 0x7FD0F5,
                2.4f, 4.6f, 3.2f,
                "ds_rooted", 3.2f, 14.0f),

            // 护体技 · 万水听令·御水当身：应令而来的水在身周垂下，层层叠成水衣，来招未近身便先被水势卸去力道。
            new TechniqueRow(
                "tq_ling_yushui", "万水听令·御水当身", "All Waters Obey: Waters as Armor",
                "应令而来的水在身周垂下，层层叠成水衣，来招未近身便先被水势卸去力道。",
                TechniqueId.Boon, "sprite_281", 11, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterDeluge", 0xDFF8FF,
                2.2f, 3.4f, 3.6f,
                "shield", 3.6f, 12.0f),

            // 终结技 · 万水听令·汪洋落定：一声令下，万道水头齐齐落定，水浪接连成片漫过四野，落地即成汪洋，汪洋之中人人步履迟缓。
            new TechniqueRow(
                "tq_ling_wangyang", "万水听令·汪洋落定", "All Waters Obey: Ocean Settles",
                "一声令下，万道水头齐齐落定，水浪接连成片漫过四野，落地即成汪洋，汪洋之中人人步履迟缓。",
                TechniqueId.Summon, "sprite_281", 12, 6,
                AbilityCostKind.Soul, 0.12f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterVoidsea", "WaterDeluge", 0x8FD8F8,
                3.1f, 6.0f, 5.0f,
                "slowness", 4.0f, 20.0f),
        };
    }
}
