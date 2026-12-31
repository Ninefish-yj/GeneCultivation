namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 10 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows029
    {
        internal static readonly TechniqueRow[] All =
        {
            // 特征技 · 原水·聚形：原水在身前聚拢成形，凝成一道薄薄的水影护住左右，承用者借这道影缓住一击。
            new TechniqueRow(
                "tq_yuanshui_juxing", "原水·聚形", "Primordial Water: Gather Shape",
                "原水在身前聚拢成形，凝成一道薄薄的水影护住左右，承用者借这道影缓住一击。",
                TechniqueId.Summon, "sprite_263", 3, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterDew", "WaterRipple", 0x61AEBE,
                1.0f, 2.0f, 3.0f,
                "shield", 3.0f, 10.0f),

            // 普攻起手 · 万川·分缕：一道水分作几缕细流先后射出，沾到目标衣上便贴住不放，几道流痕同时拖慢脚步。
            new TechniqueRow(
                "tq_wanchuan_fenlv", "万川·分缕", "Myriad Streams: Split Thread",
                "一道水分作几缕细流先后射出，沾到目标衣上便贴住不放，几道流痕同时拖慢脚步。",
                TechniqueId.Ranged, "sprite_264", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterCurrent", 0x7CC4D0,
                0.9f, 1.5f, 1.5f,
                "slowness", 2.5f, 4.0f),

            // 变化技 · 万川·穿缝：细流专找缝隙钻，顺着甲片接缝与护势空处游走，被缠上的人甲缝发涩，力气也松了一线。
            new TechniqueRow(
                "tq_wanchuan_chuanfeng", "万川·穿缝", "Myriad Streams: Seam Pierce",
                "细流专找缝隙钻，顺着甲片接缝与护势空处游走，被缠上的人甲缝发涩，力气也松了一线。",
                TechniqueId.Hex, "sprite_264", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "WaterStream", "WaterCurrent", 0x5E97B0,
                1.0f, 1.8f, 2.0f,
                "weakened", 3.0f, 7.0f),

            // 控制技 · 万川·汇足：几道流同时往目标脚踝处汇拢，水势贴着地面缠紧，对方落脚发黏，一步迈出去都收得慢。
            new TechniqueRow(
                "tq_wanchuan_huizu", "万川·汇足", "Myriad Streams: Converge Feet",
                "几道流同时往目标脚踝处汇拢，水势贴着地面缠紧，对方落脚发黏，一步迈出去都收得慢。",
                TechniqueId.Melee, "sprite_264", 3, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Attach,
                "WaterStream", "WaterCurrent", 0x4E7E96,
                1.05f, 1.6f, 1.8f,
                "slow", 3.0f, 6.0f),

            // 身法技 · 万川·绕身：细流贴着承用者身周绕出一圈缓流，来招入水便被带偏，人顺着流势错到另一侧，卸开来力。
            new TechniqueRow(
                "tq_wanchuan_raoshen", "万川·绕身", "Myriad Streams: Circle Body",
                "细流贴着承用者身周绕出一圈缓流，来招入水便被带偏，人顺着流势错到另一侧，卸开来力。",
                TechniqueId.Mobility, "sprite_264", 3, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterCurrent", 0x8FC9DC,
                0.8f, 2.0f, 1.4f,
                "dodge", 1.8f, 6.0f),

            // 特征技 · 万川·归汊：地面细流四散成几条汊道，一齐朝中心围拢，道上留着湿滑水痕，踏入之人步履都被延缓。
            new TechniqueRow(
                "tq_wanchuan_guicha", "万川·归汊", "Myriad Streams: Branch Fork",
                "地面细流四散成几条汊道，一齐朝中心围拢，道上留着湿滑水痕，踏入之人步履都被延缓。",
                TechniqueId.Summon, "sprite_264", 4, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterStream", "WaterCurrent", 0x436373,
                1.15f, 2.4f, 3.2f,
                "slowness", 3.5f, 10.0f),

            // 普攻起手 · 归海·赴流：一股沉流自前方推涌而出，贴着地面漫到目标脚边，被流头撞中的人先退半步，步履跟着发沉。
            new TechniqueRow(
                "tq_guihai_fuliu", "归海·赴流", "Sea Return: Pressing Current",
                "一股沉流自前方推涌而出，贴着地面漫到目标脚边，被流头撞中的人先退半步，步履跟着发沉。",
                TechniqueId.Ranged, "sprite_265", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterTide", "WaterUndertow", 0x567290,
                1.05f, 1.8f, 1.6f,
                "slowness", 2.5f, 4.0f),

            // 控制技 · 归海·拽底：水下一股暗劲从脚底往上拽，像要把人拖回深处；被缠实的人脚下生根，挣不开这股朝下的沉力。
            new TechniqueRow(
                "tq_guihai_zhuadi", "归海·拽底", "Sea Return: Under Drag",
                "水下一股暗劲从脚底往上拽，像要把人拖回深处；被缠实的人脚下生根，挣不开这股朝下的沉力。",
                TechniqueId.Hex, "sprite_265", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterTide", "WaterUndertow", 0x3D4966,
                1.15f, 2.2f, 2.4f,
                "ds_rooted", 3.0f, 8.0f),

            // 变化技 · 归海·沉步：承用者踏水前压，一记沉劲贴身送出，对方护势被水压得一松，连着身上气力都软了一线。
            new TechniqueRow(
                "tq_guihai_chenbu", "归海·沉步", "Sea Return: Heavy Step",
                "承用者踏水前压，一记沉劲贴身送出，对方护势被水压得一松，连着身上气力都软了一线。",
                TechniqueId.Melee, "sprite_265", 4, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Slash,
                "WaterTide", "WaterUndertow", 0x4A5F84,
                1.2f, 1.7f, 2.0f,
                "weakened", 3.0f, 6.0f),

            // 护体技 · 归海·纳身：四面来流先绕回自身，在身前叠成一层纳水压膜，承压之下伤势缓住，人也借着这股沉劲站稳。
            new TechniqueRow(
                "tq_guihai_nashen", "归海·纳身", "Sea Return: Hold Self",
                "四面来流先绕回自身，在身前叠成一层纳水压膜，承压之下伤势缓住，人也借着这股沉劲站稳。",
                TechniqueId.Boon, "sprite_265", 4, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterTide", "WaterUndertow", 0x6E8CA4,
                1.05f, 1.8f, 2.6f,
                "shield", 3.0f, 9.0f),

            // 特征技 · 归海·合浦：落处四面之水同时往中心合流，围出一片沉压水域，域内之人被合流之势压得难以脱身。
            new TechniqueRow(
                "tq_guihai_hepu", "归海·合浦", "Sea Return: Estuary",
                "落处四面之水同时往中心合流，围出一片沉压水域，域内之人被合流之势压得难以脱身。",
                TechniqueId.Summon, "sprite_265", 5, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterTide", "WaterUndertow", 0x2C3856,
                1.3f, 2.8f, 3.5f,
                "slow", 3.5f, 11.0f),

            // 护体技 · 造化水·润枯：水雾罩向自身，干裂处先得一层润意，血气与皮肉被这股造化水缓缓兜住，伤势随之缓转。
            new TechniqueRow(
                "tq_zaohuashui_runku", "造化水·润枯", "Creative Water: Quench Dry",
                "水雾罩向自身，干裂处先得一层润意，血气与皮肉被这股造化水缓缓兜住，伤势随之缓转。",
                TechniqueId.Boon, "sprite_266", 4, 4,
                AbilityCostKind.Memory, 0.02f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterMist", "WaterDew", 0xA6C0D2,
                1.15f, 1.8f, 2.6f,
                "shield", 3.0f, 8.0f),

            // 变化技 · 造化水·成形：一捧水在目标身上贴出一层虚形，替对方卸去几分护势，虚形所压之处气力发虚，出招也慢了一线。
            new TechniqueRow(
                "tq_zaohuashui_chengxing", "造化水·成形", "Creative Water: Take Form",
                "一捧水在目标身上贴出一层虚形，替对方卸去几分护势，虚形所压之处气力发虚，出招也慢了一线。",
                TechniqueId.Hex, "sprite_266", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Utility, AbilityFxPattern.Attach,
                "WaterMist", "WaterDew", 0x89A6BC,
                1.2f, 2.0f, 2.2f,
                "weakened", 3.0f, 7.0f),

            // 护体技 · 造化水·毓甲：造化水在身周育出一层温润水甲，甲膜贴着筋骨生长，承用者承压之时，水甲先替人受下一记。
            new TechniqueRow(
                "tq_zaohuashui_yujia", "造化水·毓甲", "Creative Water: Nurture Armor",
                "造化水在身周育出一层温润水甲，甲膜贴着筋骨生长，承用者承压之时，水甲先替人受下一记。",
                TechniqueId.Boon, "sprite_266", 5, 4,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterDew", 0x7591AC,
                1.3f, 1.9f, 3.0f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 造化水·引生：脚下湿气生出一线生机，承用者借这股润意滑开半步，身形贴着来招的空处落下，避开正面冲击。
            new TechniqueRow(
                "tq_zaohuashui_yinsheng", "造化水·引生", "Creative Water: Guided Step",
                "脚下湿气生出一线生机，承用者借这股润意滑开半步，身形贴着来招的空处落下，避开正面冲击。",
                TechniqueId.Mobility, "sprite_266", 5, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterMist", "WaterDew", 0x90AAC2,
                1.0f, 2.2f, 1.4f,
                "dodge", 1.8f, 6.0f),

            // 特征技 · 造化水·孕灵：水在落处孕出一道灵动水影，影随承用者心意往来，替其在阵中牵流缠绊，护持左右两路。
            new TechniqueRow(
                "tq_zaohuashui_yuling", "造化水·孕灵", "Creative Water: Nurture Spirit",
                "水在落处孕出一道灵动水影，影随承用者心意往来，替其在阵中牵流缠绊，护持左右两路。",
                TechniqueId.Summon, "sprite_266", 6, 4,
                AbilityCostKind.Emotion, 0.03f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterMist", "WaterDew", 0x5C7898,
                1.4f, 2.6f, 3.8f,
                "slowness", 3.0f, 11.0f),

            // 普攻起手 · 先天水·古线：一线暗色先天水贯射而出，又细又沉，沾到目标便沁入一层古寒，皮肉发僵，动作跟着冻慢下来。
            new TechniqueRow(
                "tq_xiantian_guxian", "先天水·古线", "Innate Water: Ancient Line",
                "一线暗色先天水贯射而出，又细又沉，沾到目标便沁入一层古寒，皮肉发僵，动作跟着冻慢下来。",
                TechniqueId.Ranged, "sprite_267", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterAbyss", "WaterVoidsea", 0x3A4462,
                1.4f, 2.0f, 1.8f,
                "frozen", 3.0f, 5.0f),

            // 变化技 · 先天水·蚀骨：古寒顺着骨缝往里渗，一线蚀意缠在目标身上不散，对方筋骨被泡得发软，气力一丝一丝退下去。
            new TechniqueRow(
                "tq_xiantian_shigu", "先天水·蚀骨", "Innate Water: Bone Erode",
                "古寒顺着骨缝往里渗，一线蚀意缠在目标身上不散，对方筋骨被泡得发软，气力一丝一丝退下去。",
                TechniqueId.Hex, "sprite_267", 5, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterVoidsea", 0x2A3552,
                1.5f, 1.8f, 3.0f,
                "weakened", 3.5f, 8.0f),

            // 控制技 · 先天水·封窍：先天水在目标四周结成一道古寒水络，把身形与气力一并封滞；被封住的人欲挣难脱，脚下像冻在了原地。
            new TechniqueRow(
                "tq_xiantian_fengqiao", "先天水·封窍", "Innate Water: Seal Sense",
                "先天水在目标四周结成一道古寒水络，把身形与气力一并封滞；被封住的人欲挣难脱，脚下像冻在了原地。",
                TechniqueId.Hex, "sprite_267", 6, 5,
                AbilityCostKind.Soul, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterVoidsea", 0x1E2740,
                1.45f, 2.0f, 2.6f,
                "ds_rooted", 3.0f, 9.0f),

            // 护体技 · 先天水·古膜：一层古寒水膜覆上周身，膜色暗沉不透光，承压之时古膜先冷硬起来，替人把来袭之力卸去几分。
            new TechniqueRow(
                "tq_xiantian_gumo", "先天水·古膜", "Innate Water: Ancient Film",
                "一层古寒水膜覆上周身，膜色暗沉不透光，承压之时古膜先冷硬起来，替人把来袭之力卸去几分。",
                TechniqueId.Boon, "sprite_267", 6, 5,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterVoidsea", 0x475A7C,
                1.35f, 1.9f, 3.2f,
                "shield", 3.5f, 9.0f),

            // 特征技 · 先天水·初茫：落处浮起一片初茫暗水，像天地未判时的那团浑湿，茫中水影往来，踏入者只觉古寒从四面漫上来。
            new TechniqueRow(
                "tq_xiantian_chumang", "先天水·初茫", "Innate Water: First Dimness",
                "落处浮起一片初茫暗水，像天地未判时的那团浑湿，茫中水影往来，踏入者只觉古寒从四面漫上来。",
                TechniqueId.Summon, "sprite_267", 7, 5,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterAbyss", "WaterVoidsea", 0x151B2E,
                1.6f, 3.0f, 4.0f,
                "frozen", 3.0f, 12.0f),

            // 普攻起手 · 万象流·赋刃：一股水在掌缘凝成水刃，顺势贴锋扫出，刃过之处护势被划开一道口子，对方接刃的手也发沉。
            new TechniqueRow(
                "tq_wanxiangliu_furen", "万象流·赋刃", "All-Form Flow: Blade Form",
                "一股水在掌缘凝成水刃，顺势贴锋扫出，刃过之处护势被划开一道口子，对方接刃的手也发沉。",
                TechniqueId.Melee, "sprite_268", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterCurrent", "WaterStream", 0x475A7C,
                1.6f, 1.9f, 1.6f,
                "weakened", 3.0f, 5.0f),

            // 控制技 · 万象流·缠索：水流折成几圈柔索缠向目标，索身贴甲游走，一圈圈把身形绊住，被缠之人移步与出招都迟了半拍。
            new TechniqueRow(
                "tq_wanxiangliu_suosuo", "万象流·缠索", "All-Form Flow: Cord Bind",
                "水流折成几圈柔索缠向目标，索身贴甲游走，一圈圈把身形绊住，被缠之人移步与出招都迟了半拍。",
                TechniqueId.Hex, "sprite_268", 6, 6,
                AbilityCostKind.Emotion, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterCurrent", "WaterStream", 0x3A4462,
                1.65f, 2.4f, 2.8f,
                "ds_rooted", 3.0f, 8.0f),

            // 护体技 · 万象流·叠墙：身前水流立起一堵薄墙，墙后叠着第二层水幕，来袭之力撞上墙面先被卸偏，墙身随来势晃而不散。
            new TechniqueRow(
                "tq_wanxiangliu_dieqiang", "万象流·叠墙", "All-Form Flow: Stack Wall",
                "身前水流立起一堵薄墙，墙后叠着第二层水幕，来袭之力撞上墙面先被卸偏，墙身随来势晃而不散。",
                TechniqueId.Boon, "sprite_268", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterStream", 0x567290,
                1.5f, 2.6f, 3.0f,
                "shield", 3.5f, 9.0f),

            // 身法技 · 万象流·幻形：承用者身形化作一道流影错开，原地只留一层水皮，真身已换到侧路，来招扑空之际，水皮也跟着散掉。
            new TechniqueRow(
                "tq_wanxiangliu_huanshen", "万象流·幻形", "All-Form Flow: Phantom Shift",
                "承用者身形化作一道流影错开，原地只留一层水皮，真身已换到侧路，来招扑空之际，水皮也跟着散掉。",
                TechniqueId.Mobility, "sprite_268", 7, 6,
                AbilityCostKind.Sense, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterStream", 0x6E8CA4,
                1.3f, 2.4f, 1.5f,
                "dodge", 1.8f, 7.0f),

            // 特征技 · 万象流·百状：落处一股水分出百种小形，刃索墙影轮番在阵中现形，踏入者防势被各式水形一层层拆解，步履渐滞。
            new TechniqueRow(
                "tq_wanxiangliu_baizhuang", "万象流·百状", "All-Form Flow: Hundred Forms",
                "落处一股水分出百种小形，刃索墙影轮番在阵中现形，踏入者防势被各式水形一层层拆解，步履渐滞。",
                TechniqueId.Summon, "sprite_268", 8, 6,
                AbilityCostKind.Emotion, 0.03f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterCurrent", "WaterStream", 0x2C3856,
                1.8f, 3.2f, 4.0f,
                "slowness", 3.5f, 12.0f),

            // 普攻起手 · 水祖·先声：一声低沉水声自祖影中滚出，声浪贴着水脉压向目标，未近身先被祖威压得脚步一滞，肩背都发沉。
            new TechniqueRow(
                "tq_shuizu_xiansheng", "水祖·先声", "Water Ancestor: First Call",
                "一声低沉水声自祖影中滚出，声浪贴着水脉压向目标，未近身先被祖威压得脚步一滞，肩背都发沉。",
                TechniqueId.Ranged, "sprite_269", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterAbyss", 0x2C3856,
                1.8f, 2.6f, 2.0f,
                "slowness", 3.0f, 5.0f),

            // 控制技 · 水祖·镇脉：一道祖水压住目标周身水脉，脉络被镇得走不动，对方像被无形的位分压在原地，挣动之间气力愈虚。
            new TechniqueRow(
                "tq_shuizu_zhenmai", "水祖·镇脉", "Water Ancestor: Still Vein",
                "一道祖水压住目标周身水脉，脉络被镇得走不动，对方像被无形的位分压在原地，挣动之间气力愈虚。",
                TechniqueId.Hex, "sprite_269", 7, 6,
                AbilityCostKind.Lifespan, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterVoidsea", "WaterAbyss", 0x202945,
                1.85f, 3.0f, 3.0f,
                "ds_rooted", 3.5f, 9.0f),

            // 护体技 · 水祖·荫身：祖影垂下一道荫水护在身后，水荫宽厚沉沉，承用者居于荫下，来袭之力先被这层祖荫挡去大半。
            new TechniqueRow(
                "tq_shuizu_yinshen", "水祖·荫身", "Water Ancestor: Shadow Guard",
                "祖影垂下一道荫水护在身后，水荫宽厚沉沉，承用者居于荫下，来袭之力先被这层祖荫挡去大半。",
                TechniqueId.Boon, "sprite_269", 8, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterAbyss", 0x3D4966,
                1.7f, 2.4f, 3.4f,
                "shield", 4.0f, 10.0f),

            // 身法技 · 水祖·溯流：承用者顺着众水来路倒溯半步，身形沿水脉退到侧后，来招扑空时，身后祖影随同步点收拢。
            new TechniqueRow(
                "tq_shuizu_suliu", "水祖·溯流", "Water Ancestor: Trace Back",
                "承用者顺着众水来路倒溯半步，身形沿水脉退到侧后，来招扑空时，身后祖影随同步点收拢。",
                TechniqueId.Mobility, "sprite_269", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterAbyss", 0x4A5F84,
                1.5f, 2.8f, 1.6f,
                "dodge", 1.8f, 7.0f),

            // 特征技 · 水祖·百流朝：近处众水齐齐朝祖影方向汇流，一片伏拜水势压向落处，踏入者被百川同声的沉势裹住，筋骨与步履一起被压软。
            new TechniqueRow(
                "tq_shuizu_bailiuzhao", "水祖·百流朝", "Water Ancestor: Hundred Streams Bow",
                "近处众水齐齐朝祖影方向汇流，一片伏拜水势压向落处，踏入者被百川同声的沉势裹住，筋骨与步履一起被压软。",
                TechniqueId.Summon, "sprite_269", 9, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterVoidsea", "WaterAbyss", 0x161C33,
                2.0f, 3.8f, 4.2f,
                "weakened", 4.0f, 13.0f),

            // 普攻起手 · 源海·层潮：一层接一层的暗潮自海面推涌而来，潮头叠着潮头拍到目标身前，被压中的人先退数步，步履随之沉重。
            new TechniqueRow(
                "tq_yuanhai_cengchao", "源海·层潮", "Sea of Origin: Layered Tide",
                "一层接一层的暗潮自海面推涌而来，潮头叠着潮头拍到目标身前，被压中的人先退数步，步履随之沉重。",
                TechniqueId.Ranged, "sprite_270", 8, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterVoidsea", 0x1E2740,
                2.0f, 3.0f, 2.2f,
                "slowness", 3.5f, 5.0f),

            // 变化技 · 源海·无底：目标脚下海水旋成一个无底暗涡，涡心往下沉坠，被卷入者气力被涡底沉劲一丝丝抽走，身上护势也松脱。
            new TechniqueRow(
                "tq_yuanhai_wudi", "源海·无底", "Sea of Origin: Bottomless",
                "目标脚下海水旋成一个无底暗涡，涡心往下沉坠，被卷入者气力被涡底沉劲一丝丝抽走，身上护势也松脱。",
                TechniqueId.Hex, "sprite_270", 8, 6,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterVoidsea", 0x151B2E,
                2.05f, 3.4f, 3.2f,
                "weakened", 3.5f, 9.0f),

            // 控制技 · 源海·潜压：承用者踏水逼近，一记海底沉劲贴身送出，水压透过护势压到筋骨上，对方被震得脚步黏地，出手都慢了一线。
            new TechniqueRow(
                "tq_yuanhai_qinya", "源海·潜压", "Sea of Origin: Hidden Pressure",
                "承用者踏水逼近，一记海底沉劲贴身送出，水压透过护势压到筋骨上，对方被震得脚步黏地，出手都慢了一线。",
                TechniqueId.Melee, "sprite_270", 9, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterVoidsea", 0x2A3552,
                2.1f, 2.6f, 2.4f,
                "slow", 3.0f, 6.0f),

            // 护体技 · 源海·泊身：周身被一层深海静水泊住，静水厚重不晃，承压之时海膜先沉一沉，把来袭之力含在水深处，人随之稳住。
            new TechniqueRow(
                "tq_yuanhai_boshen", "源海·泊身", "Sea of Origin: Moor Self",
                "周身被一层深海静水泊住，静水厚重不晃，承压之时海膜先沉一沉，把来袭之力含在水深处，人随之稳住。",
                TechniqueId.Boon, "sprite_270", 9, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDeluge", "WaterVoidsea", 0x3A4462,
                1.9f, 2.6f, 3.6f,
                "shield", 4.0f, 10.0f),

            // 特征技 · 源海·纳流：落处海面张开一片纳流之域，四方来水尽数纳入域中，域内沉寒漫上来，踏入者被海床般的重压裹得难以前行。
            new TechniqueRow(
                "tq_yuanhai_naliu", "源海·纳流", "Sea of Origin: Receive Streams",
                "落处海面张开一片纳流之域，四方来水尽数纳入域中，域内沉寒漫上来，踏入者被海床般的重压裹得难以前行。",
                TechniqueId.Summon, "sprite_270", 10, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterDeluge", "WaterVoidsea", 0x0C101C,
                2.3f, 4.2f, 4.5f,
                "slow", 4.0f, 13.0f),
        };
    }
}
