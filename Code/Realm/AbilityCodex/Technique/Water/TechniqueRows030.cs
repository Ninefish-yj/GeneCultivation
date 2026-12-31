namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 11 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows030
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 太一·归一：一汪暗水牵成一线贯出，所过之处高低与走势一并被抹平，中者先被原初寒水浸透，周身气血一时凝住。
            new TechniqueRow(
                "tq_taiyi_guiyi", "太一·归一", "Taiyi: Return to One",
                "一汪暗水牵成一线贯出，所过之处高低与走势一并被抹平，中者先被原初寒水浸透，周身气血一时凝住。",
                TechniqueId.Ranged, "sprite_271", 9, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterVoidsea", "WaterDeluge", 0x151B2E,
                2.4f, 3.2f, 2.4f,
                "frozen", 3.5f, 6.0f),

            // 控制技 · 太一·混沦：目标四周浮起一团未分的混沦暗水，水形不分刃索，将身形与劲力一并裹入混沌，被裹者欲挣难脱，步履俱滞。
            new TechniqueRow(
                "tq_taiyi_hunlun", "太一·混沦", "Taiyi: Chaos Whirl",
                "目标四周浮起一团未分的混沦暗水，水形不分刃索，将身形与劲力一并裹入混沌，被裹者欲挣难脱，步履俱滞。",
                TechniqueId.Hex, "sprite_271", 9, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterVoidsea", "WaterDeluge", 0x0C101C,
                2.45f, 3.6f, 3.4f,
                "ds_rooted", 3.5f, 10.0f),

            // 护体技 · 太一·未形：承用者周身褪去一切水形，只剩一层未分之前的素水膜，膜无形无状，来袭之力撞上去便像落进了空处。
            new TechniqueRow(
                "tq_taiyi_weixing", "太一·未形", "Taiyi: Formless",
                "承用者周身褪去一切水形，只剩一层未分之前的素水膜，膜无形无状，来袭之力撞上去便像落进了空处。",
                TechniqueId.Boon, "sprite_271", 10, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterDeluge", 0x202945,
                2.2f, 2.8f, 3.8f,
                "shield", 4.0f, 10.0f),

            // 身法技 · 太一·还流：承用者化作一脉还流退回未形之际，原地只留一汪散水，真身已换到另一侧，来招追着散水扑了个空。
            new TechniqueRow(
                "tq_taiyi_huanliu", "太一·还流", "Taiyi: Revert Flow",
                "承用者化作一脉还流退回未形之际，原地只留一汪散水，真身已换到另一侧，来招追着散水扑了个空。",
                TechniqueId.Mobility, "sprite_271", 11, 6,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterDeluge", 0x2C3856,
                1.9f, 3.0f, 1.6f,
                "dodge", 2.0f, 8.0f),

            // 特征技 · 太一·浑沌：落处浮起一团浑沌原水，无岸无边不分清浊，域内一切走势都被这团原初之水收回未形，踏入者只觉四面皆水、进退皆失。
            new TechniqueRow(
                "tq_taiyi_hundun", "太一·浑沌", "Taiyi: Great Chaos",
                "落处浮起一团浑沌原水，无岸无边不分清浊，域内一切走势都被这团原初之水收回未形，踏入者只觉四面皆水、进退皆失。",
                TechniqueId.Summon, "sprite_271", 12, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterVoidsea", "WaterDeluge", 0x080D16,
                2.7f, 4.8f, 5.0f,
                "frozen", 4.0f, 14.0f),

            // 普攻起手 · 无尽海·叠浪：天边一浪推着一浪压到目标身前，浪头叠着浪头层层拍击，被连续浪势推中的人一路退开，步履越压越沉。
            new TechniqueRow(
                "tq_wujinhai_dielang", "无尽海·叠浪", "Endless Sea: Piled Billow",
                "天边一浪推着一浪压到目标身前，浪头叠着浪头层层拍击，被连续浪势推中的人一路退开，步履越压越沉。",
                TechniqueId.Ranged, "sprite_272", 9, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterUndertow", 0x122636,
                2.4f, 3.4f, 2.4f,
                "slowness", 3.5f, 5.0f),

            // 变化技 · 无尽海·延脉：海水一线连一线缠上目标脉络，绵延不绝地浸蚀，被缠住的人气力随延脉一丝一丝磨去，护势也跟着一层一层松脱。
            new TechniqueRow(
                "tq_wujinhai_yanmai", "无尽海·延脉", "Endless Sea: Draining Vein",
                "海水一线连一线缠上目标脉络，绵延不绝地浸蚀，被缠住的人气力随延脉一丝一丝磨去，护势也跟着一层一层松脱。",
                TechniqueId.Hex, "sprite_272", 10, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "WaterVoidsea", "WaterUndertow", 0x0F1726,
                2.45f, 3.6f, 3.6f,
                "weakened", 4.0f, 9.0f),

            // 控制技 · 无尽海·无涯：承用者贴海踏前，一记无涯水劲贴身横斩，劲势不像一招使尽，倒像后头还有千重水跟着，对方接招时被压得身形一滞。
            new TechniqueRow(
                "tq_wujinhai_wuya", "无尽海·无涯", "Endless Sea: Shoreless",
                "承用者贴海踏前，一记无涯水劲贴身横斩，劲势不像一招使尽，倒像后头还有千重水跟着，对方接招时被压得身形一滞。",
                TechniqueId.Melee, "sprite_272", 11, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterVoidsea", "WaterUndertow", 0x1A384E,
                2.5f, 2.8f, 2.4f,
                "slow", 3.0f, 7.0f),

            // 护体技 · 无尽海·浮身：承用者脚下浮起一片无尽海面托住自身，浮水沉稳不散，来袭之力落进海里便被绵水层层卸掉，人随波浮而不倾。
            new TechniqueRow(
                "tq_wujinhai_fushen", "无尽海·浮身", "Endless Sea: Buoy Self",
                "承用者脚下浮起一片无尽海面托住自身，浮水沉稳不散，来袭之力落进海里便被绵水层层卸掉，人随波浮而不倾。",
                TechniqueId.Boon, "sprite_272", 12, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterUndertow", 0x264E66,
                2.2f, 2.8f, 3.8f,
                "shield", 4.0f, 10.0f),

            // 特征技 · 无尽海·连天：落处四面海面一齐涨起，一直漫到天边，无边水势连绵压来，域内之人被层层海意裹住，步履与气力都被无尽水势磨滞。
            new TechniqueRow(
                "tq_wujinhai_liantian", "无尽海·连天", "Endless Sea: Sky Reach",
                "落处四面海面一齐涨起，一直漫到天边，无边水势连绵压来，域内之人被层层海意裹住，步履与气力都被无尽水势磨滞。",
                TechniqueId.Summon, "sprite_272", 13, 6,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterVoidsea", "WaterUndertow", 0x080D16,
                2.7f, 5.2f, 5.0f,
                "slowness", 4.5f, 14.0f),

            // 普攻起手 · 水鞭·抽浪：掌心抽出一线水鞭横着甩出去，鞭梢掠过之处地面洇湿，脚下黏滞难行。
            new TechniqueRow(
                "tq_shuibian_choulang", "水鞭·抽浪", "Water Whip: Lash the Wave",
                "掌心抽出一线水鞭横着甩出去，鞭梢掠过之处地面洇湿，脚下黏滞难行。",
                TechniqueId.Ranged, "sprite_273", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterStream", "WaterDew", 0x5FB4E6,
                1.05f, 2.2f, 1.6f,
                "slowness", 1.8f, 4.0f),

            // 控制技 · 水鞭·缠腕：水鞭不再抽打，改而贴着腕子绕上三圈，越收越紧，被缠住的手一时抬不起来。
            new TechniqueRow(
                "tq_shuibian_chanwan", "水鞭·缠腕", "Water Whip: Bind the Wrist",
                "水鞭不再抽打，改而贴着腕子绕上三圈，越收越紧，被缠住的手一时抬不起来。",
                TechniqueId.Hex, "sprite_273", 2, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterStream", "WaterDew", 0x4FA8E0,
                0.98f, 2.4f, 2.0f,
                "ds_rooted", 1.8f, 8.0f),

            // 特征技 · 水鞭·连响：一鞭甩出并不收手，鞭身在水面上连点三下，每一响都溅起一串水珠打向对面。
            new TechniqueRow(
                "tq_shuibian_lianxiang", "水鞭·连响", "Water Whip: Crack of Three",
                "一鞭甩出并不收手，鞭身在水面上连点三下，每一响都溅起一串水珠打向对面。",
                TechniqueId.Ranged, "sprite_273", 2, 1,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterStream", "WaterDew", 0x4FA8E0,
                1.15f, 2.8f, 1.8f,
                "slowness", 2.0f, 9.0f),

            // 变化技 · 水鞭·回抽：水鞭去势未尽忽然倒卷而回，自人背后斜斜抽落，湿冷之气顺着脊背钻进骨头。
            new TechniqueRow(
                "tq_shuibian_huichou", "水鞭·回抽", "Water Whip: Backlash",
                "水鞭去势未尽忽然倒卷而回，自人背后斜斜抽落，湿冷之气顺着脊背钻进骨头。",
                TechniqueId.Melee, "sprite_273", 3, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterStream", "WaterDew", 0x5FB4E6,
                1.2f, 2.4f, 1.4f,
                "weakened", 2.0f, 6.0f),

            // 护体技 · 水鞭·盘身护：水鞭绕身盘成三匝，鞭身贴着衣袍缓缓游走，来招落在上面只溅起一圈水花。
            new TechniqueRow(
                "tq_shuibian_pansheng", "水鞭·盘身护", "Water Whip: Coil Guard",
                "水鞭绕身盘成三匝，鞭身贴着衣袍缓缓游走，来招落在上面只溅起一圈水花。",
                TechniqueId.Boon, "sprite_273", 4, 1,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterStream", "WaterDew", 0x6FC4F0,
                1.05f, 2.0f, 2.6f,
                "shield", 2.5f, 12.0f),

            // 普攻起手 · 水蛇·吐信：水蛇昂首一弹，自口中吐出一线水箭，又快又细，中者肌肤一寒、动作慢了半拍。
            new TechniqueRow(
                "tq_she_tuxin", "水蛇·吐信", "Water Serpent: Tongue Flick",
                "水蛇昂首一弹，自口中吐出一线水箭，又快又细，中者肌肤一寒、动作慢了半拍。",
                TechniqueId.Ranged, "sprite_274", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterNeedle", 0x4FA8E0,
                1.25f, 2.4f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 水蛇·绕足：水蛇落在地上潜行数步，忽自脚边绕起，把双踝缠在一处，人一时挪不动脚。
            new TechniqueRow(
                "tq_she_raozu", "水蛇·绕足", "Water Serpent: Ankle Coil",
                "水蛇落在地上潜行数步，忽自脚边绕起，把双踝缠在一处，人一时挪不动脚。",
                TechniqueId.Hex, "sprite_274", 3, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterStream", "WaterNeedle", 0x4FA8E0,
                1.15f, 2.8f, 2.2f,
                "slowness", 2.2f, 8.0f),

            // 特征技 · 水蛇·环咬：水蛇绕目标盘成一圈，蛇首沿圈连咬数口，每一口都抽走三分气力。
            new TechniqueRow(
                "tq_she_huanyao", "水蛇·环咬", "Water Serpent: Ring Bite",
                "水蛇绕目标盘成一圈，蛇首沿圈连咬数口，每一口都抽走三分气力。",
                TechniqueId.Ranged, "sprite_274", 3, 2,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterStream", "WaterNeedle", 0x4FA8E0,
                1.4f, 3.0f, 1.8f,
                "weakened", 2.2f, 9.0f),

            // 变化技 · 水蛇·蜕皮：水蛇原地蜕下一层透明水皮，真身已顺着湿痕滑出数步，留下一张空蛇壳。
            new TechniqueRow(
                "tq_she_tuipi", "水蛇·蜕皮", "Water Serpent: Shed Skin",
                "水蛇原地蜕下一层透明水皮，真身已顺着湿痕滑出数步，留下一张空蛇壳。",
                TechniqueId.Mobility, "sprite_274", 4, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterNeedle", 0x6FC4F0,
                1.0f, 2.2f, 1.6f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 水蛇·缠颈：水蛇身子骤长，顺着肩头攀上去在颈间缠紧，勒得人喘不上气，手脚也跟着僵住。
            new TechniqueRow(
                "tq_she_chanjing", "水蛇·缠颈", "Water Serpent: Throat Coil",
                "水蛇身子骤长，顺着肩头攀上去在颈间缠紧，勒得人喘不上气，手脚也跟着僵住。",
                TechniqueId.Hex, "sprite_274", 5, 2,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterStream", "WaterNeedle", 0x2F8CD0,
                1.75f, 3.2f, 2.6f,
                "ds_rooted", 2.4f, 12.0f),

            // 普攻起手 · 水蟒·盘落：水蟒自半空盘落，身子砸在地上摊成一片水泽，水头四面漫开，把周围都泡软了。
            new TechniqueRow(
                "tq_mang_panluo", "水蟒·盘落", "Water Python: Coil Drop",
                "水蟒自半空盘落，身子砸在地上摊成一片水泽，水头四面漫开，把周围都泡软了。",
                TechniqueId.Ranged, "sprite_275", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterStream", "WaterCurrent", 0x3F9AD8,
                1.5f, 3.0f, 2.0f,
                "slowness", 2.2f, 5.0f),

            // 控制技 · 水蟒·绞缠：水蟒贴着目标盘上三匝，蛇身越缠越紧，被缠住的人脚底生根，挣得满身是水。
            new TechniqueRow(
                "tq_mang_jiaochan", "水蟒·绞缠", "Water Python: Constrict",
                "水蟒贴着目标盘上三匝，蛇身越缠越紧，被缠住的人脚底生根，挣得满身是水。",
                TechniqueId.Hex, "sprite_275", 4, 3,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterStream", "WaterCurrent", 0x3F9AD8,
                1.45f, 3.2f, 2.8f,
                "ds_rooted", 2.6f, 9.0f),

            // 特征技 · 水蟒·吞浪：水蟒张口吸满一肚子水，再一口喷出去，水团砸开时把人的气力也冲散一半。
            new TechniqueRow(
                "tq_mang_tunlang", "水蟒·吞浪", "Water Python: Swallow Wave",
                "水蟒张口吸满一肚子水，再一口喷出去，水团砸开时把人的气力也冲散一半。",
                TechniqueId.Ranged, "sprite_275", 4, 3,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterStream", "WaterCurrent", 0x2F8CD0,
                1.65f, 3.4f, 2.0f,
                "weakened", 2.4f, 10.0f),

            // 变化技 · 水蟒·潜行：水蟒沉入湿地，顺着水痕潜游出去，起身时已在人侧，浑身水气还没散去。
            new TechniqueRow(
                "tq_mang_qianxing", "水蟒·潜行", "Water Python: Slither Under",
                "水蟒沉入湿地，顺着水痕潜游出去，起身时已在人侧，浑身水气还没散去。",
                TechniqueId.Mobility, "sprite_275", 5, 3,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterCurrent", 0x6FC4F0,
                1.2f, 3.0f, 1.8f,
                "dodge", 2.2f, 9.0f),

            // 终结技 · 水蟒·盘牢：水蟒把目标连同方圆数步一并盘在当中，蛇身层层收紧，圈里的人连抬手都难。
            new TechniqueRow(
                "tq_mang_panlao", "水蟒·盘牢", "Water Python: Coil Prison",
                "水蟒把目标连同方圆数步一并盘在当中，蛇身层层收紧，圈里的人连抬手都难。",
                TechniqueId.Hex, "sprite_275", 6, 3,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterStream", "WaterCurrent", 0x2F8CD0,
                2.0f, 3.6f, 3.2f,
                "ds_rooted", 2.8f, 14.0f),

            // 普攻起手 · 水蛟·出水：水蛟自水中跃起，带起一道水墙拍向对面，浪头落下时人已站在没过脚踝的水里。
            new TechniqueRow(
                "tq_jiao_chushui", "水蛟·出水", "Water Jiao: Rise from Water",
                "水蛟自水中跃起，带起一道水墙拍向对面，浪头落下时人已站在没过脚踝的水里。",
                TechniqueId.Ranged, "sprite_276", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterTide", 0x2F8CD0,
                1.8f, 3.4f, 2.2f,
                "slowness", 2.4f, 5.0f),

            // 特征技 · 水蛟·扑爪：水蛟凌空探爪，五道水刃自爪尖斜斜劈下，落处水花四溅，中者衣甲俱裂。
            new TechniqueRow(
                "tq_jiao_puzhua", "水蛟·扑爪", "Water Jiao: Claw Dive",
                "水蛟凌空探爪，五道水刃自爪尖斜斜劈下，落处水花四溅，中者衣甲俱裂。",
                TechniqueId.Melee, "sprite_276", 5, 4,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterCurrent", "WaterTide", 0x2F8CD0,
                2.0f, 3.4f, 2.0f,
                "weakened", 2.6f, 9.0f),

            // 控制技 · 水蛟·盘云：水蛟绕着目标盘旋数匝，卷起的水涡把人的步子一圈圈拖慢，怎么也走不出那片湿印。
            new TechniqueRow(
                "tq_jiao_panyun", "水蛟·盘云", "Water Jiao: Coil the Cloud",
                "水蛟绕着目标盘旋数匝，卷起的水涡把人的步子一圈圈拖慢，怎么也走不出那片湿印。",
                TechniqueId.Hex, "sprite_276", 5, 4,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterTide", 0x4FA8E0,
                1.9f, 3.8f, 2.8f,
                "slowness", 2.8f, 11.0f),

            // 身法技 · 水蛟·摆尾：水蛟长尾横里一摆，扫开身前一片水雾，承用者借势侧移，来招只打到一尾巴残水。
            new TechniqueRow(
                "tq_jiao_baiwei", "水蛟·摆尾", "Water Jiao: Tail Sweep",
                "水蛟长尾横里一摆，扫开身前一片水雾，承用者借势侧移，来招只打到一尾巴残水。",
                TechniqueId.Mobility, "sprite_276", 6, 4,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterTide", 0x6FC4F0,
                1.4f, 3.4f, 1.8f,
                "dodge", 2.4f, 10.0f),

            // 终结技 · 水蛟·翻江：水蛟一头扎进地里，片刻间整片地面的积水翻卷而起，轰然拍下，把人都冲得站不住。
            new TechniqueRow(
                "tq_jiao_fanjiang", "水蛟·翻江", "Water Jiao: River Overturned",
                "水蛟一头扎进地里，片刻间整片地面的积水翻卷而起，轰然拍下，把人都冲得站不住。",
                TechniqueId.Ranged, "sprite_276", 7, 4,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterCurrent", "WaterTide", 0x1F6FB8,
                2.35f, 4.2f, 3.0f,
                "slowness", 3.4f, 16.0f),

            // 普攻起手 · 水轮·转缘：水轮贴着身体转开，轮缘扫过之处水珠四溅，近身的人都觉得脚下发滑、身子发沉。
            new TechniqueRow(
                "tq_lun_zhuanyuan", "水轮·转缘", "Water Wheel: Spinning Rim",
                "水轮贴着身体转开，轮缘扫过之处水珠四溅，近身的人都觉得脚下发滑、身子发沉。",
                TechniqueId.Ranged, "sprite_277", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterCurrent", "WaterMist", 0x59B6E8,
                2.0f, 3.2f, 2.2f,
                "slowness", 2.4f, 5.0f),

            // 护体技 · 水轮·磨身：水轮绕身越转越密，织成一层旋转的水衣，来力打上去顺着轮势被带偏。
            new TechniqueRow(
                "tq_lun_moshen", "水轮·磨身", "Water Wheel: Grinding Guard",
                "水轮绕身越转越密，织成一层旋转的水衣，来力打上去顺着轮势被带偏。",
                TechniqueId.Boon, "sprite_277", 6, 5,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterMist", 0x6FC4F0,
                1.9f, 3.0f, 3.2f,
                "shield", 3.2f, 11.0f),

            // 控制技 · 水轮·截腕：水轮边缘突地探出一截轮齿，咬住来人的手腕就地一转，把人钉在原地。
            new TechniqueRow(
                "tq_lun_jiewan", "水轮·截腕", "Water Wheel: Rim Snare",
                "水轮边缘突地探出一截轮齿，咬住来人的手腕就地一转，把人钉在原地。",
                TechniqueId.Hex, "sprite_277", 6, 5,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterMist", 0x4FA8E0,
                1.85f, 3.2f, 2.6f,
                "ds_rooted", 2.8f, 10.0f),

            // 特征技 · 水轮·甩珠：水轮急转，轮缘甩出一串水珠，连珠似的追着人打，颗颗打中都是一个湿印。
            new TechniqueRow(
                "tq_lun_shuaizhu", "水轮·甩珠", "Water Wheel: Bead Barrage",
                "水轮急转，轮缘甩出一串水珠，连珠似的追着人打，颗颗打中都是一个湿印。",
                TechniqueId.Ranged, "sprite_277", 7, 5,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterCurrent", "WaterMist", 0x59B6E8,
                2.1f, 3.4f, 2.2f,
                "slowness", 2.6f, 9.0f),

            // 终结技 · 水轮·回轮：水轮骤停又反方向一转，把近身之水齐齐甩向四面，围成一圈压不散的水障，圈内之人俱被困住。
            new TechniqueRow(
                "tq_lun_huilun", "水轮·回轮", "Water Wheel: Reverse Wheel",
                "水轮骤停又反方向一转，把近身之水齐齐甩向四面，围成一圈压不散的水障，圈内之人俱被困住。",
                TechniqueId.Hex, "sprite_277", 8, 5,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterMist", 0x4FA8E0,
                2.45f, 4.0f, 3.0f,
                "ds_rooted", 3.0f, 15.0f),

            // 普攻起手 · 水翼·初振：水翼一振，翼下甩出数枚水刃，贴着地面掠向对面，落处溅开一片湿雾。
            new TechniqueRow(
                "tq_yi_chuzhen", "水翼·初振", "Water Wing: First Beat",
                "水翼一振，翼下甩出数枚水刃，贴着地面掠向对面，落处溅开一片湿雾。",
                TechniqueId.Ranged, "sprite_278", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterMist", "WaterCurrent", 0x6FC4F0,
                2.2f, 3.0f, 2.0f,
                "slowness", 2.2f, 5.0f),
        };
    }
}
