namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 7 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows026
    {
        internal static readonly TechniqueRow[] All =
        {
            // 终结技 · 归流·抱归：回流从四面合拢把人护住，像水归入湾中，替人兜住最后袭来的力道。
            new TechniqueRow(
                "tq_guiliu_baogui", "归流·抱归", "Homeflow: Hold Home",
                "回流从四面合拢把人护住，像水归入湾中，替人兜住最后袭来的力道。",
                TechniqueId.Boon, "sprite_239", 8, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterStream", "WaterRipple", 0xA9DCEB,
                1.35f, 1.8f, 2.8f,
                "shield", 3.0f, 12.0f),

            // 普攻起手 · 狂澜·推劲：掌下压出一股连贯水流，直撞目标胸腹，力道随浪续上，对方脚下一滞，慢了半拍。
            new TechniqueRow(
                "tq_kuanglan_tuijin", "狂澜·推劲", "Raging Billow: Push",
                "掌下压出一股连贯水流，直撞目标胸腹，力道随浪续上，对方脚下一滞，慢了半拍。",
                TechniqueId.Ranged, "sprite_240", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterCurrent", "WaterTide", 0x6FB8D8,
                0.9f, 1.6f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 狂澜·缠水：绕出两缕水流缠上对方小腿，顺着腿面往下坠，动作黏滞，挣得越急，缠水勒得越紧。
            new TechniqueRow(
                "tq_kuanglan_chanshui", "狂澜·缠水", "Raging Billow: Knot Water",
                "绕出两缕水流缠上对方小腿，顺着腿面往下坠，动作黏滞，挣得越急，缠水勒得越紧。",
                TechniqueId.Hex, "sprite_240", 2, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterTide", 0x5E97B0,
                0.85f, 1.8f, 2.4f,
                "slow", 2.5f, 7.0f),

            // 护体技 · 狂澜·澜围：身后水流环成半圈浪壁，贴在身侧，替人接住迎面扑来的撞击，浪壁受冲即散，不硬撑。
            new TechniqueRow(
                "tq_kuanglan_lanwei", "狂澜·澜围", "Raging Billow: Crest Ring",
                "身后水流环成半圈浪壁，贴在身侧，替人接住迎面扑来的撞击，浪壁受冲即散，不硬撑。",
                TechniqueId.Boon, "sprite_240", 1, 1,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterTide", 0x8FD0F0,
                1.0f, 1.5f, 3.0f,
                "shield", 3.0f, 8.0f),

            // 终结技 · 狂澜·临面：攒起的浪头齐胸高推到对方面前，拍在护具上震得手臂发麻，筋骨发软，一时提不起气力。
            new TechniqueRow(
                "tq_kuanglan_linmian", "狂澜·临面", "Raging Billow: Face-On",
                "攒起的浪头齐胸高推到对方面前，拍在护具上震得手臂发麻，筋骨发软，一时提不起气力。",
                TechniqueId.Melee, "sprite_240", 3, 1,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterTide", 0x4E7E96,
                1.35f, 2.4f, 2.0f,
                "weakened", 2.5f, 10.0f),

            // 普攻起手 · 怒潮·推涨：潮水推着一股劲直涌上目标，浪头撞在身前，衣摆尽湿，脚步被水势压得往后拖。
            new TechniqueRow(
                "tq_nuchao_tuizhang", "怒潮·推涨", "Angry Tide: Rise",
                "潮水推着一股劲直涌上目标，浪头撞在身前，衣摆尽湿，脚步被水势压得往后拖。",
                TechniqueId.Ranged, "sprite_241", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterCurrent", 0x5E97B0,
                1.0f, 1.9f, 1.8f,
                "slowness", 2.5f, 4.0f),

            // 控制技 · 怒潮·回拖：潮水退时卷住对方脚踝往回拽，两番拉扯，脚下钉在原处，想追上来也难挪动半步。
            new TechniqueRow(
                "tq_nuchao_huituo", "怒潮·回拖", "Angry Tide: Drag Back",
                "潮水退时卷住对方脚踝往回拽，两番拉扯，脚下钉在原处，想追上来也难挪动半步。",
                TechniqueId.Hex, "sprite_241", 3, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterTide", "WaterCurrent", 0x4E7E96,
                0.95f, 2.0f, 2.8f,
                "slow", 2.8f, 7.0f),

            // 身法技 · 怒潮·侧流：借着潮势侧身滑出半丈，身子贴着水面掠开，敌手的扑击擦着衣角落空，自身顺势卸力。
            new TechniqueRow(
                "tq_nuchao_celiu", "怒潮·侧流", "Angry Tide: Side Drift",
                "借着潮势侧身滑出半丈，身子贴着水面掠开，敌手的扑击擦着衣角落空，自身顺势卸力。",
                TechniqueId.Mobility, "sprite_241", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterTide", "WaterCurrent", 0x8FD0F0,
                0.9f, 1.8f, 1.5f,
                "dodge", 1.5f, 6.0f),

            // 终结技 · 怒潮·潮卷：潮头翻卷成一道水刃，贴着地面扫到对方面前，割在护具上迸出湿响，震得对方腕骨发软。
            new TechniqueRow(
                "tq_nuchao_chaojuan", "怒潮·潮卷", "Angry Tide: Curl",
                "潮头翻卷成一道水刃，贴着地面扫到对方面前，割在护具上迸出湿响，震得对方腕骨发软。",
                TechniqueId.Melee, "sprite_241", 4, 2,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterTide", "WaterCurrent", 0x386E86,
                1.5f, 2.6f, 2.2f,
                "weakened", 2.5f, 10.0f),

            // 普攻起手 · 啸浪·箭射：细浪束贴着水面疾射而出，带着低啸撞向目标，水点溅上腿面，腿步一沉，跟进慢了半拍。
            new TechniqueRow(
                "tq_xiaolang_jianshe", "啸浪·箭射", "Howling Wave: Shaft",
                "细浪束贴着水面疾射而出，带着低啸撞向目标，水点溅上腿面，腿步一沉，跟进慢了半拍。",
                TechniqueId.Ranged, "sprite_242", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterCurrent", "WaterUndertow", 0x4E7E96,
                1.1f, 2.0f, 1.8f,
                "slowness", 2.5f, 4.0f),

            // 特征技 · 啸浪·潮音：一声浪啸压向对方耳鼓，音气缠着胸口不散，气力被水声磨去几分，挥掌时力道轻了一截。
            new TechniqueRow(
                "tq_xiaolang_chaoyin", "啸浪·潮音", "Howling Wave: Wave Note",
                "一声浪啸压向对方耳鼓，音气缠着胸口不散，气力被水声磨去几分，挥掌时力道轻了一截。",
                TechniqueId.Hex, "sprite_242", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterUndertow", 0x5E97B0,
                1.05f, 1.9f, 3.0f,
                "weakened", 2.8f, 7.0f),

            // 护体技 · 啸浪·波障：浪头在身前堆成一道湿亮屏障，挡住迎面的击撞，屏障随浪起伏，只承一阵，不与蛮力硬碰。
            new TechniqueRow(
                "tq_xiaolang_bozhang", "啸浪·波障", "Howling Wave: Foam Wall",
                "浪头在身前堆成一道湿亮屏障，挡住迎面的击撞，屏障随浪起伏，只承一阵，不与蛮力硬碰。",
                TechniqueId.Boon, "sprite_242", 3, 3,
                AbilityCostKind.Emotion, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterUndertow", 0x93CDD8,
                1.15f, 1.7f, 3.2f,
                "shield", 3.2f, 8.0f),

            // 终结技 · 啸浪·号首：攒到极处的浪首带着长鸣扑落，整片水幕压向目标，拍得对方肩背一塌，劲力一时泄得干干净净。
            new TechniqueRow(
                "tq_xiaolang_haoshou", "啸浪·号首", "Howling Wave: Howling Crest",
                "攒到极处的浪首带着长鸣扑落，整片水幕压向目标，拍得对方肩背一塌，劲力一时泄得干干净净。",
                TechniqueId.Melee, "sprite_242", 5, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterUndertow", 0x386E86,
                1.6f, 2.8f, 2.4f,
                "weakened", 2.8f, 11.0f),

            // 普攻起手 · 海啸·横推：半面水墙贴着地面横推出去，浪根卷着白沫，扫到之处步伐尽被压沉，只能顿步硬扛这一推。
            new TechniqueRow(
                "tq_haixiao_hengtui", "海啸·横推", "Tsunami: Push",
                "半面水墙贴着地面横推出去，浪根卷着白沫，扫到之处步伐尽被压沉，只能顿步硬扛这一推。",
                TechniqueId.Ranged, "sprite_243", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterTide", 0x386E86,
                1.2f, 2.4f, 2.0f,
                "slowness", 2.8f, 5.0f),

            // 控制技 · 海啸·卷脚：墙根白沫卷成几股水索，缠上对方双足往下坠，挣动间水索越收越紧，一时拔不动脚。
            new TechniqueRow(
                "tq_haixiao_juanjia", "海啸·卷脚", "Tsunami: Sweep Feet",
                "墙根白沫卷成几股水索，缠上对方双足往下坠，挣动间水索越收越紧，一时拔不动脚。",
                TechniqueId.Hex, "sprite_243", 5, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterDeluge", "WaterTide", 0x2E5870,
                1.15f, 2.6f, 3.0f,
                "ds_rooted", 3.0f, 8.0f),

            // 护体技 · 海啸·回环：回身导出海啸余势绕身一圈，湿亮水膜贴在甲外，替主人兜住两侧来袭的撞打，膜散即退。
            new TechniqueRow(
                "tq_haixiao_huichuan", "海啸·回环", "Tsunami: Ring Back",
                "回身导出海啸余势绕身一圈，湿亮水膜贴在甲外，替主人兜住两侧来袭的撞打，膜散即退。",
                TechniqueId.Boon, "sprite_243", 4, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDeluge", "WaterTide", 0x75B1C8,
                1.25f, 1.8f, 3.4f,
                "shield", 3.4f, 9.0f),

            // 终结技 · 海啸·拍营：整面浪墙在目标身前轰然拍落，水压炸开一片，震得对方膝弯一软，护身的劲气被拍散大半。
            new TechniqueRow(
                "tq_haixiao_paiying", "海啸·拍营", "Tsunami: Breakwall",
                "整面浪墙在目标身前轰然拍落，水压炸开一片，震得对方膝弯一软，护身的劲气被拍散大半。",
                TechniqueId.Melee, "sprite_243", 6, 4,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x214460,
                1.75f, 3.2f, 2.6f,
                "weakened", 3.0f, 12.0f),

            // 普攻起手 · 倒海·翻举：脚下水势倒翻而起，一股水柱顶向目标，湿重之力顺着腿面上压，对方迈步时只觉脚底发黏。
            new TechniqueRow(
                "tq_daohai_fanju", "倒海·翻举", "Sea Inversion: Upheaval",
                "脚下水势倒翻而起，一股水柱顶向目标，湿重之力顺着腿面上压，对方迈步时只觉脚底发黏。",
                TechniqueId.Ranged, "sprite_244", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterUndertow", "WaterDeluge", 0x2E5870,
                1.3f, 2.6f, 2.2f,
                "slowness", 2.8f, 5.0f),

            // 控制技 · 倒海·四围：四面水墙同时往中间合拢，把对方圈在一汪回旋水里，进退都撞上水壁，动作被磨得又慢又滞。
            new TechniqueRow(
                "tq_daohai_siwei", "倒海·四围", "Sea Inversion: Four Sides",
                "四面水墙同时往中间合拢，把对方圈在一汪回旋水里，进退都撞上水壁，动作被磨得又慢又滞。",
                TechniqueId.Hex, "sprite_244", 6, 5,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterDeluge", 0x214460,
                1.25f, 2.4f, 3.0f,
                "slow", 3.0f, 8.0f),

            // 护体技 · 倒海·托甲：倒卷的水势在身侧托出一层软甲，湿水卸去落下来的重击，承力之后顺着浪势流散，不留余劲。
            new TechniqueRow(
                "tq_daohai_tuojia", "倒海·托甲", "Sea Inversion: Hold",
                "倒卷的水势在身侧托出一层软甲，湿水卸去落下来的重击，承力之后顺着浪势流散，不留余劲。",
                TechniqueId.Boon, "sprite_244", 5, 5,
                AbilityCostKind.Emotion, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterDeluge", 0x5E97B0,
                1.35f, 1.9f, 3.4f,
                "shield", 3.4f, 9.0f),

            // 终结技 · 倒海·下钓：水势在目标脚下旋成倒涡，一股沉力直往下拽，连同对方护身劲气一并扯散，压得身形前倾难立。
            new TechniqueRow(
                "tq_daohai_xiaodiao", "倒海·下钓", "Sea Inversion: Underpull",
                "水势在目标脚下旋成倒涡，一股沉力直往下拽，连同对方护身劲气一并扯散，压得身形前倾难立。",
                TechniqueId.Melee, "sprite_244", 7, 5,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterDeluge", 0x17304A,
                1.85f, 3.4f, 2.8f,
                "weakened", 3.0f, 12.0f),

            // 普攻起手 · 吞天·合口：两侧水线向内压出一道长弧，水势合着推向前方，扫过目标时湿重扑面，步法不由自主慢下来。
            new TechniqueRow(
                "tq_tuntian_hekou", "吞天·合口", "Sky Swallow: Jaws Close",
                "两侧水线向内压出一道长弧，水势合着推向前方，扫过目标时湿重扑面，步法不由自主慢下来。",
                TechniqueId.Ranged, "sprite_245", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterUndertow", 0x214460,
                1.45f, 2.8f, 2.2f,
                "slowness", 2.8f, 5.0f),

            // 控制技 · 吞天·压门：水口在目标身前骤然收拢，水压四面挤撞，震得对方耳膜一嗡，心神空了一瞬，招式停在半途。
            new TechniqueRow(
                "tq_tuntian_yamen", "吞天·压门", "Sky Swallow: Shut Mouth",
                "水口在目标身前骤然收拢，水压四面挤撞，震得对方耳膜一嗡，心神空了一瞬，招式停在半途。",
                TechniqueId.Hex, "sprite_245", 7, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterUndertow", 0x17304A,
                1.35f, 2.6f, 2.8f,
                "stunned", 2.6f, 9.0f),

            // 身法技 · 吞天·遁流：借合围水势的缝隙侧身滑出，身子贴着流面掠到侧后，敌手的扑击落进水口空处，自身借水卸力远开。
            new TechniqueRow(
                "tq_tuntian_shendu", "吞天·遁流", "Sky Swallow: Escape Current",
                "借合围水势的缝隙侧身滑出，身子贴着流面掠到侧后，敌手的扑击落进水口空处，自身借水卸力远开。",
                TechniqueId.Mobility, "sprite_245", 6, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterUndertow", 0x4E7E96,
                1.3f, 2.0f, 1.6f,
                "dodge", 1.6f, 7.0f),

            // 终结技 · 吞天·卷尽：水口彻底收成一个深涡，把目标周遭的水与劲气一并卷进涡心，回扯之力震得对方气血翻涌，护身气数散尽。
            new TechniqueRow(
                "tq_tuntian_juanjin", "吞天·卷尽", "Sky Swallow: Swallow Whole",
                "水口彻底收成一个深涡，把目标周遭的水与劲气一并卷进涡心，回扯之力震得对方气血翻涌，护身气数散尽。",
                TechniqueId.Melee, "sprite_245", 8, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterUndertow", 0x0D1F33,
                1.95f, 3.8f, 3.0f,
                "weakened", 3.2f, 13.0f),

            // 普攻起手 · 倾海·泻淋：一片水幕自高处斜斜泻下，密匝匝扫向前方，水点砸在身上湿重坠步，目标被淋得抬臂遮面，跟进迟滞。
            new TechniqueRow(
                "tq_qinghai_xielin", "倾海·泻淋", "Sea Overturn: Spill",
                "一片水幕自高处斜斜泻下，密匝匝扫向前方，水点砸在身上湿重坠步，目标被淋得抬臂遮面，跟进迟滞。",
                TechniqueId.Ranged, "sprite_246", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterDeluge", 0x17304A,
                1.55f, 3.0f, 2.4f,
                "slowness", 3.0f, 5.0f),

            // 控制技 · 倾海·灌足：倾落的水在对方脚下积成一汪旋水，几股流束缠上脚踝，坠着腿骨往下沉，想拔脚却像陷进软泥。
            new TechniqueRow(
                "tq_qinghai_guanzu", "倾海·灌足", "Sea Overturn: Flood Feet",
                "倾落的水在对方脚下积成一汪旋水，几股流束缠上脚踝，坠着腿骨往下沉，想拔脚却像陷进软泥。",
                TechniqueId.Hex, "sprite_246", 8, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterAbyss", "WaterDeluge", 0x102033,
                1.45f, 2.8f, 3.2f,
                "ds_rooted", 3.2f, 9.0f),

            // 护体技 · 倾海·撑壁：抬手在身前架起一道直立水壁，接住倾海余势压来的重量，壁面吃水即厚，替主人兜住头顶与正面的落击。
            new TechniqueRow(
                "tq_qinghai_chengbi", "倾海·撑壁", "Sea Overturn: Prop Wall",
                "抬手在身前架起一道直立水壁，接住倾海余势压来的重量，壁面吃水即厚，替主人兜住头顶与正面的落击。",
                TechniqueId.Boon, "sprite_246", 7, 6,
                AbilityCostKind.Emotion, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterDeluge", 0x386E86,
                1.5f, 2.0f, 3.6f,
                "shield", 3.6f, 9.0f),

            // 终结技 · 倾海·倾落：整片海势在目标头顶合拢压落，水重压得周围地面一震，对方双膝受不住这股分量，护身劲气尽数被压碎。
            new TechniqueRow(
                "tq_qinghai_qingluo", "倾海·倾落", "Sea Overturn: Downpour",
                "整片海势在目标头顶合拢压落，水重压得周围地面一震，对方双膝受不住这股分量，护身劲气尽数被压碎。",
                TechniqueId.Melee, "sprite_246", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterDeluge", 0x0A121E,
                2.1f, 4.2f, 3.2f,
                "weakened", 3.5f, 13.0f),

            // 普攻起手 · 星瀑·垂练：一线银白水光自高处垂落，碎光随瀑流往下坠，点到目标身上，凉意贴着腿面散开，步子不自觉缓了。
            new TechniqueRow(
                "tq_xingpu_chuilan", "星瀑·垂练", "Starfall Cascade: Fall",
                "一线银白水光自高处垂落，碎光随瀑流往下坠，点到目标身上，凉意贴着腿面散开，步子不自觉缓了。",
                TechniqueId.Ranged, "sprite_247", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterMist", "WaterStream", 0x6E8CA4,
                1.05f, 1.9f, 1.8f,
                "slowness", 2.5f, 4.0f),

            // 特征技 · 星瀑·星点：瀑中碎光点到对方身上，凉意沿着肩背游走，气力被夜露磨去一分，出掌时手腕比平日软了些。
            new TechniqueRow(
                "tq_xingpu_xingdian", "星瀑·星点", "Starfall Cascade: Star Dots",
                "瀑中碎光点到对方身上，凉意沿着肩背游走，气力被夜露磨去一分，出掌时手腕比平日软了些。",
                TechniqueId.Hex, "sprite_247", 4, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterMist", "WaterStream", 0x89A6BC,
                1.0f, 1.8f, 2.8f,
                "weakened", 2.8f, 7.0f),

            // 护体技 · 星瀑·瀑围：星瀑余丝绕身一圈，结成一层薄而凉的水膜，贴在衣甲外侧，替主人接住一两分清冷击撞，膜薄不硬撑。
            new TechniqueRow(
                "tq_xingpu_puwei", "星瀑·瀑围", "Starfall Cascade: Veil",
                "星瀑余丝绕身一圈，结成一层薄而凉的水膜，贴在衣甲外侧，替主人接住一两分清冷击撞，膜薄不硬撑。",
                TechniqueId.Boon, "sprite_247", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterStream", 0xA6C0D2,
                1.1f, 1.6f, 3.0f,
                "shield", 3.0f, 8.0f),

            // 终结技 · 星瀑·落影：整线瀑光齐齐压向目标，碎星般的水点覆满前方，凉意一冲之下，对方肩背一塌，攒着的劲气散了大半。
            new TechniqueRow(
                "tq_xingpu_luoying", "星瀑·落影", "Starfall Cascade: Shadow Fall",
                "整线瀑光齐齐压向目标，碎星般的水点覆满前方，凉意一冲之下，对方肩背一塌，攒着的劲气散了大半。",
                TechniqueId.Melee, "sprite_247", 5, 3,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterMist", "WaterStream", 0x567290,
                1.55f, 2.6f, 2.2f,
                "weakened", 2.8f, 11.0f),

            // 普攻起手 · 云河·漫谷：一团河雾贴着地面漫向前方，白亮水汽裹着凉意在脚边铺开，扫到目标时裤腿尽湿，步子被雾气拖住。
            new TechniqueRow(
                "tq_yunhe_mangu", "云河·漫谷", "Cloud River: Drift",
                "一团河雾贴着地面漫向前方，白亮水汽裹着凉意在脚边铺开，扫到目标时裤腿尽湿，步子被雾气拖住。",
                TechniqueId.Ranged, "sprite_248", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterMist", "WaterRipple", 0x567290,
                1.15f, 2.2f, 2.0f,
                "slowness", 2.6f, 4.0f),

            // 控制技 · 云河·雾栖：雾丝缠上对方肩头，一团凉雾栖在身侧不散，动作隔着一层湿膜，出招衔接比平日慢了半拍。
            new TechniqueRow(
                "tq_yunhe_wuqi", "云河·雾栖", "Cloud River: Mist Perch",
                "雾丝缠上对方肩头，一团凉雾栖在身侧不散，动作隔着一层湿膜，出招衔接比平日慢了半拍。",
                TechniqueId.Hex, "sprite_248", 5, 4,
                AbilityCostKind.Emotion, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterMist", "WaterRipple", 0x6E8CA4,
                1.1f, 2.2f, 3.0f,
                "slow", 3.0f, 8.0f),

            // 身法技 · 云河·翔云：脚下托一层薄雾，身子顺着云河横飘半丈，敌手的扑击穿雾落空，自身落步轻缓，顺势退到侧方。
            new TechniqueRow(
                "tq_yunhe_xiangyun", "云河·翔云", "Cloud River: Drift Cloud",
                "脚下托一层薄雾，身子顺着云河横飘半丈，敌手的扑击穿雾落空，自身落步轻缓，顺势退到侧方。",
                TechniqueId.Mobility, "sprite_248", 4, 4,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterMist", "WaterRipple", 0xA6C0D2,
                1.05f, 1.9f, 1.5f,
                "dodge", 1.5f, 7.0f),
        };
    }
}
