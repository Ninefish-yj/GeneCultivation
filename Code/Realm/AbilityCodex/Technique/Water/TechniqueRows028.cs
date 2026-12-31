namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 9 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows028
    {
        internal static readonly TechniqueRow[] All =
        {
            // 身法技 · 渊怒·回影：借着怒浪翻涌的势头回身掠出，人影贴着凉意错开，身后浊浪搅成一团乱涡。
            new TechniqueRow(
                "tq_yuannu_huiying", "渊怒·回影", "Abyss Wrath: Back Shadow",
                "借着怒浪翻涌的势头回身掠出，人影贴着凉意错开，身后浊浪搅成一团乱涡。",
                TechniqueId.Mobility, "sprite_256", 6, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterAbyss", 0x2C63A8,
                2.0f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 渊怒·翻底：渊底整片翻起，浊浪夹着重压向四周横扫，被扫中的人先觉身上一软，护身的水膜也被怒浪冲散。
            new TechniqueRow(
                "tq_yuannu_fandi", "渊怒·翻底", "Abyss Wrath: Bottom Upset",
                "渊底整片翻起，浊浪夹着重压向四周横扫，被扫中的人先觉身上一软，护身的水膜也被怒浪冲散。",
                TechniqueId.Melee, "sprite_256", 6, 5,
                AbilityCostKind.Blood, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterUndertow", "WaterAbyss", 0x2C63A8,
                2.45f, 2.6f, 2.6f,
                "weakened", 3.0f, 12.0f),

            // 普攻起手 · 覆海·倒扣：海面翻了个身，一线倒扣的潮意压向目标，水意自上而下掠过，沾到的人先被压得一矮。
            new TechniqueRow(
                "tq_fuhai_daokou", "覆海·倒扣", "Sea Cover: Upside Down",
                "海面翻了个身，一线倒扣的潮意压向目标，水意自上而下掠过，沾到的人先被压得一矮。",
                TechniqueId.Ranged, "sprite_257", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterDeluge", "WaterVoidsea", 0x17304A,
                2.15f, 1.8f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 覆海·浸足：倒扣的海水在脚边漫成一片，泥水浸透鞋底，被浸住的人步子发沉，一时拔不出脚。
            new TechniqueRow(
                "tq_fuhai_jinzu", "覆海·浸足", "Sea Cover: Soaked Feet",
                "倒扣的海水在脚边漫成一片，泥水浸透鞋底，被浸住的人步子发沉，一时拔不出脚。",
                TechniqueId.Hex, "sprite_257", 6, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterDeluge", "WaterVoidsea", 0x17304A,
                2.1f, 2.0f, 2.8f,
                "slow", 3.0f, 7.0f),

            // 护体技 · 覆海·载身：身周的海水往上一托，拢成一层厚重的水膜，膜面压着皮肉，替人兜住整片潮压下来的力道。
            new TechniqueRow(
                "tq_fuhai_zaichen", "覆海·载身", "Sea Cover: Bearing Body",
                "身周的海水往上一托，拢成一层厚重的水膜，膜面压着皮肉，替人兜住整片潮压下来的力道。",
                TechniqueId.Boon, "sprite_257", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDeluge", "WaterVoidsea", 0x17304A,
                2.1f, 1.7f, 3.2f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 覆海·沉步：踏着倒扣的潮意沉步错开，身形贴着湿泥掠出，身后海水漫过的地方留下一片软泥。
            new TechniqueRow(
                "tq_fuhai_chenbu", "覆海·沉步", "Sea Cover: Heavy Step",
                "踏着倒扣的潮意沉步错开，身形贴着湿泥掠出，身后海水漫过的地方留下一片软泥。",
                TechniqueId.Mobility, "sprite_257", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterVoidsea", 0x17304A,
                2.1f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 覆海·压泽：倒扣的海整片压落，水压把地面压成一片湿泽，泽中被压住的人四面都是海水的重量，抬臂都觉吃力。
            new TechniqueRow(
                "tq_fuhai_yaze", "覆海·压泽", "Sea Cover: Pressing Mire",
                "倒扣的海整片压落，水压把地面压成一片湿泽，泽中被压住的人四面都是海水的重量，抬臂都觉吃力。",
                TechniqueId.Melee, "sprite_257", 7, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterVoidsea", 0x17304A,
                2.55f, 2.8f, 2.8f,
                "slowness", 3.0f, 12.0f),

            // 普攻起手 · 天瀑·栽落：天河一线自顶心栽落，急水砸向目标，水声劈面而过，被砸中的人先觉肩头一沉，晃了一晃。
            new TechniqueRow(
                "tq_tianpu_zailuo", "天瀑·栽落", "Sky Fall: Plunge Down",
                "天河一线自顶心栽落，急水砸向目标，水声劈面而过，被砸中的人先觉肩头一沉，晃了一晃。",
                TechniqueId.Ranged, "sprite_258", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDeluge", "WaterCurrent", 0x214460,
                2.25f, 1.8f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 天瀑·钉足：砸落的急水在脚边炸开，乱流缠住脚踝，被钉住的人一时挪不开步，耳边尽是水声轰鸣。
            new TechniqueRow(
                "tq_tianpu_dingzu", "天瀑·钉足", "Sky Fall: Nailed Feet",
                "砸落的急水在脚边炸开，乱流缠住脚踝，被钉住的人一时挪不开步，耳边尽是水声轰鸣。",
                TechniqueId.Hex, "sprite_258", 7, 6,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterCurrent", 0x214460,
                2.2f, 2.0f, 2.8f,
                "stunned", 2.5f, 7.0f),

            // 护体技 · 天瀑·帘膜：倒悬的水幕在身侧折出一层帘膜，膜面水势急促，斜里打来的力道先被这层急水兜住。
            new TechniqueRow(
                "tq_tianpu_lianmo", "天瀑·帘膜", "Sky Fall: Curtain Film",
                "倒悬的水幕在身侧折出一层帘膜，膜面水势急促，斜里打来的力道先被这层急水兜住。",
                TechniqueId.Boon, "sprite_258", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDeluge", "WaterCurrent", 0x214460,
                2.2f, 1.7f, 3.2f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 天瀑·穿流：顺着砸落的水势穿流而出，人影在乱流里斜斜错开，落步处只溅起一串水花。
            new TechniqueRow(
                "tq_tianpu_chuanliu", "天瀑·穿流", "Sky Fall: Through the Flow",
                "顺着砸落的水势穿流而出，人影在乱流里斜斜错开，落步处只溅起一串水花。",
                TechniqueId.Mobility, "sprite_258", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterCurrent", 0x214460,
                2.2f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 天瀑·碎涌：整道水幕落地炸开，碎涌带着急劲向四面卷去，被卷中的人先被砸得一懵，半晌回不过神。
            new TechniqueRow(
                "tq_tianpu_suiyong", "天瀑·碎涌", "Sky Fall: Shattering Surge",
                "整道水幕落地炸开，碎涌带着急劲向四面卷去，被卷中的人先被砸得一懵，半晌回不过神。",
                TechniqueId.Melee, "sprite_258", 8, 6,
                AbilityCostKind.Blood, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterCurrent", 0x214460,
                2.65f, 2.8f, 2.8f,
                "stunned", 2.5f, 12.0f),

            // 普攻起手 · 渊爆·裂口：渊底裂开一道细缝，炸出的劲气贴着一线深水顶向目标，缝意过处，对方被震得胸口一闷。
            new TechniqueRow(
                "tq_yuanbao_liekou", "渊爆·裂口", "Abyss Burst: Rift",
                "渊底裂开一道细缝，炸出的劲气贴着一线深水顶向目标，缝意过处，对方被震得胸口一闷。",
                TechniqueId.Ranged, "sprite_259", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterVoidsea", "WaterAbyss", 0x151B2E,
                2.35f, 1.8f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 渊爆·震身：炸出的沉劲贴着对方反复震撞，护身的水膜一层层发颤，被震中的人浑身发麻，一时提不上劲。
            new TechniqueRow(
                "tq_yuanbao_zhenshen", "渊爆·震身", "Abyss Burst: Shock Body",
                "炸出的沉劲贴着对方反复震撞，护身的水膜一层层发颤，被震中的人浑身发麻，一时提不上劲。",
                TechniqueId.Hex, "sprite_259", 8, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterVoidsea", "WaterAbyss", 0x151B2E,
                2.3f, 2.0f, 2.8f,
                "stunned", 2.5f, 7.0f),

            // 护体技 · 渊爆·爆膜：炸出的劲气收在身周，拢成一层发暗的水膜，膜面绷得很紧，替人兜住爆震的余波。
            new TechniqueRow(
                "tq_yuanbao_baomo", "渊爆·爆膜", "Abyss Burst: Burst Film",
                "炸出的劲气收在身周，拢成一层发暗的水膜，膜面绷得很紧，替人兜住爆震的余波。",
                TechniqueId.Boon, "sprite_259", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterAbyss", 0x151B2E,
                2.3f, 1.7f, 3.2f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 渊爆·掠影：借着爆起的劲气掠身而出，人影在震浪里斜斜错开，落步时裂口在身后缓缓合拢。
            new TechniqueRow(
                "tq_yuanbao_lueying", "渊爆·掠影", "Abyss Burst: Skimming Shadow",
                "借着爆起的劲气掠身而出，人影在震浪里斜斜错开，落步时裂口在身后缓缓合拢。",
                TechniqueId.Mobility, "sprite_259", 9, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterAbyss", 0x151B2E,
                2.3f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 渊爆·横扫：裂口整片炸开，深蓝水浪夹着重压横扫而出，被扫中的人先觉胸口一闷，护身膜应声碎裂，人也被掀得退开。
            new TechniqueRow(
                "tq_yuanbao_hengsao", "渊爆·横扫", "Abyss Burst: Sweep",
                "裂口整片炸开，深蓝水浪夹着重压横扫而出，被扫中的人先觉胸口一闷，护身膜应声碎裂，人也被掀得退开。",
                TechniqueId.Melee, "sprite_259", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterAbyss", 0x151B2E,
                2.7f, 3.0f, 2.8f,
                "stunned", 3.0f, 12.0f, 30f),

            // 普攻起手 · 冥河·凉流：暗河一线贴着地皮凉流而过，水意擦过衣摆，沾到的人先觉一阵透骨的凉，脚下跟着沉了半分。
            new TechniqueRow(
                "tq_minghe_liangliu", "冥河·凉流", "Styx: Chill Current",
                "暗河一线贴着地皮凉流而过，水意擦过衣摆，沾到的人先觉一阵透骨的凉，脚下跟着沉了半分。",
                TechniqueId.Ranged, "sprite_260", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterUndertow", "WaterVoidsea", 0x1A384E,
                2.15f, 1.7f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 冥河·沉足：河水漫上对方脚踝，凉意顺着小腿往上爬，被浸住的人步子发沉，热意被凉水一寸寸收走。
            new TechniqueRow(
                "tq_minghe_chenzu", "冥河·沉足", "Styx: Sinking Feet",
                "河水漫上对方脚踝，凉意顺着小腿往上爬，被浸住的人步子发沉，热意被凉水一寸寸收走。",
                TechniqueId.Hex, "sprite_260", 6, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterVoidsea", 0x1A384E,
                2.1f, 1.9f, 2.8f,
                "slow", 3.0f, 7.0f),

            // 护体技 · 冥河·水衣：暗河的凉水翻卷上身，拢成一件贴肉的水衣，衣面泛着冷光，替人兜住斜里撞来的力道。
            new TechniqueRow(
                "tq_minghe_shuiyi", "冥河·水衣", "Styx: Water Garment",
                "暗河的凉水翻卷上身，拢成一件贴肉的水衣，衣面泛着冷光，替人兜住斜里撞来的力道。",
                TechniqueId.Boon, "sprite_260", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterVoidsea", 0x1A384E,
                2.1f, 1.6f, 3.2f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 冥河·渡影：踏着暗河水面掠身而过，人影贴着凉流错开，河面在身后留下一道转瞬即合的痕。
            new TechniqueRow(
                "tq_minghe_duying", "冥河·渡影", "Styx: Crossing Shadow",
                "踏着暗河水面掠身而过，人影贴着凉流错开，河面在身后留下一道转瞬即合的痕。",
                TechniqueId.Mobility, "sprite_260", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterVoidsea", 0x1A384E,
                2.1f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 冥河·归泓：暗河在身前聚成一脉深泓，凉流夹着重意向前推去，被推中的人浑身发冷，被这股河意一并往深处带。
            new TechniqueRow(
                "tq_minghe_guihong", "冥河·归泓", "Styx: Homeward Deep",
                "暗河在身前聚成一脉深泓，凉流夹着重意向前推去，被推中的人浑身发冷，被这股河意一并往深处带。",
                TechniqueId.Melee, "sprite_260", 7, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterUndertow", "WaterVoidsea", 0x1A384E,
                2.55f, 2.6f, 2.8f,
                "slow", 2.5f, 12.0f),

            // 普攻起手 · 忘川·雾漫：河雾一缕漫向目标，雾意擦过额头，沾上的人先觉念头钝了一分，眼前旧事淡了一层。
            new TechniqueRow(
                "tq_wangchuan_wuman", "忘川·雾漫", "Forgetting River: Mist Welling",
                "河雾一缕漫向目标，雾意擦过额头，沾上的人先觉念头钝了一分，眼前旧事淡了一层。",
                TechniqueId.Ranged, "sprite_261", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Beam,
                "WaterMist", "WaterUndertow", 0x203A52,
                2.25f, 1.7f, 1.7f,
                "weakened", 2.0f, 4.0f),

            // 控制技 · 忘川·洗念：雾水缠上对方心神，旧事被川水一桩桩泡散，被缠中的人反应变慢，护身的劲也跟着松了一分。
            new TechniqueRow(
                "tq_wangchuan_xinian", "忘川·洗念", "Forgetting River: Wash Thought",
                "雾水缠上对方心神，旧事被川水一桩桩泡散，被缠中的人反应变慢，护身的劲也跟着松了一分。",
                TechniqueId.Hex, "sprite_261", 7, 6,
                AbilityCostKind.Memory, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterMist", "WaterUndertow", 0x203A52,
                2.2f, 1.9f, 2.8f,
                "weakened", 3.0f, 7.0f),

            // 护体技 · 忘川·川护：河面浮起的薄雾拢在身周，结成一层水色护膜，膜面凉而不寒，替人兜住外来的冲撞。
            new TechniqueRow(
                "tq_wangchuan_chuanhu", "忘川·川护", "Forgetting River: River Ward",
                "河面浮起的薄雾拢在身周，结成一层水色护膜，膜面凉而不寒，替人兜住外来的冲撞。",
                TechniqueId.Boon, "sprite_261", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterUndertow", 0x203A52,
                2.2f, 1.6f, 3.2f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 忘川·随流：顺着川雾的流意斜身掠出，人影在雾里淡淡错开，落步处雾气慢慢合拢。
            new TechniqueRow(
                "tq_wangchuan_suiliu", "忘川·随流", "Forgetting River: Drift With Flow",
                "顺着川雾的流意斜身掠出，人影在雾里淡淡错开，落步处雾气慢慢合拢。",
                TechniqueId.Mobility, "sprite_261", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterMist", "WaterUndertow", 0x203A52,
                2.2f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 忘川·散忆：川水整片漫开，雾意裹着凉意压向四周，被雾裹住的人念头发钝，连护身的本能都淡了一层。
            new TechniqueRow(
                "tq_wangchuan_sanyi", "忘川·散忆", "Forgetting River: Fading Memory",
                "川水整片漫开，雾意裹着凉意压向四周，被雾裹住的人念头发钝，连护身的本能都淡了一层。",
                TechniqueId.Melee, "sprite_261", 8, 6,
                AbilityCostKind.Memory, 0.06f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterUndertow", 0x203A52,
                2.65f, 2.6f, 2.8f,
                "weakened", 3.0f, 12.0f),

            // 普攻起手 · 黄泉·浊涌：地底浊泉涌起一线，暗水贴着泉意顶向目标，水色发沉，沾上的人先觉一阵归处的凉。
            new TechniqueRow(
                "tq_huangquan_zhuyong", "黄泉·浊涌", "Underworld Spring: Turbid Well",
                "地底浊泉涌起一线，暗水贴着泉意顶向目标，水色发沉，沾上的人先觉一阵归处的凉。",
                TechniqueId.Ranged, "sprite_262", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterAbyss", "WaterVoidsea", 0x16263A,
                2.35f, 1.7f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 黄泉·封肢：泉意缠上对方四肢，凉意把关节一寸寸封僵，被封住的人动作变慢，手臂抬到一半便僵住。
            new TechniqueRow(
                "tq_huangquan_fengzhi", "黄泉·封肢", "Underworld Spring: Sealed Limb",
                "泉意缠上对方四肢，凉意把关节一寸寸封僵，被封住的人动作变慢，手臂抬到一半便僵住。",
                TechniqueId.Hex, "sprite_262", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterVoidsea", 0x16263A,
                2.3f, 1.9f, 2.8f,
                "frozen", 2.5f, 7.0f),

            // 护体技 · 黄泉·暗膜：浊泉的凉水翻上身，拢成一层发暗的水膜，膜面沉而不响，替人兜住地底泉意之外的冲撞。
            new TechniqueRow(
                "tq_huangquan_anmo", "黄泉·暗膜", "Underworld Spring: Dark Film",
                "浊泉的凉水翻上身，拢成一层发暗的水膜，膜面沉而不响，替人兜住地底泉意之外的冲撞。",
                TechniqueId.Boon, "sprite_262", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterVoidsea", 0x16263A,
                2.3f, 1.6f, 3.2f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 黄泉·潜踪：踏着泉边的凉意潜身错开，人影在暗水里淡淡隐去，落步处泉痕缓缓收平。
            new TechniqueRow(
                "tq_huangquan_qianzong", "黄泉·潜踪", "Underworld Spring: Hidden Trace",
                "踏着泉边的凉意潜身错开，人影在暗水里淡淡隐去，落步处泉痕缓缓收平。",
                TechniqueId.Mobility, "sprite_262", 9, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterVoidsea", 0x16263A,
                2.3f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 黄泉·归深：浊泉在身前聚成一脉深泓，泉意带着归处的凉整片压下，被压住的人先是动作变慢，继而僵在原地。
            new TechniqueRow(
                "tq_huangquan_guishen", "黄泉·归深", "Underworld Spring: Deep Return",
                "浊泉在身前聚成一脉深泓，泉意带着归处的凉整片压下，被压住的人先是动作变慢，继而僵在原地。",
                TechniqueId.Melee, "sprite_262", 9, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterVoidsea", 0x16263A,
                2.7f, 2.8f, 2.8f,
                "frozen", 3.0f, 12.0f),

            // 普攻起手 · 原水·初滴：指腹凝出一颗素净水珠直射目标，砸在衣上只溅开一点凉，沾湿之处脚步先慢半步。
            new TechniqueRow(
                "tq_yuanshui_chudi", "原水·初滴", "Primordial Water: First Drop",
                "指腹凝出一颗素净水珠直射目标，砸在衣上只溅开一点凉，沾湿之处脚步先慢半步。",
                TechniqueId.Ranged, "sprite_263", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterRipple", 0x8FC9DC,
                0.8f, 1.3f, 1.4f,
                "slowness", 2.0f, 4.0f),

            // 护体技 · 原水·润痕：水珠在掌心化开，贴着伤处慢慢浸透，清凉顺着筋络散开，替人兜住一点皮肉与精气。
            new TechniqueRow(
                "tq_yuanshui_runhen", "原水·润痕", "Primordial Water: Moist Mark",
                "水珠在掌心化开，贴着伤处慢慢浸透，清凉顺着筋络散开，替人兜住一点皮肉与精气。",
                TechniqueId.Boon, "sprite_263", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterDew", "WaterRipple", 0xA9DCEB,
                0.85f, 1.4f, 2.2f,
                "shield", 2.5f, 8.0f),

            // 变化技 · 原水·洇脉：一线湿意贴上目标经脉，顺着骨缝往里渗，对方气力被泡得软了一线，出手都发沉。
            new TechniqueRow(
                "tq_yuanshui_yinmai", "原水·洇脉", "Primordial Water: Seep Vein",
                "一线湿意贴上目标经脉，顺着骨缝往里渗，对方气力被泡得软了一线，出手都发沉。",
                TechniqueId.Hex, "sprite_263", 2, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDew", "WaterRipple", 0x75B1C8,
                0.9f, 1.5f, 2.0f,
                "weakened", 2.5f, 7.0f),

            // 身法技 · 原水·滑步：脚下原水一滑，人贴着水势让出去半步，来招擦着衣襟落空，身形落得又轻又稳。
            new TechniqueRow(
                "tq_yuanshui_huabu", "原水·滑步", "Primordial Water: Slide Step",
                "脚下原水一滑，人贴着水势让出去半步，来招擦着衣襟落空，身形落得又轻又稳。",
                TechniqueId.Mobility, "sprite_263", 2, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterDew", "WaterRipple", 0x9CD6DC,
                0.7f, 1.8f, 1.2f,
                "dodge", 1.5f, 6.0f),
        };
    }
}
