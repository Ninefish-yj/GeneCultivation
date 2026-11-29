// ============================================================
// 文件: UniqueSystems.Machine.cs
// 职责: Machine 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条围绕磁场、金属化、超频或能量展开；
//       段位改变失控程度，三段普遍带机械性反噬。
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

    /// <summary>331 磁暴：强磁场让铁磁失控飞旋，连施法者也被撕扯。</summary>
    internal sealed class S331System : AbilitySystem
    {
        internal S331System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 8f), "slowness", 0.8f);
        }
    }

    /// <summary>332 钢铁之躯：整体金属化，硬得刀枪不入，也硬得难以转身。</summary>
    internal sealed class S332System : AbilitySystem
    {
        internal S332System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f); // 力量暴涨
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 僵硬如铁
        }
    }

    /// <summary>333 过载：短时间超频，输出翻倍，代价是机体过热。</summary>
    internal sealed class S333System : AbilitySystem
    {
        internal S333System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f); // 过热
        }
    }

    /// <summary>334 念力操控：以精神力拆装机械，操控越深精神越痛。</summary>
    internal sealed class S334System : AbilitySystem
    {
        internal S334System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 精神被机械反噬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
        }
    }

    /// <summary>335 能量护盾：可调强度的能量屏障，撑得越久能量越空。</summary>
    internal sealed class S335System : AbilitySystem
    {
        internal S335System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 2f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 能量储备掏空
        }
    }

    /// <summary>337 合金皮肤：覆盖轻质合金，防护周全但压得行动迟缓。</summary>
    internal sealed class S337System : AbilitySystem
    {
        internal S337System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f), "weakened", 2f);
        }
    }

    /// <summary>338 拼装：就地取材拼出机械装置，装置会替施法者持续作战。</summary>
    internal sealed class S338System : AbilitySystem
    {
        internal S338System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 被自己拼装的机械缠住
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>339 电流：电流沿物体传导，链上的人一起发麻。</summary>
    internal sealed class S339System : AbilitySystem
    {
        internal S339System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 自身常遭电击
        }
    }

    /// <summary>340 拆解：看穿结构弱点，一击让机械体散成零件。</summary>
    internal sealed class S340System : AbilitySystem
    {
        internal S340System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool weak = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.45f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (weak ? 0.4f : 0.18f) * pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 看清自身脆弱
        }
    }

    /// <summary>341 磁轨：借磁力把自己弹射出去，落地时震伤筋骨。</summary>
    internal sealed class S341System : AbilitySystem
    {
        internal S341System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 反作用力震伤
        }
    }

    /// <summary>342 铁流：固态金属像水一样流淌，把战场变成泥沼。</summary>
    internal sealed class S342System : AbilitySystem
    {
        internal S342System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 险被铁流吞没
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1f);
        }
    }

    /// <summary>343 齿轮心：机械心脏提供稳定动力，也带走人性的温度。</summary>
    internal sealed class S343System : AbilitySystem
    {
        internal S343System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 失去人性温度
        }
    }

    /// <summary>344 合金骨：骨骼换成合金，坚不可摧却压得行动艰难。</summary>
    internal sealed class S344System : AbilitySystem
    {
        internal S344System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slow", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>345 蒸汽：高压蒸汽推动自身，也把靠近者烫伤。</summary>
    internal sealed class S345System : AbilitySystem
    {
        internal S345System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 4f); // 蒸汽烫伤自己
        }
    }

    /// <summary>346 发条：给自己上紧发条，持续行动，松劲后加倍疲惫。</summary>
    internal sealed class S346System : AbilitySystem
    {
        internal S346System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f); // 发条松后几近瘫痪
        }
    }

    /// <summary>347 镜面反射：镜面把能量打回去，余波也擦过自己。</summary>
    internal sealed class S347System : AbilitySystem
    {
        internal S347System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 承受反射余波
        }
    }

    /// <summary>348 临界：把输出推到临界点，越猛越接近自爆。</summary>
    internal sealed class S348System : AbilitySystem
    {
        internal S348System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 1.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 6f); // 站在临界点
        }
    }

    /// <summary>349 磁力抓取：隔空摄物，抓来的人被磁力钉住。</summary>
    internal sealed class S349System : AbilitySystem
    {
        internal S349System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 磁力反噬经脉
        }
    }

    /// <summary>350 解构：看透机械结构，一击瘫痪；看清自己也心神不宁。</summary>
    internal sealed class S350System : AbilitySystem
    {
        internal S350System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f);
        }
    }

    /// <summary>351 电磁网：撒网困敌，网中电光不断。</summary>
    internal sealed class S351System : AbilitySystem
    {
        internal S351System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 被电网缠身
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }

    /// <summary>352 能量刃：能量凝成实质之刃，切割万物，刃散人虚。</summary>
    internal sealed class S352System : AbilitySystem
    {
        internal S352System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 能量被抽干
        }
    }

    /// <summary>353 力场：偏转靠近之物，也能推出冲击波；力场也困住自己。</summary>
    internal sealed class S353System : AbilitySystem
    {
        internal S353System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 冲击波
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f); // 困于力场
        }
    }

    /// <summary>354 磁力飞行：借磁力凌空，飞得越高越难控制落点。</summary>
    internal sealed class S354System : AbilitySystem
    {
        internal S354System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), 2f, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 被磁力吸引撞伤
        }
    }

    /// <summary>355 熔铸：把金属熔化重塑，飞出的熔液灼穿目标。</summary>
    internal sealed class S355System : AbilitySystem
    {
        internal S355System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius, 3f, 1f); // 熔池
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f); // 熔池持续灼烧
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>356 静电场：脚下处处惊雷，触碰即麻；施法者也带着电。</summary>
    internal sealed class S356System : AbilitySystem
    {
        internal S356System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 静电缠身
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }

    /// <summary>357 遥控：以意念远程接管一台机械，接管越远精神越恍惚。</summary>
    internal sealed class S357System : AbilitySystem
    {
        internal S357System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.8f); // 精神被远程拉扯
        }
    }

    /// <summary>358 谐震：找到共振频率，让目标与自身一起震颤。</summary>
    internal sealed class S358System : AbilitySystem
    {
        internal S358System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.0f, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 内脏受损
        }
    }

    /// <summary>359 磁极反转：让目标身上的磁性反过来，吸变斥、斥变吸。</summary>
    internal sealed class S359System : AbilitySystem
    {
        internal S359System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自身方向感尽失
        }
    }

    /// <summary>360 液压：液压系统瞬间爆发，一击崩山，过后肢体受损。</summary>
    internal sealed class S360System : AbilitySystem
    {
        internal S360System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 冲击震退
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 液压过载
        }
    }

    /// <summary>361 自动修复：机械体自我修复，材料耗尽前几乎打不死。</summary>
    internal sealed class S361System : AbilitySystem
    {
        internal S361System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.12f) * (0.8f + pCtx.Stage * 0.15f);
            AbilityKit.SelfHeal(pCtx.Caster, amount);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 修复材料将尽
        }
    }

    /// <summary>362 逻辑锁：用悖论锁死机械或心智，锁得越深自己也越难思考。</summary>
    internal sealed class S362System : AbilitySystem
    {
        internal S362System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 思维卡死
        }
    }

    /// <summary>363 高温刃：能量凝成高温之刃，斩击附带持续灼烧。</summary>
    internal sealed class S363System : AbilitySystem
    {
        internal S363System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3.5f); // 握不住刀柄
        }
    }
}
