
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AntibacterialSystem : AbilitySystem
    {
        internal AntibacterialSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            // 免疫系全开：伤口自动封住，渗出的体液连病菌都活不下来
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + missing * 0.12f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2 || missing > 0.5f)
                // 反应过强的免疫系统让他自己也发起热来，动作更快但更脆
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage * 0.5f);
        }
    }
}
