using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class FoxCharmSystem : AbilitySystem
    {
        internal FoxCharmSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            float dist = pCtx.Target != null && pCtx.Target.isAlive()
                ? Vector2.Distance(pCtx.Caster.current_position, pCtx.Target.current_position)
                : 99f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.7f);
            // 辨不清方向的人会在原地乱走
            AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 6 + pCtx.Stage * 2);

            if (dist < 2.5f)
            {
                // 眼对眼时才真切：近处的人被夺神夺得更深
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.5f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            }
            else
            {
                // 隔得远只能牵着走，走不出这个圈
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
            }

            // 魅惑反噬：他自己的认知也开始飘忽
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage);
        }
    }
}
