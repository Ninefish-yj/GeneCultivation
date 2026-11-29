// ============================================================
// 文件: sprite_288.cs
// 职责: 288 招魂：借亡者经验与力量附身，三段时自我被众魂挤占。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>288 招魂：借亡者经验与力量附身，三段时自我被众魂挤占。</summary>
    internal sealed class S288System : AbilitySystem
    {
        internal S288System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), "weakened", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自我消隐
        }
    }
}
