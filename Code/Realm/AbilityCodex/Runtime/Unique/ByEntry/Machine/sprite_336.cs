
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EmpSystem : AbilitySystem
    {
        internal EmpSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 电磁脉冲：以自身为源，贴身释放的冲击更强
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.06f), 1.6f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            float dist = Vector2.Distance(pCtx.Caster.current_position, pCtx.Center);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, dist < 2.5f ? 2.6f : 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }
}
