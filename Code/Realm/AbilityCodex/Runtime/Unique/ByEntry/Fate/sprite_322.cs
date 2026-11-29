// ============================================================
// 文件: sprite_322.cs
// 职责: 322 时来运转：运势在领域内整体反转，敌衰己盛。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>322 时来运转：运势在领域内整体反转，敌衰己盛。</summary>
    internal sealed class S322System : AbilitySystem
    {
        internal S322System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 运势反转不定
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
        }
    }
}
