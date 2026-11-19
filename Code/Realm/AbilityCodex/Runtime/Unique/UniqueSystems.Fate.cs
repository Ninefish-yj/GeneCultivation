// ============================================================
// 文件: UniqueSystems.Fate.cs
// 职责: Fate 系 P4 独特子系统（自动生成，一超能一实例）。
// 说明: 机制按 effect/pattern 组合生成；参数仍取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsFate
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_301", pEntry => new S301System(pEntry));
            AbilitySystemRegistry.Override("sprite_302", pEntry => new S302System(pEntry));
            AbilitySystemRegistry.Override("sprite_303", pEntry => new S303System(pEntry));
            AbilitySystemRegistry.Override("sprite_304", pEntry => new S304System(pEntry));
            AbilitySystemRegistry.Override("sprite_305", pEntry => new S305System(pEntry));
            AbilitySystemRegistry.Override("sprite_306", pEntry => new S306System(pEntry));
            AbilitySystemRegistry.Override("sprite_307", pEntry => new S307System(pEntry));
            AbilitySystemRegistry.Override("sprite_308", pEntry => new S308System(pEntry));
            AbilitySystemRegistry.Override("sprite_309", pEntry => new S309System(pEntry));
            AbilitySystemRegistry.Override("sprite_310", pEntry => new S310System(pEntry));
            AbilitySystemRegistry.Override("sprite_311", pEntry => new S311System(pEntry));
            AbilitySystemRegistry.Override("sprite_312", pEntry => new S312System(pEntry));
            AbilitySystemRegistry.Override("sprite_313", pEntry => new S313System(pEntry));
            AbilitySystemRegistry.Override("sprite_314", pEntry => new S314System(pEntry));
            AbilitySystemRegistry.Override("sprite_315", pEntry => new S315System(pEntry));
            AbilitySystemRegistry.Override("sprite_316", pEntry => new S316System(pEntry));
            AbilitySystemRegistry.Override("sprite_317", pEntry => new S317System(pEntry));
            AbilitySystemRegistry.Override("sprite_318", pEntry => new S318System(pEntry));
            AbilitySystemRegistry.Override("sprite_319", pEntry => new S319System(pEntry));
            AbilitySystemRegistry.Override("sprite_320", pEntry => new S320System(pEntry));
            AbilitySystemRegistry.Override("sprite_321", pEntry => new S321System(pEntry));
            AbilitySystemRegistry.Override("sprite_322", pEntry => new S322System(pEntry));
            AbilitySystemRegistry.Override("sprite_323", pEntry => new S323System(pEntry));
            AbilitySystemRegistry.Override("sprite_324", pEntry => new S324System(pEntry));
            AbilitySystemRegistry.Override("sprite_325", pEntry => new S325System(pEntry));
            AbilitySystemRegistry.Override("sprite_326", pEntry => new S326System(pEntry));
            AbilitySystemRegistry.Override("sprite_327", pEntry => new S327System(pEntry));
            AbilitySystemRegistry.Override("sprite_328", pEntry => new S328System(pEntry));
            AbilitySystemRegistry.Override("sprite_329", pEntry => new S329System(pEntry));
            AbilitySystemRegistry.Override("sprite_330", pEntry => new S330System(pEntry));
        }
    }

    /// <summary>301 押注：按 attach 形态承载即时机制。</summary>
    internal sealed class S301System : AbilitySystem
    {
        internal S301System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>302 因缘：按 attach 形态承载即时机制。</summary>
    internal sealed class S302System : AbilitySystem
    {
        internal S302System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>303 契约：按 attach 形态承载即时机制。</summary>
    internal sealed class S303System : AbilitySystem
    {
        internal S303System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>304 命运线：按 attach 形态承载即时机制。</summary>
    internal sealed class S304System : AbilitySystem
    {
        internal S304System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>305 庇护：按 attach 形态承载即时机制。</summary>
    internal sealed class S305System : AbilitySystem
    {
        internal S305System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
        }
    }

    /// <summary>306 代价转移：按 attach 形态承载即时机制。</summary>
    internal sealed class S306System : AbilitySystem
    {
        internal S306System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>307 因果倒置：按 attach 形态承载即时机制。</summary>
    internal sealed class S307System : AbilitySystem
    {
        internal S307System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>308 兑运：按 attach 形态承载即时机制。</summary>
    internal sealed class S308System : AbilitySystem
    {
        internal S308System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 7f);
        }
    }

    /// <summary>309 命运之骰：按 burst 形态承载即时机制。</summary>
    internal sealed class S309System : AbilitySystem
    {
        internal S309System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
        }
    }

    /// <summary>310 报应：按 attach 形态承载即时机制。</summary>
    internal sealed class S310System : AbilitySystem
    {
        internal S310System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3.5f);
        }
    }

    /// <summary>311 命定：按 attach 形态承载即时机制。</summary>
    internal sealed class S311System : AbilitySystem
    {
        internal S311System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>312 交换：按 attach 形态承载即时机制。</summary>
    internal sealed class S312System : AbilitySystem
    {
        internal S312System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>313 天命护体：按 buff 形态承载即时机制。</summary>
    internal sealed class S313System : AbilitySystem
    {
        internal S313System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
        }
    }

    /// <summary>314 厄运缠身：按 attach 形态承载即时机制。</summary>
    internal sealed class S314System : AbilitySystem
    {
        internal S314System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5.5f);
        }
    }

    /// <summary>315 命运编织：按 field 形态承载持续机制。</summary>
    internal sealed class S315System : AbilitySystem
    {
        internal S315System(AbilityCodexEntry pEntry) : base(pEntry) { }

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

    /// <summary>316 等价交换：按 buff 形态承载即时机制。</summary>
    internal sealed class S316System : AbilitySystem
    {
        internal S316System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4.5f);
        }
    }

    /// <summary>317 命运之轮：按 field 形态承载持续机制。</summary>
    internal sealed class S317System : AbilitySystem
    {
        internal S317System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>318 因果锁链：按 attach 形态承载即时机制。</summary>
    internal sealed class S318System : AbilitySystem
    {
        internal S318System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>319 替死符：按 buff 形态承载即时机制。</summary>
    internal sealed class S319System : AbilitySystem
    {
        internal S319System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
        }
    }

    /// <summary>320 宿命对决：按 field 形态承载持续机制。</summary>
    internal sealed class S320System : AbilitySystem
    {
        internal S320System(AbilityCodexEntry pEntry) : base(pEntry) { }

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

    /// <summary>321 命运共享：按 attach 形态承载即时机制。</summary>
    internal sealed class S321System : AbilitySystem
    {
        internal S321System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>322 时来运转：按 field 形态承载持续机制。</summary>
    internal sealed class S322System : AbilitySystem
    {
        internal S322System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
        }
    }

    /// <summary>323 因果审判：按 attach 形态承载即时机制。</summary>
    internal sealed class S323System : AbilitySystem
    {
        internal S323System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
        }
    }

    /// <summary>324 命运改写：按 attach 形态承载即时机制。</summary>
    internal sealed class S324System : AbilitySystem
    {
        internal S324System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>325 孤注：按 burst 形态承载即时机制。</summary>
    internal sealed class S325System : AbilitySystem
    {
        internal S325System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 2f);
        }
    }

    /// <summary>326 命运闭环：按 field 形态承载持续机制。</summary>
    internal sealed class S326System : AbilitySystem
    {
        internal S326System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>327 福祸相依：按 attach 形态承载即时机制。</summary>
    internal sealed class S327System : AbilitySystem
    {
        internal S327System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>328 命运之秤：按 attach 形态承载即时机制。</summary>
    internal sealed class S328System : AbilitySystem
    {
        internal S328System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>329 命定之死：按 attach 形态承载即时机制。</summary>
    internal sealed class S329System : AbilitySystem
    {
        internal S329System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
        }
    }

    /// <summary>330 命运主宰：按 field 形态承载持续机制。</summary>
    internal sealed class S330System : AbilitySystem
    {
        internal S330System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

}