
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PulseResonanceSystem : AbilitySystem
    {
        internal PulseResonanceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool touched = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target != pCtx.Caster;
            Vector2 at = touched ? pCtx.Target.current_position : pCtx.Center;
            float radius = touched ? 2.6f : Mathf.Clamp(pCtx.Entry.Radius * (0.9f + pCtx.Stage * 0.1f), 1.2f, 7f);
            // 按住手腕，两人的心跳被拧到同一个节拍
            AbilityKit.AreaStatus(pCtx.Caster, at, radius, "slowness", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, at, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.02f));
            if (touched)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                if (pCtx.Stage >= 3)
                    // 节拍骤停的一瞬，对方心脏漏跳一拍
                    AbilityKit.AreaStatus(pCtx.Caster, at, 2.2f, "stunned", 1f);
            }
            else
            {
                // 没抓到人就只能与自己共振，心跳过速、动作反而更灵
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.6f);
            }
        }
    }
}
