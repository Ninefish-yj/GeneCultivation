
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class QuicksandSystem : AbilitySystem
    {
        internal QuicksandSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);

            // 固态地面短暂失去支撑力：陷进去的人不是变慢，是根本拔不出脚。
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.6f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f);
            // 脚下石板忽然变软，站不稳的人被推得趔趄
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 0.8f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            // 他自己也随时在"下陷"，站得越久越难抬脚
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slow", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
