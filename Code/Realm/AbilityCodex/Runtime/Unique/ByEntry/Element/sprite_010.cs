
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LeylineSystem : AbilitySystem
    {
        internal LeylineSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 唤醒脚下的地脉：地面沿大地的原有纹路拱起石脊、裂开沟谷。
            // 这是 Terrain 语义的落地——地形本身被改写，不只是打一圈伤害。
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.9f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage, 1f);

            // 石脊顶开站在上面的人，顶开得越多，脊背掀得越高
            int raised = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius * 0.8f, 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, damage * (0.10f + raised * 0.010f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);

            // 站在自己隆起的地脉上，石墙挡下正面来敌
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            // 每次调用都在身体里留下石纹，关节逐渐僵硬
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.5f);
        }
    }
}
