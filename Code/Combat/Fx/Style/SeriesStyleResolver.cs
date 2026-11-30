
using Code.Realm.AbilityCodex;

namespace Code.Combat.Fx
{
    public struct SeriesStyleResolved
    {
        public AbilitySeries Series;
        public SeriesStyleSlot Slot;

        public bool HasVariantFamily;

        public string VariantFamily;
    }

    public static class SeriesStyleResolver
    {
        public static SeriesStyleResolved Resolve(AbilitySeries pSeries, string pVariantFamily)
        {
            SeriesStyleResolved r = new SeriesStyleResolved();
            r.Series = pSeries;
            r.Slot = SeriesStyles.Of(pSeries);
            r.HasVariantFamily = !string.IsNullOrEmpty(pVariantFamily);
            r.VariantFamily = r.HasVariantFamily ? pVariantFamily : null;
            return r;
        }

        public static SeriesStyleResolved Resolve(AbilitySeries pSeries, CodexVariantPlan pPlan)
        {
            return Resolve(pSeries, pPlan.HasVariant ? pPlan.FxFamily : null);
        }
    }
}
