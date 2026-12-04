using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class NightmareSystem : AbilitySystem
    {
        internal NightmareSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.3f, 6.5f);
            // 已在崩溃边缘的人，梦一压下去就醒不过来
            bool trapped = pCtx.Target != null && pCtx.Target.isAlive()
                && pCtx.Target.getHealthRatio() < 0.5f;
            float depth = trapped ? 1.5f : 1f;

            AbilityKit.SpawnField(pCtx, radius, 2f + pCtx.Stage * 0.6f, 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", (2.4f + pCtx.Stage * 0.6f) * depth);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            // 梦魇会蔓延到他自己的睡眠
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f + pCtx.Stage * 0.8f);

            if (trapped)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.3f, 6.5f);
            // 梦里惊叫挣扎，却怎么也醒不过来
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "stunned", 0.9f);
        }
    }
}
