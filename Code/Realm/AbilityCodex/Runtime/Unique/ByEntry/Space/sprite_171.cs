// ============================================================
// 文件: sprite_171.cs
// 职责: 171 空间折叠：被动步履轻快；把一小片空间折起成域，落入者被困其中，越收越紧。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>171 空间折叠：被动步履轻快；把一小片空间折起成域，落入者被困其中，越收越紧。</summary>
    internal sealed class S171System : AbilitySystem
    {
        internal S171System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 折叠层彼此错位
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自己也险些被折入
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
