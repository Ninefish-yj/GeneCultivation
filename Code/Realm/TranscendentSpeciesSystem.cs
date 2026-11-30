
using System;
using Code.UI;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Code.Core;
using Code.Traits;
using Code.Data;
using HarmonyLib;
using UnityEngine;

namespace Code.Realm
{
    public static class TranscendentSpeciesSystem
    {
        public const string TRAIT_SPECIES_TRANSCENDENT = "ds_species_transcendent";
        public const string TRAIT_PERFECT_LIFE = "ds_perfect_life";

        private static bool _registered = false;

        public static bool _blockAppearanceChange = false;


        public static void RegisterTraits()
        {
            if (_registered) return;
            _registered = true;
            try
            {
                var group = new ActorTraitGroupAsset();
                group.id = "ds_transcendent_group";
                group.name = "trait_group_ds_transcendent_group";
                group.color = "#4A4A4A";
                AssetManager.trait_groups.add(group);

                var species = new ActorTrait
                {
                    id = TRAIT_SPECIES_TRANSCENDENT,
                    group_id = "ds_transcendent_group",
                    can_be_removed = false,
                    can_be_given = false,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    base_stats = new BaseStats()
                    {
                        ["health"] = 600, ["damage"] = 35, ["speed"] = 1.5f, ["mana"] = 300,
                        ["stamina"] = 120, ["intelligence"] = 18, ["armor"] = 30, ["warfare"] = 10
                    },
                    path_icon = "trait/ds_species_transcendent"
                };
                AssetManager.traits.add(species);

                var perfectLife = new ActorTrait
                {
                    id = TRAIT_PERFECT_LIFE,
                    group_id = "ds_transcendent_group",
                    can_be_removed = false,
                    can_be_given = false,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    is_mutation_box_allowed = true,
                    base_stats = new BaseStats()
                    {
                        ["health"] = 300, ["damage"] = 20, ["speed"] = 1.0f, ["mana"] = 150,
                        ["stamina"] = 60, ["intelligence"] = 10, ["armor"] = 15
                    },
                    path_icon = "trait/ds_perfect_life"
                };
                AssetManager.traits.add(perfectLife);
                if (!AssetManager.traits.pot_traits_mutation_box.Contains(perfectLife))
                {
                    AssetManager.traits.pot_traits_mutation_box.Add(perfectLife);
                }

                DSDebug.Verbose("[GeneCultivation] 登神种族特质注册完成（独立种族 + 完美生命）");
            }
            catch (Exception e)
            {
                DSDebug.Error("[GeneCultivation] 登神种族特质注册失败: " + e.Message + "\n" + e.StackTrace);
            }
        }

        [HarmonyPatch(typeof(UnitWindow), "checkMainTabTitle")]
        public static class TranscendentSpeciesNamePatch
        {
            static void Postfix(UnitWindow __instance)
            {
                try
                {
                    if (__instance == null) return;
                    Actor actor = Traverse.Create(__instance).Property("actor").GetValue<Actor>();
                    if (actor == null || !actor.hasTrait(TRAIT_SPECIES_TRANSCENDENT)) return;
                    string title = TitleSuffixManager.GetDisplayTitle(actor);
                    if (string.IsNullOrEmpty(title)) return;
                    LocalizedText titleText = Traverse.Create(__instance).Field("_main_tab_title").GetValue<LocalizedText>();
                    if (titleText == null) return;
                    var textField = typeof(LocalizedText).GetField("text",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (textField == null) return;
                    var textComp = textField.GetValue(titleText) as UnityEngine.UI.Text;
                    if (textComp == null) return;
                    textComp.text = title;
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] RegisterTraits 异常: " + dsEx.Message); }
            }
        }

        public static bool IsTranscendent(Actor actor)
        {
            return actor != null && actor.hasTrait(TRAIT_SPECIES_TRANSCENDENT);
        }

        public static bool IsMutationImmune(Actor actor)
        {
            return actor != null && CultivationData.GetRealmTier(actor) >= 4;
        }

