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
//   id                        = ElementDef 基因 id（gene_ess_* / gene_super_source）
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
        //   - 本质基因：按所属元素系加一种主属性微幅提升（静态层不区分条目等级，等级后缀不影响 base_stats）
        //   - multiplier_* 是加法值（0.1=+10%），不是倍率
        // 映射以「元素系前缀」为键，新增本质系只需在此登记一行；条目 _1.._6 自动复用同一档位。
        // ============================================================
        private static readonly Dictionary<string, (string stat, float value)> _essenceStatic =
            new Dictionary<string, (string, float)>(StringComparer.Ordinal)
        {
            // 攻击向：火/雷/金/血族/兽化/死亡；新系 毒/晶/音
            { "fire",    ("damage", 5f) }, { "thunder", ("damage", 5f) }, { "metal",   ("damage", 5f) },
            { "blood",   ("damage", 5f) }, { "beast",   ("damage", 5f) }, { "death",   ("damage", 5f) },
            { "poison",  ("damage", 5f) }, { "crystal", ("damage", 5f) }, { "sound",   ("damage", 5f) },
            // 生存向：水/木/生命/自然/冰
            { "water",   ("health", 50f) }, { "wood",   ("health", 50f) }, { "life",    ("health", 50f) },
            { "nature",  ("health", 50f) }, { "frost",  ("health", 50f) },
            // 速度向：风/影/时空
            { "wind",    ("speed", 3f) }, { "shadow",  ("speed", 3f) }, { "spacetime", ("speed", 3f) },
            // 防御向：土/强化；新系 砂
            { "earth",   ("armor", 4f) }, { "fortify", ("armor", 4f) }, { "sand",    ("armor", 4f) },
            // 特殊向：光/精神/星辰/神话/命运/召唤；新系 幻
            { "light",   ("intelligence", 3f) }, { "psychic",  ("intelligence", 3f) }, { "celestial", ("intelligence", 3f) },
            { "myth",    ("intelligence", 3f) }, { "fate",     ("intelligence", 3f) }, { "summon",   ("intelligence", 3f) },
            { "illusion",("intelligence", 3f) },
        };

        private static void ApplyBaseStats(GeneAsset gene, ElementDef.ElementInfo info)
        {
            try
            {
                var bs = gene.base_stats;
                if (bs == null) return;

                // 超能基因 α → 全属性微幅提升
                if (info.Id == "gene_super_source")
                {
                    bs["damage"] = 3f;
                    bs["health"] = 30f;
                    bs["speed"] = 2f;
                    bs["armor"] = 2f;
                    return;
                }

                // 本质基因：按元素系前缀取静态档位（忽略 _1.._6 等级后缀）
                string elem = EssenceElementOf(info.Id);
                if (string.IsNullOrEmpty(elem)) return;
                if (_essenceStatic.TryGetValue(elem, out var sv))
                {
                    bs[sv.stat] = sv.value;
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[GeneCultivation] ApplyBaseStats 失败 " + info.Id + ": " + e.Message);
            }
        }

        /// <summary>解析本质基因 id 的元素系名：gene_ess_fire_2 → fire；非本质基因返回 null。</summary>
        private static string EssenceElementOf(string id)
        {
            const string prefix = "gene_ess_";
            if (string.IsNullOrEmpty(id) || !id.StartsWith(prefix)) return null;
            int us = id.LastIndexOf('_');
            if (us <= prefix.Length) return null;
            return id.Substring(prefix.Length, us - prefix.Length);
        }
    }
}
