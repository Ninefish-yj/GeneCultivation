
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class WindCorridorSystem : AbilitySystem
    {
        internal WindCorridorSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);

            // 风道一旦成型必须沿路径走完全程：贴着弧线的人被一路卷走、换了位置，
            // 卷动的人越多，风道里的势能越足，后面推得越狠。
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.8f);
            int dragged = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f + dragged * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);

            // 呼吸被风道节奏牵着走，风急则喘
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
