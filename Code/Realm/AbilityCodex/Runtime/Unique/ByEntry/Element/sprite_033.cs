
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ReturnToDustSystem : AbilitySystem
    {
        internal ReturnToDustSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.04f), 1.2f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 让一片区域内所有物质加速崩解为尘土：地形本身被改写（Terrain 语义）。
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 1.0f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);

            // 结构越复杂崩得越快：先"看清"它一次，第二次才是真正的归尘。
            float complex = 1f;
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
                complex = 1.6f;
            else
                AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.14f * complex);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f);

            // 尘埃落回自己身上，反倒养出一点生气；咳血的事另算
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, damage * 0.12f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
