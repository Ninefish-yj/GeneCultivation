
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class IcicleSystem : AbilitySystem
    {
        internal IcicleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float blade = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 凝得越锋利越耗体温：先凝一根试手，第二发才把木盾钉成筛子。
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, blade, damage * 0.12f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, blade, "slowness", 1.5f);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, blade, damage * (0.30f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, blade, "frozen", 2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, blade * 1.5f, damage * 0.10f);
            // 每发一锥体感寒一分，冷到手指失去知觉
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 1.5f);
        }
    }
}
