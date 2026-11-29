// ============================================================
// 文件: sprite_260.cs
// 职责: 260 世界树：通天巨树撑开最大庇护域，域中众生持续回血；三段被树根缠住。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>260 世界树：通天巨树撑开最大庇护域，域中众生持续回血；三段被树根缠住。</summary>
    internal sealed class S260System : AbilitySystem
    {
        internal S260System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.35f + pCtx.Stage * 0.12f), 2f, 9.5f);
            AbilityKit.SpawnField(pCtx, radius, 7f, 1f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.08f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 二段：树冠再扩一圈
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f); // 被树根缠住，难以移动
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 2f, 9.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f); // 树荫层层覆盖
        }
    }
}
