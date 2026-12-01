using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class MoltSystem : AbilitySystem
    {
        internal MoltSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float hp = pCtx.Caster.getHealthRatio();
            float maxHp = pCtx.Caster.getMaxHealth();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            bool desperate = hp < 0.45f;

            // 蜕掉旧皮：毒雾、束缚、灼烧一并留在皮里
            AbilityKit.SelfHeal(pCtx.Caster, maxHp * ((desperate ? 0.16f : 0.1f) + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.4f);

            if (desperate)
            {
                // 濒死时蜕得彻底，整个人从原地滑走，只留一张空皮
                AbilityShift.ShiftForAbility(pCtx.Caster, pCtx.Target, pCtx.Center, pCtx.Entry);
                AbilityKit.SelfHeal(pCtx.Caster, maxHp * 0.06f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.4f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            }

            // 每蜕一次，新皮就更薄
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
