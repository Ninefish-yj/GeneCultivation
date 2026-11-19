// ============================================================
// 文件: AbilitySystem.cs
// 职责: 单条超能的子系统基类。默认行为等价于旧版 EffectKind 结算，
//       独特条目按需覆写钩子，不再改公共 switch。
// ============================================================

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

        /// <summary>施法前确认条件；返回 false 取消本次施法（代价不扣）。</summary>
        internal virtual bool OnPrepare(AbilityCastContext pCtx)
        {
            return true;
        }

        /// <summary>默认结算：与旧版 AbilityCodexEffect.Execute 完全一致。</summary>
        internal virtual void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.ExecuteDefault(pCtx);
        }

        internal virtual void OnHit(AbilityCastContext pCtx, Actor pVictim) { }
        internal virtual void OnTick(AbilityCastContext pCtx, float pDt) { }
        internal virtual void OnExpire(AbilityCastContext pCtx) { }
    }
}
