// ============================================================
// 文件: sprite_099.cs
// 职责: 099 肉身成圣：凡躯升华，攻防同臻极致，二段圣躯震荡，三段尘埃未尽留一线瑕疵。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>099 肉身成圣：凡躯升华，攻防同臻极致，二段圣躯震荡，三段尘埃未尽留一线瑕疵。</summary>
    internal sealed class S099System : AbilitySystem
    {
        internal S099System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + pCtx.Stage * 0.02f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 圣躯震荡，万法归身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 尘埃未尽，圣躯仍有一线瑕疵
        }
    }
}
