// ============================================================
// 文件: sprite_086.cs
// 职责: 086 通背：力从背部反向发出，角度无从预判，二段回震催身，三段常误伤自己。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>086 通背：力从背部反向发出，角度无从预判，二段回震催身，三段常误伤自己。</summary>
    internal sealed class S086System : AbilitySystem
    {
        internal S086System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.06f));
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage * 0.5f); // 背力回震，反倒催动自身
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 力向难控，时时误伤自己
        }
    }
}
