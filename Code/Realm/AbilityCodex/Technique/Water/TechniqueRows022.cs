namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 3 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows022
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 回旋·盘转：水线扑出后中途回转，连环扫过对方腿侧，湿冷的劲道一处接一处缠上来。
            new TechniqueRow(
                "tq_huixuan_panzhuan", "回旋·盘转", "Backswirl: Circle Sweep",
                "水线扑出后中途回转，连环扫过对方腿侧，湿冷的劲道一处接一处缠上来。",
                TechniqueId.Ranged, "sprite_189", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterCurrent", "WaterRipple", 0x5EA8D8,
                0.66f, 1.7f, 1.6f,
                "slow", 2.0f, 4.5f),

            // 控制技 · 回旋·缠足：水流绕着对方打一个旋再收口，把裤脚浸得透湿，步子被弯成的水扣缠住。
            new TechniqueRow(
                "tq_huixuan_raozu", "回旋·缠足", "Backswirl: Wrap Foot",
                "水流绕着对方打一个旋再收口，把裤脚浸得透湿，步子被弯成的水扣缠住。",
                TechniqueId.Hex, "sprite_189", 3, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterRipple", 0x7CC4D0,
                0.6f, 1.9f, 2.4f,
                "slowness", 3.0f, 8.0f),

            // 终结技 · 跌水·落下：把水拎起再骤然放下，一道垂落的水束压向目标，落差砸下，余力顺着衣缝往下淌。
            new TechniqueRow(
                "tq_dieshui_luoxia", "跌水·落下", "Cascade: Drop Down",
                "把水拎起再骤然放下，一道垂落的水束压向目标，落差砸下，余力顺着衣缝往下淌。",
                TechniqueId.Ranged, "sprite_190", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterStream", "WaterDeluge", 0x4E93C4,
                0.85f, 2.0f, 1.8f,
                "weakened", 2.5f, 6.0f),

            // 特征技 · 跌水·碰击：贴身一圈水波扫出，撞开对方架式，余水浸过衣甲，让那一身力气先软几分。
            new TechniqueRow(
                "tq_dieshui_pengji", "跌水·碰击", "Cascade: Close Wave",
                "贴身一圈水波扫出，撞开对方架式，余水浸过衣甲，让那一身力气先软几分。",
                TechniqueId.Melee, "sprite_190", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterStream", "WaterDeluge", 0x5EA8D8,
                0.78f, 1.8f, 1.2f,
                "slowness", 3.0f, 5.5f),

            // 普攻起手 · 骤雨·扫落：抬手撒落一片积雨，雨点密而短，当头淋在目标身上，连片的湿意把脚步浸得迟缓。
            new TechniqueRow(
                "tq_zhouyu_saodang", "骤雨·扫落", "Cloudburst: Scatter Rain",
                "抬手撒落一片积雨，雨点密而短，当头淋在目标身上，连片的湿意把脚步浸得迟缓。",
                TechniqueId.Ranged, "sprite_191", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterMist", 0x7CC4D0,
                0.6f, 1.6f, 1.5f,
                "slowness", 2.0f, 4.0f),

            // 特征技 · 骤雨·浸湿：雨意贴着地面洇开一层，踩过的人鞋袜渐湿，脚步被黏在原地，一时提不快。
            new TechniqueRow(
                "tq_zhouyu_chilin", "骤雨·浸湿", "Cloudburst: Soak Ground",
                "雨意贴着地面洇开一层，踩过的人鞋袜渐湿，脚步被黏在原地，一时提不快。",
                TechniqueId.Hex, "sprite_191", 2, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterMist", 0x8FC9DC,
                0.55f, 2.2f, 3.0f,
                "slow", 3.0f, 7.0f),

            // 护体技 · 雨幕·垂帘：身前牵起一道垂落水帘，薄水膜贴着身侧流转，扑来的力道穿过帘幕便滞了半分。
            new TechniqueRow(
                "tq_yumu_chuilian", "雨幕·垂帘", "Rain Curtain: Hang Veil",
                "身前牵起一道垂落水帘，薄水膜贴着身侧流转，扑来的力道穿过帘幕便滞了半分。",
                TechniqueId.Boon, "sprite_192", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterRipple", 0x61AEBE,
                0.62f, 1.6f, 3.0f,
                "shield", 3.0f, 8.0f),

            // 控制技 · 雨幕·滞步：水帘往外一铺，挂在对方去路之前，湿冷的布幕缠住步子，往前迈都费些劲。
            new TechniqueRow(
                "tq_yumu_zhubu", "雨幕·滞步", "Rain Curtain: Hold Step",
                "水帘往外一铺，挂在对方去路之前，湿冷的布幕缠住步子，往前迈都费些劲。",
                TechniqueId.Hex, "sprite_192", 3, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterMist", "WaterRipple", 0x7CC4D0,
                0.58f, 2.0f, 3.2f,
                "slowness", 3.0f, 7.5f),

            // 终结技 · 檐瀑·贯垂：水拢成一线自高处垂落，像一道细瀑压向目标肩背，不断的水劲把人肩头压沉。
            new TechniqueRow(
                "tq_yanpu_guanchui", "檐瀑·贯垂", "Eave Fall: Press Down",
                "水拢成一线自高处垂落，像一道细瀑压向目标肩背，不断的水劲把人肩头压沉。",
                TechniqueId.Ranged, "sprite_193", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterDeluge", "WaterStream", 0x4C96AC,
                0.88f, 2.2f, 2.0f,
                "slowness", 3.0f, 6.0f),

            // 特征技 · 檐瀑·压低：檐口垂水在前方连成一道软壁，拦在对方进退之间，潮气漫上去，臂力都松了些。
            new TechniqueRow(
                "tq_yanpu_yadi", "檐瀑·压低", "Eave Fall: Soft Wall",
                "檐口垂水在前方连成一道软壁，拦在对方进退之间，潮气漫上去，臂力都松了些。",
                TechniqueId.Hex, "sprite_193", 4, 3,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterStream", 0x61AEBE,
                0.72f, 2.6f, 3.4f,
                "weakened", 3.0f, 8.0f),

            // 控制技 · 溺息·封息：一蓬水意封在对方口鼻之前，像被按进浅水里，呼吸提不上来，胸口发空发软。
            new TechniqueRow(
                "tq_nixi_fengxi", "溺息·封息", "Drowning Breath: Seal Air",
                "一蓬水意封在对方口鼻之前，像被按进浅水里，呼吸提不上来，胸口发空发软。",
                TechniqueId.Hex, "sprite_194", 1, 1,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterAbyss", 0x567290,
                0.6f, 1.8f, 2.6f,
                "weakened", 2.5f, 7.0f),

            // 特征技 · 溺息·贯气：水劲顺着一缕气缠上去，滞在对方喉头之间，气息断续，动作也跟着慢了半拍。
            new TechniqueRow(
                "tq_nixi_guanqi", "溺息·贯气", "Drowning Breath: Clog Breath",
                "水劲顺着一缕气缠上去，滞在对方喉头之间，气息断续，动作也跟着慢了半拍。",
                TechniqueId.Ranged, "sprite_194", 2, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "WaterUndertow", "WaterAbyss", 0x6E8CA4,
                0.55f, 1.6f, 2.4f,
                "slow", 2.0f, 5.0f),

            // 普攻起手 · 呛水·溅咽：一蓬冷水直送向对方面门，溅进气道，喉头骤然一紧，手中的架势先散了半截。
            new TechniqueRow(
                "tq_qiangshui_kejian", "呛水·溅咽", "Choke Water: Splash Throat",
                "一蓬冷水直送向对方面门，溅进气道，喉头骤然一紧，手中的架势先散了半截。",
                TechniqueId.Ranged, "sprite_195", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterAbyss", "WaterUndertow", 0x475A7C,
                0.68f, 1.5f, 1.6f,
                "slow", 2.5f, 4.5f),

            // 控制技 · 呛水·散力：冷水在对方喉间盘绕不散，咳也咳不出，周身力气被这一阵呛劲抽去几分。
            new TechniqueRow(
                "tq_qiangshui_saoruan", "呛水·散力", "Choke Water: Drain Strength",
                "冷水在对方喉间盘绕不散，咳也咳不出，周身力气被这一阵呛劲抽去几分。",
                TechniqueId.Hex, "sprite_195", 3, 2,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterUndertow", 0x567290,
                0.62f, 1.9f, 2.8f,
                "weakened", 3.0f, 7.5f),

            // 控制技 · 沉足·下陷：脚下水意往下一沉，湿软的力道拖住两脚，对方越挣扎，步子越往泥里陷。
            new TechniqueRow(
                "tq_chenzu_xiachen", "沉足·下陷", "Sinking Feet: Drag Under",
                "脚下水意往下一沉，湿软的力道拖住两脚，对方越挣扎，步子越往泥里陷。",
                TechniqueId.Hex, "sprite_196", 3, 3,
                AbilityCostKind.Soul, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterVoidsea", 0x3A4462,
                0.74f, 2.2f, 3.4f,
                "ds_rooted", 3.0f, 8.0f),

            // 终结技 · 沉足·拖沉：贴身一记沉水撞出，把对方重心压歪，余水裹住足踝，落步时像踩进软泥。
            new TechniqueRow(
                "tq_chenzu_tuocha", "沉足·拖沉", "Sinking Feet: Off Balance",
                "贴身一记沉水撞出，把对方重心压歪，余水裹住足踝，落步时像踩进软泥。",
                TechniqueId.Melee, "sprite_196", 4, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterUndertow", "WaterVoidsea", 0x475A7C,
                0.82f, 1.8f, 1.4f,
                "weakened", 3.0f, 6.0f),

            // 控制技 · 泥沼·黏住：一摊稀泥浆在脚下铺开，贴着足踝慢慢沾上来，踩上去的人步子被黏住，越动越沉。
            new TechniqueRow(
                "tq_nizhao_nizhu", "泥沼·黏住", "Mire: Stick Ankle",
                "一摊稀泥浆在脚下铺开，贴着足踝慢慢沾上来，踩上去的人步子被黏住，越动越沉。",
                TechniqueId.Hex, "sprite_197", 1, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterRipple", "WaterUndertow", 0x6E8CA4,
                0.58f, 2.0f, 3.0f,
                "slowness", 3.0f, 7.0f),

            // 特征技 · 泥沼·泡浆：一团湿浆泼向目标，落在衣甲上洇开，潮气慢慢浸进去，手脚都跟着发黏。
            new TechniqueRow(
                "tq_nizhao_paojiang", "泥沼·泡浆", "Mire: Slurry Splash",
                "一团湿浆泼向目标，落在衣甲上洇开，潮气慢慢浸进去，手脚都跟着发黏。",
                TechniqueId.Ranged, "sprite_197", 2, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterRipple", "WaterUndertow", 0x89A6BC,
                0.54f, 1.8f, 2.6f,
                "slow", 2.5f, 6.0f),

            // 控制技 · 陷足·绊踝：泥浆在对方脚下陷成一个窝，足踝先被包住，再往上扣住小腿，身形一歪失了重心。
            new TechniqueRow(
                "tq_xianzu_xianban", "陷足·绊踝", "Sinking Step: Trap Shin",
                "泥浆在对方脚下陷成一个窝，足踝先被包住，再往上扣住小腿，身形一歪失了重心。",
                TechniqueId.Hex, "sprite_198", 2, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterRipple", 0x5C7898,
                0.66f, 2.2f, 3.4f,
                "ds_rooted", 3.0f, 8.0f),

            // 身法技 · 陷足·侧退：借着泥湿的滑劲侧身退开半步，脚下像贴了水片，避开正面压过来的势头。
            new TechniqueRow(
                "tq_xianzu_cedui", "陷足·侧退", "Sinking Step: Side Slip",
                "借着泥湿的滑劲侧身退开半步，脚下像贴了水片，避开正面压过来的势头。",
                TechniqueId.Mobility, "sprite_198", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterRipple", 0x7591AC,
                0.52f, 1.6f, 1.4f,
                "dodge", 2.0f, 7.0f),

            // 特征技 · 淤积·阻塞：细沙浊水沉到对方脚边与经脉里，一层层淤上去，动作被泥沙垫得迟滞，抬手都沉。
            new TechniqueRow(
                "tq_yuji_zhusai", "淤积·阻塞", "Silt: Block Flow",
                "细沙浊水沉到对方脚边与经脉里，一层层淤上去，动作被泥沙垫得迟滞，抬手都沉。",
                TechniqueId.Hex, "sprite_199", 3, 3,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterRipple", "WaterVoidsea", 0x4A5F84,
                0.72f, 2.0f, 3.6f,
                "weakened", 3.0f, 8.0f),

            // 终结技 · 淤积·沉垒：一团淤积的浊水崩开砸向目标，泥沙裹着水劲撞上心口，震得对方气息一滞。
            new TechniqueRow(
                "tq_yuji_chenlei", "淤积·沉垒", "Silt: Slump Hit",
                "一团淤积的浊水崩开砸向目标，泥沙裹着水劲撞上心口，震得对方气息一滞。",
                TechniqueId.Ranged, "sprite_199", 4, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterRipple", "WaterVoidsea", 0x567290,
                0.8f, 2.0f, 1.8f,
                "slow", 3.0f, 6.0f),

            // 护体技 · 雾障·笼罩：寒雾笼到自身四周，轮廓在雾里虚开，自身随雾势滑开半步，旁人一时尚辨不清落点。
            new TechniqueRow(
                "tq_wuzhang_longzhao", "雾障·笼罩", "Fog Bank: Veil Self",
                "寒雾笼到自身四周，轮廓在雾里虚开，自身随雾势滑开半步，旁人一时尚辨不清落点。",
                TechniqueId.Boon, "sprite_200", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterMist", "WaterRipple", 0x89A6BC,
                0.6f, 1.8f, 3.0f,
                "dodge", 2.5f, 8.0f),

            // 控制技 · 雾障·迷昧：薄雾漫到对方身前，把远近磨白，视线被潮气糊住，踏出的步子犹疑慢了下来。
            new TechniqueRow(
                "tq_wuzhang_mihui", "雾障·迷昧", "Fog Bank: Cloud Sight",
                "薄雾漫到对方身前，把远近磨白，视线被潮气糊住，踏出的步子犹疑慢了下来。",
                TechniqueId.Hex, "sprite_200", 2, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterMist", "WaterRipple", 0xA6C0D2,
                0.56f, 2.2f, 3.2f,
                "slowness", 3.0f, 7.0f),

            // 身法技 · 迷津·错路：踏入一段雾中岔路，身形借水汽滑开，左右一错便避开原来的位置，叫人追错方向。
            new TechniqueRow(
                "tq_mijin_cuolu", "迷津·错路", "Lost Ford: Wrong Turn",
                "踏入一段雾中岔路，身形借水汽滑开，左右一错便避开原来的位置，叫人追错方向。",
                TechniqueId.Mobility, "sprite_201", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterMist", "WaterCurrent", 0x7591AC,
                0.54f, 1.8f, 1.6f,
                "dodge", 2.5f, 7.0f),

            // 控制技 · 迷津·误路：雾意缠上对方脚边，把方向泡软，眼前岔道交错，步子踏出去，自己先迟疑三分。
            new TechniqueRow(
                "tq_mijin_huanglu", "迷津·误路", "Lost Ford: Blur Way",
                "雾意缠上对方脚边，把方向泡软，眼前岔道交错，步子踏出去，自己先迟疑三分。",
                TechniqueId.Hex, "sprite_201", 3, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterMist", "WaterCurrent", 0x89A6BC,
                0.64f, 2.4f, 3.4f,
                "slowness", 3.0f, 8.0f),

            // 特征技 · 水汽·腾绕：薄雾贴着皮肉蒸腾不散，潮意浸进衣甲，对方力气被一点点泡软，动作渐渐发沉。
            new TechniqueRow(
                "tq_shuiqi_tengrao", "水汽·腾绕", "Vapor: Steal Strength",
                "薄雾贴着皮肉蒸腾不散，潮意浸进衣甲，对方力气被一点点泡软，动作渐渐发沉。",
                TechniqueId.Hex, "sprite_202", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterMist", "WaterDew", 0x567290,
                0.7f, 2.4f, 3.6f,
                "weakened", 3.0f, 7.5f),

            // 护体技 · 水汽·润膜：一层水汽在身侧凝成薄润的膜，贴着皮肉流转，替自身兜住一两分擦碰与湿冷。
            new TechniqueRow(
                "tq_shuiqi_runmo", "水汽·润膜", "Vapor: Moist Film",
                "一层水汽在身侧凝成薄润的膜，贴着皮肉流转，替自身兜住一两分擦碰与湿冷。",
                TechniqueId.Boon, "sprite_202", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterDew", 0x6E8CA4,
                0.66f, 1.8f, 3.2f,
                "shield", 3.0f, 8.0f),

            // 普攻起手 · 漏雨·滴落：檐角一滴积水坠下，直点向目标肩头，凉而不轻，正落在衣料上洇出一小片湿痕。
            new TechniqueRow(
                "tq_louyu_diduo", "漏雨·滴落", "Leak Rain: Drip Drop",
                "檐角一滴积水坠下，直点向目标肩头，凉而不轻，正落在衣料上洇出一小片湿痕。",
                TechniqueId.Ranged, "sprite_203", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterRipple", 0x75B1C8,
                0.78f, 1.4f, 1.4f,
                "slow", 2.0f, 4.5f),

            // 特征技 · 漏雨·沾湿：断续的水滴连成一片，沾在对方袖口与裤脚，湿意慢慢洇开，脚步也跟着发沉。
            new TechniqueRow(
                "tq_louyu_chilin", "漏雨·沾湿", "Leak Rain: Wet Hem",
                "断续的水滴连成一片，沾在对方袖口与裤脚，湿意慢慢洇开，脚步也跟着发沉。",
                TechniqueId.Hex, "sprite_203", 4, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDew", "WaterRipple", 0x8FC9DC,
                0.66f, 1.8f, 3.0f,
                "slowness", 3.0f, 7.0f),

            // 普攻起手 · 江河·导流：一线长河贴着地面推出，卷起草皮碎石，直撞目标膝弯，把人带偏半步。
            new TechniqueRow(
                "tq_jianghe_daoliu", "江河·导流", "Great River: Guiding Flow",
                "一线长河贴着地面推出，卷起草皮碎石，直撞目标膝弯，把人带偏半步。",
                TechniqueId.Ranged, "sprite_204", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterStream", "WaterCurrent", 0x6FB6E8,
                0.68f, 1.6f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 特征技 · 江河·卷沙：浑水裹着泥沙旋向目标，沾住衣摆脚踝，力道泡软，使人拔步发沉。
            new TechniqueRow(
                "tq_jianghe_juansha", "江河·卷沙", "Great River: Sand Sweep",
                "浑水裹着泥沙旋向目标，沾住衣摆脚踝，力道泡软，使人拔步发沉。",
                TechniqueId.Hex, "sprite_204", 2, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterStream", "WaterCurrent", 0x5FA8D8,
                0.72f, 1.8f, 2.4f,
                "weakened", 2.5f, 7.0f),

            // 护体技 · 江河·稳岸：水在身周凝成一道岸形水膜，替人兜住擦碰，借流势把身后靠稳。
            new TechniqueRow(
                "tq_jianghe_wenan", "江河·稳岸", "Great River: Bank Guard",
                "水在身周凝成一道岸形水膜，替人兜住擦碰，借流势把身后靠稳。",
                TechniqueId.Boon, "sprite_204", 2, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterStream", "WaterCurrent", 0x8FD0F0,
                0.7f, 1.5f, 2.6f,
                "shield", 2.5f, 8.0f),

            // 普攻起手 · 河湾·抱弯：水势在前方抱成弯弧，从两侧斜斜卷向目标，借回旋把来力卸到一边。
            new TechniqueRow(
                "tq_hewan_baowan", "河湾·抱弯", "River Bend: Hold Curve",
                "水势在前方抱成弯弧，从两侧斜斜卷向目标，借回旋把来力卸到一边。",
                TechniqueId.Ranged, "sprite_205", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterRipple", 0x7FC2E8,
                0.75f, 1.8f, 1.8f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 河湾·回旋：湾心旋力骤紧，绕着目标打一个回旋，把脚步缠得发滞，身形跟着打转。
            new TechniqueRow(
                "tq_hewan_huixuan", "河湾·回旋", "River Bend: Back Spiral",
                "湾心旋力骤紧，绕着目标打一个回旋，把脚步缠得发滞，身形跟着打转。",
                TechniqueId.Hex, "sprite_205", 3, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterCurrent", "WaterRipple", 0x5FA8D8,
                0.8f, 2.0f, 2.6f,
                "slowness", 2.5f, 8.0f),

            // 身法技 · 河湾·泊岸：借着湾水回力侧身滑开，脚像泊在岸边一偏，擦着来势让出半步空当。
            new TechniqueRow(
                "tq_hewan_bokan", "河湾·泊岸", "River Bend: Moor Step",
                "借着湾水回力侧身滑开，脚像泊在岸边一偏，擦着来势让出半步空当。",
                TechniqueId.Mobility, "sprite_205", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterRipple", 0x8FD0F0,
                0.66f, 1.6f, 1.4f,
                "dodge", 2.0f, 6.0f),
        };
    }
}
