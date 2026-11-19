// ============================================================
// 文件: UniqueSystems.Concept.cs
// 职责: Concept 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsConcept
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_364", pEntry => new S364System(pEntry));
            AbilitySystemRegistry.Override("sprite_365", pEntry => new S365System(pEntry));
            AbilitySystemRegistry.Override("sprite_366", pEntry => new S366System(pEntry));
            AbilitySystemRegistry.Override("sprite_367", pEntry => new S367System(pEntry));
            AbilitySystemRegistry.Override("sprite_368", pEntry => new S368System(pEntry));
            AbilitySystemRegistry.Override("sprite_369", pEntry => new S369System(pEntry));
            AbilitySystemRegistry.Override("sprite_370", pEntry => new S370System(pEntry));
            AbilitySystemRegistry.Override("sprite_371", pEntry => new S371System(pEntry));
            AbilitySystemRegistry.Override("sprite_372", pEntry => new S372System(pEntry));
            AbilitySystemRegistry.Override("sprite_373", pEntry => new S373System(pEntry));
            AbilitySystemRegistry.Override("sprite_374", pEntry => new S374System(pEntry));
            AbilitySystemRegistry.Override("sprite_375", pEntry => new S375System(pEntry));
            AbilitySystemRegistry.Override("sprite_376", pEntry => new S376System(pEntry));
            AbilitySystemRegistry.Override("sprite_377", pEntry => new S377System(pEntry));
            AbilitySystemRegistry.Override("sprite_378", pEntry => new S378System(pEntry));
            AbilitySystemRegistry.Override("sprite_379", pEntry => new S379System(pEntry));
            AbilitySystemRegistry.Override("sprite_380", pEntry => new S380System(pEntry));
            AbilitySystemRegistry.Override("sprite_381", pEntry => new S381System(pEntry));
            AbilitySystemRegistry.Override("sprite_382", pEntry => new S382System(pEntry));
            AbilitySystemRegistry.Override("sprite_383", pEntry => new S383System(pEntry));
            AbilitySystemRegistry.Override("sprite_384", pEntry => new S384System(pEntry));
            AbilitySystemRegistry.Override("sprite_385", pEntry => new S385System(pEntry));
            AbilitySystemRegistry.Override("sprite_386", pEntry => new S386System(pEntry));
            AbilitySystemRegistry.Override("sprite_387", pEntry => new S387System(pEntry));
            AbilitySystemRegistry.Override("sprite_388", pEntry => new S388System(pEntry));
            AbilitySystemRegistry.Override("sprite_389", pEntry => new S389System(pEntry));
            AbilitySystemRegistry.Override("sprite_390", pEntry => new S390System(pEntry));
            AbilitySystemRegistry.Override("sprite_391", pEntry => new S391System(pEntry));
            AbilitySystemRegistry.Override("sprite_392", pEntry => new S392System(pEntry));
            AbilitySystemRegistry.Override("sprite_393", pEntry => new S393System(pEntry));
            AbilitySystemRegistry.Override("sprite_395", pEntry => new S395System(pEntry));
            AbilitySystemRegistry.Override("sprite_396", pEntry => new S396System(pEntry));
        }
    }

    /// <summary>364 无声：抹去范围内"声音"概念，寂静领域压制并令自身失声。</summary>
    internal sealed class S364System : AbilitySystem
    {
        internal S364System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>365 倒果：先埋结果之印，果在因前时悖论反噬爆发。</summary>
    internal sealed class S365System : AbilitySystem
    {
        internal S365System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f);
        }
    }

    /// <summary>366 折光：扭曲方向概念，攻击偏折回流并自身借光闪避。</summary>
    internal sealed class S366System : AbilitySystem
    {
        internal S366System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1f);
        }
    }

    /// <summary>367 空白：抹去目标脑中一个概念，思维空白难以凝聚力量。</summary>
    internal sealed class S367System : AbilitySystem
    {
        internal S367System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>368 悖论：制造逻辑死循环，长时间困住目标，自身存在亦动摇。</summary>
    internal sealed class S368System : AbilitySystem
    {
        internal S368System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.6f);
        }
    }

    /// <summary>369 置换：交换敌我属性，削弱敌人同时将力量置换给自身。</summary>
    internal sealed class S369System : AbilitySystem
    {
        internal S369System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>370 名讳：道出真名束缚目标，重复道名则压制更深。</summary>
    internal sealed class S370System : AbilitySystem
    {
        internal S370System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5.6f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
                return;
            }
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>371 定义：重写事物本质，削弱其存在根基，自身本质亦飘摇。</summary>
    internal sealed class S371System : AbilitySystem
    {
        internal S371System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.2f);
        }
    }

    /// <summary>372 否定：否定事物存在，短暂抹空目标并护住自身。</summary>
    internal sealed class S372System : AbilitySystem
    {
        internal S372System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.8f);
        }
    }

    /// <summary>373 界限：划下不可逾越之界，越界者受罚，自身亦受界所缚。</summary>
    internal sealed class S373System : AbilitySystem
    {
        internal S373System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>374 映照：把敌方属性映到自身，夺其锋芒并留下映影削弱。</summary>
    internal sealed class S374System : AbilitySystem
    {
        internal S374System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.4f);
        }
    }

    /// <summary>375 临界点：先摸到临界，再触即引爆微小变化酿成大祸。</summary>
    internal sealed class S375System : AbilitySystem
    {
        internal S375System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.2f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.36f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }
    }

    /// <summary>376 归谬：把目标前提推至荒谬，信念崩塌而虚弱。</summary>
    internal sealed class S376System : AbilitySystem
    {
        internal S376System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.8f);
        }
    }

    /// <summary>377 留白：省略事件环节，攻击落空而自身留出脱身空白。</summary>
    internal sealed class S377System : AbilitySystem
    {
        internal S377System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.2f);
        }
    }

    /// <summary>378 契印：以概念立约，违约者受契印反噬与束缚。</summary>
    internal sealed class S378System : AbilitySystem
    {
        internal S378System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4.2f);
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

    /// <summary>379 豁免：对概念伤害免疫，护盾与自愈并行，感知渐钝。</summary>
    internal sealed class S379System : AbilitySystem
    {
        internal S379System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

    /// <summary>380 契约之印：在目标身上烙下履约印记，域内持续强制束缚。</summary>
    internal sealed class S380System : AbilitySystem
    {
        internal S380System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
        }
    }

    /// <summary>381 归一：将万象合并为一，域内削弱分别心，自身亦渐混沌。</summary>
    internal sealed class S381System : AbilitySystem
    {
        internal S381System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.2f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>382 倒置：颠倒强弱快慢，域内敌人失序，自身暂得强力。</summary>
    internal sealed class S382System : AbilitySystem
    {
        internal S382System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>383 解析：把整体拆成概念碎片，重创其结构并延缓行动。</summary>
    internal sealed class S383System : AbilitySystem
    {
        internal S383System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.2f);
        }
    }

    /// <summary>384 必然：给结果打上必然烙印，目标无从规避，只能承受。</summary>
    internal sealed class S384System : AbilitySystem
    {
        internal S384System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.3f);
        }
    }

    /// <summary>385 剥夺：剥夺目标的能力概念，长时间失去战力。</summary>
    internal sealed class S385System : AbilitySystem
    {
        internal S385System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.5f);
        }
    }

    /// <summary>386 概念锚：将自身锚定于概念，厚盾自愈，代价是难以挪动。</summary>
    internal sealed class S386System : AbilitySystem
    {
        internal S386System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f);
        }
    }

    /// <summary>387 世界重写：域内改写一条规则，违逆者被压制，自身亦受约束。</summary>
    internal sealed class S387System : AbilitySystem
    {
        internal S387System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>388 命名：赋予新名改写本质，名实俱损，自身身份亦飘摇。</summary>
    internal sealed class S388System : AbilitySystem
    {
        internal S388System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.2f);
        }
    }

    /// <summary>389 归零：把速度与力量归零，削至虚无，自身数值亦易被抹。</summary>
    internal sealed class S389System : AbilitySystem
    {
        internal S389System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.6f);
        }
    }

    /// <summary>390 绝对：赋予自身"绝对"概念，狂暴与护盾并举，却困于绝对。</summary>
    internal sealed class S390System : AbilitySystem
    {
        internal S390System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>391 概念吞噬：吞掉敌方概念化为己用，狂怒噬敌，心魔反噬。</summary>
    internal sealed class S391System : AbilitySystem
    {
        internal S391System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.2f);
        }
    }

    /// <summary>392 万物归一：域内万物合而为一，失去分别，行动凝滞。</summary>
    internal sealed class S392System : AbilitySystem
    {
        internal S392System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.4f);
        }
    }

    /// <summary>393 无：令事物回归于无，存在感稀薄，自身借虚无脱身。</summary>
    internal sealed class S393System : AbilitySystem
    {
        internal S393System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }

    /// <summary>395 概念崩坏：核心概念崩解，存在根基被动摇，伤害最重。</summary>
    internal sealed class S395System : AbilitySystem
    {
        internal S395System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.5f);
        }
    }

    /// <summary>396 万物有价：域内等价交换，一切力量须付代价，自身亦然。</summary>
    internal sealed class S396System : AbilitySystem
    {
        internal S396System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

}
