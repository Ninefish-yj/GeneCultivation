// ============================================================
// 文件: UniqueSystems.Fate.cs
// 职责: Fate 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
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

    /// <summary>301 押注：光作根基，领域范围增强为其骨。</summary>
    internal sealed class S301System : AbilitySystem
    {
        internal S301System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>302 因缘：取命之性，领域范围增强。</summary>
    internal sealed class S302System : AbilitySystem
    {
        internal S302System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>303 契约：以神为本源，控制时长增强。</summary>
    internal sealed class S303System : AbilitySystem
    {
        internal S303System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>304 命运线：星作根基，领域范围增强为其骨。</summary>
    internal sealed class S304System : AbilitySystem
    {
        internal S304System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>305 庇护：取神之性，移动与闪避增强。</summary>
    internal sealed class S305System : AbilitySystem
    {
        internal S305System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>306 代价转移：以神为本源，领域范围增强。</summary>
    internal sealed class S306System : AbilitySystem
    {
        internal S306System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>307 因果倒置：空作根基，领域范围增强为其骨。</summary>
    internal sealed class S307System : AbilitySystem
    {
        internal S307System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>308 兑运：取光之性，移动与闪避增强。</summary>
    internal sealed class S308System : AbilitySystem
    {
        internal S308System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>309 命运之骰：以光为本源，溅射伤害增强。</summary>
    internal sealed class S309System : AbilitySystem
    {
        internal S309System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>310 报应：神作根基，攻击力增强为其骨。</summary>
    internal sealed class S310System : AbilitySystem
    {
        internal S310System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>311 命定：取光之性，攻击力增强。</summary>
    internal sealed class S311System : AbilitySystem
    {
        internal S311System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>312 交换：以光为本源，领域范围增强。</summary>
    internal sealed class S312System : AbilitySystem
    {
        internal S312System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>313 天命护体：星作根基，护甲增强为其骨。</summary>
    internal sealed class S313System : AbilitySystem
    {
        internal S313System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>314 厄运缠身：取神之性，持续灼烧伤害增强。</summary>
    internal sealed class S314System : AbilitySystem
    {
        internal S314System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>315 命运编织：以神为本源，领域范围增强。</summary>
    internal sealed class S315System : AbilitySystem
    {
        internal S315System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>316 等价交换：神作根基，攻击力增强为其骨。</summary>
    internal sealed class S316System : AbilitySystem
    {
        internal S316System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>317 命运之轮：取命之性，领域范围增强。</summary>
    internal sealed class S317System : AbilitySystem
    {
        internal S317System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>318 因果锁链：以暗为本源，控制时长增强。</summary>
    internal sealed class S318System : AbilitySystem
    {
        internal S318System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>320 宿命对决：取光之性，领域范围增强。</summary>
    internal sealed class S320System : AbilitySystem
    {
        internal S320System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>321 命运共享：以命为本源，攻击力增强。</summary>
    internal sealed class S321System : AbilitySystem
    {
        internal S321System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>322 时来运转：光作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S322System : AbilitySystem
    {
        internal S322System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
        }
    }

    /// <summary>323 因果审判：取光之性，攻击力增强。</summary>
    internal sealed class S323System : AbilitySystem
    {
        internal S323System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>324 命运改写：以空为本源，控制时长增强。</summary>
    internal sealed class S324System : AbilitySystem
    {
        internal S324System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>325 孤注：神作根基，溅射伤害增强为其骨。</summary>
    internal sealed class S325System : AbilitySystem
    {
        internal S325System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>326 命运闭环：取暗之性，领域范围增强。</summary>
    internal sealed class S326System : AbilitySystem
    {
        internal S326System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>327 福祸相依：以星为本源，攻击力增强。</summary>
    internal sealed class S327System : AbilitySystem
    {
        internal S327System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>328 命运之秤：命作根基，攻击力增强为其骨。</summary>
    internal sealed class S328System : AbilitySystem
    {
        internal S328System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>329 命定之死：取暗之性，攻击力增强。</summary>
    internal sealed class S329System : AbilitySystem
    {
        internal S329System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>330 命运主宰：以空为本源，领域范围增强。</summary>
    internal sealed class S330System : AbilitySystem
    {
        internal S330System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

}