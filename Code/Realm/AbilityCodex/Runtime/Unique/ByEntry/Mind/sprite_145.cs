using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MindWallSystem : AbilitySystem
    {
        internal MindWallSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.3f, 6f);
            // 护壁被人试探过一次之后，第二次会加厚
            bool reinforced = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            AbilityKit.SelfStatus(pCtx.Caster, "shield", (5.5f + pCtx.Stage * 1.5f) * (reinforced ? 1.4f : 1f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.4f);
            // 蛊惑撞上护壁，碎在墙外
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);

            if (reinforced)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }

        // 护壁反震：打上来的力道被墙弹回一部分
        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.60f, 0.30f);
        }
    }
}
