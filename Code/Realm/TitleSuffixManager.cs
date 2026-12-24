
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.UI;

namespace Code.Realm
{
    public static partial class TitleSuffixManager
    {
        private const string ELEMENT_TITLE_KEY = "ds_element_title";
    private const string REALM_LABEL_KEY = "ds_realm_label";
    private const string ELEMENT_TITLE_SEED_KEY = "ds_element_title_seed";

        public const int TITLE_UNLOCK_TIER = 8;

        private static readonly string[] _titleSuffixPool = new[]
        {
            "宗师", "尊者", "大能", "行者", "掌控者", "超能者", "先驱者", "引路人", "守夜人", "百晓生", "弄潮儿", "独行侠", "先知", "传人", "奇人", "神", "仙", "圣", "王", "皇", "帝", "尊", "灵", "魔", "侠", "手", "眼", "心", "魂", "祖",
            "怪客", "逸士", "散人", "狂徒", "醉客", "痴人", "隐士", "游侠", "浪子", "狂生",
            "卷王", "打工人", "干饭人", "社恐", "欧皇", "非酋", "肝帝", "狗托", "锦鲤", "显眼包"
        };

        private static readonly string[] _titleSuffixPoolEn = new[]
        {
            "Grandmaster", "Sage", "Powerhouse", "Walker", "Controller", "Awakened", "Pioneer", "Guide", "Nightwatch", "Knower", "Riser", "LoneWolf", "Seer", "Heir", "Prodigy", "God", "Immortal", "Saint", "King", "Emperor", "Sovereign", "Venerable", "Spirit", "Demon", "Hero", "Hand", "Eye", "Heart", "Soul", "Ancestor",
            "Oddity", "Hermit", "Wanderer", "Madman", "Drunkard", "Fool", "Recluse", "Ranger", "Rogue", "Zealot",
            "Hustler", "Worker", "Foodie", "Introvert", "LuckyDevil", "Unlucky", "Grinder", "Whale", "Charm", "AttentionSeeker"
        };
        private static readonly Dictionary<string, string[]> _elementStemMap = new Dictionary<string, string[]>
        {
            {"gene_ess_fire_2", new[]{"烈焰", "焚天", "炽炎", "赤焰", "燎原", "炎"}},
            {"gene_ess_water_2", new[]{"沧澜", "潮汐", "深流", "碧涛", "润泽", "水"}},
            {"gene_ess_wind_2", new[]{"疾风", "旋风", "长风", "缥缈", "御风", "风"}},
            {"gene_ess_thunder_2", new[]{"雷霆", "雷鸣", "紫电", "轰雷", "霹雳", "雷"}},
            {"gene_ess_frost_2", new[]{"寒霜", "冰封", "凛冬", "霜刃", "极寒", "冰"}},
            {"gene_ess_earth_2", new[]{"岩壁", "大地", "磐石", "厚重", "山岳", "土"}},
            {"gene_ess_wood_2", new[]{"藤蔓", "生发", "新绿", "缠绕", "林海", "木"}},
            {"gene_ess_light_2", new[]{"圣光", "辉耀", "晨星", "净世", "极昼", "光"}},
            {"gene_ess_shadow_2", new[]{"暗影", "幽冥", "蚀夜", "黑幕", "深渊", "暗"}},
            {"gene_ess_metal_2", new[]{"锋刃", "铁律", "剑心", "锻造", "锐金", "金"}},
            {"gene_ess_nature_2", new[]{"生机", "荒野", "森罗", "繁茂", "万物", "自然"}},
            {"gene_ess_psychic_2", new[]{"心念", "意念", "灵台", "神识", "冥想", "精神"}},
            {"gene_ess_spacetime_2", new[]{"时隙", "虚隙", "纬度", "瞬界", "流转", "时空"}},
            {"gene_ess_life_2", new[]{"焕生", "血肉", "萌发", "长生", "涌泉", "生命"}},
            {"gene_ess_death_2", new[]{"凋亡", "冥途", "枯朽", "终焉", "骸骨", "死亡"}},
            {"gene_ess_celestial_2", new[]{"星辰", "星轨", "银河", "天穹", "陨曜", "星辰"}},
            {"gene_ess_blood_2", new[]{"血裔", "绯月", "嗜血", "赤脉", "血契", "血族"}},
            {"gene_ess_myth_2", new[]{"神话", "传说", "神谕", "史诗", "远古", "神话"}},
            {"gene_ess_beast_2", new[]{"兽性", "狂野", "獠牙", "兽魂", "兽群", "兽化"}},
            {"gene_ess_fate_2", new[]{"命途", "宿命", "因果", "织命", "天机", "命运"}},
            {"gene_ess_summon_2", new[]{"召唤", "通灵", "唤灵", "法阵", "契约", "召唤"}},
            {"gene_ess_fortify_2", new[]{"强化", "坚壁", "铁躯", "铸体", "固守", "强化"}},
            {"gene_ess_poison_2", new[]{"毒瘴", "腐毒", "蛊毒", "蚀骨", "瘴气", "毒"}},
            {"gene_ess_sand_2", new[]{"流沙", "砾石", "尘暴", "荒砂", "沉沙", "砂"}},
            {"gene_ess_crystal_2", new[]{"棱晶", "晶芒", "碎晶", "琉璃", "晶簇", "晶"}},
            {"gene_ess_illusion_2", new[]{"幻影", "蜃楼", "残影", "迷障", "虚像", "幻"}},
            {"gene_ess_sound_2", new[]{"音波", "震鸣", "啸声", "回响", "颤音", "音"}},
            {"gene_super_source", new[]{"本源", "超能", "根源", "源初", "α", "本源"}},
        };

