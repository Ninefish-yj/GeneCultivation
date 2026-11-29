// ============================================================
// 文件: sprite_270.cs
// 职责: 270 鬼火：幽蓝火焰追魂，烧的是魂不是肉。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>270 鬼火：幽蓝火焰追魂，烧的是魂不是肉。</summary>
    internal sealed class S270System : AbilitySystem
    {
        internal S270System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f);
            if (pCtx.Stage >= 2) // 直烧魂魄：火不灭，越烧越旺
                AbilityKit.SpawnField(pCtx, radius, 3f, 0.9f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f); // 鬼火反噬神魂
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f);
        }
    }
}
