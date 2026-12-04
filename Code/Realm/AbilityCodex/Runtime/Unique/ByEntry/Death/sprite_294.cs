
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class UndeadScourgeSystem : AbilitySystem
    {
        internal UndeadScourgeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.5f, 2f, 9f);
            // 亡灵天灾：一次唤醒无边亡者；战场越惨烈，爬出来的越多
            int count = 1 + pCtx.Stage;
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
                count += 1;
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, pCtx.Center);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.4f);
            // 统御天灾让他自己也被死亡侵蚀
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.8f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius * 0.9f, "weakened", 1.2f);
        }
    }
}
