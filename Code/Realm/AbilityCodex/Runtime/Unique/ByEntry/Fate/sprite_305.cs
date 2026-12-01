
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class AuspiceSystem : AbilitySystem
    {
        internal AuspiceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float max = pCtx.Caster.getMaxHealth();
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            // 庇护会连带护住身边同伴。
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Caster.current_position, radius, max * 0.03f);
            if (missing > 0.45f)
            {
                // 濒危时庇护更厚，这也是"逢凶化吉一次"。
                AbilityKit.SelfHeal(pCtx.Caster, max * 0.07f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }
    }
}
