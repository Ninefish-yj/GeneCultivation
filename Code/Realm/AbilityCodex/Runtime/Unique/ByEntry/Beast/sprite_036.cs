// ============================================================
// 文件: sprite_036.cs
// 职责: 036 壁虎断尾：断尾求生，三段连本体也虚弱。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>036 壁虎断尾：断尾求生，三段连本体也虚弱。</summary>
    internal sealed class GeckoTailSystem : AbilitySystem
    {
        internal GeckoTailSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            if (pCtx.Stage >= 2) AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), 2.5f, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
