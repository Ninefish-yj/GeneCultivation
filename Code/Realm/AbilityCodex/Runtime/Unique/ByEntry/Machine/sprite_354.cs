
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MaglevFlightSystem : AbilitySystem
    {
        internal MaglevFlightSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 磁力飞行：真实升空换位，落点掀起的下洗气流推开敌人
            bool lifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage);
            Vector2 landing = lifted ? pCtx.Caster.current_position : pCtx.Center;
            AbilityKit.Knockback(pCtx.Caster, landing, 2.5f, 1.4f);
            if (lifted)
                AbilityKit.AreaDamage(pCtx.Caster, landing, 2f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }
}
