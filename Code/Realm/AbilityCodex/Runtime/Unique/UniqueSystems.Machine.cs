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

    /// <summary>331 磁暴：强磁场扯乱铁器，领域内持续麻痹并拖慢，自身也被磁力撕扯。</summary>
    internal sealed class S331System : AbilitySystem
    {
        internal S331System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.4f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 7f), 3.8f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.75f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }

    /// <summary>332 钢铁之躯：周身金属化，硬如铁壁，却僵硬迟缓。</summary>
    internal sealed class S332System : AbilitySystem
    {
        internal S332System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.0f);
        }
    }

    /// <summary>333 过载：机体超频，增益拉满，近身输出暴涨，代价是自身过热。</summary>
    internal sealed class S333System : AbilitySystem
    {
        internal S333System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "burning", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
        }
    }

    /// <summary>334 念力操控：念力领域钳住机械，周期麻痹并削弱其中目标。</summary>
    internal sealed class S334System : AbilitySystem
    {
        internal S334System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.3f, 7f), 3.6f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.3f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.85f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
        }
    }

    /// <summary>335 能量护盾：展开能量屏障，持续自我补盾并迟滞靠近者。</summary>
    internal sealed class S335System : AbilitySystem
    {
        internal S335System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.3f, 7f), 4.2f, 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.3f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
        }
    }

    /// <summary>337 合金皮肤：轻质合金覆体，高护盾并封住伤口，但重量拖慢动作。</summary>
    internal sealed class S337System : AbilitySystem
    {
        internal S337System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f);
        }
    }

    /// <summary>338 拼装：先以零件标记目标，二次触发时拼装成形并夹住周围。</summary>
    internal sealed class S338System : AbilitySystem
    {
        internal S338System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f),
                    "slowness", 3f);
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>339 电流：电击标记目标后沿铁器连锁扩散，震麻更大范围。</summary>
    internal sealed class S339System : AbilitySystem
    {
        internal S339System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
        }
    }

    /// <summary>340 拆解：标记机械结构，二次命中令其瞬间解体并瘫软。</summary>
    internal sealed class S340System : AbilitySystem
    {
        internal S340System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.32f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
        }
    }

    /// <summary>341 磁轨：借磁力把自己弹射出去，窄道冲击并震退。</summary>
    internal sealed class S341System : AbilitySystem
    {
        internal S341System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.26f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }
    }

    /// <summary>342 铁流：金属化作流体漫开，长时拖慢并缓缓碾压场中目标。</summary>
    internal sealed class S342System : AbilitySystem
    {
        internal S342System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 7f), 4.6f, 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
        }
    }

    /// <summary>343 齿轮心：机械心脏稳定供能，长效增伤并回补机体。</summary>
    internal sealed class S343System : AbilitySystem
    {
        internal S343System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
        }
    }

    /// <summary>344 合金骨：合金骨架沉重坚固，高护盾，落地余波震敌但自身迟缓。</summary>
    internal sealed class S344System : AbilitySystem
    {
        internal S344System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>345 蒸汽：高压蒸汽推动自身脱离，同时烫伤后方扇形目标。</summary>
    internal sealed class S345System : AbilitySystem
    {
        internal S345System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.6f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
        }
    }

    /// <summary>346 发条：上紧发条短时增幅行动，松弛后短暂僵滞。</summary>
    internal sealed class S346System : AbilitySystem
    {
        internal S346System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

    /// <summary>347 镜面反射：架起镜面护盾，将来袭能量弹回，周围目标反受震慑。</summary>
    internal sealed class S347System : AbilitySystem
    {
        internal S347System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.8f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
        }
    }

    /// <summary>348 临界：机体逼至临界点，极致增伤并近身爆燃，自身也过热。</summary>
    internal sealed class S348System : AbilitySystem
    {
        internal S348System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "burning", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
        }
    }

    /// <summary>349 磁力抓取：磁力锁定目标，二次触发擒住并长时间压制。</summary>
    internal sealed class S349System : AbilitySystem
    {
        internal S349System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f),
                    "stunned", 4.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 6.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>350 解构：看破结构弱点，标记后一击瓦解并留下虚弱破绽。</summary>
    internal sealed class S350System : AbilitySystem
    {
        internal S350System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f),
                    "weakened", 3f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.34f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
        }
    }

    /// <summary>351 电磁网：撒下密网困敌，网中目标反复触电麻痹。</summary>
    internal sealed class S351System : AbilitySystem
    {
        internal S351System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            AbilityKit.SpawnField(pCtx, radius, 4.4f, 1.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>352 能量刃：能量凝成窄刃，一刀高爆斩击并震断目标。</summary>
    internal sealed class S352System : AbilitySystem
    {
        internal S352System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.32f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
        }
    }

    /// <summary>353 力场：周身力场推开靠近者，持续补盾并迟滞冲击。</summary>
    internal sealed class S353System : AbilitySystem
    {
        internal S353System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 7f), 4.6f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>354 磁力飞行：借磁悬浮高速腾挪，身后磁压残留拖慢追兵。</summary>
    internal sealed class S354System : AbilitySystem
    {
        internal S354System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.4f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }

    /// <summary>355 熔铸：熔融金属泼洒成锥，留下长时间灼烧，自身也被溅伤。</summary>
    internal sealed class S355System : AbilitySystem
    {
        internal S355System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "burning", 1f);
        }
    }

    /// <summary>356 静电场：布下高压静电场，触者持续触电并受击。</summary>
    internal sealed class S356System : AbilitySystem
    {
        internal S356System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 7f), 4f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.65f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>357 遥控：先接管标记机械，二次触发锁死其行动，精神反噬自身。</summary>
    internal sealed class S357System : AbilitySystem
    {
        internal S357System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f),
                    "stunned", 2f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
        }
    }

    /// <summary>358 谐震：共振波由内向外扩散，内圈碎裂、外圈震荡拖慢。</summary>
    internal sealed class S358System : AbilitySystem
    {
        internal S358System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float inner = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            float outer = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, inner, "stunned", 2.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, outer,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, outer, "slowness", 2.5f);
        }
    }

    /// <summary>359 磁极反转：标记后颠倒磁极，令目标失序长僵，自身方向感也乱。</summary>
    internal sealed class S359System : AbilitySystem
    {
        internal S359System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f),
                    "slowness", 3f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>360 液压：液压爆发近身重击，内圈崩震、外圈冲击拖慢。</summary>
    internal sealed class S360System : AbilitySystem
    {
        internal S360System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float inner = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 7f);
            float outer = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.26f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, inner, "stunned", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, outer,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, outer, "slowness", 2.5f);
        }
    }

    /// <summary>361 自动修复：按缺损快速补血，并展开修复场持续回补与加固。</summary>
    internal sealed class S361System : AbilitySystem
    {
        internal S361System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.22f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.2f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 0.9f);
        }
    }

    /// <summary>362 逻辑锁：标记后注入逻辑悖论，令目标陷入长时死循环。</summary>
    internal sealed class S362System : AbilitySystem
    {
        internal S362System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f),
                    "stunned", 3.8f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1f);
        }
    }

    /// <summary>363 高温刃：炽热刀刃窄域重斩，伤口持续灼烧。</summary>
    internal sealed class S363System : AbilitySystem
    {
        internal S363System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.23f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4.5f);
        }
    }

}
