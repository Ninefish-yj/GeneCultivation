
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class SeedVaultSystem : AbilitySystem
    {
        internal SeedVaultSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // 体内种子库直接催生出活物
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry,
                pCtx.Stage, pCtx.Center);
            bool seeded = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            // 种子落地成一片苗床，先长藤再长别的
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            if (seeded)
            {
                // 埋下的种子发作了：藤蔓从皮下钻出
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.4f);
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            }
        }
    }
}
