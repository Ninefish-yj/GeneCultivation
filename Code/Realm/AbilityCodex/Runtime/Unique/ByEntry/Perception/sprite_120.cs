
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class RainListenerSystem : AbilitySystem
    {
        internal RainListenerSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            bool hasTarget = pCtx.Target != null && pCtx.Target.isAlive();

            // 听雨先要有一场雨：地面被打湿，脚步声藏不住。
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f + pCtx.Stage * 0.5f);

            // 第一段：从雨声里挑出那一道不该有的动静，记下来。
            bool heard = hasTarget && AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (hasTarget && !heard) AbilityKit.Mark(pCtx, pCtx.Target);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.3f);
            if (!heard) return;

            // 第二段：声音的来处被算出，落点就在那儿。
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }
    }
}
