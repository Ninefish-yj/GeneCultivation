// ============================================================
// 文件: UniqueAbilitySystems.cs
// 职责: 独特超能子系统首批实现（P4 渐进批次）。
// 说明: 只覆写与旧行为不同的部分，通用结算仍由 AbilityKit 完成。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueAbilitySystems
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_001", pEntry => new EmberKindleSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_034", pEntry => new TigerRoarSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_067", pEntry => new IronShirtSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_199", pEntry => new SlowFieldSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_232", pEntry => new HealingTouchSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_298", pEntry => new FortuneWheelSystem(pEntry));
        }
    }

    /// <summary>001 余烬复燃：主爆之后留下余烬场，持续复燃。</summary>
    internal sealed class EmberKindleSystem : AbilitySystem
    {
        internal EmberKindleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Max(1.8f, pCtx.Entry.Radius * 0.8f), 3f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Max(1.5f, pCtx.Entry.Radius * 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f);
        }
    }

    /// <summary>034 虎啸：已受震慑的目标再次被吼中时，追加破胆伤害。</summary>
    internal sealed class TigerRoarSystem : AbilitySystem
    {
        internal TigerRoarSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
        }
    }

    /// <summary>067 铁布衫：护体同时关节锁死，自身短暂迟缓。</summary>
    internal sealed class IronShirtSystem : AbilitySystem
    {
        internal IronShirtSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f);
        }
    }

    /// <summary>199 缓速：留下一片持续拖慢的力场。</summary>
    internal sealed class SlowFieldSystem : AbilitySystem
    {
        internal SlowFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1.2f);
        }
    }

    /// <summary>232 愈伤：伤势越重，愈合量越高。</summary>
    internal sealed class HealingTouchSystem : AbilitySystem
    {
        internal HealingTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.35f + missing * 0.65f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), amount);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(2f, pCtx.Entry.Duration));
        }
    }

    /// <summary>298 幸运转轮：每次施放随机获得一种增益。</summary>
    internal sealed class FortuneWheelSystem : AbilitySystem
    {
        internal FortuneWheelSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            int roll = Random.Range(0, 3);
            string status = roll == 0 ? "rage" : (roll == 1 ? "shield" : "dodge");
            AbilityKit.SelfStatus(pCtx.Caster, status, 4f);
        }
    }
}
