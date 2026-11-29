// ============================================================
// 文件: sprite_089.cs
// 职责: 089 百会：全身每一处都能发力，内圈重、外圈扫，二段意气催身，三段无一处安宁。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>089 百会：全身每一处都能发力，内圈重、外圈扫，二段意气催身，三段无一处安宁。</summary>
    internal sealed class S089System : AbilitySystem
    {
        internal S089System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 8f);
            float inner = Mathf.Clamp(radius * 0.65f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.05f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 0.5f); // 意到力至，越打越顺
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 周身无一处可歇，时时紧绷
        }
    }
}
