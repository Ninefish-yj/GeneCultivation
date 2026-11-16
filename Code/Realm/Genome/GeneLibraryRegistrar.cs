// ============================================================
// 文件: GeneLibraryRegistrar.cs
// 模组: 基因修炼 (GeneCultivation)
// 职责: v0.26.7 —— 把 35 个原素基因注册进原版基因库（AssetManager.gene_library）
//
// 为什么注册：原版 GeneEditor 的候选基因列表（content_gene_selector）直接遍历
//   AssetManager.gene_library.list —— 注册后 35 基因即出现在原版选择器里：
//   可点选写入位点（P4 clickGeneAssetAction 已接管）、可拖拽、显示模组图标。
//   （旧做法是"代理渲染"：位点里画库内第一个原版基因，图标与实际基因不符）
//
// 注册字段：
//   id                        = ElementDef 基因 id（gene_ess_* / gene_mech_* / gene_super_source）
//   path_icon + cached_sprite  = GameResources/ui/gene_icons/<id>.png（GeneIconCache，文件加载 + 缓存）
//   special_locale_id          = "<id>_name"    → Locales/<lang>.json
//   special_locale_description = "<id>_desc"    → Locales/<lang>.json
//   base_stats / base_stats_meta = 空表（模组效果走 GeneExpressionSystem，不进原版数值管线）
//   needs_to_be_explored=false → 恒可用（选择器里可点/可拖）
//   for_generation=true        → 排除在原版随机基因池外（不让模组基因混进原版亚种基因组）
//   show_in_knowledge_window / can_be_in_book = false（不进原版知识库与图鉴）
//   show_genepool_nucleobases  = true + generateDNA(稳定种子) → 与原版基因一致的链纹/序列显示
//   （例外：超能基因 gene_super_source —— v0.26.12 起对齐原版突变基因 mutagenic 的"万能基因"形态：
//     show_genepool_nucleobases=false → 不显示随机碱基对，改显示锁定/万能序列 "??? ??? ??? ??? ??? ???"；
//     synergy_sides_always=true → 序列协同四向常开；且不再 generateDNA）
//
// 幂等：库内已有该 id 直接跳过；库未就绪（AssetManager 未初始化）则下次调用再试。
// ============================================================

