// ============================================================
// 文件: sprite_025.cs
// 职责: 025 浊流：搅浑水流与视野，令依赖视线与净水的敌人陷入混乱。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>025 浊流：搅浑水流与视野，令依赖视线与净水的敌人陷入混乱。</summary>
    internal sealed class S025System : AbilitySystem
    {
        internal S025System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.06f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.9f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 眼中再无清浊
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 浊浪拍打
        }
    }
}
