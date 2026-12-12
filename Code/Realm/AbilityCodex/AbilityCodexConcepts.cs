
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能概念元数据：主动能力概念（「火焰操控」这类）。
    /// 层级：基因（被动偏向）→ 超能概念（主动能力）→ 奥义（招式规格）→ 技巧（使用方式）。
    /// 概念层只归类聚合，不携带结算规格；结算仍读奥义 Entry。
    /// </summary>
    public sealed class AbilityCodexConcept
    {
        public readonly string Key;
        public readonly string NameZh;
        public readonly string NameEn;
        public readonly string Blurb;

        public AbilityCodexConcept(string pKey, string pNameZh, string pNameEn, string pBlurb)
        {
            Key = pKey;
            NameZh = pNameZh;
            NameEn = pNameEn;
            Blurb = pBlurb;
        }
    }

    public static class AbilityCodexConcepts
    {
        private static readonly List<AbilityCodexConcept> _all = new List<AbilityCodexConcept>(22);
        private static readonly Dictionary<string, AbilityCodexConcept> _byKey =
            new Dictionary<string, AbilityCodexConcept>(22);

        static AbilityCodexConcepts()
        {
            Register("fire", "火焰操控", "Fire Manipulation", "唤起、引燃与驾驭火焰");
            Register("water", "水流操控", "Water Manipulation", "牵引、塑形与调度液体");
            Register("wind", "风息操控", "Wind Manipulation", "引导气流、风道与风刃");
            Register("thunder", "雷霆导引", "Lightning Guidance", "吸纳并导引雷电");
            Register("frost", "冰霜凝造", "Frostcraft", "凝霜、结冰与低温压制");
            Register("earth", "岩土操控", "Earth Manipulation", "隆起、软化与塑造岩土");
            Register("wood", "草木催长", "Verdant Growth", "催发藤蔓与生机木质");
            Register("shadow", "暗影潜行", "Shadow Weaving", "融入暗影、匿踪袭杀");
            Register("metal", "金属御使", "Metal Mastery", "御使铁磁与金属器物");
            Register("nature", "自然亲和", "Nature Attunement", "借取自然万物之势");
            Register("psychic", "心灵操控", "Psychic Manipulation", "读心、控意与精神打击");
            Register("insight", "感知洞察", "Perception Insight", "看见、听见与探查真相");
            Register("spacetime", "时序干预", "Temporal Intervention", "加速、迟滞与回溯时间");
            Register("warp", "空间挪移", "Spatial Shift", "位移、传送与开合空间");
            Register("concept", "概念操控", "Concept Weaving", "改写定义、规则与名讳");
            Register("blood", "血源维系", "Blood Binding", "以血为引、维系血源");
            Register("death", "死亡执掌", "Death Dominion", "执掌死亡与朽败");
            Register("life", "生命调控", "Life Regulation", "调控生命与生机");
            Register("fortify", "体魄强化", "Physical Hardening", "强化自身体魄");
            Register("beast", "兽化变身", "Bestial Transformation", "兽化与兽性本能");
            Register("fate", "命运牵引", "Fate Weaving", "牵引命数与因果");
            Register("summon", "召唤眷属", "Summoning", "召唤并役使眷属");
        }

        private static void Register(string pKey, string pNameZh, string pNameEn, string pBlurb)
        {
            AbilityCodexConcept concept = new AbilityCodexConcept(pKey, pNameZh, pNameEn, pBlurb);
            _all.Add(concept);
            _byKey[pKey] = concept;
        }

        public static IReadOnlyList<AbilityCodexConcept> All { get { return _all; } }

        public static AbilityCodexConcept Get(string pKey)
        {
            if (string.IsNullOrEmpty(pKey)) return null;
            AbilityCodexConcept concept;
            return _byKey.TryGetValue(pKey, out concept) ? concept : null;
        }

        public static bool TryGet(string pKey, out AbilityCodexConcept pConcept)
        {
            pConcept = Get(pKey);
            return pConcept != null;
        }

        /// <summary>
        /// 解析条目所属概念：优先条目显式 ConceptKey，空值按系列兜底。
        /// 未回填的条目暂落系列兜底，待 P2 逐条归属。
        /// </summary>
        public static AbilityCodexConcept Resolve(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return null;
            if (!string.IsNullOrEmpty(pEntry.ConceptKey))
            {
                AbilityCodexConcept explicitConcept = Get(pEntry.ConceptKey);
                if (explicitConcept != null) return explicitConcept;
            }
            return Get(SeriesFallback(pEntry.Series));
        }

        private static string SeriesFallback(AbilitySeries pSeries)
        {
            switch (pSeries)
            {
                case AbilitySeries.Beast: return "beast";
                case AbilitySeries.Body: return "fortify";
                case AbilitySeries.Perception: return "insight";
                case AbilitySeries.Mind: return "psychic";
                case AbilitySeries.Space: return "warp";
                case AbilitySeries.Time: return "spacetime";
                case AbilitySeries.Life: return "life";
                case AbilitySeries.Death: return "death";
                case AbilitySeries.Fate: return "fate";
                case AbilitySeries.Machine: return "metal";
                case AbilitySeries.Concept: return "concept";
                default: return "nature";
            }
        }
    }
}
