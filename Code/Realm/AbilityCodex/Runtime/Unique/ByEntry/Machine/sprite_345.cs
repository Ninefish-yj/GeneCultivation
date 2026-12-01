
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SteamSystem : AbilitySystem
    {
        internal SteamSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 蒸汽：喷汽把自己推走，同时用余汽烫开并推开敌人
            bool shifted = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            Vector2 origin = shifted ? pCtx.Caster.current_position : pCtx.Center;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.3f, 6f);
            AbilityKit.Knockback(pCtx.Caster, origin, radius, 1.8f);
            AbilityKit.AreaStatus(pCtx.Caster, origin, radius, "burning", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, origin, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
        }
    }
}
