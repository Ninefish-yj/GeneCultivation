using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WorldForgetSystem : AbilitySystem
    {
        internal WorldForgetSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.8f, 1f);

            // 遗忘同样侵蚀他自己：越虚弱，被抹掉的部分越多
            bool eroded = pCtx.Caster.getHealthRatio() < 0.6f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened",
                (4f + pCtx.Stage) * (eroded ? 1.4f : 1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            // 忘了身边是谁，连站位都记错
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 10);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.6f);

            if (eroded)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
