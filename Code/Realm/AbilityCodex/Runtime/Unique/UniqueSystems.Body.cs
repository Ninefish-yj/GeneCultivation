// ============================================================
// 文件: UniqueSystems.Body.cs
// 职责: Body 系 P4 独特子系统（自动生成，一超能一实例）。
// 说明: 机制按 effect/pattern 组合生成；参数仍取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsBody
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_068", pEntry => new S068System(pEntry));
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
            AbilitySystemRegistry.Override("sprite_091", pEntry => new S091System(pEntry));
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

    /// <summary>068 轻身：按 buff 形态承载即时机制。</summary>
    internal sealed class S068System : AbilitySystem
    {
        internal S068System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }

    /// <summary>071 神经加速：按 buff 形态承载即时机制。</summary>
    internal sealed class S071System : AbilitySystem
    {
        internal S071System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4.5f);
        }
    }

    /// <summary>072 骨刺：按 burst 形态承载即时机制。</summary>
    internal sealed class S072System : AbilitySystem
    {
        internal S072System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3f);
        }
    }

    /// <summary>073 灵敏：按 buff 形态承载即时机制。</summary>
    internal sealed class S073System : AbilitySystem
    {
        internal S073System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
        }
    }

    /// <summary>074 铁胃：按 buff 形态承载即时机制。</summary>
    internal sealed class S074System : AbilitySystem
    {
        internal S074System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>075 兽皮：按 buff 形态承载即时机制。</summary>
    internal sealed class S075System : AbilitySystem
    {
        internal S075System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>076 裂骨：按 attach 形态承载即时机制。</summary>
    internal sealed class S076System : AbilitySystem
    {
        internal S076System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }

    /// <summary>077 血怒：按 buff 形态承载即时机制。</summary>
    internal sealed class S077System : AbilitySystem
    {
        internal S077System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
        }
    }

    /// <summary>078 钢牙：按 slash 形态承载即时机制。</summary>
    internal sealed class S078System : AbilitySystem
    {
        internal S078System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 3.5f);
        }
    }

    /// <summary>079 缩骨：按 attach 形态承载即时机制。</summary>
    internal sealed class S079System : AbilitySystem
    {
        internal S079System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }

    /// <summary>080 巨盾：按 buff 形态承载即时机制。</summary>
    internal sealed class S080System : AbilitySystem
    {
        internal S080System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>081 寸劲：按 projectile 形态承载即时机制。</summary>
    internal sealed class S081System : AbilitySystem
    {
        internal S081System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "stunned", 2.5f);
        }
    }

    /// <summary>082 铁血：按 buff 形态承载即时机制。</summary>
    internal sealed class S082System : AbilitySystem
    {
        internal S082System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>083 千钧力：按 slash 形态承载即时机制。</summary>
    internal sealed class S083System : AbilitySystem
    {
        internal S083System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.23f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 3.5f);
        }
    }

    /// <summary>084 影缚：按 attach 形态承载即时机制。</summary>
    internal sealed class S084System : AbilitySystem
    {
        internal S084System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>085 换血：按 attach 形态承载即时机制。</summary>
    internal sealed class S085System : AbilitySystem
    {
        internal S085System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>086 通背：按 projectile 形态承载即时机制。</summary>
    internal sealed class S086System : AbilitySystem
    {
        internal S086System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "stunned", 2.5f);
        }
    }

    /// <summary>087 沸血护体：按 buff 形态承载即时机制。</summary>
    internal sealed class S087System : AbilitySystem
    {
        internal S087System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
        }
    }

    /// <summary>088 铜筋铁骨：按 buff 形态承载即时机制。</summary>
    internal sealed class S088System : AbilitySystem
    {
        internal S088System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
        }
    }

    /// <summary>089 百会：按 burst 形态承载即时机制。</summary>
    internal sealed class S089System : AbilitySystem
    {
        internal S089System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
        }
    }

    /// <summary>090 换心：按 buff 形态承载即时机制。</summary>
    internal sealed class S090System : AbilitySystem
    {
        internal S090System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>091 裂地击：按 slash 形态承载即时机制。</summary>
    internal sealed class S091System : AbilitySystem
    {
        internal S091System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 2.5f);
        }
    }

    /// <summary>092 无相：按 buff 形态承载即时机制。</summary>
    internal sealed class S092System : AbilitySystem
    {
        internal S092System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f);
        }
    }

    /// <summary>093 血影分身：按 summon 形态承载即时机制。</summary>
    internal sealed class S093System : AbilitySystem
    {
        internal S093System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
        }
    }

    /// <summary>094 撑天柱：按 field 形态承载持续机制。</summary>
    internal sealed class S094System : AbilitySystem
    {
        internal S094System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
        }
    }

    /// <summary>095 不灭躯：按 buff 形态承载即时机制。</summary>
    internal sealed class S095System : AbilitySystem
    {
        internal S095System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);
        }
    }

    /// <summary>096 大地震：按 wave 形态承载即时机制。</summary>
    internal sealed class S096System : AbilitySystem
    {
        internal S096System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, "stunned", 3.5f);
        }
    }

    /// <summary>097 万钧：按 burst 形态承载即时机制。</summary>
    internal sealed class S097System : AbilitySystem
    {
        internal S097System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3f);
        }
    }

    /// <summary>098 轮回身：按 buff 形态承载即时机制。</summary>
    internal sealed class S098System : AbilitySystem
    {
        internal S098System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f);
        }
    }

    /// <summary>099 肉身成圣：按 buff 形态承载即时机制。</summary>
    internal sealed class S099System : AbilitySystem
    {
        internal S099System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
        }
    }

}