
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BodyDoubleSystem : AbilitySystem
    {
        internal BodyDoubleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);

            // 双身是真的分出实体：残血时宁可多分一个出来挡刀
            int count = pCtx.Caster.getHealthRatio() < 0.5f ? 2 : 1;
            Vector2? at = pCtx.Target != null && pCtx.Target.isAlive()
                ? pCtx.Target.current_position
                : (Vector2?)null;
            try { Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, at); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S188] body double " + ex.Message); }

            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);

            // 两个自己从两侧夹击：中间的人被挤得动不了
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);

            if (count > 1)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, anchor, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 0.7f);
        }
    }
}
