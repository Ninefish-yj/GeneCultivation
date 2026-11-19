// ============================================================
// 文件: UniqueSystems.Beast.cs
// 职责: Beast 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsBeast
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_035", pEntry => new S035System(pEntry));
            AbilitySystemRegistry.Override("sprite_037", pEntry => new S037System(pEntry));
            AbilitySystemRegistry.Override("sprite_038", pEntry => new S038System(pEntry));
            AbilitySystemRegistry.Override("sprite_039", pEntry => new S039System(pEntry));
            AbilitySystemRegistry.Override("sprite_040", pEntry => new S040System(pEntry));
            AbilitySystemRegistry.Override("sprite_041", pEntry => new S041System(pEntry));
            AbilitySystemRegistry.Override("sprite_042", pEntry => new S042System(pEntry));
            AbilitySystemRegistry.Override("sprite_043", pEntry => new S043System(pEntry));
            AbilitySystemRegistry.Override("sprite_045", pEntry => new S045System(pEntry));
            AbilitySystemRegistry.Override("sprite_046", pEntry => new S046System(pEntry));
            AbilitySystemRegistry.Override("sprite_047", pEntry => new S047System(pEntry));
            AbilitySystemRegistry.Override("sprite_048", pEntry => new S048System(pEntry));
            AbilitySystemRegistry.Override("sprite_049", pEntry => new S049System(pEntry));
            AbilitySystemRegistry.Override("sprite_050", pEntry => new S050System(pEntry));
            AbilitySystemRegistry.Override("sprite_051", pEntry => new S051System(pEntry));
            AbilitySystemRegistry.Override("sprite_053", pEntry => new S053System(pEntry));
            AbilitySystemRegistry.Override("sprite_054", pEntry => new S054System(pEntry));
            AbilitySystemRegistry.Override("sprite_055", pEntry => new S055System(pEntry));
            AbilitySystemRegistry.Override("sprite_056", pEntry => new S056System(pEntry));
            AbilitySystemRegistry.Override("sprite_057", pEntry => new S057System(pEntry));
            AbilitySystemRegistry.Override("sprite_058", pEntry => new S058System(pEntry));
            AbilitySystemRegistry.Override("sprite_059", pEntry => new S059System(pEntry));
            AbilitySystemRegistry.Override("sprite_060", pEntry => new S060System(pEntry));
            AbilitySystemRegistry.Override("sprite_061", pEntry => new S061System(pEntry));
            AbilitySystemRegistry.Override("sprite_062", pEntry => new S062System(pEntry));
            AbilitySystemRegistry.Override("sprite_063", pEntry => new S063System(pEntry));
            AbilitySystemRegistry.Override("sprite_064", pEntry => new S064System(pEntry));
            AbilitySystemRegistry.Override("sprite_065", pEntry => new S065System(pEntry));
            AbilitySystemRegistry.Override("sprite_066", pEntry => new S066System(pEntry));
        }
    }

    /// <summary>035 鹰眼：取精之性，攻击力增强。</summary>
    internal sealed class S035System : AbilitySystem
    {
        internal S035System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>037 蛛丝：金作根基，吸血效果增强为其骨。</summary>
    internal sealed class S037System : AbilitySystem
    {
        internal S037System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1f, "slowness", 3f);
        }
    }

    /// <summary>038 熊罴之力：取血之性，攻击力增强。</summary>
    internal sealed class S038System : AbilitySystem
    {
        internal S038System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>039 蛇蛊：以木为本源，减甲/削韧增强。</summary>
    internal sealed class S039System : AbilitySystem
    {
        internal S039System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "poisoned", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>040 乌鸦衔信：暗作根基，召唤数量与强度增强为其骨。</summary>
    internal sealed class S040System : AbilitySystem
    {
        internal S040System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>041 犬嗅：取兽之性，攻击力增强。</summary>
    internal sealed class S041System : AbilitySystem
    {
        internal S041System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slow", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>042 鹿跃：以精为本源，移动与闪避增强。</summary>
    internal sealed class S042System : AbilitySystem
    {
        internal S042System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>043 狐惑：然作根基，控制时长增强为其骨。</summary>
    internal sealed class S043System : AbilitySystem
    {
        internal S043System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>045 鹰击：以然为本源，攻击力增强。</summary>
    internal sealed class S045System : AbilitySystem
    {
        internal S045System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>046 壁虎攀墙：兽作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S046System : AbilitySystem
    {
        internal S046System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>047 狼群契约：取血之性，召唤数量与强度增强。</summary>
    internal sealed class S047System : AbilitySystem
    {
        internal S047System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>048 蝉鸣：以精为本源，减甲/削韧增强。</summary>
    internal sealed class S048System : AbilitySystem
    {
        internal S048System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, "stunned", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>049 变色：木作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S049System : AbilitySystem
    {
        internal S049System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>050 野猪冲撞：取血之性，攻击力增强。</summary>
    internal sealed class S050System : AbilitySystem
    {
        internal S050System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>051 猿臂：以暗为本源，移动与闪避增强。</summary>
    internal sealed class S051System : AbilitySystem
    {
        internal S051System(AbilityCodexEntry pEntry) : base(pEntry) { }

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
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, "slowness", 2.5f);
        }
    }

    /// <summary>053 蝙蝠回声：取空之性，溅射伤害增强。</summary>
    internal sealed class S053System : AbilitySystem
    {
        internal S053System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.1f, "slowness", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>054 蚕茧：以生为本源，最大生命与治疗增强。</summary>
    internal sealed class S054System : AbilitySystem
    {
        internal S054System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
        }
    }

    /// <summary>055 螳螂刃：金作根基，攻击力增强为其骨。</summary>
    internal sealed class S055System : AbilitySystem
    {
        internal S055System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>056 蛛网陷阱：取金之性，领域范围增强。</summary>
    internal sealed class S056System : AbilitySystem
    {
        internal S056System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>057 蜕皮：以兽为本源，吸血效果增强。</summary>
    internal sealed class S057System : AbilitySystem
    {
        internal S057System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>058 鲸息：精作根基，护甲增强为其骨。</summary>
    internal sealed class S058System : AbilitySystem
    {
        internal S058System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>059 豹速度：取然之性，移动与闪避增强。</summary>
    internal sealed class S059System : AbilitySystem
    {
        internal S059System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "slowness", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>060 象踏：以土为本源，溅射伤害增强。</summary>
    internal sealed class S060System : AbilitySystem
    {
        internal S060System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f, "stunned", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>061 枭首：空作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S061System : AbilitySystem
    {
        internal S061System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>062 公牛怒：取兽之性，攻击力增强。</summary>
    internal sealed class S062System : AbilitySystem
    {
        internal S062System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>063 海豚音：以风为本源，攻击力增强。</summary>
    internal sealed class S063System : AbilitySystem
    {
        internal S063System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.6f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.6f, "stunned", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>064 虎跃合击：木作根基，攻击力增强为其骨。</summary>
    internal sealed class S064System : AbilitySystem
    {
        internal S064System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "stunned", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>065 百兽衣衣：取血之性，攻击力增强。</summary>
    internal sealed class S065System : AbilitySystem
    {
        internal S065System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }

    /// <summary>066 兽王降临：以召为本源，召唤数量与强度增强。</summary>
    internal sealed class S066System : AbilitySystem
    {
        internal S066System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
        }
    }

}