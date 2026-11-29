// ============================================================
// 文件: sprite_023.cs
// 职责: 023 霜噬：以自身血液为引，在敌人身上结出不断蔓延的冻伤。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>023 霜噬：以自身血液为引，在敌人身上结出不断蔓延的冻伤。</summary>
    internal sealed class S023System : AbilitySystem
    {
        internal S023System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 冻伤顺着血脉蔓延
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 自身血液也带寒，畏冷如畏死
        }
    }
}
