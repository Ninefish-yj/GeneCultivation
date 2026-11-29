// ============================================================
// 文件: sprite_130.cs
// 职责: 130 灵魂透视：视线穿透肉体直视灵魂，伤其本源而反哺自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>130 灵魂透视：视线穿透肉体直视灵魂，伤其本源而反哺自身。</summary>
    internal sealed class S130System : AbilitySystem
    {
        internal S130System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.3f + pCtx.Stage * 0.05f));
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f); // 直视灵魂，反哺自身
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 也照见自己灵魂的阴暗
        }
    }
}
