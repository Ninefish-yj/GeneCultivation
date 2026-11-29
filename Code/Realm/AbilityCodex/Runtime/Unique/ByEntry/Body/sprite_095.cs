// ============================================================
// 文件: sprite_095.cs
// 职责: 095 不灭躯：伤口瞬间闭合，按缺失气血大幅回补，二段滋养同伴，三段神魂渐疲。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>095 不灭躯：伤口瞬间闭合，按缺失气血大幅回补，二段滋养同伴，三段神魂渐疲。</summary>
    internal sealed class S095System : AbilitySystem
    {
        internal S095System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.15f + missing * 0.25f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 不灭之力外溢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 肉身不朽，神魂渐疲记忆斑驳
        }
    }
}
