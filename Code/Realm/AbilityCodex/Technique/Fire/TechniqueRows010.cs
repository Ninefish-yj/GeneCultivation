namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 1 批，52 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows010
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 灯芯·点掌：掌心拢起一豆不晃的灯火，随手弹向身前，微光贴着衣角掠过，替人挡下一点寒意。
            new TechniqueRow(
                "tq_dengxin_dianzhang", "灯芯·点掌", "Lamp Wick: Palm Flick",
                "掌心拢起一豆不晃的灯火，随手弹向身前，微光贴着衣角掠过，替人挡下一点寒意。",
                TechniqueId.Ranged, "sprite_010", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandEmber", 0xFFC24A,
                0.45f, 1.2f, 1.6f,
                null, 0f, 4f),

            // 特征技 · 灯芯·掌灯：把体温拢成一盏稳灯悬在身侧，灯焰只向内守，慢慢烘开周遭的湿与冷。
            new TechniqueRow(
                "tq_dengxin_pingzhang", "灯芯·掌灯", "Lamp Wick: Steady Lamp",
                "把体温拢成一盏稳灯悬在身侧，灯焰只向内守，慢慢烘开周遭的湿与冷。",
                TechniqueId.Boon, "sprite_010", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xFFD98A,
                0.44f, 1.7f, 3f,
                "shield", 3f, 9f),

            // 普攻起手 · 长明·引燃：引一星灯火落到墙角，干物挨着亮起来，一小片暖光在屋里慢慢铺开，风过也不熄。
            new TechniqueRow(
                "tq_changming_yinran", "长明·引燃", "Everlasting Glow: Kindle",
                "引一星灯火落到墙角，干物挨着亮起来，一小片暖光在屋里慢慢铺开，风过也不熄。",
                TechniqueId.Ranged, "sprite_011", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmbersFloat", "HandRuneGlow", 0xFFD98A,
                0.57f, 1.7f, 1.8f,
                null, 0f, 4f),

            // 特征技 · 长明·守光：守住一室暖光不散，光里的人不易倒，光只在四壁之内，绝不漫到屋外去。
            new TechniqueRow(
                "tq_changming_shouguang", "长明·守光", "Everlasting Glow: Hold Light",
                "守住一室暖光不散，光里的人不易倒，光只在四壁之内，绝不漫到屋外去。",
                TechniqueId.Field, "sprite_011", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Field,
                "HandEmbersFloat", "HandRuneGlow", 0xFFE8B0,
                0.56f, 2.5f, 3.5f,
                "shield", 3.5f, 10f),

            // 普攻起手 · 残烬·灼痕：从冷灰里拈出一星未死的红，按在目标手背，留下一道不灭的灼痕，风过便再烫一分。
            new TechniqueRow(
                "tq_canjin_zhuoyin", "残烬·灼痕", "Dying Embers: Burn Mark",
                "从冷灰里拈出一星未死的红，按在目标手背，留下一道不灭的灼痕，风过便再烫一分。",
                TechniqueId.Melee, "sprite_012", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandAsh", "HandEmber", 0xB85C38,
                0.49f, 1.2f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 残烬·余印：余烬按进皮肉成一枚暗红烙印，痕里残温不散，此后每一次牵动，都顺着旧伤再灼一遍。
            new TechniqueRow(
                "tq_canjin_buxiao", "残烬·余印", "Dying Embers: Lingering Seal",
                "余烬按进皮肉成一枚暗红烙印，痕里残温不散，此后每一次牵动，都顺着旧伤再灼一遍。",
                TechniqueId.Hex, "sprite_012", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandAsh", "HandEmber", 0xC86A44,
                0.48f, 1.9f, 3f,
                "burning", 3.5f, 9f),

            // 普攻起手 · 燧石·溅星：两指一错溅出一粒火星，直取衣角与伤口，火不大，却专往缝里钻，沾着就燃。
            new TechniqueRow(
                "tq_suishi_jianxing", "燧石·溅星", "Flint Spark: Spatter",
                "两指一错溅出一粒火星，直取衣角与伤口，火不大，却专往缝里钻，沾着就燃。",
                TechniqueId.Ranged, "sprite_013", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandScorch", 0xFFB300,
                0.57f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 燧石·钻缝：火星顺着衣甲缝隙一路钻进去，所过之处缝口先冒烟，藏在甲里的伤被一并挑出来。
            new TechniqueRow(
                "tq_suishi_zuansheng", "燧石·钻缝", "Flint Spark: Seam Drill",
                "火星顺着衣甲缝隙一路钻进去，所过之处缝口先冒烟，藏在甲里的伤被一并挑出来。",
                TechniqueId.Ranged, "sprite_013", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandEmber", "HandScorch", 0xFFC23A,
                0.56f, 1.8f, 2.8f,
                "burning", 3f, 9f),

            // 普攻起手 · 引薪·传道：得了一粒火星便去点第二处，火沿干物一处接一处走，像有人提前替它铺好了来路。
            new TechniqueRow(
                "tq_yinxin_chuandao", "引薪·传道", "Kindle Trail: Passing Line",
                "得了一粒火星便去点第二处，火沿干物一处接一处走，像有人提前替它铺好了来路。",
                TechniqueId.Ranged, "sprite_014", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandEmbersFloat", "HandEmber", 0xFF8A2A,
                0.7f, 2.3f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 引薪·连烧：火星贴着草茎与枯枝连成一线，风一吹，沿路的干物次第起火，火势顺着铺出的路往前延。
            new TechniqueRow(
                "tq_yinxin_lianchuan", "引薪·连烧", "Kindle Trail: Chain Blaze",
                "火星贴着草茎与枯枝连成一线，风一吹，沿路的干物次第起火，火势顺着铺出的路往前延。",
                TechniqueId.Field, "sprite_014", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandEmbersFloat", "HandEmber", 0xFF9A3A,
                0.68f, 3.1f, 3.5f,
                "burning", 3.5f, 10f),

            // 普攻起手 · 燎薪·火路：地上先铺一道薄薄的火星路，跑过的人一脚踩上去，自己把整条线踏成了火。
            new TechniqueRow(
                "tq_liaoxin_huolu", "燎薪·火路", "Firepath: Ember Path",
                "地上先铺一道薄薄的火星路，跑过的人一脚踩上去，自己把整条线踏成了火。",
                TechniqueId.Ranged, "sprite_015", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "HandEmbersFloat", 0xFF6E1A,
                0.86f, 3.5f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 燎薪·踩旺：火星路伏在地面，谁从上面过，谁就替这条路把火踩旺，火光顺着足迹一节节拔高。
            new TechniqueRow(
                "tq_liaoxin_caiwang", "燎薪·踩旺", "Firepath: Trampled Flame",
                "火星路伏在地面，谁从上面过，谁就替这条路把火踩旺，火光顺着足迹一节节拔高。",
                TechniqueId.Field, "sprite_015", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandScorch", "HandEmbersFloat", 0xFF7E2A,
                0.84f, 4.3f, 3.5f,
                "burning", 3.8f, 10f),

            // 普攻起手 · 熔滴·弹灼：指尖凝出一滴暗红弹出去，落上甲面还是软的，不炸不响，只一个点慢慢烫进去。
            new TechniqueRow(
                "tq_rongdi_tanzhuo", "熔滴·弹灼", "Molten Drop: Flick Burn",
                "指尖凝出一滴暗红弹出去，落上甲面还是软的，不炸不响，只一个点慢慢烫进去。",
                TechniqueId.Ranged, "sprite_016", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "AtomBeam", 0xFF5A1F,
                0.62f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 熔滴·沉甲：熔滴贴住甲片缓缓沉落，甲面先塌下去一个凹点，热度顺着缝往里钻，护住的地方先软。
            new TechniqueRow(
                "tq_rongdi_chenjia", "熔滴·沉甲", "Molten Drop: Sink Plate",
                "熔滴贴住甲片缓缓沉落，甲面先塌下去一个凹点，热度顺着缝往里钻，护住的地方先软。",
                TechniqueId.Ranged, "sprite_016", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandEmber", "AtomBeam", 0xFF6A2F,
                0.6f, 1.8f, 2.8f,
                "burning", 3f, 9f),

            // 变化技 · 熔滴·蚀甲：暗红熔滴反复蚀过甲面，护具被泡得发软变薄，对手抬臂格挡时，一身甲已不像从前那般硬。
            new TechniqueRow(
                "tq_rongdi_ruanjia", "熔滴·蚀甲", "Molten Drop: Soften Armor",
                "暗红熔滴反复蚀过甲面，护具被泡得发软变薄，对手抬臂格挡时，一身甲已不像从前那般硬。",
                TechniqueId.Hex, "sprite_016", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandEmber", "AtomBeam", 0xFF7A3F,
                0.56f, 1.7f, 2.5f,
                "weakened", 2.5f, 10f),

            // 普攻起手 · 流火·走线：把熔滴拉成一线贴甲缝游走，一线赤光走过，护具先软，血肉后焦，走出来时甲还站着。
            new TechniqueRow(
                "tq_liuhuo_xixian", "流火·走线", "Flowing Flame: Thread Line",
                "把熔滴拉成一线贴甲缝游走，一线赤光走过，护具先软，血肉后焦，走出来时甲还站着。",
                TechniqueId.Ranged, "sprite_017", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF4A10,
                0.78f, 1.5f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 流火·游缝：赤线在甲缝之间来回游走，专挑接缝与裂处钻，凡它走过的地方，甲片先失了刚性。
            new TechniqueRow(
                "tq_liuhuo_songjian", "流火·游缝", "Flowing Flame: Seam Wander",
                "赤线在甲缝之间来回游走，专挑接缝与裂处钻，凡它走过的地方，甲片先失了刚性。",
                TechniqueId.Ranged, "sprite_017", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF5A20,
                0.76f, 2.3f, 3f,
                "burning", 3.5f, 9f),

            // 变化技 · 流火·催软：流火贴着皮肉催过，浑身护具被烘得发软，气力跟着一滞，抬手动步都比先前慢了半分。
            new TechniqueRow(
                "tq_liuhuo_cuirou", "流火·催软", "Flowing Flame: Hasten Soften",
                "流火贴着皮肉催过，浑身护具被烘得发软，气力跟着一滞，抬手动步都比先前慢了半分。",
                TechniqueId.Hex, "sprite_017", 2, 2,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "HandScorch", "AtomBeam", 0xFF6A30,
                0.71f, 2.2f, 2.5f,
                "weakened", 2.5f, 10f),

            // 普攻起手 · 熔河·淌开：一道赤河在地面慢慢淌开，沿途的地与甲一并化开，河不追人，挡在前面的自己先陷进去。
            new TechniqueRow(
                "tq_ronghe_tangkai", "熔河·淌开", "Molten River: Spill Open",
                "一道赤河在地面慢慢淌开，沿途的地与甲一并化开，河不追人，挡在前面的自己先陷进去。",
                TechniqueId.Ranged, "sprite_018", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFF3E08,
                1.03f, 3.9f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 熔河·叠场：赤红河层叠漫过整片地界，脚下一路是滚烫的浆，越往里陷，四周的热压得人越难起身。
            new TechniqueRow(
                "tq_ronghe_diechang", "熔河·叠场", "Molten River: Layered Field",
                "赤红河层叠漫过整片地界，脚下一路是滚烫的浆，越往里陷，四周的热压得人越难起身。",
                TechniqueId.Field, "sprite_018", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandScorch", 0xFF4E18,
                1f, 4.8f, 3.5f,
                "burning", 3.8f, 10f),

            // 变化技 · 熔河·陷涡：河面旋出一个个缓涡，踩进去的人被热流裹住下盘，脚下越挣越沉，一时拔不出身来。
            new TechniqueRow(
                "tq_ronghe_xuanwo", "熔河·陷涡", "Molten River: Swirl Pit",
                "河面旋出一个个缓涡，踩进去的人被热流裹住下盘，脚下越挣越沉，一时拔不出身来。",
                TechniqueId.Hex, "sprite_018", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandScorch", 0xFF5E28,
                0.94f, 4.6f, 2.5f,
                "slow", 2.5f, 10f),

            // 普攻起手 · 销骨熔流·贯束：整条熔河骤然收成一束，贯入目标身上，连骨带甲一并烫过，发则必中，中则必缺。
            new TechniqueRow(
                "tq_xiaogu_shuanshu", "销骨熔流·贯束", "Bonewarm Torrent: Piercing Beam",
                "整条熔河骤然收成一束，贯入目标身上，连骨带甲一并烫过，发则必中，中则必缺。",
                TechniqueId.Ranged, "sprite_019", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "AtomBeam", "DetailedFireVortex", 0xFF2E00,
                1.27f, 1.5f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 销骨熔流·穿骨：熔束穿透甲胄与骨节，身后才重新铺开，穿过的地方留下一道烫穿的红痕，骨血俱伤。
            new TechniqueRow(
                "tq_xiaogu_guanchuan", "销骨熔流·穿骨", "Bonewarm Torrent: Bone Pierce",
                "熔束穿透甲胄与骨节，身后才重新铺开，穿过的地方留下一道烫穿的红痕，骨血俱伤。",
                TechniqueId.Ranged, "sprite_019", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "AtomBeam", "DetailedFireVortex", 0xFF3E10,
                1.24f, 2.3f, 2.8f,
                "burning", 3.5f, 9f),

            // 变化技 · 销骨熔流·脆甲：贯出的热流把对方一身甲骨烘得发脆，护甲再难硬挡，举手投足间护具已露出松动的破绽。
            new TechniqueRow(
                "tq_xiaogu_cuijia", "销骨熔流·脆甲", "Bonewarm Torrent: Brittle Armor",
                "贯出的热流把对方一身甲骨烘得发脆，护甲再难硬挡，举手投足间护具已露出松动的破绽。",
                TechniqueId.Hex, "sprite_019", 4, 4,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "AtomBeam", "DetailedFireVortex", 0xFF4E20,
                1.16f, 2.2f, 2.5f,
                "weakened", 2.5f, 10f),

            // 普攻起手 · 狱火·压气：一簇压着火气的暗焰拍在对手身上，不烧皮肉，先压他的气力，挨上一拳，人先矮了半截。
            new TechniqueRow(
                "tq_yuhuo_yaqi", "狱火·压气", "Hell Ember: Press Breath",
                "一簇压着火气的暗焰拍在对手身上，不烧皮肉，先压他的气力，挨上一拳，人先矮了半截。",
                TechniqueId.Melee, "sprite_020", 1, 1,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandRuneGlow", "HandEmber", 0xFF3B3B,
                0.57f, 1.3f, 1.6f,
                "weakened", 2.5f, 4f),

            // 特征技 · 狱火·挫胆：暗焰贴着肩背压下，胆气被挫得抬不起手，对手越打越畏缩，一身力气难落到实处。
            new TechniqueRow(
                "tq_yuhuo_danduan", "狱火·挫胆", "Hell Ember: Cramp Nerve",
                "暗焰贴着肩背压下，胆气被挫得抬不起手，对手越打越畏缩，一身力气难落到实处。",
                TechniqueId.Hex, "sprite_020", 1, 1,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandRuneGlow", "HandEmber", 0xFF4B4B,
                0.56f, 2f, 3f,
                "weakened", 3f, 9f),

            // 变化技 · 狱火·慑神：狱气翻涌逼到近前，对手心神一慑，动作滞在当场，一时竟忘了抬手招架，只来得及退半步。
            new TechniqueRow(
                "tq_yuhuo_zhenshe", "狱火·慑神", "Hell Ember: Awe Spirit",
                "狱气翻涌逼到近前，对手心神一慑，动作滞在当场，一时竟忘了抬手招架，只来得及退半步。",
                TechniqueId.Hex, "sprite_020", 1, 1,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandEmber", 0xFF5B5B,
                0.53f, 1.9f, 2.2f,
                "stunned", 2f, 10f),

            // 普攻起手 · 枷焰·火环：火落地成一环亮圈，圈里的热像无形的枷，踩进圈的人试着抬脚，脚却像被地咬住了。
            new TechniqueRow(
                "tq_jiaxian_huanquan", "枷焰·火环", "Shackle Flame: Fire Ring",
                "火落地成一环亮圈，圈里的热像无形的枷，踩进圈的人试着抬脚，脚却像被地咬住了。",
                TechniqueId.Ranged, "sprite_021", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandRuneGlow", 0xFF4F1A,
                0.74f, 2.3f, 1.8f,
                "ds_rooted", 2f, 4f),

            // 特征技 · 枷焰·收枷：火环一寸寸收紧，圈里的人退不出也躲不开，只能站着看火枷一点点勒紧，身位再挪不得。
            new TechniqueRow(
                "tq_jiaxian_shousuo", "枷焰·收枷", "Shackle Flame: Tighten Shackle",
                "火环一寸寸收紧，圈里的人退不出也躲不开，只能站着看火枷一点点勒紧，身位再挪不得。",
                TechniqueId.Field, "sprite_021", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "HandRuneGlow", 0xFF5F2A,
                0.72f, 3.1f, 3.5f,
                "ds_rooted", 3.5f, 10f),

            // 变化技 · 枷焰·滞步：焰枷缠住下盘，脚步被拖得迟滞，想抽身换位时，腿上像坠了烧红的铁，半步都迈不快。
            new TechniqueRow(
                "tq_jiaxian_manbu", "枷焰·滞步", "Shackle Flame: Hamper Step",
                "焰枷缠住下盘，脚步被拖得迟滞，想抽身换位时，腿上像坠了烧红的铁，半步都迈不快。",
                TechniqueId.Hex, "sprite_021", 2, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandDivineCircle", "HandRuneGlow", 0xFF6F3A,
                0.68f, 3f, 2.5f,
                "slow", 2.5f, 10f),

            // 普攻起手 · 炎牢·火幕：火墙自地面拔起，一面火幕横在身前，把人与外面的声音一起隔断，视野只剩一片红。
            new TechniqueRow(
                "tq_yanlao_humu", "炎牢·火幕", "Hell Cage: Fire Curtain",
                "火墙自地面拔起，一面火幕横在身前，把人与外面的声音一起隔断，视野只剩一片红。",
                TechniqueId.Ranged, "sprite_022", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF6A00,
                0.9f, 3.3f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 炎牢·合围：四堵火墙四面合围立起，牢里的人被灼，牢外的人被逼开，被困者再难从墙隙间脱身。
            new TechniqueRow(
                "tq_yanlao_hewei", "炎牢·合围", "Hell Cage: Enclose",
                "四堵火墙四面合围立起，牢里的人被灼，牢外的人被逼开，被困者再难从墙隙间脱身。",
                TechniqueId.Field, "sprite_022", 3, 3,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF7A10,
                0.88f, 4.1f, 3.5f,
                "burning", 3.8f, 10f),

            // 变化技 · 炎牢·锁链：火链自墙间探出缠住困者四肢，把人钉在牢心，灼意顺着链身一路燎上，挣动只会缠得更紧。
            new TechniqueRow(
                "tq_yanlao_suolian", "炎牢·锁链", "Hell Cage: Chain Bind",
                "火链自墙间探出缠住困者四肢，把人钉在牢心，灼意顺着链身一路燎上，挣动只会缠得更紧。",
                TechniqueId.Hex, "sprite_022", 3, 3,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "DetailedFireVortex", "HandDivineCircle", 0xFF8A20,
                0.83f, 4f, 2.5f,
                "ds_rooted", 2.5f, 10f),

            // 普攻起手 · 狱门·开张：火墙向两边分开，露出一道通红的口子，门开一瞬，热与震一同扑出，门后的人来不及退。
            new TechniqueRow(
                "tq_yumen_kailang", "狱门·开张", "Gate of Thirst: Swing Open",
                "火墙向两边分开，露出一道通红的口子，门开一瞬，热与震一同扑出，门后的人来不及退。",
                TechniqueId.Ranged, "sprite_023", 4, 4,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "AtomBeam", 0xFF2A00,
                1.19f, 4.7f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 狱门·热扑：狱门朝前敞开，压人的热气成股涌出，扑面灼得人睁不开眼，被逼得连连后退，阵脚大乱。
            new TechniqueRow(
                "tq_yumen_repu", "狱门·热扑", "Gate of Thirst: Heat Surge",
                "狱门朝前敞开，压人的热气成股涌出，扑面灼得人睁不开眼，被逼得连连后退，阵脚大乱。",
                TechniqueId.Field, "sprite_023", 4, 4,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandDivineCircle", "AtomBeam", 0xFF3A10,
                1.16f, 5.6f, 3.5f,
                "burning", 3.8f, 10f),

            // 变化技 · 狱门·震骇：门洞一开，震动伴着狱气横扫过来，对手心神被震得一滞，动作僵在原地，半晌缓不过劲。
            new TechniqueRow(
                "tq_yumen_zhenshe", "狱门·震骇", "Gate of Thirst: Shock Appall",
                "门洞一开，震动伴着狱气横扫过来，对手心神被震得一滞，动作僵在原地，半晌缓不过劲。",
                TechniqueId.Hex, "sprite_023", 4, 4,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandDivineCircle", "AtomBeam", 0xFF4A20,
                1.09f, 5.4f, 2.5f,
                "stunned", 2f, 10f),

            // 普攻起手 · 炎狱降临·倒扣：炎牢自天倒扣下来，整片地界成了炉底，被围者在其中被压被灼，直到狱火熄灭才得脱身。
            new TechniqueRow(
                "tq_yanyu_daoguan", "炎狱降临·倒扣", "Hell Descent: Overturn",
                "炎牢自天倒扣下来，整片地界成了炉底，被围者在其中被压被灼，直到狱火熄灭才得脱身。",
                TechniqueId.Field, "sprite_024", 5, 5,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF1A00,
                1.52f, 5.7f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 炎狱降临·三重晕：三重赤光在地界上叠起，炉压一层层落下，困在中央的人被夺去喘息之机，连站都难站稳。
            new TechniqueRow(
                "tq_yanyu_zhongyun", "炎狱降临·三重晕", "Hell Descent: Triple Halo",
                "三重赤光在地界上叠起，炉压一层层落下，困在中央的人被夺去喘息之机，连站都难站稳。",
                TechniqueId.Field, "sprite_024", 5, 5,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF2A10,
                1.48f, 6.5f, 3.5f,
                "burning", 3.8f, 10f),

            // 变化技 · 炎狱降临·锁困：狱火四下收拢锁成铁笼，困者被钉在炉底脱不开身，灼意遍体漫开，一时再无逃路可寻。
            new TechniqueRow(
                "tq_yanyu_soulong", "炎狱降临·锁困", "Hell Descent: Seal Trap",
                "狱火四下收拢锁成铁笼，困者被钉在炉底脱不开身，灼意遍体漫开，一时再无逃路可寻。",
                TechniqueId.Hex, "sprite_024", 5, 5,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3A20,
                1.39f, 6.3f, 2.5f,
                "ds_rooted", 2.5f, 10f),

            // 普攻起手 · 豆焰·弹皮：一星豆大的焰粘在指腹弹出，只烫一点皮，它不挑地方，沾什么烧什么，落上就不立刻灭。
            new TechniqueRow(
                "tq_douyan_tanpi", "豆焰·弹皮", "Bean Flame: Flick Skin",
                "一星豆大的焰粘在指腹弹出，只烫一点皮，它不挑地方，沾什么烧什么，落上就不立刻灭。",
                TechniqueId.Ranged, "sprite_025", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandAsh", 0xFFB84D,
                0.51f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 豆焰·沾痕：豆焰贴住衣角与干裂的皮留下焦痕，痕里小火不熄，慢慢洇开，挨着的干物都被它引着。
            new TechniqueRow(
                "tq_douyan_zhahen", "豆焰·沾痕", "Bean Flame: Cling Mark",
                "豆焰贴住衣角与干裂的皮留下焦痕，痕里小火不熄，慢慢洇开，挨着的干物都被它引着。",
                TechniqueId.Hex, "sprite_025", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandEmber", "HandAsh", 0xFFC85D,
                0.5f, 1.8f, 2.8f,
                "burning", 3f, 9f),

            // 控制技 · 豆焰·缠身：豆焰绕着人身子缠上几圈，沾住衣袖不放，想甩开它，它便跟着往伤口与裂缝里钻。
            new TechniqueRow(
                "tq_douyan_chanshen", "豆焰·缠身", "Bean Flame: Wrap Body",
                "豆焰绕着人身子缠上几圈，沾住衣袖不放，想甩开它，它便跟着往伤口与裂缝里钻。",
                TechniqueId.Hex, "sprite_025", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandEmber", "HandAsh", 0xFFD86D,
                0.47f, 1.7f, 2f,
                "ds_rooted", 2f, 12f),

            // 护体技 · 豆焰·薄壳：把细碎豆焰收拢成一层薄壳贴在身外，小火贴着人转，替人挡下还没散尽的余火与灼风。
            new TechniqueRow(
                "tq_douyan_zheke", "豆焰·薄壳", "Bean Flame: Thin Shell",
                "把细碎豆焰收拢成一层薄壳贴在身外，小火贴着人转，替人挡下还没散尽的余火与灼风。",
                TechniqueId.Boon, "sprite_025", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandEmber", "HandAsh", 0xFFE89D,
                0.4f, 1.2f, 3.5f,
                "shield", 3.5f, 13f),

            // 普攻起手 · 游焰·绕行：一点火绕着一圈人打转，看似漫无目的，谁动它就跟谁，专往衣角、伤口与干裂的皮上贴。
            new TechniqueRow(
                "tq_youyan_raoxing", "游焰·绕行", "Wandering Flame: Circle Round",
                "一点火绕着一圈人打转，看似漫无目的，谁动它就跟谁，专往衣角、伤口与干裂的皮上贴。",
                TechniqueId.Ranged, "sprite_026", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmbersFloat", "HandEmber", 0xFFA43A,
                0.64f, 1.7f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 游焰·轨道：游焰沿着人身外的轨道绕走一圈，掠过之处留下一路细烫的痕，火不落地，始终贴着人转。
            new TechniqueRow(
                "tq_youyan_gundao", "游焰·轨道", "Wandering Flame: Orbit Track",
                "游焰沿着人身外的轨道绕走一圈，掠过之处留下一路细烫的痕，火不落地，始终贴着人转。",
                TechniqueId.Ranged, "sprite_026", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandEmbersFloat", "HandEmber", 0xFFB44A,
                0.62f, 2.5f, 3f,
                "burning", 3.5f, 9f),

            // 控制技 · 游焰·缠扰：游焰贴身缠扰不休，火舌顺着衣缝游走，被缠的人手脚发滞，想快步换位也脱不开这团火。
            new TechniqueRow(
                "tq_youyan_chanrao", "游焰·缠扰", "Wandering Flame: Harass Coil",
                "游焰贴身缠扰不休，火舌顺着衣缝游走，被缠的人手脚发滞，想快步换位也脱不开这团火。",
                TechniqueId.Hex, "sprite_026", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandEmbersFloat", "HandEmber", 0xFFC45A,
                0.59f, 2.4f, 2.2f,
                "slow", 2.5f, 12f),

            // 护体技 · 游焰·护身：游焰绕到自身身侧盘旋护主，火光把近身的灼气隔开，人在焰圈里走动时身形更为活络。
            new TechniqueRow(
                "tq_youyan_huishen", "游焰·护身", "Wandering Flame: Ward Self",
                "游焰绕到自身身侧盘旋护主，火光把近身的灼气隔开，人在焰圈里走动时身形更为活络。",
                TechniqueId.Boon, "sprite_026", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandEmbersFloat", "HandEmber", 0xFFD47A,
                0.51f, 1.6f, 3.5f,
                "dodge", 3.5f, 13f),

            // 普攻起手 · 叠焰·掠火：指尖撩出一缕掠火，贴着皮肉掠过，先在甲面上烫出一层焦红。
            new TechniqueRow(
                "tq_dieyan_lvehuo", "叠焰·掠火", "Stacking Flame: Skimming Fire",
                "指尖撩出一缕掠火，贴着皮肉掠过，先在甲面上烫出一层焦红。",
                TechniqueId.Ranged, "sprite_027", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandScorch", "HandEmber", 0xFF9E3A,
                0.78f, 2.5f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 叠焰·叠层火池：火场就地压成一池，头一层烫皮，第二层灼肉，站得越久越难拔脚。
            new TechniqueRow(
                "tq_dieyan_diehuochi", "叠焰·叠层火池", "Stacking Flame: Layered Pool",
                "火场就地压成一池，头一层烫皮，第二层灼肉，站得越久越难拔脚。",
                TechniqueId.Field, "sprite_027", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandScorch", "HandEmber", 0xFF8F24,
                0.85f, 3.3f, 3.6f,
                "burning", 3f, 10f),

            // 控制技 · 叠焰·焦足锁：脚下火舌缠上脚踝，把人钉在原地，想退也只挣得开半步。
            new TechniqueRow(
                "tq_dieyan_jiaozuosuo", "叠焰·焦足锁", "Stacking Flame: Scorching Tether",
                "脚下火舌缠上脚踝，把人钉在原地，想退也只挣得开半步。",
                TechniqueId.Hex, "sprite_027", 3, 3,
                AbilityCostKind.Environment, 0.025f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandScorch", "HandEmber", 0xFF8A20,
                0.68f, 2.5f, 2.4f,
                "ds_rooted", 2f, 12f),

            // 终结技 · 叠焰·三叠焚场：三层火叠着铺开成焚场，热度一层压一层，退出来时衣角都已卷起。
            new TechniqueRow(
                "tq_dieyan_sandiefenchang", "叠焰·三叠焚场", "Stacking Flame: Triple Pyre",
                "三层火叠着铺开成焚场，热度一层压一层，退出来时衣角都已卷起。",
                TechniqueId.Field, "sprite_027", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandScorch", "HandEmber", 0xFFB055,
                1.05f, 3.6f, 4f,
                "burning", 3.5f, 19f),

            // 普攻起手 · 旋焰·旋刃：随手旋出两道焰刃，跟着涡势左右交错，近身上下都被燎到。
            new TechniqueRow(
                "tq_xuanyan_xuanren", "旋焰·旋刃", "Whirl Flame: Whirling Blade",
                "随手旋出两道焰刃，跟着涡势左右交错，近身上下都被燎到。",
                TechniqueId.Melee, "sprite_028", 4, 4,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "DetailedFireVortex", "HandScorch", 0xFF8A28,
                0.98f, 3.2f, 1.4f,
                "burning", 2.5f, 4f),
        };
    }
}
