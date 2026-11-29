// ============================================================
// 文件: sprite_056.cs
// 职责: 056 蛛网陷阱：地面暗铺黏网，踏入者越挣越紧。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>056 蛛网陷阱：地面暗铺黏网，踏入者越挣越紧。</summary>
    internal sealed class S056System : AbilitySystem
    {
        internal S056System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f + pCtx.Stage); // 一踏入就先粘住
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f); // 网留在地上
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 9f); // 天地皆网，自己也在网中央
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 越挣越紧
        }
    }
}
