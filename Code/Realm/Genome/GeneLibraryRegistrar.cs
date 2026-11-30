
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Code.Realm.Genome
{
    public static class GeneLibraryRegistrar
    {
        private static int _checkedCount = -1;

        private static bool _errorLogged;

        public static void EnsureRegistered()
        {
            try
            {
                var lib = AssetManager.gene_library;
                if (lib == null || lib.list == null) return;
                if (lib.list.Count == _checkedCount) return;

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
                    for_generation = true,
                    show_genepool_nucleobases = true,
                    can_drop_and_grab = true,
                    show_for_unlockables_ui = false,
                    spawn_random_trait_allowed = false,
                    rarity = Rarity.R0_Normal,
                    base_stats = new BaseStats(),
                    base_stats_meta = new BaseStats()
                };
                if (info.Id == "gene_super_source")
                {
                    gene.show_genepool_nucleobases = false;
                    gene.synergy_sides_always = true;
                }
                else
                {
                    gene.generateDNA(StableSeed(info.Id));
                }

                lib.add(gene);
                gene.has_description_1 = true;
                gene.special_locale_description = info.Id + "_desc";

                ApplyBaseStats(gene, info);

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

        private static readonly Dictionary<string, (string stat, float value)> _essenceStatic =
            new Dictionary<string, (string, float)>(StringComparer.Ordinal)
        {
            { "fire",    ("damage", 5f) }, { "thunder", ("damage", 5f) }, { "metal",   ("damage", 5f) },
            { "blood",   ("damage", 5f) }, { "beast",   ("damage", 5f) }, { "death",   ("damage", 5f) },
            { "poison",  ("damage", 5f) }, { "crystal", ("damage", 5f) }, { "sound",   ("damage", 5f) },
            { "water",   ("health", 50f) }, { "wood",   ("health", 50f) }, { "life",    ("health", 50f) },
            { "nature",  ("health", 50f) }, { "frost",  ("health", 50f) },
            { "wind",    ("speed", 3f) }, { "shadow",  ("speed", 3f) }, { "spacetime", ("speed", 3f) },
            { "earth",   ("armor", 4f) }, { "fortify", ("armor", 4f) }, { "sand",    ("armor", 4f) },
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

                if (info.Id == "gene_super_source")
                {
                    bs["damage"] = 3f;
                    bs["health"] = 30f;
                    bs["speed"] = 2f;
                    bs["armor"] = 2f;
                    return;
                }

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
