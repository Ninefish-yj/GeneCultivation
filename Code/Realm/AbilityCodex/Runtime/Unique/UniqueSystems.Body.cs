// ============================================================
// 文件: UniqueSystems.Body.cs
// 职责: Body 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsBody
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_071", pEntry => new S071System(pEntry));
            AbilitySystemRegistry.Override("sprite_072", pEntry => new S072System(pEntry));
            AbilitySystemRegistry.Override("sprite_073", pEntry => new S073System(pEntry));
            AbilitySystemRegistry.Override("sprite_074", pEntry => new S074System(pEntry));
            AbilitySystemRegistry.Override("sprite_075", pEntry => new S075System(pEntry));
            AbilitySystemRegistry.Override("sprite_076", pEntry => new S076System(pEntry));
            AbilitySystemRegistry.Override("sprite_077", pEntry => new S077System(pEntry));
            AbilitySystemRegistry.Override("sprite_078", pEntry => new S078System(pEntry));
            AbilitySystemRegistry.Override("sprite_079", pEntry => new S079System(pEntry));
            AbilitySystemRegistry.Override("sprite_080", pEntry => new S080System(pEntry));
            AbilitySystemRegistry.Override("sprite_081", pEntry => new S081System(pEntry));
            AbilitySystemRegistry.Override("sprite_082", pEntry => new S082System(pEntry));
            AbilitySystemRegistry.Override("sprite_083", pEntry => new S083System(pEntry));
            AbilitySystemRegistry.Override("sprite_084", pEntry => new S084System(pEntry));
            AbilitySystemRegistry.Override("sprite_085", pEntry => new S085System(pEntry));
            AbilitySystemRegistry.Override("sprite_086", pEntry => new S086System(pEntry));
            AbilitySystemRegistry.Override("sprite_087", pEntry => new S087System(pEntry));
            AbilitySystemRegistry.Override("sprite_088", pEntry => new S088System(pEntry));
            AbilitySystemRegistry.Override("sprite_089", pEntry => new S089System(pEntry));
            AbilitySystemRegistry.Override("sprite_090", pEntry => new S090System(pEntry));
            AbilitySystemRegistry.Override("sprite_092", pEntry => new S092System(pEntry));
            AbilitySystemRegistry.Override("sprite_093", pEntry => new S093System(pEntry));
            AbilitySystemRegistry.Override("sprite_094", pEntry => new S094System(pEntry));
            AbilitySystemRegistry.Override("sprite_095", pEntry => new S095System(pEntry));
            AbilitySystemRegistry.Override("sprite_096", pEntry => new S096System(pEntry));
            AbilitySystemRegistry.Override("sprite_097", pEntry => new S097System(pEntry));
            AbilitySystemRegistry.Override("sprite_098", pEntry => new S098System(pEntry));
            AbilitySystemRegistry.Override("sprite_099", pEntry => new S099System(pEntry));
        }
    }

    /// <summary>071 神经加速：神经传导翻倍，闪避拉长并以余力回气。</summary>
    internal sealed class S071System : AbilitySystem
    {
        internal S071System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>072 骨刺：窄域爆出骨刃，兼作护甲，伤重而控短。</summary>
    internal sealed class S072System : AbilitySystem
    {
        internal S072System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.26f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>073 灵敏：身法柔韧无比，长闪避并借扭转之势进入狂暴。</summary>
    internal sealed class S073System : AbilitySystem
    {
        internal S073System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f);
        }
    }

    /// <summary>074 铁胃：吞物化力，范围内汲取养分并凝出护体。</summary>
    internal sealed class S074System : AbilitySystem
    {
        internal S074System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.32f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f);
        }
    }

    /// <summary>075 兽皮：皮肤粗厚如革，长时护体并缓慢自愈。</summary>
    internal sealed class S075System : AbilitySystem
    {
        internal S075System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>076 裂骨：骨骼错位出奇招，闪身并以非人角度反击。</summary>
    internal sealed class S076System : AbilitySystem
    {
        internal S076System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>077 血怒：伤越重怒越盛，狂暴时长按缺失生命延伸。</summary>
    internal sealed class S077System : AbilitySystem
    {
        internal S077System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(4f + missing * 4f, 4f, 8f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.03f));
        }
    }

    /// <summary>078 钢牙：牙爪硬化如钢，贴脸撕咬，重创并震慑。</summary>
    internal sealed class S078System : AbilitySystem
    {
        internal S078System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.36f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>079 缩骨：缩身钻隙脱困，闪避极长但身形迟滞。</summary>
    internal sealed class S079System : AbilitySystem
    {
        internal S079System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>080 巨盾：角质隆起成墙，正面极硬、转身迟缓。</summary>
    internal sealed class S080System : AbilitySystem
    {
        internal S080System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
        }
    }

    /// <summary>081 寸劲：全身之力聚于一点，极窄极重的一击。</summary>
    internal sealed class S081System : AbilitySystem
    {
        internal S081System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.42f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f);
        }
    }

    /// <summary>082 铁血：血稠速凝，按伤势封口并覆一层血痂。</summary>
    internal sealed class S082System : AbilitySystem
    {
        internal S082System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.10f + missing * 0.18f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f);
        }
    }

    /// <summary>083 千钧力：力能举鼎，一次横扫荡平近前。</summary>
    internal sealed class S083System : AbilitySystem
    {
        internal S083System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.30f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1f);
        }
    }

    /// <summary>084 影缚：影缠敌影，长时拖慢并削弱，自身亦受影牵。</summary>
    internal sealed class S084System : AbilitySystem
    {
        internal S084System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

    /// <summary>085 换血：强行换血稀释敌体，吸血自补。</summary>
    internal sealed class S085System : AbilitySystem
    {
        internal S085System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
        }
    }

    /// <summary>086 通背：力从背出、角度诡谲，狠击但力向难控。</summary>
    internal sealed class S086System : AbilitySystem
    {
        internal S086System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.28f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 0.8f);
        }
    }

    /// <summary>087 沸血护体：血沸成焰，近身者被灼，己身覆血火之护。</summary>
    internal sealed class S087System : AbilitySystem
    {
        internal S087System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>088 铜筋铁骨：筋骨同强，护体与狂暴并行。</summary>
    internal sealed class S088System : AbilitySystem
    {
        internal S088System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
        }
    }

    /// <summary>089 百会：周身皆可发力，内圈重创、外圈扫荡。</summary>
    internal sealed class S089System : AbilitySystem
    {
        internal S089System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float inner = Mathf.Clamp(radius * 0.7f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
        }
    }

    /// <summary>090 换心：以心代死，按伤势回天并凝护，代价是日渐无情。</summary>
    internal sealed class S090System : AbilitySystem
    {
        internal S090System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.20f + missing * 0.30f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 1.5f);
        }
    }

    /// <summary>092 无相：身形随物而变，难以命中，并令近敌生疑。</summary>
    internal sealed class S092System : AbilitySystem
    {
        internal S092System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
        }
    }

    /// <summary>093 血影分身：血凝分身协同围攻，主体借势狂战、缓慢补血。</summary>
    internal sealed class S093System : AbilitySystem
    {
        internal S093System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.015f);
        }
    }

    /// <summary>094 撑天柱：身躯撑起一方，领域内持续加固护体并震击。</summary>
    internal sealed class S094System : AbilitySystem
    {
        internal S094System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>095 不灭躯：伤口瞬合，按伤势大回并滋养周身。</summary>
    internal sealed class S095System : AbilitySystem
    {
        internal S095System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.18f + missing * 0.22f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>096 大地震：力灌大地，广域震荡震慑并拖慢，自身难稳。</summary>
    internal sealed class S096System : AbilitySystem
    {
        internal S096System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.20f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1f);
        }
    }

    /// <summary>097 万钧：一身重若山岳，落足处内圈碎骨、外圈塌陷。</summary>
    internal sealed class S097System : AbilitySystem
    {
        internal S097System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float inner = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            float outer = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.34f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, outer, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, inner, "stunned", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>098 轮回身：濒死重塑，按缺失生命返巅峰并短暂脱身。</summary>
    internal sealed class S098System : AbilitySystem
    {
        internal S098System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.25f + missing * 0.35f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>099 肉身成圣：凡躯升华，攻防同臻极致并持续自愈。</summary>
    internal sealed class S099System : AbilitySystem
    {
        internal S099System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 9f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
        }
    }

}
