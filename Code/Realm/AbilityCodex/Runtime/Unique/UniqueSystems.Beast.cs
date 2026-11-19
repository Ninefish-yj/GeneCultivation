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

    /// <summary>035 鹰眼：锁定猎物后眼中只余一点，自身轻捷并削其护。</summary>
    internal sealed class S035System : AbilitySystem
    {
        internal S035System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.55f, "weakened", 2.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.55f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>037 蛛丝：抽丝黏附，缠住的猎物越挣扎越慢，抽其气血回身。</summary>
    internal sealed class S037System : AbilitySystem
    {
        internal S037System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool bound = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!bound)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 2.2f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.9f, "slowness", 3.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
            AbilityKit.SelfHeal(pCtx.Caster, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>038 熊罴之力：双臂暴涨换一身蛮力，代价是精细动作尽失。</summary>
    internal sealed class S038System : AbilitySystem
    {
        internal S038System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.9f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.4f);
        }
    }

    /// <summary>039 蛇蛊：目光落处蛊毒入体，麻痹随毒蔓延。</summary>
    internal sealed class S039System : AbilitySystem
    {
        internal S039System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.75f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.11f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.75f, "poisoned", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "weakened", 2.5f);
        }
    }

    /// <summary>040 乌鸦衔信：群鸦盘旋遮蔽视野，替主人标记耳目。</summary>
    internal sealed class S040System : AbilitySystem
    {
        internal S040System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius * 0.85f, 4.5f, 1.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.85f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.85f, "slowness", 1.0f);
        }
    }

    /// <summary>041 犬嗅：贴地嗅出气味，标记后下一击直取破绽。</summary>
    internal sealed class S041System : AbilitySystem
    {
        internal S041System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool tracked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!tracked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "slow", 3.6f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.19f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "weakened", 3.0f);
        }
    }

    /// <summary>042 鹿跃：一蹬数丈，落地无声，只留一圈扬尘。</summary>
    internal sealed class S042System : AbilitySystem
    {
        internal S042System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "slowness", 2.2f);
        }
    }

    /// <summary>043 狐惑：眼波一转，意志薄弱者忘了该往哪走。</summary>
    internal sealed class S043System : AbilitySystem
    {
        internal S043System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.95f, "stunned", 5.0f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.95f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>045 鹰击：借高俯冲，一击极重，落地自身僵直。</summary>
    internal sealed class S045System : AbilitySystem
    {
        internal S045System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.23f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "stunned", 1.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.0f);
        }
    }

    /// <summary>046 壁虎攀墙：吸附墙面游走，贴壁时动作飘忽难捉。</summary>
    internal sealed class S046System : AbilitySystem
    {
        internal S046System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 2.4f);
        }
    }

    /// <summary>047 狼群契约：低吼唤来野狼，围住猎物轮番撕咬。</summary>
    internal sealed class S047System : AbilitySystem
    {
        internal S047System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.6f);
        }
    }

    /// <summary>048 蝉鸣：高频声只在目标耳中响起，扰乱平衡并削其韧。</summary>
    internal sealed class S048System : AbilitySystem
    {
        internal S048System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "stunned", 2.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "weakened", 4.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>049 变色：皮色随环境隐去，身形与背景融成一体。</summary>
    internal sealed class S049System : AbilitySystem
    {
        internal S049System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.2f);
        }
    }

    /// <summary>050 野猪冲撞：低头猛冲不可转向，撞出一条血路。</summary>
    internal sealed class S050System : AbilitySystem
    {
        internal S050System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.65f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.65f, "stunned", 2.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

    /// <summary>051 猿臂：手臂骤长，先缠住远处目标，再一把拽回。</summary>
    internal sealed class S051System : AbilitySystem
    {
        internal S051System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool caught = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!caught)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 2.4f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.85f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.17f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.85f, "stunned", 1.4f);
        }
    }

    /// <summary>053 蝙蝠回声：超声波扫过黑暗，回声勾出每个藏身者的轮廓。</summary>
    internal sealed class S053System : AbilitySystem
    {
        internal S053System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius * 0.75f, 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.75f, "weakened", 1.0f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.75f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }

    /// <summary>054 蚕茧：吐丝裹身，硬抗刀剑，茧内缓缓回血却动弹不得。</summary>
    internal sealed class S054System : AbilitySystem
    {
        internal S054System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f);
            AbilityKit.SpawnField(pCtx, radius * 0.7f, 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.11f);
        }
    }

    /// <summary>055 螳螂刃：小臂化镰，角度刁钻地挑开护甲。</summary>
    internal sealed class S055System : AbilitySystem
    {
        internal S055System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.21f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "stunned", 1.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "weakened", 2.4f);
        }
    }

    /// <summary>056 蛛网陷阱：地面暗铺黏网，踏入者被牢牢粘在原地。</summary>
    internal sealed class S056System : AbilitySystem
    {
        internal S056System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.9f, "slowness", 1.2f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }

    /// <summary>057 蜕皮：褪去旧皮，一并甩掉缠身的毒与控制。</summary>
    internal sealed class S057System : AbilitySystem
    {
        internal S057System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.14f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.6f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.8f);
        }
    }

    /// <summary>058 鲸息：一口长息沉入体内，护体厚重如深水。</summary>
    internal sealed class S058System : AbilitySystem
    {
        internal S058System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
        }
    }

    /// <summary>059 豹速度：一瞬间拉出一串残影，掠过之处只余风压。</summary>
    internal sealed class S059System : AbilitySystem
    {
        internal S059System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.75f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.75f, "slowness", 2.2f);
        }
    }

    /// <summary>060 象踏：一跺之下地面荡开涟漪，站立者尽数翻倒。</summary>
    internal sealed class S060System : AbilitySystem
    {
        internal S060System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
        }
    }

    /// <summary>061 枭首：脚步彻底无声，贴背而行，匕首抵喉方觉。</summary>
    internal sealed class S061System : AbilitySystem
    {
        internal S061System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.5f, "weakened", 2f);
        }
    }

    /// <summary>062 公牛怒：伤得越重怒意越盛，痛感退去只剩凶性。</summary>
    internal sealed class S062System : AbilitySystem
    {
        internal S062System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + missing * 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>063 海豚音：一串尖细音阶钻进目标体内，震碎其脆弱处。</summary>
    internal sealed class S063System : AbilitySystem
    {
        internal S063System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.5f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.27f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.5f, "stunned", 2.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.6f);
        }
    }

    /// <summary>064 虎跃合击：与影合一扑向要害，专收残血之敌。</summary>
    internal sealed class S064System : AbilitySystem
    {
        internal S064System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.23f;
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.5f)
                damage *= 1.35f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, damage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.6f, "stunned", 2.2f);
        }
    }

    /// <summary>065 百兽衣衣：披起兽影，血性、护体与威压同时上身。</summary>
    internal sealed class S065System : AbilitySystem
    {
        internal S065System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.75f, "weakened", 3f);
        }
    }

    /// <summary>066 兽王降临：一声长啸，兽群列阵，领域内尽受王威压制。</summary>
    internal sealed class S066System : AbilitySystem
    {
        internal S066System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 6f, 1.6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.6f);
        }
    }

}
