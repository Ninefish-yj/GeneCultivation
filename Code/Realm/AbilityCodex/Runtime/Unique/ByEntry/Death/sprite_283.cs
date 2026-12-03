
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeathMarkSystem : AbilitySystem
    {
        internal DeathMarkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                // 先落下死亡印记，等下一次才真正兑现
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.1f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.1f, "stunned", 2f);
            // 印记兑现时伤口难愈，被钉在原地
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f);
        }
    }
}
