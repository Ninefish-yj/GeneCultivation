// ============================================================
// 文件: sprite_097.cs
// 职责: 097 万钧：一身重若山岳，内圈碎骨、外圈塌陷，二段扩及外围，三段行动维艰。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>097 万钧：一身重若山岳，内圈碎骨、外圈塌陷，二段扩及外围，三段行动维艰。</summary>
    internal sealed class S097System : AbilitySystem
    {
        internal S097System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float inner = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            float outer = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, inner, "stunned", 1.5f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, outer, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 落足处地面塌陷
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, outer, "weakened", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 体重过大，寸步维艰
        }
    }
}
