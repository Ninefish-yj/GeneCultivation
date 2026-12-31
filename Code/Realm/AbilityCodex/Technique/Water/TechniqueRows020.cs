namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 1 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows020
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 露珠·凝珠：指腹一抹凉意弹出，凝成一颗饱满露珠直射目标，砸在衣上只溅开一点凉，拖慢对方半步。
            new TechniqueRow(
                "tq_luzhu_ningzhu", "露珠·凝珠", "Dewdrop: Bead",
                "指腹一抹凉意弹出，凝成一颗饱满露珠直射目标，砸在衣上只溅开一点凉，拖慢对方半步。",
                TechniqueId.Ranged, "sprite_153", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterRipple", 0x7FC8F2,
                0.45f, 1.2f, 1.4f,
                "slowness", 2.0f, 4.0f),

            // 护体技 · 露珠·润处：露珠在掌心化开，濡湿伤处与唇缝，清凉顺着经脉散开，替人兜住一点精气与皮肉。
            new TechniqueRow(
                "tq_luzhu_runkou", "露珠·润处", "Dewdrop: Quench",
                "露珠在掌心化开，濡湿伤处与唇缝，清凉顺着经脉散开，替人兜住一点精气与皮肉。",
                TechniqueId.Boon, "sprite_153", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterDew", "WaterRipple", 0x8FD0F0,
                0.6f, 1.3f, 2.2f,
                "shield", 2.5f, 8.0f),

            // 普攻起手 · 苔痕·黏屑：指甲刮下一抹湿青苔，弹向对方脚面，苔屑沾住鞋面拖慢脚步，力道只够蹭破一点皮。
            new TechniqueRow(
                "tq_taihen_nianxie", "苔痕·黏屑", "Moss Trace: Sticky Grit",
                "指甲刮下一抹湿青苔，弹向对方脚面，苔屑沾住鞋面拖慢脚步，力道只够蹭破一点皮。",
                TechniqueId.Ranged, "sprite_154", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterMist", 0x75B1C8,
                0.45f, 1.2f, 1.4f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 苔痕·黏步：湿苔贴着地面洇成一片，踩上去的人脚底发滑发黏，抬步费力，片刻之内难以脱身。
            new TechniqueRow(
                "tq_taihen_nianbu", "苔痕·黏步", "Moss Trace: Treading Stick",
                "湿苔贴着地面洇成一片，踩上去的人脚底发滑发黏，抬步费力，片刻之内难以脱身。",
                TechniqueId.Hex, "sprite_154", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterStream", "WaterMist", 0x61AEBE,
                0.55f, 1.6f, 2.5f,
                "slowness", 3.0f, 8.0f),

            // 普攻起手 · 檐滴·坠珠：指端凝起一滴凉水，抬手斜弹出去，水珠坠向对方肩头，凉丝丝砸一下，脚步跟着滞了半拍。
            new TechniqueRow(
                "tq_yandi_zhuizhu", "檐滴·坠珠", "Eave Drip: Falling Bead",
                "指端凝起一滴凉水，抬手斜弹出去，水珠坠向对方肩头，凉丝丝砸一下，脚步跟着滞了半拍。",
                TechniqueId.Ranged, "sprite_155", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterRipple", 0x8FD0F0,
                0.45f, 1.2f, 1.4f,
                "slowness", 1.8f, 4.0f),

            // 特征技 · 檐滴·连垂：数滴水珠循着来路接连坠下，敲在同一处肩背，凉意一点点渗进衣料，皮肉渐渐发软。
            new TechniqueRow(
                "tq_yandi_lianchui", "檐滴·连垂", "Eave Drip: Linked Drop",
                "数滴水珠循着来路接连坠下，敲在同一处肩背，凉意一点点渗进衣料，皮肉渐渐发软。",
                TechniqueId.Hex, "sprite_155", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "WaterDew", "WaterRipple", 0x7FC8F2,
                0.55f, 1.4f, 2.0f,
                null, 0f, 7.0f),

            // 控制技 · 水洼·陷洼：脚前一洼浅水铺开，落足的人踩进水洼，脚底打滑、步子发沉，在洼边来回挣挪不得。
            new TechniqueRow(
                "tq_shuiwa_xianwa", "水洼·陷洼", "Puddle: Sink Hollow",
                "脚前一洼浅水铺开，落足的人踩进水洼，脚底打滑、步子发沉，在洼边来回挣挪不得。",
                TechniqueId.Hex, "sprite_156", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterRipple", "WaterMist", 0x6FB8E8,
                0.55f, 1.8f, 2.5f,
                "slowness", 3.0f, 8.0f),

            // 身法技 · 水洼·滑让：借着脚下一洼浅水滑出半步，身子贴着水面斜开，对方扑空时自己已落在干处，只沾了点凉。
            new TechniqueRow(
                "tq_shuiwa_huace", "水洼·滑让", "Puddle: Slip Aside",
                "借着脚下一洼浅水滑出半步，身子贴着水面斜开，对方扑空时自己已落在干处，只沾了点凉。",
                TechniqueId.Mobility, "sprite_156", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "WaterRipple", "WaterMist", 0x89C6E8,
                0.5f, 1.5f, 1.8f,
                "dodge", 2.0f, 6.0f),

            // 护体技 · 井水·敷井：掌心聚起井底凉气，按在伤处化开一层凉膜，压住伤口的燥热，气息顺下来，皮肉也松了几分。
            new TechniqueRow(
                "tq_jingshui_fujing", "井水·敷井", "Well Water: Cool Lay",
                "掌心聚起井底凉气，按在伤处化开一层凉膜，压住伤口的燥热，气息顺下来，皮肉也松了几分。",
                TechniqueId.Boon, "sprite_157", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterDew", "WaterCurrent", 0x89C6E8,
                0.6f, 1.3f, 2.2f,
                "shield", 2.5f, 8.0f),

            // 普攻起手 · 井水·弹泉：指尖挑一珠井水弹出，水珠砸向对方面门，凉意扑面，叫人睁不开眼，脚下也跟着慢了半拍。
            new TechniqueRow(
                "tq_jingshui_danshui", "井水·弹泉", "Well Water: Spring Flick",
                "指尖挑一珠井水弹出，水珠砸向对方面门，凉意扑面，叫人睁不开眼，脚下也跟着慢了半拍。",
                TechniqueId.Ranged, "sprite_157", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterCurrent", 0x7FC8F2,
                0.45f, 1.2f, 1.4f,
                "slowness", 1.8f, 4.0f),

            // 护体技 · 泡影·圈泡：身周浮起一层透亮薄泡，泡壁贴着皮肉转，替人挡下擦来的一两下，泡光一晃，人便觉出那层凉。
            new TechniqueRow(
                "tq_paoying_quanpao", "泡影·圈泡", "Bubble Shade: Ring Film",
                "身周浮起一层透亮薄泡，泡壁贴着皮肉转，替人挡下擦来的一两下，泡光一晃，人便觉出那层凉。",
                TechniqueId.Boon, "sprite_158", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterRipple", "WaterMist", 0xA9DCEB,
                0.55f, 1.5f, 2.0f,
                "shield", 2.5f, 8.0f),

            // 特征技 · 泡影·浮障：一串薄泡飘到对方面前，泡壁挡了半寸视线，人跟着迟疑，抬手慢了一拍，泡也随即晃开。
            new TechniqueRow(
                "tq_paoying_fuzhang", "泡影·浮障", "Bubble Shade: Floating Screen",
                "一串薄泡飘到对方面前，泡壁挡了半寸视线，人跟着迟疑，抬手慢了一拍，泡也随即晃开。",
                TechniqueId.Ranged, "sprite_158", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "WaterRipple", "WaterMist", 0xBCE5E6,
                0.45f, 1.3f, 1.5f,
                "slowness", 1.5f, 5.0f),

            // 特征技 · 雨丝·牵丝：细密雨丝牵着落下，落在对方肩背袖口，衣料渐渐潮透，动作跟着沉滞，抬手抬脚都慢了半分。
            new TechniqueRow(
                "tq_yuwu_qiansi", "雨丝·牵丝", "Drizzle: Threading",
                "细密雨丝牵着落下，落在对方肩背袖口，衣料渐渐潮透，动作跟着沉滞，抬手抬脚都慢了半分。",
                TechniqueId.Hex, "sprite_159", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterStream", 0x9AD4EC,
                0.5f, 1.8f, 2.4f,
                "slowness", 2.5f, 7.0f),

            // 身法技 · 雨丝·残影：雨丝里侧身滑出一步，衣角带着潮气掠开，身影在雨幕里淡了一淡，对方追来时只捞到一层湿凉。
            new TechniqueRow(
                "tq_yusi_canying", "雨丝·残影", "Drizzle: Mist Trail",
                "雨丝里侧身滑出一步，衣角带着潮气掠开，身影在雨幕里淡了一淡，对方追来时只捞到一层湿凉。",
                TechniqueId.Mobility, "sprite_159", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "WaterMist", "WaterStream", 0xA9DCEB,
                0.5f, 1.4f, 1.8f,
                "dodge", 2.0f, 6.0f),

            // 控制技 · 砚池·点墨：指上一汪墨色凉水点向对方臂腕，凉水贴着皮肉洇开，臂上筋力渐渐发软，出招时手上沉了几分。
            new TechniqueRow(
                "tq_yanchi_dianmo", "砚池·点墨", "Inkstone Pool: Ink Dot",
                "指上一汪墨色凉水点向对方臂腕，凉水贴着皮肉洇开，臂上筋力渐渐发软，出招时手上沉了几分。",
                TechniqueId.Hex, "sprite_160", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterStream", "WaterCurrent", 0x5E97B0,
                0.52f, 1.4f, 2.2f,
                "weakened", 2.5f, 7.0f),

            // 普攻起手 · 砚池·泼墨：一珠砚水斜泼出去，凉墨色擦过对方面前，湿意糊了半片视线，人下意识偏头，脚步也跟着一顿。
            new TechniqueRow(
                "tq_yanchi_pomo", "砚池·泼墨", "Inkstone Pool: Ink Sling",
                "一珠砚水斜泼出去，凉墨色擦过对方面前，湿意糊了半片视线，人下意识偏头，脚步也跟着一顿。",
                TechniqueId.Ranged, "sprite_160", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterCurrent", 0x4E7E96,
                0.45f, 1.2f, 1.4f,
                "slowness", 1.8f, 4.0f),

            // 普攻起手 · 汗珠·弹珠：额角汗珠一弹而出，细凉的珠子擦过对方眼前，叫人眯眼偏头，脚下跟着滞了半步，力道只够蹭破油皮。
            new TechniqueRow(
                "tq_hanzhu_tanzhu", "汗珠·弹珠", "Sweat Bead: Flick Bead",
                "额角汗珠一弹而出，细凉的珠子擦过对方眼前，叫人眯眼偏头，脚下跟着滞了半步，力道只够蹭破油皮。",
                TechniqueId.Ranged, "sprite_161", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterRipple", 0x8FD0F0,
                0.45f, 1.2f, 1.4f,
                "slowness", 1.8f, 4.0f),

            // 变化技 · 汗珠·沁凉：额角细汗自己散开一层薄凉，顺着面皮沁下去，压住一阵燥热，心神稍定，抬手也稳了些。
            new TechniqueRow(
                "tq_hanzhu_qinliang", "汗珠·沁凉", "Sweat Bead: Seep Cool",
                "额角细汗自己散开一层薄凉，顺着面皮沁下去，压住一阵燥热，心神稍定，抬手也稳了些。",
                TechniqueId.Boon, "sprite_161", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterDew", "WaterRipple", 0x9AD4EC,
                0.5f, 1.3f, 2.0f,
                "shield", 2.0f, 7.0f),

            // 特征技 · 泪痕·牵痕：一点眼底湿意牵成细痕，搭上对方腕间，凉意里带着沉，手臂筋骨跟着发软，出招时力道先弱了一截。
            new TechniqueRow(
                "tq_leihan_qianhen", "泪痕·牵痕", "Tear Stain: Trace Pull",
                "一点眼底湿意牵成细痕，搭上对方腕间，凉意里带着沉，手臂筋骨跟着发软，出招时力道先弱了一截。",
                TechniqueId.Hex, "sprite_162", 1, 1,
                AbilityCostKind.Emotion, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterMist", "WaterRipple", 0x9AD4EC,
                0.5f, 1.3f, 2.2f,
                "weakened", 2.5f, 7.0f),

            // 护体技 · 泪痕·收绪：眼底湿意收回来压在心头，心绪慢慢沉定，胸口气闷散了些，身上浮起一层薄凉护住本心。
            new TechniqueRow(
                "tq_leihan_anshen", "泪痕·收绪", "Tear Stain: Gather Wits",
                "眼底湿意收回来压在心头，心绪慢慢沉定，胸口气闷散了些，身上浮起一层薄凉护住本心。",
                TechniqueId.Boon, "sprite_162", 1, 1,
                AbilityCostKind.Emotion, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterRipple", 0xA9DCEB,
                0.5f, 1.3f, 2.0f,
                "shield", 2.0f, 8.0f),

            // 控制技 · 泥浆·糊足：一团湿泥甩在对方脚前，泥浆沾住裤腿鞋袜，又沉又黏，脚抬不高、落不稳，在原地挣挪了好一阵。
            new TechniqueRow(
                "tq_nijiang_huzu", "泥浆·糊足", "Mud Slurry: Caked Feet",
                "一团湿泥甩在对方脚前，泥浆沾住裤腿鞋袜，又沉又黏，脚抬不高、落不稳，在原地挣挪了好一阵。",
                TechniqueId.Hex, "sprite_163", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterStream", "WaterCurrent", 0x61AEBE,
                0.55f, 1.7f, 2.5f,
                "slowness", 3.0f, 8.0f),

            // 普攻起手 · 泥浆·甩团：湿泥团贴着地面甩出去，擦过对方小腿，泥层糊在裤面上，皮肉跟着发沉，人趔趄了一下才站稳。
            new TechniqueRow(
                "tq_nijiang_tuoni", "泥浆·甩团", "Mud Slurry: Hurl Lump",
                "湿泥团贴着地面甩出去，擦过对方小腿，泥层糊在裤面上，皮肉跟着发沉，人趔趄了一下才站稳。",
                TechniqueId.Ranged, "sprite_163", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterCurrent", 0x4E7E96,
                0.45f, 1.3f, 1.5f,
                "weakened", 1.8f, 4.0f),

            // 身法技 · 雾纱·披纱：薄雾拢成一层纱披在身周，轮廓在雾里淡了，脚步贴着雾层滑开，对方认不准落点，扑了个空。
            new TechniqueRow(
                "tq_wusha_pisha", "雾纱·披纱", "Mist Veil: Veil Wrap",
                "薄雾拢成一层纱披在身周，轮廓在雾里淡了，脚步贴着雾层滑开，对方认不准落点，扑了个空。",
                TechniqueId.Mobility, "sprite_164", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "WaterMist", "WaterStream", 0xA9DCEB,
                0.52f, 1.6f, 2.4f,
                "dodge", 2.5f, 7.0f),

            // 特征技 · 雾纱·迷纱：一缕薄雾飘向对方面前，纱似的绕了半圈，视线被潮气糊住，人迟疑着偏头，出招慢了半拍，雾也随之散开。
            new TechniqueRow(
                "tq_wusha_misha", "雾纱·迷纱", "Mist Veil: Veiling Mist",
                "一缕薄雾飘向对方面前，纱似的绕了半圈，视线被潮气糊住，人迟疑着偏头，出招慢了半拍，雾也随之散开。",
                TechniqueId.Hex, "sprite_164", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterStream", 0xBCE5E6,
                0.45f, 1.5f, 1.8f,
                "slowness", 2.0f, 5.0f),

            // 护体技 · 洗尘·净面：一捧凉水浇在脸上冲去皮尘，湿膜贴着皮肉散开，压住面上浮热，人精神一振，身上也兜住一层薄凉。
            new TechniqueRow(
                "tq_xichen_jingmian", "洗尘·净面", "Dust Wash: Clean Face",
                "一捧凉水浇在脸上冲去皮尘，湿膜贴着皮肉散开，压住面上浮热，人精神一振，身上也兜住一层薄凉。",
                TechniqueId.Boon, "sprite_165", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterStream", "WaterDew", 0x8FC9DC,
                0.55f, 1.4f, 2.2f,
                "shield", 2.5f, 8.0f),

            // 普攻起手 · 洗尘·泼面：一捧凉水朝对方面门泼去，水幕糊了半片脸，尘土水汽迷了眼，人慌忙抬手去挡，步子顿了一顿。
            new TechniqueRow(
                "tq_xichen_pomian", "洗尘·泼面", "Dust Wash: Splash Face",
                "一捧凉水朝对方面门泼去，水幕糊了半片脸，尘土水汽迷了眼，人慌忙抬手去挡，步子顿了一顿。",
                TechniqueId.Ranged, "sprite_165", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterStream", "WaterDew", 0x75B1C8,
                0.45f, 1.2f, 1.4f,
                "slowness", 1.5f, 4.0f),

            // 特征技 · 壶汽·吐汽：一缕白汽朝对方面前扑出，汽层贴着面皮熏过，皮肉跟着发紧发软，出招时手上力道先松了半分。
            new TechniqueRow(
                "tq_huqi_tuqi", "壶汽·吐汽", "Kettle Steam: Breath Puff",
                "一缕白汽朝对方面前扑出，汽层贴着面皮熏过，皮肉跟着发紧发软，出招时手上力道先松了半分。",
                TechniqueId.Hex, "sprite_166", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterCurrent", 0xBCE5E6,
                0.5f, 1.5f, 2.0f,
                "weakened", 2.0f, 6.0f),

            // 身法技 · 壶汽·升身：白汽贴着身侧一裹，人借那股腾势斜开半步，身影在汽里淡了一淡，对方扑空时只摸到一片温凉。
            new TechniqueRow(
                "tq_huqi_shengshin", "壶汽·升身", "Kettle Steam: Rise Figure",
                "白汽贴着身侧一裹，人借那股腾势斜开半步，身影在汽里淡了一淡，对方扑空时只摸到一片温凉。",
                TechniqueId.Mobility, "sprite_166", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "WaterMist", "WaterCurrent", 0xC6ECF4,
                0.5f, 1.4f, 1.8f,
                "dodge", 1.8f, 6.0f),

            // 护体技 · 茶沫·浮泡：一层细白茶沫浮在腕间身侧，泡层轻软，替人兜住擦来的一两分力气，凉意在沫里微微漾开。
            new TechniqueRow(
                "tq_chamo_paomo", "茶沫·浮泡", "Tea Froth: Foam Wrap",
                "一层细白茶沫浮在腕间身侧，泡层轻软，替人兜住擦来的一两分力气，凉意在沫里微微漾开。",
                TechniqueId.Boon, "sprite_167", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDew", "WaterRipple", 0xC6ECF4,
                0.5f, 1.4f, 2.0f,
                "shield", 2.0f, 8.0f),

            // 普攻起手 · 茶沫·撇沫：一撮细茶沫弹向对方面门，白沫糊了半片视线，人下意识眨眼偏头，脚下跟着慢了半步，沫子随即散在风里。
            new TechniqueRow(
                "tq_chamo_piemo", "茶沫·撇沫", "Tea Froth: Skim Foam",
                "一撮细茶沫弹向对方面门，白沫糊了半片视线，人下意识眨眼偏头，脚下跟着慢了半步，沫子随即散在风里。",
                TechniqueId.Ranged, "sprite_167", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterRipple", 0xD6F0F0,
                0.45f, 1.2f, 1.4f,
                "slowness", 1.5f, 4.0f),

            // 护体技 · 溪石·凝壳：身周凝出一层水裹的石皮硬壳，沉而稳，替人硬接撞来的一两下，壳面凉水贴着皮肉，人也跟着站稳。
            new TechniqueRow(
                "tq_xishi_ningke", "溪石·凝壳", "Stream Stone: Hard Casing",
                "身周凝出一层水裹的石皮硬壳，沉而稳，替人硬接撞来的一两下，壳面凉水贴着皮肉，人也跟着站稳。",
                TechniqueId.Boon, "sprite_168", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterStream", 0x5E97B0,
                0.6f, 1.4f, 2.6f,
                "shield", 3.0f, 9.0f),

            // 普攻起手 · 溪石·挡棱：侧身凝起石棱撞向对方臂肋，凉硬的棱角磕过去，皮肉跟着发木，人被撞得退了半步，力道不算重。
            new TechniqueRow(
                "tq_xishi_dangling", "溪石·挡棱", "Stream Stone: Edge Block",
                "侧身凝起石棱撞向对方臂肋，凉硬的棱角磕过去，皮肉跟着发木，人被撞得退了半步，力道不算重。",
                TechniqueId.Melee, "sprite_168", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterCurrent", "WaterStream", 0x4E7E96,
                0.5f, 1.3f, 1.5f,
                "weakened", 1.5f, 5.0f),

            // 特征技 · 湿烟·绕缕：一缕含潮的湿烟贴着地绕到对方脚前，视线被烟层搅浑，脚步迟疑发沉，抬手抬脚都慢了半分，烟缓缓散开。
            new TechniqueRow(
                "tq_shiyan_yanrao", "湿烟·绕缕", "Damp Smoke: Wreathe",
                "一缕含潮的湿烟贴着地绕到对方脚前，视线被烟层搅浑，脚步迟疑发沉，抬手抬脚都慢了半分，烟缓缓散开。",
                TechniqueId.Hex, "sprite_169", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterStream", 0x75B1C8,
                0.5f, 1.6f, 2.2f,
                "slowness", 2.5f, 6.0f),

            // 身法技 · 湿烟·隐身：湿烟一裹身形，人贴着烟层滑开半步，轮廓在潮气里隐了一隐，对方辨不清方向，再寻时只余一缕凉烟。
            new TechniqueRow(
                "tq_shiyan_cangying", "湿烟·隐身", "Damp Smoke: Hide Figure",
                "湿烟一裹身形，人贴着烟层滑开半步，轮廓在潮气里隐了一隐，对方辨不清方向，再寻时只余一缕凉烟。",
                TechniqueId.Mobility, "sprite_169", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "WaterMist", "WaterStream", 0x61AEBE,
                0.5f, 1.5f, 1.8f,
                "dodge", 2.0f, 6.0f),

            // 控制技 · 水纹·推纹：指下漾开几圈水纹，贴着地面推向对方足边，波纹绊住脚尖，人脚步一顿，身子跟着晃了晃，纹路随即散开。
            new TechniqueRow(
                "tq_shuiwen_tuiwen", "水纹·推纹", "Ripple Mark: Push Ring",
                "指下漾开几圈水纹，贴着地面推向对方足边，波纹绊住脚尖，人脚步一顿，身子跟着晃了晃，纹路随即散开。",
                TechniqueId.Hex, "sprite_170", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterRipple", "WaterStream", 0x82C9DE,
                0.52f, 1.5f, 2.0f,
                "slowness", 2.0f, 7.0f),

            // 特征技 · 水纹·裂波：一道细波纹贴着水皮掠向对方，擦过脚踝时凉意一荡，人被带得偏了半步，波纹撞在硬处碎成几道细纹。
            new TechniqueRow(
                "tq_shuiwen_liebo", "水纹·裂波", "Ripple Mark: Split Wave",
                "一道细波纹贴着水皮掠向对方，擦过脚踝时凉意一荡，人被带得偏了半步，波纹撞在硬处碎成几道细纹。",
                TechniqueId.Ranged, "sprite_170", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterRipple", "WaterStream", 0x75B1C8,
                0.45f, 1.3f, 1.6f,
                null, 0f, 4.0f),
        };
    }
}
