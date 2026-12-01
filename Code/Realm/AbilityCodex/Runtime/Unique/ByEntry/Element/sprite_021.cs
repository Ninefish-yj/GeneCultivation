
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BoilingBloodSystem : AbilitySystem
    {
        private const string MorphAssetFireElemental = "fire_elemental";

        internal BoilingBloodSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();

            // 血烧开换力量：越接近濒死，沸得越猛，但沸腾有时限。
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3.5f + missing * 3f + pCtx.Stage, 2f, 9f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.04f));

            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);

            // 自身化身：血沸到极处整个人化成火，走完这一程才变回来。
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f);
                float morphDuration = Mathf.Max(pCtx.Entry.Duration, 3f) + pCtx.Stage;
                if (Code.Realm.Prototype.TemporaryMorph.Morph(pCtx.Caster, MorphAssetFireElemental))
                    AbilityKit.SpawnField(pCtx, pCtx.Entry.Radius, morphDuration, 1f);
            }
        }

        internal override void OnExpire(AbilityCastContext pCtx)
        {
            Code.Realm.Prototype.TemporaryMorph.Revert(pCtx.Caster);
            // 沸点一过就全身痉挛，之后虚弱得像大病一场
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
