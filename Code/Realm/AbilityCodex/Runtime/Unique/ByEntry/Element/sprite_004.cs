
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FrostfallSystem : AbilitySystem
    {
        internal FrostfallSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 寒气来自自身热情：血越热（越愤怒）越是绝缘体，结不出霜来。
            float passion = pCtx.Caster.getHealthRatio();
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);

            if (passion > 0.7f)
            {
                // 情绪滚烫，铜锁上只挂一层水汽，降不了温
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
                return;
            }

            float chill = (0.7f - passion) * 2f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.4f + chill);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.08f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            // 用霜越多，对人的淡漠也越深
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "frozen", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
