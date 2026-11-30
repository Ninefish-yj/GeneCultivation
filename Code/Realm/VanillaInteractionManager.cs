
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.Events;

namespace Code.Realm
{
    public static class VanillaInteractionManager
    {
        private static bool _initialized = false;

        public const string V_STRONG = "strong";
        public const string V_FAST = "fast";
        public const string V_SMART = "smart";
        public const string V_BLESSED = "blessed";
        public const string V_REGENERATING = "regenerating";
        public const string V_IMMUNE_DISEASE = "immune";
        public const string V_GENIUS = "genius";
        public const string V_LUCKY = "lucky";
        public const string V_IMMORTAL = "immortal";
        public const string V_TOURIST = "tourist";
        public const string V_PACIFIST = "pacifist";
        public const string V_WARRIOR = "warrior";
        public const string V_HUNTER = "hunter";
        public const string V_GATHERER = "gatherer";
        public const string V_FARMER = "farmer";
        public const string V_MINER = "miner";
        public const string V_BLACKSMITH = "blacksmith";
        public const string V_PHYSICIAN = "physician";
        public const string V_SCHOLAR = "scholar";
        public const string V_MAGE = "mage";
        public const string V_RANGER = "ranger";
        public const string V_ASSASSIN = "assassin";
        public const string V_BERSERKER = "berserker";
        public const string V_PALADIN = "paladin";
        public const string V_DRUID = "druid";
        public const string V_NECROMANCER = "necromancer";