        private static readonly Dictionary<string, string[]> _elementStemMapEn = new Dictionary<string, string[]>
        {
            {"gene_ess_fire_2", new[]{"Fire", "Flame", "Blaze", "Pyre", "Ember", "Cinder"}},
            {"gene_ess_water_2", new[]{"Tide", "Flow", "Surge", "Ripple", "Deep", "Aqua"}},
            {"gene_ess_wind_2", new[]{"Gale", "Cyclone", "Zephyr", "Wisp", "Drift", "Wind"}},
            {"gene_ess_thunder_2", new[]{"Thunder", "Bolt", "Storm", "Shock", "Arc", "Volt"}},
            {"gene_ess_frost_2", new[]{"Frost", "Ice", "Glacier", "Chill", "Rime", "Hail"}},
            {"gene_ess_earth_2", new[]{"Earth", "Rock", "Mountain", "Bedrock", "Terra", "Stone"}},
            {"gene_ess_wood_2", new[]{"Wood", "Vine", "Grove", "Thorn", "Bloom", "Root"}},
            {"gene_ess_light_2", new[]{"Light", "Radiance", "Dawn", "Halo", "Lumen", "Glow"}},
            {"gene_ess_shadow_2", new[]{"Shadow", "Umbral", "Night", "Void", "Gloom", "Dusk"}},
            {"gene_ess_metal_2", new[]{"Blade", "Iron", "Edge", "Forge", "Steel", "Lance"}},
            {"gene_ess_nature_2", new[]{"Nature", "Wild", "Verdant", "Gaia", "Bloom", "Root"}},
            {"gene_ess_psychic_2", new[]{"Psychic", "Mind", "Psyche", "Telepath", "Astral", "Thought"}},
            {"gene_ess_spacetime_2", new[]{"Chrono", "Temporal", "Rift", "Warp", "Continuum", "Aeon"}},
            {"gene_ess_life_2", new[]{"Life", "Vital", "Bloom", "Renew", "Pulse", "Sprout"}},
            {"gene_ess_death_2", new[]{"Death", "Mortal", "Doom", "Requiem", "Decay", "Bone"}},
            {"gene_ess_celestial_2", new[]{"Star", "Comet", "Nebula", "Cosmos", "Zenith", "Orbit"}},
            {"gene_ess_blood_2", new[]{"Blood", "Crimson", "Sanguine", "Vein", "Pact", "Scarlet"}},
            {"gene_ess_myth_2", new[]{"Myth", "Legend", "Oracle", "Epic", "Ancient", "Fable"}},
            {"gene_ess_beast_2", new[]{"Beast", "Feral", "Fang", "Primal", "Pack", "Howl"}},
            {"gene_ess_fate_2", new[]{"Fate", "Doom", "Thread", "Karma", "Fortune", "Loom"}},
            {"gene_ess_summon_2", new[]{"Summon", "Conjure", "Spirit", "Circle", "Bond", "Call"}},
            {"gene_ess_fortify_2", new[]{"Fortify", "Bulwark", "Steelform", "Barrier", "Guard", "Temper"}},
            {"gene_ess_poison_2", new[]{"Poison", "Venom", "Toxin", "Blight", "Virulent", "Venom"}},
            {"gene_ess_sand_2", new[]{"Sand", "Dune", "Grit", "Quicksand", "Dust", "Sand"}},
            {"gene_ess_crystal_2", new[]{"Crystal", "Prism", "Shard", "Lattice", "Gem", "Crystal"}},
            {"gene_ess_illusion_2", new[]{"Illusion", "Mirage", "Phantom", "Delusion", "Echo", "Illusion"}},
            {"gene_ess_sound_2", new[]{"Sound", "Resonance", "Wave", "Echo", "Chord", "Tone"}},
            {"gene_super_source", new[]{"Source", "Origin", "Alpha", "Prime", "Genesis", "Wellspring"}},
        };
        private const string SECT_TITLE_KEY = "ds_sect_title";
        private const string SECT_TITLE_SECT_KEY = "ds_sect_title_sect";
        private const string BASE_NAME_KEY = "ds_base_name";

