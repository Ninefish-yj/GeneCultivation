using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WrathPullSystem : AbilitySystem
    {
        internal WrathPullSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.8f, 1f);

            // 扬声挑衅：场上的敌意被牵到自己身上
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "rage", 3.5f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage);
            // 一个人扛下所有仇恨
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage * 1.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);

            // 队友越多，他身上压的敌意越沉
            bool swarmed = pCtx.Caster.getHealthRatio() < 0.6f;
            if (swarmed)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 7f);
            // 挑衅是不停的，敌人一直被他牵着走
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "rage", 0.9f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }
}
