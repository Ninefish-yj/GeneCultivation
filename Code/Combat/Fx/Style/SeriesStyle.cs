
using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public enum FxAuraKind
    {
        None,
        SparkAir,
        EmbersFloat,
        Mist,
        SoulWisp,
        VoidWarp,
        Ash,
        Crack,
        RuneGlow,
        Scorch,
        WaterStain,
    }

    public enum FxTrailKind
    {
        None,
    }

    public enum FxEmblemKind
    {
        None,
    }

    public enum FxGatherKind
    {
        None,
    }

    public sealed class SeriesStyleSlot
    {
        public readonly FxAuraKind Aura;
        public readonly FxTrailKind Trail;
        public readonly FxEmblemKind Emblem;
        public readonly FxGatherKind Gather;
        public readonly ResidueKind Residue;

        public readonly float HueShift;

        public readonly float Saturation;

        public SeriesStyleSlot(
            FxAuraKind pAura, FxTrailKind pTrail, FxEmblemKind pEmblem, FxGatherKind pGather,
            ResidueKind pResidue, float pHueShift, float pSaturation)
        {
            Aura = pAura;
            Trail = pTrail;
            Emblem = pEmblem;
            Gather = pGather;
            Residue = pResidue;
            HueShift = pHueShift;
            Saturation = pSaturation;
        }
    }

    public static class SeriesStyles
    {
        private static readonly SeriesStyleSlot _default = Slot(
            FxAuraKind.None, ResidueKind.EmbersFalling);

        private static readonly Dictionary<AbilitySeries, SeriesStyleSlot> _bySeries =
            new Dictionary<AbilitySeries, SeriesStyleSlot>(12)
            {
                { AbilitySeries.Space, Slot(FxAuraKind.VoidWarp, ResidueKind.SigilEcho) },
                { AbilitySeries.Death, Slot(FxAuraKind.SoulWisp, ResidueKind.EmbersFalling) },

                { AbilitySeries.Element, Slot(FxAuraKind.None, ResidueKind.ScorchedEarth) },
                { AbilitySeries.Machine, Slot(FxAuraKind.None, ResidueKind.ScorchedEarth) },
                { AbilitySeries.Mind, Slot(FxAuraKind.None, ResidueKind.SigilEcho) },
                { AbilitySeries.Time, Slot(FxAuraKind.None, ResidueKind.SigilEcho) },
                { AbilitySeries.Fate, Slot(FxAuraKind.None, ResidueKind.SigilEcho) },
                { AbilitySeries.Concept, Slot(FxAuraKind.None, ResidueKind.SigilEcho) },

                { AbilitySeries.Beast, Slot(FxAuraKind.None, ResidueKind.EmbersFalling) },
                { AbilitySeries.Body, Slot(FxAuraKind.None, ResidueKind.EmbersFalling) },
                { AbilitySeries.Perception, Slot(FxAuraKind.None, ResidueKind.EmbersFalling) },
                { AbilitySeries.Life, Slot(FxAuraKind.None, ResidueKind.EmbersFalling) },
            };

        public static SeriesStyleSlot Default { get { return _default; } }

        public static SeriesStyleSlot Of(AbilitySeries pSeries)
        {
            SeriesStyleSlot slot;
            return _bySeries.TryGetValue(pSeries, out slot) ? slot : _default;
        }

        private static SeriesStyleSlot Slot(FxAuraKind pAura, ResidueKind pResidue)
        {
            return new SeriesStyleSlot(
                pAura, FxTrailKind.None, FxEmblemKind.None, FxGatherKind.None,
                pResidue, 0f, 1f);
        }
    }
}
