// ============================================================
// 文件: sprite_053.cs
// 职责: 053 蝙蝠回声：超声波扫过黑暗，靠回声勾出每个藏身者的轮廓。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>053 蝙蝠回声：超声波扫过黑暗，靠回声勾出每个藏身者的轮廓。</summary>
    internal sealed class S053System : AbilitySystem
    {
        internal S053System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f); // 回声在区域内反复折返
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 彻底失明，只余回声可依
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (pCtx.Stage >= 2 ? 0.04f : 0.02f)); // 高频震荡
        }
    }
}
