
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Realm;
using Code.Sect;

namespace Code.Data
{
    public static partial class CultivationData
    {

        private static readonly Dictionary<string, string> _oldToNewTraitIdMap = new Dictionary<string, string>
        {
            { "ds_tier_1_ganqi", "ds_tier_01_awakened" },
            { "ds_tier_2_ningqi", "ds_tier_02_initiate" },
            { "ds_tier_3_tongmai", "ds_tier_03_refined" },
            { "ds_tier_4_cuiti", "ds_tier_04_transformed" },
            { "ds_tier_5_hengyuan", "ds_tier_05_controller" },
            { "ds_tier_6_lingyu", "ds_tier_06_domain" },
            { "ds_tier_7_ningshen", "ds_tier_07_materialized" },
            { "ds_tier_8_mingdao", "ds_tier_08_lawbearer" },
            { "ds_tier_9_guiyuan", "ds_tier_09_originator" }
        };

        public static void MigrateOldTraitIds(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            foreach (var kvp in _oldToNewTraitIdMap)
            {
                string oldId = kvp.Key;
                string newId = kvp.Value;

                if (actor.hasTrait(oldId))
                {
                    actor.removeTrait(oldId);
                    if (!actor.hasTrait(newId))
                    {
                        actor.addTrait(newId, false);
                    }
                    DSDebug.Verbose($"特质ID迁移: {actor.getName()} {oldId} -> {newId}");
                }
            }
        }

        public static bool IsAscended(Actor actor)
        {
            return GetRealmTier(actor) > 0;
        }

        public static bool SyncFromTraits(Actor actor)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return false;

            bool synced = false;
            int currentTier = GetRealmTier(actor);

            try { EnsureCustomDataInitialized(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            MigrateOldTraitIds(actor);

            string[] tierTraits = {
                "ds_tier_01_awakened", "ds_tier_02_initiate", "ds_tier_03_refined", "ds_tier_04_transformed",
                "ds_tier_05_controller", "ds_tier_06_domain", "ds_tier_07_materialized", "ds_tier_08_lawbearer",
                "ds_tier_09_originator", "ds_tier_10_realmbreaker", "ds_tier_11_sanctuary", "ds_tier_12_ascended",
                "ds_tier_13_truegod"
            };

            for (int i = 0; i < tierTraits.Length; i++)
            {
                if (actor.hasTrait(tierTraits[i]))
                {
                    int traitTier = i + 1;
                    if (currentTier != traitTier)
                    {
                        SetRealmTier(actor, traitTier, allowBigJump: true);
                        currentTier = traitTier;
                        synced = true;
                        DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}从特质同步境界={traitTier}");
                    }
                    break;
                }
            }

            if (currentTier == 0)
            {
                string[] abilityTraits = {
                    "ds_status_demonic_obsession",
                    "ds_status_enlightenment",
                    "ds_status_sanctuary_avatar",
                    "ds_status_divine_projection",
                    "ds_status_divine_blessing",
                    "ds_status_immortal_body",
                };

                foreach (string abilityTrait in abilityTraits)
                {
                    if (actor.hasTrait(abilityTrait))
                    {
                        SetRealmTier(actor, 1);
                        currentTier = 1;
                        synced = true;
                        DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}有超能特质{abilityTrait}，初始化为1阶超能者");
                        break;
                    }
                }
            }

            if (currentTier > 0 && GetEnergy(actor) <= 0f)
            {
                float baseQi = 100f * currentTier;
                SetEnergy(actor, baseQi);
                synced = true;
                DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}初始化超能能量={baseQi}");
            }

            if (currentTier > 0)
            {
                float turb = GetTurbulence(actor);
                if (turb < 0f || turb > 100f)
                {
                    SetTurbulence(actor, 0f);
                    synced = true;
                    DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}失控指数异常({turb})，重置为0");
                }

                float enlightExp = GetEnlightenmentExp(actor);
                if (enlightExp < 0f)
                {
                    SetEnlightenmentExp(actor, 0f);
                    synced = true;
                    DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}深度觉醒经验异常({enlightExp})，重置为0");
                }

                float mastery = GetMastery(actor);
                if (mastery <= 0f)
                {
                    float baseMastery = 10f * currentTier;
                    SetMastery(actor, baseMastery);
                    synced = true;
                    DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}能力掌控度丢失，初始化为{baseMastery}");
                }
            }

            return synced;
        }

        public static bool HasAnyModTrait(Actor actor)
        {
            if (actor == null) return false;

            string[] tierTraits = {
                "ds_tier_01_awakened", "ds_tier_02_initiate", "ds_tier_03_refined", "ds_tier_04_transformed",
                "ds_tier_05_controller", "ds_tier_06_domain", "ds_tier_07_materialized", "ds_tier_08_lawbearer",
                "ds_tier_09_originator", "ds_tier_10_realmbreaker", "ds_tier_11_sanctuary", "ds_tier_12_ascended",
                "ds_tier_13_truegod"
            };
            foreach (string t in tierTraits) if (actor.hasTrait(t)) return true;

            string[] abilityTraits = {
                "ds_sect_leader", "ds_sect_deputy", "ds_sect_elder", "ds_sect_cadre",
                "ds_sect_elite", "ds_sect_member", "ds_sect_probation", "ds_sect_founder",
                "ds_sect_heritage", "ds_sect_guardian", "ds_sect_guest"
            };
            foreach (string t in abilityTraits) if (actor.hasTrait(t)) return true;

            return false;
        }


    }
}
