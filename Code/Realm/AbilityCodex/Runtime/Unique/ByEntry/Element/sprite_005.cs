
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class StillwaterMirrorSystem : AbilitySystem
    {
        internal StillwaterMirrorSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 6f);

            // 镜中映出的是此地的过去：先"记下"目标，第二次才照见它当初的破绽。
            bool mirrored = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            // 水面绝对静止如镜：镜面挡下正面来的力，并把力原样折回去。
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage + (mirrored ? 2f : 0f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);

            if (mirrored)
            {
                // 照见过的人，镜面把"过去的那一下"原样还回去
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            // 盯得太久，过去反冲进记忆，连自己也僵在原地
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 1.2f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            // 镜面把来力折回去：减伤 45%，并把 55% 原样弹给攻击者。
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.55f, 0.55f);
        }
    }
}
