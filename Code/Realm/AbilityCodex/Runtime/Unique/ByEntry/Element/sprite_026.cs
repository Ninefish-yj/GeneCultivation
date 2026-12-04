
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class IgniteSystem : AbilitySystem
    {
        internal IgniteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 隔空点燃"已有"的火种：身上本无火种的人，只能先被记上一点余温。
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2f + pCtx.Stage);
                return;
            }

            float wide = Mathf.Clamp(radius * 1.5f, 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, wide, damage * (0.20f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "burning", 4f + pCtx.Stage);
            // 火沿着落点烧开，脚下成一片火塘
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f);

            // 纵火欲反过来啃他
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "burning", 1.2f);
        }
    }
}
