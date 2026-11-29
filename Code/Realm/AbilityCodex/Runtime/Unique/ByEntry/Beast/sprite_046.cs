// ============================================================
// 文件: sprite_046.cs
// 职责: 046 壁虎攀墙：掌足生出吸附力，贴壁游走时动作飘忽难捉。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>046 壁虎攀墙：掌足生出吸附力，贴壁游走时动作飘忽难捉。</summary>
    internal sealed class S046System : AbilitySystem
    {
        internal S046System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 贴壁绕后，敌人转身不及
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage); // 自上方压制
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 身影融入壁面，难再从壁上脱离
        }
    }
}
