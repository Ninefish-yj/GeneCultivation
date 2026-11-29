// ============================================================
// 文件: sprite_352.cs
// 职责: 352 能量刃：能量凝成实质之刃，切割万物，刃散人虚。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>352 能量刃：能量凝成实质之刃，切割万物，刃散人虚。</summary>
    internal sealed class S352System : AbilitySystem
    {
        internal S352System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 能量被抽干
        }
    }
}
