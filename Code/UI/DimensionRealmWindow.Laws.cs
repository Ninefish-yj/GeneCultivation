using System.Collections.Generic;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private long _lawsOwner = -1;

        private void AppendLawCards(List<ActionCardSpec> cards, UnitDimensionSpace space)
        {
            bool expanded = _lawsOwner == space.OwnerId;
            bool header = false;
            foreach (var row in DimensionRealmManager.LocalLaws(space))
            {
                if (!header)
                {
                    cards.Add(new ActionCardSpec
                    {
                        Key = "laws", Enabled = true, Accent = DSUITheme.AccentCyan,
                        Title = UILocalization.Get("dim_laws"),
                        Desc = UILocalization.Get("dim_laws_desc"),
                        ButtonText = expanded ? "−" : "+",
                        Action = () => { _lawsOwner = expanded ? -1 : space.OwnerId; return true; }
                    });
                    if (!expanded) break;
                    header = true;
                }
                var law = row.law;
                cards.Add(new ActionCardSpec
                {
                    Key = law.id, Enabled = true,
                    Accent = row.enabled ? DSUITheme.AccentCyan : DSUITheme.DimText,
                    Title = law.getTranslatedName(),
                    Desc = "",
                    ButtonText = UILocalization.Get(row.enabled ? "debug_on" : "debug_off"),
                    Action = () => DimensionRealmManager.ToggleLocalLaw(space, law)
                });
            }
        }
    }
}
