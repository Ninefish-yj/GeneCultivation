using HarmonyLib;

using System;
using Code.Core;
using Code.Data;
using Code.Realm;
using UnityEngine;
using Code.UI;

namespace Code.Traits
{
    public static class TraitManager
    {
        public const string TIER_1_AWAKENED    = "ds_tier_01_awakened";
        public const string TIER_2_INITIATE   = "ds_tier_02_initiate";
        public const string TIER_3_REFINED  = "ds_tier_03_refined";
        public const string TIER_4_TRANSFORMED    = "ds_tier_04_transformed";
        public const string TIER_5_CONTROLLER = "ds_tier_05_controller";
        public const string TIER_6_DOMAIN   = "ds_tier_06_domain";
        public const string TIER_7_MATERIALIZED = "ds_tier_07_materialized";
        public const string TIER_8_LAWBEARER  = "ds_tier_08_lawbearer";
        public const string TIER_9_ORIGINATOR  = "ds_tier_09_originator";
        public const string TIER_10_REALMBREAKER = "ds_tier_10_realmbreaker";
        public const string TIER_11_SANCTUARY  = "ds_tier_11_sanctuary";
        public const string TIER_12_ASCENDED = "ds_tier_12_ascended";
        public const string TIER_13_TRUEGOD = "ds_tier_13_truegod";


        public const string ERA_DOMINATOR_TRAIT = "ds_era_dominator_trait";
        public const string TIER_AWAKENED_HEART = "ds_trait_awakened_heart";
        public const string TIER_GENE_RESONANCE = "ds_trait_gene_resonance";

        private static readonly string[] _realmTraits =
        {
            TIER_1_AWAKENED,   TIER_2_INITIATE,  TIER_3_REFINED, TIER_4_TRANSFORMED,
            TIER_5_CONTROLLER,TIER_6_DOMAIN,  TIER_7_MATERIALIZED,TIER_8_LAWBEARER,
            TIER_9_ORIGINATOR, TIER_10_REALMBREAKER,TIER_11_SANCTUARY,TIER_12_ASCENDED,
            TIER_13_TRUEGOD
        };

        public const string STATUS_DEMONIC_OBSESSION   = "ds_status_demonic_obsession";
        public const string STATUS_ENLIGHTENMENT        = "ds_status_enlightenment";
        public const string STATUS_DAMAGED_FOUNDATION   = "ds_status_damaged_foundation";
        public const string STATUS_SANCTUARY_AVATAR     = "ds_status_sanctuary_avatar";
        public const string STATUS_DIVINE_PROJECTION     = "ds_status_divine_projection";
        public const string STATUS_DIVINE_BLESSING       = "ds_status_divine_blessing";
        public const string STATUS_VOID_CORRUPTION       = "ds_status_void_corruption";
        public const string STATUS_IMMORTAL_BODY         = "ds_status_immortal_body";
        public const string STATUS_DIVINE_PUNISHMENT     = "ds_status_divine_punishment";
        public const string STATUS_ENERGY_SHIELD      = "ds_status_energy_shield";
        public const string STATUS_BODY_BOOST        = "ds_status_body_boost";
        public const string STATUS_ENERGY_WEAPON    = "ds_status_energy_weapon";
        public const string STATUS_GENE_MUTATION     = "ds_status_gene_mutation";
        public const string STATUS_BREAKTHROUGH_MOMENTUM = "ds_status_breakthrough_momentum";

        public const string SECT_LEADER     = "ds_sect_leader";
        public const string SECT_DEPUTY     = "ds_sect_deputy";
        public const string SECT_ELDER      = "ds_sect_elder";
        public const string SECT_CADRE      = "ds_sect_cadre";
        public const string SECT_ELITE      = "ds_sect_elite";
        public const string SECT_MEMBER     = "ds_sect_member";
        public const string SECT_PROBATION  = "ds_sect_probation";

        public const string SECT_FOUNDER    = "ds_sect_founder";
        public const string SECT_HERITAGE   = "ds_sect_heritage";
        public const string SECT_GUARDIAN   = "ds_sect_guardian";
        public const string SECT_GUEST      = "ds_sect_guest";

        private static readonly string[] _sectTraits = {
            SECT_LEADER, SECT_DEPUTY, SECT_ELDER, SECT_CADRE, SECT_ELITE, SECT_MEMBER, SECT_PROBATION,
            SECT_FOUNDER, SECT_HERITAGE, SECT_GUARDIAN, SECT_GUEST
        };


