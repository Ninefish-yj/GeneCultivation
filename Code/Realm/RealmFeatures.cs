
using System;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;

namespace Code.Realm
{
    public static partial class RealmFeatures
    {
        private static bool _initialized = false;

        private static float _lastPerceptionScan = -999f;
        private static float _lastOriginDrainScan = -999f;
        private static float _lastSingularityScan = -999f;

        private static bool TryEnterNearbyScan(ref float lastTime, float intervalSec)
        {
            float now = Time.realtimeSinceStartup;
            if (now - lastTime < intervalSec) return false;
            lastTime = now;
            return true;
        }

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            DSDebug.Verbose("境界特色机制初始化完成");
        }


        public static string GetRealmFeatureDescriptionZh(int tier)
        {
            switch (tier)
            {
                case 1: return UILocalization.Get("feature_tier_1");
                case 2: return UILocalization.Get("feature_tier_2");
                case 3: return UILocalization.Get("feature_tier_3");
                case 4: return UILocalization.Get("feature_tier_4");
                case 5: return UILocalization.Get("feature_tier_5");
                case 6: return UILocalization.Get("feature_tier_6");
                case 7: return UILocalization.Get("feature_tier_7");
                case 8: return UILocalization.Get("feature_tier_8");
                case 9: return UILocalization.Get("feature_tier_9");
                case 10: return UILocalization.Get("feature_tier_10");
                case 11: return UILocalization.Get("feature_tier_11");
                case 12: return UILocalization.Get("feature_tier_12");
                case 13: return UILocalization.Get("feature_tier_13");
                default: return UILocalization.Get("feature_mortal");
            }
        }

        public static string GetRealmFeatureDescriptionEn(int tier)
        {
            switch (tier)
            {
                case 1: return "Gene Awakening: Ability gene first unlocked, can faintly sense and guide ability energy, randomly gains first base element";
                case 2: return "Element Resonance: Ability energy forms inner cycle auto-regeneration, can unlock more base elements, elements start producing weak combo effects";
                case 3: return "Body Tempering: Ability energy tempers body, ability cost reduced by 20%, body resistance increased, can unlock matter/life elements";
                case 4: return "Gene Transformation: Gene deep optimization, immune to disease and poison, lifespan greatly extended, element combo effects enhanced";
                case 5: return "Element Control: Fine control of ability energy, corruption growth halved, can unlock 3+ elements for stable combos [Element System Start]";
                case 6: return "Element Domain: Opens exclusive element domain, element combo effects boosted by 30% within range, suppresses enemies [Combat Watershed]";
                case 7: return "Element Materialization: Immune to low-level mental disturbance, element combos can condense into physical form for attack, can unlock mind/information elements";
                case 8: return "Origin Touch: Touches element origin level, attacks deal origin damage, element combos produce qualitative effects [Element Origin Awakening]";
                case 9: return "Origin Return: Returns to element origin, ability cost secondarily reduced, energy regeneration accelerated, can unlock ultimate elements";
                case 10: return "Apostle: becomes an independent species with a perfect-life constitution, all gene effects doubled, spatial perception breaks dimensional limits (senses every ability user on the map)";
                case 11: return "Ascension: turbulence auto-dissipates (-5/year), flies the skies permanently, can condense a gene avatar for remote combat, may found a religion; pries open a personal Dimensional Embryo in the interlayer of the Prime Dimension (tiny, unseen, self-only, pays upkeep)";
                case 12: return "Ascension Realm: Corruption stops growing, immortal body, element combos nearly infinite possibilities; the embryo grows into a Dimensional Projection visible to the prime world, may host Tier-11+ residents, and faces tides, rifts and void invasions";
                case 13: return "True God: wields complete element origin, can birth divine subordinate beings, exists across save files; the projection solidifies into a Micro-World that hosts residents long-term, births energy lifeforms, resists void incursions, and can be inherited by a Tier-13 resident";
                default: return "Mortal: No ability powers";
            }
        }

        public static string GetRealmFeatureDescription(int tier)
        {
            return UILocalization.IsEnglishUI ? GetRealmFeatureDescriptionEn(tier) : GetRealmFeatureDescriptionZh(tier);
        }


        public static void ApplyAnnualRealmFeatures(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            int tier = CultivationData.GetRealmTier(actor);
            if (tier <= 0) return;

            if (tier >= 11)
            {
                try { VanillaIntegration.TryCreateReligion(actor); }
                catch (System.Exception dsEx) { Code.Core.Safe.Report("RealmFeatures", dsEx); }
            }

            try
            {
                ApplyRealmFeaturesForTier(actor, tier);
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmFeatures", e); }
        }

        public static void ApplyAllRealmFeaturesUpTo(Actor actor, int targetTier)
        {
            if (actor == null || !actor.isAlive()) return;
            if (targetTier <= 0) return;

            try
            {
                for (int t = 1; t <= targetTier; t++)
                {
                    try
                    {
                        ApplyRealmFeaturesForTier(actor, t);
                    }
                    catch (Exception inner)
                    { Code.Core.Safe.Report("RealmFeatures", inner); }
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmFeatures", e); }
        }

    }
}
