namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 2 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows021
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 浅溪·流冲：凉意顺着地面推出一线浅流，贴地皮漫向目标，沾湿鞋面拖慢半步，力道轻得只拂过皮肉。
            new TechniqueRow(
                "tq_qianxi_liuchong", "浅溪·流冲", "Shallow Brook: Stream Rush",
                "凉意顺着地面推出一线浅流，贴地皮漫向目标，沾湿鞋面拖慢半步，力道轻得只拂过皮肉。",
                TechniqueId.Ranged, "sprite_171", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterRipple", 0x75B1C8,
                0.5f, 1.3f, 1.5f,
                "slowness", 2.0f, 4.0f),

            // 护体技 · 浅溪·浣息：溪水在掌心绕成一小圈回环，凉气顺着血脉散开，替人兜住一层薄水膜，把身上蹭伤与疲惫轻轻冲净。
            new TechniqueRow(
                "tq_qianxi_huanxi", "浅溪·浣息", "Shallow Brook: Rinse Breath",
                "溪水在掌心绕成一小圈回环，凉气顺着血脉散开，替人兜住一层薄水膜，把身上蹭伤与疲惫轻轻冲净。",
                TechniqueId.Boon, "sprite_171", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterStream", "WaterRipple", 0x8FC9DC,
                0.55f, 1.3f, 2.0f,
                "shield", 2.5f, 8.0f),

            // 控制技 · 绕石·绕圈：绕着目标脚边推出一圈涡流水弧，卷住鞋底把人带偏半步，水流贴着对方打转，顺势磨去几分气力。
            new TechniqueRow(
                "tq_raoshi_raoquan", "绕石·绕圈", "Eddy Stone: Circling",
                "绕着目标脚边推出一圈涡流水弧，卷住鞋底把人带偏半步，水流贴着对方打转，顺势磨去几分气力。",
                TechniqueId.Hex, "sprite_172", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterCurrent", "WaterStream", 0x5E97B0,
                0.6f, 1.5f, 1.8f,
                "slow", 2.5f, 5.0f),

            // 护体技 · 绕石·磨棱：涡旋贴着自身一圈圈兜转，磨去衣衫上的毛刺与淤滞，水膜护住周身，磕碰上来先被绕流卸开半分。
            new TechniqueRow(
                "tq_raoshi_moshun", "绕石·磨棱", "Eddy Stone: Edge Grind",
                "涡旋贴着自身一圈圈兜转，磨去衣衫上的毛刺与淤滞，水膜护住周身，磕碰上来先被绕流卸开半分。",
                TechniqueId.Boon, "sprite_172", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterStream", 0x75B1C8,
                0.65f, 1.4f, 2.4f,
                "shield", 3.0f, 9.0f),

            // 普攻起手 · 细雨·丝落：头顶垂落几缕细密雨丝，散在目标身上，沾湿肩臂拖慢步履，凉意一点点沁进皮肉，不疼却黏滞。
            new TechniqueRow(
                "tq_xiyu_siyu", "细雨·丝落", "Fine Rain: Thread Fall",
                "头顶垂落几缕细密雨丝，散在目标身上，沾湿肩臂拖慢步履，凉意一点点沁进皮肉，不疼却黏滞。",
                TechniqueId.Ranged, "sprite_173", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Burst,
                "WaterMist", "WaterDew", 0xA9DCEB,
                0.45f, 1.3f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 护体技 · 细雨·润衣：细雨在身周织成一层薄润气，凉意在衣料下散开，替人松去紧绷的疲态，护住一层柔润水膜。
            new TechniqueRow(
                "tq_xiyu_runyi", "细雨·润衣", "Fine Rain: Damp Robe",
                "细雨在身周织成一层薄润气，凉意在衣料下散开，替人松去紧绷的疲态，护住一层柔润水膜。",
                TechniqueId.Boon, "sprite_173", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterMist", "WaterDew", 0xC6ECF4,
                0.5f, 1.3f, 2.0f,
                "dodge", 2.5f, 8.0f),

            // 控制技 · 檐帘·垂幕：身前落下一道垂直水帘，封住正面来路，穿帘之人被水幕裹住手脚，步履滞重，力道也被帘水卸去几分。
            new TechniqueRow(
                "tq_yanlian_chuimu", "檐帘·垂幕", "Eave Curtain: Hanging Veil",
                "身前落下一道垂直水帘，封住正面来路，穿帘之人被水幕裹住手脚，步履滞重，力道也被帘水卸去几分。",
                TechniqueId.Field, "sprite_174", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterMist", "WaterRipple", 0x8FC9DC,
                0.6f, 1.7f, 2.2f,
                "slow", 2.8f, 6.0f),

            // 身法技 · 檐帘·掩身：水帘在身侧收拢成一道软幕，人影藏在湿意之后，脚步放轻，被看准时侧首滑开，帘面替人兜住一次擦碰。
            new TechniqueRow(
                "tq_yanlian_yanshen", "檐帘·掩身", "Eave Curtain: Veil Hide",
                "水帘在身侧收拢成一道软幕，人影藏在湿意之后，脚步放轻，被看准时侧首滑开，帘面替人兜住一次擦碰。",
                TechniqueId.Mobility, "sprite_174", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterMist", "WaterRipple", 0xA9DCEB,
                0.58f, 1.4f, 2.4f,
                "dodge", 2.8f, 7.0f),

            // 特征技 · 古井·静波：井底凉气托上掌心，化成一圈沉缓水波推向目标，水势沉稳不晃，沾到身上压下几分躁劲，让人动作慢下来。
            new TechniqueRow(
                "tq_gujing_jingbo", "古井·静波", "Old Well: Still Ripple",
                "井底凉气托上掌心，化成一圈沉缓水波推向目标，水势沉稳不晃，沾到身上压下几分躁劲，让人动作慢下来。",
                TechniqueId.Ranged, "sprite_175", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Projectile,
                "WaterRipple", "WaterDew", 0x5E97B0,
                0.5f, 1.3f, 1.6f,
                "slowness", 2.0f, 5.0f),

            // 护体技 · 古井·窝底：凉水在掌心蓄成一小汪静池，按在胸腹间，凉意顺着经脉沉下去，润住伤处，替人兜住一层沉实水膜。
            new TechniqueRow(
                "tq_gujing_wodi", "古井·窝底", "Old Well: Bottom Pool",
                "凉水在掌心蓄成一小汪静池，按在胸腹间，凉意顺着经脉沉下去，润住伤处，替人兜住一层沉实水膜。",
                TechniqueId.Boon, "sprite_175", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterRipple", "WaterDew", 0x75B1C8,
                0.55f, 1.3f, 2.2f,
                "shield", 3.0f, 9.0f),

            // 控制技 · 辘轳·卷提：一道水绳缠住对方腰间，随轳辘卷动往上提拽，身形被带得发沉，手上兵器与力道也跟着松脱半分。
            new TechniqueRow(
                "tq_lulu_juanqi", "辘轳·卷提", "Windlass: Hoist Line",
                "一道水绳缠住对方腰间，随轳辘卷动往上提拽，身形被带得发沉，手上兵器与力道也跟着松脱半分。",
                TechniqueId.Hex, "sprite_176", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterStream", "WaterCurrent", 0x4E7E96,
                0.62f, 1.5f, 1.8f,
                "weakened", 2.5f, 6.0f),

            // 护体技 · 辘轳·吊水：一桶凉水吊在身侧缓缓回转，凉意贴着肩背散开，水膜护住周身，被撞击时先被吊水的回转卸开。
            new TechniqueRow(
                "tq_lulu_tiaoshui", "辘轳·吊水", "Windlass: Drawn Bucket",
                "一桶凉水吊在身侧缓缓回转，凉意贴着肩背散开，水膜护住周身，被撞击时先被吊水的回转卸开。",
                TechniqueId.Boon, "sprite_176", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterStream", "WaterCurrent", 0x5E97B0,
                0.65f, 1.4f, 2.4f,
                "shield", 3.0f, 9.0f),

            // 普攻起手 · 荷塘·平波：塘面推出一道平缓水波漫向目标，凉意沾在衣上滑开，拖慢对方步履，力道轻柔，只拂过表层皮肉。
            new TechniqueRow(
                "tq_hetang_pingbo", "荷塘·平波", "Lotus Pond: Flat Ripple",
                "塘面推出一道平缓水波漫向目标，凉意沾在衣上滑开，拖慢对方步履，力道轻柔，只拂过表层皮肉。",
                TechniqueId.Ranged, "sprite_177", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterMist", "WaterRipple", 0x9CD6DC,
                0.48f, 1.4f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 身法技 · 荷塘·浮叶：几片圆叶影子浮在身周，水意柔滑地贴住身形，脚步放轻，受击时顺着湿意滑开半分，水膜护住周身。
            new TechniqueRow(
                "tq_hetang_fuye", "荷塘·浮叶", "Lotus Pond: Floating Leaf",
                "几片圆叶影子浮在身周，水意柔滑地贴住身形，脚步放轻，受击时顺着湿意滑开半分，水膜护住周身。",
                TechniqueId.Mobility, "sprite_177", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterMist", "WaterRipple", 0xBCE5E6,
                0.52f, 1.3f, 2.2f,
                "dodge", 2.6f, 7.0f),

            // 控制技 · 浮萍·联浮：一层浮萍影子贴着水面漂向目标，盖住脚面与小腿，黏住步履拖慢脚步，浮影随水一荡，又搅散对方几分准头。
            new TechniqueRow(
                "tq_fuping_lianfu", "浮萍·联浮", "Duckweed: Linked Drift",
                "一层浮萍影子贴着水面漂向目标，盖住脚面与小腿，黏住步履拖慢脚步，浮影随水一荡，又搅散对方几分准头。",
                TechniqueId.Hex, "sprite_178", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterRipple", "WaterMist", 0x7CC4D0,
                0.6f, 1.6f, 2.0f,
                "slowness", 2.6f, 5.0f),

            // 身法技 · 浮萍·漂身：浮萍在身周散成一层软影，随身形轻轻漂动，人藏在湿意里，被看准时顺着水势滑开，浮影替人兜住一记擦碰。
            new TechniqueRow(
                "tq_fuping_piaoshen", "浮萍·漂身", "Duckweed: Drift Form",
                "浮萍在身周散成一层软影，随身形轻轻漂动，人藏在湿意里，被看准时顺着水势滑开，浮影替人兜住一记擦碰。",
                TechniqueId.Mobility, "sprite_178", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterRipple", "WaterMist", 0x9CD6DC,
                0.6f, 1.4f, 2.4f,
                "dodge", 2.8f, 7.0f),

            // 特征技 · 山岚·漫雾：一团山雾贴着地面漫向目标，雾气裹住肩背，遮去轮廓，搅散对方几分准头，动作也跟着迟疑下来。
            new TechniqueRow(
                "tq_shanlan_manwu", "山岚·漫雾", "Mountain Haze: Spreading Mist",
                "一团山雾贴着地面漫向目标，雾气裹住肩背，遮去轮廓，搅散对方几分准头，动作也跟着迟疑下来。",
                TechniqueId.Hex, "sprite_179", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "WaterMist", "WaterStream", 0x89A6BC,
                0.5f, 1.5f, 1.8f,
                "weakened", 2.2f, 5.0f),

            // 身法技 · 山岚·掩形：薄雾在身周拢成一层，人影在雾里发虚，脚步放轻，被盯住时隐入湿气，雾面替人挡去一道视线。
            new TechniqueRow(
                "tq_shanlan_yanshen", "山岚·掩形", "Mountain Haze: Veiled Figure",
                "薄雾在身周拢成一层，人影在雾里发虚，脚步放轻，被盯住时隐入湿气，雾面替人挡去一道视线。",
                TechniqueId.Mobility, "sprite_179", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterMist", "WaterStream", 0xA6C0D2,
                0.52f, 1.3f, 2.2f,
                "dodge", 2.5f, 7.0f),

            // 身法技 · 雾隐·移步：雾气裹着身形横移一段，人在湿雾里换了位置，留下的雾影缠住追兵视线，对方扑上来先慢了半步。
            new TechniqueRow(
                "tq_wuyin_wubu", "雾隐·移步", "Mist Step: Shifting Step",
                "雾气裹着身形横移一段，人在湿雾里换了位置，留下的雾影缠住追兵视线，对方扑上来先慢了半步。",
                TechniqueId.Mobility, "sprite_180", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "WaterMist", "WaterUndertow", 0x6E8CA4,
                0.58f, 1.5f, 1.6f,
                "dodge", 2.5f, 6.0f),

            // 护体技 · 雾隐·伏影：残雾在身周伏成一层薄翳，人影半藏在湿气后，受击时顺势散入雾中滑开，雾翳兜住一次正面擦碰。
            new TechniqueRow(
                "tq_wuyin_fuying", "雾隐·伏影", "Mist Step: Hidden Shade",
                "残雾在身周伏成一层薄翳，人影半藏在湿气后，受击时顺势散入雾中滑开，雾翳兜住一次正面擦碰。",
                TechniqueId.Boon, "sprite_180", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterUndertow", 0x89A6BC,
                0.62f, 1.4f, 2.4f,
                "shield", 3.0f, 8.0f),

            // 普攻起手 · 山泉·吐流：一线清泉自掌边吐出，射向目标，凉意沾到皮肉拖慢对方脚步，水势清冽，只冲去表层浮尘与燥气。
            new TechniqueRow(
                "tq_shanquan_tuquan", "山泉·吐流", "Hill Spring: Trickle Out",
                "一线清泉自掌边吐出，射向目标，凉意沾到皮肉拖慢对方脚步，水势清冽，只冲去表层浮尘与燥气。",
                TechniqueId.Ranged, "sprite_181", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterDew", 0x61AEBE,
                0.48f, 1.3f, 1.5f,
                "slowness", 1.8f, 4.0f),

            // 护体技 · 山泉·润脉：清泉在掌心化成一线凉气，顺着脉路慢慢润开，洗去淤堵与疲惫，伤处被清凉兜住，覆上一层薄水膜。
            new TechniqueRow(
                "tq_shanquan_runmai", "山泉·润脉", "Hill Spring: Soothe Channel",
                "清泉在掌心化成一线凉气，顺着脉路慢慢润开，洗去淤堵与疲惫，伤处被清凉兜住，覆上一层薄水膜。",
                TechniqueId.Boon, "sprite_181", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterStream", "WaterDew", 0x75B1C8,
                0.54f, 1.3f, 2.1f,
                "shield", 2.6f, 8.0f),

            // 特征技 · 石罅·线穿：一道细水线自掌隙逼出，笔直穿向目标，扎在软甲与皮肉上磨散气力，水线又窄又快，旁人难及。
            new TechniqueRow(
                "tq_shixia_xiantong", "石罅·线穿", "Rock Crevice: Thread Pierce",
                "一道细水线自掌隙逼出，笔直穿向目标，扎在软甲与皮肉上磨散气力，水线又窄又快，旁人难及。",
                TechniqueId.Ranged, "sprite_182", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterNeedle", "WaterStream", 0x4C96AC,
                0.64f, 1.4f, 1.6f,
                "weakened", 2.2f, 5.0f),

            // 护体技 · 石罅·隙防：两道细水线贴着身侧游走，把擦碰来的力道沿缝隙卸开，水膜护住周身，对方强攻贴上来时先被水线逼退半分。
            new TechniqueRow(
                "tq_shixia_xifang", "石罅·隙防", "Rock Crevice: Crevice Guard",
                "两道细水线贴着身侧游走，把擦碰来的力道沿缝隙卸开，水膜护住周身，对方强攻贴上来时先被水线逼退半分。",
                TechniqueId.Boon, "sprite_182", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterNeedle", "WaterStream", 0x5E97B0,
                0.62f, 1.4f, 2.2f,
                "shield", 2.8f, 8.0f),

            // 普攻起手 · 濯足·浇足：一捧凉水泼向对方脚边，水花打湿鞋面与裤脚，泥意被冲淡，对方步履一滞，力道只及于下肢。
            new TechniqueRow(
                "tq_zhuozu_jiaoqing", "濯足·浇足", "Foot Rinse: Foot Splash",
                "一捧凉水泼向对方脚边，水花打湿鞋面与裤脚，泥意被冲淡，对方步履一滞，力道只及于下肢。",
                TechniqueId.Ranged, "sprite_183", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterRipple", "WaterDew", 0x8FC9DC,
                0.46f, 1.3f, 1.4f,
                "slowness", 1.8f, 4.0f),

            // 身法技 · 濯足·卸负：凉水浸过自身脚踝，泥尘与滞重顺着脚背洗去，脚步轻快半分，湿凉贴地，被追击时顺势滑开一步。
            new TechniqueRow(
                "tq_zhuozu_xiefu", "濯足·卸负", "Foot Rinse: Light Load",
                "凉水浸过自身脚踝，泥尘与滞重顺着脚背洗去，脚步轻快半分，湿凉贴地，被追击时顺势滑开一步。",
                TechniqueId.Mobility, "sprite_183", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterRipple", "WaterDew", 0xA9DCEB,
                0.5f, 1.2f, 1.9f,
                "dodge", 2.4f, 6.0f),

            // 终结技 · 洗刃·水化：一道水势裹着刃意扫向目标，凉刃擦过皮肉，洗去表层气力，沾到的地方皮肉发松，攻势落在侧翼最明显。
            new TechniqueRow(
                "tq_xiren_shuihua", "洗刃·水化", "Blade Wash: Water Edge",
                "一道水势裹着刃意扫向目标，凉刃擦过皮肉，洗去表层气力，沾到的地方皮肉发松，攻势落在侧翼最明显。",
                TechniqueId.Melee, "sprite_184", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterStream", "WaterNeedle", 0x529DBE,
                0.66f, 1.4f, 1.5f,
                "weakened", 2.2f, 5.0f),

            // 护体技 · 洗刃·净面：凉水贴着自身刃面与臂侧流一圈，洗去淤滞，水膜护住肩臂，强攻贴上来时先被水势卸开半分。
            new TechniqueRow(
                "tq_xiren_jingmian", "洗刃·净面", "Blade Wash: Clean Edge",
                "凉水贴着自身刃面与臂侧流一圈，洗去淤滞，水膜护住肩臂，强攻贴上来时先被水势卸开半分。",
                TechniqueId.Boon, "sprite_184", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterStream", "WaterNeedle", 0x68B4D0,
                0.6f, 1.3f, 2.1f,
                "shield", 2.6f, 8.0f),

            // 控制技 · 浸布·贴缚：一块湿布般的水膜贴上对方躯干与手臂，沉甸甸缠住四肢，动作慢下半拍，触感发木，攻势也被水意泡松。
            new TechniqueRow(
                "tq_jinbu_tiefu", "浸布·贴缚", "Soaked Cloth: Damp Wrap",
                "一块湿布般的水膜贴上对方躯干与手臂，沉甸甸缠住四肢，动作慢下半拍，触感发木，攻势也被水意泡松。",
                TechniqueId.Hex, "sprite_185", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterMist", "WaterRipple", 0x7CC4D0,
                0.5f, 1.4f, 1.8f,
                "slow", 2.4f, 5.0f),

            // 护体技 · 浸布·润贴：湿布凉意贴在自身胸腹与臂上，湿软水膜兜住擦碰，疲累被凉水浸得缓下几分，周身多一层柔润护层。
            new TechniqueRow(
                "tq_jinbu_runtie", "浸布·润贴", "Soaked Cloth: Damp Guard",
                "湿布凉意贴在自身胸腹与臂上，湿软水膜兜住擦碰，疲累被凉水浸得缓下几分，周身多一层柔润护层。",
                TechniqueId.Boon, "sprite_185", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterMist", "WaterRipple", 0x9CD6DC,
                0.5f, 1.3f, 2.0f,
                "shield", 2.5f, 8.0f),

            // 控制技 · 泡甲·浸铠：水意渗进对方甲片缝隙，甲胄吸饱凉水变得沉坠，抬臂迈步都慢半拍，格挡时水膜滑开，力道松脱几分。
            new TechniqueRow(
                "tq_paojia_shijia", "泡甲·浸铠", "Soaked Armor: Saturated Plates",
                "水意渗进对方甲片缝隙，甲胄吸饱凉水变得沉坠，抬臂迈步都慢半拍，格挡时水膜滑开，力道松脱几分。",
                TechniqueId.Hex, "sprite_186", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterUndertow", 0x567290,
                0.64f, 1.6f, 2.0f,
                "slowness", 2.6f, 6.0f),

            // 护体技 · 泡甲·软胄：水膜在自身甲内贴成一层软衬，湿凉贴住皮肉，受击时先被浸水衬层卸去半分力道，周身护层更厚一分。
            new TechniqueRow(
                "tq_paojia_ruanmian", "泡甲·软胄", "Soaked Armor: Wet Lining",
                "水膜在自身甲内贴成一层软衬，湿凉贴住皮肉，受击时先被浸水衬层卸去半分力道，周身护层更厚一分。",
                TechniqueId.Boon, "sprite_186", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterUndertow", 0x6E8CA4,
                0.64f, 1.4f, 2.4f,
                "shield", 3.0f, 9.0f),

            // 特征技 · 溅浪·飞沫：一团水浪自脚边炸起，碎沫成片扑向目标，凉意沾身拖慢脚步，碎浪只截正面一瞬，侧翼空门仍在。
            new TechniqueRow(
                "tq_jianlang_feijian", "溅浪·飞沫", "Splash: Spray Burst",
                "一团水浪自脚边炸起，碎沫成片扑向目标，凉意沾身拖慢脚步，碎浪只截正面一瞬，侧翼空门仍在。",
                TechniqueId.Ranged, "sprite_187", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterStream", "WaterCurrent", 0x529DBE,
                0.66f, 1.5f, 1.5f,
                "slowness", 2.0f, 5.0f),

            // 身法技 · 溅浪·回落：溅起的水浪在身侧回落成一圈薄罩，碎浪兜住一记擦碰，人借落势侧滑半步，水膜护住周身一侧。
            new TechniqueRow(
                "tq_jianlang_hualuo", "溅浪·回落", "Splash: Falling Back",
                "溅起的水浪在身侧回落成一圈薄罩，碎浪兜住一记擦碰，人借落势侧滑半步，水膜护住周身一侧。",
                TechniqueId.Mobility, "sprite_187", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterStream", "WaterCurrent", 0x68B4D0,
                0.6f, 1.3f, 1.8f,
                "dodge", 2.4f, 7.0f),

            // 普攻起手 · 激流·直冲：掌前积水压成一道直束，贴着地面疾射出去，撞在对方腿上，冰凉水劲拖慢脚步半步。
            new TechniqueRow(
                "tq_jiliu_chongchu", "激流·直冲", "Rapid: Straight Rush",
                "掌前积水压成一道直束，贴着地面疾射出去，撞在对方腿上，冰凉水劲拖慢脚步半步。",
                TechniqueId.Ranged, "sprite_188", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterCurrent", 0x6FB9E8,
                0.58f, 1.4f, 1.5f,
                "slowness", 2.0f, 4.0f),

            // 身法技 · 激流·借流：足下一滑，借一股急流把身子送出，顺着水势掠出一段，堪堪避开正面扑来的招。
            new TechniqueRow(
                "tq_jiliu_jieliu", "激流·借流", "Rapid: Ride Current",
                "足下一滑，借一股急流把身子送出，顺着水势掠出一段，堪堪避开正面扑来的招。",
                TechniqueId.Mobility, "sprite_188", 2, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterCurrent", 0x8FC9DC,
                0.5f, 1.6f, 1.2f,
                "dodge", 1.5f, 7.0f),
        };
    }
}
