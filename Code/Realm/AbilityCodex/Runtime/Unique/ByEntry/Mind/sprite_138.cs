using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MirroringSystem : AbilitySystem
    {
        internal MirroringSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.8f, 1f);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f + pCtx.Stage * 0.2f);
            // 满场都是残影：人分不清谁站哪儿，站位被洗乱
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 8);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f + pCtx.Stage * 0.5f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 0.9f);
            if (UnityEngine.Random.value < 0.4f)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.6f);
        }
    }
}
