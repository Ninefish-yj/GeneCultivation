// ============================================================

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

        // 方碑进化期间阻止外形改变的标志位
        public static bool _blockAppearanceChange = false;

        // 不好的基因（WorldBox 常见负面特质）：受黑色方碑影响后优化基因时剔除
        // 注意：只剔"基因"类负面特质；突变特质（出生/成长突变池）不在列表内
        // 修炼前受到的影响（已有突变）保留；4阶起免疫新的突变（由Patch保证）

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
                    can_be_removed = false,          // 不可被去除
                    can_be_given = false,
                    needs_to_be_explored = false,
                    has_locales = true,
                    has_description_1 = true,
                    is_mutation_box_allowed = true,  // 归入原版UILocalization.Get("species_mutation")分类（突变箱）
                    base_stats = new BaseStats()
                    {
                        ["health"] = 300, ["damage"] = 20, ["speed"] = 1.0f, ["mana"] = 150,
                        ["stamina"] = 60, ["intelligence"] = 10, ["armor"] = 15
                    },
                    path_icon = "trait/ds_perfect_life"
                };
                AssetManager.traits.add(perfectLife);
                // 放入原版突变箱池（linkAssets阶段可能已过，手动确保进入突变分类）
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

        /// <summary>
        /// 登神级（11阶）单位面板：种族名位置显示其前缀称号（元素名号）
        /// "脱离原种族成为独立种族"的身份标记，种族名即其名号（如"绝对意志"）。
        /// </summary>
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
                    string title = TitleSuffixManager.GetDisplayTitle(actor); // v0.18.31 真神用神名
                    if (string.IsNullOrEmpty(title)) return;
                    LocalizedText titleText = Traverse.Create(__instance).Field("_main_tab_title").GetValue<LocalizedText>();
                    if (titleText == null) return;
                    // 运行时 Assembly-CSharp 未 publicize：LocalizedText.text 字段不可直接访问，用反射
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

        /// <summary>是否免疫新的突变特质：突破4阶（突变者）起生效，直到13阶</summary>
        public static bool IsMutationImmune(Actor actor)
        {
            return actor != null && CultivationData.GetRealmTier(actor) >= 4;
        }

        /// <summary>
        /// 黑色方碑影响 + 随机赋予好特质：突破4阶（突变者）时执行一次。
        /// 顺序：先被黑色方碑的效果影响（创建新亚种，基于原亚种基因复制，外形保持不变），
        /// 再随机赋予这个亚种好的亚种特质（突变特质不在此列）。
        /// 不再对原版基因下手（不做基因优化、不剔除坏基因）。
        /// 从4阶起免疫新的突变特质（由下方Harmony Patch保证）。
        /// </summary>
        /// <summary>
        /// 黑色方碑影响：突破4阶（突变者）时执行一次。
        /// 只在单位位置播放原版方碑辐射特效（以单位为中心释放），不做其他修改。
        /// 从4阶起免疫新的突变特质（由下方Harmony Patch保证）。
        /// </summary>
        /// <summary>
        /// 黑色方碑影响：突破4阶（突变者）时执行一次。
        /// 播放方碑辐射特效 + 调用原版方碑突变机制（让单位真正受到方碑辐射影响）。
        /// 从4阶起免疫新的突变特质（由下方Harmony Patch保证）。
        /// </summary>
        public static void ApplyMonolithEvolution(Actor actor)
        {
            if (actor == null)
            {
                DSDebug.Warning("[GeneCultivation] ApplyMonolithEvolution: actor为null");
                return;
            }
            // 开关检查：关了就不执行方碑效果
            if (!Code.Core.DSConfigManager.EnableMonolithEffect) return;
            
            if (actor.hasTrait(TraitManager.STATUS_GENE_MUTATION))
            {
                // 已有特质 = 方碑效果已生效。历史版本漏写完成标记，这里补上，
                // 否则每次 SetRealmTier（4 阶起）都会走一遍这个分支
                CultivationData.SetMonolithDone(actor);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 已有基因突变者特质（方碑标记），跳过");
                return;
            }

            // 原版 tryToEvolveUnitViaMonolith 对「无亚种 / pure 亚种」永远返回 false，
            // 这类单位再试也没结果，直接标记完成，避免每次升阶都白跑一次特效
            if (!actor.hasSubspecies() || actor.hasSubspeciesTrait("pure"))
            {
                CultivationData.SetMonolithDone(actor);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 无法通过方碑进化（无亚种/pure），标记完成");
                return;
            }

            try
            {
                // 4阶专属：调用原版黑色方碑进化机制（真正的基因优化/新亚种）
                // 原版带概率门槛（can_evolve_into_new_species 必成，uplifted 智慧种 10%），
                // 没中就不写完成标记，下次升阶再试一次
                bool success = ActionLibrary.tryToEvolveUnitViaMonolith(actor);
                
                // 方碑成功了才加基因突变者特质 + 打完成标记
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

        /// <summary>
        /// 登神升华：突破10阶（使徒级）起执行（SetRealmTier clamped>=10 触发）。
        /// 脱离原种族成为独立种族（身份标记），并授予不可去除的基因特质【完美生命】（归入原版突变分类）。
        /// 基因序列协调效应：扫描单位基因/特质属性，把"翻倍增量"写入 custom_data_float（ds_boost_*），
        /// 由 GeneEnergyAttributeApplier 在 updateStats 后真正加到合成后的 stats（属性翻倍生效）。
        /// 突变免疫已在4阶生效。
        /// </summary>
        public static void ApplyTranscendence(Actor actor)
        {
            if (actor == null) return;
            RegisterTraits();
            try
            {
                if (actor.hasTrait(TRAIT_SPECIES_TRANSCENDENT)) return; // 已升华，不重复

                actor.addTrait(TRAIT_SPECIES_TRANSCENDENT, false);
                // 【完美生命】主授予在突破登神（10阶起）：基因完美的标志（突变分类、不可去除、入突变箱池）
                if (!actor.hasTrait(TRAIT_PERFECT_LIFE))
                {
                    actor.addTrait(TRAIT_PERFECT_LIFE, false);
                }

                //  脱离原种族：为登神级创建独立亚种（避免多个登神级共享原种族亚种对象导致种族名反复覆盖）
                // v0.26.79：亚种名只用「称号/神名」，**不混用、不掺本名**：
                //   13 阶（超神）→ 东方神名；其余（登神级起）→ 基因称号；两者都空则不改名（保留原版生成名）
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

                //  基因序列协调效应：扫描单位基因/特质属性，写入翻倍增量（由 GeneEnergyAttributeApplier 真正应用）
                string geneticBoost = ScanAndApplyGeneticBoost(actor);

                // 战斗表现层（v0.18.47）：登神升华演出——慢动作+瞬间冻结+暗幕+金色冲击环（世界「屏息」一瞬）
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

        /// <summary>
        /// 为登神级创建独立亚种并设置：复制原亚种的基因与特质（外观不变），
        /// 改名为"前缀称号+之裔"，从原亚种单位列表移除，单位切换到新亚种。
        /// 参考 PowerBox SubspeciesDuplicationPower / 西幻世界 的独立亚种做法，
        /// 避免直接修改共享亚种对象导致多个登神级互相覆盖种族名。
        /// </summary>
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

                // 复制原亚种特质/基因/出生特质（尽力而为：失败不阻断切换到新亚种）
                try
                {
                    if (oldSpecies != null)
                    {
                        // 注意：_traits/_actor_birth_traits 是私有字段，运行时直接访问会抛 FieldAccessException
                        // （编译引用 publicized 程序集能过，运行时原版拒绝），改用公开方法 getTraits()/getActorBirthTraits()
                        // v0.39.3：独立种族（10 阶「使徒级」起，由 CultivationData 的 clamped>=10 触发）不再继承原亚种的**突变特质**
                // 只过滤这一步复制；单位自身已有的 actor 特质不动（不要在这里 removeTrait）
                foreach (SubspeciesTrait trait in oldSpecies.getTraits())
                {
                    if (trait == null) continue;
                    bool isMutation = trait.in_mutation_pot_add || trait.in_mutation_pot_remove;
                    if (!isMutation)
                    {
                        try
                        {
                            // pot_traits_mutation_box 存的是 ActorTrait，不能拿 SubspeciesTrait 直接比；
                            // 用 id 比对（两边都靠 id 标识同一特质）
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
                        // 从原亚种单位列表移除（不再属于原种族）
                        oldSpecies.units.Remove(actor);
                    }
                }
                catch (Exception copyEx)
                {
                    DSDebug.Warning($"[GeneCultivation] {actor.getName()} 复制原亚种基因/特质失败（继续切换到新亚种）: {copyEx.Message}");
                }

                // v0.39.43：把单位后天修炼的原素基因稀释后写进新亚种染色体（后代天生继承）
                InheritCultivatedGenes(actor, newSpecies);

                // 写新亚种名：name 是 CoreSystemObject 的 public string 属性（底层 data.name），直接赋值。
                // 此前反射找 "name" 字段/单参 setName 均失败（name 是属性不是字段；原版 setName(string,bool) 双参），
                // 导致新亚种保留 generateName 生成的默认名（人类="Homo Sapiensum"），面板亚种名"看起来没变"。
                try
                {
                    // name 是属性(set_name)：跨程序集直接赋值访问 internal/protected setter 会抛 MethodAccessException，
                    // 改用反射取 setter 调用（此前找 name 字段/单参 setName 失败，set_name 才是属性 setter）
                    var nameSetter = AccessTools.Property(newSpecies.GetType(), "name")?.GetSetMethod(true);
                    if (nameSetter != null)
                        nameSetter.Invoke(newSpecies, new object[] { subspeciesName });
                    else
                        newSpecies.name = subspeciesName; // 兜底（正常不可达）
                }
                catch (Exception nameEx)
                {
                    DSDebug.Warning($"[GeneCultivation] {actor.getName()} 写入亚种名失败: {nameEx.Message}");
                }

                // 切换单位到新亚种（核心步骤，原版 public API；必须执行）
                actor.setSubspecies(newSpecies);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 亚种名已改为：{subspeciesName}");
            }
            catch (Exception ex)
            {
                DSDebug.Warning($"[GeneCultivation] 创建独立亚种失败: {ex.Message}");
            }
        }

        /// <summary>
        /// v0.39.44：创族基因印刻——把使徒后天修炼的基因按位点刻进新亚种染色体（后代天生继承）。
        /// 规则：源=个体基因组里所有已激活位点；打乱后取 30%（最多 10 个）；
        ///       表达层级降一级（高→中→低，最低 Low）；只写空位点，已有原版基因一律跳过。
        /// 结构前提：个体基因组已在 GenomeData.GetChromosomes 里按亚种结构对齐，位点一一对应。
        /// </summary>
        private static void InheritCultivatedGenes(Actor actor, Subspecies newSpecies)
        {
            try
            {
                if (actor == null || newSpecies == null || newSpecies.nucleus == null) return;

                // 1) 源：个体基因组里所有已激活基因的位置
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

                // 2) 打乱后取前 30%（最多 10 个）
                for (int i = picks.Count - 1; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    var tmp = picks[i]; picks[i] = picks[j]; picks[j] = tmp;
                }
                int take = Mathf.Clamp(Mathf.CeilToInt(picks.Count * 0.3f), 1, 10);
                if (take > picks.Count) take = picks.Count;

                // 3) 逐位印刻：只写空位点，不覆盖原版基因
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
                    if (cur != null && !cur.is_empty) { skipped++; continue; }   // 已有原版基因 → 不覆盖

                    var slot = source[c].Loci[i];
                    int diluted = Mathf.Clamp(slot.ExprLevel - 1, 1, Code.Realm.Genome.GenomeDef.MaxExpressionLevel);   // 高→中→低，最低 1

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

        /// <summary>
        /// 基因序列协调效应：扫描单位基因和特质带来的属性加成（BaseStats 为字典式，
        /// 用原版 get() 读取），把"翻倍增量"（=1 份基因/特质属性）写入 custom_data_float["ds_boost_{key}"]，
        /// 供 GeneEnergyAttributeApplier 加到合成后的 stats；同时生成 UI 摘要字符串。
        /// </summary>
        private static string ScanAndApplyGeneticBoost(Actor actor)
        {
            try
            {
                var totalStats = new System.Collections.Generic.Dictionary<string, float>();
                string[] statKeys = { "health", "damage", "speed", "mana", "stamina", "intelligence", "armor", "warfare" };

                // 辅助方法：从 BaseStats 读取属性值
                // 反编译 BaseStats.cs:20/89：BaseStats 是字典式（索引器 this[string] + get(string)），
                // 没有 health/damage 等固定属性——此前用 GetProperty/GetField 反射必然取不到（恒 0），
                // 协调效应扫描数值一直是 0（UI 文案与属性均空）。改用原版 get()。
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

                //  辅助方法：累加BaseStats的所有属性到totalStats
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

                // 扫描特质属性（用反射获取特质列表，兼容traits/saved_traits等不同字段名）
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

                // 扫描基因属性（亚种 nucleus 中的基因）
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

                // 计算协调效应增量（基因序列协调效应 = 基因/特质属性翻倍）
                // 注意：应用处（GeneEnergyAttributeApplier）是把本增量"加到"最终 stats——
                // 最终 stats 已含 1 份基因/特质属性，再加 1 份增量 = 翻倍（2 份）。
                // 若这里存 ×2 总值，应用后会变成 3 倍（"三倍 bug"），故存 1 份增量。
                var boostStats = new System.Collections.Generic.Dictionary<string, float>();
                foreach (var kv in totalStats)
                {
                    boostStats[kv.Key] = kv.Value; // 翻倍增量 = 1 份基因/特质属性
                }

                // 构建属性摘要字符串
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

                // 存储到 custom_data，供UI显示 + 协调效应数值快照（真正生效：GeneEnergyAttributeApplier 按 ds_boost_{key} 加到 stats）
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

    // ============ 突变免疫：4阶（突变者）起不再受到新的突变特质影响（修炼前已有的保留） ============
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
            // v0.46.12：孩子刚出生时data可能还没完全初始化，先做保护，避免Dictionary2数组越界
            try
            {
                if (__instance == null) return true;
                // 检查data是否已初始化，避免刚出生时访问导致越界
                if (__instance.data == null) return true;
                return !TranscendentSpeciesSystem.IsMutationImmune(__instance);
            }
            catch (System.Exception)
            {
                // 出异常就放行，不拦截原版逻辑
                return true;
            }
        }
    }

}

