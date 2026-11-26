// ============================================================
// 招式注册表（v0.21.0）
// 所有世界观招式的唯一数据源（单一职责：数据与匹配）。
// 招式与超能标签的对应关系集中在这里，AI 只问"该用哪招"。
// 名称全部为本模组超能世界观原创。
// ============================================================
using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    public static class CombatMoveRegistry
    {
        private static readonly List<CombatMove> _all = new List<CombatMove>();

        /// <summary>超能标签 → 最贴合的招式（数据驱动匹配表）。</summary>
        private static readonly Dictionary<string, string> _tagToMove = new Dictionary<string, string>();

        /// <summary>拥有外部序列帧演出的招式 id（Cast 路径与 AI 路径共用同一份白名单）。</summary>
        private static readonly HashSet<string> _externalFrameMoves = new HashSet<string>
        {
            "mv_fate_verdict", "mv_concept_null", "mv_blade_downfall", "mv_blood_ocean",
            "mv_space_tear", "mv_holy_judgment", "mv_element_doom"
        };

        /// <summary>
        /// 超能十二系 → 三档技能（轻击 / 重击 / 终极）。
        /// 配对根数据：技能只从超能所属系列里取，不再按境界硬套别系大招。
        /// </summary>
        private static readonly Dictionary<AbilitySeries, string[]> _seriesKit =
            new Dictionary<AbilitySeries, string[]>
        {
            { AbilitySeries.Element,    new[] { "mv_wind_reap",     "mv_fire_blast",     "mv_element_doom"  } },
            { AbilitySeries.Beast,      new[] { "mv_beast_frenzy",  "mv_body_slam",      "mv_beast_avatar"  } },
            { AbilitySeries.Body,       new[] { "mv_headbutt",      "mv_blood_sacrifice","mv_blood_ocean"   } },
            { AbilitySeries.Perception, new[] { "mv_seal_point",    "mv_mind_storm",     "mv_spirit_sense"  } },
            { AbilitySeries.Mind,       new[] { "mv_mind_prick",    "mv_mind_storm",     "mv_mind_abyss"    } },
            { AbilitySeries.Space,      new[] { "mv_wind_uppercut", "mv_gravity_warp",   "mv_space_tear"    } },
            { AbilitySeries.Time,       new[] { "mv_time_flick",    "mv_gravity_warp",   "mv_time_freeze"   } },
            { AbilitySeries.Life,       new[] { "mv_regen_field",   "mv_thorn_bind",     "mv_life_bloom"    } },
            { AbilitySeries.Death,      new[] { "mv_poison_palm",   "mv_soul_harvest",   "mv_death_ferry"   } },
            { AbilitySeries.Fate,       new[] { "mv_fate_pluck",    "mv_light_reflect",  "mv_fate_verdict"  } },
            { AbilitySeries.Machine,    new[] { "mv_jab",           "mv_metal_storm",    "mv_machine_flood" } },
            { AbilitySeries.Concept,    new[] { "mv_concept_touch",  "mv_steel_guard",    "mv_concept_null"  } },
        };

        /// <summary>全部招式（只读）。</summary>
        public static IReadOnlyList<CombatMove> All => _all;

        static CombatMoveRegistry()
        {
            // ---- 元素系 ----
            Register(new CombatMove("mv_fire_blast", "焰爆术", MoveWeight.Heavy, MoveKind.Blast,
                MoveTerrain.Magma, 4, 6f,
                "凝聚烈焰轰爆大地，灼烧成岩浆（火系重击）。", "Plasma", "Burn", "Fire")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Pulse, HitFeel.Hard));
            Register(new CombatMove("mv_ice_nova", "冰霜新星", MoveWeight.Heavy, MoveKind.Blast,
                MoveTerrain.Crater, 4, 7f,
                "冰霜以自身为中心炸开，地面崩裂成坑（冰系重击）。", "Frost", "Frostbite")
                .WithChoreo(PoseVariation.Standard, FxRhythm.Pulse, HitFeel.Medium));
            Register(new CombatMove("mv_thunder_judge", "雷劫轰顶", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Scorch, 5, 8f,
                "引天雷劈落，焦痕蔓延（雷系重击）。", "Thunder", "Chain")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Triple, HitFeel.Hard));
            Register(new CombatMove("mv_earth_rend", "大地崩裂", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Furrow, 3, 7f,
                "一拳砸裂大地，裂缝沿直线蔓延（土系重击）。", "Earth", "Gravity", "Knockback")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Cascade, HitFeel.Hard));
            Register(new CombatMove("mv_wind_reap", "风镰回旋", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3f,
                "风刃回旋收割，轻快连斩（风系轻击）。", "Wind", "Crit", "MultiShot")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Double, HitFeel.Soft));
            Register(new CombatMove("mv_water_prison", "水牢困锁", MoveWeight.Light, MoveKind.Domain,
                MoveTerrain.None, 2, 4f,
                "水幕合拢成牢，困锁目标（水系控制）。", "Water", "Entangle", "Slow")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Soft));
            // ---- 血神系 ----
            Register(new CombatMove("mv_blood_moon", "血月斩", MoveWeight.Heavy, MoveKind.Slash,
                MoveTerrain.Crater, 5, 8f,
                "血月弯刃横斩，饮血成坑（血神系重击）。", "Blood", "Lifesteal", "Berserk")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Double, HitFeel.Hard));
            // ---- 机械系 ----
            Register(new CombatMove("mv_metal_storm", "机械风暴", MoveWeight.Heavy, MoveKind.Chain,
                MoveTerrain.Scorch, 4, 7f,
                "金属碎片风暴连锁扫射（机械系重击）。", "Metal", "Magnetism", "Chain")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Triple, HitFeel.Medium));
            // ---- 时空系 ----
            Register(new CombatMove("mv_space_tear", "空间撕裂", MoveWeight.Ultimate, MoveKind.Beam,
                MoveTerrain.Furrow, 9, 20f,
                "撕裂空间，裂缝吞噬大地（时空系终极）。", "Teleport", "Gravity", "Execute")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Cascade, HitFeel.Launcher));
            Register(new CombatMove("mv_time_freeze", "时间凝滞", MoveWeight.Ultimate, MoveKind.Domain,
                MoveTerrain.None, 9, 22f,
                "领域内时间凝滞，万物迟滞（时间系终极）。", "TimeSlow", "Domain")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Single, HitFeel.Medium));
            // ---- 召唤系 ----
            Register(new CombatMove("mv_call_legion", "万灵召唤", MoveWeight.Heavy, MoveKind.Summon,
                MoveTerrain.None, 4, 9f,
                "开启万灵之门，召出助战军团（召唤系重击）。", "Summon")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Pulse, HitFeel.Medium));
            // ---- 光明/黑暗系 ----
            Register(new CombatMove("mv_holy_judgment", "圣光审判", MoveWeight.Ultimate, MoveKind.Beam,
                MoveTerrain.Scorch, 10, 24f,
                "圣光天罚贯穿，焦土百里（光明系终极）。", "Light", "Execute", "Cleanse")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Triple, HitFeel.Hard));
            Register(new CombatMove("mv_shadow_veil", "暗影降临", MoveWeight.Heavy, MoveKind.Domain,
                MoveTerrain.Crater, 6, 10f,
                "夜幕笼罩，暗影侵蚀大地（黑暗系重击）。", "Shadow", "Domain", "Fear")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Medium));
            // ---- 精神/命运/死亡系 ----
            Register(new CombatMove("mv_mind_storm", "精神风暴", MoveWeight.Heavy, MoveKind.Domain,
                MoveTerrain.None, 6, 9f,
                "精神风暴席卷全场（精神系重击）。", "Telekinesis", "Illusion", "Fear")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Pulse, HitFeel.Medium));
            Register(new CombatMove("mv_fate_verdict", "命运裁决", MoveWeight.Ultimate, MoveKind.Strike,
                MoveTerrain.Magma, 11, 26f,
                "裁决落下，因果崩塌成熔岩（命运系终极）。", "Curse", "Reflect", "Execute")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Cascade, HitFeel.Launcher));
            Register(new CombatMove("mv_soul_harvest", "灵魂收割", MoveWeight.Heavy, MoveKind.Slash,
                MoveTerrain.Crater, 7, 11f,
                "收割灵魂，地面随镰刀崩裂（死亡系重击）。", "Soul", "Execute", "Aging")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Triple, HitFeel.Hard));

            // ---- v0.21.11 补全：强化/血肉/自然系（世界观原创命名）----
            Register(new CombatMove("mv_beast_frenzy", "狂兽冲撞", MoveWeight.Light, MoveKind.Lunge,
                MoveTerrain.None, 3, 3.5f,
                "兽性觉醒，四肢伏地猛冲撕咬（强化系突进）。", "Berserk", "MultiShot")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Soft));
            Register(new CombatMove("mv_steel_guard", "金刚护体", MoveWeight.Heavy, MoveKind.Buff,
                MoveTerrain.None, 4, 8f,
                "钢铁意志外放，金芒护体震荡（强化/机械系防守）。", "Buff", "Shield", "Metal")
                .WithChoreo(PoseVariation.Standard, FxRhythm.Pulse, HitFeel.Soft));
            Register(new CombatMove("mv_blood_sacrifice", "血祭爆发", MoveWeight.Heavy, MoveKind.Blast,
                MoveTerrain.Crater, 6, 10f,
                "燃烧自身鲜血引爆周身，血浪成坑（血肉系重击）。", "Blood", "Drain", "Berserk")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Double, HitFeel.Hard));
            Register(new CombatMove("mv_regen_field", "再生领域", MoveWeight.Light, MoveKind.Domain,
                MoveTerrain.None, 5, 6f,
                "脚下藤蔓生根、绿光回涌，领域内快速再生（血肉/自然系领域）。", "Regeneration", "Heal", "HealAlly")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Pulse, HitFeel.Soft));
            Register(new CombatMove("mv_thorn_bind", "荆棘囚笼", MoveWeight.Heavy, MoveKind.Domain,
                MoveTerrain.None, 3, 7f,
                "荆棘破土合拢成笼，困锁目标（自然系控制）。", "Thorns", "Entangle")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Medium));
            Register(new CombatMove("mv_wood_whiplash", "藤蔓鞭击", MoveWeight.Light, MoveKind.Chain,
                MoveTerrain.None, 2, 3f,
                "藤蔓长鞭连抽，缚缠横扫（自然系轻击）。", "Thorns", "Entangle", "Water")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Double, HitFeel.Soft));

            // ---- v0.21.28 战斗本能连击：现实格斗逻辑（挑空起手→追击→擒抱→防反）----
            // 挑空系：命中后把目标送入腾空（Launched）
            Register(new CombatMove("mv_wind_uppercut", "上勾拳", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 4f,
                "贴身近战时自下而上挥拳，将目标挑离地面——腾空失去重心，是连招起手（风系发力加持）。", "Wind", "Crit")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Single, HitFeel.Medium));
            CombatMove cmWindUp = Get("mv_wind_uppercut");
            if (cmWindUp != null) cmWindUp.LinkOut = LinkState.Launched;
            Register(new CombatMove("mv_soul_lift", "顶膝", MoveWeight.Heavy, MoveKind.Slash,
                MoveTerrain.Crater, 6, 10f,
                "贴身提膝顶起目标，令其浮空失衡——近战挑空的标准动作（死亡系噬魂催力）。", "Soul", "Execute")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmSoulLift = Get("mv_soul_lift");
            if (cmSoulLift != null) cmSoulLift.LinkOut = LinkState.Launched;
            // 追击系：目标处于失衡状态才可衔接（衔击 ×1.5）
            Register(new CombatMove("mv_blade_downfall", "空中肘击", MoveWeight.Ultimate, MoveKind.Strike,
                MoveTerrain.Crater, 9, 22f,
                "跃起对腾空目标迎头肘击，砸回地面——空中追击的实战动作（空间系瞬身跃击）。", "Execute", "Teleport", "Space")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Single, HitFeel.Launcher));
            CombatMove cmBladeDown = Get("mv_blade_downfall");
            if (cmBladeDown != null) cmBladeDown.LinkIn = LinkState.Launched;
            Register(new CombatMove("mv_earth_dent", "抱摔砸地", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Crater, 5, 8f,
                "抓住失衡目标顺势抱起，朝地面砸落——倒地追击的压制动作（土系引力加持）。", "Earth", "Gravity", "Knockback")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmEarthDent = Get("mv_earth_dent");
            if (cmEarthDent != null) cmEarthDent.LinkIn = LinkState.Down;
            // 擒拿系：抓取目标摔投（控制衔接）
            Register(new CombatMove("mv_thorn_grapple", "擒拿", MoveWeight.Heavy, MoveKind.Chain,
                MoveTerrain.None, 4, 9f,
                "藤蔓缠住目标手臂拽近，顺势擒拿制住——近战缠斗抓取（自然系荆棘借力）。", "Thorns", "Entangle")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Medium));
            CombatMove cmThornGrab = Get("mv_thorn_grapple");
            if (cmThornGrab != null) cmThornGrab.IsGrapple = true;
            Register(new CombatMove("mv_psychic_grip", "擒抱", MoveWeight.Heavy, MoveKind.Chain,
                MoveTerrain.None, 6, 10f,
                "念力化为无形抓手，将目标擒抱拉近抛掷——近战投技（精神系念动力）。", "Telekinesis", "Illusion")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmPsychicGrip = Get("mv_psychic_grip");
            if (cmPsychicGrip != null) cmPsychicGrip.IsGrapple = true;
            // 反震系：防御超能受击时弹开攻击并反伤
            Register(new CombatMove("mv_light_reflect", "格挡反击", MoveWeight.Heavy, MoveKind.Buff,
                MoveTerrain.None, 7, 11f,
                "正面格挡后立刻反击弹开攻击者——防反实战动作（光明系圣光护体）。", "Light", "Shield", "Buff")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Medium));
            CombatMove cmLightReflect = Get("mv_light_reflect");
            if (cmLightReflect != null) cmLightReflect.IsCounter = true;
            Register(new CombatMove("mv_gravity_warp", "卸力反震", MoveWeight.Heavy, MoveKind.Buff,
                MoveTerrain.None, 8, 12f,
                "以引力扭曲卸掉来势，顺势反震弹开——防反实战动作（时空系卸力）。", "Gravity", "Teleport", "Shield")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Single, HitFeel.Medium));
            CombatMove cmGravityWarp = Get("mv_gravity_warp");
            if (cmGravityWarp != null) cmGravityWarp.IsCounter = true;

            // ---- v0.21.35 通用格斗招扩充：现实格斗逻辑（近战系超能选招不再走兜底）----
            // 挑空/倒地/震慑三态闭环：勾拳挑空→飞踢追击→扫堂腿绊倒→背摔压制。
            // 命名全部为现实格斗术语（刺拳/摆拳/勾拳/扫堂腿/侧踢/回旋踢/肩撞/背摔/头槌/推掌），
            // 全程序化零素材。
            Register(new CombatMove("mv_jab", "刺拳", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 2.5f,
                "试探刺拳，快而轻，为连招开路（近战通用轻击）。",
                "Metal", "Blood", "Beast", "Berserk", "Drain", "Execute", "Sound")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Double, HitFeel.Soft));
            Register(new CombatMove("mv_double_jab", "连刺", MoveWeight.Light, MoveKind.Chain,
                MoveTerrain.None, 3, 4.5f,
                "左右连刺，拳影重叠，压制破防（近战连击）。",
                "Metal", "Blood", "Beast", "Sound", "MultiShot")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Triple, HitFeel.Soft));
            Register(new CombatMove("mv_cross", "摆拳", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Crater, 4, 7f,
                "拧腰蓄力摆拳横扫，重创砸地（近战重击）。",
                "Metal", "Blood", "Beast", "Berserk", "Execute")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmCross = Get("mv_cross");
            if (cmCross != null) cmCross.LinkOut = LinkState.Down;
            Register(new CombatMove("mv_hook", "勾拳", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 3, 4f,
                "贴身勾拳自下而上，挑离地面——连招起手（近战通用挑空）。",
                "Metal", "Blood", "Beast", "Berserk")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Single, HitFeel.Medium));
            CombatMove cmHook = Get("mv_hook");
            if (cmHook != null) cmHook.LinkOut = LinkState.Launched;
            Register(new CombatMove("mv_shoulder_charge", "肩撞", MoveWeight.Light, MoveKind.Lunge,
                MoveTerrain.None, 2, 3f,
                "沉肩猛撞，把目标撞个趔趄失衡（近战突进撞倒）。",
                "Beast", "Berserk", "Blood", "Metal")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Soft));
            CombatMove cmCharge = Get("mv_shoulder_charge");
            if (cmCharge != null) cmCharge.LinkOut = LinkState.Down;
            Register(new CombatMove("mv_leg_sweep", "扫堂腿", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3.5f,
                "低扫绊腿，令目标失去重心倒地（近战倒地起手）。",
                "Metal", "Blood", "Beast", "Thorns")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Soft));
            CombatMove cmSweep = Get("mv_leg_sweep");
            if (cmSweep != null) cmSweep.LinkOut = LinkState.Down;
            Register(new CombatMove("mv_side_kick", "侧踢", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Crater, 4, 6f,
                "侧身蹬踢，劲力透体，把目标踹翻在地（近战重踢）。",
                "Metal", "Blood", "Beast", "Sound")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmSideKick = Get("mv_side_kick");
            if (cmSideKick != null) cmSideKick.LinkOut = LinkState.Down;
            Register(new CombatMove("mv_spin_kick", "回旋踢", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Crater, 6, 9f,
                "旋身回旋踢扫飞目标，砸坑而出（近战重踢挑空）。",
                "Metal", "Blood", "Beast", "Sound", "Execute")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Double, HitFeel.Launcher));
            CombatMove cmSpinKick = Get("mv_spin_kick");
            if (cmSpinKick != null) cmSpinKick.LinkOut = LinkState.Launched;
            Register(new CombatMove("mv_flying_kick", "飞踢", MoveWeight.Heavy, MoveKind.Lunge,
                MoveTerrain.Crater, 5, 7f,
                "跃起凌空飞踢，把目标踹离地面（突进挑空重击）。",
                "Beast", "Berserk", "Wind", "Sound")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Single, HitFeel.Launcher));
            CombatMove cmFlyKick = Get("mv_flying_kick");
            if (cmFlyKick != null) cmFlyKick.LinkOut = LinkState.Launched;
            Register(new CombatMove("mv_body_slam", "背摔", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Crater, 5, 8f,
                "抓握目标借势背摔，砸地压制——倒地目标的压制动作（近战投技）。",
                "Metal", "Blood", "Earth", "Gravity")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmBodySlam = Get("mv_body_slam");
            if (cmBodySlam != null) { cmBodySlam.LinkIn = LinkState.Down; cmBodySlam.IsGrapple = true; }
            Register(new CombatMove("mv_headbutt", "头槌", MoveWeight.Light, MoveKind.Strike,
                MoveTerrain.None, 2, 3f,
                "凶悍头槌撞出硬直，震得目标发懵（近战震慑）。",
                "Beast", "Berserk", "Blood")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Medium));
            CombatMove cmHeadbutt = Get("mv_headbutt");
            if (cmHeadbutt != null) cmHeadbutt.LinkOut = LinkState.Stunned;
            Register(new CombatMove("mv_push_palm", "推掌", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.None, 4, 6f,
                "沉掌推击，劲力透体将目标推飞失衡（近战击退）。",
                "Metal", "Blood", "Gravity", "Knockback")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmPushPalm = Get("mv_push_palm");
            if (cmPushPalm != null) cmPushPalm.LinkOut = LinkState.Down;

            // ---- v0.21.36 防御/状态系招式补全：堵住"0命中走兜底"缺口 ----
            // 上轮统计：Poison/Stun/Blessing/Dodge/Invisibility/Sleep/Petrify/Vibration/
            // Mark/ManaDrain/Weakness/ArmorBreak/Clone 主标签无任何招式覆盖，
            // 对应超能（毒/麻痹/睡眠/石化/幻隐/震/标记/吸能系几十个）选招只能靠副标签或风镰兜底。
            // 本批用现实武术术语补齐，13 个缺口标签全部有招式可命。
            Register(new CombatMove("mv_poison_palm", "淬毒掌", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3.5f,
                "掌中蕴毒，中者蚀骨——毒系超能贴身近战（淬毒/破甲/虚弱）。",
                "Poison", "ArmorBreak", "Weakness")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Soft));
            CombatMove cmPoison = Get("mv_poison_palm");
            if (cmPoison != null) cmPoison.LinkOut = LinkState.Stunned;
            Register(new CombatMove("mv_seal_point", "封穴指", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3f,
                "指封穴位，中者僵麻昏沉——点穴制敌（麻痹/昏睡/石化）。",
                "Stun", "Sleep", "Petrify")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Double, HitFeel.Soft));
            CombatMove cmSeal = Get("mv_seal_point");
            if (cmSeal != null) cmSeal.LinkOut = LinkState.Stunned;
            Register(new CombatMove("mv_stomp", "震脚", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Crater, 4, 6f,
                "沉脚震地，劲力透土掀翻目标——震击裂地（震动/土系重击）。",
                "Vibration", "Earth")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Pulse, HitFeel.Hard));
            CombatMove cmStomp = Get("mv_stomp");
            if (cmStomp != null) cmStomp.LinkOut = LinkState.Down;
            Register(new CombatMove("mv_body_shift", "游身步", MoveWeight.Light, MoveKind.Buff,
                MoveTerrain.None, 3, 5f,
                "身法游走如影，避实击虚——防御身法（祝福/闪避/隐身/分身）。",
                "Blessing", "Dodge", "Invisibility", "Clone")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Soft));
            Register(new CombatMove("mv_iron_palm", "铁砂掌", MoveWeight.Heavy, MoveKind.Strike,
                MoveTerrain.Crater, 4, 7f,
                "掌若铁石，中者皮开肉绽、僵直难动——硬功重击（石化/麻痹）。",
                "Petrify", "Earth", "Stun")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Single, HitFeel.Hard));
            CombatMove cmIron = Get("mv_iron_palm");
            if (cmIron != null) cmIron.LinkOut = LinkState.Stunned;
            Register(new CombatMove("mv_silk_strength", "缠丝劲", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 3, 4.5f,
                "劲力如丝缠绕，借力吸劲、缠倒目标——太极缠斗（吸能/汲取/束缚）。",
                "ManaDrain", "Drain", "Entangle")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Double, HitFeel.Soft));
            CombatMove cmSilk = Get("mv_silk_strength");
            if (cmSilk != null) cmSilk.LinkOut = LinkState.Down;
            Register(new CombatMove("mv_probe_hand", "探马手", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3f,
                "探手虚晃，在目标身上留印、泄其气力——标记/破绽（标记/虚弱/破甲）。",
                "Mark", "Weakness", "ArmorBreak")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Soft));
            CombatMove cmProbe = Get("mv_probe_hand");
            if (cmProbe != null) cmProbe.LinkOut = LinkState.Stunned;

            // ---- v0.21.28 已有招式补失衡属性（原招式保持，只加连招语义）----
            // 大地崩裂：掀地 → 腾空起手
            CombatMove cmEarth = Get("mv_earth_rend");
            if (cmEarth != null) cmEarth.LinkOut = LinkState.Launched;
            // 冰霜新星：冻结 → 震慑
            CombatMove cmIce = Get("mv_ice_nova");
            if (cmIce != null) cmIce.LinkOut = LinkState.Stunned;
            // 雷劫轰顶：劈腾空目标 → 震慑（追击腾空）
            CombatMove cmThunder = Get("mv_thunder_judge");
            if (cmThunder != null) { cmThunder.LinkOut = LinkState.Stunned; cmThunder.LinkIn = LinkState.Launched; }
            // 狂兽冲撞：撞倒 → 失衡倒地
            CombatMove cmBeast = Get("mv_beast_frenzy");
            if (cmBeast != null) cmBeast.LinkOut = LinkState.Down;
            // 血月斩：倒地追斩
            CombatMove cmBlood = Get("mv_blood_moon");
            if (cmBlood != null) cmBlood.LinkIn = LinkState.Down;
            // 空间撕裂：撕裂腾空目标
            CombatMove cmSpace = Get("mv_space_tear");
            if (cmSpace != null) cmSpace.LinkIn = LinkState.Launched;
            // 机械风暴：震慑追击
            CombatMove cmMetal = Get("mv_metal_storm");
            if (cmMetal != null) cmMetal.LinkIn = LinkState.Stunned;
            // 命运裁决：倒地追斩
            CombatMove cmFate = Get("mv_fate_verdict");
            if (cmFate != null) cmFate.LinkIn = LinkState.Down;

            // ================= v0.56.1 十二系终极（一系一招，与超能严格配对）=================
            Register(new CombatMove("mv_element_doom", "元素终焉", MoveWeight.Ultimate, MoveKind.Beam,
                MoveTerrain.Scorch, 9, 22f,
                "四大元素在掌心坍缩成线，所过之处同时焦裂冻碎（元素系终极）。",
                "Plasma", "Burn", "Frost", "Thunder", "Fire")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Pulse, HitFeel.Hard));
            Register(new CombatMove("mv_beast_avatar", "兽神降世", MoveWeight.Ultimate, MoveKind.Lunge,
                MoveTerrain.Crater, 9, 20f,
                "兽血沸腾，化身巨兽扑杀，落地碎成深坑（兽系终极）。",
                "Berserk", "MultiShot", "Beast")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Triple, HitFeel.Launcher));
            Register(new CombatMove("mv_blood_ocean", "血海无涯", MoveWeight.Ultimate, MoveKind.Blast,
                MoveTerrain.Magma, 9, 22f,
                "周身血浪倒卷成海，吞没四周（体修终极）。",
                "Blood", "Drain", "Lifesteal", "Berserk")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Cascade, HitFeel.Hard));
            Register(new CombatMove("mv_spirit_sense", "神识洞天", MoveWeight.Ultimate, MoveKind.Domain,
                MoveTerrain.None, 9, 20f,
                "神识铺开成界，界内敌踪尽显、动作迟滞（感知系终极）。",
                "Stun", "Entangle", "Mark", "Aura")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Pulse, HitFeel.Soft));
            Register(new CombatMove("mv_mind_abyss", "心渊", MoveWeight.Ultimate, MoveKind.Domain,
                MoveTerrain.None, 9, 22f,
                "心念坠入深渊，敌军精神崩塌于无形（心系终极）。",
                "Telekinesis", "Illusion", "Fear", "Aura")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Cascade, HitFeel.Medium));
            Register(new CombatMove("mv_life_bloom", "生生不息", MoveWeight.Ultimate, MoveKind.Domain,
                MoveTerrain.None, 9, 20f,
                "枯木回春，领域内血肉重生、荆棘反噬（生命系终极）。",
                "Heal", "Regeneration", "Thorns", "Blessing")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Pulse, HitFeel.Soft));
            Register(new CombatMove("mv_death_ferry", "黄泉引", MoveWeight.Ultimate, MoveKind.Slash,
                MoveTerrain.Crater, 9, 22f,
                "镰锋划开黄泉，衰老与死亡随之蔓延（死亡系终极）。",
                "Soul", "Aging", "Execute")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Double, HitFeel.Launcher));
            Register(new CombatMove("mv_machine_flood", "天工洪流", MoveWeight.Ultimate, MoveKind.Chain,
                MoveTerrain.Scorch, 9, 20f,
                "万机齐鸣，金属洪流连锁贯穿（机械系终极）。",
                "Metal", "Magnetism", "Chain", "ArmorBreak")
                .WithChoreo(PoseVariation.Standard, FxRhythm.Cascade, HitFeel.Medium));
            Register(new CombatMove("mv_concept_null", "概念湮灭", MoveWeight.Ultimate, MoveKind.Strike,
                MoveTerrain.Magma, 11, 26f,
                "抹去\"存在\"这一概念，因果与护体一并失效（概念系终极）。",
                "Curse", "Reflect", "Execute", "Cleanse")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Single, HitFeel.Launcher));

            // ---- 跨系共用拆分：Mind/Fate/Concept/Time 各配本系轻击，不再借用封穴指/风镰回旋 ----
            Register(new CombatMove("mv_mind_prick", "念锋刺", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3f,
                "念力凝作细锋点刺心神，令对手思绪一滞（精神系轻击）。", "Telekinesis", "Illusion")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Double, HitFeel.Soft));
            Register(new CombatMove("mv_fate_pluck", "命线拨", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3f,
                "指尖轻拨命轨，牵起一线反噬扰向敌手（命运系轻击）。", "Curse", "Reflect")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Soft));
            Register(new CombatMove("mv_concept_touch", "概念点触", MoveWeight.Light, MoveKind.Strike,
                MoveTerrain.None, 2, 3f,
                "以概念之力轻点敌手，短暂剥落其护身之势（概念系轻击）。", "Curse", "Reflect", "Cleanse")
                .WithChoreo(PoseVariation.Standard, FxRhythm.Single, HitFeel.Medium));
            Register(new CombatMove("mv_time_flick", "时光拂刃", MoveWeight.Light, MoveKind.Slash,
                MoveTerrain.None, 2, 3f,
                "刃势裹着时缓拂出，斩落之际周遭慢上半拍（时间系轻击）。", "TimeSlow", "Gravity")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Double, HitFeel.Soft));

            // ---- 标签 → 招式映射（标签优先，多个标签取权重最大的招）----
            _tagToMove["Plasma"] = "mv_fire_blast";
            _tagToMove["Burn"] = "mv_fire_blast";
            _tagToMove["Frost"] = "mv_ice_nova";
            _tagToMove["Frostbite"] = "mv_ice_nova";
            _tagToMove["Thunder"] = "mv_thunder_judge";
            _tagToMove["Earth"] = "mv_earth_rend";
            _tagToMove["Gravity"] = "mv_earth_rend";
            _tagToMove["Wind"] = "mv_wind_reap";
            _tagToMove["Crit"] = "mv_wind_reap";
            _tagToMove["Water"] = "mv_water_prison";
            _tagToMove["Entangle"] = "mv_water_prison";
            _tagToMove["Blood"] = "mv_blood_moon";
            _tagToMove["Lifesteal"] = "mv_blood_moon";
            _tagToMove["Metal"] = "mv_metal_storm";
            _tagToMove["Magnetism"] = "mv_metal_storm";
            _tagToMove["Teleport"] = "mv_space_tear";
            _tagToMove["Space"] = "mv_space_tear";
            _tagToMove["TimeSlow"] = "mv_time_freeze";
            _tagToMove["Summon"] = "mv_call_legion";
            _tagToMove["Light"] = "mv_holy_judgment";
            _tagToMove["Shadow"] = "mv_shadow_veil";
            _tagToMove["Telekinesis"] = "mv_mind_storm";
            _tagToMove["Illusion"] = "mv_mind_storm";
            _tagToMove["Curse"] = "mv_fate_verdict";
            _tagToMove["Reflect"] = "mv_fate_verdict";
            _tagToMove["Soul"] = "mv_soul_harvest";
            _tagToMove["Aging"] = "mv_soul_harvest";
            // v0.21.11 补全映射：强化/血肉/自然系
            _tagToMove["Berserk"] = "mv_beast_frenzy";
            _tagToMove["MultiShot"] = "mv_beast_frenzy";
            _tagToMove["Buff"] = "mv_steel_guard";
            _tagToMove["Shield"] = "mv_steel_guard";
            _tagToMove["Drain"] = "mv_blood_sacrifice";
            _tagToMove["Regeneration"] = "mv_regen_field";
            _tagToMove["Heal"] = "mv_regen_field";
            _tagToMove["HealAlly"] = "mv_regen_field";
            _tagToMove["Thorns"] = "mv_thorn_bind";
        }

        private static void Register(CombatMove move)
        {
            _all.Add(move);
        }

        /// <summary>按 id 取招式。</summary>
        public static CombatMove Get(string id)
        {
            for (int i = 0; i < _all.Count; i++)
                if (_all[i].Id == id) return _all[i];
            return null;
        }

        /// <summary>按图鉴超能选常规招式（轻击/重击，终极留给 PickClimaxFor）。
        /// 门槛用境界 tier 判定，标签用超能判定——两套数值不再混用。</summary>
        public static CombatMove PickForCodex(AbilityCodexEntry entry, int realmTier)
        {
            return PickByTags(entry, realmTier, MoveWeight.Light, MoveWeight.Heavy);
        }

        /// <summary>按超能标签在指定动作类型中选招（AOE/治疗等场景复用）。</summary>
        public static CombatMove PickCompatible(AbilityCodexEntry entry, int realmTier, params MoveKind[] kinds)
        {
            if (entry == null || kinds == null || kinds.Length == 0) return null;
            var candidates = new List<CombatMove>();
            string[] tags = CodexTags(entry);
            int bestHits = 0;
            foreach (var m in _all)
            {
                if (realmTier < m.MinTier) continue;
                bool kindOk = false;
                for (int k = 0; k < kinds.Length; k++)
                    if (m.Kind == kinds[k]) { kindOk = true; break; }
                if (!kindOk) continue;
                int hits = CountHits(m, tags);
                if (hits == 0) continue;
                if (hits > bestHits) { bestHits = hits; candidates.Clear(); candidates.Add(m); }
                else if (hits == bestHits) candidates.Add(m);
            }
            if (candidates.Count == 0) return null;
            return candidates[UnityEngine.Random.Range(0, candidates.Count)];
        }

        /// <summary>超能终极技：严格按所属系列取，境界不够则返回 null（不跨系硬套）。</summary>
        public static CombatMove PickClimaxFor(AbilityCodexEntry entry, int realmTier)
        {
            string[] kit;
            if (entry == null || !_seriesKit.TryGetValue(entry.Series, out kit) || kit.Length < 3) return null;
            CombatMove m = Get(kit[2]);
            return m != null && realmTier >= m.MinTier ? m : null;
        }

        /// <summary>该招式是否带外部序列帧演出（白名单）。</summary>
        public static bool HasExternalFrame(string moveId) => moveId != null && _externalFrameMoves.Contains(moveId);

        /// <summary>图鉴超能释放时应播放的外部帧终极招（普攻满怒 Cast 路径专用）。
        /// 优先取本系终极；本系终极无外部帧时，圣光类攻击性艺术映射到 mv_holy_judgment。
        /// 返回 null = 该超能无专属外部帧（仍走 AbilityCodexFx 程序化特效，不报错）。</summary>
        public static CombatMove ClimaxFxFor(AbilityCodexEntry entry, int realmTier)
        {
            if (entry == null) return null;
            CombatMove ult = PickClimaxFor(entry, realmTier);
            if (ult != null && HasExternalFrame(ult.Id)) return ult;
            // 无独立光明系：圣光视觉的攻击性超能映射到圣光审判外部帧
            if (realmTier >= 10 && IsHolyArt(entry.Art) && IsOffensive(entry.EffectKind))
            {
                CombatMove holy = Get("mv_holy_judgment");
                if (holy != null) return holy;
            }
            return null;
        }

        private static bool IsOffensive(AbilityEffectKind kind)
        {
            return kind == AbilityEffectKind.Damage || kind == AbilityEffectKind.Dot
                || kind == AbilityEffectKind.Debuff || kind == AbilityEffectKind.Control;
        }

        private static bool IsHolyArt(string art)
        {
            switch (art)
            {
                case "DetailedHolyWheel":
                case "DetailedHealingBloom":
                case "DetailedRuneMandal":
                case "DetailedSealArray":
                case "HolyRay":
                case "Prism": return true;
                default: return false;
            }
        }

        /// <summary>超能对应的兜底招（本系轻/重，标签全没命中时用）；无超能才走通用兜底。</summary>
        public static CombatMove FallbackFor(AbilityCodexEntry entry, int realmTier)
        {
            if (entry == null) return DefaultMove(realmTier);
            string[] kit;
            if (!_seriesKit.TryGetValue(entry.Series, out kit)) return DefaultMove(realmTier);
            for (int i = 0; i < kit.Length - 1; i++)
            {
                CombatMove m = Get(kit[i]);
                if (m != null && realmTier >= m.MinTier) return m;
            }
            return DefaultMove(realmTier);
        }

        private static CombatMove PickByTags(AbilityCodexEntry entry, int realmTier, params MoveWeight[] weights)
        {
            if (entry == null) return null;
            var candidates = new List<CombatMove>();
            string[] tags = CodexTags(entry);
            int bestHits = 0;
            foreach (var m in _all)
            {
                if (realmTier < m.MinTier) continue;
                bool weightOk = false;
                for (int w = 0; w < weights.Length; w++)
                    if (m.Weight == weights[w]) { weightOk = true; break; }
                if (!weightOk) continue;
                int hits = CountHits(m, tags);
                if (hits == 0) continue;
                if (hits > bestHits) { bestHits = hits; candidates.Clear(); candidates.Add(m); }
                else if (hits == bestHits) candidates.Add(m);
            }
            if (candidates.Count == 0) return null;
            return candidates[UnityEngine.Random.Range(0, candidates.Count)];
        }

        private static int CountHits(CombatMove move, string[] tags)
        {
            int hits = 0;
            for (int t = 0; t < tags.Length; t++)
                if (move.Tags.Contains(tags[t])) hits++;
            return hits;
        }

        /// <summary>图鉴条目 → 招式匹配用标签（与 CombatMove.Tags 的字符串约定一致）。</summary>
        private static string[] CodexTags(AbilityCodexEntry entry)
        {
            var tags = new List<string>(5);
            switch (entry.EffectKind)
            {
                case AbilityEffectKind.Damage: tags.Add("Berserk"); break;
                case AbilityEffectKind.Dot: tags.Add("Poison"); tags.Add("Curse"); break;
                case AbilityEffectKind.Heal: tags.Add("Heal"); tags.Add("Blessing"); break;
                case AbilityEffectKind.Shield: tags.Add("Shield"); break;
                case AbilityEffectKind.Buff: tags.Add("Buff"); break;
                case AbilityEffectKind.Debuff: tags.Add("Curse"); tags.Add("Weakness"); break;
                case AbilityEffectKind.Control: tags.Add("Stun"); tags.Add("Entangle"); break;
                case AbilityEffectKind.Summon: tags.Add("Summon"); tags.Add("Clone"); break;
                case AbilityEffectKind.Move: tags.Add("Slow"); tags.Add("Teleport"); break;
                case AbilityEffectKind.Terrain: tags.Add("Petrify"); tags.Add("Gravity"); break;
                case AbilityEffectKind.Utility: tags.Add("Aura"); break;
            }

            switch (entry.Pattern)
            {
                case AbilityFxPattern.Projectile: tags.Add("MultiShot"); break;
                case AbilityFxPattern.Beam: tags.Add("Plasma"); break;
                case AbilityFxPattern.Chain: tags.Add("Chain"); break;
                case AbilityFxPattern.Field: tags.Add("Aura"); break;
                case AbilityFxPattern.Wave: tags.Add("Water"); break;
                case AbilityFxPattern.Slash: tags.Add("Execute"); break;
                case AbilityFxPattern.Burst: tags.Add("Berserk"); break;
                case AbilityFxPattern.Attach: tags.Add("Entangle"); break;
                case AbilityFxPattern.Summon: tags.Add("Summon"); break;
                case AbilityFxPattern.Buff: tags.Add("Buff"); break;
            }

            switch (entry.Art ?? "")
            {
                case "DetailedFireVortex":
                case "Flame": tags.Add("Fire"); break;
                case "DetailedIceLotus":
                case "IceCrystal": tags.Add("Frost"); break;
                case "DetailedStormCloud":
                case "Bolt": tags.Add("Thunder"); break;
                case "DetailedWaterSpout":
                case "Vapor":
                case "Wave": tags.Add("Water"); break;
                case "DetailedWindCyclone":
                case "WindEdge": tags.Add("Wind"); break;
                case "DetailedRockSpikes":
                case "DetailedDebrisCone":
                case "Rock": tags.Add("Earth"); break;
                case "DetailedMetalLotus":
                case "MetalEdge": tags.Add("Metal"); break;
                case "DetailedHolyWheel":
                case "DetailedHealingBloom":
                case "DetailedRuneMandal":
                case "DetailedSealArray":
                case "HolyRay":
                case "Prism": tags.Add("Light"); break;
                case "DetailedAbyssRift":
                case "ShadowArc":
                case "DetailedPoisonBloom": tags.Add("Shadow"); break;
                case "DetailedVoidDistortion":
                case "DetailedTimeHourglass":
                case "DetailedStarChart":
                case "Hourglass":
                case "Star": tags.Add("Gravity"); break;
                case "DetailedSoulLantern":
                case "DetailedSoulChain":
                case "BoneScythe": tags.Add("Soul"); break;
                case "DetailedBloodMoon":
                case "BloodDrop": tags.Add("Blood"); break;
            }

            return tags.ToArray();
        }

        /// <summary>取一个势力的默认通用招式（无标签命中时的兜底）。</summary>
        public static CombatMove DefaultMove(int tier)
        {
            return tier >= 9 ? Get("mv_space_tear") : Get("mv_wind_reap");
        }

        // ================= v0.21.28 战斗本能连击查询 =================
        /// <summary>挑空起手：可把目标送入腾空的招式（目标未失衡时开启衔击链）。</summary>
        public static CombatMove LauncherFor(int tier)
        {
            CombatMove best = null;
            for (int i = 0; i < _all.Count; i++)
            {
                CombatMove m = _all[i];
                if (tier < m.MinTier || m.LinkOut != LinkState.Launched) continue;
                if (best == null || (int)m.Weight > (int)best.Weight) best = m;
            }
            return best;
        }

        /// <summary>衔击追击：目标处于指定失衡状态时的追击招式（取最重）。</summary>
        public static CombatMove LinkFinisherFor(LinkState state, int tier)
        {
            if (state == LinkState.None) return null;
            CombatMove best = null;
            for (int i = 0; i < _all.Count; i++)
            {
                CombatMove m = _all[i];
                if (tier < m.MinTier || m.LinkIn != state) continue;
                if (best == null || (int)m.Weight > (int)best.Weight) best = m;
            }
            return best;
        }

        /// <summary>擒拿技（控制衔接，目标未失衡时使用）。</summary>
        public static CombatMove GrappleFor(int tier)
        {
            CombatMove best = null;
            for (int i = 0; i < _all.Count; i++)
            {
                CombatMove m = _all[i];
                if (tier < m.MinTier || !m.IsGrapple) continue;
                if (best == null || (int)m.Weight > (int)best.Weight) best = m;
            }
            return best;
        }
    }
}
