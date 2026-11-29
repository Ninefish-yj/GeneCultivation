// ============================================================
// 文件: sprite_238.cs
// 职责: 238 藤缚：藤蔓贴地缠足，越挣越紧；三段连施法者一起被反缠。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>238 藤缚：藤蔓贴地缠足，越挣越紧；三段连施法者一起被反缠。</summary>
    internal sealed class S238System : AbilitySystem
    {
        internal S238System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.95f + pCtx.Stage * 0.1f), 1.2f, 7.5f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2 && pCtx.Target != null && pCtx.Target.isAlive())
                AbilityKit.Mark(pCtx, pCtx.Target); // 二段：缠住的猎物留下藤印
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 万藤反缠，自身动弹不得
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2) // 越挣扎缠得越紧
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }
}