        private const string NATIVE_IMMORTAL = "immortal";

        private static bool _registered = false;


        public static void RegisterAllTraits()
        {
            if (_registered) return;

            RegisterTraitGroups();

            RegisterRealmTrait(TIER_1_AWAKENED,     UILocalization.Get(TIER_1_AWAKENED),  UILocalization.Get(TIER_1_AWAKENED + "_desc"), 1);
            RegisterRealmTrait(TIER_2_INITIATE,    UILocalization.Get(TIER_2_INITIATE),  UILocalization.Get(TIER_2_INITIATE + "_desc"), 2);
            RegisterRealmTrait(TIER_3_REFINED,   UILocalization.Get(TIER_3_REFINED),  UILocalization.Get(TIER_3_REFINED + "_desc"), 3);
            RegisterRealmTrait(TIER_4_TRANSFORMED,     UILocalization.Get(TIER_4_TRANSFORMED),  UILocalization.Get(TIER_4_TRANSFORMED + "_desc"), 4);
            RegisterRealmTrait(TIER_5_CONTROLLER,  UILocalization.Get(TIER_5_CONTROLLER),  UILocalization.Get(TIER_5_CONTROLLER + "_desc"), 5);
            RegisterRealmTrait(TIER_6_DOMAIN,    UILocalization.Get(TIER_6_DOMAIN),  UILocalization.Get(TIER_6_DOMAIN + "_desc"), 6);
            RegisterRealmTrait(TIER_7_MATERIALIZED,  UILocalization.Get(TIER_7_MATERIALIZED),  UILocalization.Get(TIER_7_MATERIALIZED + "_desc"), 7);
            RegisterRealmTrait(TIER_8_LAWBEARER,   UILocalization.Get(TIER_8_LAWBEARER),  UILocalization.Get(TIER_8_LAWBEARER + "_desc"), 8);
            RegisterRealmTrait(TIER_9_ORIGINATOR,   UILocalization.Get(TIER_9_ORIGINATOR),  UILocalization.Get(TIER_9_ORIGINATOR + "_desc"), 9);
            RegisterRealmTrait(TIER_10_REALMBREAKER, UILocalization.Get(TIER_10_REALMBREAKER),  UILocalization.Get(TIER_10_REALMBREAKER + "_desc"), 10);
            RegisterRealmTrait(TIER_11_SANCTUARY,  UILocalization.Get(TIER_11_SANCTUARY),  UILocalization.Get(TIER_11_SANCTUARY + "_desc"), 11);
            RegisterRealmTrait(TIER_12_ASCENDED, UILocalization.Get(TIER_12_ASCENDED),  UILocalization.Get(TIER_12_ASCENDED + "_desc"), 12);
            RegisterRealmTrait(TIER_13_TRUEGOD, UILocalization.Get(TIER_13_TRUEGOD),  UILocalization.Get(TIER_13_TRUEGOD + "_desc"), 13);


            var awakenedStats = new BaseStats();
            awakenedStats["damage"] = 300; awakenedStats["health"] = 3000; awakenedStats["speed"] = 0.05f;
            awakenedStats["armor"] = 30f; awakenedStats["mana"] = 50;
            RegisterAwakeningTrait(TIER_AWAKENED_HEART, awakenedStats);

            var resonanceStats = new BaseStats();
            resonanceStats["damage"] = 80000; resonanceStats["health"] = 800000; resonanceStats["armor"] = 2000f;
            resonanceStats["attack_speed"] = 15f; resonanceStats["range"] = 2f;
            RegisterAwakeningTrait(TIER_GENE_RESONANCE, resonanceStats);

            RegisterStatusTrait(ERA_DOMINATOR_TRAIT, UILocalization.Get(ERA_DOMINATOR_TRAIT), UILocalization.Get(ERA_DOMINATOR_TRAIT + "_desc"), false);
            RegisterStatusTrait(STATUS_ENERGY_SHIELD, UILocalization.Get(STATUS_ENERGY_SHIELD), UILocalization.Get(STATUS_ENERGY_SHIELD + "_desc"), false);
            RegisterStatusTrait(STATUS_BODY_BOOST, UILocalization.Get(STATUS_BODY_BOOST), UILocalization.Get(STATUS_BODY_BOOST + "_desc"), false);
            RegisterStatusTrait(STATUS_ENERGY_WEAPON, UILocalization.Get(STATUS_ENERGY_WEAPON), UILocalization.Get(STATUS_ENERGY_WEAPON + "_desc"), false);
            RegisterStatusTrait(STATUS_GENE_MUTATION, UILocalization.Get(STATUS_GENE_MUTATION), UILocalization.Get(STATUS_GENE_MUTATION + "_desc"), false);
            RegisterStatusTrait(STATUS_BREAKTHROUGH_MOMENTUM, UILocalization.Get(STATUS_BREAKTHROUGH_MOMENTUM), UILocalization.Get(STATUS_BREAKTHROUGH_MOMENTUM + "_desc"), true);


            RegisterSectTrait(SECT_LEADER, UILocalization.Get(SECT_LEADER), UILocalization.Get(SECT_LEADER + "_desc"), false);
            RegisterSectTrait(SECT_DEPUTY, UILocalization.Get(SECT_DEPUTY), UILocalization.Get(SECT_DEPUTY + "_desc"), false);
            RegisterSectTrait(SECT_ELDER, UILocalization.Get(SECT_ELDER), UILocalization.Get(SECT_ELDER + "_desc"), false);
            RegisterSectTrait(SECT_CADRE, UILocalization.Get(SECT_CADRE), UILocalization.Get(SECT_CADRE + "_desc"), false);
            RegisterSectTrait(SECT_ELITE, UILocalization.Get(SECT_ELITE), UILocalization.Get(SECT_ELITE + "_desc"), false);
            RegisterSectTrait(SECT_MEMBER, UILocalization.Get(SECT_MEMBER), UILocalization.Get(SECT_MEMBER + "_desc"), false);
            RegisterSectTrait(SECT_PROBATION, UILocalization.Get(SECT_PROBATION), UILocalization.Get(SECT_PROBATION + "_desc"), false);
            RegisterSectTrait(SECT_FOUNDER, UILocalization.Get(SECT_FOUNDER), UILocalization.Get(SECT_FOUNDER + "_desc"), false);
            RegisterSectTrait(SECT_HERITAGE, UILocalization.Get(SECT_HERITAGE), UILocalization.Get(SECT_HERITAGE + "_desc"), false);
            RegisterSectTrait(SECT_GUARDIAN, UILocalization.Get(SECT_GUARDIAN), UILocalization.Get(SECT_GUARDIAN + "_desc"), false);
            RegisterSectTrait(SECT_GUEST, UILocalization.Get(SECT_GUEST), UILocalization.Get(SECT_GUEST + "_desc"), false);
            RegisterOrgNodeTraits();

            _registered = true;
            DSDebug.Verbose("41个超能Trait注册完成（13境界+11组织职位+16组织研究节点+1纪元主宰），已创建4个特质分组");
        }