        public static void ApplyMonolithEvolution(Actor actor)
        {
            if (actor == null)
            {
                DSDebug.Warning("[GeneCultivation] ApplyMonolithEvolution: actor为null");
                return;
            }
            if (!Code.Core.DSConfigManager.EnableMonolithEffect) return;

            if (actor.hasTrait(TraitManager.STATUS_GENE_MUTATION))
            {
                CultivationData.SetMonolithDone(actor);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 已有基因突变者特质（方碑标记），跳过");
                return;
            }

            if (!actor.hasSubspecies() || actor.hasSubspeciesTrait("pure"))
            {
                CultivationData.SetMonolithDone(actor);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 无法通过方碑进化（无亚种/pure），标记完成");
                return;
            }

            try
            {
                bool success = ActionLibrary.tryToEvolveUnitViaMonolith(actor);

                if (success)
                {
                    actor.addTrait(TraitManager.STATUS_GENE_MUTATION, false);
                    CultivationData.SetMonolithDone(actor);
                    DSDebug.Verbose($"[GeneCultivation]  {actor.getName()} 方碑进化成功，获得基因突变者特质");
                }
                else
                {
                    DSDebug.Verbose($"[GeneCultivation]  {actor.getName()} 方碑进化未成功（概率未中），下次升阶重试");
                }
            }
            catch (Exception e)
            {
                DSDebug.Error("[GeneCultivation]  添加基因突变者特质失败: " + e.Message);
            }
        }

        public static void ApplyTranscendence(Actor actor)
        {
            if (actor == null) return;
            RegisterTraits();
            try
            {
                if (actor.hasTrait(TRAIT_SPECIES_TRANSCENDENT)) return;

                actor.addTrait(TRAIT_SPECIES_TRANSCENDENT, false);
                if (!actor.hasTrait(TRAIT_PERFECT_LIFE))
                {
                    actor.addTrait(TRAIT_PERFECT_LIFE, false);
                }

                int transTier = CultivationData.GetRealmTier(actor);
                string subspeciesTitle = null;
                if (transTier >= 13)
                {
                    try { subspeciesTitle = Code.Realm.RealmMechanics.GetLocalizedDivineName(actor); } catch (Exception) { }
                }
                if (string.IsNullOrEmpty(subspeciesTitle))
                {
                    subspeciesTitle = Code.Realm.TitleSuffixManager.GetElementTitle(actor);
                }
                if (!string.IsNullOrEmpty(subspeciesTitle))
                {
                    string subspeciesName = string.Format(UILocalization.Get("species_descendant"), subspeciesTitle);
                    DetachSubspecies(actor, subspeciesName);
                }
                else
                {
                    DSDebug.Verbose($"[GeneCultivation] {Code.Realm.TitleSuffixManager.GetBaseName(actor)} 无称号/神名，亚种名保持原版生成");
                }

                string geneticBoost = ScanAndApplyGeneticBoost(actor);

                try
                {
                    Code.Combat.Fx.CombatFxDirector.AscensionCeremony(actor);
                }
                catch (System.Exception dsFxEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] 登神升华演出失败: " + dsFxEx.Message); }

                DSDebug.Verbose($"[GeneCultivation] {Code.Realm.TitleSuffixManager.GetBaseName(actor)} 突破登神级！脱离原种族成为独立种族（称号：{subspeciesTitle ?? "无"}），授予【完美生命】基因特质（突变分类、不可去除）。基因序列协调效应：{geneticBoost}");
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 登神升华失败: " + e.Message);
            }
        }

