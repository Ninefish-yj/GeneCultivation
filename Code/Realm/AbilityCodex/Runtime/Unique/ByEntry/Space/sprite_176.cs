
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ProjectionSystem : AbilitySystem
    {
        internal ProjectionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 投影不是幻象：它真能被召唤出来站在敌阵里替本体挨打
            int count = pCtx.Caster.getHealthRatio() < 0.4f ? 2 : 1;
            Vector2? at = hasTarget ? pCtx.Target.current_position : (Vector2?)null;
            try { Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, at); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S176] projection " + ex.Message); }

            // 本体与投影共享感知：敌人被钉上坐标，投影才追得准
            if (hasTarget) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);

            // 维持投影要分神：本体注意力涣散
            AbilityKit.SelfStatus(pCtx.Caster, count > 1 ? "slowness" : "dodge", 2.5f + pCtx.Stage * 0.4f);
        }
    }
}
