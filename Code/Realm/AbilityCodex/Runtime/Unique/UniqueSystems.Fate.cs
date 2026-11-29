// ============================================================
// 文件: UniqueSystems.Fate.cs
// 职责: Fate 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条围绕概率、因果、契约或命运领域单独设计；
//       段位决定赌注大小、结算顺序与反噬强度。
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

    /// <summary>301 押注：押上筹码与命运对赌，赢面随段位变大，输面也一样。</summary>
    internal sealed class S301System : AbilitySystem
    {
        internal S301System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool win = Random.value < 0.5f + pCtx.Stage * 0.1f;
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (win)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f); // 押注落空
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            }
        }
    }

    /// <summary>302 因缘：先照见旧因，再让果报落在当下。</summary>
    internal sealed class S302System : AbilitySystem
    {
        internal S302System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.06f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身因果也被翻出
        }
    }

    /// <summary>303 契约：立约即束缚，违约者承受反噬。</summary>
    internal sealed class S303System : AbilitySystem
    {
        internal S303System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 立约者同样受约
        }
    }

    /// <summary>304 命运线：轻拨一线，目标的走向随之偏转。</summary>
    internal sealed class S304System : AbilitySystem
    {
        internal S304System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 自己的命线也被搅乱
        }
    }

    /// <summary>305 庇护：替目标挡下一次灾厄，灾厄最终回到自己身上。</summary>
    internal sealed class S305System : AbilitySystem
    {
        internal S305System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 替人挡灾，灾厄缠身
        }
    }

    /// <summary>306 代价转移：把代价推给别处，推得越远积得越重。</summary>
    internal sealed class S306System : AbilitySystem
    {
        internal S306System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 承接的代价越积越重
        }
    }

    /// <summary>307 因果倒置：先见其果，再补其因，伤害与控制在顺序上颠倒。</summary>
    internal sealed class S307System : AbilitySystem
    {
        internal S307System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.5f); // 果先到
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f); // 因后至
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 困在倒置因果里
        }
    }

    /// <summary>308 兑运：把积攒的好运一次兑现，之后一段时间走霉运。</summary>
    internal sealed class S308System : AbilitySystem
    {
        internal S308System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 运气掏空
        }
    }

    /// <summary>309 命运之骰：一击强弱由骰点决定，段位提高骰面下限。</summary>
    internal sealed class S309System : AbilitySystem
    {
        internal S309System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            int roll = Random.Range(1, 7);
            float scale = (0.8f + roll * 0.22f) * (0.7f + pCtx.Stage * 0.15f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.8f + roll * 0.05f), 1.2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f * scale);
            if (roll >= 5) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3 && roll == 1)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 骰运不佳
        }
    }

    /// <summary>310 报应：以盾承伤，再把承受的部分原样返还。</summary>
    internal sealed class S310System : AbilitySystem
    {
        internal S310System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 返还的痛也落在自己身上
        }
    }

    /// <summary>311 命定：让目标注定失败，挣扎越久败得越彻底。</summary>
    internal sealed class S311System : AbilitySystem
    {
        internal S311System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身也失去斗志
        }
    }

    /// <summary>312 交换：失去一部分自己，换回对周围的一次清算。</summary>
    internal sealed class S312System : AbilitySystem
    {
        internal S312System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage); // 失去的 A
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 换回的 B
        }
    }

    /// <summary>313 天命护体：以天命抵消一次必死之灾，每用一次天命薄一分。</summary>
    internal sealed class S313System : AbilitySystem
    {
        internal S313System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 天命被消耗
        }
    }

    /// <summary>314 厄运缠身：厄运像火一样附着，持续削弱目标运势。</summary>
    internal sealed class S314System : AbilitySystem
    {
        internal S314System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius, 3f, 1.1f); // 挥之不去
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), "weakened", 1f);
        }
    }

    /// <summary>315 命运编织：在领域内编排胜负，被编入败局者难以脱身。</summary>
    internal sealed class S315System : AbilitySystem
    {
        internal S315System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 自身被命运之网缠住
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 0.8f);
        }
    }

    /// <summary>316 等价交换：用自身状态换攻击，换来多少就先付出多少。</summary>
    internal sealed class S316System : AbilitySystem
    {
        internal S316System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f); // 先付出的那一份
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>317 命运之轮：转动一次随机改写局势，起落不由人。</summary>
    internal sealed class S317System : AbilitySystem
    {
        internal S317System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            int roll = Random.Range(0, 3);
            if (roll == 0) AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            else if (roll == 1) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            else AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 0.9f);
        }
    }

    /// <summary>318 因果锁链：锁住因果，让报应无处可逃。</summary>
    internal sealed class S318System : AbilitySystem
    {
        internal S318System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自身也被锁链缚住
        }
    }

    /// <summary>320 宿命对决：把双方拖入同一水平线，再以命相搏。</summary>
    internal sealed class S320System : AbilitySystem
    {
        internal S320System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f); // 能力被拉平
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f); // 难逃宿命对决
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 对决场内受制无法脱身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }

    /// <summary>321 命运共享：与敌同命，伤敌一分自损半分。</summary>
    internal sealed class S321System : AbilitySystem
    {
        internal S321System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f); // 与敌同命
        }
    }

    /// <summary>322 时来运转：运势在领域内整体反转，敌衰己盛。</summary>
    internal sealed class S322System : AbilitySystem
    {
        internal S322System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 运势反转不定
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
        }
    }

    /// <summary>323 因果审判：按目标当前的伤势作出判决，罪重者罚重。</summary>
    internal sealed class S323System : AbilitySystem
    {
        internal S323System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float guilt = pCtx.Target != null ? 1f - pCtx.Target.getHealthRatio() : 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + guilt * 0.25f) * pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自身也要问心无愧
        }
    }

    /// <summary>324 命运改写：把目标的一段前路直接改写，改得越深反噬越强。</summary>
    internal sealed class S324System : AbilitySystem
    {
        internal S324System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 遭天遣
        }
    }

    /// <summary>325 孤注：押上一切换一次终结一击，筹码越大越难回头。</summary>
    internal sealed class S325System : AbilitySystem
    {
        internal S325System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + missing * 0.5f) * pCtx.Stage;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f + pCtx.Stage); // 押上的一切
        }
    }

    /// <summary>326 命运闭环：让一段时间回到起点，循环越久越难脱身。</summary>
    internal sealed class S326System : AbilitySystem
    {
        internal S326System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f); // 困在宿命环中
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1f);
        }
    }

    /// <summary>327 福祸相依：福祸在目标身上快速翻转，连施法者也难辨。</summary>
    internal sealed class S327System : AbilitySystem
    {
        internal S327System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (Random.value < 0.5f)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 3f);
        }
    }

    /// <summary>328 命运之秤：称量双方命数，重者胜、轻者受创。</summary>
    internal sealed class S328System : AbilitySystem
    {
        internal S328System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            float mine = pCtx.Caster.getHealthRatio();
            float theirs = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 0.5f;
            if (mine + 0.05f * pCtx.Stage >= theirs)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            else
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己被称轻
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            }
        }
    }

    /// <summary>329 命定之死：为目标定下死期，越接近死期伤害越重。</summary>
    internal sealed class S329System : AbilitySystem
    {
        internal S329System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool doomed = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (doomed ? 0.45f : 0.16f) * pCtx.Stage);
            if (doomed) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 听见大限脚步
        }
    }

    /// <summary>330 命运主宰：在领域内随意安排结局，主宰越久反噬越重。</summary>
    internal sealed class S330System : AbilitySystem
    {
        internal S330System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.45f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 难逃主宰之责
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
        }
    }
}
