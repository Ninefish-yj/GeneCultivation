// ============================================================
// 文件: UniqueSystems.Machine.cs
// 职责: Machine 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsMachine
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_331", pEntry => new S331System(pEntry));
            AbilitySystemRegistry.Override("sprite_332", pEntry => new S332System(pEntry));
            AbilitySystemRegistry.Override("sprite_333", pEntry => new S333System(pEntry));
            AbilitySystemRegistry.Override("sprite_334", pEntry => new S334System(pEntry));
            AbilitySystemRegistry.Override("sprite_335", pEntry => new S335System(pEntry));
            AbilitySystemRegistry.Override("sprite_337", pEntry => new S337System(pEntry));
            AbilitySystemRegistry.Override("sprite_338", pEntry => new S338System(pEntry));
            AbilitySystemRegistry.Override("sprite_339", pEntry => new S339System(pEntry));
            AbilitySystemRegistry.Override("sprite_340", pEntry => new S340System(pEntry));
            AbilitySystemRegistry.Override("sprite_341", pEntry => new S341System(pEntry));
            AbilitySystemRegistry.Override("sprite_342", pEntry => new S342System(pEntry));
            AbilitySystemRegistry.Override("sprite_343", pEntry => new S343System(pEntry));
            AbilitySystemRegistry.Override("sprite_344", pEntry => new S344System(pEntry));
            AbilitySystemRegistry.Override("sprite_345", pEntry => new S345System(pEntry));
            AbilitySystemRegistry.Override("sprite_346", pEntry => new S346System(pEntry));
            AbilitySystemRegistry.Override("sprite_347", pEntry => new S347System(pEntry));
            AbilitySystemRegistry.Override("sprite_348", pEntry => new S348System(pEntry));
            AbilitySystemRegistry.Override("sprite_349", pEntry => new S349System(pEntry));
            AbilitySystemRegistry.Override("sprite_350", pEntry => new S350System(pEntry));
            AbilitySystemRegistry.Override("sprite_351", pEntry => new S351System(pEntry));
            AbilitySystemRegistry.Override("sprite_352", pEntry => new S352System(pEntry));
            AbilitySystemRegistry.Override("sprite_353", pEntry => new S353System(pEntry));
            AbilitySystemRegistry.Override("sprite_354", pEntry => new S354System(pEntry));
            AbilitySystemRegistry.Override("sprite_355", pEntry => new S355System(pEntry));
            AbilitySystemRegistry.Override("sprite_356", pEntry => new S356System(pEntry));
            AbilitySystemRegistry.Override("sprite_357", pEntry => new S357System(pEntry));
            AbilitySystemRegistry.Override("sprite_358", pEntry => new S358System(pEntry));
            AbilitySystemRegistry.Override("sprite_359", pEntry => new S359System(pEntry));
            AbilitySystemRegistry.Override("sprite_360", pEntry => new S360System(pEntry));
            AbilitySystemRegistry.Override("sprite_361", pEntry => new S361System(pEntry));
            AbilitySystemRegistry.Override("sprite_362", pEntry => new S362System(pEntry));
            AbilitySystemRegistry.Override("sprite_363", pEntry => new S363System(pEntry));
        }
    }

    /// <summary>331 磁暴：雷作根基，领域范围增强为其骨。</summary>
    internal sealed class S331System : AbilitySystem
    {
        internal S331System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>332 钢铁之躯：取雷之性，护甲增强。</summary>
    internal sealed class S332System : AbilitySystem
    {
        internal S332System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>333 过载：以雷为本源，攻击力增强。</summary>
    internal sealed class S333System : AbilitySystem
    {
        internal S333System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>334 念力操控：强作根基，领域范围增强为其骨。</summary>
    internal sealed class S334System : AbilitySystem
    {
        internal S334System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>335 能量护盾：取金之性，伤害减免增强。</summary>
    internal sealed class S335System : AbilitySystem
    {
        internal S335System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.1f);
        }
    }

    /// <summary>337 合金皮肤：雷作根基，护甲增强为其骨。</summary>
    internal sealed class S337System : AbilitySystem
    {
        internal S337System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>338 拼装：取金之性，领域范围增强。</summary>
    internal sealed class S338System : AbilitySystem
    {
        internal S338System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>339 电流：以雷为本源，溅射伤害增强。</summary>
    internal sealed class S339System : AbilitySystem
    {
        internal S339System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, "stunned", 4f);
        }
    }

    /// <summary>340 拆解：强作根基，攻击力增强为其骨。</summary>
    internal sealed class S340System : AbilitySystem
    {
        internal S340System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>341 磁轨：取雷之性，移动与闪避增强。</summary>
    internal sealed class S341System : AbilitySystem
    {
        internal S341System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "stunned", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>342 铁流：以强为本源，领域范围增强。</summary>
    internal sealed class S342System : AbilitySystem
    {
        internal S342System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>343 齿轮心：金作根基，攻击力增强为其骨。</summary>
    internal sealed class S343System : AbilitySystem
    {
        internal S343System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>344 合金骨：取金之性，护甲增强。</summary>
    internal sealed class S344System : AbilitySystem
    {
        internal S344System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>345 蒸汽：以火为本源，持续灼烧伤害增强。</summary>
    internal sealed class S345System : AbilitySystem
    {
        internal S345System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "burning", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>346 发条：雷作根基，攻击力增强为其骨。</summary>
    internal sealed class S346System : AbilitySystem
    {
        internal S346System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>347 镜面反射：取强之性，伤害减免增强。</summary>
    internal sealed class S347System : AbilitySystem
    {
        internal S347System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>348 临界：以火为本源，攻击力增强。</summary>
    internal sealed class S348System : AbilitySystem
    {
        internal S348System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>349 磁力抓取：金作根基，控制时长增强为其骨。</summary>
    internal sealed class S349System : AbilitySystem
    {
        internal S349System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>350 解构：取雷之性，攻击力增强。</summary>
    internal sealed class S350System : AbilitySystem
    {
        internal S350System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>351 电磁网：以强为本源，领域范围增强。</summary>
    internal sealed class S351System : AbilitySystem
    {
        internal S351System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>352 能量刃：强作根基，攻击力增强为其骨。</summary>
    internal sealed class S352System : AbilitySystem
    {
        internal S352System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.21f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>353 力场：取金之性，伤害减免增强。</summary>
    internal sealed class S353System : AbilitySystem
    {
        internal S353System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 0.9f);
        }
    }

    /// <summary>354 磁力飞行：以强为本源，移动与闪避增强。</summary>
    internal sealed class S354System : AbilitySystem
    {
        internal S354System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
        }
    }

    /// <summary>355 熔铸：雷作根基，持续灼烧伤害增强为其骨。</summary>
    internal sealed class S355System : AbilitySystem
    {
        internal S355System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "burning", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>356 静电场：取雷之性，领域范围增强。</summary>
    internal sealed class S356System : AbilitySystem
    {
        internal S356System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>357 遥控：以雷为本源，控制时长增强。</summary>
    internal sealed class S357System : AbilitySystem
    {
        internal S357System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>358 谐震：金作根基，溅射伤害增强为其骨。</summary>
    internal sealed class S358System : AbilitySystem
    {
        internal S358System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1f, "stunned", 4.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>359 磁极反转：取金之性，控制时长增强。</summary>
    internal sealed class S359System : AbilitySystem
    {
        internal S359System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>360 液压：以强为本源，攻击力增强。</summary>
    internal sealed class S360System : AbilitySystem
    {
        internal S360System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>361 自动修复：金作根基，最大生命与治疗增强为其骨。</summary>
    internal sealed class S361System : AbilitySystem
    {
        internal S361System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>362 逻辑锁：取强之性，控制时长增强。</summary>
    internal sealed class S362System : AbilitySystem
    {
        internal S362System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>363 高温刃：以雷为本源，持续灼烧伤害增强。</summary>
    internal sealed class S363System : AbilitySystem
    {
        internal S363System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.19f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "burning", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

}