        private static void RegisterTraitGroups()
        {
            try
            {
                var realmGroup = new ActorTraitGroupAsset();
                realmGroup.id = "ds_realm_group";
                realmGroup.name = "trait_group_ds_realm_group";
                realmGroup.color = "#00BFFF";
                AssetManager.trait_groups.add(realmGroup);
                DSDebug.Verbose("特质分组创建成功: ds_realm_group (超能境界)");

                var statusGroup = new ActorTraitGroupAsset();
                statusGroup.id = "ds_status_group";
                statusGroup.name = "trait_group_ds_status_group";
                statusGroup.color = "#FF6347";
                AssetManager.trait_groups.add(statusGroup);
                DSDebug.Verbose("特质分组创建成功: ds_status_group (超能状态)");

                var sectGroup = new ActorTraitGroupAsset();
                sectGroup.id = "ds_sect_group";
                sectGroup.name = "trait_group_ds_sect_group";
                sectGroup.color = "#32CD32";
                AssetManager.trait_groups.add(sectGroup);
                DSDebug.Verbose("特质分组创建成功: ds_sect_group (超能组织)");

                var awakeningGroup = new ActorTraitGroupAsset();
                awakeningGroup.id = "ds_awakening_group";
                awakeningGroup.name = "trait_group_ds_awakening_group";
                awakeningGroup.color = "#FFD700";
                AssetManager.trait_groups.add(awakeningGroup);
                DSDebug.Verbose("特质分组创建成功: ds_awakening_group (超能觉醒)");

            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("Trait", e); }
        }


