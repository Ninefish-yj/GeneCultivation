
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MirrorReflectSystem : AbilitySystem
    {
        internal MirrorReflectSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), "stunned", 1.2f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 镜面：把明确的能量攻击大比例弹回，镜体自身吃一点
            float reduce = pIncomingDamage > pCtx.Caster.getMaxHealth() * 0.1f ? 0.45f : 0.65f;
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, reduce, 0.75f);
        }
    }
}
