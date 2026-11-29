// ============================================================
// 文件: sprite_069.cs
// 职责: 069 巨力：范围随蛮力扩大，三段关节承受不住。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>069 巨力：范围随蛮力扩大，三段关节承受不住。</summary>
    internal sealed class GiantStrengthSystem : AbilitySystem
    {
        internal GiantStrengthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.3f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }
}
