// ============================================================
// 文件: sprite_226.cs
// 职责: 226 逆流：区域时间整体倒流，攻势被推回，万物逆行。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>226 逆流：区域时间整体倒流，攻势被推回，万物逆行。</summary>
    internal sealed class S226System : AbilitySystem
    {
        internal S226System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.9f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 顺势退回
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 攻势被推回
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 自己也归初，记忆清零
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 倒流之力磨伤追兵
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f + pCtx.Stage * 0.1f);
        }
    }
}
