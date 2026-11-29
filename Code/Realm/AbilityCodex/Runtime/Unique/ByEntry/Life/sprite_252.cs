// ============================================================
// 文件: sprite_252.cs
// 职责: 252 生命循环：伤与愈在身上往复，缺口越大补得越快；三段困在循环里难以前进。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>252 生命循环：伤与愈在身上往复，缺口越大补得越快；三段困在循环里难以前进。</summary>
    internal sealed class S252System : AbilitySystem
    {
        internal S252System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + missing * 0.1f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + missing * 0.16f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 二段：循环补上一层壳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 循环难破，难以真正前进
        }
    }
}
