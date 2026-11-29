// ============================================================
// 文件: sprite_140.cs
// 职责: 140 共鸣痛：只与活着的伤者共鸣，痛觉放大同时分一份到自己身上。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>140 共鸣痛：只与活着的伤者共鸣，痛觉放大同时分一份到自己身上。</summary>
    internal sealed class S140System : AbilitySystem
    {
        internal S140System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool shared = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.6f;
            float pain = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (shared ? 0.28f : 0.16f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, pain); // 痛觉被成倍放大
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.8f); // 分走的那一份痛
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 痛感持续放大
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 痛到失神
        }
    }
}