        private static void DetachSubspecies(Actor actor, string subspeciesName)
        {
            try
            {
                Subspecies oldSpecies = actor.subspecies;
                Subspecies newSpecies = World.world.subspecies.newSpecies(actor.asset, actor.current_tile);
                if (newSpecies == null)
                {
                    DSDebug.Warning($"[GeneCultivation] {actor.getName()} 创建独立亚种失败（newSpecies 返回 null）");
                    return;
                }

                try
                {
                    if (oldSpecies != null)
                    {
                foreach (SubspeciesTrait trait in oldSpecies.getTraits())
                {
                    if (trait == null) continue;
                    bool isMutation = trait.in_mutation_pot_add || trait.in_mutation_pot_remove;
                    if (!isMutation)
                    {
                        try
                        {
                            var box = AssetManager.traits != null ? AssetManager.traits.pot_traits_mutation_box : null;
                            if (box != null && !string.IsNullOrEmpty(trait.id))
                            {
                                for (int bi = 0; bi < box.Count; bi++)
                                {
                                    var at = box[bi];
                                    if (at != null && at.id == trait.id) { isMutation = true; break; }
                                }
                            }
                        }
                        catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
                    }
                    if (isMutation) continue;
                    newSpecies.addTrait(trait);
                }
                        newSpecies.nucleus.cloneFrom(oldSpecies.nucleus);
                        SubspeciesActorBirthTraits newBirthTraits = newSpecies.getActorBirthTraits();
                        SubspeciesActorBirthTraits oldBirthTraits = oldSpecies.getActorBirthTraits();
                        newBirthTraits.reset();
                        foreach (ActorTrait bTrait in oldBirthTraits.getTraits()) newBirthTraits.addTrait(bTrait);
                        oldSpecies.units.Remove(actor);
                    }
                }
                catch (Exception copyEx)
                {
                    DSDebug.Warning($"[GeneCultivation] {actor.getName()} 复制原亚种基因/特质失败（继续切换到新亚种）: {copyEx.Message}");
                }

                InheritCultivatedGenes(actor, newSpecies);

                try
                {
                    var nameSetter = AccessTools.Property(newSpecies.GetType(), "name")?.GetSetMethod(true);
                    if (nameSetter != null)
                        nameSetter.Invoke(newSpecies, new object[] { subspeciesName });
                    else
                        newSpecies.name = subspeciesName;
                }
                catch (Exception nameEx)
                {
                    DSDebug.Warning($"[GeneCultivation] {actor.getName()} 写入亚种名失败: {nameEx.Message}");
                }

                actor.setSubspecies(newSpecies);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 亚种名已改为：{subspeciesName}");
            }
            catch (Exception ex)
            {
                DSDebug.Warning($"[GeneCultivation] 创建独立亚种失败: {ex.Message}");
            }
        }

        private static void InheritCultivatedGenes(Actor actor, Subspecies newSpecies)
        {
            try
            {
                if (actor == null || newSpecies == null || newSpecies.nucleus == null) return;

                var source = Code.Realm.Genome.GenomeData.GetChromosomes(actor);
                if (source == null || source.Count == 0) return;

                var picks = new List<(int chrom, int locus)>();
                for (int c = 0; c < source.Count; c++)
                {
                    var gc = source[c];
                    if (gc == null || gc.Loci == null) continue;
                    for (int i = 0; i < gc.Loci.Count; i++)
                    {
                        if (!gc.Loci[i].IsEmpty) picks.Add((c, i));
                    }
                }
                if (picks.Count == 0) return;

                for (int i = picks.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    var tmp = picks[i]; picks[i] = picks[j]; picks[j] = tmp;
                }
                int take = Mathf.Clamp(Mathf.CeilToInt(picks.Count * 0.3f), 1, 10);
                if (take > picks.Count) take = picks.Count;

                var subs = newSpecies.nucleus.chromosomes;
                int written = 0, skipped = 0;
                var detail = new System.Text.StringBuilder();
                for (int n = 0; n < take; n++)
                {
                    int c = picks[n].chrom;
                    int i = picks[n].locus;

                    if (subs == null || c >= subs.Count) { skipped++; continue; }
                    var vc = subs[c];
                    if (vc == null || vc.genes == null || i >= vc.genes.Count) { skipped++; continue; }

                    var cur = vc.genes[i];
                    if (cur != null && !cur.is_empty) { skipped++; continue; }

                    var slot = source[c].Loci[i];
                    int diluted = Mathf.Clamp(slot.ExprLevel - 1, 1, Code.Realm.Genome.GenomeDef.MaxExpressionLevel);

                    var proxy = Code.Realm.Genome.GenomeProxyResolver.GetProxyGene(slot.GeneId);
                    if (proxy == null) { skipped++; continue; }

                    vc.genes[i] = proxy;
                    written++;
                    if (detail.Length < 400)
                        detail.Append(slot.GeneId).Append("→c").Append(c).Append('[').Append(i).Append("]L").Append(diluted).Append(' ');
                }

                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 创族印刻：写入 {written} 个基因 / 跳过 {skipped} 个已占用位点 / 候选 {picks.Count}｜{detail}");
            }
            catch (Exception geneEx)
            {
                DSDebug.Warning($"[GeneCultivation] 创族基因印刻失败（不阻断登神）: {geneEx.Message}");
            }
        }

