// ============================================================
// 文件: sprite_059.cs
// 职责: 059 豹速度：一瞬间拉出一串残影，事后肌肉负荷如山。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>059 豹速度：一瞬间拉出一串残影，事后肌肉负荷如山。</summary>
    internal sealed class S059System : AbilitySystem
    {
        internal S059System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 掠过之处只剩风压
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 残影扰敌
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 事后瘫软如泥
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
            }
        }
    }
}
