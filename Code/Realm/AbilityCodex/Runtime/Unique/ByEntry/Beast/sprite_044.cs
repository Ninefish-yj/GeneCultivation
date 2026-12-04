using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SwarmSystem : AbilitySystem
    {
        internal SwarmSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            // 敌人越虚，蜂群越是穷追：伤重的多分一窝
            bool weak = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f;
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, weak ? 3 : 2, pCtx.Center);

            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f + pCtx.Stage * 0.5f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 0.8f);

            // 收蜂时他也被蜇得满头包
            if (pCtx.Stage >= 2 || weak)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 4f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "poisoned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