        private static string ScanAndApplyGeneticBoost(Actor actor)
        {
            try
            {
                var totalStats = new System.Collections.Generic.Dictionary<string, float>();
                string[] statKeys = { "health", "damage", "speed", "mana", "stamina", "intelligence", "armor", "warfare" };

                System.Func<object, string, float> getStatValue = (stats, key) =>
                {
                    try
                    {
                        if (stats == null) return 0f;
                        BaseStats bs = stats as BaseStats;
                        if (bs != null) return bs.get(key);
                    }
                    catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ScanAndApplyGeneticBoost 异常: " + dsEx.Message); }
                    return 0f;
                };

                System.Action<object> addBaseStats = (stats) =>
                {
                    if (stats == null) return;
                    foreach (string key in statKeys)
                    {
                        float val = getStatValue(stats, key);
                        if (val != 0f)
                        {
                            if (!totalStats.ContainsKey(key)) totalStats[key] = 0;
                            totalStats[key] += val;
                        }
                    }
                };

                try
                {
                    var traitListField = ActorDataAccessor.GetData(actor).GetType().GetField("saved_traits",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (traitListField == null)
                    {
                        traitListField = ActorDataAccessor.GetData(actor).GetType().GetField("traits",
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    }
                    if (traitListField != null)
                    {
                        var traitList = traitListField.GetValue(ActorDataAccessor.GetData(actor)) as System.Collections.IEnumerable;
                        if (traitList != null)
                        {
                            foreach (var traitIdObj in traitList)
                            {
                                try
                                {
                                    string traitId = traitIdObj?.ToString();
                                    if (string.IsNullOrEmpty(traitId)) continue;
                                    ActorTrait trait = AssetManager.traits.get(traitId);
                                    if (trait != null && trait.base_stats != null)
                                    {
                                        addBaseStats(trait.base_stats);
                                    }
                                }
                                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ScanAndApplyGeneticBoost 异常: " + dsEx.Message); }
                            }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ScanAndApplyGeneticBoost 异常: " + dsEx.Message); }

                try
                {
                    var nucleus = actor.subspecies?.nucleus;
                    if (nucleus != null && nucleus.chromosomes != null)
                    {
                        foreach (var chr in nucleus.chromosomes)
                        {
                            if (chr.genes != null)
                            {
                                foreach (var g in chr.genes)
                                {
                                    GeneAsset gene = g as GeneAsset;
                                    if (gene != null && gene.base_stats != null)
                                    {
                                        addBaseStats(gene.base_stats);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ScanAndApplyGeneticBoost 异常: " + dsEx.Message); }

                var boostStats = new System.Collections.Generic.Dictionary<string, float>();
                foreach (var kv in totalStats)
                {
                    boostStats[kv.Key] = kv.Value;
                }

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append(UILocalization.Get("species_gene_scan_prefix"));
                bool first = true;
                foreach (string key in statKeys)
                {
                    if (boostStats.ContainsKey(key) && boostStats[key] > 0)
                    {
                        if (!first) sb.Append(", ");
                        sb.Append($"{key}+{boostStats[key]:0}");
                        first = false;
                    }
                }
                sb.Append(UILocalization.Get("species_gene_scan_suffix"));

                try
                {
                    CultivationData.EnsureCustomDataInitialized(actor);
                    if (ActorDataAccessor.GetData(actor).custom_data_string != null)
                    {
                        ActorDataAccessor.GetData(actor).custom_data_string["ds_genetic_boost"] = sb.ToString();
                    }
                    if (ActorDataAccessor.GetData(actor).custom_data_float != null)
                    {
                        foreach (string key in statKeys)
                        {
                            if (boostStats.ContainsKey(key) && boostStats[key] > 0f)
                            {
                                ActorDataAccessor.GetData(actor).custom_data_float["ds_boost_" + key] = boostStats[key];
                            }
                        }
                    }
                }
                catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] ScanAndApplyGeneticBoost 异常: " + dsEx.Message); }

                return sb.ToString();
            }
            catch (Exception e)
            {
                return $"基因属性扫描失败: {e.Message}";
            }
        }
    }

    [HarmonyPatch(typeof(Actor), "checkTraitMutationGrowUp")]
    public static class TranscendentMutationGrowUpPatch
    {
        static bool Prefix(Actor __instance)
        {
            return !TranscendentSpeciesSystem.IsMutationImmune(__instance);
        }
    }

    [HarmonyPatch(typeof(Actor), "checkTraitMutationOnBirth")]
    public static class TranscendentMutationBirthPatch
    {
        static bool Prefix(Actor __instance)
        {
            try
            {
                if (__instance == null) return true;
                if (__instance.data == null) return true;
                return !TranscendentSpeciesSystem.IsMutationImmune(__instance);
            }
            catch (System.Exception)
            {
                return true;
            }
        }
    }

}

