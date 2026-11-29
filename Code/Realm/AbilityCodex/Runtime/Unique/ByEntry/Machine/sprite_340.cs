// ============================================================
// 文件: sprite_340.cs
// 职责: 340 拆解：看穿结构弱点，一击让机械体散成零件。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>340 拆解：看穿结构弱点，一击让机械体散成零件。</summary>
    internal sealed class S340System : AbilitySystem
    {
        internal S340System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool weak = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.45f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (weak ? 0.4f : 0.18f) * pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 看清自身脆弱
        }
    }
}
