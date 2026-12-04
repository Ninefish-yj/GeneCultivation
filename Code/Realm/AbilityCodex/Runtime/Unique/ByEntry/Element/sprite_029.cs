
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BlackIceSystem : AbilitySystem
    {
        internal BlackIceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 一层温度极低、看不见的薄冰：透明度极高，踩上去才知道。
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 1.2f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.05f);

            // 薄冰上接连滑倒——位移就是这一条的硬证据
            int slid = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.8f);
            if (slid > 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f);

            // 极寒伤及自身经脉，关节刺痛、行动僵硬
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
