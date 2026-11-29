// ============================================================
// 文件: sprite_076.cs
// 职责: 076 裂骨：骨骼局部错位，以不可能的角度出招，二段定身，三段重组时剧痛。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>076 裂骨：骨骼局部错位，以不可能的角度出招，二段定身，三段重组时剧痛。</summary>
    internal sealed class S076System : AbilitySystem
    {
        internal S076System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 错位让身形难以捕捉
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 骨骼重组剧痛，几欲昏厥
        }
    }
}
