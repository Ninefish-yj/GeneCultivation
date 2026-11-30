
using System;
using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Data;
using Code.Core;

namespace Code.Realm
{
    public enum GeneUnlockType
    {
        None,
        EnergyThreshold,
        ContinuousCultivation,
        CombatKills,
        CombatDefense,
        AbilityUses,
        LowCorruption,
        AgeRequirement,
        DeepEnlightenment,
        DomainMaintain,
        Ritual,
        Special,
        SourceUnknown,
    }

    public enum GeneEffectType
    {
        AttackBonus,
        DefenseBonus,
        SpeedBonus,
        HealthBonus,
        EnergyMaxBonus,
        EnergyRegenBonus,
        CultivationBonus,
        CorruptionReduction,
        CooldownReduction,
        DamageReduction,
        CriticalChance,
        Lifesteal,
        HealBonus,
        SpecialAbility
    }

    public enum GeneNodeType
    {
        Core,
        Main,
        Branch
    }

    [Serializable]
    public class GeneNode
    {
        public string Id;
        public int Tier;
        public string NameZh;
        public string NameEn;
        public string DescZh;
        public string DescEn;
        public GeneUnlockType UnlockType;
        public float UnlockParam1;
        public float UnlockParam2;
        public string UnlockHintZh;
        public string UnlockHintEn;

        public GeneEffectType EffectType;
        public float EffectValue;
        public string EffectDescZh;
        public string EffectDescEn;

        public GeneNodeType NodeType;
    }

    public static class GeneGraphManager
    {
        private static readonly Dictionary<string, GeneNode> _allNodes = new Dictionary<string, GeneNode>();
        private static readonly Dictionary<int, List<GeneNode>> _nodesByTier = new Dictionary<int, List<GeneNode>>();
        private static bool _initialized = false;


        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            _allNodes.Clear();
            _nodesByTier.Clear();


            AddNode(MakeNode("gene_center_awakening", 0, UILocalization.Get("graph_gene_awakening_title"), "Gene Awakening",
                UILocalization.Get("graph_gene_awakening_desc"), "The dormant ability gene begins to awaken, the origin of all abilities",
                GeneUnlockType.EnergyThreshold, 50f, GeneEffectType.EnergyMaxBonus, 5f, GeneNodeType.Core));

            var allElements = ElementDef.AllElements;
            foreach (var elem in allElements)
            {
                string nodeId = "gene_elem_" + elem.Id.Replace("elem_", "");
                string descZh = elem.DescZh + UILocalization.Get("graph_element_unlock_desc");
                string descEn = elem.DescEn + " Can combine with other elements to produce abilities.";

                AddNode(MakeNode(nodeId, 0, elem.NameZh, elem.NameEn,
                    descZh, descEn,
                    elem.UnlockType, elem.UnlockParam, elem.EffectType, elem.EffectValue, elem.NodeType,
                    elem.UnlockHintZh, elem.UnlockHintEn));
            }

            DSDebug.Verbose("基因图谱初始化完成：1中心+56基因=57个节点");
        }

private static void AddNode(GeneNode node)
        {
            _allNodes[node.Id] = node;
            if (!_nodesByTier.ContainsKey(node.Tier))
                _nodesByTier[node.Tier] = new List<GeneNode>();
            _nodesByTier[node.Tier].Add(node);
        }

        private static GeneNode MakeNode(string id, int tier, string nameZh, string nameEn,
            string descZh, string descEn,
            GeneUnlockType unlockType, float unlockParam1, float unlockParam2,
            GeneEffectType effectType, float effectValue, GeneNodeType nodeType,
            string customUnlockHintZh = null, string customUnlockHintEn = null)
        {
            string effectDescZh = GetEffectDesc(effectType, effectValue, true);
            string effectDescEn = GetEffectDesc(effectType, effectValue, false);
            string unlockHintZh = customUnlockHintZh ?? GetUnlockHint(unlockType, unlockParam1, unlockParam2, true);
            string unlockHintEn = customUnlockHintEn ?? GetUnlockHint(unlockType, unlockParam1, unlockParam2, false);

            return new GeneNode {
                Id = id, Tier = tier,
                NameZh = nameZh, NameEn = nameEn,
                DescZh = descZh, DescEn = descEn,
                UnlockType = unlockType,
                UnlockParam1 = unlockParam1, UnlockParam2 = unlockParam2,
                UnlockHintZh = unlockHintZh, UnlockHintEn = unlockHintEn,
                EffectType = effectType, EffectValue = effectValue,
                EffectDescZh = effectDescZh, EffectDescEn = effectDescEn,
                NodeType = nodeType
            };
        }

