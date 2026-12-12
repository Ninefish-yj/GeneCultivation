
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

        public readonly string Mechanism;
        public readonly string Scene;
        public readonly string CostText;
        public readonly string Counter;
        public readonly string Note;

        /// <summary>所属超能概念 Key（火焰操控等 22 概念之一）；空值按系列兜底。</summary>
        public readonly string ConceptKey;

        public AbilityCodexEntry(
            string pId, string pName, string pNameEn, AbilitySeries pSeries, int pTier,
            AbilityCostKind pCostKind, float pCostValue,
            AbilityEffectKind pEffectKind, AbilityFxPattern pPattern,
            string pArt, string pSecondaryArt, uint pRgb,
            float pPower, float pRadius, float pDuration,
            string pStatusId, float pStatusDuration, bool pTuned,
            string pMechanism, string pScene, string pCostText, string pCounter, string pNote,
            string pConceptKey = null)
        {
            Id = pId; Name = pName; NameEn = pNameEn; Series = pSeries; Tier = pTier;
            CostKind = pCostKind; CostValue = pCostValue;
            EffectKind = pEffectKind; Pattern = pPattern;
            Art = pArt; SecondaryArt = pSecondaryArt; Rgb = pRgb;
            Power = pPower; Radius = pRadius; Duration = pDuration;
            StatusId = pStatusId; StatusDuration = pStatusDuration; Tuned = pTuned;
            Mechanism = pMechanism; Scene = pScene; CostText = pCostText;
            Counter = pCounter; Note = pNote;
            ConceptKey = pConceptKey;
        }

        public bool HasStatus { get { return !string.IsNullOrEmpty(StatusId); } }
    }
}