        private const string RANK_KING_KEY = "ds_rank_king_tier";


        public static void UpdateTitleSuffix(Actor actor)
        {
            if (actor == null) return;
            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) return;
                GetElementTitle(actor);
                InvalidateDisplayName(actor);
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("TitleSuffix", e); }
        }

        private static readonly int[] RANK_KING_TIERS = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };

        public static void OnAnnualTick()
        {
            try
            {
                var field = typeof(Code.Core.AnnualTickManager).GetField("_activeCultivatorIds",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                var activeIds = field != null ? (field.GetValue(null) as List<long>) ?? new List<long>() : new List<long>();

                Dictionary<int, long> kingByTier = new Dictionary<int, long>();
                Dictionary<int, float> powerByTier = new Dictionary<int, float>();

                foreach (long id in activeIds)
                {
                    Actor actor = SystemManagerExtensions.FindActorById(id);
                    if (actor == null) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier < 1 || tier > 11) continue;
                    float power = Code.Combat.CombatPowerCalculator.Calculate(actor);

                    if (!powerByTier.ContainsKey(tier) || power > powerByTier[tier])
                    {
                        powerByTier[tier] = power;
                        kingByTier[tier] = id;
                    }
                }

                foreach (long id in activeIds)
                {
                    Actor actor = SystemManagerExtensions.FindActorById(id);
                    if (actor == null) continue;
                    var data = ActorDataAccessor.GetData(actor);
                    if (data == null || data.custom_data_string == null) continue;
                    string _rankProbe;
            if (data.custom_data_string.TryGetValue(RANK_KING_KEY, out _rankProbe))
                    {
                        bool isKing = false;
                        foreach (var kv in kingByTier)
                        {
                            if (kv.Value == id) { isKing = true; break; }
                        }
                        if (!isKing)
                        {
                            data.custom_data_string.Remove(RANK_KING_KEY);
                        }
                    }
                }

                foreach (var kv in kingByTier)
                {
                    Actor actor = SystemManagerExtensions.FindActorById(kv.Value);
                    if (actor == null) continue;
                    var data = ActorDataAccessor.GetData(actor);
                    if (data == null) continue;
                    data.custom_data_string[RANK_KING_KEY] = kv.Key.ToString();
                }

                DSDebug.Verbose($"[RankKing] 年度结算完成，{kingByTier.Count} 个阶位之王已更新");
                InvalidateAllDisplayNames();
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("TitleSuffix", e); }
        }

        public static string GetRankKingTitle(Actor actor)
        {
            if (actor == null) return "";
            try
            {
                var data = ActorDataAccessor.GetData(actor);
                if (data == null || data.custom_data_string == null) return "";
                string tierStr;
                if (!data.custom_data_string.TryGetValue(RANK_KING_KEY, out tierStr) || string.IsNullOrEmpty(tierStr))
                    return "";
                int tier;
                if (!int.TryParse(tierStr, out tier)) return "";
                if (tier < 1 || tier > 11) return "";

                string tierName = UILocalization.GetTierName(tier);
                bool en = UILocalization.IsEnglishUI;
                return en ? $"{tierName} King" : $"{tierName}之王";
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return ""; }
        }

        public static string GetDisplayTitle(Actor actor)
        {
            if (actor == null) return "";
            try
            {
                string baseTitle;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier >= 13)
                {
                    string divineName = Code.Realm.RealmMechanics.GetLocalizedDivineName(actor);
                    if (!string.IsNullOrEmpty(divineName)) baseTitle = divineName;
                    else baseTitle = GetElementTitle(actor);
                }
                else
                {
                    baseTitle = GetElementTitle(actor);
                }

                string rankKing = GetRankKingTitle(actor);
                if (!string.IsNullOrEmpty(rankKing))
                {
                    bool en = UILocalization.IsEnglishUI;
                    string sep = en ? " · " : "·";
                    return string.IsNullOrEmpty(baseTitle) ? rankKing : $"{rankKing}{sep}{baseTitle}";
                }

                return baseTitle;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return GetElementTitle(actor); }
        }

    public static string GetStoredRealmLabel(Actor actor)
    {
        try
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return "";
                string raw;
                int tier = CultivationData.GetRealmTier(actor);
                if (data.custom_data_string.TryGetValue(REALM_LABEL_KEY, out raw) && !string.IsNullOrEmpty(raw))
                {
                    int parsed;
                    if (int.TryParse(raw, out parsed) && parsed >= 1 && parsed <= 13)
                        return UILocalization.GetTierName(parsed) ?? "";
                    for (int t = 1; t <= 13; t++)
                    {
                        if (UILocalization.GetTierName(t) == raw) return raw;
                    }
                    data.custom_data_string[REALM_LABEL_KEY] = tier > 0 ? tier.ToString() : "";
                }
                if (tier <= 0) return "";
                data.custom_data_string[REALM_LABEL_KEY] = tier.ToString();
                return UILocalization.GetTierName(tier) ?? "";
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return ""; }
        }


    public static void StoreRealmLabel(Actor actor, int tier)
    {
        try
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            data.custom_data_string[REALM_LABEL_KEY] = tier <= 0 ? "" : tier.ToString();
        }
        catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); }
    }
        private static readonly Dictionary<Actor, string> _displayNameCache = new Dictionary<Actor, string>();
        private const int DisplayNameCacheMax = 4096;
        private static string _displayCacheLang;
        private static bool _displayCacheTitleOn;
        private static bool _displayCacheFresh;

        public static void InvalidateDisplayName(Actor actor)
        {
            if (actor == null) return;
            Code.Core.Safe.Run("TitleSuffix", () => { _displayNameCache.Remove(actor); });
        }

        public static void InvalidateAllDisplayNames()
        {
            _displayCacheFresh = false;
        }

        private static bool TryGetCachedDisplayName(Actor actor, out string cached)
        {
            UILocalization.EnsureSynced();
            cached = null;
            if (!_displayCacheFresh
                || _displayCacheLang != UILocalization.CurrentLanguage
                || _displayCacheTitleOn != Code.Core.GeneCultivationConfig.EnableTitleSuffix)
            {
                _displayNameCache.Clear();
                _displayCacheLang = UILocalization.CurrentLanguage;
                _displayCacheTitleOn = Code.Core.GeneCultivationConfig.EnableTitleSuffix;
                _displayCacheFresh = true;
            }
            return _displayNameCache.TryGetValue(actor, out cached);
        }

        private static void StoreDisplayName(Actor actor, string name)
        {
            if (actor == null) return;
            if (_displayNameCache.Count >= DisplayNameCacheMax) _displayNameCache.Clear();
            _displayNameCache[actor] = name;
        }

        public static string GetDisplayName(Actor actor)
        {
            if (actor == null) return "";
            string cached;
            if (TryGetCachedDisplayName(actor, out cached)) return cached;
            string computed = ComputeDisplayName(actor);
            StoreDisplayName(actor, computed);
            return computed;
        }

        private static string ComputeDisplayName(Actor actor)
        {
            if (actor == null) return "";
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return "";
            try
            {
                string baseName = StripOurDecorations(data.name, actor);
                if (string.IsNullOrEmpty(baseName)) baseName = data.name;

                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) return baseName;

                string geneTitle = Code.Core.GeneCultivationConfig.EnableTitleSuffix ? GetDisplayTitle(actor) : "";
                string realmSuffix = Code.Core.GeneCultivationConfig.EnableTitleSuffix ? GetRealmSuffix(tier) : "";

                string result = baseName;
                bool titleAlreadyInName = !string.IsNullOrEmpty(geneTitle) &&
                    (baseName == geneTitle || baseName.StartsWith(geneTitle + " - ", StringComparison.Ordinal));
                if (!string.IsNullOrEmpty(geneTitle) && !titleAlreadyInName) result = geneTitle + " - " + result;
                if (!string.IsNullOrEmpty(realmSuffix)) result = result + "-" + realmSuffix;
                return result;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return data.name; }
        }

        public static string GetRealmSuffix(int tier)
        {
            return UILocalization.GetTierName(tier);
        }

        private static bool HasElementTitleUnlocked(Actor actor)
        {
            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                return tier >= TITLE_UNLOCK_TIER;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return false; }
        }

    private static string RenderTitleFromSeed(string pSeed)
    {
        try
        {
            if (string.IsNullOrEmpty(pSeed)) return null;
            string[] parts = pSeed.Split('|');
            if (parts.Length < 3) return null;
            string geneId = parts[0];
            int stemIdx, sufIdx;
            if (!int.TryParse(parts[1], out stemIdx) || !int.TryParse(parts[2], out sufIdx)) return null;

            bool en = UILocalization.IsEnglishUI;
            var stemMap = en ? _elementStemMapEn : _elementStemMap;
            string[] stems;
            if (!stemMap.TryGetValue(geneId, out stems) || stems == null || stems.Length == 0)
            {
                var info = ElementDef.GetById(geneId);
                if (info == null) return null;
                stems = new[] { en ? info.NameEn : info.NameZh };
            }
            var suffixPool = en ? _titleSuffixPoolEn : _titleSuffixPool;
            if (stems.Length == 0 || suffixPool.Length == 0) return null;
            return stems[stemIdx % stems.Length] + suffixPool[sufIdx % suffixPool.Length];
        }
        catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return null; }
    }
    public static string GetElementTitle(Actor actor)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return "";
            try
            {
                if (!HasElementTitleUnlocked(actor)) return "";

                bool en = UILocalization.IsEnglishUI;
                string titleCached;
                if (ActorDataAccessor.GetData(actor).custom_data_string != null &&
                    ActorDataAccessor.GetData(actor).custom_data_string.TryGetValue(ELEMENT_TITLE_KEY, out titleCached) &&
                    !string.IsNullOrEmpty(titleCached))
                {
                    string titleSeed;
                    if (ActorDataAccessor.GetData(actor).custom_data_string.TryGetValue(ELEMENT_TITLE_SEED_KEY, out titleSeed))
                    {
                        string rerendered = RenderTitleFromSeed(titleSeed);
                        if (!string.IsNullOrEmpty(rerendered)) return rerendered;
                    }
                    if (!en) return titleCached;
                }
                if (!HasElementTitleUnlocked(actor)) return "";

                var unlockedForTitle = CultivationData.GetUnlockedElements(actor);
                if (unlockedForTitle == null || unlockedForTitle.Count == 0)
                {
                    return "";
                }

                int[] groupCountForTitle = new int[8];
                foreach (string eid in unlockedForTitle)
                {
                    var elem = ElementDef.GetById(eid);
                    if (elem != null) groupCountForTitle[elem.Group]++;
                }
                int dominantGroupForTitle = 0, maxCountForTitle = 0;
                for (int i = 0; i < 8; i++)
                {
                    if (groupCountForTitle[i] > maxCountForTitle) { maxCountForTitle = groupCountForTitle[i]; dominantGroupForTitle = i; }
                }

                var pool = new List<string>();
                foreach (string eid in unlockedForTitle)
                {
                    var elem = ElementDef.GetById(eid);
                    if (elem != null && elem.Group == dominantGroupForTitle) pool.Add(eid);
                }
                if (pool.Count == 0) pool.AddRange(unlockedForTitle);

                string chosenId = pool[UnityEngine.Random.Range(0, pool.Count)];

                var stemMap = en ? _elementStemMapEn : _elementStemMap;
                string[] stems;
                string stemKey = NormalizeGeneIdForStem(chosenId);
                if (!stemMap.TryGetValue(stemKey, out stems) || stems == null || stems.Length == 0)
                {
                    var info = ElementDef.GetById(chosenId);
                    if (info == null) return "";
                    stems = new[] { en ? info.NameEn : info.NameZh };
                }

                var suffixPool = en ? _titleSuffixPoolEn : _titleSuffixPool;
                int stemIdx = UnityEngine.Random.Range(0, stems.Length);
                int sufIdx = UnityEngine.Random.Range(0, suffixPool.Length);
                string title = stems[stemIdx] + suffixPool[sufIdx];
                Code.Core.Safe.Run("TitleSuffix", () => { ActorDataAccessor.GetData(actor).custom_data_string[ELEMENT_TITLE_SEED_KEY] = chosenId + "|" + stemIdx + "|" + sufIdx; });
                SetElementTitle(actor, title);
                return title;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); return ""; }
        }

    }

    [HarmonyPatch]
    public static class TitleSuffixPatch
    {
        [ThreadStatic]
        private static bool _updating;

        [HarmonyPostfix, HarmonyPatch(typeof(Actor), nameof(Actor.getName)), HarmonyPriority(Priority.Last)]
        static void GetNamePostfix(Actor __instance, ref string __result)
        {
            if (_updating) return;
            if (__instance == null) return;
            if (ActorDataAccessor.GetData(__instance) == null) return;

            _updating = true;
            try
            {
                __result = TitleSuffixManager.GetDisplayName(__instance);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); }
            finally { _updating = false; }
        }

        [HarmonyPrefix, HarmonyPatch(typeof(NanoObject), nameof(NanoObject.setName))]
        static bool SetNamePrefix(NanoObject __instance, ref string pName)
        {
            if (_updating) return true;
            if (string.IsNullOrEmpty(pName)) return true;

            _updating = true;
            try
            {
                pName = (__instance is Actor asActor)
                    ? TitleSuffixManager.StripOurDecorations(pName, asActor)
                    : TitleSuffixManager.StripOurDecorations(pName);
                if (__instance is Actor namedActor) TitleSuffixManager.InvalidateDisplayName(namedActor);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("TitleSuffix", __safeEx); }
            finally { _updating = false; }
            return true;
        }
    }
}







