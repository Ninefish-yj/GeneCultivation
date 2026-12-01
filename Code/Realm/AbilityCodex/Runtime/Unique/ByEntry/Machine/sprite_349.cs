
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MagneticGraspSystem : AbilitySystem
    {
        internal MagneticGraspSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 磁力抓取：锁住目标后隔空甩出去，落点再补控
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            if (pCtx.Target != null)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Target.current_position, 3f, 3f);
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }
}
