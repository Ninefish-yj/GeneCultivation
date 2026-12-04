
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class EyeOfTheWorldSystem : AbilitySystem
    {
        internal EyeOfTheWorldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 1.8f, 9f);

            // 与世界合一：整片地界都成了他的眼睛，也成了他的手脚。
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);

            // 世界托着他，也顺手把周围的同伴一起托住。
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, pCtx.Caster.getMaxHealth() * 0.04f);

            // 差点找不回"我"是谁——心神被世界吞掉的那一瞬会整个僵住。
            if (pCtx.Caster.getHealthRatio() < 0.4f)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f);
            AbilityKit.AreaStatus(pCtx.Caster, anchor, radius, "weakened", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
