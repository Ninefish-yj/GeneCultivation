// ============================================================
// 文件: sprite_183.cs
// 职责: 183 空间跃迁：被动周身错位；瞬间传送到远处，落点撕开一圈冲击并甩开追兵。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>183 空间跃迁：被动周身错位；瞬间传送到远处，落点撕开一圈冲击并甩开追兵。</summary>
    internal sealed class S183System : AbilitySystem
    {
        internal S183System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 落点冲击震住近敌
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 转瞬即至，原地空间滞后
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 跃迁迷失方向，易错投险地
        }
    }
}
