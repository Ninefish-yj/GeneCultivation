using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ImmobilizeSystem : AbilitySystem
    {
        internal ImmobilizeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            // 冲到面前的人被「按住」得最死，远处的人反而好挣脱
            float dist = pCtx.Target != null ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Center) : 99f;
            bool close = dist <= 2.5f;
            float hold = (1.6f + pCtx.Stage * 0.6f) * (close ? 1.6f : 1f);

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", hold);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            // 屏息凝神：他自己也不敢动
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 0.5f);

            if (close)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.6f, 1.2f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 1.2f);
            }
        }
    }
}
