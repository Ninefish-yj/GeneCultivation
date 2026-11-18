// ============================================================
// 文件: AbilityCodexTypes.cs
// 职责: 超能图鉴的独立条目模型（效果/代价/图元/克制均为显式字段）。
// 说明: v0.49.0 起不再用 MainTag/SubTag 反查效果；一条超能 = 一条数据。
// ============================================================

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

    /// <summary>一条超能的完整定义：文案、视觉、玩法、代价全部独立。</summary>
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

        public AbilityCodexEntry(
            string pId, string pName, string pNameEn, AbilitySeries pSeries, int pTier,
            AbilityCostKind pCostKind, float pCostValue,
            AbilityEffectKind pEffectKind, AbilityFxPattern pPattern,
            string pArt, string pSecondaryArt, uint pRgb,
            float pPower, float pRadius, float pDuration,
            string pStatusId, float pStatusDuration, bool pTuned,
            string pMechanism, string pScene, string pCostText, string pCounter, string pNote)
        {
            Id = pId; Name = pName; NameEn = pNameEn; Series = pSeries; Tier = pTier;
            CostKind = pCostKind; CostValue = pCostValue;
            EffectKind = pEffectKind; Pattern = pPattern;
            Art = pArt; SecondaryArt = pSecondaryArt; Rgb = pRgb;
            Power = pPower; Radius = pRadius; Duration = pDuration;
            StatusId = pStatusId; StatusDuration = pStatusDuration; Tuned = pTuned;
            Mechanism = pMechanism; Scene = pScene; CostText = pCostText;
            Counter = pCounter; Note = pNote;
        }

        public bool HasStatus { get { return !string.IsNullOrEmpty(StatusId); } }
    }
}
