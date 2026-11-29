// ============================================================
// 文件: sprite_080.cs
// 职责: 080 巨盾：角质层在正面隆起成墙，二段压住来敌，三段背后全无防备。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>080 巨盾：角质层在正面隆起成墙，二段压住来敌，三段背后全无防备。</summary>
    internal sealed class S080System : AbilitySystem
    {
        internal S080System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f + pCtx.Stage * 0.5f); // 肉墙顶住攻势
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 转身极难，背后空虚
        }
    }
}
