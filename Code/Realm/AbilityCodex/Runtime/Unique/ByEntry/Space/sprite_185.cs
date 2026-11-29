// ============================================================
// 文件: sprite_185.cs
// 职责: 185 镜面空间：被动似被星光映过；镜界展开，镜中敌我位置对称翻转，判断随之崩坏。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>185 镜面空间：被动似被星光映过；镜界展开，镜中敌我位置对称翻转，判断随之崩坏。</summary>
    internal sealed class S185System : AbilitySystem
    {
        internal S185System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 虚实翻转，判断失准
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 难辨镜里镜外
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }
}