        private static GeneNode MakeNode(string id, int tier, string nameZh, string nameEn,
            string descZh, string descEn,
            GeneUnlockType unlockType, float unlockParam1,
            GeneEffectType effectType, float effectValue, GeneNodeType nodeType,
            string customUnlockHintZh = null, string customUnlockHintEn = null)
        {
            return MakeNode(id, tier, nameZh, nameEn, descZh, descEn,
                unlockType, unlockParam1, 0f, effectType, effectValue, nodeType,
                customUnlockHintZh, customUnlockHintEn);
        }

        private static string GetEffectDesc(GeneEffectType type, float value, bool zh)
        {
            switch (type)
            {
                case GeneEffectType.AttackBonus: return zh ? string.Format(UILocalization.Get("graph_attr_attack"), value) : $"Attack +{value}%";
                case GeneEffectType.DefenseBonus: return zh ? string.Format(UILocalization.Get("graph_attr_defense"), value) : $"Defense +{value}%";
                case GeneEffectType.SpeedBonus: return zh ? string.Format(UILocalization.Get("graph_attr_speed"), value) : $"Speed +{value}%";
                case GeneEffectType.HealthBonus: return zh ? string.Format(UILocalization.Get("graph_attr_health"), value) : $"Health +{value}%";
                case GeneEffectType.EnergyMaxBonus: return zh ? string.Format(UILocalization.Get("graph_attr_energy_max"), value) : $"Energy Max +{value}%";
                case GeneEffectType.EnergyRegenBonus: return zh ? string.Format(UILocalization.Get("graph_attr_energy_regen"), value) : $"Energy Regen +{value}%";
                case GeneEffectType.CultivationBonus: return zh ? string.Format(UILocalization.Get("graph_attr_cultivation"), value) : $"Cultivation +{value}%";
                case GeneEffectType.CorruptionReduction: return zh ? string.Format(UILocalization.Get("graph_attr_turbulence"), value) : $"Corruption -{value}/yr";
                case GeneEffectType.CooldownReduction: return zh ? string.Format(UILocalization.Get("graph_attr_cooldown"), value) : $"Cooldown -{value}%";
                case GeneEffectType.DamageReduction: return zh ? string.Format(UILocalization.Get("graph_attr_damage_reduction"), value) : $"Dmg Reduction +{value}%";
                case GeneEffectType.CriticalChance: return zh ? string.Format(UILocalization.Get("graph_attr_crit"), value) : $"Crit +{value}%";
                case GeneEffectType.Lifesteal: return zh ? string.Format(UILocalization.Get("graph_attr_lifesteal"), value) : $"Lifesteal +{value}%";
                case GeneEffectType.HealBonus: return zh ? string.Format(UILocalization.Get("graph_attr_healing"), value) : $"Heal +{value}%";
                default: return zh ? UILocalization.Get("graph_special_ability") : "Special Ability";
            }
        }

        private static string GetUnlockHint(GeneUnlockType type, float p1, float p2, bool zh)
        {
            switch (type)
            {
                case GeneUnlockType.CombatDefense: return zh ? UILocalization.Get("graph_unlock_defense") : "Unlock through defense combat";
                case GeneUnlockType.CombatKills: return zh ? UILocalization.Get("graph_unlock_kill") : "Unlock through combat kills";
                case GeneUnlockType.ContinuousCultivation: return zh ? UILocalization.Get("graph_unlock_cultivation") : "Unlock through continuous cultivation";
                case GeneUnlockType.AbilityUses: return zh ? UILocalization.Get("graph_unlock_ability") : "Unlock through ability usage";
                case GeneUnlockType.LowCorruption: return zh ? UILocalization.Get("graph_unlock_stability") : "Unlock through low corruption state";
                case GeneUnlockType.DeepEnlightenment: return zh ? UILocalization.Get("graph_unlock_deep_awakening") : "Unlock through deep enlightenment";
                case GeneUnlockType.Ritual: return zh ? UILocalization.Get("graph_unlock_ritual") : "Unlock through ascension ritual";
                case GeneUnlockType.EnergyThreshold: return zh ? UILocalization.Get("graph_unlock_energy") : "Unlock through energy accumulation";
                default: return zh ? UILocalization.Get("graph_unlock_cultivation") : "Unlock through cultivation and combat";
            }
        }

