
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class LightningRodSystem : AbilitySystem
    {
        internal LightningRodSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);

            // 引雷针要先把雷"引到自己身上"才能导出去：第一下只立杆、留记号，
            // 第二下才有雷可导。没有雷的天，他只能站着挨晒。
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.8f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, damage * 0.05f);
                return;
            }

            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);
            // 白光顺着手臂爬出去，把周围的人震开
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f);
        }
    }
}
