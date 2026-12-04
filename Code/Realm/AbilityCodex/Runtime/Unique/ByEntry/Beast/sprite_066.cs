using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BeastKingSystem : AbilitySystem
    {
        internal BeastKingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            // 自己越狼狈，越要把四面八方的兽都喊来压场
            bool desperate = pCtx.Caster.getHealthRatio() < 0.5f;
            int count = desperate ? 3 : 1 + pCtx.Stage / 2;

            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, count, pCtx.Center);
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage, 1.4f, true);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);

            if (desperate)
            {
                // 兽王垂死，群兽反而更疯
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2f + pCtx.Stage * 0.5f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.08f);
            }
            else
            {
                // 王威犹在：压得强者也得低头
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 1.6f);
            }

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 10f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1.5f);
        }
    }
}
