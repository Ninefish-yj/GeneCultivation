// ============================================================
// 文件: sprite_123.cs
// 职责: 123 心镜：把所见画面投进敌脑，画面反照自身时难安。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>123 心镜：把所见画面投进敌脑，画面反照自身时难安。</summary>
    internal sealed class S123System : AbilitySystem
    {
        internal S123System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 幻象反哺心神
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 也照见自己内心，难以安定
        }
    }
}
