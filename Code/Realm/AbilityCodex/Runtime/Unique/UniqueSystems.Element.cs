// ============================================================
// 文件: UniqueSystems.Element.cs
// 职责: Element 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsElement
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_002", pEntry => new S002System(pEntry));
            AbilitySystemRegistry.Override("sprite_005", pEntry => new S005System(pEntry));
            AbilitySystemRegistry.Override("sprite_006", pEntry => new S006System(pEntry));
            AbilitySystemRegistry.Override("sprite_007", pEntry => new S007System(pEntry));
            AbilitySystemRegistry.Override("sprite_008", pEntry => new S008System(pEntry));
            AbilitySystemRegistry.Override("sprite_009", pEntry => new S009System(pEntry));
            AbilitySystemRegistry.Override("sprite_010", pEntry => new S010System(pEntry));
            AbilitySystemRegistry.Override("sprite_011", pEntry => new S011System(pEntry));
            AbilitySystemRegistry.Override("sprite_012", pEntry => new S012System(pEntry));
            AbilitySystemRegistry.Override("sprite_014", pEntry => new S014System(pEntry));
            AbilitySystemRegistry.Override("sprite_015", pEntry => new S015System(pEntry));
            AbilitySystemRegistry.Override("sprite_016", pEntry => new S016System(pEntry));
            AbilitySystemRegistry.Override("sprite_017", pEntry => new S017System(pEntry));
            AbilitySystemRegistry.Override("sprite_018", pEntry => new S018System(pEntry));
            AbilitySystemRegistry.Override("sprite_019", pEntry => new S019System(pEntry));
            AbilitySystemRegistry.Override("sprite_020", pEntry => new S020System(pEntry));
            AbilitySystemRegistry.Override("sprite_021", pEntry => new S021System(pEntry));
            AbilitySystemRegistry.Override("sprite_022", pEntry => new S022System(pEntry));
            AbilitySystemRegistry.Override("sprite_023", pEntry => new S023System(pEntry));
            AbilitySystemRegistry.Override("sprite_024", pEntry => new S024System(pEntry));
            AbilitySystemRegistry.Override("sprite_025", pEntry => new S025System(pEntry));
            AbilitySystemRegistry.Override("sprite_026", pEntry => new S026System(pEntry));
            AbilitySystemRegistry.Override("sprite_027", pEntry => new S027System(pEntry));
            AbilitySystemRegistry.Override("sprite_028", pEntry => new S028System(pEntry));
            AbilitySystemRegistry.Override("sprite_029", pEntry => new S029System(pEntry));
            AbilitySystemRegistry.Override("sprite_030", pEntry => new S030System(pEntry));
            AbilitySystemRegistry.Override("sprite_031", pEntry => new S031System(pEntry));
            AbilitySystemRegistry.Override("sprite_032", pEntry => new S032System(pEntry));
            AbilitySystemRegistry.Override("sprite_033", pEntry => new S033System(pEntry));
        }
    }

    /// <summary>002 潮汐牵引：潮水外扩又回拉，外圈拖慢、内圈被浪头撞伤。</summary>
    internal sealed class S002System : AbilitySystem
    {
        internal S002System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.6f);
        }
    }

    /// <summary>005 静水镜：镜面凝滞，护体之余将冲击映回四周。</summary>
    internal sealed class S005System : AbilitySystem
    {
        internal S005System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>006 风化：岁月压缩成域，域内万物加速腐朽。</summary>
    internal sealed class S006System : AbilitySystem
    {
        internal S006System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f), 5.5f, 1.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }

    /// <summary>007 磁极：铁磁汇聚于一点，静止即被定住；自身也带同极磁性。</summary>
    internal sealed class S007System : AbilitySystem
    {
        internal S007System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.35f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>008 熔炉之心：心火随情绪升温，越愤怒炉温越高。</summary>
    internal sealed class S008System : AbilitySystem
    {
        internal S008System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3.5f + missing * 3f, 2f, 8f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "burning", 2f);
        }
    }

    /// <summary>009 风之回廊：风道成型不散，行于其中身轻，逆行者被割。</summary>
    internal sealed class S009System : AbilitySystem
    {
        internal S009System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4.5f, 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>010 地脉：地脉隆起成壁，站在脉上者得大地庇护。</summary>
    internal sealed class S010System : AbilitySystem
    {
        internal S010System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f), 4.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }

    /// <summary>011 沸点：液体触之即沸，蒸汽爆开后再烫伤一圈。</summary>
    internal sealed class S011System : AbilitySystem
    {
        internal S011System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.28f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.4f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>012 流沙：地面失去支撑，越挣越陷，行动被拖入沙中。</summary>
    internal sealed class S012System : AbilitySystem
    {
        internal S012System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "weakened", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>014 冰凌：气温凝作尖锥贯穿一点，碎冰四溅。</summary>
    internal sealed class S014System : AbilitySystem
    {
        internal S014System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>015 瘴气：毒雾自行扩散，吸入者体力与根基一同虚耗。</summary>
    internal sealed class S015System : AbilitySystem
    {
        internal S015System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 6f, 1.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>016 盐蚀：盐晶析出崩解护甲，蚀下的生机反哺施法者。</summary>
    internal sealed class S016System : AbilitySystem
    {
        internal S016System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>017 霜花：冰花在脚下绽放，花开花谢间冻结一片。</summary>
    internal sealed class S017System : AbilitySystem
    {
        internal S017System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f), 4.5f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }

    /// <summary>018 硫焰：黄焰带毒，烧灼之余伤口久久不能收口。</summary>
    internal sealed class S018System : AbilitySystem
    {
        internal S018System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f);
        }
    }

    /// <summary>019 虹吸：架起压力差，把一侧的生命抽向另一侧。</summary>
    internal sealed class S019System : AbilitySystem
    {
        internal S019System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            if (pCtx.Caster.getHealthRatio() < 0.55f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
        }
    }

    /// <summary>020 静爆：先埋一声无声之爆，应验时掀翻一圈。</summary>
    internal sealed class S020System : AbilitySystem
    {
        internal S020System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.2f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.2f, 1.2f, 7f), "stunned", 2.6f);
        }
    }

    /// <summary>021 沸血：血沸腾换取速度与力，伤得越重烧得越旺。</summary>
    internal sealed class S021System : AbilitySystem
    {
        internal S021System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(4f + missing * 2.5f, 2f, 9f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.11f);
        }
    }

    /// <summary>022 雾隐：身形化入薄雾，雾隙中窥敌，敌在雾中迟滞。</summary>
    internal sealed class S022System : AbilitySystem
    {
        internal S022System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>023 霜噬：以血为引，冻伤顺血脉蔓延入骨。</summary>
    internal sealed class S023System : AbilitySystem
    {
        internal S023System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
        }
    }

    /// <summary>024 风刃：气流压成薄刃斩出，刃后留一道稀薄真空。</summary>
    internal sealed class S024System : AbilitySystem
    {
        internal S024System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 7f);
            float wide = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, wide, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "slowness", 2f);
        }
    }

    /// <summary>025 浊流：搅浑水流与视野，敌人在浑浊中失向。</summary>
    internal sealed class S025System : AbilitySystem
    {
        internal S025System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
        }
    }

    /// <summary>026 引燃：点燃目标身上已有火种，火势借风蔓延。</summary>
    internal sealed class S026System : AbilitySystem
    {
        internal S026System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.5f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>027 雷狱：雷网落地成囚，网中目标反复遭电击。</summary>
    internal sealed class S027System : AbilitySystem
    {
        internal S027System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 6f, 1.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>028 焚风：高温干风掠过，水分被抽干，万物焦枯。</summary>
    internal sealed class S028System : AbilitySystem
    {
        internal S028System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.2f, 1.2f, 7f), "slowness", 3f);
        }
    }

    /// <summary>029 玄冰：近乎透明的薄冰铺开，血脉在无形中冻结。</summary>
    internal sealed class S029System : AbilitySystem
    {
        internal S029System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f), 5.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>030 熔天：云层化作坠落火雨，覆盖大片战场。</summary>
    internal sealed class S030System : AbilitySystem
    {
        internal S030System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f), 5f, 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>031 寂灭寒潮：温度逼近绝对零度，分子与行动一并停滞。</summary>
    internal sealed class S031System : AbilitySystem
    {
        internal S031System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f), 5.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>032 雷劫：天雷连轰一处，落点之外余波震散。</summary>
    internal sealed class S032System : AbilitySystem
    {
        internal S032System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.34f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.8f, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>033 万象归尘：结构加速崩解为尘，崩散之力反哺施法者。</summary>
    internal sealed class S033System : AbilitySystem
    {
        internal S033System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            if (pCtx.Caster.getHealthRatio() < 0.6f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

}