        private static void RegisterRealmTrait(string id, string name, string desc, int tier)
        {
            try
            {
                var stats = new BaseStats();
                float dmg = 40f * Mathf.Pow(2.3f, tier - 1);
                stats["damage"] = Mathf.RoundToInt(dmg);
                stats["health"] = Mathf.RoundToInt(dmg * 10f);
                if (tier >= 4) stats["armor"] = Mathf.RoundToInt(30f * Mathf.Pow(1.85f, tier - 4));
                stats["speed"] = 0.2f * Mathf.Pow(1.18f, tier - 1);
                switch (tier)
                {
                    case 1: stats["mana"]=20; stats["lifespan"]=20f; break;
                    case 2: stats["mana"]=40; stats["stamina"]=20; stats["lifespan"]=40f; break;
                    case 3: stats["mana"]=60; stats["intelligence"]=3; stats["lifespan"]=80f; break;
                    case 4: stats["stamina"]=40; stats["scale"]=0.1f; stats["lifespan"]=160f; break;
                    case 5: stats["mana"]=100; stats["warfare"]=3; stats["lifespan"]=300f; break;
                    case 6: stats["range"]=2f; stats["stamina"]=60; stats["attack_speed"]=2f; stats["lifespan"]=500f; break;
                    case 7: stats["intelligence"]=6; stats["mana"]=160; stats["attack_speed"]=4f; stats["lifespan"]=800f; break;
                    case 8: stats["mana"]=240; stats["skill_spell"]=0.2f; stats["attack_speed"]=6f; stats["lifespan"]=1200f; break;
                    case 9: stats["stamina"]=100; stats["warfare"]=6; stats["attack_speed"]=10f; stats["range"]=2f; stats["lifespan"]=1800f; break;
                    case 10: stats["range"]=4f; stats["mana"]=320; stats["attack_speed"]=16f; stats["lifespan"]=3000f; break;
                    case 11: stats["range"]=6f; stats["stamina"]=200; stats["attack_speed"]=24f; break;
                    case 12: stats["range"]=8f; stats["mana"]=400; stats["attack_speed"]=30f; break;
                    case 13: stats["range"]=10f; stats["stamina"]=400; stats["attack_speed"]=40f; break;
                }

                var trait = new ActorTrait
                {
                    id = id,
                    group_id = "ds_realm_group",
                    can_be_removed = tier < 12,
                    can_be_given = true,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    base_stats = stats,
                    path_icon = "trait/" + id,
                };

                AssetManager.traits.add(trait);
                DSDebug.Verbose("境界特质注册成功: " + id + " tier=" + tier + " damage+" + stats["damage"]);
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("Trait", e); }
        }

        private static void RegisterAwakeningTrait(string id, BaseStats stats)
        {
            try
            {
                var trait = new ActorTrait
                {
                    id = id,
                    group_id = "ds_awakening_group",
                    can_be_removed = false,
                    can_be_given = false,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    base_stats = stats,
                    path_icon = "trait/" + id,
                };
                AssetManager.traits.add(trait);
                DSDebug.Verbose("觉醒联动特质注册成功: " + id);
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("Trait", e); }
        }

