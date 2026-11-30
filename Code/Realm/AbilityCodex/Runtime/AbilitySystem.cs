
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

        /// <summary>受击方反应：自己被命中时触发（格挡/反弹/免死/反扑）。
        /// 返回伤害倍率（0~1，1=不减免）；可在内部对 pAttacker 造成反弹/反击。
        /// 与 OnHit 正交：OnHit 是“我打中了谁”，OnStruck 是“谁打中了我”。</summary>
        internal virtual float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage) { return 1f; }

        internal virtual void OnTick(AbilityCastContext pCtx, float pDt) { }
        internal virtual void OnExpire(AbilityCastContext pCtx) { }
    }
}
