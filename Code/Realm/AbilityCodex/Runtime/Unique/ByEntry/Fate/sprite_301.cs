// ============================================================
// 文件: sprite_301.cs
// 职责: 301 押注：押上筹码与命运对赌，赢面随段位变大，输面也一样。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>301 押注：押上筹码与命运对赌，赢面随段位变大，输面也一样。</summary>
    internal sealed class S301System : AbilitySystem
    {
        internal S301System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool win = Random.value < 0.5f + pCtx.Stage * 0.1f;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (win)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f); // 押注落空
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            }
        }
    }
}
