// ============================================================
// 文件: sprite_021.cs
// 职责: 021 沸血：让血液短暂沸腾换取速度与力，伤得越重烧得越旺；三段肉身化作人形烈焰，临时变身原版火元素。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>021 沸血：让血液短暂沸腾换取速度与力，伤得越重烧得越旺；三段肉身化作人形烈焰，临时变身原版火元素。</summary>
    internal sealed class S021System : AbilitySystem
    {
        // 三段变身借用的原版火元素单位
        private const string MorphAssetFireElemental = "fire_elemental";

        internal S021System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3.5f + missing * 2.5f + pCtx.Stage, 2f, 9f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 血气外溢
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f); // 生命随燃烧流逝
                // 肉身化作人形烈焰：临时变身火元素，持续场到期后还原原种族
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
