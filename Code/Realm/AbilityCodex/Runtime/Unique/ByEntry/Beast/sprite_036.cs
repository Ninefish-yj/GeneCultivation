using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GeckoTailSystem : AbilitySystem
    {
        internal GeckoTailSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            // 断下的肢体独立成活，替本体引开敌人
            int count = pCtx.Stage >= 3 ? 2 : 1;
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, pCtx.Center);

            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);

            // 伤得越重越想逃：残血时本体丢下断肢自己溜走
            if (pCtx.Caster.getHealthRatio() < 0.5f)
            {
                AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.4f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            // 断肢一边爬一边撕咬
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
        }
    }
}
