// ============================================================

using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.UI;

namespace Code.Realm
{
    /// <summary>
    /// 称号和境界后缀管理器
    /// 自动更新超能者的名称，添加称号和境界后缀
    /// </summary>
    public static class TitleSuffixManager
    {
        // ============================================================
        //  基因称号词库（48基因 × 6词：掌握基因后随机取一个，终身缓存）
        //  v0.26.27：词干表按 35 原素基因重建（旧 56 基因 id 已全部作废，称号曾整体失效）
        // ============================================================
        private const string ELEMENT_TITLE_KEY = "ds_element_title";
    // v0.28.50：境界标签像称号一样"存起来"（存档里只存本名 + 标签字段，展示时再拼）
    private const string REALM_LABEL_KEY = "ds_realm_label";
    // v0.28.51：称号存"种子"（基因 id|词干下标|后缀下标），文字按语言实时渲染
    private const string ELEMENT_TITLE_SEED_KEY = "ds_element_title_seed";

        // 前缀称号（基因称号）解锁门槛：高境界（8阶起）
        public const int TITLE_UNLOCK_TIER = 8;

        /// <summary>称号后缀池：词干 × 后缀组合（中文 50 种 / 英文 50 种）。严肃史诗为主，掺古典狂狷 + 现代网络梗调剂。</summary>
        private static readonly string[] _titleSuffixPool = new[]
        {
            "宗师", "尊者", "大能", "行者", "掌控者", "超能者", "先驱者", "引路人", "守夜人", "百晓生", "弄潮儿", "独行侠", "先知", "传人", "奇人", "神", "仙", "圣", "王", "皇", "帝", "尊", "灵", "魔", "侠", "手", "眼", "心", "魂", "祖",
            // v0.33.5：古典狂狷之士
            "怪客", "逸士", "散人", "狂徒", "醉客", "痴人", "隐士", "游侠", "浪子", "狂生",
            // v0.33.7：现代网络梗外号（奇奇怪怪，调剂用）
            "卷王", "打工人", "干饭人", "社恐", "欧皇", "非酋", "肝帝", "狗托", "锦鲤", "显眼包"
        };

