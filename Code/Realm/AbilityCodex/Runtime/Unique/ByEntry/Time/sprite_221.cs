// ============================================================
// 文件: sprite_221.cs
// 职责: 221 时光倒流：逆转已经发生的创伤，按缺失生命大幅回复。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>221 时光倒流：逆转已经发生的创伤，按缺失生命大幅回复。</summary>
    internal sealed class S221System : AbilitySystem
    {
        internal S221System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + missing * 0.25f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 同袍也回到未伤之时
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 恍惚于虚实之间
        }
    }
}
