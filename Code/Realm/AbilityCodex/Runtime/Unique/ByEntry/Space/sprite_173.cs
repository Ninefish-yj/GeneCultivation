// ============================================================
// 文件: sprite_173.cs
// 职责: 173 囚笼：空间闭合成牢，三段施法者也被关在外面。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>173 囚笼：空间闭合成牢，三段施法者也被关在外面。</summary>
    internal sealed class CageSystem : AbilitySystem
    {
        internal CageSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), "stunned", 1.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }
}
