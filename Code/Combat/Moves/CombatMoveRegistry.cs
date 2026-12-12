using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Moves
{
    public static class CombatMoveRegistry
    {
        private static readonly List<CombatMove> _all = new List<CombatMove>();

        private static readonly Dictionary<AbilitySeries, string[]> _seriesKit =
            new Dictionary<AbilitySeries, string[]>
        {
            { AbilitySeries.Element,    new[] { "mv_wind_reap",     "mv_fire_blast"  } },
            { AbilitySeries.Beast,      new[] { "mv_beast_frenzy",  "mv_body_slam"  } },
            { AbilitySeries.Body,       new[] { "mv_headbutt",      "mv_blood_sacrifice"   } },
            { AbilitySeries.Perception, new[] { "mv_seal_point",    "mv_mind_storm"  } },
            { AbilitySeries.Mind,       new[] { "mv_mind_prick",    "mv_mind_storm"    } },
            { AbilitySeries.Space,      new[] { "mv_wind_uppercut", "mv_gravity_warp"    } },
            { AbilitySeries.Time,       new[] { "mv_time_flick",    "mv_gravity_warp"   } },
            { AbilitySeries.Life,       new[] { "mv_regen_field",   "mv_thorn_bind"    } },
            { AbilitySeries.Death,      new[] { "mv_poison_palm",   "mv_soul_harvest"   } },
            { AbilitySeries.Fate,       new[] { "mv_fate_pluck",    "mv_light_reflect"  } },
            { AbilitySeries.Machine,    new[] { "mv_jab",           "mv_metal_storm" } },
            { AbilitySeries.Concept,    new[] { "mv_concept_touch",  "mv_steel_guard"  } },
        };

        public static IReadOnlyList<CombatMove> All => _all;

        static CombatMoveRegistry()
        {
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
            Register(new CombatMove("mv_blood_moon", "血月斩", MoveWeight.Heavy, MoveKind.Slash,
                MoveTerrain.Crater, 5, 8f,
                "血月弯刃横斩，饮血成坑（血神系重击）。", "Blood", "Lifesteal", "Berserk")
                .WithChoreo(PoseVariation.Fierce, FxRhythm.Double, HitFeel.Hard));
            Register(new CombatMove("mv_metal_storm", "机械风暴", MoveWeight.Heavy, MoveKind.Chain,
                MoveTerrain.Scorch, 4, 7f,
                "金属碎片风暴连锁扫射（机械系重击）。", "Metal", "Magnetism", "Chain")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Triple, HitFeel.Medium));
            Register(new CombatMove("mv_call_legion", "万灵召唤", MoveWeight.Heavy, MoveKind.Summon,
                MoveTerrain.None, 4, 9f,
                "开启万灵之门，召出助战军团（召唤系重击）。", "Summon")
                .WithChoreo(PoseVariation.Aerial, FxRhythm.Pulse, HitFeel.Medium));
            Register(new CombatMove("mv_shadow_veil", "暗影降临", MoveWeight.Heavy, MoveKind.Domain,
                MoveTerrain.Crater, 6, 10f,
                "夜幕笼罩，暗影侵蚀大地（黑暗系重击）。", "Shadow", "Domain", "Fear")
                .WithChoreo(PoseVariation.Stealth, FxRhythm.Single, HitFeel.Medium));
            Register(new CombatMove("mv_mind_storm", "精神风暴", MoveWeight.Heavy, MoveKind.Domain,
                MoveTerrain.None, 6, 9f,
                "精神风暴席卷全场（精神系重击）。", "Telekinesis", "Illusion", "Fear")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Pulse, HitFeel.Medium));
            Register(new CombatMove("mv_soul_harvest", "灵魂收割", MoveWeight.Heavy, MoveKind.Slash,
                MoveTerrain.Crater, 7, 11f,
                "收割灵魂，地面随镰刀崩裂（死亡系重击）。", "Soul", "Execute", "Aging")
                .WithChoreo(PoseVariation.Flow, FxRhythm.Triple, HitFeel.Hard));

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

            CombatMove cmEarth = Get("mv_earth_rend");
            if (cmEarth != null) cmEarth.LinkOut = LinkState.Launched;
            CombatMove cmIce = Get("mv_ice_nova");
            if (cmIce != null) cmIce.LinkOut = LinkState.Stunned;
            CombatMove cmThunder = Get("mv_thunder_judge");
            if (cmThunder != null) { cmThunder.LinkOut = LinkState.Stunned; cmThunder.LinkIn = LinkState.Launched; }
            CombatMove cmBeast = Get("mv_beast_frenzy");
            if (cmBeast != null) cmBeast.LinkOut = LinkState.Down;
            CombatMove cmBlood = Get("mv_blood_moon");
            if (cmBlood != null) cmBlood.LinkIn = LinkState.Down;
            CombatMove cmMetal = Get("mv_metal_storm");
            if (cmMetal != null) cmMetal.LinkIn = LinkState.Stunned;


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
        }

        private static void Register(CombatMove move)
        {
            _all.Add(move);
        }

        public static CombatMove Get(string id)
        {
            for (int i = 0; i < _all.Count; i++)
                if (_all[i].Id == id) return _all[i];
            return null;
        }

        public static CombatMove PickForCodex(AbilityCodexEntry entry, int realmTier)
        {
            return PickByTags(entry, realmTier, MoveWeight.Light, MoveWeight.Heavy);
        }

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

        public static CombatMove PickClimaxFor(AbilityCodexEntry entry, int realmTier)
        {
            string[] kit;
            if (entry == null || !_seriesKit.TryGetValue(entry.Series, out kit) || kit.Length < 3) return null;
            CombatMove m = Get(kit[2]);
            return m != null && realmTier >= m.MinTier ? m : null;
        }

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

        public static CombatMove DefaultMove(int tier)
        {
            CombatMove hi = tier >= 9 ? Get("mv_thunder_judge") : null;
            return hi ?? Get("mv_wind_reap");
        }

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
