// ============================================================
// 文件: sprite_233.cs
// 职责: 233 生长：催生力场持续愈合，三段催生透支自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>233 生长：催生力场持续愈合，三段催生透支自身。</summary>
    internal sealed class GrowthSystem : AbilitySystem
    {
        internal GrowthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.06f + pCtx.Stage * 0.02f));
        }
    }
}
