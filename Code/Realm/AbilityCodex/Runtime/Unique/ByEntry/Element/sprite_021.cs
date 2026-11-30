
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S021System : AbilitySystem
    {
        private const string MorphAssetFireElemental = "fire_elemental";

        internal S021System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3.5f + missing * 2.5f + pCtx.Stage, 2f, 9f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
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
        }
    }
}
