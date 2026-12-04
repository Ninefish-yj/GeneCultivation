
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class GateSystem : AbilitySystem
    {
        internal GateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 开门：门的两端在落点与目标之间，自己真的一步跨过去
            bool gated = false;
            try { gated = AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S179] gate " + ex.Message); }

            Vector2 at = gated && pCtx.Caster != null ? pCtx.Caster.current_position : pCtx.Center;
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 1f);

            if (hasTarget)
            {
                // 门框立在敌人脚边：从门里挤出的气流把人推到一边
                AbilityKit.Knockback(pCtx.Caster, at, radius, 1.5f);
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 3f);
                // 记住门的另一端，方便再次穿行
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            else
            {
                // 没有目标就只开一扇原地门，白耗精神
                AbilityKit.AreaDamage(pCtx.Caster, at, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.6f);
            }

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", gated ? 2.4f : 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, at, radius, "stunned", 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            // 门开着的时候，门里的空间错位会拖慢穿过的人，也让同门的人喘口气
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "slowness", 1f);
        }
    }
}