        private static readonly Dictionary<int, string[]> _realmVanillaTraits = new Dictionary<int, string[]>
        {
            { 1, new string[] { } },
            { 2, new string[] { V_FAST } },
            { 3, new string[] { V_FAST, V_SMART } },
            { 4, new string[] { V_FAST, V_SMART, V_STRONG } },
            { 5, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING } },
            { 6, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED } },
            { 7, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED, V_IMMUNE_DISEASE } },
            { 8, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED, V_IMMUNE_DISEASE, V_GENIUS } },
            { 9, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED, V_IMMUNE_DISEASE, V_GENIUS, V_LUCKY } },
            { 10, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED, V_IMMUNE_DISEASE, V_GENIUS, V_LUCKY, V_WARRIOR } },
            { 11, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED, V_IMMUNE_DISEASE, V_GENIUS, V_LUCKY, V_WARRIOR, V_RANGER } },
            { 12, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED, V_IMMUNE_DISEASE, V_GENIUS, V_LUCKY, V_WARRIOR, V_RANGER, V_PALADIN, V_IMMORTAL } },
            { 13, new string[] { V_FAST, V_SMART, V_STRONG, V_REGENERATING, V_BLESSED, V_IMMUNE_DISEASE, V_GENIUS, V_LUCKY, V_WARRIOR, V_RANGER, V_PALADIN, V_DRUID, V_IMMORTAL } },
        };

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            DSDebug.Verbose("原版交互管理器初始化完成：境界原版特质映射已加载（13阶境界）");
        }


        public static void GrantVanillaTraitsForRealm(Actor actor, int newTier)
        {
            if (actor == null || newTier < 1 || newTier > 13) return;

            if (!_realmVanillaTraits.TryGetValue(newTier, out var traits)) return;

            int granted = 0;
            foreach (string traitId in traits)
            {
                if (!actor.hasTrait(traitId))
                {
                    actor.addTrait(traitId, false);
                    granted++;
                }
            }

            if (granted > 0)
            {
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()} 突破到{newTier}阶，授予{granted}个原版特质");
            }
        }


        public static float GetIntelligence(Actor actor)
        {
            if (actor == null) return 0f;
            try
            {
                var data = ActorDataAccessor.GetData(actor);
                if (data != null)
                {
                    var prop = data.GetType().GetProperty("intelligence");
                    if (prop == null) prop = data.GetType().GetProperty("Intelligence");
                    if (prop != null)
                    {
                        object val = prop.GetValue(data, null);
                        if (val != null) return System.Convert.ToSingle(val);
                    }
                    var field = data.GetType().GetField("intelligence");
                    if (field != null)
                    {
                        object val = field.GetValue(data);
                        if (val != null) return System.Convert.ToSingle(val);
                    }
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] GetIntelligence 异常: " + dsEx.Message); }
            float intel = 1f;
            if (actor.hasTrait(V_SMART)) intel += 2f;
            if (actor.hasTrait(V_GENIUS)) intel += 5f;
            if (actor.hasTrait(V_SCHOLAR)) intel += 3f;
            if (actor.hasTrait(V_MAGE)) intel += 4f;
            return intel;
        }

        public static float GetCultivationSpeedMultiplier(Actor actor)
        {
            if (actor == null) return 1.0f;

            float mult = 1.0f;

            float intelligence = GetIntelligence(actor);
            float intBonus = Mathf.Min(1.5f, intelligence * 0.03f);
            mult += intBonus;

            if (CultivationData.IsElementUnlocked(actor, "gene_cell_division"))
            {
                mult += 0.10f;
            }

            var unlockedForCult = CultivationData.GetUnlockedElements(actor);
            if (unlockedForCult != null && unlockedForCult.Count > 0)
            {
                int[] groupCountForCult = new int[8];
                foreach (string eid in unlockedForCult)
                {
                    var elem = ElementDef.GetById(eid);
                    if (elem != null) groupCountForCult[elem.Group]++;
                }
                int dominantGroupForCult = 0, maxCountForCult = 0;
                for (int i = 0; i < 8; i++)
                {
                    if (groupCountForCult[i] > maxCountForCult) { maxCountForCult = groupCountForCult[i]; dominantGroupForCult = i; }
                }
                switch (dominantGroupForCult)
                {
                    case 0: mult += 0.05f; break;
                    case 1: mult += 0.10f; break;
                    case 2: mult += 0.15f; break;
                    case 3: mult += 0.05f; break;
                    case 4: mult += 0.00f; break;
                    case 5: mult += 0.20f; break;
                    case 6: mult += 0.10f; break;
                    case 7: mult -= 0.10f; break;
                }
            }

            if (actor.hasTrait(V_BERSERKER)) mult -= 0.10f;


            try
            {
                var eraEffect = Realm.RealmJudge.GetCurrentEraEffect();
                if (eraEffect != null)
                {
                    mult += eraEffect.CultivationBonus;
                }
            }
            catch (System.Exception dsEx) { Code.Core.DSDebug.Verbose("[GeneCultivation] GetCultivationSpeedMultiplier 异常: " + dsEx.Message); }

            var unlockedElements = CultivationData.GetUnlockedElements(actor);
            if (unlockedElements != null)
            {
                int elemCount = unlockedElements.Count;
                if (elemCount <= 2) mult += 0.30f;
                else if (elemCount <= 5) mult += 0.15f;
            }

            return Mathf.Max(0.1f, mult);
        }




        public static float GetLifespanBonus(int tier)
        {
            if (tier < 1) return 0f;

            float[] lifespanBonus = {
                0,
                5,
                10,
                20,
                50,
                100,
                200,
                500,
                1000,
                2000,
                5000,
                10000,
                -1,
                -1,
            };

            if (tier >= 12) return -1f;
            return lifespanBonus[tier];
        }

        public static void ApplyLifespanBonus(Actor actor, int tier)
        {
            if (actor == null || tier < 1) return;
            if (tier >= 12) return;

            float bonusYears = GetLifespanBonus(tier);
            if (bonusYears <= 0f) return;

            try
            {
                float after;
                if (Code.Data.SimObjectAccess.TryAddStat(actor, "lifespan", bonusYears, out after))
                {
                    DSDebug.Verbose("[GeneCultivation] " + actor.getName() + " 寿命上限 +" + bonusYears.ToString("F0") + "年（现为 " + after.ToString("F0") + " 年）");
                }
                else
                {
                    DSDebug.Warning("[GeneCultivation] " + actor.getName() + " 寿命上限写入失败（stats 不可访问）");
                }
            }
            catch (System.Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 应用寿命加成失败: " + e.Message);
            }
        }


    }
}





