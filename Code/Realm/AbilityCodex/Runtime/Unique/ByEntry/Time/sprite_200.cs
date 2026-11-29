// ============================================================
// 文件: sprite_200.cs
// 职责: 200 加速：主观时间加快，三段透支后加倍迟钝。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>200 加速：主观时间加快，三段透支后加倍迟钝。</summary>
    internal sealed class HasteSystem : AbilitySystem
    {
        internal HasteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f);
        }
    }
}
