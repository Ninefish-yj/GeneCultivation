
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WillOWispSystem : AbilitySystem
    {
        internal WillOWispSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            // 鬼火必落地成域，之后由 OnTick 持续灼魂
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            // 远处的鬼火循着生魂追过去
            if (pCtx.Target != null && Vector2.Distance(pCtx.Caster.current_position, pCtx.Center) > 3f)
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius * 0.9f, damage * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius * 0.9f, "burning", 1.2f);
            // 鬼火追到被标记的魂，爆发一次
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, damage * 0.08f);
        }
    }
}
