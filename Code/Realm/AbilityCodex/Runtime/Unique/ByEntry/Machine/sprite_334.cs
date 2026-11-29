// ============================================================
// 文件: sprite_334.cs
// 职责: 334 念力操控：以精神力拆装机械，操控越深精神越痛。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>334 念力操控：以精神力拆装机械，操控越深精神越痛。</summary>
    internal sealed class S334System : AbilitySystem
    {
        internal S334System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 精神被机械反噬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
        }
    }
}
