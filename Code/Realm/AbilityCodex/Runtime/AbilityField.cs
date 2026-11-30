
namespace Code.Realm.AbilityCodex
{
    internal sealed class AbilityField
    {
        internal readonly AbilityCastContext Ctx;
        internal readonly float Radius;
        internal readonly float TickEvery;
        internal readonly bool DomainVisual;
        internal float Remaining;
        internal float SinceTick;

        internal AbilityField(AbilityCastContext pCtx, float pRadius, float pDuration, float pTickEvery, bool pDomainVisual = false)
        {
            Ctx = pCtx;
            Radius = pRadius;
            Remaining = pDuration;
            TickEvery = pTickEvery > 0.05f ? pTickEvery : 0.05f;
            DomainVisual = pDomainVisual;
        }
    }
}
