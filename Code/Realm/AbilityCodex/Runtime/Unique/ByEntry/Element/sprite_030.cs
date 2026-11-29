// ============================================================
// 文件: sprite_030.cs
// 职责: 030 熔天：把高空云层化作坠落的火雨，铺天盖地覆盖大片战场。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>030 熔天：把高空云层化作坠落的火雨，铺天盖地覆盖大片战场。</summary>
    internal sealed class S030System : AbilitySystem
    {
        internal S030System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 首轮火雨坠地
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 遍地焦土，步履维艰
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 天火灼伤双眼，从此畏光
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }
}
