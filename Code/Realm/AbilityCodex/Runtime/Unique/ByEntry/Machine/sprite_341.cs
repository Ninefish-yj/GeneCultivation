// ============================================================
// 文件: sprite_341.cs
// 职责: 341 磁轨：借磁力把自己弹射出去，落地时震伤筋骨。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>341 磁轨：借磁力把自己弹射出去，落地时震伤筋骨。</summary>
    internal sealed class S341System : AbilitySystem
    {
        internal S341System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 反作用力震伤
        }
    }
}
