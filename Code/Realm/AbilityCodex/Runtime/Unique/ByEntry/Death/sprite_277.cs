// ============================================================
// 文件: sprite_277.cs
// 职责: 277 听魂：向死者问路，情报到手便抽身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>277 听魂：向死者问路，情报到手便抽身。</summary>
    internal sealed class S277System : AbilitySystem
    {
        internal S277System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f); // 听完便隐入暗处
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 阴阳难辨，心神受损
        }
    }
}
