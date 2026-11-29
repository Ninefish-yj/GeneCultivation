// ============================================================
// 文件: sprite_016.cs
// 职责: 016 盐蚀：析出空气中的盐分结晶，令金属脆化、伤口剧痛，蚀下的生机反哺自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>016 盐蚀：析出空气中的盐分结晶，令金属脆化、伤口剧痛，蚀下的生机反哺自身。</summary>
    internal sealed class S016System : AbilitySystem
    {
        internal S016System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.13f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 盐晶附着，持续崩解
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身组织也被盐蚀，伤口难愈
        }
    }
}
