using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RavenCourierSystem : AbilitySystem
    {
        internal RavenCourierSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 0f;
            bool far = dist > 4.5f;

            // 传信要一只，远距窃物要两只分头去
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, far ? 2 : 1, pCtx.Center);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);

            if (far)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.4f);
            }
            else
            {
                // 鸦群盘旋遮视线，近处的人被绕得抬不起头
                AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage * 0.6f, 1.1f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }
}
