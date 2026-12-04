using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>无相：身形随时可改，靠墙一贴就成了石柱；分神便退回原形。</summary>
    internal sealed class FormlessSystem : AbilitySystem
    {
        internal FormlessSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f),
                2.5f + pCtx.Stage * 0.6f, 1f);

            // 换了张皮，位置也换了：周围人再也认不准哪个才是他
            int scrambled = AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius);
            if (scrambled > 0)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage * 0.5f);
            else
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.3f);

            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            Vector2 anchor = AbilityKit.AnchorOf(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, anchor,
                Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f), "weakened", 0.8f);
        }
    }
}
