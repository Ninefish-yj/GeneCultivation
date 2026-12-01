
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>神经加速：看清箭羽的纹路，抢在别人动之前出手；代价是神经透支。</summary>
    internal sealed class NeuralSpeedSystem : AbilitySystem
    {
        internal NeuralSpeedSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            // 上一息看清的破绽，这一息先动手（标记/引爆的循环，与 Stage 无关）
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);

            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);

            if (pCtx.Target != null)
            {
                if (marked)
                {
                    AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, 1.8f,
                        AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, 1.8f, "stunned", 0.8f);
                }
                else
                {
                    AbilityKit.Mark(pCtx, pCtx.Target);
                }
            }
            else
            {
                // 眼里没有目标，就看穿周围所有人的动作，敌人的节奏先乱
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), "slowness", 1.2f);
            }

            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.4f);
        }
    }
}
