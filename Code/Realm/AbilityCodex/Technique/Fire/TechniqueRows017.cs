namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 8 批，30 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows017
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 炎轮·推轮：身后赤轮往前一推，滚出一道贴地热浪卷向敌手，轮转半圈，暑气先逼得对方退了半步。
            new TechniqueRow(
                "tq_yanlun_tuilun", "炎轮·推轮", "Wheel of Flame: Push",
                "身后赤轮往前一推，滚出一道贴地热浪卷向敌手，轮转半圈，暑气先逼得对方退了半步。",
                TechniqueId.Ranged, "sprite_130", 5, 5,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandDivineCircle", 0xFF8A2E,
                1.55f, 4.3f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 炎轮·环转：焰河在身周盘成一轮赤环缓缓转动，每转一圈热便涨一层，环内寒邪灼散，靠近者自退。
            new TechniqueRow(
                "tq_yanlun_huanzhuan", "炎轮·环转", "Wheel of Flame: Turn",
                "焰河在身周盘成一轮赤环缓缓转动，每转一圈热便涨一层，环内寒邪灼散，靠近者自退。",
                TechniqueId.Field, "sprite_130", 5, 5,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF9A3C,
                1.64f, 5.2f, 4f,
                "burning", 3.5f, 10f),

            // 控制技 · 炎轮·锁轮：赤轮横在敌手身前，火柱钉住四边逃路，轮子缓缓压住，让人半步也挪不开。
            new TechniqueRow(
                "tq_yanlun_suolun", "炎轮·锁轮", "Wheel of Flame: Lock",
                "赤轮横在敌手身前，火柱钉住四边逃路，轮子缓缓压住，让人半步也挪不开。",
                TechniqueId.Hex, "sprite_130", 5, 5,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF7A1A,
                1.29f, 4.2f, 2.4f,
                "ds_rooted", 2.5f, 12f),

            // 护体技 · 炎轮·护轮：赤轮转到手外，旋环屏障贴着身周缓缓护持，轮焰替人挡下迎面来的火与锋。
            new TechniqueRow(
                "tq_yanlun_hulun", "炎轮·护轮", "Wheel of Flame: Guard",
                "赤轮转到手外，旋环屏障贴着身周缓缓护持，轮焰替人挡下迎面来的火与锋。",
                TechniqueId.Boon, "sprite_130", 5, 5,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "DetailedFireVortex", "HandDivineCircle", 0xFFB060,
                1.09f, 4.2f, 3.5f,
                "shield", 4f, 14f),

            // 终结技 · 炎轮·火日：身后赤轮抬到半空压成一轮火日，烈日盘照着整片地界，光落之处一切都被暑气烘透。
            new TechniqueRow(
                "tq_yanlun_huori", "炎轮·火日", "Wheel of Flame: Fire Sun",
                "身后赤轮抬到半空压成一轮火日，烈日盘照着整片地界，光落之处一切都被暑气烘透。",
                TechniqueId.Field, "sprite_130", 5, 5,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFFD08A,
                2.09f, 5.4f, 4.5f,
                "burning", 4f, 20f),

            // 普攻起手 · 焚界·点火：抬手一指，一线火意落进前方地界，所点之处先亮起一点烧起来的许可。
            new TechniqueRow(
                "tq_fenjie_dianhuo", "焚界·点火", "Realm Burn: Ignite",
                "抬手一指，一线火意落进前方地界，所点之处先亮起一点烧起来的许可。",
                TechniqueId.Ranged, "sprite_131", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandDivineCircle", "DetailedFireVortex", 0xFF6E20,
                1.82f, 4.9f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 焚界·火界：火意铺开成一片火界，目光所及皆在燃烧之内，地界一层层烘烫，远山轮廓都在火里轻晃。
            new TechniqueRow(
                "tq_fenjie_huojie", "焚界·火界", "Realm Burn: Fire Realm",
                "火意铺开成一片火界，目光所及皆在燃烧之内，地界一层层烘烫，远山轮廓都在火里轻晃。",
                TechniqueId.Field, "sprite_131", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF7E2E,
                1.84f, 5.8f, 4.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 焚界·封界：火界收拢成牢笼般的四边火墙，封死窜逃的方向，困在界内的人只觉四面皆火。
            new TechniqueRow(
                "tq_fenjie_fengjie", "焚界·封界", "Realm Burn: Seal",
                "火界收拢成牢笼般的四边火墙，封死窜逃的方向，困在界内的人只觉四面皆火。",
                TechniqueId.Hex, "sprite_131", 6, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF5E0E,
                1.46f, 4.8f, 2.6f,
                "slowness", 3f, 12f),

            // 身法技 · 焚界·移界：借火界掩身，一步在火幕之间换了位置，焰光一闪，人已落在另一头。
            new TechniqueRow(
                "tq_fenjie_yijie", "焚界·移界", "Realm Burn: Shift",
                "借火界掩身，一步在火幕之间换了位置，焰光一闪，人已落在另一头。",
                TechniqueId.Mobility, "sprite_131", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandDivineCircle", "DetailedFireVortex", 0xFF9A4C,
                1.2f, 4.8f, 2f,
                "dodge", 2f, 14f),

            // 终结技 · 焚界·烧界：整片火界同时一亮，三重光晕压落下来，界内天地一齐被烧透烧白。
            new TechniqueRow(
                "tq_fenjie_shaojie", "焚界·烧界", "Realm Burn: Consume",
                "整片火界同时一亮，三重光晕压落下来，界内天地一齐被烧透烧白。",
                TechniqueId.Ranged, "sprite_131", 6, 6,
                AbilityCostKind.Lifespan, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFFC880,
                2.5f, 6f, 4.5f,
                "burning", 4f, 20f),

            // 普攻起手 · 炎皇·御火：经脉火流逆转为一缕温顺皇气，近身火意低首绕开，自身血气也随之一振。
            new TechniqueRow(
                "tq_yanhuang_yuhuo", "炎皇·御火", "Sovereign Flame: Command",
                "经脉火流逆转为一缕温顺皇气，近身火意低首绕开，自身血气也随之一振。",
                TechniqueId.Boon, "sprite_132", 7, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandRuneGlow", 0xFFE09A,
                1.86f, 5.1f, 2f,
                "rage", 3f, 4f),

            // 特征技 · 炎皇·皇气：皇气加身，冠形光环拢住周身，远近火焰俯首低伏，敌火入体便被皇气化去大半。
            new TechniqueRow(
                "tq_yanhuang_huangqi", "炎皇·皇气", "Sovereign Flame: Aura",
                "皇气加身，冠形光环拢住周身，远近火焰俯首低伏，敌火入体便被皇气化去大半。",
                TechniqueId.Boon, "sprite_132", 7, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandRuneGlow", 0xFFE8A8,
                1.96f, 5.8f, 4f,
                "rage", 4f, 10f),

            // 控制技 · 炎皇·压火：皇意压到敌手身上，对方火意先矮一头，攻势绵软压弱，难再抬起焰头。
            new TechniqueRow(
                "tq_yanhuang_yahuo", "炎皇·压火", "Sovereign Flame: Suppress",
                "皇意压到敌手身上，对方火意先矮一头，攻势绵软压弱，难再抬起焰头。",
                TechniqueId.Hex, "sprite_132", 7, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandDivineCircle", "HandRuneGlow", 0xFFD070,
                1.55f, 5f, 2.6f,
                "weakened", 2.5f, 12f),

            // 护体技 · 炎皇·帝屏：皇气在身外收拢成双翼薄壳，替人挡住来袭的锋火，近身之火皆被御在壳外。
            new TechniqueRow(
                "tq_yanhuang_diping", "炎皇·帝屏", "Sovereign Flame: Ward",
                "皇气在身外收拢成双翼薄壳，替人挡住来袭的锋火，近身之火皆被御在壳外。",
                TechniqueId.Boon, "sprite_132", 7, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandRuneGlow", 0xFFF0C8,
                1.45f, 5f, 3.5f,
                "shield", 4f, 14f),

            // 终结技 · 炎皇·万火俯首：皇气铺开成一片御火之场，万火俯首，自身火气一时臻于极盛，场中再无火焰敢与之争高。
            new TechniqueRow(
                "tq_yanhuang_wanfu", "炎皇·万火俯首", "Sovereign Flame: Submission",
                "皇气铺开成一片御火之场，万火俯首，自身火气一时臻于极盛，场中再无火焰敢与之争高。",
                TechniqueId.Field, "sprite_132", 7, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Buff, AbilityFxPattern.Field,
                "HandDivineCircle", "HandRuneGlow", 0xFFF6D8,
                2.71f, 6.2f, 4.5f,
                "rage", 4f, 20f),

            // 普攻起手 · 万炎·散星：一点火意散成万点星火，碎芒破空落向前方，看着轻，沾上皮肉便先烫出白点。
            new TechniqueRow(
                "tq_wanyan_sanxing", "万炎·散星", "Myriad Flames: Scatter",
                "一点火意散成万点星火，碎芒破空落向前方，看着轻，沾上皮肉便先烫出白点。",
                TechniqueId.Ranged, "sprite_133", 8, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "DetailedFireVortex", 0xFFCC7A,
                2.26f, 5.5f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 万炎·归雨：散入虚空的星火自四方同时归来，落成一场无声光雨，光过之处万物都被洗得发白。
            new TechniqueRow(
                "tq_wanyan_guiyu", "万炎·归雨", "Myriad Flames: Return Rain",
                "散入虚空的星火自四方同时归来，落成一场无声光雨，光过之处万物都被洗得发白。",
                TechniqueId.Field, "sprite_133", 8, 6,
                AbilityCostKind.Lifespan, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFFD89A,
                2.29f, 6.4f, 4.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 万炎·缠星：星火缠上敌手四肢，缎带般收束缠绕，把人钉在原地，等着那场光雨落下。
            new TechniqueRow(
                "tq_wanyan_chanxing", "万炎·缠星", "Myriad Flames: Bind",
                "星火缠上敌手四肢，缎带般收束缠绕，把人钉在原地，等着那场光雨落下。",
                TechniqueId.Hex, "sprite_133", 8, 6,
                AbilityCostKind.Lifespan, 0.08f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandDivineCircle", "DetailedFireVortex", 0xFFC06A,
                1.86f, 5.4f, 2.6f,
                "ds_rooted", 2.5f, 12f),

            // 身法技 · 万炎·换位：星火掩身一闪，身形在碎光里换了方位，残影未落，人已站到另一处。
            new TechniqueRow(
                "tq_wanyan_huanwei", "万炎·换位", "Myriad Flames: Shift",
                "星火掩身一闪，身形在碎光里换了方位，残影未落，人已站到另一处。",
                TechniqueId.Mobility, "sprite_133", 8, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandDivineCircle", "DetailedFireVortex", 0xFFE0B0,
                1.49f, 5.4f, 2f,
                "dodge", 2f, 14f),

            // 终结技 · 万炎·归宗：万点星火自天际齐落归位，白光铺天盖地压下，落过的地界只剩一片灼白。
            new TechniqueRow(
                "tq_wanyan_guizong", "万炎·归宗", "Myriad Flames: Return",
                "万点星火自天际齐落归位，白光铺天盖地压下，落过的地界只剩一片灼白。",
                TechniqueId.Ranged, "sprite_133", 8, 6,
                AbilityCostKind.Lifespan, 0.09f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFFF0D0,
                3.11f, 6.6f, 4.5f,
                "burning", 4f, 22f),

            // 普攻起手 · 终炎·余白：最后一点余白脱手成一线，平直送向前方，看似素淡，落点却已是火路的尽头。
            new TechniqueRow(
                "tq_zhongyan_yubai", "终炎·余白", "Last Flame: Remnant",
                "最后一点余白脱手成一线，平直送向前方，看似素淡，落点却已是火路的尽头。",
                TechniqueId.Ranged, "sprite_134", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "HandRuneGlow", 0xFFF4D8,
                2.51f, 5.7f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 终炎·尽路：余白铺成一片尽路之场，三重环光一层层压过，场中可烧之物皆已烧到尽头。
            new TechniqueRow(
                "tq_zhongyan_jinlu", "终炎·尽路", "Last Flame: End Road",
                "余白铺成一片尽路之场，三重环光一层层压过，场中可烧之物皆已烧到尽头。",
                TechniqueId.Field, "sprite_134", 9, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "HandRuneGlow", 0xFFF8E8,
                2.54f, 6.6f, 4.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 终炎·封步：余白织成穹顶火笼罩落，封死上下逃路，笼中人半步也越不过这道尽头。
            new TechniqueRow(
                "tq_zhongyan_fengbu", "终炎·封步", "Last Flame: Seal Step",
                "余白织成穹顶火笼罩落，封死上下逃路，笼中人半步也越不过这道尽头。",
                TechniqueId.Hex, "sprite_134", 9, 6,
                AbilityCostKind.Soul, 0.1f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandRuneGlow", 0xFFF0C8,
                2.04f, 5.6f, 2.6f,
                "ds_rooted", 2.5f, 12f),

            // 护体技 · 终炎·余壳：最后余白收拢成一层素白薄壳贴在身外，此后再无火焰能越过此壳一步。
            new TechniqueRow(
                "tq_zhongyan_yuke", "终炎·余壳", "Last Flame: Shell",
                "最后余白收拢成一层素白薄壳贴在身外，此后再无火焰能越过此壳一步。",
                TechniqueId.Boon, "sprite_134", 9, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandRuneGlow", 0xFFFCEE,
                1.74f, 5.6f, 3.5f,
                "shield", 4f, 14f),

            // 终结技 · 终炎·火尽：余白在天顶凝成一刹白闪，所有火焰同时安静下来，一闪之后，火路已走到尽头。
            new TechniqueRow(
                "tq_zhongyan_huojin", "终炎·火尽", "Last Flame: Final End",
                "余白在天顶凝成一刹白闪，所有火焰同时安静下来，一闪之后，火路已走到尽头。",
                TechniqueId.Field, "sprite_134", 9, 6,
                AbilityCostKind.Soul, 0.12f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "HandRuneGlow", 0xFFF6E0,
                3.45f, 6.8f, 4.5f,
                "burning", 4f, 22f),

            // 普攻起手 · 焚世·余火：把一世余温捻成一点火芯弹出去，钉进甲面后拖出一道烧白的尾痕。
            new TechniqueRow(
                "tq_fenshi_yuhuo", "焚世·余火", "World-Burning: Afterfire",
                "把一世余温捻成一点火芯弹出去，钉进甲面后拖出一道烧白的尾痕。",
                TechniqueId.Ranged, "sprite_135", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "DetailedFireVortex", 0xFFD8A0,
                2.4f, 4.6f, 3f,
                "burning", 3f, 4f),

            // 特征技 · 焚世·劫余焦土：把余温按进地面，焦土裂开一圈火口，踩上去的都要替这轮火世再烧一遍。
            new TechniqueRow(
                "tq_fenshi_jiaotu", "焚世·劫余焦土", "World-Burning: Scorched Remnant",
                "把余温按进地面，焦土裂开一圈火口，踩上去的都要替这轮火世再烧一遍。",
                TechniqueId.Field, "sprite_135", 9, 6,
                AbilityCostKind.Lifespan, 0.07f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFFB868,
                2.1f, 5.8f, 4f,
                "burning", 3f, 10f),

            // 控制技 · 焚世·烬笼：四角火柱拔地而起，把逃路钉死成一座还在发红的笼子。
            new TechniqueRow(
                "tq_fenshi_jinlong", "焚世·烬笼", "World-Burning: Cinder Cage",
                "四角火柱拔地而起，把逃路钉死成一座还在发红的笼子。",
                TechniqueId.Hex, "sprite_135", 9, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFFC078,
                1.9f, 4.8f, 2.4f,
                "ds_rooted", 2.5f, 12f),

            // 护体技 · 焚世·残温护世：把剩下的余温收拢成两层薄壳，贴在身外替人挡住还没散尽的火。
            new TechniqueRow(
                "tq_fenshi_canwen", "焚世·残温护世", "World-Burning: Lingering Warmth",
                "把剩下的余温收拢成两层薄壳，贴在身外替人挡住还没散尽的火。",
                TechniqueId.Boon, "sprite_135", 9, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "DetailedFireVortex", 0xFFE8C0,
                1.6f, 4.8f, 3.5f,
                "shield", 4f, 14f),

            // 终结技 · 焚世·一世归烬：一轮火世在身后压成一圈暗环，环心一亮，余波才真正落下。
            new TechniqueRow(
                "tq_fenshi_guijin", "焚世·一世归烬", "World-Burning: All Ashes",
                "一轮火世在身后压成一圈暗环，环心一亮，余波才真正落下。",
                TechniqueId.Ranged, "sprite_135", 9, 6,
                AbilityCostKind.Soul, 0.13f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFFEED0,
                3.3f, 6.4f, 4f,
                "burning", 4f, 20f),
        };
    }
}