        public static List<GeneNode> GetNodesByTier(int tier)
        {
            if (!_initialized) Init();
            if (_nodesByTier.ContainsKey(tier))
                return _nodesByTier[tier];
            return new List<GeneNode>();
        }

        public static GeneNode GetNode(string id)
        {
            if (!_initialized) Init();
            if (_allNodes.ContainsKey(id))
                return _allNodes[id];
            return null;
        }

        public class GeneEffectSummary
        {
            public float AttackBonus = 0f;
            public float DefenseBonus = 0f;
            public float SpeedBonus = 0f;
            public float HealthBonus = 0f;
            public float EnergyMaxBonus = 0f;
            public float EnergyRegenBonus = 0f;
            public float CultivationBonus = 0f;
            public float CorruptionReduction = 0f;
            public float CooldownReduction = 0f;
            public float DamageReduction = 0f;
            public float CriticalChance = 0f;
            public float Lifesteal = 0f;
            public float HealBonus = 0f;
            public int UnlockedNodeCount = 0;
        }

        public static GeneEffectSummary CalculateEffects(Actor actor)
        {
            var summary = new GeneEffectSummary();
            if (actor == null) return summary;

            var unlockedGenes = CultivationData.GetUnlockedGenes(actor);
            if (unlockedGenes == null) return summary;

            foreach (var geneId in unlockedGenes)
            {
                var node = GetNode(geneId);
                if (node == null) continue;

                summary.UnlockedNodeCount++;

                switch (node.EffectType)
                {
                    case GeneEffectType.AttackBonus:
                        summary.AttackBonus += node.EffectValue;
                        break;
                    case GeneEffectType.DefenseBonus:
                        summary.DefenseBonus += node.EffectValue;
                        break;
                    case GeneEffectType.SpeedBonus:
                        summary.SpeedBonus += node.EffectValue;
                        break;
                    case GeneEffectType.HealthBonus:
                        summary.HealthBonus += node.EffectValue;
                        break;
                    case GeneEffectType.EnergyMaxBonus:
                        summary.EnergyMaxBonus += node.EffectValue;
                        break;
                    case GeneEffectType.EnergyRegenBonus:
                        summary.EnergyRegenBonus += node.EffectValue;
                        break;
                    case GeneEffectType.CultivationBonus:
                        summary.CultivationBonus += node.EffectValue;
                        break;
                    case GeneEffectType.CorruptionReduction:
                        summary.CorruptionReduction += node.EffectValue;
                        break;
                    case GeneEffectType.CooldownReduction:
                        summary.CooldownReduction += node.EffectValue;
                        break;
                    case GeneEffectType.DamageReduction:
                        summary.DamageReduction += node.EffectValue;
                        break;
                    case GeneEffectType.CriticalChance:
                        summary.CriticalChance += node.EffectValue;
                        break;
                    case GeneEffectType.Lifesteal:
                        summary.Lifesteal += node.EffectValue;
                        break;
                    case GeneEffectType.HealBonus:
                        summary.HealBonus += node.EffectValue;
                        break;
                }
            }

            return summary;
        }

        public static bool AreAllCoreNodesUnlocked(Actor actor, int tier)
        {
            return true;
        }

        public static int GetRequiredElementsForTier(int tier)
        {
            return 0;
        }

        public static int GetRequiredCombosForTier(int tier)
        {
            return 0;
        }

        public static Dictionary<string, GeneNode> GetAllNodes()
        {
            if (!_initialized) Init();
            return _allNodes;
        }

    }
}




