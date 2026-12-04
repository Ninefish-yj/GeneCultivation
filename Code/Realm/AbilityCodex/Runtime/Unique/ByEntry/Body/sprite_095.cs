
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>不灭躯：焦黑的皮肤瞬间新生，一步步从火里走出来；事后要睡到像死过去。</summary>
    internal sealed class IndestructibleBodySystem : AbilitySystem
    {
        internal IndestructibleBodySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);

            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * (0.15f + missing * 0.25f + pCtx.Stage * 0.03f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 2f + pCtx.Stage * 0.4f, 1f);

            // 半只脚已经踏进死地的人，反而烧得更亮（血量分支，非 Stage）
            if (missing > 0.6f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 0.4f);
            else
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, anchor, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.015f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 18f, 0.12f);
        }
    }
}
