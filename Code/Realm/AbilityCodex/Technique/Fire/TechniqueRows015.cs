namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 6 批，52 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows015
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 炎蟒·扑撞：身后风忽然一沉，粗如大腿的火蟒贴着地扑出，一头撞向对方，热浪先压得人喘不过气。
            new TechniqueRow(
                "tq_yanmang_puzhuang", "炎蟒·扑撞", "Flame Python: Ram Strike",
                "身后风忽然一沉，粗如大腿的火蟒贴着地扑出，一头撞向对方，热浪先压得人喘不过气。",
                TechniqueId.Ranged, "sprite_104", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandScorch", "DetailedFireVortex", 0xFF4A0C,
                1f, 2.5f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 炎蟒·卷身：火蟒整段盘上来，把人卷进一片热里，蟒身压着肩背，石头撞不碎它，人却挣不开这圈烫。
            new TechniqueRow(
                "tq_yanmang_juanshen", "炎蟒·卷身", "Flame Python: Coil Wrap",
                "火蟒整段盘上来，把人卷进一片热里，蟒身压着肩背，石头撞不碎它，人却挣不开这圈烫。",
                TechniqueId.Ranged, "sprite_104", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandScorch", "DetailedFireVortex", 0xFF5818,
                0.96f, 3.2f, 3.5f,
                "burning", 5f, 10f),

            // 变化技 · 炎蟒·压挣：蟒身重重压住腿腰，对方越挣扎缠得越紧，被锁在原地动弹不得，只余胸口一阵阵发烫。
            new TechniqueRow(
                "tq_yanmang_yazheng", "炎蟒·压挣", "Flame Python: Pin Struggle",
                "蟒身重重压住腿腰，对方越挣扎缠得越紧，被锁在原地动弹不得，只余胸口一阵阵发烫。",
                TechniqueId.Hex, "sprite_104", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandScorch", "DetailedFireVortex", 0xE83E06,
                0.85f, 2.6f, 2.5f,
                "ds_rooted", 2.5f, 12f),

            // 普攻起手 · 炽蟒·直碾：白亮的巨物横过田野，只沿一个方向直线碾出，麦子还没碰着，被碾过的地面先焦了一片。
            new TechniqueRow(
                "tq_chimang_zhinian", "炽蟒·直碾", "Blazing Python: Straight Crush",
                "白亮的巨物横过田野，只沿一个方向直线碾出，麦子还没碰着，被碾过的地面先焦了一片。",
                TechniqueId.Ranged, "sprite_105", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandDivineCircle", 0xFF3806,
                1.24f, 3.3f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 炽蟒·炸裂：炽蟒浑身转白，走过之处空气接连炸裂，一道火龙卷贴着地面翻卷而过，沿路寸草不留。
            new TechniqueRow(
                "tq_chimang_zhalie", "炽蟒·炸裂", "Blazing Python: Air Burst",
                "炽蟒浑身转白，走过之处空气接连炸裂，一道火龙卷贴着地面翻卷而过，沿路寸草不留。",
                TechniqueId.Field, "sprite_105", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandDivineCircle", 0xFF4610,
                1.16f, 4f, 3.5f,
                "burning", 5f, 10f),

            // 变化技 · 炽蟒·掀翻：热浪在脚边翻成一片涡，近旁的人被掀得脚步散乱，直勾勾站住也被热气逼得连退数步。
            new TechniqueRow(
                "tq_chimang_xianfan", "炽蟒·掀翻", "Blazing Python: Toss Down",
                "热浪在脚边翻成一片涡，近旁的人被掀得脚步散乱，直勾勾站住也被热气逼得连退数步。",
                TechniqueId.Hex, "sprite_105", 4, 4,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xE82E04,
                0.95f, 3.4f, 2.5f,
                "slow", 3f, 12f),

            // 普攻起手 · 蟒吞·张口：白亮巨影张口一合，黑压压的腹影罩向人多的地界，被口风卷到的人先觉一阵闷热。
            new TechniqueRow(
                "tq_mangtun_zhangkou", "蟒吞·张口", "Serpent Devour: Open Maw",
                "白亮巨影张口一合，黑压压的腹影罩向人多的地界，被口风卷到的人先觉一阵闷热。",
                TechniqueId.Ranged, "sprite_106", 5, 5,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "DetailedFireVortex", "HandDivineCircle", 0xFF2800,
                1.55f, 4.1f, 2f,
                "burning", 3f, 5f),

            // 特征技 · 蟒吞·腹笼：整片地界被吞进腹里，四周火墙收拢成笼，热在里头闷着不散，被困的人只觉得呼吸发烫。
            new TechniqueRow(
                "tq_mangtun_fulong", "蟒吞·腹笼", "Serpent Devour: Belly Cage",
                "整片地界被吞进腹里，四周火墙收拢成笼，热在里头闷着不散，被困的人只觉得呼吸发烫。",
                TechniqueId.Field, "sprite_106", 5, 5,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF3606,
                1.42f, 4.8f, 4f,
                "burning", 4f, 11f),

            // 变化技 · 蟒吞·困锁：腹内闷热层层压下，被困者手脚被锁在原地，越想往外闯，四周的热墙收得越紧。
            new TechniqueRow(
                "tq_mangtun_kunsuo", "蟒吞·困锁", "Serpent Devour: Lock Hold",
                "腹内闷热层层压下，被困者手脚被锁在原地，越想往外闯，四周的热墙收得越紧。",
                TechniqueId.Hex, "sprite_106", 5, 5,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "DetailedFireVortex", "HandDivineCircle", 0xE82000,
                1.2f, 4.2f, 3f,
                "ds_rooted", 3f, 12f),

            // 普攻起手 · 焰啸·顿啸：喉间先压出一声短促的热啸，热浪贴着地皮往前推，挨到的人先捂耳，腰也跟着弯下去一截。
            new TechniqueRow(
                "tq_yanshao_dunxiao", "焰啸·顿啸", "Flame Howl: Snarl",
                "喉间先压出一声短促的热啸，热浪贴着地皮往前推，挨到的人先捂耳，腰也跟着弯下去一截。",
                TechniqueId.Ranged, "sprite_107", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "HandRuneGlow", 0xFF6E20,
                0.83f, 2.7f, 1.6f,
                "weakened", 2.5f, 4f),

            // 特征技 · 焰啸·环啸：张口一声环形长啸裹着火星荡开，四周气浪来回撞，人被震得脚步发虚，一时提不起力。
            new TechniqueRow(
                "tq_yanshao_huanxiao", "焰啸·环啸", "Flame Howl: Ringing Roar",
                "张口一声环形长啸裹着火星荡开，四周气浪来回撞，人被震得脚步发虚，一时提不起力。",
                TechniqueId.Hex, "sprite_107", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandScorch", "HandRuneGlow", 0xFF7A30,
                0.86f, 3.6f, 3f,
                "weakened", 3.5f, 9f),

            // 变化技 · 焰啸·缠脚：啸声贴着地面缠上脚腕，热气一截一截收紧，脚下发沉挪不动步子，耳里还嗡嗡作响。
            new TechniqueRow(
                "tq_yanshao_chanjiao", "焰啸·缠脚", "Flame Howl: Entangling",
                "啸声贴着地面缠上脚腕，热气一截一截收紧，脚下发沉挪不动步子，耳里还嗡嗡作响。",
                TechniqueId.Hex, "sprite_107", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandScorch", "HandRuneGlow", 0xFF6218,
                0.72f, 3.4f, 2.5f,
                "slow", 2.5f, 10f),

            // 普攻起手 · 炎啸·催啸：一口带着火星的热啸平直催出去，前排的人被推得接连后退，耳里只余下一阵嗡嗡的闷响。
            new TechniqueRow(
                "tq_yanxiao_cuixiao", "炎啸·催啸", "Blaze Howl: Urging Cry",
                "一口带着火星的热啸平直催出去，前排的人被推得接连后退，耳里只余下一阵嗡嗡的闷响。",
                TechniqueId.Ranged, "sprite_108", 4, 4,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "DetailedFireVortex", 0xFF5214,
                1.08f, 3.5f, 1.7f,
                "burning", 2.5f, 4f),

            // 特征技 · 炎啸·还波：短羽般的热浪一震再震，三重波浪接连扑到，火星落在衣甲上舔出一道发红的焦痕。
            new TechniqueRow(
                "tq_yanxiao_huanbo", "炎啸·还波", "Blaze Howl: Triple Wave",
                "短羽般的热浪一震再震，三重波浪接连扑到，火星落在衣甲上舔出一道发红的焦痕。",
                TechniqueId.Ranged, "sprite_108", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "DetailedFireVortex", 0xFF601E,
                1.15f, 4.4f, 3.2f,
                "burning", 3.5f, 9f),

            // 变化技 · 炎啸·断喘：啸声断成一截折线绕到身侧，热汽堵在胸口喘不匀，脚步慢下来，火舌也趁虚舔上来。
            new TechniqueRow(
                "tq_yanxiao_duanchuan", "炎啸·断喘", "Blaze Howl: Choking Cut",
                "啸声断成一截折线绕到身侧，热汽堵在胸口喘不匀，脚步慢下来，火舌也趁虚舔上来。",
                TechniqueId.Hex, "sprite_108", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandScorch", "DetailedFireVortex", 0xFF480C,
                0.94f, 4.2f, 2.5f,
                "slow", 2.5f, 10f),

            // 普攻起手 · 啸天炎·啸雨：啸声先压到高处再倾落下来，疏落火雨砸在身前，燎得衣甲发软，呼吸也被热浪夺过去半口。
            new TechniqueRow(
                "tq_xiaotianyan_xiaoyu", "啸天炎·啸雨", "Skyhowl Flame: Falling Rain",
                "啸声先压到高处再倾落下来，疏落火雨砸在身前，燎得衣甲发软，呼吸也被热浪夺过去半口。",
                TechniqueId.Ranged, "sprite_109", 5, 5,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF3A0A,
                1.32f, 4.5f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 啸天炎·旋场：压下的热浪在身前卷成一片旋涡场，热汽贴着地皮打转，站在圈里的人衣甲发烫、喘不上气。
            new TechniqueRow(
                "tq_xiaotianyan_xuanchang", "啸天炎·旋场", "Skyhowl Flame: Vortex Field",
                "压下的热浪在身前卷成一片旋涡场，热汽贴着地皮打转，站在圈里的人衣甲发烫、喘不上气。",
                TechniqueId.Field, "sprite_109", 5, 5,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF4614,
                1.37f, 5.4f, 3.5f,
                "burning", 3.8f, 10f),

            // 变化技 · 啸天炎·障壁：火墙自两侧收拢成壁，把人困在当中，热浪上下封死，耳中轰鸣不绝，一时挣不出这圈火。
            new TechniqueRow(
                "tq_xiaotianyan_zhangbi", "啸天炎·障壁", "Skyhowl Flame: Cloaking Wall",
                "火墙自两侧收拢成壁，把人困在当中，热浪上下封死，耳中轰鸣不绝，一时挣不出这圈火。",
                TechniqueId.Hex, "sprite_109", 5, 5,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF3206,
                1.26f, 5.2f, 2.5f,
                "stunned", 2.5f, 10f),

            // 普攻起手 · 烈阳·直射：身后凝出的小烈阳往前射下一道直光，被照到的皮肉一烫，影子缩到脚底，人睁不开眼也躲不开这束光。
            new TechniqueRow(
                "tq_lieyang_rizhu", "烈阳·直射", "Blazing Sun: Direct Ray",
                "身后凝出的小烈阳往前射下一道直光，被照到的皮肉一烫，影子缩到脚底，人睁不开眼也躲不开这束光。",
                TechniqueId.Ranged, "sprite_110", 5, 5,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandDivineCircle", "DetailedFireVortex", 0xFF2E00,
                1.35f, 4.7f, 1.7f,
                "burning", 2.5f, 4f),

            // 特征技 · 烈阳·日盘：一轮小烈阳悬在身后铺开烈日盘，光落之处衣甲发软发热，光散之后人也像被抽空了几分。
            new TechniqueRow(
                "tq_lieyang_ripan", "烈阳·日盘", "Blazing Sun: Solar Disk",
                "一轮小烈阳悬在身后铺开烈日盘，光落之处衣甲发软发热，光散之后人也像被抽空了几分。",
                TechniqueId.Field, "sprite_110", 5, 5,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3C0C,
                1.44f, 5.6f, 3.2f,
                "burning", 3.8f, 10f),

            // 变化技 · 烈阳·光压：三重光环压在头顶慢慢收紧，照得人抬不起头，心气被火舔过一样瘪下去，再提不起相争的劲。
            new TechniqueRow(
                "tq_lieyang_guangya", "烈阳·光压", "Blazing Sun: Light Press",
                "三重光环压在头顶慢慢收紧，照得人抬不起头，心气被火舔过一样瘪下去，再提不起相争的劲。",
                TechniqueId.Hex, "sprite_110", 5, 5,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF2800,
                1.26f, 5.4f, 2.5f,
                "weakened", 2.5f, 10f),

            // 普攻起手 · 雏羽·沾羽：肩胛绒光抖出一片暖白细羽，轻飘飘划到身前，落过的地方只留一丝微温，风绕着它慢慢走。
            new TechniqueRow(
                "tq_chuyu_zhanyu", "雏羽·沾羽", "Fledgling Feather: Tipped Feather",
                "肩胛绒光抖出一片暖白细羽，轻飘飘划到身前，落过的地方只留一丝微温，风绕着它慢慢走。",
                TechniqueId.Ranged, "sprite_111", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandEmbersFloat", 0xFFD27A,
                0.6f, 1.3f, 1.4f,
                null, 0f, 4f),

            // 特征技 · 雏羽·绒光：肩后透出绒羽般的暖光，遇冷便亮，一寸寸把寒风挡在体外，像雏鸟张开羽翼前的那层绒毛。
            new TechniqueRow(
                "tq_chuyu_rongguang", "雏羽·绒光", "Fledgling Feather: Downlight",
                "肩后透出绒羽般的暖光，遇冷便亮，一寸寸把寒风挡在体外，像雏鸟张开羽翼前的那层绒毛。",
                TechniqueId.Boon, "sprite_111", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFDA8A,
                0.61f, 1.2f, 3f,
                "shield", 3.5f, 9f),

            // 身法技 · 雏羽·轻步：借绒光一垫，人斜着挪出一小步，身形轻得像绒羽落地，近身的寒气与火星都落了个空。
            new TechniqueRow(
                "tq_chuyu_qibu", "雏羽·轻步", "Fledgling Feather: Light Step",
                "借绒光一垫，人斜着挪出一小步，身形轻得像绒羽落地，近身的寒气与火星都落了个空。",
                TechniqueId.Mobility, "sprite_111", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandRuneGlow", "HandEmbersFloat", 0xFFCE6E,
                0.45f, 1.2f, 2.2f,
                "dodge", 3f, 12f),

            // 护体技 · 雏羽·暖罩：暖白绒光在身外拢成一层薄罩，把寒风隔在外面，光不刺眼，只够暖一暖自己的后背。
            new TechniqueRow(
                "tq_chuyu_nuanzhao", "雏羽·暖罩", "Fledgling Feather: Warm Veil",
                "暖白绒光在身外拢成一层薄罩，把寒风隔在外面，光不刺眼，只够暖一暖自己的后背。",
                TechniqueId.Boon, "sprite_111", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFD684,
                0.5f, 1.2f, 3.5f,
                "shield", 3.5f, 13f),

            // 普攻起手 · 振羽·风扇：肩后短羽一振，热风像扇子一样往前扇开，近身的寒气与火星被一并拨到两边，风到他背后自己分开。
            new TechniqueRow(
                "tq_zhenyu_fengshan", "振羽·风扇", "First Flap: Fan Wind",
                "肩后短羽一振，热风像扇子一样往前扇开，近身的寒气与火星被一并拨到两边，风到他背后自己分开。",
                TechniqueId.Ranged, "sprite_112", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandEmber", "HandEmbersFloat", 0xFFB44A,
                0.72f, 1.9f, 1.5f,
                "shield", 2.5f, 4f),

            // 特征技 · 振羽·双振：短羽连着振了两振，三重波浪把身周三尺内的寒气推散，热光贴着肩背护住一圈，人还未带起。
            new TechniqueRow(
                "tq_zhenyu_shuangzhen", "振羽·双振", "First Flap: Double Flap",
                "短羽连着振了两振，三重波浪把身周三尺内的寒气推散，热光贴着肩背护住一圈，人还未带起。",
                TechniqueId.Boon, "sprite_112", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Wave,
                "HandEmber", "HandEmbersFloat", 0xFFBE5E,
                0.77f, 2.8f, 3.2f,
                "shield", 3.5f, 9f),

            // 身法技 · 振羽·斜步：顺着振羽的风势斜滑出半步，衣袍被热风带起，人在步间换了个位置，追来的锋芒落了空。
            new TechniqueRow(
                "tq_zhenyu_xiebux", "振羽·斜步", "First Flap: Slant Step",
                "顺着振羽的风势斜滑出半步，衣袍被热风带起，人在步间换了个位置，追来的锋芒落了空。",
                TechniqueId.Mobility, "sprite_112", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandEmber", "HandEmbersFloat", 0xFFAC3E,
                0.53f, 1.8f, 2.2f,
                "dodge", 3f, 12f),

            // 护体技 · 振羽·环障：热光在身外旋成一圈环障，近身的寒气撞上去便散，翅虽未成，三尺之内尚挡得住风。
            new TechniqueRow(
                "tq_zhenyu_huanzhang", "振羽·环障", "First Flap: Ring Barrier",
                "热光在身外旋成一圈环障，近身的寒气撞上去便散，翅虽未成，三尺之内尚挡得住风。",
                TechniqueId.Boon, "sprite_112", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandEmber", "HandEmbersFloat", 0xFFB856,
                0.6f, 1.8f, 3.5f,
                "shield", 4f, 13f),

            // 普攻起手 · 赤羽·赤斩：热血一涌，贴在臂膀的赤羽随手划出一道赤红斩弧，出手带火，擦过的皮肉留下一线发烫的红痕。
            new TechniqueRow(
                "tq_chiyu_chizhan", "赤羽·赤斩", "Scarlet Plumes: Scarlet Slash",
                "热血一涌，贴在臂膀的赤羽随手划出一道赤红斩弧，出手带火，擦过的皮肉留下一线发烫的红痕。",
                TechniqueId.Melee, "sprite_113", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandScorch", "HandRuneGlow", 0xFF8A2C,
                0.86f, 2.3f, 1.6f,
                "rage", 2.5f, 4f),

            // 特征技 · 赤羽·贴背：短羽上烧起赤色，一片片贴上脊背与臂膀，热光顺着脊背铺开，力气随之涨起，出手便带着火意。
            new TechniqueRow(
                "tq_chiyu_tiebei", "赤羽·贴背", "Scarlet Plumes: Back Attach",
                "短羽上烧起赤色，一片片贴上脊背与臂膀，热光顺着脊背铺开，力气随之涨起，出手便带着火意。",
                TechniqueId.Boon, "sprite_113", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Attach,
                "HandScorch", "HandRuneGlow", 0xFF963C,
                0.91f, 3.2f, 3.5f,
                "rage", 4f, 9f),

            // 控制技 · 赤羽·羽鞭：背后赤羽甩出长鞭般的热弧缠住对方手腕，红羽一收一紧，火气逼得人手臂发软，招式滞在半途。
            new TechniqueRow(
                "tq_chiyu_yubian", "赤羽·羽鞭", "Scarlet Plumes: Feather Lash",
                "背后赤羽甩出长鞭般的热弧缠住对方手腕，红羽一收一紧，火气逼得人手臂发软，招式滞在半途。",
                TechniqueId.Hex, "sprite_113", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandScorch", "HandRuneGlow", 0xFF7E20,
                0.76f, 3f, 2.2f,
                "weakened", 2.5f, 12f),

            // 护体技 · 赤羽·鳞披：赤羽在肩臂叠成一片鳞甲般的披护，火打在羽上只留一道白痕，羽缝里仍透着一线暗红。
            new TechniqueRow(
                "tq_chiyu_linpi", "赤羽·鳞披", "Scarlet Plumes: Scale Wrap",
                "赤羽在肩臂叠成一片鳞甲般的披护，火打在羽上只留一道白痕，羽缝里仍透着一线暗红。",
                TechniqueId.Boon, "sprite_113", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandScorch", "HandRuneGlow", 0xFF8428,
                0.71f, 2.2f, 3.5f,
                "shield", 3.5f, 13f),

            // 普攻起手 · 焰翅·翅掠：两扇焰翅尖往前一掠，划出一道下劈火弧，热锋扫过身前，借热风一带，人已滑出数步。
            new TechniqueRow(
                "tq_yanchi_chilve", "焰翅·翅掠", "Flame Wings: Wing Lash",
                "两扇焰翅尖往前一掠，划出一道下劈火弧，热锋扫过身前，借热风一带，人已滑出数步。",
                TechniqueId.Melee, "sprite_114", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "DetailedFireVortex", "HandEmbersFloat", 0xFF6E18,
                1.05f, 2.7f, 1.6f,
                null, 0f, 4f),

            // 特征技 · 焰翅·掠跃：赤羽连成焰翅张开，借一股热风把人托着掠出老远，翅尖火光一闪，落在十丈之外的位置。
            new TechniqueRow(
                "tq_yanchi_reyue", "焰翅·掠跃", "Flame Wings: Hot Leap",
                "赤羽连成焰翅张开，借一股热风把人托着掠出老远，翅尖火光一闪，落在十丈之外的位置。",
                TechniqueId.Mobility, "sprite_114", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "DetailedFireVortex", "HandEmbersFloat", 0xFF7C24,
                1.06f, 3.6f, 3.5f,
                "dodge", 4f, 9f),

            // 身法技 · 焰翅·折线：焰翅折成几道火线，人沿着折线连窜数段，身形在热风里忽左忽右，追兵的视线一时跟不上。
            new TechniqueRow(
                "tq_yanchi_zhexian", "焰翅·折线", "Flame Wings: Zigzag Dash",
                "焰翅折成几道火线，人沿着折线连窜数段，身形在热风里忽左忽右，追兵的视线一时跟不上。",
                TechniqueId.Mobility, "sprite_114", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandEmbersFloat", 0xFF6410,
                0.77f, 2.6f, 2.4f,
                "dodge", 3.5f, 12f),

            // 护体技 · 焰翅·翼光：焰翅收拢时翼光贴着身周铺开，热风裹着人浮沉其间，闪避间觉出轻了几分，翅尖尚不能持久。
            new TechniqueRow(
                "tq_yanchi_yiguang", "焰翅·翼光", "Flame Wings: Wing Glow",
                "焰翅收拢时翼光贴着身周铺开，热风裹着人浮沉其间，闪避间觉出轻了几分，翅尖尚不能持久。",
                TechniqueId.Boon, "sprite_114", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "DetailedFireVortex", "HandEmbersFloat", 0xFF721C,
                0.87f, 2.6f, 3.5f,
                "dodge", 3.5f, 13f),

            // 普攻起手 · 凤鸣·点鸣：喉中自鸣一声清越短啸，像指尖弹了一下弦，音波荡开，挨近的人心头先怯了半分。
            new TechniqueRow(
                "tq_fengming_dianming", "凤鸣·点鸣", "Phoenix Cry: Plucked Note",
                "喉中自鸣一声清越短啸，像指尖弹了一下弦，音波荡开，挨近的人心头先怯了半分。",
                TechniqueId.Ranged, "sprite_115", 5, 5,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandRuneGlow", 0xFF5E0E,
                1.29f, 3.9f, 1.7f,
                "weakened", 2.5f, 4f),

            // 特征技 · 凤鸣·环声：一声凤鸣环形荡开，声不震耳，周围人的勇气像被火舔过一样瘪下去，抬手都慢了一线。
            new TechniqueRow(
                "tq_fengming_huansheng", "凤鸣·环声", "Phoenix Cry: Ringing Tone",
                "一声凤鸣环形荡开，声不震耳，周围人的勇气像被火舔过一样瘪下去，抬手都慢了一线。",
                TechniqueId.Hex, "sprite_115", 5, 5,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandRuneGlow", 0xFF6C1E,
                1.38f, 4.8f, 3.2f,
                "weakened", 4f, 9f),

            // 控制技 · 凤鸣·弦缠：弦音般的热线蛇形绕上对方周身，一声接一声缠紧，人被鸣音扣住心神，一时怔住动作迟滞。
            new TechniqueRow(
                "tq_fengming_xianchan", "凤鸣·弦缠", "Phoenix Cry: String Bind",
                "弦音般的热线蛇形绕上对方周身，一声接一声缠紧，人被鸣音扣住心神，一时怔住动作迟滞。",
                TechniqueId.Hex, "sprite_115", 5, 5,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandDivineCircle", "HandRuneGlow", 0xFF5406,
                1.15f, 4.6f, 2.2f,
                "stunned", 2f, 12f),

            // 护体技 · 凤鸣·心脉：凤鸣落处心脉随节拍轻拍，热意顺着血脉涌上来，胆气随之振起，声散之后羽翼仍在身后。
            new TechniqueRow(
                "tq_fengming_xinmai", "凤鸣·心脉", "Phoenix Cry: Heart Beat",
                "凤鸣落处心脉随节拍轻拍，热意顺着血脉涌上来，胆气随之振起，声散之后羽翼仍在身后。",
                TechniqueId.Boon, "sprite_115", 5, 5,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandRuneGlow", 0xFF6616,
                1.07f, 3.8f, 3.5f,
                "rage", 3.5f, 13f),

            // 普攻起手 · 火凤临·翼掠：焰翅回掠划出一道回旋火弧，热风贴着地皮扫过，所过之处焦痕一线，人形火光已压到近前。
            new TechniqueRow(
                "tq_huofenglin_yilve", "火凤临·翼掠", "Phoenix Descends: Wing Sweep",
                "焰翅回掠划出一道回旋火弧，热风贴着地皮扫过，所过之处焦痕一线，人形火光已压到近前。",
                TechniqueId.Ranged, "sprite_116", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandDivineCircle", "DetailedFireVortex", 0xFF4A00,
                1.49f, 4.9f, 1.7f,
                "burning", 2.5f, 4f),

            // 特征技 · 火凤临·凤翼：一对完整焰翅自身后展开，凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红。
            new TechniqueRow(
                "tq_huofenglin_fengyi", "火凤临·凤翼", "Phoenix Descends: Phoenix Wings",
                "一对完整焰翅自身后展开，凤翼张起托着人浮在半空，热浪压地，翼下所过之处只剩焦红。",
                TechniqueId.Field, "sprite_116", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF5810,
                1.58f, 5.8f, 3.5f,
                "burning", 3.8f, 9f),

            // 控制技 · 火凤临·封柱：火柱自地面四柱拔起顶环合拢，把来敌困在火阵当中，热浪上下封死，一时挣不出这片火圈。
            new TechniqueRow(
                "tq_huofenglin_fengzhu", "火凤临·封柱", "Phoenix Descends: Pillar Bind",
                "火柱自地面四柱拔起顶环合拢，把来敌困在火阵当中，热浪上下封死，一时挣不出这片火圈。",
                TechniqueId.Hex, "sprite_116", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF4200,
                1.33f, 5.6f, 2.4f,
                "ds_rooted", 2.5f, 12f),

            // 终结技 · 火凤临·凤俯：人形火光缓缓自半空俯压下来，如浴火之凤落向地面，热浪压得整片地皮发焦，落地时只余一片赤红。
            new TechniqueRow(
                "tq_huofenglin_fengfu", "火凤临·凤俯", "Phoenix Descends: Plunge",
                "人形火光缓缓自半空俯压下来，如浴火之凤落向地面，热浪压得整片地皮发焦，落地时只余一片赤红。",
                TechniqueId.Field, "sprite_116", 6, 6,
                AbilityCostKind.Lifespan, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF5008,
                2.28f, 6f, 4f,
                "burning", 3.8f, 18f),

            // 普攻起手 · 天炽·日焰：身后热意直冲头顶，一道炽白细束自日轮方向射下，被照到的人只觉皮肉发烫，影子被光吞到脚底。
            new TechniqueRow(
                "tq_tianchi_riyan", "天炽·日焰", "Zenith Blaze: Sun Ray",
                "身后热意直冲头顶，一道炽白细束自日轮方向射下，被照到的人只觉皮肉发烫，影子被光吞到脚底。",
                TechniqueId.Ranged, "sprite_117", 6, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3A00,
                1.44f, 4.5f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 天炽·重环：热意在背后凝成冠形日环，三重光环一圈圈铺开，方圆数丈亮得刺眼，热得发白，人不敢仰头。
            new TechniqueRow(
                "tq_tianchi_chonghuan", "天炽·重环", "Zenith Blaze: Crown Ring",
                "热意在背后凝成冠形日环，三重光环一圈圈铺开，方圆数丈亮得刺眼，热得发白，人不敢仰头。",
                TechniqueId.Field, "sprite_117", 6, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF480C,
                1.54f, 5.4f, 3.5f,
                "burning", 3.8f, 9f),

            // 控制技 · 天炽·热涡：白光之下热浪在地面卷成热涡，旋流把来敌裹在当中，脚步被热气拖慢，周身光压令人难以立身。
            new TechniqueRow(
                "tq_tianchi_rewo", "天炽·热涡", "Zenith Blaze: Heat Vortex",
                "白光之下热浪在地面卷成热涡，旋流把来敌裹在当中，脚步被热气拖慢，周身光压令人难以立身。",
                TechniqueId.Hex, "sprite_117", 6, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3200,
                1.29f, 5.2f, 2.4f,
                "weakened", 2.5f, 12f),

            // 终结技 · 天炽·顶白：日头贴在背后亮到极处，天顶白闪轰然压下，白到极处再无更亮一层，照过之处一片焦红余烬。
            new TechniqueRow(
                "tq_tianchi_dingbai", "天炽·顶白", "Zenith Blaze: Zenith Flash",
                "日头贴在背后亮到极处，天顶白闪轰然压下，白到极处再无更亮一层，照过之处一片焦红余烬。",
                TechniqueId.Field, "sprite_117", 6, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF4206,
                2.21f, 5.6f, 4f,
                "burning", 3.8f, 18f),

            // 普攻起手 · 龙鳞·鳞撞：臂上浮起细密赤鳞，人借着鳞臂向前一撞，硬邦邦顶开来势，鳞面擦过只留下一道发白的红痕。
            new TechniqueRow(
                "tq_longlin_linchong", "龙鳞·鳞撞", "Dragon Scales: Scale Ram",
                "臂上浮起细密赤鳞，人借着鳞臂向前一撞，硬邦邦顶开来势，鳞面擦过只留下一道发白的红痕。",
                TechniqueId.Melee, "sprite_118", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandScorch", 0xFF7A2A,
                0.83f, 1.9f, 1.5f,
                null, 0f, 4f),

            // 特征技 · 龙鳞·鳞铺：皮肉下赤鳞一层层铺到半身，硬过铁片，火打在鳞上只留白痕，鳞缝里仍透着一线红热。
            new TechniqueRow(
                "tq_longlin_linpu", "龙鳞·鳞铺", "Dragon Scales: Scale Plate",
                "皮肉下赤鳞一层层铺到半身，硬过铁片，火打在鳞上只留白痕，鳞缝里仍透着一线红热。",
                TechniqueId.Boon, "sprite_118", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandScorch", 0xFF883A,
                0.88f, 2.8f, 3.5f,
                "shield", 4f, 9f),

            // 控制技 · 龙鳞·缠臂：鳞缝透出的热汽缠上对方手臂，一截截收紧，赤鳞贴住对方腕骨，人被这股热意拽得挪不开手。
            new TechniqueRow(
                "tq_longlin_chanbi", "龙鳞·缠臂", "Dragon Scales: Arm Bind",
                "鳞缝透出的热汽缠上对方手臂，一截截收紧，赤鳞贴住对方腕骨，人被这股热意拽得挪不开手。",
                TechniqueId.Hex, "sprite_118", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandScorch", 0xFF7220,
                0.74f, 2.6f, 2.2f,
                "ds_rooted", 2.5f, 12f),
        };
    }
}
