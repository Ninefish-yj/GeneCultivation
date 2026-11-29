// ============================================================
// 文件: sprite_038.cs
// 职责: 038 熊罴之力：双臂暴涨换蛮力，力起时近乎失控。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>038 熊罴之力：双臂暴涨换蛮力，力起时近乎失控。</summary>
    internal sealed class S038System : AbilitySystem
    {
        internal S038System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage); // 血性上头
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f)); // 一击崩岩
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 身形巨化、精细尽失
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 力起失控，周围一同被掀翻
            }
        }
    }
}
