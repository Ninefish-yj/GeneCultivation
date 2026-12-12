using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>涅槃（第九律）：以寿数为薪，全场同时被灼，承用者本人回到完整。</summary>
    internal sealed class NirvanaSystem : AbilitySystem
    {
        internal NirvanaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            Vector2 center = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 4f, 7f);
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry);

            // 回到完整：补满自身气血（寿数代价由 AbilityCostEngine 已扣）。
            float maxHp = Mathf.Max(1f, caster.getMaxHealth());
            float missing = maxHp - caster.getHealth();
            if (missing > 0f) AbilityKit.SelfHeal(caster, missing);

            AbilityKit.AreaDamage(caster, center, radius, damage);
            AbilityKit.AreaStatus(caster, center, radius, "burning", pCtx.Entry.StatusDuration);
        }
    }
}
