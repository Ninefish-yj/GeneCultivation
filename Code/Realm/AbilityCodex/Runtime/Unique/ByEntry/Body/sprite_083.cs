// ============================================================
// 文件: sprite_083.cs
// 职责: 083 千钧力：力能举鼎，一击荡平近前，二段震倒，三段自身筋骨不堪重负。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>083 千钧力：力能举鼎，一击荡平近前，二段震倒，三段自身筋骨不堪重负。</summary>
    internal sealed class S083System : AbilitySystem
    {
        internal S083System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.07f));
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.3f, 1.5f, 8f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 荡平后余力外扩
            }
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);   // 骨骼肌肉不堪重负
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);   // 时有断裂，力不能续
            }
        }
    }
}
