
namespace Code.Realm.AbilityCodex
{
    public enum AbilitySeries
    {
        Element, Beast, Body, Perception, Mind, Space,
        Time, Life, Death, Fate, Machine, Concept
    }

    public enum AbilityCostKind
    {
        None, Health, Blood, BodyHeat, Lifespan, Memory, Emotion,
        Sense, Environment, Fate, Soul, Sanity, Time, Freedom, Identity
    }

    public enum AbilityEffectKind
    {
        Damage, Dot, Heal, Shield, Buff, Debuff, Control,
        Summon, Move, Terrain, Utility
    }

    public enum AbilityFxPattern
    {
        Burst, Projectile, Field, Beam, Chain, Slash, Wave, Summon, Attach, Buff
    }

    public sealed class AbilityCodexEntry
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string NameEn;
        public readonly AbilitySeries Series;
        /// <summary>初始阶位（觉醒即得的基础阶位）。单位持有后由自进化在该超能品质封顶内逐阶提升，逐单位持久化于 ds_codex_tier。</summary>
        public readonly int Tier;

        public readonly AbilityCostKind CostKind;
        public readonly float CostValue;
        public readonly AbilityEffectKind EffectKind;
        public readonly AbilityFxPattern Pattern;

        public readonly string Art;
        public readonly string SecondaryArt;
        public readonly uint Rgb;
        public readonly float Power;
        public readonly float Radius;
        public readonly float Duration;
        public readonly string StatusId;
        public readonly float StatusDuration;
        public readonly bool Tuned;
        /// <summary>条目自带品质（"F".."SSS"/"九律"/"主宰"，显式落在每条超能上）：决定该超能自进化的封顶阶位与成长斜率；空值兜底按初始阶位推导。</summary>
        public readonly string Quality;
        /// <summary>潜力评语：鉴评者就本条发展潜力/成长上限给出的一句判词式点评（非机制说明）。</summary>
        public readonly string Appraisal;
        /// <summary>同源分组标签：同一 ChainId 的条目同源并列、各自独立，不参与进化/品质/上限推导；老条目留空按 legacy_&lt;Series&gt; 兼容。</summary>
        public readonly string ChainId;
        public string ChainKey { get { return string.IsNullOrEmpty(ChainId) ? "legacy_" + Series : ChainId; } }

        public readonly string Mechanism;
        public readonly string Scene;
        public readonly string CostText;
        public readonly string Counter;
        public readonly string Note;

        public AbilityCodexEntry(
            string pId, string pName, string pNameEn, AbilitySeries pSeries, int pTier,
            AbilityCostKind pCostKind, float pCostValue,
            AbilityEffectKind pEffectKind, AbilityFxPattern pPattern,
            string pArt, string pSecondaryArt, uint pRgb,
            float pPower, float pRadius, float pDuration,
            string pStatusId, float pStatusDuration, bool pTuned,
            string pMechanism, string pScene, string pCostText, string pCounter, string pNote,
            string pAppraisal = null, string pQuality = null, string pChainId = null)
        {
            Id = pId; Name = pName; NameEn = pNameEn; Series = pSeries; Tier = pTier;
            CostKind = pCostKind; CostValue = pCostValue;
            EffectKind = pEffectKind; Pattern = pPattern;
            Art = pArt; SecondaryArt = pSecondaryArt; Rgb = pRgb;
            Power = pPower; Radius = pRadius; Duration = pDuration;
            StatusId = pStatusId; StatusDuration = pStatusDuration; Tuned = pTuned;
            Mechanism = pMechanism; Scene = pScene; CostText = pCostText;
            Counter = pCounter; Note = pNote; Quality = AbilityQuality.NormalizeGrade(pQuality) ?? string.Empty;
            Appraisal = pAppraisal ?? string.Empty;
            ChainId = string.IsNullOrEmpty(pChainId) ? "legacy_" + pSeries : pChainId;
        }

        public bool HasStatus { get { return !string.IsNullOrEmpty(StatusId); } }
    }
}