        private static readonly string[] _titleSuffixPoolEn = new[]
        {
            "Grandmaster", "Sage", "Powerhouse", "Walker", "Controller", "Awakened", "Pioneer", "Guide", "Nightwatch", "Knower", "Riser", "LoneWolf", "Seer", "Heir", "Prodigy", "God", "Immortal", "Saint", "King", "Emperor", "Sovereign", "Venerable", "Spirit", "Demon", "Hero", "Hand", "Eye", "Heart", "Soul", "Ancestor",
            // v0.33.5: eccentric wanderers
            "Oddity", "Hermit", "Wanderer", "Madman", "Drunkard", "Fool", "Recluse", "Ranger", "Rogue", "Zealot",
            // v0.33.7: modern internet memes
            "Hustler", "Worker", "Foodie", "Introvert", "LuckyDevil", "Unlucky", "Grinder", "Whale", "Charm", "AttentionSeeker"
        };
        // v0.26.27：称号词干表按现役 35 原素基因重建（本质 22 + 本源 1 + 机制 12）。
        // 旧表是 56 基因时代的 id（gene_muscle_growth 等），v0.26.0 后 GetById 一律返回 null，
        // 于是 GetElementTitle 永远取不到词 → 称号系统整体失效。现在 id 与 ElementDef 一一对应。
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
            {"gene_super_source", new[]{"本源", "超能", "根源", "源初", "α", "本源"}},
            {"gene_mech_strike_2", new[]{"疾刃", "连击", "破军", "裂空", "斩击", "击"}},
            {"gene_mech_chain_2", new[]{"扩散", "连锁", "涟漪", "波及", "涌动", "溅"}},
            {"gene_mech_burn_2", new[]{"灼烧", "燃烬", "焚身", "烈灼", "焦痕", "灼"}},
            {"gene_mech_erode_2", new[]{"腐蚀", "侵蚀", "溃烂", "消解", "锈蚀", "蚀"}},
            {"gene_mech_control_2", new[]{"束缚", "定身", "锁链", "禁锢", "滞缓", "控"}},
            {"gene_mech_guard_2", new[]{"御守", "壁垒", "铁壁", "护盾", "坚守", "御"}},
            {"gene_mech_evade_2", new[]{"闪避", "残影", "疾影", "踏虚", "游走", "避"}},
            {"gene_mech_heal_2", new[]{"治愈", "回春", "再生", "润养", "愈光", "愈"}},
            {"gene_mech_reflect_2", new[]{"反弹", "镜面", "映照", "逆流", "归返", "反"}},
            {"gene_mech_drain_2", new[]{"摄取", "汲取", "虹吸", "掠夺", "吞噬", "摄"}},
            {"gene_mech_summon_2", new[]{"召来", "役灵", "唤魂", "驱使", "召唤", "召"}},
            {"gene_mech_domain_2", new[]{"领域", "结界", "疆域", "场域", "疆界", "域"}},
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
            {"gene_super_source", new[]{"Source", "Origin", "Alpha", "Prime", "Genesis", "Wellspring"}},
            {"gene_mech_strike_2", new[]{"Strike", "Slash", "Cleave", "Rive", "Cut", "Lance"}},
            {"gene_mech_chain_2", new[]{"Splash", "Chain", "Ripple", "Spread", "Surge", "Pulse"}},
            {"gene_mech_burn_2", new[]{"Burn", "Scorch", "Ember", "Char", "Flare", "Sear"}},
            {"gene_mech_erode_2", new[]{"Erode", "Corrode", "Rot", "Rust", "Decay", "Wither"}},
            {"gene_mech_control_2", new[]{"Bind", "Control", "Chain", "Freeze", "Halt", "Grasp"}},
            {"gene_mech_guard_2", new[]{"Guard", "Ward", "Aegis", "Bulwark", "Shield", "Hold"}},
            {"gene_mech_evade_2", new[]{"Evade", "Blur", "Phantom", "Nimble", "Slip", "Step"}},
            {"gene_mech_heal_2", new[]{"Heal", "Mend", "Renew", "Soothe", "Recover", "Bloom"}},
            {"gene_mech_reflect_2", new[]{"Reflect", "Mirror", "Revert", "Rebound", "Echo", "Prism"}},
            {"gene_mech_drain_2", new[]{"Drain", "Siphon", "Devour", "Leech", "Quaff", "Reap"}},
            {"gene_mech_summon_2", new[]{"Summon", "Call", "Beckon", "Conjure", "Muster", "Raise"}},
            {"gene_mech_domain_2", new[]{"Domain", "Field", "Realm", "Zone", "Terrain", "Pale"}},
        };
        private const string SECT_TITLE_KEY = "ds_sect_title";
        private const string SECT_TITLE_SECT_KEY = "ds_sect_title_sect";
        private const string BASE_NAME_KEY = "ds_base_name";

        // v0.33.7：阶位之王标记（每年结算时，1-11阶每阶战力第一自动获得）
        private const string RANK_KING_KEY = "ds_rank_king_tier";

        // ============================================================
        //  公共API
        // ============================================================

