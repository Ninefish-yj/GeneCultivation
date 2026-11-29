// ============================================================
// 文件: sprite_078.cs
// 职责: 078 钢牙：牙爪硬化如钢，贴脸撕咬，二段吞咽回血，三段牙齿过硬合不拢口。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>078 钢牙：牙爪硬化如钢，贴脸撕咬，二段吞咽回血，三段牙齿过硬合不拢口。</summary>
    internal sealed class S078System : AbilitySystem
    {
        internal S078System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f * pCtx.Stage); // 咬碎吞下，化为气血
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 齿列异化，连自己都难以合口
        }
    }
}