using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Code.Realm.Genome
{
    /// <summary>原素基因 → 原版基因库注册器（幂等，可反复调用）</summary>
    public static class GeneLibraryRegistrar
    {
        /// <summary>上次校验时库内条目数（用于快速返回；库重建后条目数变化会重新校验）</summary>
        private static int _checkedCount = -1;

        private static bool _errorLogged;

        /// <summary>确保 35 原素基因已注册进原版基因库（失败只记日志，不影响模组运行）</summary>
        public static void EnsureRegistered()
        {
            try
            {
                var lib = AssetManager.gene_library;
                if (lib == null || lib.list == null) return;
                if (lib.list.Count == _checkedCount) return;   // 本轮已校验过

                int added = 0;
                IReadOnlyList<ElementDef.ElementInfo> all = ElementDef.AllElements;
                for (int i = 0; i < all.Count; i++)
                {
                    var info = all[i];
                    if (info == null || string.IsNullOrEmpty(info.Id)) continue;
                    if (lib.has(info.Id)) continue;
                    if (RegisterOne(lib, info, added)) added++;
                }
                _checkedCount = lib.list.Count;
                if (added > 0)
                    Code.Core.DSDebug.Verbose("[GeneCultivation] 原素基因注册进原版基因库: +" + added +
                                              "（库内共 " + lib.list.Count + "）");
            }
            catch (Exception e)
            {
                if (!_errorLogged)
                {
                    _errorLogged = true;
                    Code.Core.DSDebug.Warning("[GeneCultivation] 原版基因库注册失败: " + e.Message);
                }
            }
        }

        private static bool RegisterOne(GeneLibrary lib, ElementDef.ElementInfo info, int insertIndex)
        {
            try
            {
                var gene = new GeneAsset
                {
                    id = info.Id,
                    path_icon = "ui/gene_icons/" + info.Id,
                    special_locale_id = info.Id + "_name",
                    special_locale_description = info.Id + "_desc",
                    has_description_1 = true,
                    has_description_2 = false,
                    needs_to_be_explored = false,
                    show_in_knowledge_window = false,
                    can_be_in_book = false,
                    is_stat_gene = false,
                    is_empty = false,
                    is_bad = false,
                    for_generation = true,          // 原版随机基因池排除项（不让模组基因混进原版亚种）
                    show_genepool_nucleobases = true,
                    can_drop_and_grab = true,
                    show_for_unlockables_ui = false,
                    spawn_random_trait_allowed = false,
                    rarity = Rarity.R0_Normal,
                    base_stats = new BaseStats(),
                    base_stats_meta = new BaseStats()
                };
                // 稳定 DNA 序列（同 id 每次一致）：链纹/序列显示与原版基因同观感
                if (info.Id == "gene_super_source")
                {
                    // v0.26.12：超能基因（原"超能本源"）与原版突变基因（id=mutagenic，中文名"突变基因"）
                    // 同为"万能基因"——不生成随机碱基对：show_genepool_nucleobases=false 后
                    // GeneAsset.getSequence() 走 getLockedSequence()，显示锁定/万能序列
                    // "??? ??? ??? ??? ??? ???"（与原版 mutagenic 完全一致）；synergy_sides_always=true
                    // 使序列协同四向常开（原版突变基因特性，编辑器内四向可连）。
                    gene.show_genepool_nucleobases = false;
                    gene.synergy_sides_always = true;
                }
                else
                {
                    gene.generateDNA(StableSeed(info.Id));
                }

                lib.add(gene);   // add 内部会强制 has_description_1/2 = false，故注册后再置回
                gene.has_description_1 = true;
                gene.special_locale_description = info.Id + "_desc";

                // v0.34.1：给基因加原版属性加成（base_stats）
                ApplyBaseStats(gene, info);

                // 选择器按 list 顺序摆按钮：把模组基因按 ElementDef 顺序提到最前，
                // 保证 35 个按钮在网格首屏连续可见（add 已设好 hash/索引，这里只调整列表顺序）
                if (lib.list.Remove(gene))
                {
                    int at = insertIndex < 0 ? 0 : (insertIndex > lib.list.Count ? lib.list.Count : insertIndex);
                    lib.list.Insert(at, gene);
                }

                SetCachedSprite(gene, Code.UI.GeneIconCache.Get(info.Id));
                return true;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 基因注册失败 " + info.Id + ": " + e.Message);
                return false;
            }
        }

        /// <summary>写入 BaseUnlockableAsset.cached_sprite（getSprite 只在 null 时才回退 Resources 加载）</summary>
        private static void SetCachedSprite(GeneAsset gene, Sprite sprite)
        {
            if (sprite == null) return;
            try
            {
                var field = AccessTools.Field(typeof(GeneAsset), "cached_sprite");
                if (field != null) field.SetValue(gene, sprite);
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] 基因图标写入失败 " + gene.id + ": " + e.Message);
            }
        }

        /// <summary>字符串 → 稳定种子（FNV-1a，避免 string.GetHashCode 跨平台不一致）</summary>
        private static long StableSeed(string text)
        {
            unchecked
            {
                uint hash = 2166136261u;
                for (int i = 0; i < text.Length; i++)
                {
                    hash ^= text[i];
                    hash *= 16777619u;
                }
                return hash;
            }
        }

        // ============================================================
        // v0.34.1：基因原版属性加成（base_stats）
        // 设计原则：
        //   - 本质基因（22个）：每个元素对应一种主属性微幅提升（+5~10 基础值）
        //   - 机制基因（12个）：按 EffectType 直接对应原版属性
        //   - multiplier_* 是加法值（0.1=+10%），不是倍率
        // ============================================================
        private static void ApplyBaseStats(GeneAsset gene, ElementDef.ElementInfo info)
        {
            try
            {
                var bs = gene.base_stats;
                if (bs == null) return;

                // ===== 机制基因：按 EffectType 直接加对应属性 =====
                if (info.Group == ElementDef.MechanismGroup)
                {
                    float val = info.EffectValue;
                    switch (info.EffectType)
                    {
                        case GeneEffectType.AttackBonus:
                            bs["damage"] = val;           // 攻击力 +val
                            break;
                        case GeneEffectType.DefenseBonus:
                            bs["armor"] = val;            // 护甲 +val
                            break;
                        case GeneEffectType.SpeedBonus:
                            bs["speed"] = val;            // 移速 +val
                            break;
                        case GeneEffectType.HealthBonus:
                            bs["health"] = val * Code.Combat.GeneStats.HealthPerPoint;
                            break;
                        case GeneEffectType.DamageReduction:
                            bs["armor"] = val * Code.Combat.GeneStats.ArmorPerReduction;
                            break;
                        case GeneEffectType.Lifesteal:
                            // v0.35.3 (P5): vanilla has no "lifesteal" stat key, the write was a no-op.
                        // Fold it into health so the gene is visible in the unit panel and actually applies.
                        bs["health"] = val * Code.Combat.GeneStats.HealthPerPoint * 0.5f;
                            break;
                        // v0.34.7：特殊能力型基因给一个**可见**的副属性，避免面板一片空白（主效果仍由模组系统提供）
                    case GeneEffectType.SpecialAbility:
                        float vis = Code.Combat.GeneStats.SpecialAbilityVisibleStat;
                        if ((info.Id == "gene_mech_summon_1" || info.Id == "gene_mech_summon_2" || info.Id == "gene_mech_summon_3" || info.Id == "gene_mech_summon_4")) bs["intelligence"] = vis;
                        else if ((info.Id == "gene_mech_control_1" || info.Id == "gene_mech_control_2" || info.Id == "gene_mech_control_3" || info.Id == "gene_mech_control_4")) bs["intelligence"] = vis;
                        else bs["health"] = vis * Code.Combat.GeneStats.HealthPerPoint;   // domain
                        break;
                    }
                    return;
                }

                // ===== 本质基因：按元素属性加对应主属性 =====
                // 数值对齐：原版普通基因大概 +5~15 基础属性，模组基因给 +5 左右（不喧宾夺主）
                switch (info.Id)
                {
                    // 火/雷/金/血族/兽化/死亡 → 攻击向
                    case "gene_ess_fire_1": case "gene_ess_fire_2": case "gene_ess_fire_3": case "gene_ess_fire_4":
                    case "gene_ess_thunder_1": case "gene_ess_thunder_2": case "gene_ess_thunder_3": case "gene_ess_thunder_4":
                    case "gene_ess_metal_1": case "gene_ess_metal_2": case "gene_ess_metal_3": case "gene_ess_metal_4":
                    case "gene_ess_blood_1": case "gene_ess_blood_2": case "gene_ess_blood_3": case "gene_ess_blood_4":
                    case "gene_ess_beast_1": case "gene_ess_beast_2": case "gene_ess_beast_3": case "gene_ess_beast_4":
                    case "gene_ess_death_1": case "gene_ess_death_2": case "gene_ess_death_3": case "gene_ess_death_4":
                        bs["damage"] = 5f;
                        break;

                    // 水/木/生命/自然/冰 → 生存向
                    // v0.34.7：冰（gene_ess_frost）此前漏映射，导致该基因零加成
                    case "gene_ess_water_1": case "gene_ess_water_2": case "gene_ess_water_3": case "gene_ess_water_4":
                    case "gene_ess_wood_1": case "gene_ess_wood_2": case "gene_ess_wood_3": case "gene_ess_wood_4":
                    case "gene_ess_life_1": case "gene_ess_life_2": case "gene_ess_life_3": case "gene_ess_life_4":
                    case "gene_ess_nature_1": case "gene_ess_nature_2": case "gene_ess_nature_3": case "gene_ess_nature_4":
                    case "gene_ess_frost_1": case "gene_ess_frost_2": case "gene_ess_frost_3": case "gene_ess_frost_4":
                        bs["health"] = 50f;
                        break;

                    // 风/影/时空 → 速度向
                    case "gene_ess_wind_1": case "gene_ess_wind_2": case "gene_ess_wind_3": case "gene_ess_wind_4":
                    case "gene_ess_shadow_1": case "gene_ess_shadow_2": case "gene_ess_shadow_3": case "gene_ess_shadow_4":
                    case "gene_ess_spacetime_1": case "gene_ess_spacetime_2": case "gene_ess_spacetime_3": case "gene_ess_spacetime_4":
                        bs["speed"] = 3f;
                        break;

                    // 土/强化 → 防御向
                    case "gene_ess_earth_1": case "gene_ess_earth_2": case "gene_ess_earth_3": case "gene_ess_earth_4":
                    case "gene_ess_fortify_1": case "gene_ess_fortify_2": case "gene_ess_fortify_3": case "gene_ess_fortify_4":
                        bs["armor"] = 4f;
                        break;

                    // 光/精神/星辰/神话/命运/召唤 → 特殊（微幅全属性）
                    case "gene_ess_light_1": case "gene_ess_light_2": case "gene_ess_light_3": case "gene_ess_light_4":
                    case "gene_ess_psychic_1": case "gene_ess_psychic_2": case "gene_ess_psychic_3": case "gene_ess_psychic_4":
                    case "gene_ess_celestial_1": case "gene_ess_celestial_2": case "gene_ess_celestial_3": case "gene_ess_celestial_4":
                    case "gene_ess_myth_1": case "gene_ess_myth_2": case "gene_ess_myth_3": case "gene_ess_myth_4":
                    case "gene_ess_fate_1": case "gene_ess_fate_2": case "gene_ess_fate_3": case "gene_ess_fate_4":
                    case "gene_ess_summon_1": case "gene_ess_summon_2": case "gene_ess_summon_3": case "gene_ess_summon_4":
                        bs["intelligence"] = 3f;
                        break;

                    // 超能基因 α → 全属性微幅提升
                    case "gene_super_source":
                        bs["damage"] = 3f;
                        bs["health"] = 30f;
                        bs["speed"] = 2f;
                        bs["armor"] = 2f;
                        break;
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] ApplyBaseStats 失败 " + info.Id + ": " + e.Message);
            }
        }
    }
}
