// ============================================================
// 文件: sprite_244.cs
// 职责: 244 繁茂：生态瞬间铺满，域内护体回血；三段繁茂耗尽地力反噬自身。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>244 繁茂：生态瞬间铺满，域内护体回血；三段繁茂耗尽地力反噬自身。</summary>
    internal sealed class S244System : AbilitySystem
    {
        internal S244System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f + pCtx.Stage * 0.15f, 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + missing * 0.06f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 草木为甲
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.8f); // 藤蔓花香缠足
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 生机爆炸后地力枯竭
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 8f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
        }
    }
}
