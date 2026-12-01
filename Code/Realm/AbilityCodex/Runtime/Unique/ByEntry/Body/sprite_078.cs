
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>钢牙：牙与指甲硬化如钢，咬碎兵器也咬下血肉；代价是牙床先遭殃。</summary>
    internal sealed class SteelTeethSystem : AbilitySystem
    {
        internal SteelTeethSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 必须贴身：够不着就先扑上去（距离分支，非 Stage）
            bool atGrip = pCtx.Target != null
                && Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position) <= 2f;
            if (!atGrip && pCtx.Target != null)
                AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                damage * (atGrip ? 0.30f + pCtx.Stage * 0.06f : 0.15f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
