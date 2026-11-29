// ============================================================
// 文件: sprite_004.cs
// 职责: 004 霜降：寒霜领域持续冻结，三段自身也结霜。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>004 霜降：寒霜领域持续冻结，三段自身也结霜。</summary>
    internal sealed class FrostfallSystem : AbilitySystem
    {
        internal FrostfallSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 3.5f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
