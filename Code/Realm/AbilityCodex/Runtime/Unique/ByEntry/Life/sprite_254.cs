// ============================================================
// 文件: sprite_254.cs
// 职责: 254 盛宴：令目标储备狂耗、迅速消瘦，消耗的养分反哺施法者；三段饕餮之欲难填。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>254 盛宴：令目标储备狂耗、迅速消瘦，消耗的养分反哺施法者；三段饕餮之欲难填。</summary>
    internal sealed class S254System : AbilitySystem
    {
        internal S254System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pCtx.Stage * 0.05f));
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.06f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f); // 二段：消耗过狠，体虚成疾
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 被饕餮之欲吞掉自己
        }
    }
}