        private static void RegisterStatusTrait(string id, string name, string desc, bool canBeRemoved)
        {
            try
            {
                var stats = new BaseStats();
                switch (id)
                {
                    case ERA_DOMINATOR_TRAIT:
                        // 主宰加成走原版原生倍率通道：攻击 +20%、速度 +10%；
                        // 防御无原生护甲倍率通道，由 Code.Combat.EraDominatorCombatPatch 在受击入口按 20% 承伤减免结算。
                        stats["multiplier_damage"] = EraDominatorCore.AttackBonusPercent;
                        stats["multiplier_speed"] = EraDominatorCore.SpeedBonusPercent;
                        break;
                    case STATUS_DEMONIC_OBSESSION:
                        stats["damage"] = 10; stats["health"] = -10; stats["speed"] = 0.3f;
                        stats["intelligence"] = -2; stats["stamina"] = -10; break;
                    case STATUS_ENLIGHTENMENT:
                        stats["intelligence"] = 5; stats["mana"] = 20; stats["skill_spell"] = 0.2f;
                        stats["speed"] = 0.2f; break;
                    case STATUS_DAMAGED_FOUNDATION:
                        stats["damage"] = -5; stats["health"] = -15; stats["speed"] = -0.2f;
                        stats["mana"] = -10; stats["stamina"] = -5; break;
                    case STATUS_SANCTUARY_AVATAR:
                        stats["damage"] = 15; stats["health"] = 50; stats["range"] = 0.5f;
                        stats["stamina"] = 20; break;
                    case STATUS_DIVINE_PROJECTION:
                        stats["damage"] = 25; stats["health"] = 100; stats["mana"] = 50;
                        stats["scale"] = 0.1f; stats["speed"] = 0.3f; stats["range"] = 1f; break;
                    case STATUS_DIVINE_BLESSING:
                        stats["damage"] = 10; stats["health"] = 50; stats["intelligence"] = 2;
                        stats["warfare"] = 2; stats["mana"] = 30; stats["stamina"] = 15; break;
                    case STATUS_VOID_CORRUPTION:
                        stats["damage"] = 5; stats["health"] = -20; stats["stamina"] = -10;
                        stats["speed"] = -0.2f; stats["intelligence"] = -1; break;
                    case STATUS_IMMORTAL_BODY:
                        stats["health"] = 200; stats["armor"] = 200f; stats["stamina"] = 50;
                        stats["damage"] = 10; stats["speed"] = 0.3f; break;
                    case STATUS_DIVINE_PUNISHMENT:
                        stats["damage"] = 50; stats["health"] = 200; stats["range"] = 2f;
                        stats["attack_speed"] = 10f; stats["mana"] = 100; stats["intelligence"] = 5; break;
                    case STATUS_ENERGY_SHIELD:
                        stats["armor"] = 500f; stats["health"] = 300; stats["stamina"] = 100; break;
                    case STATUS_BODY_BOOST:
                        stats["damage"] = 200; stats["speed"] = 1.0f; stats["attack_speed"] = 8f; stats["stamina"] = 150; break;
                    case STATUS_ENERGY_WEAPON:
                        stats["damage"] = 500; stats["range"] = 5f; stats["attack_speed"] = 15f; stats["speed"] = 0.8f; break;
                    case STATUS_GENE_MUTATION:
                        stats["health"] = 100; stats["damage"] = 20; stats["armor"] = 30f;
                        stats["mana"] = 50; stats["stamina"] = 50; stats["speed"] = 0.3f;
                        stats["intelligence"] = 3; stats["warfare"] = 2; break;
                    case STATUS_BREAKTHROUGH_MOMENTUM:
                        stats["damage"] = 250000; stats["health"] = 2500000; stats["armor"] = 1500f;
                        stats["attack_speed"] = 15f; stats["speed"] = 0.5f; stats["stamina"] = 500;
                        break;
                }

                string groupId = "ds_status_group";

                var trait = new ActorTrait
                {
                    id = id,
                    group_id = groupId,
                    can_be_removed = canBeRemoved,
                    can_be_given = true,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    base_stats = stats,
                    path_icon = "trait/" + id,
                };

                AssetManager.traits.add(trait);
                DSDebug.Verbose("状态特质注册成功: " + id + " (" + name + ") damage+" + stats["damage"]);
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("Trait", e); }
        }

