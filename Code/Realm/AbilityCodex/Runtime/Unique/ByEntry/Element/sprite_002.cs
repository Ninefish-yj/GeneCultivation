
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class TidalPullSystem : AbilitySystem
    {
        internal TidalPullSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 水位守恒：一处涨起必有一处落下。水从别处涌来，把这一片的人连根冲开，
            // 冲开的人越多，积水越厚，第二道浪就推得更远。
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f);
            int pushed = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.10f);
            if (pushed >= 2)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 1.15f, 0.8f);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.6f + pCtx.Stage * 0.4f);
            // 血液随水势涨落：涨潮时轻盈，退潮时乏力
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.04f), 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius * 0.6f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }
}
