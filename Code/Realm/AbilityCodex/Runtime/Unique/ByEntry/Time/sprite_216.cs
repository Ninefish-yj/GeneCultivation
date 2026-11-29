// ============================================================
// 文件: sprite_216.cs
// 职责: 216 生命倒计时：寿元飞速流逝，衰弱与毒素提前到来。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>216 生命倒计时：寿元飞速流逝，衰弱与毒素提前到来。</summary>
    internal sealed class S216System : AbilitySystem
    {
        internal S216System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3.5f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 生命沙漏倾泻
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 4f); // 自己的寿元也在倒计时
        }
    }
}