        public static bool CanAscendToGod(Actor actor)
        {
            if (actor == null) return false;

            var unlockedElements = CultivationData.GetUnlockedElements(actor);
            if (unlockedElements == null || unlockedElements.Count == 0) return false;

            if (CultivationData.GetTurbulence(actor) >= 50f) return false;
            int geneNeed = 12 + Mathf.RoundToInt((Mathf.Clamp(Code.Core.GeneCultivationConfig.DifficultyScale, 0.5f, 3.0f) - 1f) * 4f);
            if (unlockedElements.Count < geneNeed) return false;
            return CultivationData.GetEnlightenmentExp(actor) >= 400000f * Mathf.Clamp(Code.Core.GeneCultivationConfig.DifficultyScale, 0.5f, 3.0f);
        }
        private static void RegisterSectTrait(string id, string name, string desc, bool canBeRemoved)
        {
            try
            {
                var stats = new BaseStats();
                switch (id)
                {
                    case SECT_LEADER:
                        stats["diplomacy"] = 8; stats["stewardship"] = 8; stats["warfare"] = 5;
                        stats["damage"] = 15; stats["health"] = 80; stats["intelligence"] = 5; break;
                    case SECT_DEPUTY:
                        stats["diplomacy"] = 6; stats["stewardship"] = 6; stats["warfare"] = 3;
                        stats["damage"] = 10; stats["health"] = 60; stats["intelligence"] = 4; break;
                    case SECT_ELDER:
                        stats["diplomacy"] = 5; stats["stewardship"] = 4; stats["intelligence"] = 4;
                        stats["damage"] = 5; stats["health"] = 40; stats["mana"] = 30; break;
                    case SECT_CADRE:
                        stats["diplomacy"] = 3; stats["stewardship"] = 4; stats["warfare"] = 3;
                        stats["damage"] = 8; stats["health"] = 40; stats["intelligence"] = 2; break;
                    case SECT_ELITE:
                        stats["damage"] = 12; stats["health"] = 30; stats["speed"] = 0.3f;
                        stats["intelligence"] = 3; stats["mana"] = 25; stats["stamina"] = 15; break;
                    case SECT_MEMBER:
                        stats["damage"] = 5; stats["health"] = 15; stats["stamina"] = 8;
                        stats["mana"] = 15; break;
                    case SECT_PROBATION:
                        stats["damage"] = 2; stats["health"] = 8; stats["stamina"] = 3;
                        stats["mana"] = 5; break;
                    case SECT_FOUNDER:
                        stats["intelligence"] = 5; stats["diplomacy"] = 5; stats["mana"] = 40;
                        stats["damage"] = 5; stats["health"] = 50; break;
                    case SECT_HERITAGE:
                        stats["intelligence"] = 8; stats["stewardship"] = 3; stats["mana"] = 50;
                        stats["damage"] = 3; stats["health"] = 30; break;
                    case SECT_GUARDIAN:
                        stats["warfare"] = 4; stats["damage"] = 8; stats["health"] = 100;
                        stats["armor"] = 20; stats["stamina"] = 20; break;
                    case SECT_GUEST:
                        stats["diplomacy"] = 6; stats["intelligence"] = 4; stats["mana"] = 30;
                        stats["damage"] = 5; stats["health"] = 40; break;
                }

                var trait = new ActorTrait
                {
                    id = id,
                    group_id = "ds_sect_group",
                    can_be_removed = canBeRemoved,
                    can_be_given = true,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    base_stats = stats,
                    path_icon = "trait/" + id,
                };

                AssetManager.traits.add(trait);
                DSDebug.Verbose("组织特质注册成功: " + id + " (" + name + ")");
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("Trait", e); }
        }


        public static void SetRealmTrait(Actor actor, int tier)
        {
            if (actor == null || tier < 1 || tier > 13) return;

            string target = _realmTraits[tier - 1];
            if (actor.hasTrait(target)) return;

            RemoveAllRealmTraits(actor);
            actor.addTrait(target, false);

            if (tier >= 12)
            {
                GrantImmortal(actor);
            }

        }

        public static void RemoveAllRealmTraits(Actor actor)
        {
            if (actor == null) return;
            foreach (string traitId in _realmTraits)
            {
                if (actor.hasTrait(traitId))
                {
                    actor.removeTrait(traitId);
                }
            }
            if (actor.hasTrait(TIER_GENE_RESONANCE)) actor.removeTrait(TIER_GENE_RESONANCE);
        }

        private static string[] _orgNodeTraitIds;

