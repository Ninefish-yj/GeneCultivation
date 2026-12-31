namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 5 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows024
    {
        internal static readonly TechniqueRow[] All =
        {
            // 身法技 · 落潮·后撤：水意向后一抽，借着退潮力滑出半步，身形退回己方一侧，避开正面交击。
            new TechniqueRow(
                "tq_luochao_houche", "落潮·后撤", "Ebb: Pull Back",
                "水意向后一抽，借着退潮力滑出半步，身形退回己方一侧，避开正面交击。",
                TechniqueId.Mobility, "sprite_218", 4, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterTide", "WaterUndertow", 0x579FCF,
                0.78f, 1.8f, 1.5f,
                "dodge", 2.0f, 6.0f),

            // 控制技 · 落潮·拖泥：退潮贴底拽回一层泥湿，绊住目标足踝，把人往身后拖出小半步，拔步沉重。
            new TechniqueRow(
                "tq_luochao_tuoni", "落潮·拖泥", "Ebb: Mud Drag",
                "退潮贴底拽回一层泥湿，绊住目标足踝，把人往身后拖出小半步，拔步沉重。",
                TechniqueId.Hex, "sprite_218", 5, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterTide", "WaterUndertow", 0x4E93C6,
                0.86f, 2.1f, 2.6f,
                "ds_rooted", 3.0f, 8.0f),

            // 特征技 · 落潮·敛水：把散在四周的水意敛回一线，顺势射向目标，余水随退潮收回，不留湿迹。
            new TechniqueRow(
                "tq_luochao_lianshui", "落潮·敛水", "Ebb: Gather Water",
                "把散在四周的水意敛回一线，顺势射向目标，余水随退潮收回，不留湿迹。",
                TechniqueId.Ranged, "sprite_218", 5, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterTide", "WaterUndertow", 0x6FB6E8,
                0.82f, 1.9f, 1.8f,
                "weakened", 2.0f, 5.0f),

            // 普攻起手 · 浪涌·推前：指前一送，一道软长水弧贴着地面推出去，挨到目标时水层一叠再叠，拖慢对方半步。
            new TechniqueRow(
                "tq_langyong_tui", "浪涌·推前", "Swell: Push Forward",
                "指前一送，一道软长水弧贴着地面推出去，挨到目标时水层一叠再叠，拖慢对方半步。",
                TechniqueId.Ranged, "sprite_219", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterStream", 0x6FB9E8,
                0.75f, 1.6f, 1.4f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 浪涌·卷脚：水贴着脚边绕上一圈，裹住对方脚踝往上渗湿，步子发黏，落脚比平时重了几分。
            new TechniqueRow(
                "tq_langyong_juanjiao", "浪涌·卷脚", "Swell: Tangle Feet",
                "水贴着脚边绕上一圈，裹住对方脚踝往上渗湿，步子发黏，落脚比平时重了几分。",
                TechniqueId.Hex, "sprite_219", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterTide", "WaterStream", 0x7FC8F2,
                0.7f, 1.5f, 1.8f,
                "weakened", 2.5f, 7.0f),

            // 身法技 · 浪涌·侧步：借一蓬涌水往侧后方滑开半步，脚底带水，避开迎面撞来的力道，再回身站稳。
            new TechniqueRow(
                "tq_langyong_cebu", "浪涌·侧步", "Swell: Side Step",
                "借一蓬涌水往侧后方滑开半步，脚底带水，避开迎面撞来的力道，再回身站稳。",
                TechniqueId.Mobility, "sprite_219", 2, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterTide", "WaterStream", 0x8FD0F0,
                0.6f, 1.3f, 1.0f,
                null, 0f, 6.0f),

            // 普攻起手 · 浪峰·顶注：一道尖峰在半空顿住，把凉意在峰头蓄足后直落下去，砸在目标身前溅开一圈湿凉。
            new TechniqueRow(
                "tq_langfeng_dingzhu", "浪峰·顶注", "Wave Crest: Peak Drop",
                "一道尖峰在半空顿住，把凉意在峰头蓄足后直落下去，砸在目标身前溅开一圈湿凉。",
                TechniqueId.Ranged, "sprite_220", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterTide", "WaterCurrent", 0x5FAFDD,
                0.95f, 1.7f, 1.5f,
                "slowness", 2.0f, 4.5f),

            // 控制技 · 浪峰·震脉：峰尖扫过带来一阵冰水，顺着经脉往里一钻，对方四肢发麻，动作迟了一拍。
            new TechniqueRow(
                "tq_langfeng_zhenmai", "浪峰·震脉", "Wave Crest: Chill Shock",
                "峰尖扫过带来一阵冰水，顺着经脉往里一钻，对方四肢发麻，动作迟了一拍。",
                TechniqueId.Hex, "sprite_220", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Beam,
                "WaterTide", "WaterCurrent", 0x6FB9E8,
                0.9f, 1.6f, 1.8f,
                "stunned", 2.0f, 8.0f),

            // 护体技 · 浪峰·缀衣：一层凉水膜披在身上，替人兜住一两分撞来的水劲，膜碎之前皮肉都少受凉击。
            new TechniqueRow(
                "tq_langfeng_zhuiyi", "浪峰·缀衣", "Wave Crest: Film Vest",
                "一层凉水膜披在身上，替人兜住一两分撞来的水劲，膜碎之前皮肉都少受凉击。",
                TechniqueId.Boon, "sprite_220", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterTide", "WaterCurrent", 0x8FD0F0,
                0.85f, 1.5f, 2.4f,
                "shield", 3.0f, 9.0f),

            // 普攻起手 · 拍岸·撞壁：一道水势推着撞向目标所在的岸石方向，轰然散开成湿雾，贴岸的人被回卷水沫裹住。
            new TechniqueRow(
                "tq_paian_zhuang_an", "拍岸·撞壁", "Shore Break: Wall Slam",
                "一道水势推着撞向目标所在的岸石方向，轰然散开成湿雾，贴岸的人被回卷水沫裹住。",
                TechniqueId.Ranged, "sprite_221", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterStream", "WaterTide", 0x4E97C4,
                1.1f, 2.2f, 1.8f,
                "slowness", 2.5f, 5.0f),

            // 控制技 · 拍岸·黏脚：湿石上溅开一层薄水，对方踏上去脚底打滑，步履黏滞，连退两步都站不稳。
            new TechniqueRow(
                "tq_paian_nianjiao", "拍岸·黏脚", "Shore Break: Slick Sole",
                "湿石上溅开一层薄水，对方踏上去脚底打滑，步履黏滞，连退两步都站不稳。",
                TechniqueId.Hex, "sprite_221", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterStream", "WaterTide", 0x5FAFDD,
                1.05f, 1.8f, 2.0f,
                "weakened", 3.0f, 7.5f),

            // 终结技 · 拍岸·劈尾：回卷的水沫收成一道扁尾，贴着地面横扫过去，把近身的人抽得偏开，衣摆湿透。
            new TechniqueRow(
                "tq_paian_piwei", "拍岸·劈尾", "Shore Break: Tail Sweep",
                "回卷的水沫收成一道扁尾，贴着地面横扫过去，把近身的人抽得偏开，衣摆湿透。",
                TechniqueId.Melee, "sprite_221", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterStream", "WaterTide", 0x3E7E96,
                1.2f, 1.9f, 1.5f,
                "slowness", 2.0f, 9.0f),

            // 特征技 · 暗礁·障水：水下礁影伏开，水到礁前被分成两股，贴着礁根绕出暗劲，撞向目标时带着一股子沉劲。
            new TechniqueRow(
                "tq_anjiao_zhanshui", "暗礁·障水", "Reef Surge: Barrier",
                "水下礁影伏开，水到礁前被分成两股，贴着礁根绕出暗劲，撞向目标时带着一股子沉劲。",
                TechniqueId.Ranged, "sprite_222", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterCurrent", "WaterUndertow", 0x3E7E96,
                1.25f, 2.0f, 1.8f,
                "slowness", 2.5f, 5.0f),

            // 控制技 · 暗礁·绊足：暗流贴着脚踝打了个结，对方一脚踏进礁区便被绊住，腿脚被水缠住，步子越走越沉。
            new TechniqueRow(
                "tq_anjiao_banjiao", "暗礁·绊足", "Reef Surge: Trip",
                "暗流贴着脚踝打了个结，对方一脚踏进礁区便被绊住，腿脚被水缠住，步子越走越沉。",
                TechniqueId.Hex, "sprite_222", 4, 4,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterUndertow", 0x4E97C4,
                1.15f, 1.8f, 2.2f,
                "ds_rooted", 3.0f, 8.0f),

            // 护体技 · 暗礁·滑行：借礁旁回滑的水势斜身闪开，脚底贴水，把扑来的力道卸到侧面，不与对方硬碰。
            new TechniqueRow(
                "tq_anjiao_huanxing", "暗礁·滑行", "Reef Surge: Sidestep",
                "借礁旁回滑的水势斜身闪开，脚底贴水，把扑来的力道卸到侧面，不与对方硬碰。",
                TechniqueId.Boon, "sprite_222", 5, 4,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterUndertow", 0x6FB9E8,
                1.1f, 1.6f, 2.2f,
                "dodge", 2.5f, 8.5f),

            // 普攻起手 · 碎浪·迸沫：峰头在近处崩散，大片水沫四下迸开，扑在目标身上拍松一层护身水气，凉意透衣。
            new TechniqueRow(
                "tq_suilang_bengjian", "碎浪·迸沫", "Breaking Wave: Spurt",
                "峰头在近处崩散，大片水沫四下迸开，扑在目标身上拍松一层护身水气，凉意透衣。",
                TechniqueId.Ranged, "sprite_223", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x3375BF,
                1.45f, 2.4f, 1.8f,
                "weakened", 2.5f, 5.5f),

            // 控制技 · 碎浪·拍追：碎水一程追一程地拍打上去，把对方的力气一层层拍退，每一下都不重，攒到一处却压人。
            new TechniqueRow(
                "tq_suilang_bozhui", "碎浪·拍追", "Breaking Wave: Chase Beats",
                "碎水一程追一程地拍打上去，把对方的力气一层层拍退，每一下都不重，攒到一处却压人。",
                TechniqueId.Hex, "sprite_223", 5, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "WaterDeluge", "WaterTide", 0x4E97C4,
                1.35f, 2.0f, 2.2f,
                "weakened", 3.0f, 8.0f),

            // 终结技 · 碎浪·裂风：碎浪收成一道水刃劈出，夹着断流的余力，正面划开挡路的水气，把对方逼退一截。
            new TechniqueRow(
                "tq_suilang_liefeng", "碎浪·裂风", "Breaking Wave: Split Gust",
                "碎浪收成一道水刃劈出，夹着断流的余力，正面划开挡路的水气，把对方逼退一截。",
                TechniqueId.Melee, "sprite_223", 6, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterDeluge", "WaterTide", 0x2C63A8,
                1.55f, 2.0f, 1.6f,
                "slowness", 2.5f, 10.0f),

            // 普攻起手 · 覆舟·斜掀：一篷侧水斜斜压来，把浮在面上的物件带得一偏，对方脚下一滑，跟着水势侧倒出去。
            new TechniqueRow(
                "tq_fuzhou_xieshan", "覆舟·斜掀", "Capsized Boat: Tilt",
                "一篷侧水斜斜压来，把浮在面上的物件带得一偏，对方脚下一滑，跟着水势侧倒出去。",
                TechniqueId.Ranged, "sprite_224", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDeluge", "WaterCurrent", 0x5FAFDD,
                0.8f, 1.7f, 1.5f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 覆舟·呛水：冷水借着翻势灌向口鼻方向，对方被激得一闭气，手脚在水面乱扑，一时间缓不过劲。
            new TechniqueRow(
                "tq_fuzhou_qingshui", "覆舟·呛水", "Capsized Boat: Choke",
                "冷水借着翻势灌向口鼻方向，对方被激得一闭气，手脚在水面乱扑，一时间缓不过劲。",
                TechniqueId.Hex, "sprite_224", 1, 1,
                AbilityCostKind.Blood, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterCurrent", 0x6FB9E8,
                0.75f, 1.5f, 1.8f,
                "slowness", 2.5f, 7.0f),

            // 身法技 · 覆舟·滑身：借水面一蓬水往侧后滑开，脚下不留实物，顺势避开正面翻压的力道，再重新站定。
            new TechniqueRow(
                "tq_fuzhou_huashui", "覆舟·滑身", "Capsized Boat: Slide",
                "借水面一蓬水往侧后滑开，脚下不留实物，顺势避开正面翻压的力道，再重新站定。",
                TechniqueId.Mobility, "sprite_224", 2, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterCurrent", 0x8FD0F0,
                0.65f, 1.3f, 1.0f,
                null, 0f, 6.0f),

            // 特征技 · 倾盆·浇落：头顶水气一并压成密线直浇下来，一片水幕罩住目标，淋透的人睁不开眼，身上添了一层湿坠。
            new TechniqueRow(
                "tq_qingpen_jiaozhui", "倾盆·浇落", "Downpour: Downpour",
                "头顶水气一并压成密线直浇下来，一片水幕罩住目标，淋透的人睁不开眼，身上添了一层湿坠。",
                TechniqueId.Ranged, "sprite_225", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterMist", "WaterDeluge", 0x6FB9E8,
                0.95f, 2.4f, 2.0f,
                "slowness", 2.5f, 5.0f),

            // 控制技 · 倾盆·连珠：雨点一串追一串砸在对方身上，水沫连着溅开，每一下都带着凉，砸得人抬不起胳膊。
            new TechniqueRow(
                "tq_qingpen_lianzhu", "倾盆·连珠", "Downpour: Beads",
                "雨点一串追一串砸在对方身上，水沫连着溅开，每一下都带着凉，砸得人抬不起胳膊。",
                TechniqueId.Hex, "sprite_225", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterMist", "WaterDeluge", 0x5FAFDD,
                0.9f, 2.0f, 2.0f,
                "slowness", 3.0f, 7.5f),

            // 护体技 · 倾盆·伞幕：头顶撑起一层水幕替人挡着，落下来的雨点先撞在幕上，衣裳底下仍留一层干爽。
            new TechniqueRow(
                "tq_qingpen_shanmu", "倾盆·伞幕", "Downpour: Canopy",
                "头顶撑起一层水幕替人挡着，落下来的雨点先撞在幕上，衣裳底下仍留一层干爽。",
                TechniqueId.Boon, "sprite_225", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterMist", "WaterDeluge", 0x8FD0F0,
                0.85f, 1.6f, 2.4f,
                "shield", 3.0f, 9.0f),

            // 普攻起手 · 水漫·漫踝：水面一寸寸涨上来，顺着脚踝往上漫，漫过的泥地先软，对方在水里走一步拖一步。
            new TechniqueRow(
                "tq_shuiman_manjin", "水漫·漫踝", "Rising Water: Creep",
                "水面一寸寸涨上来，顺着脚踝往上漫，漫过的泥地先软，对方在水里走一步拖一步。",
                TechniqueId.Ranged, "sprite_226", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterMist", 0x4E97C4,
                1.1f, 2.4f, 2.2f,
                "slowness", 2.5f, 5.0f),

            // 控制技 · 水漫·缠循：漫水贴着对方脚下绕出一个旋，水势不响，却把鞋边裤脚都浸得透湿，步子越拖越沉。
            new TechniqueRow(
                "tq_shuiman_chanxun", "水漫·缠循", "Rising Water: Winding",
                "漫水贴着对方脚下绕出一个旋，水势不响，却把鞋边裤脚都浸得透湿，步子越拖越沉。",
                TechniqueId.Hex, "sprite_226", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterMist", 0x5FAFDD,
                1.05f, 1.9f, 2.2f,
                "slow", 3.0f, 7.5f),

            // 身法技 · 水漫·碾步：借着漫上来的水势贴地滑出一截，脚踩湿泥不留印，从对方正面脱开半步距离。
            new TechniqueRow(
                "tq_shuiman_nianshui", "水漫·碾步", "Rising Water: Step Glide",
                "借着漫上来的水势贴地滑出一截，脚踩湿泥不留印，从对方正面脱开半步距离。",
                TechniqueId.Mobility, "sprite_226", 4, 3,
                AbilityCostKind.Memory, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterMist", 0x6FB9E8,
                0.9f, 1.5f, 1.1f,
                null, 0f, 6.5f),

            // 特征技 · 没顶·水逼：整片水压到胸口高度，隔着衣料往身上一逼，对方呼吸渐浅，被压得弯下腰去。
            new TechniqueRow(
                "tq_meiding_shuibi", "没顶·水逼", "Overhead: Press",
                "整片水压到胸口高度，隔着衣料往身上一逼，对方呼吸渐浅，被压得弯下腰去。",
                TechniqueId.Ranged, "sprite_227", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterAbyss", "WaterDeluge", 0x3E7E96,
                1.25f, 2.1f, 2.0f,
                "weakened", 2.5f, 5.5f),

            // 控制技 · 没顶·闭息：水意漫过口鼻，对方一口气提不上来，胸口发闷，想挣也挣不出整片水的包围。
            new TechniqueRow(
                "tq_meiding_bishi", "没顶·闭息", "Overhead: Shut Breath",
                "水意漫过口鼻，对方一口气提不上来，胸口发闷，想挣也挣不出整片水的包围。",
                TechniqueId.Hex, "sprite_227", 4, 4,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterDeluge", 0x4E97C4,
                1.15f, 1.9f, 2.2f,
                "stunned", 2.5f, 8.5f),

            // 护体技 · 没顶·浑一：周身裹上一层浑凉水气，与四周的水色混成一片，替人兜住外间的撞击，先保一口气。
            new TechniqueRow(
                "tq_meiding_hunyi", "没顶·浑一", "Overhead: Veil",
                "周身裹上一层浑凉水气，与四周的水色混成一片，替人兜住外间的撞击，先保一口气。",
                TechniqueId.Boon, "sprite_227", 5, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterDeluge", 0x6FB9E8,
                1.15f, 1.7f, 2.6f,
                "shield", 3.5f, 9.0f),

            // 终结技 · 沉船·沉力：水往最底沉落，一股下沉的暗劲拽向目标，贴身物件先被拖得往下一坠，人也跟着沉了半截。
            new TechniqueRow(
                "tq_chuancheng_chenli", "沉船·沉力", "Sunken Hull: Sinking Pull",
                "水往最底沉落，一股下沉的暗劲拽向目标，贴身物件先被拖得往下一坠，人也跟着沉了半截。",
                TechniqueId.Ranged, "sprite_228", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterUndertow", 0x2C63A8,
                1.45f, 2.3f, 2.0f,
                "weakened", 3.0f, 8.0f),

            // 控制技 · 沉船·拖物：水底暗流一程拖着一程，把对方身上护身的水气一层层剥落，每拖一下便松一分。
            new TechniqueRow(
                "tq_chuancheng_tuoluo", "沉船·拖物", "Sunken Hull: Drag",
                "水底暗流一程拖着一程，把对方身上护身的水气一层层剥落，每拖一下便松一分。",
                TechniqueId.Hex, "sprite_228", 5, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "WaterAbyss", "WaterUndertow", 0x3375BF,
                1.35f, 2.0f, 2.4f,
                "weakened", 3.0f, 8.5f),

            // 特征技 · 沉船·堆尾：沉底的杂物与断水堆成一道尾浪，贴着水底扫出，把近身的人抽得偏开，衣摆灌了冷水。
            new TechniqueRow(
                "tq_chuancheng_duiwei", "沉船·堆尾", "Sunken Hull: Pile Tail",
                "沉底的杂物与断水堆成一道尾浪，贴着水底扫出，把近身的人抽得偏开，衣摆灌了冷水。",
                TechniqueId.Melee, "sprite_228", 6, 5,
                AbilityCostKind.Emotion, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterAbyss", "WaterUndertow", 0x3E7E96,
                1.5f, 2.0f, 1.7f,
                "slowness", 2.5f, 9.5f),

            // 普攻起手 · 洪水·头冲：一股洪道横冲过来，最前的水头推着碎草泥浪扑向目标，撞得人连退几步。
            new TechniqueRow(
                "tq_hongshui_touchong", "洪水·头冲", "Flood: Head Rush",
                "一股洪道横冲过来，最前的水头推着碎草泥浪扑向目标，撞得人连退几步。",
                TechniqueId.Ranged, "sprite_229", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterCurrent", 0x4E97C4,
                1.1f, 2.6f, 2.0f,
                "slowness", 2.5f, 5.0f),

            // 控制技 · 洪水·卷涡：洪水里旋出一个低涡，卷住对方脚踝往下拖，泥水顺着腿根往上漫，挣不开那股旋势。
            new TechniqueRow(
                "tq_hongshui_juanwo", "洪水·卷涡", "Flood: Coil",
                "洪水里旋出一个低涡，卷住对方脚踝往下拖，泥水顺着腿根往上漫，挣不开那股旋势。",
                TechniqueId.Hex, "sprite_229", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterCurrent", 0x5FAFDD,
                1.05f, 2.0f, 2.2f,
                "slow", 3.0f, 8.0f),

            // 身法技 · 洪水·顺行：借洪道奔涌的水势贴流穿出一截，身子顺水，避开正面压来的泥浪，再落回实处。
            new TechniqueRow(
                "tq_hongshui_shunxing", "洪水·顺行", "Flood: Ride Current",
                "借洪道奔涌的水势贴流穿出一截，身子顺水，避开正面压来的泥浪，再落回实处。",
                TechniqueId.Mobility, "sprite_229", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterCurrent", 0x6FB9E8,
                0.95f, 1.6f, 1.1f,
                null, 0f, 6.5f),
        };
    }
}
