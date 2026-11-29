// ============================================================
// 文件: sprite_232.cs
// 职责: 232 愈伤：伤越重愈合越多，三段以自身虚弱换治疗。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>232 愈伤：伤越重愈合越多，三段以自身虚弱换治疗。</summary>
    internal sealed class HealingTouchSystem : AbilitySystem
    {
        internal HealingTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.35f + missing * 0.65f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), amount * (0.8f + pCtx.Stage * 0.15f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(2f, pCtx.Entry.Duration));
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
