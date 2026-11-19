// ============================================================
// 文件: UniqueSystems.Concept.cs
// 职责: Concept 系 P4 独特子系统（自动生成，一超能一实例）。
// 说明: 机制按 effect/pattern 组合生成；参数仍取自 AbilityCodexEntry。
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
            AbilitySystemRegistry.Override("sprite_394", pEntry => new S394System(pEntry));
            AbilitySystemRegistry.Override("sprite_395", pEntry => new S395System(pEntry));
            AbilitySystemRegistry.Override("sprite_396", pEntry => new S396System(pEntry));
        }
    }

    /// <summary>364 无声：按 field 形态承载持续机制。</summary>
    internal sealed class S364System : AbilitySystem
    {
        internal S364System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>365 倒果：按 attach 形态承载即时机制。</summary>
    internal sealed class S365System : AbilitySystem
    {
        internal S365System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>366 折光：按 attach 形态承载即时机制。</summary>
    internal sealed class S366System : AbilitySystem
    {
        internal S366System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f);
        }
    }

    /// <summary>367 空白：按 attach 形态承载即时机制。</summary>
    internal sealed class S367System : AbilitySystem
    {
        internal S367System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>368 悖论：按 attach 形态承载即时机制。</summary>
    internal sealed class S368System : AbilitySystem
    {
        internal S368System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>369 置换：按 attach 形态承载即时机制。</summary>
    internal sealed class S369System : AbilitySystem
    {
        internal S369System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>370 名讳：按 attach 形态承载即时机制。</summary>
    internal sealed class S370System : AbilitySystem
    {
        internal S370System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>371 定义：按 attach 形态承载即时机制。</summary>
    internal sealed class S371System : AbilitySystem
    {
        internal S371System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>372 否定：按 attach 形态承载即时机制。</summary>
    internal sealed class S372System : AbilitySystem
    {
        internal S372System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>373 界限：按 field 形态承载持续机制。</summary>
    internal sealed class S373System : AbilitySystem
    {
        internal S373System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>374 映照：按 attach 形态承载即时机制。</summary>
    internal sealed class S374System : AbilitySystem
    {
        internal S374System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 7.5f);
        }
    }

    /// <summary>375 临界点：按 attach 形态承载即时机制。</summary>
    internal sealed class S375System : AbilitySystem
    {
        internal S375System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>376 归谬：按 attach 形态承载即时机制。</summary>
    internal sealed class S376System : AbilitySystem
    {
        internal S376System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>377 留白：按 attach 形态承载即时机制。</summary>
    internal sealed class S377System : AbilitySystem
    {
        internal S377System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>378 契印：按 attach 形态承载即时机制。</summary>
    internal sealed class S378System : AbilitySystem
    {
        internal S378System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>379 豁免：按 buff 形态承载即时机制。</summary>
    internal sealed class S379System : AbilitySystem
    {
        internal S379System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
        }
    }

    /// <summary>380 契约之印：按 attach 形态承载即时机制。</summary>
    internal sealed class S380System : AbilitySystem
    {
        internal S380System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>381 归一：按 field 形态承载持续机制。</summary>
    internal sealed class S381System : AbilitySystem
    {
        internal S381System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.9f);
        }
    }

    /// <summary>382 倒置：按 field 形态承载持续机制。</summary>
    internal sealed class S382System : AbilitySystem
    {
        internal S382System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>383 解析：按 attach 形态承载即时机制。</summary>
    internal sealed class S383System : AbilitySystem
    {
        internal S383System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>384 必然：按 attach 形态承载即时机制。</summary>
    internal sealed class S384System : AbilitySystem
    {
        internal S384System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>385 剥夺：按 attach 形态承载即时机制。</summary>
    internal sealed class S385System : AbilitySystem
    {
        internal S385System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>386 概念锚：按 buff 形态承载即时机制。</summary>
    internal sealed class S386System : AbilitySystem
    {
        internal S386System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f);
        }
    }

    /// <summary>387 世界重写：按 field 形态承载持续机制。</summary>
    internal sealed class S387System : AbilitySystem
    {
        internal S387System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>388 命名：按 attach 形态承载即时机制。</summary>
    internal sealed class S388System : AbilitySystem
    {
        internal S388System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>389 归零：按 attach 形态承载即时机制。</summary>
    internal sealed class S389System : AbilitySystem
    {
        internal S389System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>390 绝对：按 attach 形态承载即时机制。</summary>
    internal sealed class S390System : AbilitySystem
    {
        internal S390System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
        }
    }

    /// <summary>391 概念吞噬：按 attach 形态承载即时机制。</summary>
    internal sealed class S391System : AbilitySystem
    {
        internal S391System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6f);
        }
    }

    /// <summary>392 万物归一：按 field 形态承载持续机制。</summary>
    internal sealed class S392System : AbilitySystem
    {
        internal S392System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>393 无：按 attach 形态承载即时机制。</summary>
    internal sealed class S393System : AbilitySystem
    {
        internal S393System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>394 因果律：按 attach 形态承载即时机制。</summary>
    internal sealed class S394System : AbilitySystem
    {
        internal S394System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>395 概念崩坏：按 attach 形态承载即时机制。</summary>
    internal sealed class S395System : AbilitySystem
    {
        internal S395System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
        }
    }

    /// <summary>396 万物有价：按 field 形态承载持续机制。</summary>
    internal sealed class S396System : AbilitySystem
    {
        internal S396System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

}