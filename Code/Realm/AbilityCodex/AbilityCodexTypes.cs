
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
        /// <summary>可选显式潜力品质覆写（"F".."SSS"）；留空则由同系 Tier+1 链顶派生。</summary>
        public readonly string Potential;
        /// <summary>潜力评语：鉴评者就本条发展潜力/成长上限给出的一句判词式点评（非机制说明）。</summary>
        public readonly string Appraisal;
        /// <summary>传承链标识：同链 Tier 连续构成进化链，链顶决定潜力品质；老条目留空按 legacy_&lt;Series&gt; 兼容。</summary>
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
            string pAppraisal = null, string pPotential = null, string pChainId = null)
        {
            Id = pId; Name = pName; NameEn = pNameEn; Series = pSeries; Tier = pTier;
            CostKind = pCostKind; CostValue = pCostValue;
            EffectKind = pEffectKind; Pattern = pPattern;
            Art = pArt; SecondaryArt = pSecondaryArt; Rgb = pRgb;
            Power = pPower; Radius = pRadius; Duration = pDuration;
            StatusId = pStatusId; StatusDuration = pStatusDuration; Tuned = pTuned;
            Mechanism = pMechanism; Scene = pScene; CostText = pCostText;
            Counter = pCounter; Note = pNote; Potential = pPotential ?? string.Empty;
            Appraisal = pAppraisal ?? string.Empty;
            ChainId = string.IsNullOrEmpty(pChainId) ? "legacy_" + pSeries : pChainId;
        }

        public bool HasStatus { get { return !string.IsNullOrEmpty(StatusId); } }
    }
}
