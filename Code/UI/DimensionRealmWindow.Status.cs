using System;
using Code.Dimension;
using UnityEngine;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private static Color SpaceStateColor(UnitDimensionSpace pSpace)
        {
            switch (DimensionIconDb.ResolveVisualState(pSpace))
            {
                case DimensionSpaceVisualState.HeirlessRuin: return DSUITheme.SecondaryText;
                case DimensionSpaceVisualState.Threat: return DSUITheme.DangerRed;
                case DimensionSpaceVisualState.Unstable: return DSUITheme.WarningOrange;
                case DimensionSpaceVisualState.Stable: return DSUITheme.SuccessGreen;
                default: throw new ArgumentOutOfRangeException(nameof(pSpace));
            }
        }

        private static string SpaceStateLabel(UnitDimensionSpace pSpace)
        {
            switch (DimensionIconDb.ResolveVisualState(pSpace))
            {
                case DimensionSpaceVisualState.HeirlessRuin: return UILocalization.Get("dim_world_node_ruin");
                case DimensionSpaceVisualState.Threat: return UILocalization.Get("dim_world_node_threat");
                case DimensionSpaceVisualState.Unstable: return UILocalization.Get("dim_world_node_unstable");
                case DimensionSpaceVisualState.Stable: return UILocalization.Get("dim_world_node_stable");
                default: throw new ArgumentOutOfRangeException(nameof(pSpace));
            }
        }

        private static string SpaceStatusText(UnitDimensionSpace pSpace)
        {
            string UnstableText() => string.Format(UILocalization.Get("dim_space_unstable_fmt"), pSpace.UnstableYears);
            switch (DimensionIconDb.ResolveVisualState(pSpace))
            {
                case DimensionSpaceVisualState.HeirlessRuin:
                    return string.Format(UILocalization.Get("dim_space_ruin_fmt"), pSpace.HeirlessYears);
                case DimensionSpaceVisualState.Threat:
                    string omen = pSpace.PendingEventType == (int)DimensionPendingEvent.SpaceRift
                        ? "dim_evt_rift_omen_title" : "dim_evt_invasion_omen_title";
                    string alert = SpaceStateLabel(pSpace) + " · " + UILocalization.Get(omen);
                    return !pSpace.Stable || pSpace.UnstableYears > 0 ? alert + "\n" + UnstableText() : alert;
                case DimensionSpaceVisualState.Unstable: return UnstableText();
                case DimensionSpaceVisualState.Stable: return UILocalization.Get("dim_space_stable");
                default: throw new ArgumentOutOfRangeException(nameof(pSpace));
            }
        }

        private float StatusHeight(float pWidth, UnitDimensionSpace pSpace)
        {
            float u = _layout.Unit;
            float textH = TextH(SpaceStatusText(pSpace), IPx(13.5f, 11f), pWidth - 44f * u, FontStyle.Bold);
            return Mathf.Max(46f * u, textH + 14f * u);
        }
    }
}
