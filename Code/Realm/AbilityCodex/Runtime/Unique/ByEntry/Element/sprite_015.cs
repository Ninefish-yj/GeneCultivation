
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MiasmaSystem : AbilitySystem
    {
        internal MiasmaSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 毒雾同样侵蚀自己：血越差，吐出来的雾反而越浓，这是它最不讲道理的地方。
            float taint = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.08f) * (0.85f + taint * 0.35f), 1.2f, 9f);

            // 从自身呼出一团缓慢扩散的毒雾：雾贴地爬，走得越慢吸得越多。
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 2.5f + taint);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);

            // 毒雾同样侵蚀自己，用后连咳数日
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.08f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "poisoned", 1.6f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.4f);
        }
    }
}
