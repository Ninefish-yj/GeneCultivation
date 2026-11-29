// ============================================================
// 文件: sprite_105.cs
// 职责: 105 透壁：视线穿墙预判伏击，隔墙先手并留下记号。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>105 透壁：视线穿墙预判伏击，隔墙先手并留下记号。</summary>
    internal sealed class S105System : AbilitySystem
    {
        internal S105System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.8f + pCtx.Stage * 0.5f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 隔墙先看见，先落记号
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 天下无墙，自身也无遮拦
        }
    }
}
