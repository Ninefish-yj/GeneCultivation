// ============================================================
// 文件: sprite_032.cs
// 职责: 032 雷劫：引天雷连续轰击一处，雷数与施法者的决绝程度成正比。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>032 雷劫：引天雷连续轰击一处，雷数与施法者的决绝程度成正比。</summary>
    internal sealed class S032System : AbilitySystem
    {
        internal S032System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 6f);
            for (int i = 0; i < pCtx.Stage; i++) // 一劫强过一劫
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + i * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.8f, 1.2f, 9f), "weakened", 3f); // 余波震散
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 雷停人忘
        }
    }
}
