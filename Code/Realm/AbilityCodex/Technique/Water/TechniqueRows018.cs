namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 九律（sprite_137~145）技巧行表：55 条（8/7/8/6/6/6/5/5/4，对齐火系九律同款密度，按境界分层、每律横跨 3 种以上 TechniqueId）。
    /// 纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json 的 water_laws。
    /// 注意：每条水系超能额外挂 1 条合成领域 dm_sprite_137..145（不进本名册），故单律最多 8 条（8+1=9 格上栏上限）。
    /// </summary>
    internal static class TechniqueRows018
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 引露（Dew Touch · sprite_137）====================
        // [既有] tq_yinlu
            new TechniqueRow(
                "tq_yinlu", "点露", "Dew Point",
                "指端凝出一滴凉露，脱手成细针射向目标，落点溅开一圈浅水痕，沾上的人脚步发沉。",
                TechniqueId.Ranged, "sprite_137", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterNeedle", "WaterRipple", 0x7FC8F2,
                1.00f, 1.20f, 1.00f,
                "slowness", 2.5f, 4.0f),
            // 凝露：湿气在指掌凝成一层薄水，贴身按出。（Condense Dew）— 近身起手
            new TechniqueRow(
                "tq_ninglu", "凝露", "Condense Dew",
                "掌心一阖，空气里的湿气在指节上凝成一层薄水，贴身按下去像一枚湿冷的掌印，被按中的人动作发滞。",
                TechniqueId.Melee, "sprite_137", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterDew", "WaterRipple", 0x7FC8F2,
                0.95f, 1.50f, 0.60f,
                "slowness", 2.0f, 3.0f),
            // 坠雨：水珠在半空散开，坠落到落点。（Falling Drop）— 远程落点
            new TechniqueRow(
                "tq_zhuiyu", "坠雨", "Falling Drop",
                "指尖一松，一小团水在半空散成几滴坠下，落在人头肩处炸开，淋湿的地方拖得人脚步发沉。",
                TechniqueId.Ranged, "sprite_137", 2, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDew", "WaterRipple", 0x7FC8F2,
                1.00f, 1.80f, 1.00f,
                "slowness", 2.5f, 4.0f),
            // 露隐：水雾贴着脚边散开，身形借雾挪位。（Dew Veil）— 借雾位移
            new TechniqueRow(
                "tq_luyin", "露隐", "Dew Veil",
                "脚下湿痕一散，身形借着一层浮起的水雾挪开半步，等对方看清时，人已站在雾外。",
                TechniqueId.Mobility, "sprite_137", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterMist", "WaterDew", 0x7FC8F2,
                0.85f, 1.40f, 1.60f,
                "dodge", 3.0f, 7.0f),
            // 含露：露水在体表结成一层薄膜。（Dew Sheath）— 自我护体
            new TechniqueRow(
                "tq_hanlu", "含露", "Dew Sheath",
                "周身浮起一层含露的薄膜，湿意贴着皮肉不散，替人挡下接下来的一阵冲击。",
                TechniqueId.Boon, "sprite_137", 3, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDew", "WaterRipple", 0x7FC8F2,
                0.90f, 1.20f, 6.00f,
                "shield", 6.0f, 10.0f),
            // 寒珠：寒珠粘附目标，湿冷渗入。（Chill Bead）— 湿冷标记
            new TechniqueRow(
                "tq_hanzhu", "寒珠", "Chill Bead",
                "一颗凝着寒意的小水珠附在目标身上不走，湿冷顺着衣缝往里钻，被附中的人手脚发慢。",
                TechniqueId.Hex, "sprite_137", 3, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDew", "WaterCurrent", 0x7FC8F2,
                0.90f, 1.40f, 3.00f,
                "slow", 3.0f, 7.0f),
            // 连珠：数颗水珠排成一线接连打出。（Bead Volley）— 连珠弹射
            new TechniqueRow(
                "tq_lianzhu", "连珠", "Bead Volley",
                "指端连弹，几颗水珠排成一线接连打出，前一颗溅开的水痕还未落，后一颗已跟着到了。",
                TechniqueId.Ranged, "sprite_137", 4, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterDew", "WaterNeedle", 0x7FC8F2,
                1.05f, 2.00f, 1.20f,
                "slowness", 2.5f, 6.0f),
            // 漫露：露水从地面渗出，铺成一片湿地。（Dew Bloom）— 低阶湿地
            new TechniqueRow(
                "tq_manlu", "漫露", "Dew Bloom",
                "一片露水从地面渗出来，湿气贴着地皮向外漫，走进这片湿地的人越走越沉。",
                TechniqueId.Hex, "sprite_137", 4, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "WaterDew", "WaterMist", 0x7FC8F2,
                0.85f, 2.00f, 4.00f,
                "slowness", 3.0f, 9.0f),
            // ==================== 汇流（Gathering Flow · sprite_138）====================
        // [既有] tq_huiliu
            new TechniqueRow(
                "tq_huiliu", "聚流", "Gathering Stream",
                "脚下浅流先自一点汇成细渠，再顺着地皮铺开成一片，浸在流里的人被凉意拖住，行动渐缓。",
                TechniqueId.Field, "sprite_138", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterStream", "WaterRipple", 0x5FB4E6,
                0.80f, 2.60f, 5.00f,
                "slowness", 4.0f, 8.0f),
            // 汇渠：细流汇成一渠，顺指直冲。（Gather Channel）— 汇流点射
            new TechniqueRow(
                "tq_huiqu", "汇渠", "Gather Channel",
                "几缕细流从四方汇成一道窄渠，顺着指尖所指直直冲去，撞上处水花四溅。",
                TechniqueId.Ranged, "sprite_138", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterCurrent", 0x5FB4E6,
                0.95f, 1.60f, 1.00f,
                "slow", 2.0f, 4.0f),
            // 引渠：一道水路缠上目标脚踝，拖慢脚步。（Draw the Channel）— 水路缠足
            new TechniqueRow(
                "tq_yinqu", "引渠", "Draw the Channel",
                "指处一带的地气被引成一道水路，水线缠上目标脚踝，走得越急，被拖得越沉。",
                TechniqueId.Hex, "sprite_138", 3, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterStream", "WaterRipple", 0x5FB4E6,
                0.85f, 2.00f, 4.00f,
                "slow", 3.0f, 8.0f),
            // 泉涌：脚下涌起泉眼，水柱翻着白沫外冒。（Spring Surge）— 泉眼留场
            new TechniqueRow(
                "tq_quanchong", "泉涌", "Spring Surge",
                "脚下忽然涌起泉眼，水柱翻着白沫往外冒，站在泉水里的人被泡得双脚发软。",
                TechniqueId.Field, "sprite_138", 3, 3,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "WaterStream", "WaterTide", 0x5FB4E6,
                0.90f, 2.60f, 4.00f,
                "slowness", 3.0f, 10.0f),
            // 水袖：薄水甩成长袖横抽。（Water Sleeve）— 近身横扫
            new TechniqueRow(
                "tq_shuixi", "水袖", "Water Sleeve",
                "手臂一甩，一道水袖般的薄水横抽过去，水线贴着脸侧抽过，留下一道凉透的水痕。",
                TechniqueId.Melee, "sprite_138", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterStream", "WaterCurrent", 0x5FB4E6,
                1.00f, 1.60f, 0.70f,
                "slow", 2.5f, 4.0f),
            // 澄溪：澄澈溪流绕身而过，洗去浊气。（Clear Brook）— 自愈澄心
            new TechniqueRow(
                "tq_chengxi", "澄溪", "Clear Brook",
                "一圈澄澈的溪流绕身而过，把身上的浊气与伤口一同带走，人清醒了不少。",
                TechniqueId.Boon, "sprite_138", 5, 3,
                AbilityCostKind.Lifespan, 0.02f,
                AbilityEffectKind.Heal, AbilityFxPattern.Burst,
                "WaterStream", "WaterRipple", 0x5FB4E6,
                0.90f, 1.80f, 2.00f,
                null, 0.0f, 14.0f),
            // 坠流：顺着一股坠流落向别处。（Plunging Stream）— 顺流位移
            new TechniqueRow(
                "tq_zhuiliu", "坠流", "Plunging Stream",
                "一条水流自高处坠下，人顺着水势一齐落向别处，落地时水已先一步铺开。",
                TechniqueId.Mobility, "sprite_138", 5, 4,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterTide", 0x5FB4E6,
                0.85f, 1.80f, 1.40f,
                "dodge", 2.5f, 8.0f),
            // ==================== 渗蚀（Seeping Corrosion · sprite_139）====================
        // [既有] tq_shenshi
            new TechniqueRow(
                "tq_shenshi", "蚀流", "Corrosive Seep",
                "一缕寒意水汽贴着地波推散，泡到的人皮肉发软，力气被潮气一点点浸松。",
                TechniqueId.Hex, "sprite_139", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterCurrent", 0x4A96D2,
                0.70f, 2.40f, 3.50f,
                "weakened", 3.0f, 6.0f),
            // 沾蚀：酸意湿雾黏上目标，浸软皮肉。（Lingering Damp）— 酸雾点射
            new TechniqueRow(
                "tq_zhanshi", "沾蚀", "Lingering Damp",
                "一小团带酸意的湿雾黏在目标身上散不掉，沾到的皮肉像被水泡久了，又软又胀。",
                TechniqueId.Ranged, "sprite_139", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterMist", "WaterCurrent", 0x4A96D2,
                0.90f, 1.60f, 1.00f,
                "weakened", 2.5f, 5.0f),
            // 浸蚀：湿气贴地浸开，泡软其中的人。（Soaking Rot）— 湿地留场
            new TechniqueRow(
                "tq_jinshi", "浸蚀", "Soaking Rot",
                "一片湿气贴着地面浸开，站进去的人像泡在温水里，皮肉发软，力气一点点被浸出去。",
                TechniqueId.Field, "sprite_139", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "WaterMist", "WaterRipple", 0x4A96D2,
                0.80f, 2.40f, 4.00f,
                "weakened", 3.0f, 9.0f),
            // 蚀软：湿意顺筋络渗入，力气涣散。（Softening Touch）— 近身软化
            new TechniqueRow(
                "tq_shiruan", "蚀软", "Softening Touch",
                "一指点在对方肩臂上，指尖的湿意顺着筋络渗进去，被点处的力气一下就散了。",
                TechniqueId.Melee, "sprite_139", 4, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Slash,
                "WaterMist", "WaterCurrent", 0x4A96D2,
                0.95f, 1.40f, 0.80f,
                "weakened", 3.5f, 5.0f),
            // 附蚀：蚀雾附背不散，湿冷渗骨。（Clinging Corrosion）— 附身蚀痕
            new TechniqueRow(
                "tq_fushi", "附蚀", "Clinging Corrosion",
                "一团蚀雾牢牢附在目标背心不散，湿冷沿着脊背往下渗，动作一日比一日迟。",
                TechniqueId.Hex, "sprite_139", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterMist", "WaterStream", 0x4A96D2,
                0.90f, 2.00f, 4.50f,
                "weakened", 4.0f, 9.0f),
            // 渗漉：湿线渗过缝隙，直贯目标。（Seep Through）— 穿隙细束
            new TechniqueRow(
                "tq_shenlu", "渗漉", "Seep Through",
                "一道极细的湿线像水渗过砂石那样穿过缝隙，落到目标身上只留下一小片很快晕开的暗痕。",
                TechniqueId.Ranged, "sprite_139", 6, 4,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterMist", "WaterNeedle", 0x4A96D2,
                1.05f, 1.80f, 1.20f,
                "slow", 2.5f, 6.0f),
            // 蚀骨：蚀雾分缕连锁缠上多个目标。（Marrow Seep）— 连锁蚀雾
            new TechniqueRow(
                "tq_shigu", "蚀骨", "Marrow Seep",
                "蚀雾分成数缕，依次缠上近处的目标，湿气一层层往里渗，被缠上的人骨骼发酸。",
                TechniqueId.Hex, "sprite_139", 6, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "WaterMist", "WaterCurrent", 0x4A96D2,
                0.95f, 2.20f, 3.50f,
                "weakened", 3.0f, 10.0f),
            // 破口：从蚀雾豁口抽身。（Seep Breach）— 借蚀雾脱身
            new TechniqueRow(
                "tq_pokou", "破口", "Seep Breach",
                "脚下湿痕一滑，人从蚀雾的豁口钻了出去，身后那片湿地还留在原地慢慢扩大。",
                TechniqueId.Mobility, "sprite_139", 7, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterMist", "WaterRipple", 0x4A96D2,
                0.85f, 1.60f, 1.20f,
                "dodge", 2.0f, 8.0f),
            // ==================== 潜针（Drowning Needle · sprite_140）====================
        // [既有] tq_qianzhen
            new TechniqueRow(
                "tq_qianzhen", "潜针", "Drowning Needle",
                "一线极细的水刃贴着水面潜射贯入，窄而沉，穿过后留下一道未干的水线，被穿中的人动作迟滞。",
                TechniqueId.Ranged, "sprite_140", 4, 4,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterNeedle", "WaterCurrent", 0x3375BF,
                1.30f, 1.40f, 0.80f,
                "slow", 2.0f, 5.0f),
            // 水针：水针细如牛毛，弹向目标。（Water Needle）— 细针点射
            new TechniqueRow(
                "tq_shuizhen", "水针", "Water Needle",
                "指尖一捻，凝出一枚细如牛毛的水针弹出，命中处只留下一个几乎看不见的小湿点。",
                TechniqueId.Ranged, "sprite_140", 4, 4,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterNeedle", "WaterDew", 0x3375BF,
                0.95f, 1.40f, 0.80f,
                "slow", 2.0f, 4.0f),
            // 贴针：贴近甲缝送入水针。（Close Needle）— 贴身刺针
            new TechniqueRow(
                "tq_tiezhen", "贴针", "Close Needle",
                "侧身贴近，把一枚水针从对方甲缝里送入，抽手时带出一缕凉气，被打中的人手臂一僵。",
                TechniqueId.Melee, "sprite_140", 5, 4,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterNeedle", "WaterCurrent", 0x3375BF,
                1.00f, 1.40f, 0.60f,
                "slow", 2.5f, 4.0f),
            // 穿线：水针不断线，一线穿中数人。（Threading Line）— 一线串联
            new TechniqueRow(
                "tq_chuanzhen", "穿线", "Threading Line",
                "水针离手后不断线，一线穿中数人，像一枚长针把沿途的身影串在同一根水线上。",
                TechniqueId.Ranged, "sprite_140", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterNeedle", "WaterCurrent", 0x3375BF,
                1.05f, 2.00f, 1.00f,
                "slow", 3.0f, 7.0f),
            // 泥影：沉入水底泥影，滑向另一侧。（Silt Shade）— 沉影位移
            new TechniqueRow(
                "tq_niying", "泥影", "Silt Shade",
                "脚下水色一浑，整个人像沉进了水底的泥沙里，借着一道暗色水影滑到另一侧。",
                TechniqueId.Mobility, "sprite_140", 6, 5,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterNeedle", 0x3375BF,
                0.85f, 1.40f, 1.20f,
                "dodge", 2.5f, 7.0f),
            // 潜刺：水底伏针刺出，缠住目标脚步。（Diving Stab）— 水底伏针
            new TechniqueRow(
                "tq_qianci", "潜刺", "Diving Stab",
                "一枚水针沉在脚下的暗水里，趁目标踏过时自下而上刺出，湿冷从脚心一直窜到膝盖。",
                TechniqueId.Hex, "sprite_140", 7, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterNeedle", 0x3375BF,
                0.95f, 1.80f, 3.00f,
                "slow", 4.0f, 9.0f),
            // ==================== 漫潮（Spreading Tide · sprite_141）====================
        // [既有] tq_manchao
            new TechniqueRow(
                "tq_manchao", "漫潮", "Spreading Tide",
                "潮水一波跟着一波向外漫开，水线层层叠过地皮，漫到的人被浅水裹住，脚步拖不动。",
                TechniqueId.Hex, "sprite_141", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterTide", "WaterRipple", 0x2C63A8,
                0.90f, 3.60f, 4.50f,
                "slowness", 4.0f, 9.0f),
            // 潮起：地面渗水，水线层层上垫。（Rising Tide）— 潮水留场
            new TechniqueRow(
                "tq_chaoqi", "潮起", "Rising Tide",
                "地面先渗出薄薄一层水，随后水线一层层往上垫，站在里面的人像踩在退不掉的浅滩上。",
                TechniqueId.Field, "sprite_141", 5, 5,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "WaterTide", "WaterRipple", 0x2C63A8,
                0.85f, 2.80f, 4.00f,
                "slowness", 3.0f, 10.0f),
            // 涌浪：浪头贴地前推，拍中目标。（Surging Wave）— 涌浪推进
            new TechniqueRow(
                "tq_yonglang", "涌浪", "Surging Wave",
                "一道浪头凭空立起来，贴着地面向前推，被浪头拍中的人脚下打滑，站都站不稳。",
                TechniqueId.Ranged, "sprite_141", 6, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterCurrent", 0x2C63A8,
                1.05f, 2.40f, 1.20f,
                "slowness", 3.0f, 7.0f),
            // 拍岸：潮水贴身炸开，如浪拍岸。（Shore Break）— 近身浪拍
            new TechniqueRow(
                "tq_paiang", "拍岸", "Shore Break",
                "潮水在身侧陡然炸开，像浪头拍在礁石上，水花四散，近身的人被冲得倒退半步。",
                TechniqueId.Melee, "sprite_141", 6, 5,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterTide", "WaterDeluge", 0x2C63A8,
                1.00f, 1.80f, 0.70f,
                "slowness", 2.5f, 5.0f),
            // 退潮：退水拖曳目标脚步。（Ebbing Tide）— 退水拖曳
            new TechniqueRow(
                "tq_tuichao", "退潮", "Ebbing Tide",
                "水线忽然朝一个方向退去，被退水带着的目标脚下一绊，像被什么拽住脚踝往外拖。",
                TechniqueId.Hex, "sprite_141", 7, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterTide", 0x2C63A8,
                0.95f, 2.20f, 4.00f,
                "slowness", 4.0f, 10.0f),
            // 翻潮：借翻卷潮势跃开。（Tide Turn）— 借潮跃身
            new TechniqueRow(
                "tq_fanchao", "翻潮", "Tide Turn",
                "脚下潮水忽然掉头，人借着翻卷的浪势跃开，原处只留下一片还没合拢的白沫。",
                TechniqueId.Mobility, "sprite_141", 7, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterTide", "WaterDeluge", 0x2C63A8,
                0.90f, 2.00f, 1.40f,
                "dodge", 3.0f, 9.0f),
            // ==================== 沉渊（Abyssal Pressure · sprite_142）====================
        // [既有] tq_chenyuan
            new TechniqueRow(
                "tq_chenyuan", "沉渊", "Sunken Abyss",
                "体内聚起一渊深水压在肩头，周身浮起一层暗蓝水膜护住自身，出手都带着沉坠的劲。",
                TechniqueId.Boon, "sprite_142", 6, 6,
                AbilityCostKind.Lifespan, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterRipple", 0x245596,
                0.90f, 2.00f, 8.00f,
                "shield", 8.0f, 12.0f),
            // 渊浊：墨蓝浊水附身，压沉肩背。（Abyssal Murk）— 深渊重压标记
            new TechniqueRow(
                "tq_yuanzhuo", "渊浊", "Abyssal Murk",
                "一团墨蓝浊水附上目标，压在肩背上的分量越来越重，抬手动脚都像在水底。",
                TechniqueId.Hex, "sprite_142", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterUndertow", 0x245596,
                0.95f, 2.20f, 4.00f,
                "weakened", 3.5f, 10.0f),
            // 坠渊：头顶一暗，如坠深水。（Drop into the Deep）— 坠渊重击
            new TechniqueRow(
                "tq_zhuiyuan", "坠渊", "Drop into the Deep",
                "目标头顶的天色忽然一暗，像脚下的地在那一刻空了一块，整个人直往下坠。",
                TechniqueId.Ranged, "sprite_142", 6, 6,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterTide", 0x245596,
                1.10f, 2.00f, 1.20f,
                "slow", 3.0f, 8.0f),
            // 渊涡：深色水涡接力，把人往下拽。（Abyssal Maelstrom）— 渊涡留场
            new TechniqueRow(
                "tq_yuanwo", "渊涡", "Abyssal Maelstrom",
                "地面慢慢旋起一圈深色水涡，越转越沉，站在涡边的人被往下拽，怎么挣都挣不开。",
                TechniqueId.Field, "sprite_142", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterUndertow", 0x245596,
                0.95f, 3.00f, 3.50f,
                "slowness", 3.0f, 12.0f),
            // 渊澜：暗蓝浪头无声卷来。（Abyssal Surge）— 深渊浪击
            new TechniqueRow(
                "tq_yuanlan", "渊澜", "Abyssal Surge",
                "深渊里涌起一道暗蓝浪头，无声地卷过来，拍中时整个人像被水压住了一般。",
                TechniqueId.Ranged, "sprite_142", 8, 6,
                AbilityCostKind.Soul, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterDeluge", 0x245596,
                1.15f, 2.60f, 1.40f,
                "slowness", 3.0f, 10.0f),
            // 沉肩：重水凝成厚障，吞下冲击。（Sunken Guard）— 重水护体
            new TechniqueRow(
                "tq_chenjian", "沉肩", "Sunken Guard",
                "肩头往下一沉，一渊重水在身前凝成厚障，把袭来的冲击一并吞进水里。",
                TechniqueId.Boon, "sprite_142", 8, 6,
                AbilityCostKind.Lifespan, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterRipple", 0x245596,
                0.95f, 1.60f, 8.00f,
                "shield", 8.0f, 16.0f),
            // ==================== 倾潮（Skyfall Deluge · sprite_143）====================
        // [既有] tq_qingtian
            new TechniqueRow(
                "tq_qingtian", "倾潮", "Skyfall Tide",
                "头顶一片潮幕砸落下来，大水直直盖向落点，落地翻成一片碎浪，被淋到的人步履踉跄。",
                TechniqueId.Ranged, "sprite_143", 7, 6,
                AbilityCostKind.Health, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x1E4A88,
                1.40f, 3.20f, 2.50f,
                "slowness", 2.5f, 12.0f),
            // 滂沱：雨幕倾下，连成水层。（Downpour）— 大雨留场
            new TechniqueRow(
                "tq_pangtuo", "滂沱", "Downpour",
                "一片雨幕倾下来，雨点砸在地上连成一片水层，站在雨里的人被淋得抬不起头。",
                TechniqueId.Field, "sprite_143", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterTide", 0x1E4A88,
                0.95f, 3.00f, 3.50f,
                "slowness", 3.5f, 12.0f),
            // 雨幕：雨帘垂落，缠住目标脚步。（Rain Curtain）— 雨帘困步
            new TechniqueRow(
                "tq_yumu", "雨幕", "Rain Curtain",
                "一片垂落的雨帘挂在目标周围，像隔着一层湿透的帘子，怎么走都走不快。",
                TechniqueId.Hex, "sprite_143", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterMist", 0x1E4A88,
                0.95f, 2.80f, 4.00f,
                "slowness", 3.0f, 11.0f),
            // 天泻：头顶开隙，大水直泻。（Sky Pour）— 天降细瀑
            new TechniqueRow(
                "tq_tianxie", "天泻", "Sky Pour",
                "头顶开了一个看不见的口子，一线大水直直泻下，落到目标身上激得水花四溅。",
                TechniqueId.Ranged, "sprite_143", 8, 6,
                AbilityCostKind.Health, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterDeluge", "WaterStream", 0x1E4A88,
                1.15f, 2.20f, 1.20f,
                "slow", 3.0f, 9.0f),
            // 雨收：雨声一歇，湿壳裹身愈合。（Rain Ceases）— 雨歇自愈
            new TechniqueRow(
                "tq_yushou", "雨收", "Rain Ceases",
                "雨声忽然一歇，湿冷收拢成一层薄壳裹住周身，满身疲累像被雨水一起冲走了。",
                TechniqueId.Boon, "sprite_143", 9, 6,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterDeluge", "WaterRipple", 0x1E4A88,
                0.90f, 2.00f, 2.00f,
                null, 0.0f, 18.0f),
            // ==================== 回澜（Returning Wave · sprite_144）====================
        // [既有] tq_huilan
            new TechniqueRow(
                "tq_huilan", "回澜", "Returning Wave",
                "退出去的浪势从身外卷回自身，一圈回卷的水弧在体表收拢成护壳，替人挡住接下来的冲击。",
                TechniqueId.Boon, "sprite_144", 8, 6,
                AbilityCostKind.Soul, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterRipple", 0x3B7FC0,
                1.00f, 1.60f, 8.00f,
                "shield", 8.0f, 18.0f),
            // 回浪：浪头拍出又回卷，擦过贴身之人。（Turned Wave）— 近身回卷
            new TechniqueRow(
                "tq_huilang", "回浪", "Turned Wave",
                "一掌拍出又把浪头收回，回卷的水势擦过身侧，把贴身的人卷得站立不稳。",
                TechniqueId.Melee, "sprite_144", 8, 6,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterUndertow", "WaterTide", 0x3B7FC0,
                1.05f, 1.80f, 0.80f,
                "slowness", 3.0f, 6.0f),
            // 返澜：水纹内收再反震推回。（Counter Ripple）— 反震水波
            new TechniqueRow(
                "tq_fanlan", "返澜", "Counter Ripple",
                "身前水纹先向里一收，随即反震出去，把迎面而来的力道原路推回。",
                TechniqueId.Ranged, "sprite_144", 8, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterRipple", 0x3B7FC0,
                0.95f, 2.20f, 1.00f,
                "slow", 2.5f, 7.0f),
            // 推澜：水澜推开，借力滑出。（Push the Wave）— 推澜滑步
            new TechniqueRow(
                "tq_tuilan", "推澜", "Push the Wave",
                "脚下一道水澜向外推开，人借着这股推力滑出去老远，原处水面还在轻轻晃。",
                TechniqueId.Mobility, "sprite_144", 9, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterCurrent", 0x3B7FC0,
                0.85f, 1.80f, 1.40f,
                "dodge", 3.0f, 8.0f),
            // 澄澜：水势静下，凝成薄韧护壁。（Still Water）— 静水护壁
            new TechniqueRow(
                "tq_chenglan", "澄澜", "Still Water",
                "翻卷的水势忽然静下来，一层薄而韧的水壁贴着周身立着，把后面的冲击都挡在外面。",
                TechniqueId.Boon, "sprite_144", 9, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterRipple", 0x3B7FC0,
                1.00f, 1.80f, 8.00f,
                "shield", 10.0f, 20.0f),
            // ==================== 归墟（Return to the Deep · sprite_145）====================
        // [既有] tq_guiyu
            new TechniqueRow(
                "tq_guiyu", "归墟", "Return to the Deep",
                "四周水流齐齐汇向渊心，承用者在归流之中沉回完整，一身损耗随潮水一并收尽。",
                TechniqueId.Boon, "sprite_145", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Heal, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterTide", 0x8FD0F0,
                1.20f, 3.00f, 3.00f,
                null, 0.0f, 30.0f),
            // 归潮：四水向心收拢，裹住其中的人。（Tide Returns）— 归潮收拢留场
            new TechniqueRow(
                "tq_guichao", "归潮", "Tide Returns",
                "一片水面从四方向着中心缓缓收拢，退无可退，站在原处的人被越收越紧的水势裹在中间。",
                TechniqueId.Field, "sprite_145", 9, 6,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterTide", 0x8FD0F0,
                1.05f, 3.20f, 3.50f,
                "slowness", 3.5f, 14.0f),
            // 墟渊：渊心抽走力气，水线四散。（Void Abyss）— 墟渊消力
            new TechniqueRow(
                "tq_xuyuan", "墟渊", "Void Abyss",
                "一圈发白的水渊在目标脚下张开，渊心的湿冷把力气一点点抽走，水线四散不归。",
                TechniqueId.Hex, "sprite_145", 10, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterAbyss", 0x8FD0F0,
                1.00f, 3.00f, 4.00f,
                "weakened", 4.0f, 14.0f),
            // 归元：散出的水力回流，补回损耗。（Return to Source）— 归元自愈
            new TechniqueRow(
                "tq_guiyuan", "归元", "Return to Source",
                "散在外面的水力一丝丝收回体内，一身损耗随着最后一道回流补了回来。",
                TechniqueId.Boon, "sprite_145", 10, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterRipple", 0x8FD0F0,
                0.95f, 2.00f, 2.50f,
                null, 0.0f, 24.0f),
        };
    }
}
