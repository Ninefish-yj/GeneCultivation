
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EmberKindleSystem : AbilitySystem
    {
        internal EmberKindleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.4f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 全新物体上一星火也点不着：第一次只在目标身上留下"余温"，
            // 第二次才从灰底翻出红来。这就是"只能点燃曾燃烧过的东西"。
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "burning", 1.5f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.24f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage * 0.5f);
            AbilityKit.SpawnField(pCtx, Mathf.Max(1.8f, pCtx.Entry.Radius * 0.8f), 3f + pCtx.Stage * 0.5f, 0.9f);
            if (pCtx.Stage >= 2)
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Max(1.5f, pCtx.Entry.Radius * 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.04f + pCtx.Stage * 0.02f));
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.2f);
        }
    }
}
