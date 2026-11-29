// ============================================================
// 文件: sprite_050.cs
// 职责: 050 野猪冲撞：低头猛冲不可转向，撞开一条血路后自己也停不下。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>050 野猪冲撞：低头猛冲不可转向，撞开一条血路后自己也停不下。</summary>
    internal sealed class S050System : AbilitySystem
    {
        internal S050System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage); // 冲势发起便难转向
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 只能撞到力尽为止
        }
    }
}
