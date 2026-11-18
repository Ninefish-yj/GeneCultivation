// ============================================================
// 文件: CultivationData.Traits.cs
// 职责: CultivationData 的 Trait 迁移与同步 部分（v0.48.0 机械拆分）
// ============================================================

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
        // ============================================================
        //  工具方法
        // ============================================================

        /// <summary>旧特质ID到新特质ID的映射（兼容旧存档）</summary>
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
            // 10-13阶ID没有变化（已经是两位数）
        };

        /// <summary>
        /// 迁移旧特质ID到新特质ID（兼容旧存档）。
        /// 特质ID从ds_tier_1改为ds_tier_01，旧存档中的特质需要迁移。
        /// </summary>
        public static void MigrateOldTraitIds(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            foreach (var kvp in _oldToNewTraitIdMap)
            {
                string oldId = kvp.Key;
                string newId = kvp.Value;

                if (actor.hasTrait(oldId))
                {
                    // 移除旧特质，添加新特质
                    actor.removeTrait(oldId);
                    if (!actor.hasTrait(newId))
                    {
                        actor.addTrait(newId, false);
                    }
                    DSDebug.Verbose($"特质ID迁移: {actor.getName()} {oldId} -> {newId}");
                }
            }
        }

        /// <summary>是否为超能者（境界>0）</summary>
        public static bool IsAscended(Actor actor)
        {
            return GetRealmTier(actor) > 0;
        }

        /// <summary>
        /// 从特质同步数据到CultivationData。
        /// 解决玩家手动赐予特质后，图鉴UI统计不到的问题。
        /// 检查单位是否有境界特质、体系特质、超能特质，如果有但CultivationData没有数据，自动同步。
        /// 同时处理旧ID到新ID的迁移（特质ID从ds_tier_1改为ds_tier_01）。
        /// 返回true表示进行了同步，false表示不需要同步。
        /// </summary>
        public static bool SyncFromTraits(Actor actor)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return false;

            bool synced = false;
            int currentTier = GetRealmTier(actor);

            // 0. 确保custom_data容器被初始化
            try { EnsureCustomDataInitialized(actor); } catch (System.Exception __dsEx) { Code.Core.DSDebug.Verbose("[CultivationData] 已忽略异常: " + __dsEx.Message); }

            // 0.5 旧ID到新ID的迁移（兼容旧存档）
            MigrateOldTraitIds(actor);

            // 1. 检查境界特质（从特质ID推断境界等级）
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
                    break; // 境界特质互斥，只需要检查第一个
                }
            }

            // 2. 检查超能特质（如果有任何超能特质但没有境界，初始化为1阶超能者）
            if (currentTier == 0)
            {
                // 超能体系特质 + 能力状态特质：玩家通过调试赐予这些特质但未赐予境界特质时，自动初始化1阶
                string[] abilityTraits = {
                    "ds_status_demonic_obsession",   // 能力失控
                    "ds_status_enlightenment",        // 顿悟/深度觉醒
                    "ds_status_sanctuary_avatar",    // 登神化身
                    "ds_status_divine_projection",   // 维度投影
                    "ds_status_divine_blessing",     // 神眷
                    "ds_status_immortal_body",       // 不朽之躯
                };

                foreach (string abilityTrait in abilityTraits)
                {
                    if (actor.hasTrait(abilityTrait))
                    {
                        // 有超能特质但没有境界，初始化为1阶超能者
                        SetRealmTier(actor, 1);
                        currentTier = 1;
                        synced = true;
                        DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}有超能特质{abilityTrait}，初始化为1阶超能者");
                        break;
                    }
                }
            }

            // 4. 如果有境界但超能能量为0，初始化基础超能能量
            if (currentTier > 0 && GetEnergy(actor) <= 0f)
            {
                // 根据境界设置基础超能能量（1阶=100，每阶递增）
                float baseQi = 100f * currentTier;
                SetEnergy(actor, baseQi);
                synced = true;
                DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}初始化超能能量={baseQi}");
            }

            // 5. 数据完整性检查和恢复
            if (currentTier > 0)
            {
                // 5.1 失控指数检查：负数或异常大（>100）则重置为0
                float turb = GetTurbulence(actor);
                if (turb < 0f || turb > 100f)
                {
                    SetTurbulence(actor, 0f);
                    synced = true;
                    DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}失控指数异常({turb})，重置为0");
                }

                // 5.2 深度觉醒经验检查：负数则重置为0
                float enlightExp = GetEnlightenmentExp(actor);
                if (enlightExp < 0f)
                {
                    SetEnlightenmentExp(actor, 0f);
                    synced = true;
                    DSDebug.Verbose($"SyncFromTraits: 单位{actor.getName()}深度觉醒经验异常({enlightExp})，重置为0");
                }

                // 5.3 能力掌控度检查：0或负数则按境界初始化（1阶=10，每阶递增10）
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

        /// <summary>
        /// 检查单位是否有任何模组特质（境界/组织）
        /// </summary>
        public static bool HasAnyModTrait(Actor actor)
        {
            if (actor == null) return false;

            // 检查境界特质
            string[] tierTraits = {
                "ds_tier_01_awakened", "ds_tier_02_initiate", "ds_tier_03_refined", "ds_tier_04_transformed",
                "ds_tier_05_controller", "ds_tier_06_domain", "ds_tier_07_materialized", "ds_tier_08_lawbearer",
                "ds_tier_09_originator", "ds_tier_10_realmbreaker", "ds_tier_11_sanctuary", "ds_tier_12_ascended",
                "ds_tier_13_truegod"
            };
            foreach (string t in tierTraits) if (actor.hasTrait(t)) return true;

            // 检查组织特质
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
