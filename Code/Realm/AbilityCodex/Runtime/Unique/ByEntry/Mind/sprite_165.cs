using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AllMindsSystem : AbilitySystem
    {
        internal AllMindsSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.7f, 1f);

            // 自己太弱时，会被众人的意识冲散
            bool overwhelmed = pCtx.Caster.getHealthRatio() < 0.5f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                (1.3f + pCtx.Stage * 0.4f) * (overwhelmed ? 1.5f : 1f));
            // 万众一心：同伴的意志被托起来
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.06f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 0.8f);
            // 杀意被共享后稀释
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage);

            if (overwhelmed)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 0.8f);
            }

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.7f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, anchor, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
