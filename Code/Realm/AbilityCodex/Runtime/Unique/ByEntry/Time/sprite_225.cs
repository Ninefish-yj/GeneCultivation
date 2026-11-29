// ============================================================
// 文件: sprite_225.cs
// 职责: 225 时光倒错：制造时间悖论，让目标的存在因自相矛盾而崩解。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>225 时光倒错：制造时间悖论，让目标的存在因自相矛盾而崩解。</summary>
    internal sealed class S225System : AbilitySystem
    {
        internal S225System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.5f); // 存在开始矛盾
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f); // 自身存在动摇
        }
    }
}
