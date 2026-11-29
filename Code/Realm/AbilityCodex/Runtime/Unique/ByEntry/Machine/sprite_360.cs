// ============================================================
// 文件: sprite_360.cs
// 职责: 360 液压：液压系统瞬间爆发，一击崩山，过后肢体受损。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>360 液压：液压系统瞬间爆发，一击崩山，过后肢体受损。</summary>
    internal sealed class S360System : AbilitySystem
    {
        internal S360System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 冲击震退
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 液压过载
        }
    }
}
