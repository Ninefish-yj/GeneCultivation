// ============================================================
// 文件: sprite_003.cs
// 职责: 003 引雷针：标记引雷，三段自身也被雷击。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>003 引雷针：标记引雷，三段自身也被雷击。</summary>
    internal sealed class LightningRodSystem : AbilitySystem
    {
        internal LightningRodSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); return; }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }
    }
}
