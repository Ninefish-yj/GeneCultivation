
namespace Code.Realm.AbilityCodex
{
    internal class AbilitySystem
    {
        internal readonly string Id;
        internal readonly AbilityCodexEntry Entry;

        internal AbilitySystem(AbilityCodexEntry pEntry)
        {
            Entry = pEntry;
            Id = pEntry != null ? pEntry.Id : null;
        }

        internal virtual bool OnPrepare(AbilityCastContext pCtx)
        {
            return true;
        }

        internal virtual void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.ExecuteDefault(pCtx);
        }

        internal virtual void OnHit(AbilityCastContext pCtx, Actor pVictim) { }
        internal virtual void OnTick(AbilityCastContext pCtx, float pDt) { }
        internal virtual void OnExpire(AbilityCastContext pCtx) { }
    }
}
