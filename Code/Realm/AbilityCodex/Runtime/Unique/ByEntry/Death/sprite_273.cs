// ============================================================
// 文件: sprite_273.cs
// 职责: 273 幽步：踏水无痕，三段时连存在感都被抹薄。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>273 幽步：踏水无痕，三段时连存在感都被抹薄。</summary>
    internal sealed class S273System : AbilitySystem
    {
        internal S273System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage;
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", duration);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Max(2f, duration * 0.6f)); // 身法带来出手节奏
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f), "slowness", 2f);
            }
        }
    }
}
