// ============================================================
// 文件: sprite_374.cs
// 职责: 374 映照：把敌人的属性映到自己身上，映得越多人越模糊。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>374 映照：把敌人的属性映到自己身上，映得越多人越模糊。</summary>
    internal sealed class S374System : AbilitySystem
    {
        internal S374System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 被映者失其强
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自我模糊
        }
    }
}
