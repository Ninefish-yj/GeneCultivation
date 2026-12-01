
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BanishSystem : AbilitySystem
    {
        internal BanishSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                // 先锁定目标的空间坐标，第二次才推得开
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }

            // 目标被推进空间夹层：人先被甩出去，再被冻在夹层边缘
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.6f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);

            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.6f);
            if (pCtx.Stage >= 3)
            {
                // 放逐要一直锁着门，他自己也脱不了力
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
            }
        }
    }
}
