// ============================================================
// 文件: sprite_045.cs
// 职责: 045 鹰击：借高俯冲，一击极重，落地后旧伤与僵直一起找上门。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>045 鹰击：借高俯冲，一击极重，落地后旧伤与僵直一起找上门。</summary>
    internal sealed class S045System : AbilitySystem
    {
        internal S045System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 6f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 俯冲前先把落点锁死
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f); // 翼风压制
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 俯冲之猛也伤自身筋骨
        }
    }
}
