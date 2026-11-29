// ============================================================
// 文件: sprite_073.cs
// 职责: 073 灵敏：能把身体扭到常人做不到的角度，二段借扭转之力反击，三段始终紧绷。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>073 灵敏：能把身体扭到常人做不到的角度，二段借扭转之力反击，三段始终紧绷。</summary>
    internal sealed class S073System : AbilitySystem
    {
        internal S073System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f + pCtx.Stage * 0.7f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.5f); // 扭转的余力顺势出手
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 身体绷到极限，无法放松
        }
    }
}
