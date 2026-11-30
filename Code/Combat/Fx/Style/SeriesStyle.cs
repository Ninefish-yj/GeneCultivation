// ============================================================
// 文件: SeriesStyle.cs
// 职责: 十二系表现风格档（只读静态表）：护体氛围/拖尾/印记/聚气/残留族 + 色相微调。
// 说明: 阶段 1 只落表结构与现有族取值，不接消费；条目显式件始终优先（方案 11.4）。
//       配色主色仍取条目 Rgb，本表只做色相/饱和微调。
// ============================================================

using System.Collections.Generic;
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    /// <summary>护体氛围族：映射现有 Hand* 图元，None = 走既有兜底。</summary>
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

    /// <summary>位移拖尾族：残影/速度线族待补（#273），阶段 1 一律 None。</summary>
    public enum FxTrailKind
    {
        None,
    }

    /// <summary>命中印记族：印记族待接，阶段 1 一律 None。</summary>
    public enum FxEmblemKind
    {
        None,
    }

    /// <summary>蓄力聚气族：聚气族待补，阶段 1 一律 None。</summary>
    public enum FxGatherKind
    {
        None,
    }

    /// <summary>一个系别的表现风格档。不可变，静态常驻。</summary>
    public sealed class SeriesStyleSlot
    {
        public readonly FxAuraKind Aura;
        public readonly FxTrailKind Trail;
        public readonly FxEmblemKind Emblem;
        public readonly FxGatherKind Gather;
        public readonly ResidueKind Residue;

        /// <summary>色相偏移（度），叠加到条目 Rgb 上；0 = 原色。</summary>
        public readonly float HueShift;

        /// <summary>饱和度系数，1 = 原值。</summary>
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

    /// <summary>十二系风格静态表。缺系别返回全局默认档，不抛异常。</summary>
    public static class SeriesStyles
    {
        private static readonly SeriesStyleSlot _default = Slot(
            FxAuraKind.None, ResidueKind.EmbersFalling);

        private static readonly Dictionary<AbilitySeries, SeriesStyleSlot> _bySeries =
            new Dictionary<AbilitySeries, SeriesStyleSlot>(12)
            {
                // 仅填「现有图元可直接挂」的两系；其余留默认，随原子库扩充再补（方案 11.8 阶段 4）。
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

        /// <summary>取系别档；未定义枚举值回退默认档。</summary>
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
