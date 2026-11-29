// ============================================================
// 文件: sprite_351.cs
// 职责: 351 电磁网：撒网困敌，网中电光不断。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>351 电磁网：撒网困敌，网中电光不断。</summary>
    internal sealed class S351System : AbilitySystem
    {
        internal S351System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 被电网缠身
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }
}
