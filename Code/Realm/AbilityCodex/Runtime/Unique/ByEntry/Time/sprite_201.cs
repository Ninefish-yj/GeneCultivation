
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BreathReturnSystem : AbilitySystem
    {
        internal BreathReturnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            // 短时回溯场：OnTick 里持续把伤势"退回去"
            AbilityKit.SpawnField(pCtx, radius, 2f + pCtx.Stage * 0.3f, 0.6f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.15f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            // 非阶段差异：伤得越重，回溯越深，还额外借来一层护体
            if (missing > 0.45f)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, pCtx.Caster.getMaxHealth() * 0.06f);
            }
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f);
        }
    }
}
