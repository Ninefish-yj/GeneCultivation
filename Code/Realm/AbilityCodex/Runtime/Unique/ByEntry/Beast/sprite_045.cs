using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EagleStrikeSystem : AbilitySystem
    {
        internal EagleStrikeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 6f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 0f;
            // 高处借不到力时只是扑了一下，借到高度才是致命一击
            bool dive = dist > 3.5f;

            AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                damage * ((dive ? 0.32f : 0.16f) + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, dive ? 2.2f : 1.1f);
            AbilityKit.Mark(pCtx, pCtx.Target);

            // 俯冲的冲击也砸在自己身上
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage);
        }
    }
}
