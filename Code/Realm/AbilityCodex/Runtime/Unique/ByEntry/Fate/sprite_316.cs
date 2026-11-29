// ============================================================
// 文件: sprite_316.cs
// 职责: 316 等价交换：用自身状态换攻击，换来多少就先付出多少。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>316 等价交换：用自身状态换攻击，换来多少就先付出多少。</summary>
    internal sealed class S316System : AbilitySystem
    {
        internal S316System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f); // 先付出的那一份
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }
}
