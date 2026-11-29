// ============================================================
// 文件: sprite_011.cs
// 职责: 011 沸点：液体一触即沸，蒸发的热量再爆开一圈。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>011 沸点：液体一触即沸，蒸发的热量再爆开一圈。</summary>
    internal sealed class S011System : AbilitySystem
    {
        internal S011System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.5f, 1.2f, 9f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f); // 蒸汽外爆
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f); // 体内之水也欲沸腾
        }
    }
}
