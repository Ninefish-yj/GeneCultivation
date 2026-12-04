
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PurifySystem : AbilitySystem
    {
        internal PurifySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            bool onPatient = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster;
            Vector2 at = onPatient ? pCtx.Target.current_position : pCtx.Center;
            float radius = onPatient ? 2.0f : Mathf.Clamp(pCtx.Entry.Radius * 1.15f + pCtx.Stage * 0.2f, 1.6f, 8.5f);
            // 按住胸口把毒抽出来，愈合随之发生
            AbilityKit.AreaHeal(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.12f));
            // 抽出的毒污在脚下散开，形成一片短暂的净化场
            AbilityKit.SpawnField(pCtx, radius * 0.8f, 3f + pCtx.Stage * 0.5f, 0.8f);
            if (missing > 0.4f)
            {
                // 吸得越多，毒越往自己身上走
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 2f + pCtx.Stage);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            }
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaHeal(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
