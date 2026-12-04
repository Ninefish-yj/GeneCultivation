using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class HallucinationSystem : AbilitySystem
    {
        internal HallucinationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.7f, 1f);

            // 心里本就有鬼的人，幻象最真
            bool broken = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.55f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned",
                (1.2f + pCtx.Stage * 0.4f) * (broken ? 1.6f : 1f));
            // 对着空处挥刀，连自己站在哪儿都分不清
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 8);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            // 幻象同样晃过他自己的眼睛
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);

            if (broken)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.6f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            // 真假分到最后，他自己也会失神一瞬
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 0.9f);
            if (UnityEngine.Random.value < 0.35f)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
