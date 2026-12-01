
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SeedBurstSystem : AbilitySystem
    {
        internal SeedBurstSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool armed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            bool onBody = pCtx.Target != null && pCtx.Target.isAlive();
            Vector2 at = onBody ? pCtx.Target.current_position : pCtx.Center;
            float radius = onBody ? 2.6f : Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 8f);
            // 埋在体内的种子一旦长成，爆开时连人都被掀飞
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry)
                * (armed ? 0.32f : 0.12f) * (1f + pCtx.Stage * 0.08f);
            AbilityKit.AreaDamage(pCtx.Caster, at, radius, damage);
            AbilityKit.Knockback(pCtx.Caster, at, radius, armed ? 1.4f : 0.7f);
            if (armed)
            {
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2.5f + pCtx.Stage * 0.4f);
                if (pCtx.Stage >= 3)
                    // 藤蔓余势未消，还在往下钻
                    AbilityKit.AreaStatus(pCtx.Caster, at, radius, "poisoned", 3f);
            }
            else
            {
                // 先弹一粒种子进去，等它生根
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
        }
    }
}
