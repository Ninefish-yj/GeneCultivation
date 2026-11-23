// ============================================================

using System;
using UnityEngine;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;

namespace Code.Realm
{
    /// <summary>
    /// 境界特色机制管理器
    /// 每个境界都有独特的机制，在年度Tick和战斗中生效
    /// </summary>
    public static partial class RealmFeatures
    {
        private static bool _initialized = false;

        // ============================================================
        //  v0.47.0：境界被动"全图扫描"限流
        //
        //  问题：2 阶基因感知 / 9 阶本源汲取 / 12 阶奇点引力都会遍历全图存活单位，而它们挂在
        //        「每单位每年」的结算里 → 成本 O(N × 该阶人数)。人口上千时单次结算就是上百万次
        //        Distance + GetRealmTier，高倍速下叠加成立即卡死。
        //
        //  做法：给每个被动加一个"真实时间"限流（同类扫描最多每 N 秒一次）。
        //        正常速度下年度结算本就间隔很久，观感无变化；高倍速下把 O(N²) 压成 O(N)/N秒。
        // ============================================================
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

        /// <summary>初始化境界特色机制</summary>
        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            DSDebug.Verbose("境界特色机制初始化完成");
        }

        // ============================================================
        //  境界特色机制描述（用于UI显示）
        // ============================================================

        /// <summary>获取境界特色机制描述（中文）</summary>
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

        /// <summary>获取境界特色机制描述（英文）</summary>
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
                // v0.59.28：case 10/11 原文案与实装互换（使徒级=独立种族+翻倍+空间感知；登神级=失控消解+御空+化身+创教），与 Locales/en.json 对齐
                case 10: return "Apostle: becomes an independent species with a perfect-life constitution, all gene effects doubled, spatial perception breaks dimensional limits (senses every ability user on the map)";
                case 11: return "Ascension: turbulence auto-dissipates (-5/year), flies the skies permanently, can condense a gene avatar for remote combat, may found a religion";
                case 12: return "Ascension Realm: Corruption stops growing, immortal body, personal dimensional space projection activated, element combos nearly infinite possibilities";
                case 13: return "True God: Solidifies eternal dimensional space, wields complete element origin, can birth divine subordinate beings, exists across save files";
                default: return "Mortal: No ability powers";
            }
        }

        /// <summary>获取当前语言的境界特色机制描述</summary>
        public static string GetRealmFeatureDescription(int tier)
        {
            return UILocalization.CurrentLanguage == "en" ? GetRealmFeatureDescriptionEn(tier) : GetRealmFeatureDescriptionZh(tier);
        }

        // ============================================================
        //  年度Tick境界特色效果
        // ============================================================

        /// <summary>
        /// 应用年度Tick境界特色效果
        /// 在年度结算时调用，每个境界有独特的年度效果
        /// 设计：每阶在保留基础数值被动的同时，叠加独特机制被动
        /// </summary>
        public static void ApplyAnnualRealmFeatures(Actor actor)
        {
            if (actor == null || !actor.isAlive()) return;

            int tier = CultivationData.GetRealmTier(actor);
            if (tier <= 0) return;

            // v0.47.85：年度兜底——11阶以上确保宗教存在（覆盖回归池召唤/读档恢复/旧存档/跳阶等未走 case 11 的情况）
            if (tier >= 11)
            {
                try { VanillaIntegration.TryCreateReligion(actor); }
                catch (System.Exception dsEx) { DSDebug.Verbose("[创教] 年度兜底异常: " + dsEx.Message); }
            }

            try
            {
                ApplyRealmFeaturesForTier(actor, tier);
            }
            catch (Exception e)
            {
                DSDebug.Warning($"ApplyAnnualRealmFeatures异常: {actor.getName()}, {e.Message}");
            }
        }

        /// <summary>补全到目标阶位：从1阶依次执行到targetTier（突破跳阶时调用，补全中间所有阶位机制）</summary>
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
                    {
                        DSDebug.Warning($"ApplyAllRealmFeaturesUpTo {t}阶异常: {actor.getName()}, {inner.Message}");
                    }
                }
            }
            catch (Exception e)
            {
                DSDebug.Warning($"ApplyAllRealmFeaturesUpTo异常: {actor.getName()}, {e.Message}");
            }
        }

    }
}