        /// <summary>注册 16 个组织研究节点特质（挂载/收回由 SectOrgService 按研究节点与资格档管理）。</summary>
        private static void RegisterOrgNodeTraits()
        {
            var nodes = Code.Sect.SectResearchRules.AllNodes;
            var ids = new string[nodes.Length];
            for (int i = 0; i < nodes.Length; i++)
            {
                var def = nodes[i];
                ids[i] = def.TraitId;
                var stats = new BaseStats();
                switch (def.Route)
                {
                    case Code.Sect.SectRoute.Analysis:
                        stats["intelligence"] = 4 + def.Layer; stats["mana"] = 15 + def.Layer * 6; break;
                    case Code.Sect.SectRoute.Combat:
                        stats["damage"] = 4 + def.Layer * 2; stats["health"] = 20 + def.Layer * 10; break;
                    case Code.Sect.SectRoute.MutualAid:
                        stats["health"] = 30 + def.Layer * 12; stats["stamina"] = 10 + def.Layer * 5; break;
                    default:
                        stats["stewardship"] = 4 + def.Layer; stats["speed"] = 0.1f; stats["stamina"] = 8 + def.Layer * 4; break;
                }
                var trait = new ActorTrait
                {
                    id = def.TraitId,
                    group_id = "ds_sect_group",
                    special_locale_id = def.TraitId,
                    special_locale_description = def.TraitId + "_desc",
                    can_be_removed = false,
                    can_be_given = true,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    has_description_2 = false,
                    base_stats = stats,
                    path_icon = def.Route == Code.Sect.SectRoute.Analysis ? "trait/" + SECT_GUEST
                        : (def.Route == Code.Sect.SectRoute.Combat ? "trait/" + SECT_ELITE
                        : (def.Route == Code.Sect.SectRoute.MutualAid ? "trait/" + SECT_GUARDIAN : "trait/" + SECT_CADRE)),
                };
                AssetManager.traits.add(trait);
            }
            _orgNodeTraitIds = ids;
        }

        public static string[] GetOrgNodeTraitIds() => _orgNodeTraitIds ?? new string[0];

        /// <summary>暴露组织全部特质 id（11 职位 + 16 研究节点），逐出/离会清理时遍历。</summary>
        public static string[] GetSectTraitIds()
        {
            var nodes = GetOrgNodeTraitIds();
            var all = new string[_sectTraits.Length + nodes.Length];
            _sectTraits.CopyTo(all, 0);
            nodes.CopyTo(all, _sectTraits.Length);
            return all;
        }

        public static void ApplySectTrait(Actor actor, int rank, bool isFounder)
        {
            if (actor == null) return;
            // 创始人(Founder)为荣誉身份：职位变动时保留其特质，与在任 Leader 等活跃特质并存区分；
            // 其余组织特质先清掉再按新职级挂载。
            bool keepFounder = actor.hasTrait(SECT_FOUNDER) && (Code.Sect.SectRank)rank != Code.Sect.SectRank.Founder;
            foreach (string traitId in _sectTraits)
            {
                if (keepFounder && traitId == SECT_FOUNDER) continue;
                if (actor.hasTrait(traitId)) actor.removeTrait(traitId);
            }

            string target = null;
            switch ((Code.Sect.SectRank)rank)
            {
                case Code.Sect.SectRank.Probationary: target = SECT_PROBATION; break;
                case Code.Sect.SectRank.Member: target = SECT_MEMBER; break;
                case Code.Sect.SectRank.Senior: target = SECT_ELITE; break;
                case Code.Sect.SectRank.Captain: target = SECT_CADRE; break;
                case Code.Sect.SectRank.Commander: target = SECT_ELDER; break;
                case Code.Sect.SectRank.Leader: target = SECT_LEADER; break;
                case Code.Sect.SectRank.DeputyLeader: target = SECT_DEPUTY; break;
                case Code.Sect.SectRank.Guardian: target = SECT_GUARDIAN; break;
                case Code.Sect.SectRank.Advisor: target = SECT_GUEST; break;
                case Code.Sect.SectRank.Heritor: target = SECT_HERITAGE; break;
                case Code.Sect.SectRank.Founder: target = SECT_FOUNDER; break;
            }
            if (!string.IsNullOrEmpty(target) && !actor.hasTrait(target))
                actor.addTrait(target, false);
            if (isFounder && !actor.hasTrait(SECT_FOUNDER))
                actor.addTrait(SECT_FOUNDER, false);
        }


        public static int GetCurrentRealmTier(Actor actor)
        {
            if (actor == null) return 0;
            for (int i = 0; i < _realmTraits.Length; i++)
            {
                if (actor.hasTrait(_realmTraits[i])) return i + 1;
            }
            return 0;
        }

        public static string GetRealmTraitId(int tier)
        {
            if (tier < 1 || tier > 13) return null;
            return _realmTraits[tier - 1];
        }



        public static void GrantImmortal(Actor actor)
        {
            if (actor == null) return;
            if (!actor.hasTrait(NATIVE_IMMORTAL))
                actor.addTrait(NATIVE_IMMORTAL, false);
        }


    }
}

