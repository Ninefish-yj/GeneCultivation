namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 5 批，52 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows014
    {
        internal static readonly TechniqueRow[] All =
        {
            // 特征技 · 炭火·焦印：炭心闷烫在衣料上烙出一块焦痕，拍掉之前那一下最灼人，印在便算留了名。
            new TechniqueRow(
                "tq_tanhuo_lao", "炭火·焦印", "Charcoal Fire: Brand Mark",
                "炭心闷烫在衣料上烙出一块焦痕，拍掉之前那一下最灼人，印在便算留了名。",
                TechniqueId.Hex, "sprite_084", 1, 1,
                AbilityCostKind.BodyHeat, 0.007f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandEmber", "HandAsh", 0xD87A38,
                0.55f, 1.8f, 2.8f,
                "burning", 3f, 10f),

            // 普攻起手 · 炭红·摆圈：一捧炭红围着人摆成一圈，块块暗红火沉，圈里每一脚都踩在烫意上。
            new TechniqueRow(
                "tq_tanhong_ba", "炭红·摆圈", "Glowing Coal: Place Ring",
                "一捧炭红围着人摆成一圈，块块暗红火沉，圈里每一脚都踩在烫意上。",
                TechniqueId.Field, "sprite_085", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandScorch", "HandEmber", 0xE26A22,
                0.69f, 2.1f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 炭红·环烤：炭红沿圈烧得发沉，越走越烫，站定反而好些，谁也不敢在圈里迈脚。
            new TechniqueRow(
                "tq_tanhong_huan", "炭红·环烤", "Glowing Coal: Ring Roast",
                "炭红沿圈烧得发沉，越走越烫，站定反而好些，谁也不敢在圈里迈脚。",
                TechniqueId.Field, "sprite_085", 2, 2,
                AbilityCostKind.BodyHeat, 0.014f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandScorch", "HandEmber", 0xE26A22,
                0.78f, 2.8f, 3.6f,
                "burning", 4f, 10f),

            // 普攻起手 · 炭爆·踩裂：后退半步一脚踩向闷到极处的炭块，热气轰然炸开，近者先被震得耳膜一紧。
            new TechniqueRow(
                "tq_tanbao_cai", "炭爆·踩裂", "Coal Burst: Trample",
                "后退半步一脚踩向闷到极处的炭块，热气轰然炸开，近者先被震得耳膜一紧。",
                TechniqueId.Ranged, "sprite_086", 3, 3,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandScorch", "HandScorch", 0xDE5E1C,
                0.9f, 2.1f, 1.5f,
                "burning", 3f, 4f),

            // 特征技 · 炭爆·碎喷：裂炭裹着碎红点满天喷出，热屑落地还在明灭，炸过的灰却再也点不着。
            new TechniqueRow(
                "tq_tanbao_shen", "炭爆·碎喷", "Coal Burst: Shrapnel",
                "裂炭裹着碎红点满天喷出，热屑落地还在明灭，炸过的灰却再也点不着。",
                TechniqueId.Field, "sprite_086", 3, 3,
                AbilityCostKind.Health, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandScorch", "HandScorch", 0xDE5E1C,
                1.02f, 2.8f, 2.8f,
                "burning", 4f, 10f),

            // 普攻起手 · 符纸·飞符：画了火纹的黄纸一折飞出手，半空里便自卷成一条短小发亮的火线。
            new TechniqueRow(
                "tq_fuzhi_fei", "符纸·飞符", "Charm Paper: Fly Out",
                "画了火纹的黄纸一折飞出手，半空里便自卷成一条短小发亮的火线。",
                TechniqueId.Ranged, "sprite_087", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandEmbersFloat", 0xE8B04E,
                0.48f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 符纸·自燃：符纸离手两尺便自卷自燃，火料只那么一点，烧到半途便薄成灰片。
            new TechniqueRow(
                "tq_fuzhi_ran", "符纸·自燃", "Charm Paper: Self Ignite",
                "符纸离手两尺便自卷自燃，火料只那么一点，烧到半途便薄成灰片。",
                TechniqueId.Ranged, "sprite_087", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandEmbersFloat", 0xE8B04E,
                0.54f, 1.7f, 2.6f,
                "burning", 3f, 10f),

            // 普攻起手 · 燃符·追迹：符尾点上寿火，纸没落地便追着人的后脚跟亮，一路贴着地面自己赶过去。
            new TechniqueRow(
                "tq_ranfu_zhui", "燃符·追迹", "Burning Talisman: Chase",
                "符尾点上寿火，纸没落地便追着人的后脚跟亮，一路贴着地面自己赶过去。",
                TechniqueId.Ranged, "sprite_088", 2, 2,
                AbilityCostKind.Lifespan, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Burst,
                "HandRuneGlow", "HandEmbersFloat", 0xECA43C,
                0.66f, 1.5f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 燃符·贴襟：符纸贴到人襟上才裂开，这一下比头一张凶，寿火烧尽便再没下笔的力气。
            new TechniqueRow(
                "tq_ranfu_tie", "燃符·贴襟", "Burning Talisman: Cling",
                "符纸贴到人襟上才裂开，这一下比头一张凶，寿火烧尽便再没下笔的力气。",
                TechniqueId.Hex, "sprite_088", 2, 2,
                AbilityCostKind.Lifespan, 0.014f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandEmbersFloat", 0xECA43C,
                0.75f, 2.2f, 3.2f,
                "burning", 4f, 10f),

            // 普攻起手 · 符焰·推轮：并指画完最后一笔，笔尾烧成半轮红火，往前一推成弧面压过去。
            new TechniqueRow(
                "tq_fuyan_tui", "符焰·推轮", "Talisman Flame: Push Arc",
                "并指画完最后一笔，笔尾烧成半轮红火，往前一推成弧面压过去。",
                TechniqueId.Ranged, "sprite_089", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandRuneGlow", "HandScorch", 0xF2902A,
                0.86f, 2.9f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 符焰·圆推：符上画的圈多大，火便烧多大，一圈半圆热浪层层往外推，圈外的便碰不着。
            new TechniqueRow(
                "tq_fuyan_bo", "符焰·圆推", "Talisman Flame: Round Surge",
                "符上画的圈多大，火便烧多大，一圈半圆热浪层层往外推，圈外的便碰不着。",
                TechniqueId.Field, "sprite_089", 3, 3,
                AbilityCostKind.BodyHeat, 0.028f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandRuneGlow", "HandScorch", 0xF2902A,
                0.97f, 3.6f, 3.2f,
                "burning", 4f, 10f),

            // 普攻起手 · 残焰·扑出：风把掌心那点红一压，它又昂头扑出，忽明忽暗之间仍是热的。
            new TechniqueRow(
                "tq_canyan_pu", "残焰·扑出", "Fading Flame: Dart Out",
                "风把掌心那点红一压，它又昂头扑出，忽明忽暗之间仍是热的。",
                TechniqueId.Ranged, "sprite_090", 3, 3,
                AbilityCostKind.BodyHeat, 0.015f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandScorch", "HandAsh", 0xE08A3A,
                0.77f, 1.7f, 1.5f,
                "burning", 2.8f, 4f),

            // 特征技 · 残焰·余扑：一簇残焰退回来前再燎一口，火势已去一半，这一下便是它最后的余力。
            new TechniqueRow(
                "tq_canyan_cu", "残焰·余扑", "Fading Flame: Last Lick",
                "一簇残焰退回来前再燎一口，火势已去一半，这一下便是它最后的余力。",
                TechniqueId.Ranged, "sprite_090", 3, 3,
                AbilityCostKind.BodyHeat, 0.021f,
                AbilityEffectKind.Dot, AbilityFxPattern.Burst,
                "HandScorch", "HandAsh", 0xE08A3A,
                0.87f, 2.4f, 2.8f,
                "burning", 3.5f, 10f),

            // 普攻起手 · 火衣·浮膜：颈侧浮起一层极淡的暗红热膜，贴身的冷气被隔在外头，膜薄得只护得住皮。
            new TechniqueRow(
                "tq_huoyi_mo", "火衣·浮膜", "Ember Cloak: Thin Film",
                "颈侧浮起一层极淡的暗红热膜，贴身的冷气被隔在外头，膜薄得只护得住皮。",
                TechniqueId.Boon, "sprite_091", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xE8762E,
                0.54f, 1.2f, 1.8f,
                "shield", 3f, 4f),

            // 特征技 · 火衣·贴身：热膜贴着皮肉慢慢铺开，连成一层暖衣，替人挡住外头的寒凉与轻击。
            new TechniqueRow(
                "tq_huoyi_pi", "火衣·贴身", "Ember Cloak: Lay Close",
                "热膜贴着皮肉慢慢铺开，连成一层暖衣，替人挡住外头的寒凉与轻击。",
                TechniqueId.Boon, "sprite_091", 1, 1,
                AbilityCostKind.BodyHeat, 0.014f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xE8762E,
                0.62f, 1.9f, 4.5f,
                "shield", 5f, 10f),

            // 变化技 · 火衣·撩边：衣角热膜一撩反扫过去，边上火丝轻轻一蹭，叫人一时气力发沉。
            new TechniqueRow(
                "tq_huoyi_liao", "火衣·撩边", "Ember Cloak: Hem Flick",
                "衣角热膜一撩反扫过去，边上火丝轻轻一蹭，叫人一时气力发沉。",
                TechniqueId.Hex, "sprite_091", 1, 1,
                AbilityCostKind.BodyHeat, 0.015f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandEmber", 0xE8762E,
                0.55f, 1.6f, 2.6f,
                "weakened", 3f, 11f),

            // 普攻起手 · 织焰·走线：袖口红线跟着心跳自己生长，一丝丝织进衣料，纹路一圈圈慢慢连成幅面。
            new TechniqueRow(
                "tq_zhiyan_zhi", "织焰·走线", "Weaving Flame: Thread",
                "袖口红线跟着心跳自己生长，一丝丝织进衣料，纹路一圈圈慢慢连成幅面。",
                TechniqueId.Boon, "sprite_092", 2, 2,
                AbilityCostKind.BodyHeat, 0.015f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandScorch", 0xEE6A20,
                0.68f, 1.7f, 1.8f,
                "shield", 3f, 4f),

            // 特征技 · 织焰·成幅：焰丝织成一片韧幅，衣料上层层叠叠愈收愈紧，护住身上这一方温暖。
            new TechniqueRow(
                "tq_zhiyan_cheng", "织焰·成幅", "Weaving Flame: Woven Cloth",
                "焰丝织成一片韧幅，衣料上层层叠叠愈收愈紧，护住身上这一方温暖。",
                TechniqueId.Boon, "sprite_092", 2, 2,
                AbilityCostKind.BodyHeat, 0.021f,
                AbilityEffectKind.Shield, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandScorch", 0xEE6A20,
                0.77f, 2.4f, 4.8f,
                "shield", 6f, 10f),

            // 变化技 · 织焰·织韧：焰丝缠到敌手衣料间交扣收紧，织得越久越韧，被缠住的人一时挣不脱。
            new TechniqueRow(
                "tq_zhiyan_jin", "织焰·织韧", "Weaving Flame: Interlace",
                "焰丝缠到敌手衣料间交扣收紧，织得越久越韧，被缠住的人一时挣不脱。",
                TechniqueId.Hex, "sprite_092", 2, 2,
                AbilityCostKind.BodyHeat, 0.022f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandScorch", 0xEE6A20,
                0.66f, 1.8f, 2.8f,
                "weakened", 3f, 11f),

            // 普攻起手 · 披炎·挑袍：肩背炎袍一振，贴身一记带焰的挑击，袍沿燎出的热气先扑到对方面门。
            new TechniqueRow(
                "tq_piyan_tiaopao", "披炎·挑袍", "Mantle of Flame: Robe Flick",
                "肩背炎袍一振，贴身一记带焰的挑击，袍沿燎出的热气先扑到对方面门。",
                TechniqueId.Melee, "sprite_093", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandRuneGlow", "DetailedFireVortex", 0xF25A14,
                0.9f, 2.3f, 1.8f,
                "rage", 3f, 4f),

            // 特征技 · 披炎·着袍：血一热，整件烧红的炎色袍子披上身来，出手比平日更重，周身像隔着一层温烫。
            new TechniqueRow(
                "tq_piyan_zhaopao", "披炎·着袍", "Mantle of Flame: Flame Cloak",
                "血一热，整件烧红的炎色袍子披上身来，出手比平日更重，周身像隔着一层温烫。",
                TechniqueId.Boon, "sprite_093", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "DetailedFireVortex", 0xF26A24,
                0.95f, 3f, 3.5f,
                "rage", 6f, 10f),

            // 变化技 · 披炎·燎近：炎袍翻卷向外一掠，凑近的皮肉先被燎得发麻发弱，焰色只擦着衣角掠过。
            new TechniqueRow(
                "tq_piyan_liaojin", "披炎·燎近", "Mantle of Flame: Singe Nearby",
                "炎袍翻卷向外一掠，凑近的皮肉先被燎得发麻发弱，焰色只擦着衣角掠过。",
                TechniqueId.Hex, "sprite_093", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandRuneGlow", "DetailedFireVortex", 0xE84E10,
                0.72f, 2.4f, 2.5f,
                "weakened", 3f, 11f),

            // 普攻起手 · 火浣衣·扫襟：燃烧却不烧主人的衣袍随手一拂，襟角扫出一道火痕，近身者先被热气顶开。
            new TechniqueRow(
                "tq_huohuanyi_saojin", "火浣衣·扫襟", "Fire-Rinsed Robe: Sweep Lapel",
                "燃烧却不烧主人的衣袍随手一拂，襟角扫出一道火痕，近身者先被热气顶开。",
                TechniqueId.Melee, "sprite_094", 4, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "DetailedFireVortex", "HandDivineCircle", 0xF24A0C,
                1.1f, 3.1f, 1.8f,
                null, 0f, 4f),

            // 特征技 · 火浣衣·裹身：火浣衣层层裹住身架，袍里的人像浸在温水里，外来的拳脚都被袍面一层灼力挡住。
            new TechniqueRow(
                "tq_huohuanyi_guoshen", "火浣衣·裹身", "Fire-Rinsed Robe: Wrap Guard",
                "火浣衣层层裹住身架，袍里的人像浸在温水里，外来的拳脚都被袍面一层灼力挡住。",
                TechniqueId.Boon, "sprite_094", 4, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "DetailedFireVortex", "HandDivineCircle", 0xF25A1A,
                1.02f, 3.8f, 4f,
                "shield", 6f, 10f),

            // 变化技 · 火浣衣·灼襟：袍焰自缝里外翻，贴着近身的皮肉灼出一层虚弱，衣角被风燎出一道白痕。
            new TechniqueRow(
                "tq_huohuanyi_zhuojin", "火浣衣·灼襟", "Fire-Rinsed Robe: Scorch Fold",
                "袍焰自缝里外翻，贴着近身的皮肉灼出一层虚弱，衣角被风燎出一道白痕。",
                TechniqueId.Hex, "sprite_094", 4, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "DetailedFireVortex", "HandDivineCircle", 0xE83E06,
                0.92f, 3.2f, 2.5f,
                "weakened", 3f, 11f),

            // 普攻起手 · 锻火·贴掌：掌心常年在炉边烤出的一层硬热，贴身按下去，只把接触的那一点烧红，不炸不溅。
            new TechniqueRow(
                "tq_duanhuo_tiezhang", "锻火·贴掌", "Forge Heat: Palm Press",
                "掌心常年在炉边烤出的一层硬热，贴身按下去，只把接触的那一点烧红，不炸不溅。",
                TechniqueId.Melee, "sprite_095", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "AtomBeam", 0xFF6A2A,
                0.62f, 1.2f, 1.2f,
                "burning", 2.5f, 3.5f),

            // 特征技 · 锻火·贯线：硬热压成一线递出，沿指节传到对方面前，余热贴着铁器慢慢熏出一层暗红。
            new TechniqueRow(
                "tq_duanhuo_guanxian", "锻火·贯线", "Forge Heat: Thread Line",
                "硬热压成一线递出，沿指节传到对方面前，余热贴着铁器慢慢熏出一层暗红。",
                TechniqueId.Ranged, "sprite_095", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandEmber", "AtomBeam", 0xFF7A3A,
                0.6f, 1.8f, 2.5f,
                "burning", 3f, 9f),

            // 变化技 · 锻火·蚀甲：残留的热意钻进甲片缝隙，让硬甲边缘发脆发软，重一击下去便容易磕出缺口。
            new TechniqueRow(
                "tq_duanhuo_shijia", "锻火·蚀甲", "Forge Heat: Ease Armor",
                "残留的热意钻进甲片缝隙，让硬甲边缘发脆发软，重一击下去便容易磕出缺口。",
                TechniqueId.Hex, "sprite_095", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandEmber", "AtomBeam", 0xE85A1A,
                0.55f, 1.2f, 2f,
                "weakened", 3f, 10f),

            // 普攻起手 · 淬火·撞汽：冷热在掌缘猛地一撞，炸起一片白汽，汽里夹着细碎火星，先把身前近处燎着。
            new TechniqueRow(
                "tq_cuihuo_zhuangqi", "淬火·撞汽", "Quenching Flash: Steam Clash",
                "冷热在掌缘猛地一撞，炸起一片白汽，汽里夹着细碎火星，先把身前近处燎着。",
                TechniqueId.Melee, "sprite_096", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandScorch", "AtomBeam", 0xFF561C,
                0.8f, 1.6f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 淬火·迸星：白汽腾起的瞬间火星四散迸出，专往甲缝衣褶里钻，像铁入水那一声轻响。
            new TechniqueRow(
                "tq_cuihuo_bengxing", "淬火·迸星", "Quenching Flash: Spark Burst",
                "白汽腾起的瞬间火星四散迸出，专往甲缝衣褶里钻，像铁入水那一声轻响。",
                TechniqueId.Ranged, "sprite_096", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandScorch", "AtomBeam", 0xFF662A,
                0.78f, 2.3f, 3f,
                "burning", 3.5f, 10f),

            // 变化技 · 淬火·迷雾：蒸腾的汽雾漫开一小片，落在雾里的人脚步发迟，火星贴着地面不肯轻易散。
            new TechniqueRow(
                "tq_cuihuo_maimu", "淬火·迷雾", "Quenching Flash: Daze Mist",
                "蒸腾的汽雾漫开一小片，落在雾里的人脚步发迟，火星贴着地面不肯轻易散。",
                TechniqueId.Hex, "sprite_096", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandScorch", "AtomBeam", 0xE84610,
                0.65f, 1.7f, 2.5f,
                "slow", 2.5f, 11f),

            // 普攻起手 · 淬焰·爬缝：一道白亮的焰线从甲沿爬进去，贴住缝口慢慢游走，甲面先起一层细细的裂纹。
            new TechniqueRow(
                "tq_cuiyan_pafeng", "淬焰·爬缝", "Tempered Flame: Creep Seam",
                "一道白亮的焰线从甲沿爬进去，贴住缝口慢慢游走，甲面先起一层细细的裂纹。",
                TechniqueId.Ranged, "sprite_097", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "DetailedFireVortex", 0xFF4A14,
                0.95f, 2.1f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 淬焰·缠游：淬过的火凝成一线缠着硬甲游走，把硬物淬得更硬更脆，余温久久附在甲面不散。
            new TechniqueRow(
                "tq_cuiyan_chanyou", "淬焰·缠游", "Tempered Flame: Winded Thread",
                "淬过的火凝成一线缠着硬甲游走，把硬物淬得更硬更脆，余温久久附在甲面不散。",
                TechniqueId.Ranged, "sprite_097", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandScorch", "DetailedFireVortex", 0xFF5A20,
                0.92f, 2.8f, 3.5f,
                "burning", 5f, 10f),

            // 变化技 · 淬焰·脆甲：焰线抽走甲片里的韧劲，整块硬甲变得一碰就裂，再受重击时缺口顺着细纹蔓延。
            new TechniqueRow(
                "tq_cuiyan_cuijia", "淬焰·脆甲", "Tempered Flame: Brittle Plate",
                "焰线抽走甲片里的韧劲，整块硬甲变得一碰就裂，再受重击时缺口顺着细纹蔓延。",
                TechniqueId.Hex, "sprite_097", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandScorch", "DetailedFireVortex", 0xE83E0A,
                0.82f, 2.2f, 2.5f,
                "weakened", 3f, 11f),

            // 普攻起手 · 铸铁焰·闷锤：压到发黑的实心焰一掌闷击出去，落下去没有火光，只一声闷响把对方钉在原地。
            new TechniqueRow(
                "tq_zhutieyan_menchui", "铸铁焰·闷锤", "Cast Flame: Muted Hammer",
                "压到发黑的实心焰一掌闷击出去，落下去没有火光，只一声闷响把对方钉在原地。",
                TechniqueId.Melee, "sprite_098", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "AtomBeam", "DetailedFireVortex", 0xFF3E0A,
                1.24f, 1.9f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 铸铁焰·贯流：一截铁一样沉的焰段掷出，粗束压着空气推进，铁甲连着人被一路顶得退无可退。
            new TechniqueRow(
                "tq_zhutieyan_guanliu", "铸铁焰·贯流", "Cast Flame: Torrent Beam",
                "一截铁一样沉的焰段掷出，粗束压着空气推进，铁甲连着人被一路顶得退无可退。",
                TechniqueId.Ranged, "sprite_098", 4, 4,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "AtomBeam", "DetailedFireVortex", 0xFF4A14,
                1.16f, 2.6f, 3f,
                "burning", 5f, 10f),

            // 变化技 · 铸铁焰·钉身：沉焰余势锁在对方腿脚，像铁钉钉住一般，挣扎之间动弹不得，身板先被压得发僵。
            new TechniqueRow(
                "tq_zhutieyan_dingshen", "铸铁焰·钉身", "Cast Flame: Nail Down",
                "沉焰余势锁在对方腿脚，像铁钉钉住一般，挣扎之间动弹不得，身板先被压得发僵。",
                TechniqueId.Hex, "sprite_098", 4, 4,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "AtomBeam", "DetailedFireVortex", 0xE83206,
                0.95f, 2f, 2.5f,
                "ds_rooted", 2.5f, 12f),

            // 普攻起手 · 燃肤·蹭燎：手背随手擦过衣角，皮肤渗出的热气一沾火星便烧起，凑近的皮肉先被蹭出薄烟。
            new TechniqueRow(
                "tq_ranfu_cengliao", "燃肤·蹭燎", "Skin Ignite: Brush Singe",
                "手背随手擦过衣角，皮肤渗出的热气一沾火星便烧起，凑近的皮肉先被蹭出薄烟。",
                TechniqueId.Melee, "sprite_099", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandEmber", "HandScorch", 0xFF7A3A,
                0.75f, 1.5f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 燃肤·渗油：皮肤表面渗出一层薄油样的热气，向外一蓬爆散，沾着的地方灭得掉，却总留着焦味。
            new TechniqueRow(
                "tq_ranfu_shenyou", "燃肤·渗油", "Skin Ignite: Seep Oil",
                "皮肤表面渗出一层薄油样的热气，向外一蓬爆散，沾着的地方灭得掉，却总留着焦味。",
                TechniqueId.Ranged, "sprite_099", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFF8A4A,
                0.72f, 2.2f, 3f,
                "burning", 4f, 10f),

            // 变化技 · 燃肤·留焦：燎过的皮肉留下一层焦痕，火气虽退，那份发烫的虚弱却缠在身上迟迟不散。
            new TechniqueRow(
                "tq_ranfu_liujiao", "燃肤·留焦", "Skin Ignite: Mark Char",
                "燎过的皮肉留下一层焦痕，火气虽退，那份发烫的虚弱却缠在身上迟迟不散。",
                TechniqueId.Hex, "sprite_099", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandEmber", "HandScorch", 0xE86A2A,
                0.65f, 1.6f, 2.5f,
                "weakened", 3f, 11f),

            // 普攻起手 · 燃骨·逼指：骨缝里逼出一股烫意，一指按向对方关节，皮肉未必见伤，骨节里却先烧得发响。
            new TechniqueRow(
                "tq_rangu_bizhi", "燃骨·逼指", "Bone Burn: Press Finger",
                "骨缝里逼出一股烫意，一指按向对方关节，皮肉未必见伤，骨节里却先烧得发响。",
                TechniqueId.Melee, "sprite_100", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandScorch", "AtomBeam", 0xFF5A1C,
                0.95f, 1.9f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 燃骨·钻缝：热意顺着骨缝往里钻，贴着骨骼游走，膝盖骨里像揣了一块炭，走两步便轻轻作响。
            new TechniqueRow(
                "tq_rangu_zuanfeng", "燃骨·钻缝", "Bone Burn: Drill Seam",
                "热意顺着骨缝往里钻，贴着骨骼游走，膝盖骨里像揣了一块炭，走两步便轻轻作响。",
                TechniqueId.Ranged, "sprite_100", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandScorch", "AtomBeam", 0xFF662A,
                0.92f, 2.6f, 3.5f,
                "burning", 5f, 10f),

            // 变化技 · 燃骨·酸软：烧过的骨节酸软发胀，腿脚使不上力，旁人看去气色如常，只步子比先前慢了半拍。
            new TechniqueRow(
                "tq_rangu_suanruan", "燃骨·酸软", "Bone Burn: Numb Limb",
                "烧过的骨节酸软发胀，腿脚使不上力，旁人看去气色如常，只步子比先前慢了半拍。",
                TechniqueId.Hex, "sprite_100", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandScorch", "AtomBeam", 0xE84E14,
                0.8f, 2f, 2.5f,
                "weakened", 3f, 11f),

            // 普攻起手 · 燃躯·卷风：整副身架从里到外燃着，掠过之处卷出一阵焦热风，草皮贴着风先一步卷了起来。
            new TechniqueRow(
                "tq_ranqu_juanfeng", "燃躯·卷风", "Frame Ablaze: Sweep Wind",
                "整副身架从里到外燃着，掠过之处卷出一阵焦热风，草皮贴着风先一步卷了起来。",
                TechniqueId.Ranged, "sprite_101", 4, 4,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFF460E,
                1.2f, 2.9f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 燃躯·踏土：燃着的躯壳一步步踩过去，身后留下两道焦黑脚印，脚边一小片土被烤成卷曲的灰。
            new TechniqueRow(
                "tq_ranqu_tatu", "燃躯·踏土", "Frame Ablaze: Tread Ash",
                "燃着的躯壳一步步踩过去，身后留下两道焦黑脚印，脚边一小片土被烤成卷曲的灰。",
                TechniqueId.Field, "sprite_101", 4, 4,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandScorch", 0xFF5418,
                1.1f, 3.6f, 3.5f,
                "burning", 4f, 10f),

            // 变化技 · 燃躯·逼退：周身焦热猛地一荡，近旁的人被热浪逼得连连后退，脚步迟滞，衣角先一步卷曲发软。
            new TechniqueRow(
                "tq_ranqu_bitui", "燃躯·逼退", "Frame Ablaze: Beat Back",
                "周身焦热猛地一荡，近旁的人被热浪逼得连连后退，脚步迟滞，衣角先一步卷曲发软。",
                TechniqueId.Hex, "sprite_101", 4, 4,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xE83A08,
                0.9f, 3f, 2.5f,
                "slow", 2.5f, 11f),

            // 普攻起手 · 火蛇·蹿咬：臂膀上的火蛇纹路一蹿而出，张口朝对方面前咬一口，咬过便缩回皮里，不肯多留。
            new TechniqueRow(
                "tq_huoshe_cuanyao", "火蛇·蹿咬", "Fire Serpent: Lunge Bite",
                "臂膀上的火蛇纹路一蹿而出，张口朝对方面前咬一口，咬过便缩回皮里，不肯多留。",
                TechniqueId.Ranged, "sprite_102", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandEmber", "HandScorch", 0xFF6A1A,
                0.64f, 1.3f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 火蛇·游纹：小臂上那道红纹缓缓游动，贴着地面窜出几线火痕，遇敌便绕着对方脚踝打转撕咬。
            new TechniqueRow(
                "tq_huoshe_youwen", "火蛇·游纹", "Fire Serpent: Wandering Mark",
                "小臂上那道红纹缓缓游动，贴着地面窜出几线火痕，遇敌便绕着对方脚踝打转撕咬。",
                TechniqueId.Ranged, "sprite_102", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandEmber", "HandScorch", 0xFF7A2A,
                0.62f, 2f, 3f,
                "burning", 3f, 10f),

            // 变化技 · 火蛇·缠绊：火蛇纹路贴地一缠，绊住对方腿脚，缠得不算紧，却烫得人不敢低头去挣开。
            new TechniqueRow(
                "tq_huoshe_chanban", "火蛇·缠绊", "Fire Serpent: Constrain Bind",
                "火蛇纹路贴地一缠，绊住对方腿脚，缠得不算紧，却烫得人不敢低头去挣开。",
                TechniqueId.Hex, "sprite_102", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandEmber", "HandScorch", 0xE85A10,
                0.55f, 1.4f, 2f,
                "ds_rooted", 2.5f, 11f),

            // 普攻起手 · 赤练·甩鞭：红纹从肩头甩出像一条活绳，半空里一抖，赤练似的鞭影扫向对方身前，烫出一道红痕。
            new TechniqueRow(
                "tq_chilian_shuaibian", "赤练·甩鞭", "Chain of Scarlet: Whip Lash",
                "红纹从肩头甩出像一条活绳，半空里一抖，赤练似的鞭影扫向对方身前，烫出一道红痕。",
                TechniqueId.Ranged, "sprite_103", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandScorch", "HandEmbersFloat", 0xFF5A12,
                0.82f, 1.9f, 1.7f,
                "burning", 3f, 4f),

            // 特征技 · 赤练·绕缠：赤练蹿出去后在人身上绕了两圈，一圈扣住肩臂一圈缠到腰侧，烫得皮肉不敢随便挣。
            new TechniqueRow(
                "tq_chilian_raochuan", "赤练·绕缠", "Chain of Scarlet: Loop Twine",
                "赤练蹿出去后在人身上绕了两圈，一圈扣住肩臂一圈缠到腰侧，烫得皮肉不敢随便挣。",
                TechniqueId.Ranged, "sprite_103", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandScorch", "HandEmbersFloat", 0xFF6620,
                0.78f, 2.6f, 3.5f,
                "burning", 4f, 10f),

            // 变化技 · 赤练·勒滞：赤练勒紧一圈，箍得对方身形发沉，步子像被绳子牵着，想快也快不起来。
            new TechniqueRow(
                "tq_chilian_lezhi", "赤练·勒滞", "Chain of Scarlet: Bind Lag",
                "赤练勒紧一圈，箍得对方身形发沉，步子像被绳子牵着，想快也快不起来。",
                TechniqueId.Hex, "sprite_103", 2, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandScorch", "HandEmbersFloat", 0xE84A0C,
                0.68f, 2f, 2.5f,
                "slow", 2.5f, 11f),
        };
    }
}
