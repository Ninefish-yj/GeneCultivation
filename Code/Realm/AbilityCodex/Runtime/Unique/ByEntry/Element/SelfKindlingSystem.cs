using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>薪火（第二律）：以自身为心，在脚下铺出定点火场，场内持续受灼；代价由承用者自付。</summary>
    internal sealed class SelfKindlingSystem : AbilitySystem
    {
        private const float SelfBurnRatio = 0.05f;
        private const float TickEvery = 0.75f;

        internal SelfKindlingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;

            // 自损体温：留 1 点血，绝不自杀。
            float maxHp = Mathf.Max(1f, caster.getMaxHealth());
            int burn = Mathf.RoundToInt(maxHp * SelfBurnRatio);
            int floor = Mathf.Max(1, Mathf.RoundToInt(caster.getHealth()) - 1);
            burn = Mathf.Clamp(burn, 0, floor);
            if (burn > 0) caster.changeHealth(-burn);

            // 火场固定在承用者脚下（不随人走，人离开后仍在烧）。
            var selfCtx = new AbilityCastContext(
                caster, caster, caster.current_position,
                pCtx.Entry, pCtx.System, pCtx.State, pCtx.Stage);
            AbilityKit.SpawnField(selfCtx,
                Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 5f),
                Mathf.Clamp(pCtx.Entry.Duration, 2f, 10f),
                TickEvery);

            AbilityKit.AreaDamage(caster, selfCtx.Center, pCtx.Entry.Radius,
                AbilityKit.DamageOf(caster, pCtx.Entry) * 0.5f);
            AbilityKit.AreaStatus(caster, selfCtx.Center, pCtx.Entry.Radius,
                "burning", pCtx.Entry.StatusDuration);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            float perTick = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, perTick);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, "burning", 1.6f);
        }
    }
}
