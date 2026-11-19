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

    /// <summary>301 押注：押上筹码与命运对赌，赢则重赏、输则自损。</summary>
    internal sealed class S301System : AbilitySystem
    {
        internal S301System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float stake = Random.Range(0.45f, 1.55f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f * stake);
            if (stake >= 1f)
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.15f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.8f);
        }
    }

    /// <summary>302 因缘：先结因缘，报应显现时清算旧账。</summary>
    internal sealed class S302System : AbilitySystem
    {
        internal S302System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool settled = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!settled)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.2f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.05f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.32f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.5f);
        }
    }

    /// <summary>303 契约：与目标订立契约，违约者遭受重罚。</summary>
    internal sealed class S303System : AbilitySystem
    {
        internal S303System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool broken = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!broken)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.42f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f);
        }
    }

    /// <summary>304 命运线：拨动目标的命线，将其引向不利的走向。</summary>
    internal sealed class S304System : AbilitySystem
    {
        internal S304System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool plucked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!plucked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.6f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f);
        }
    }

    /// <summary>305 庇护：为受护者召来一次好运，逢凶化吉。</summary>
    internal sealed class S305System : AbilitySystem
    {
        internal S305System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
        }
    }

    /// <summary>306 代价转移：把代价引向别处，自身先背负一分。</summary>
    internal sealed class S306System : AbilitySystem
    {
        internal S306System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
        }
    }

    /// <summary>307 因果倒置：先落下结果，再补上原因，短暂错乱。</summary>
    internal sealed class S307System : AbilitySystem
    {
        internal S307System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.6f);
        }
    }

    /// <summary>308 兑运：一次性兑付积攒的好运，之后气运空虚。</summary>
    internal sealed class S308System : AbilitySystem
    {
        internal S308System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.2f);
        }
    }

    /// <summary>309 命运之骰：掷骰定数，点数决定这一击的强弱。</summary>
    internal sealed class S309System : AbilitySystem
    {
        internal S309System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            int roll = Random.Range(1, 7);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + roll * 0.055f));
            if (roll >= 5) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.4f);
            if (roll == 6) AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>310 报应：以彼之道还施彼身，旧恶集中回击。</summary>
    internal sealed class S310System : AbilitySystem
    {
        internal S310System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.36f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.5f);
        }
    }

    /// <summary>311 命定：先定下败局，应验时令其无力回天。</summary>
    internal sealed class S311System : AbilitySystem
    {
        internal S311System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool fated = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!fated)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.8f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
        }
    }

    /// <summary>312 交换：以自身承受为价，换来力量与疗愈。</summary>
    internal sealed class S312System : AbilitySystem
    {
        internal S312System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.8f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.6f);
        }
    }

    /// <summary>313 天命护体：天命庇佑，伤势越重护持越强。</summary>
    internal sealed class S313System : AbilitySystem
    {
        internal S313System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.4f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
        }
    }

    /// <summary>314 厄运缠身：厄运死死缠住目标，持续削弱运势。</summary>
    internal sealed class S314System : AbilitySystem
    {
        internal S314System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4.5f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>315 命运编织：织出一片命运之网，胜败由织者安排。</summary>
    internal sealed class S315System : AbilitySystem
    {
        internal S315System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 0.85f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>316 等价交换：严格等价，先付出迟滞再收取力量。</summary>
    internal sealed class S316System : AbilitySystem
    {
        internal S316System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.2f);
        }
    }

    /// <summary>317 命运之轮：轮盘转动，每转一次随机改写场中局势。</summary>
    internal sealed class S317System : AbilitySystem
    {
        internal S317System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4.2f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            int face = Random.Range(0, 3);
            if (face == 0) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            else if (face == 1) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f);
            else AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>318 因果锁链：先锁住因果，报应到来时无处可逃。</summary>
    internal sealed class S318System : AbilitySystem
    {
        internal S318System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool chained = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!chained)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.28f);
        }
    }

    /// <summary>320 宿命对决：划出决斗场，双方在同一宿命下相搏。</summary>
    internal sealed class S320System : AbilitySystem
    {
        internal S320System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5f, 1.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }

    /// <summary>321 命运共享：与敌同命，一损俱损，先自缚再伤敌。</summary>
    internal sealed class S321System : AbilitySystem
    {
        internal S321System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
        }
    }

    /// <summary>322 时来运转：运势反转，敌方转厄、自身转吉。</summary>
    internal sealed class S322System : AbilitySystem
    {
        internal S322System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
        }
    }

    /// <summary>323 因果审判：先定罪状，宣判时按罪行重罚。</summary>
    internal sealed class S323System : AbilitySystem
    {
        internal S323System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool judged = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!judged)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.46f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.8f);
        }
    }

    /// <summary>324 命运改写：改写目标命途，令其陷入截然不同的处境。</summary>
    internal sealed class S324System : AbilitySystem
    {
        internal S324System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool rewritten = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!rewritten)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.8f);
        }
    }

    /// <summary>325 孤注：押上一切，换来一记成败在此的终结重击。</summary>
    internal sealed class S325System : AbilitySystem
    {
        internal S325System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.5f);
            float allIn = Random.Range(0.85f, 1.75f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.36f * allIn);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
        }
    }

    /// <summary>326 命运闭环：让一段时间陷入循环，反复回到起点。</summary>
    internal sealed class S326System : AbilitySystem
    {
        internal S326System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5.5f, 1.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>327 福祸相依：福祸在目标身上随机翻转，难以预料。</summary>
    internal sealed class S327System : AbilitySystem
    {
        internal S327System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (Random.Range(0, 2) == 0)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.6f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.21f);
                return;
            }
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>328 命运之秤：称量双方命数，重者压过轻者。</summary>
    internal sealed class S328System : AbilitySystem
    {
        internal S328System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.4f);
            if (pCtx.Caster.getHealthRatio() >= 0.5f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.31f);
                return;
            }
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.16f);
        }
    }

    /// <summary>329 命定之死：先定死期，届时命运本身化作凶器。</summary>
    internal sealed class S329System : AbilitySystem
    {
        internal S329System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool doomed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!doomed)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.44f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.6f);
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
        }
    }

    /// <summary>330 命运主宰：短时主宰一方命运，随意安排众人结局。</summary>
    internal sealed class S330System : AbilitySystem
    {
        internal S330System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.95f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }
}