        /// <summary>更新单位的称号（进阶时调用，触发基因称号生成）</summary>
        /// <remarks>v0.6.1 重构：不再直接修改 actor.name，展示名通过 getName() Postfix 动态添加</remarks>
        public static void UpdateTitleSuffix(Actor actor)
        {
            if (actor == null) return;
            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) return;
                // 触发基因称号生成（满足8阶解锁条件且尚未生成时自动生成）
                GetElementTitle(actor);
                // v0.47.0：称号/阶位变化 → 展示名缓存失效
                InvalidateDisplayName(actor);
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"更新称号失败: {e.Message}");
            }
        }

        // v0.33.7：阶位之王系统——年度结算时，1-11阶每阶战力第一自动获得"X级之王"称号
        private static readonly int[] RANK_KING_TIERS = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };

        /// <summary>年度结算：更新阶位之王标记（1-11阶每阶战力第一）</summary>
        public static void OnAnnualTick()
        {
            try
            {
                // 1. 取所有活跃修者 ID（复用 AnnualTickManager 的列表）
                var field = typeof(Code.Core.AnnualTickManager).GetField("_activeCultivatorIds",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                var activeIds = field != null ? (field.GetValue(null) as List<long>) ?? new List<long>() : new List<long>();

                // 2. 按阶位分组，找每阶战力最高
                Dictionary<int, long> kingByTier = new Dictionary<int, long>();
                Dictionary<int, float> powerByTier = new Dictionary<int, float>();

                foreach (long id in activeIds)
                {
                    Actor actor = SystemManagerExtensions.FindActorById(id);
                    if (actor == null) continue;
                    int tier = CultivationData.GetRealmTier(actor);
                    if (tier < 1 || tier > 11) continue; // 只处理 1-11 阶（12/13 已有神名）
                    float power = Code.Combat.CombatPowerCalculator.Calculate(actor);

                    if (!powerByTier.ContainsKey(tier) || power > powerByTier[tier])
                    {
                        powerByTier[tier] = power;
                        kingByTier[tier] = id;
                    }
                }

                // 3. 清除旧的阶位之王标记（遍历所有活跃单位，删掉不是国王的旧标记）
                foreach (long id in activeIds)
                {
                    Actor actor = SystemManagerExtensions.FindActorById(id);
                    if (actor == null) continue;
                    var data = ActorDataAccessor.GetData(actor);
                    if (data == null || data.custom_data_string == null) continue;
                    string _rankProbe;   // v0.34.6：该 NML 版本的 CustomDataContainer 没有 ContainsKey，用 TryGetValue 等价替代
            if (data.custom_data_string.TryGetValue(RANK_KING_KEY, out _rankProbe))
                    {
                        // 检查这个单位是不是新国王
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

                // 4. 给新国王打标记
                foreach (var kv in kingByTier)
                {
                    Actor actor = SystemManagerExtensions.FindActorById(kv.Value);
                    if (actor == null) continue;
                    var data = ActorDataAccessor.GetData(actor);
                    if (data == null) continue;
                    data.custom_data_string[RANK_KING_KEY] = kv.Key.ToString();
                }

                DSDebug.Verbose($"[RankKing] 年度结算完成，{kingByTier.Count} 个阶位之王已更新");
                // v0.47.0：阶位之王变化 → 展示名缓存整体失效（每年一次，成本可忽略）
                InvalidateAllDisplayNames();
            }
            catch (System.Exception e)
            {
                DSDebug.Warning($"[RankKing] 年度结算失败: {e.Message}");
            }
        }

        /// <summary>获取单位的阶位之王称号（如果有）</summary>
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

                // 用阶位名 + "之王"
                string tierName = UILocalization.GetTierName(tier);
                bool en = UILocalization.CurrentLanguage == "en";
                return en ? $"{tierName} King" : $"{tierName}之王";
            }
            catch { return ""; }
        }

        /// <summary>展示称号：真神（13阶且有神名）直接用神名（v0.26.83 按游戏语言单显），其余用基因称号（v0.18.31 神名系统与单位一致）。v0.33.7：阶位之王称号前置。</summary>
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

                // v0.33.7：阶位之王称号前置（1-11阶每阶战力第一）
                string rankKing = GetRankKingTitle(actor);
                if (!string.IsNullOrEmpty(rankKing))
                {
                    bool en = UILocalization.CurrentLanguage == "en";
                    string sep = en ? " · " : "·";
                    return string.IsNullOrEmpty(baseTitle) ? rankKing : $"{rankKing}{sep}{baseTitle}";
                }

                return baseTitle;
            }
            catch { return GetElementTitle(actor); }
        }

        /// <summary>v0.28.50：读取已存储的境界标签（没有则按当前阶位生成并写回）</summary>
    public static string GetStoredRealmLabel(Actor actor)
    {
        try
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return "";
                // v0.28.55：字段可能被旧版本写成纯数字（"1"）→ 必须本地化成"F级"，不能原样显示
                string raw;
                int tier = CultivationData.GetRealmTier(actor);
                if (data.custom_data_string.TryGetValue(REALM_LABEL_KEY, out raw) && !string.IsNullOrEmpty(raw))
                {
                    int parsed;
                    if (int.TryParse(raw, out parsed) && parsed >= 1 && parsed <= 13)
                        return UILocalization.GetTierName(parsed) ?? "";
                    for (int t = 1; t <= 13; t++)
                    {
                        if (UILocalization.GetTierName(t) == raw) return raw;   // 已是正确文字
                    }
                    // 既不是数字也不是合法境界名 → 丢弃并重写
                    data.custom_data_string[REALM_LABEL_KEY] = tier > 0 ? tier.ToString() : "";
                }
                if (tier <= 0) return "";
                data.custom_data_string[REALM_LABEL_KEY] = tier.ToString();
                return UILocalization.GetTierName(tier) ?? "";
            }
            catch { return ""; }
        }


    /// <summary>v0.28.50：写入境界标签（升阶/降阶时调用，与称号同一种存储方式）</summary>
    public static void StoreRealmLabel(Actor actor, int tier)
    {
        try
        {
            var data = ActorDataAccessor.GetData(actor);
            if (data == null) return;
            // v0.28.51：只存数字（语义），文字在展示时本地化渲染
            data.custom_data_string[REALM_LABEL_KEY] = tier <= 0 ? "" : tier.ToString();
        }
        catch { }
    }
    /// <summary>获取带后缀的展示名（供 getName() Postfix 调用，不修改存档）</summary>
        // ============================================================
        //  v0.47.0：展示名缓存
        //  getName 是原版超热接口（AI 选目标、UI、日志、其它模组都会调）。原实现每次调用要做：
        //    反射取 data → StripOurDecorations（内部再算一次 GetDisplayTitle + 13 阶后缀比对）
        //    → 再取一次 GetDisplayTitle / 境界名 → 拼 "称号 - 本名-境界"，
        //  一次调用至少 3~6 个新字符串。高倍速下名单类代码把它放大成 GC 风暴。
        //  做法：按单位缓存结果，仅在「阶位/称号/名字/语言/开关」变化时失效。
        // ============================================================
        private static readonly Dictionary<Actor, string> _displayNameCache = new Dictionary<Actor, string>();
        private const int DisplayNameCacheMax = 4096;
        private static string _displayCacheLang;
        private static bool _displayCacheTitleOn;
        private static bool _displayCacheFresh;

        /// <summary>某单位展示名失效（阶位/称号/名字变化时调用）</summary>
        public static void InvalidateDisplayName(Actor actor)
        {
            if (actor == null) return;
            try { _displayNameCache.Remove(actor); } catch { }
        }

        /// <summary>全部展示名失效（读档/换世界/语言或开关变化时调用）</summary>
        public static void InvalidateAllDisplayNames()
        {
            _displayCacheFresh = false;
        }

        private static bool TryGetCachedDisplayName(Actor actor, out string cached)
        {
            cached = null;
            // 语言 / 称号开关变化 → 全清（读字段即可，不需要谁去调用失效）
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
                // 存档里的本名（旧存档可能带旧后缀/旧称号前缀，按当前称号精确剥离）
                string baseName = StripOurDecorations(data.name, actor);
                if (string.IsNullOrEmpty(baseName)) baseName = data.name;

                int tier = CultivationData.GetRealmTier(actor);
                if (tier <= 0) return baseName; // 未觉醒不添加后缀

                // 展示称号（真神=神名，其余=基因称号）；v0.26.57：与境界后缀共用同一个开关——
                // 与其他模组读名字的冲突无解时，用户可以把装饰整体关掉（存档里本来就只存本名）
                string geneTitle = Code.Core.GeneCultivationConfig.EnableTitleSuffix ? GetDisplayTitle(actor) : "";
                // 境界后缀
                // v0.28.50：境界标签从存档字段读（与称号一致），不再每次从阶位重算
                // v0.28.54：回退为"按阶位实时取名"（存储字段仅保留给外部查询，展示不再依赖它）
                string realmSuffix = Code.Core.GeneCultivationConfig.EnableTitleSuffix ? GetRealmSuffix(tier) : "";

                // v0.28.54：恢复原有排版——称号在前缀、境界在后缀（v0.28.49 的"前置标签"是我擅自改的，已回退）
                string result = baseName;
                bool titleAlreadyInName = !string.IsNullOrEmpty(geneTitle) &&
                    (baseName == geneTitle || baseName.StartsWith(geneTitle + " - ", StringComparison.Ordinal));
                if (!string.IsNullOrEmpty(geneTitle) && !titleAlreadyInName) result = geneTitle + " - " + result;
                if (!string.IsNullOrEmpty(realmSuffix)) result = result + "-" + realmSuffix;
                return result;
            }
            catch { return data.name; }
        }

        /// <summary>获取境界后缀</summary>
        public static string GetRealmSuffix(int tier)
        {
            return UILocalization.GetTierName(tier);
        }

        /// <summary>前缀称号解锁判定：高境界（8阶干涉者起），8阶之前没有称号</summary>
        private static bool HasElementTitleUnlocked(Actor actor)
        {
            try
            {
                int tier = CultivationData.GetRealmTier(actor);
                return tier >= TITLE_UNLOCK_TIER;
            }
            catch { return false; }
        }

        /// <summary>v0.28.51：按种子渲染称号（当前语言）</summary>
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

            bool en = UILocalization.CurrentLanguage == "en";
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
        catch { return null; }
    }
    public static string GetElementTitle(Actor actor)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return "";
            try
            {
                // 即使有缓存，也要检查是否满足8阶解锁条件（防止旧缓存的称号在8阶前显示）
                if (!HasElementTitleUnlocked(actor)) return "";

                // v0.28.54：优先用存档里的称号文本（与以前完全一致）；seed 仅作为无文本时的重建兜底
                string titleCached;
                if (ActorDataAccessor.GetData(actor).custom_data_string != null &&
                    ActorDataAccessor.GetData(actor).custom_data_string.TryGetValue(ELEMENT_TITLE_KEY, out titleCached) &&
                    !string.IsNullOrEmpty(titleCached))
                {
                    return titleCached;
                }
                //  前缀称号解锁门槛：高境界（8阶干涉者）才拥有名号
                if (!HasElementTitleUnlocked(actor)) return "";

                // 根据主要基因来生成称号（从已解锁基因中选择出现最多的染色体的第一个基因）
                var unlockedForTitle = CultivationData.GetUnlockedElements(actor);
                if (unlockedForTitle == null || unlockedForTitle.Count == 0)
                {
                    return "";
                }

                // 获取主要基因染色体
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

                // v0.26.27：从主导分组里**随机**取一个已解锁基因（旧实现固定取第一个 → 称号永远同一个）
                var pool = new List<string>();
                foreach (string eid in unlockedForTitle)
                {
                    var elem = ElementDef.GetById(eid);
                    if (elem != null && elem.Group == dominantGroupForTitle) pool.Add(eid);
                }
                if (pool.Count == 0) pool.AddRange(unlockedForTitle);

                string chosenId = pool[UnityEngine.Random.Range(0, pool.Count)];

                // 词干 → 后缀；词干表缺失时退回基因自身名称（保证任何现役基因都能出称号）
                // v0.47.1：基因等级（_1/_2/_3/_4）统一映射到词干表的 _2 key，避免出现"精神Ⅳ"这种带等级的称号
                bool en = UILocalization.CurrentLanguage == "en";
                var stemMap = en ? _elementStemMapEn : _elementStemMap;
                string[] stems;
                string stemKey = NormalizeGeneIdForStem(chosenId);
                if (!stemMap.TryGetValue(stemKey, out stems) || stems == null || stems.Length == 0)
                {
                    var info = ElementDef.GetById(chosenId);
                    if (info == null) return "";            // 原版基因/旧 id：不产出称号
                    stems = new[] { en ? info.NameEn : info.NameZh };
                }

                var suffixPool = en ? _titleSuffixPoolEn : _titleSuffixPool;
                int stemIdx = UnityEngine.Random.Range(0, stems.Length);
                int sufIdx = UnityEngine.Random.Range(0, suffixPool.Length);
                string title = stems[stemIdx] + suffixPool[sufIdx];
                // v0.28.51：存种子（基因|词干|后缀），文字仅作旧版兼容
                try { ActorDataAccessor.GetData(actor).custom_data_string[ELEMENT_TITLE_SEED_KEY] = chosenId + "|" + stemIdx + "|" + sufIdx; } catch { }
                SetElementTitle(actor, title);
                return title;
            }
            catch { return ""; }
        }

        /// <summary>
        /// v0.47.1：把基因id的等级后缀（_1/_2/_3/_4）统一映射到词干表的 _2 key。
        /// 比如 gene_ess_psychic_4 → gene_ess_psychic_2，保证所有等级的基因都用同一套词干。
        /// </summary>
        private static string NormalizeGeneIdForStem(string geneId)
        {
            if (string.IsNullOrEmpty(geneId)) return geneId;
            // 找最后一个 _数字 的位置
            int lastUnderscore = geneId.LastIndexOf('_');
            if (lastUnderscore <= 0) return geneId;
            string suffix = geneId.Substring(lastUnderscore + 1);
            // 检查后缀是不是纯数字（1-4）
            int num;
            if (int.TryParse(suffix, out num) && num >= 1 && num <= 4)
            {
                // 把最后一个 _数字 替换成 _2
                return geneId.Substring(0, lastUnderscore) + "_2";
            }
            return geneId;
        }

        /// <summary>缓存基因称号</summary>
        private static void SetElementTitle(Actor actor, string title)
        {
            if (actor == null || ActorDataAccessor.GetData(actor) == null) return;
            try
            {
                if (ActorDataAccessor.GetData(actor).custom_data_string == null) return;
                ActorDataAccessor.GetData(actor).custom_data_string[ELEMENT_TITLE_KEY] = title ?? "";
                InvalidateDisplayName(actor);   // v0.47.0：称号变化 → 展示名失效
            }
            catch { }
        }

        /// <summary>组织职位称号词（队长及以上）</summary>

        // ============================================================
        //  内部方法
        // ============================================================

        /// <summary>剥掉我们的前缀和后缀（供 setName Prefix 调用，存档前清理）</summary>
        /// <remarks>兼容旧存档：旧存档里的名字可能带旧后缀，此方法能正确剥掉</remarks>
        public static string StripOurDecorations(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            string result = name.Trim();

            // 1. 剥掉结尾的"-境界后缀"
            int lastDash = result.LastIndexOf('-');
            if (lastDash > 0)
            {
                string possibleSuffix = result.Substring(lastDash + 1).Trim();
                // 检查是否是已知的境界后缀
                for (int t = 1; t <= 13; t++)
                {
                    if (UILocalization.GetTierName(t) == possibleSuffix)
                    {
                        result = result.Substring(0, lastDash).Trim();
                        break;
                    }
                }
            }

            // 2. 剥掉开头的标签前缀（v0.28.49：可能是"称号 · 境界"或单个标签）
            int sepIndex = result.IndexOf(" - ", StringComparison.Ordinal);
            if (sepIndex > 0 && sepIndex < result.Length - 3)
            {
                string prefix = result.Substring(0, sepIndex);
                bool isTierTag = false;
                for (int t = 1; t <= 13; t++)
                {
                    string tierName = UILocalization.GetTierName(t);
                    if (string.IsNullOrEmpty(tierName)) continue;
                    if (prefix == tierName || prefix.EndsWith(" · " + tierName, StringComparison.Ordinal)) { isTierTag = true; break; }
                }
                if (!string.IsNullOrEmpty(prefix) && (isTierTag || (prefix.Length <= 20 && !prefix.Contains(" - "))))
                {
                    result = result.Substring(sepIndex + 3).Trim();
                }
            }

            return result;
        }

        /// <summary>
        /// v0.26.56：按"该单位当前的展示称号"精确剥掉名字里残留的称号前缀。
        /// 场景：getName() 返回的是展示名（"神名 - 本名-超限级"），一旦被外部 setName 写回存档，
        /// 旧逻辑只认"≤10 字符且不含空格的称号"，遇到含空格/较长的神名（如 Vine-Binder God）剥不掉，
        /// 下次展示再拼一次就变成"神名 - 神名 - 本名"，越叠越长。
        /// </summary>
        public static string StripOurDecorations(string name, Actor actor)
        {
            string result = StripOurDecorations(name);
            if (actor == null || string.IsNullOrEmpty(result)) return result;
            try
            {
                string title = GetDisplayTitle(actor);
                if (string.IsNullOrEmpty(title)) return result;
                // 反复剥：兼容已经被叠加过的旧名字
                for (int guard = 0; guard < 6; guard++)
                {
                    string trimmed = result.TrimStart();
                    if (trimmed.StartsWith(title + " - ", StringComparison.Ordinal))
                    {
                        result = trimmed.Substring(title.Length + 3).Trim();
                        continue;
                    }
                    if (trimmed.StartsWith(title + "-", StringComparison.Ordinal))
                    {
                        result = trimmed.Substring(title.Length + 1).Trim();
                        continue;
                    }
                    // v0.26.82：兼容"只写了称号的一部分"的脏名（如 神名东段 + · + 别的模组加的境界名）：
                    // 例 title="镇宇天王 · 镇宇之神"、name="镇宇天王 · 静念境" → 剥掉首段"镇宇天王 · " 只剩"静念境"
                    int segSep = title.IndexOf(" · ", StringComparison.Ordinal);
                    if (segSep > 0)
                    {
                        string firstSeg = title.Substring(0, segSep);
                        if (trimmed.StartsWith(firstSeg + " · ", StringComparison.Ordinal))
                        {
                            result = trimmed.Substring(firstSeg.Length + 3).Trim();
                            continue;
                        }
                    }
                    break;
                }
            }
            catch { }
            return result;
        }
        /// <summary>从名称中提取基础名称（兼容旧存档，保留用于迁移）</summary>
        public static string ExtractBaseName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return fullName;
            // 直接调用 StripOurDecorations，逻辑统一
            return StripOurDecorations(fullName);
        }

        /// <summary>
        /// v0.26.57：读档后清洗"被外部写进存档的展示名"。
        /// 场景：其他模组读 getName() 拿到的是展示名（"称号 - 本名-境界名"），若它把该字符串
        /// setName 写进存档，名字就会被污染并逐次叠加。这里一次性把存档名剥回本名。
        /// 直接改 ActorData.name（不走 setName，避免递归与额外副作用）。
        /// </summary>
        public static int SanitizeStoredNames()
        {
            int fixedCount = 0;
            try
            {
                if (World.world?.units == null) return 0;
                var units = World.world.units.units_only_alive;
                if (units == null) return 0;
                for (int i = 0; i < units.Count; i++)
                {
                    var actor = units[i];
                    if (actor == null || !actor.isAlive()) continue;
                    try
                    {
                        var data = ActorDataAccessor.GetData(actor);
                        if (data?.name == null) continue;
                        string clean = StripOurDecorations(data.name, actor);
                        if (!string.IsNullOrEmpty(clean) && clean != data.name)
                        {
                            Code.Data.SystemManagerExtensions.SetName(data, clean);
                            fixedCount++;
                        }
                    }
                    catch (Exception) { }
                }
                if (fixedCount > 0)
                {
                    DSDebug.Warning($"[GeneCultivation] 已清洗 {fixedCount} 个被写入存档的展示名（剥回本名）");
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose("[GeneCultivation] 名字清洗跳过: " + e.Message);
            }
            return fixedCount;
        }
        /// <summary>
        /// v0.26.77：清洗**亚种名**里被写入的展示装饰。
        /// 旧版用 actor.getName()（展示名）拼「XX之裔」，会得到
        /// "神名 - 本名-超神级之裔" 这种脏名字；这里统一剥回纯本名再拼。
        /// </summary>
        public static int SanitizeSubspeciesNames()
        {
            int fixedCount = 0;
            try
            {
                if (World.world?.subspecies == null) return 0;
                foreach (var sub in World.world.subspecies)
                {
                    if (sub?.data?.name == null) continue;
                    string raw = sub.data.name;
                    string suffix = "";
                    if (raw.EndsWith("之裔")) { suffix = "之裔"; raw = raw.Substring(0, raw.Length - 2); }
                    string clean = null;
                    // v0.26.79：亚种名应当只含「称号/神名」——旧脏名形如
                    // "东方神名 · 西方神名 - 本名-超神级"，取 " - " 之前那段作为称号保留
                    int sep = raw.IndexOf(" - ");
                    if (sep > 0)
                    {
                        string titlePart = raw.Substring(0, sep).Trim();
                        int dot = titlePart.IndexOf(" · ");
                        if (dot > 0) titlePart = titlePart.Substring(0, dot).Trim();   // 东西神名混用 → 只留东方名
                        clean = titlePart;
                    }
                    if (string.IsNullOrEmpty(clean)) clean = StripOurDecorations(raw);
                    if (string.IsNullOrEmpty(clean)) continue;
                    string rebuilt = clean + suffix;
                    if (rebuilt != sub.data.name)
                    {
                        try { Code.Data.SystemManagerExtensions.SetName(sub, rebuilt); fixedCount++; } catch (Exception) { }
                    }
                }
                if (fixedCount > 0)
                {
                    DSDebug.Warning($"[GeneCultivation] 已清洗 {fixedCount} 个亚种名（去掉写入的称号/境界装饰）");
                }
            }
            catch (Exception e) { DSDebug.Verbose("[GeneCultivation] 亚种名清洗跳过: " + e.Message); }
            return fixedCount;
        }
        /// <summary>取单位纯本名（剥掉称号/境界装饰；供列表/统计等需要本名的展示使用，不改存档）（v0.18.57）</summary>
        public static string GetBaseName(Actor actor)
        {
            try
            {
                if (actor == null) return "";
                var data = ActorDataAccessor.GetData(actor);
                if (data == null) return "";
                string baseName = StripOurDecorations(data.name);
                return string.IsNullOrEmpty(baseName) ? data.name : baseName;
            }
            catch
            {
                return actor != null ? actor.getName() : "";
            }
        }
    }

    // ============================================================
    //  Harmony Patch：getName 加后缀 / setName 剥后缀
    //  参考斗破人生 DoupoLifeNameSuffix 的实现方式，简化版
    // ============================================================
    [HarmonyPatch]
    public static class TitleSuffixPatch
    {
        [ThreadStatic]
        private static bool _updating;

        /// <summary>getName Postfix：显示时动态添加称号和境界后缀（不修改存档）</summary>
        // v0.28.52：Priority.Last —— 在其它模组的 getName 改写之后再补我们的标签，避免被覆盖
        [HarmonyPostfix, HarmonyPatch(typeof(Actor), nameof(Actor.getName)), HarmonyPriority(Priority.Last)]
        static void GetNamePostfix(Actor __instance, ref string __result)
        {
            if (_updating) return; // 防递归
            if (__instance == null) return;
            if (ActorDataAccessor.GetData(__instance) == null) return;

            _updating = true;
            try
            {
                __result = TitleSuffixManager.GetDisplayName(__instance);
            }
            catch { }
            finally { _updating = false; }
        }

        /// <summary>setName Prefix：写回名字前剥掉我们的称号和后缀，只存本名（后缀不进存档）</summary>
        [HarmonyPrefix, HarmonyPatch(typeof(NanoObject), nameof(NanoObject.setName))]
        static bool SetNamePrefix(NanoObject __instance, ref string pName)
        {
            if (_updating) return true; // 防递归
            if (string.IsNullOrEmpty(pName)) return true;

            _updating = true;
            try
            {
                pName = (__instance is Actor asActor)
                    ? TitleSuffixManager.StripOurDecorations(pName, asActor)   // v0.26.56：按该单位当前称号精确剥离
                    : TitleSuffixManager.StripOurDecorations(pName);
                // v0.47.0：存档名被改写 → 展示名缓存失效
                if (__instance is Actor namedActor) TitleSuffixManager.InvalidateDisplayName(namedActor);
            }
            catch { }
            finally { _updating = false; }
            return true; // 继续执行原方法
        }
    }
}







