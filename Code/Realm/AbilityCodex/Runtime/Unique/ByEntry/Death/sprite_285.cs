
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class UndeadLegionSystem : AbilitySystem
    {
        internal UndeadLegionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            // 一次唤醒大量尸体；战场越惨烈，能站起来的越多
            int count = 1 + pCtx.Stage;
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
                count += 1;
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, pCtx.Center);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius * 0.9f, "weakened", 1.4f);
        }
    }
}
