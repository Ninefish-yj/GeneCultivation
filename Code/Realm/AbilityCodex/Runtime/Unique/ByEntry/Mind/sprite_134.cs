using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DistractionSystem : AbilitySystem
    {
        internal DistractionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            Vector2 casterPos = pCtx.Caster.current_position;
            Vector2 threat = pCtx.Target != null && pCtx.Target.isAlive()
                ? pCtx.Target.current_position : pCtx.Center;

            // 种下杂念的同时自己后撤半步，制造「他刚才走神了」的假象（真实位移）
            Vector2 away = casterPos - threat;
            if (away.sqrMagnitude < 0.01f) away = new Vector2(-1f, 0f);
            away.Normalize();
            float backstep = 2.2f + pCtx.Stage * 0.4f;
            Vector2 landing;
            if (AbilityShift.TryPickLanding(pCtx.Caster, casterPos + away * 4.5f, backstep, true, out landing))
                AbilityShift.TryShiftTo(pCtx.Caster, landing, true);

            // 杂念刺入的深度取决于距离：贴脸时那一瞬的迟滞最明显
            float dist = pCtx.Target != null ? Vector2.Distance(casterPos, threat) : 99f;
            float delay = dist <= 3f ? 1.7f : 1.0f;
            AbilityKit.AreaStatus(pCtx.Caster, threat, 2.2f + pCtx.Stage * 0.3f, "stunned", delay + pCtx.Stage * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.6f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, threat, 3f, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, threat, 3.2f, "slowness", 3f);
            }
        }
    }
}
