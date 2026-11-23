// ============================================================
// 文件: UniqueSystems.Beast.cs
// 职责: Beast 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按兽性来源单独设计：撕咬用 burning、毒腺用 poisoned、
//       威吓用 stunned/weakened、甲壳用 shield、敏捷用 dodge、
//       兽群用 SpawnField；段位改变结算结构而非只改数值。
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

    /// <summary>035 鹰眼：锁定猎物后视野收束成一点，看得越清自身越轻捷。</summary>
    internal sealed class S035System : AbilitySystem
    {
        internal S035System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 6f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 先把猎物刻进眼底
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.6f); // 直觉驱动，先一步侧身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 看穿破绽，守势被削
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 视野只剩一点，周遭全盲需人护持
            }
        }
    }

    /// <summary>037 蛛丝：腕间抽丝黏住猎物，越挣扎越慢，丝线同时抽走气血。</summary>
    internal sealed class S037System : AbilitySystem
    {
        internal S037System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool bound = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (!bound)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 第一段只是把丝黏上去
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f + pCtx.Stage); // 千丝收束
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.14f);
            AbilityKit.SelfHeal(pCtx.Caster, damage * 0.09f); // 抽其气血回身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自身也被丝线缠绕，行动滞涩
        }
    }

    /// <summary>038 熊罴之力：双臂暴涨换蛮力，力起时近乎失控。</summary>
    internal sealed class S038System : AbilitySystem
    {
        internal S038System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage); // 血性上头
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f)); // 一击崩岩
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 身形巨化、精细尽失
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 力起失控，周围一同被掀翻
            }
        }
    }

    /// <summary>039 蛇蛊：目光落处蛊毒入体，麻痹沿经脉蔓延。</summary>
    internal sealed class S039System : AbilitySystem
    {
        internal S039System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f + pCtx.Stage); // 蛊毒先入体
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.85f, "stunned", 1f + pCtx.Stage * 0.5f); // 心脉麻痹
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 蛊毒反噬，自身经脉时常麻痹
        }
    }

    /// <summary>040 乌鸦衔信：群鸦盘旋遮蔽视野，替主人探路与传递耳目。</summary>
    internal sealed class S040System : AbilitySystem
    {
        internal S040System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1.1f); // 鸦群盘旋成一片黑云
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 借鸦影藏身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 影子被乌鸦啄食，日渐淡薄
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return; // 二段起鸦群才有余力遮蔽视野
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
        }
    }

    /// <summary>041 犬嗅：贴地嗅出数日前的气味，标记之后直取破绽。</summary>
    internal sealed class S041System : AbilitySystem
    {
        internal S041System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool tracked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            if (!tracked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先留下气味线索
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f + pCtx.Stage);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.04f)); // 循味直咬破绽
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 万千气味同时涌来，辨不清方向
        }
    }

    /// <summary>042 鹿跃：一蹬数丈落地无声，落点只留一圈扬尘。</summary>
    internal sealed class S042System : AbilitySystem
    {
        internal S042System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f), 2f + pCtx.Stage, 0.5f); // 落地扬尘
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 步步凌空，落地双足以裂
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f); // 扬尘扰乱追击
        }
    }

    /// <summary>043 狐惑：眼波一转，意志薄弱者当场忘了该往哪走。</summary>
    internal sealed class S043System : AbilitySystem
    {
        internal S043System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.7f); // 迷失方向
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 意志坚定者亦动摇
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 自己困在自造的魅惑里，难辨真假
        }
    }

    /// <summary>045 鹰击：借高俯冲，一击极重，落地后旧伤与僵直一起找上门。</summary>
    internal sealed class S045System : AbilitySystem
    {
        internal S045System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 6f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 俯冲前先把落点锁死
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f); // 翼风压制
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 俯冲之猛也伤自身筋骨
        }
    }

    /// <summary>046 壁虎攀墙：掌足生出吸附力，贴壁游走时动作飘忽难捉。</summary>
    internal sealed class S046System : AbilitySystem
    {
        internal S046System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 贴壁绕后，敌人转身不及
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f + pCtx.Stage); // 自上方压制
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 身影融入壁面，难再从壁上脱离
        }
    }

    /// <summary>047 狼群契约：低吼唤来野狼，围住猎物轮番撕咬。</summary>
    internal sealed class S047System : AbilitySystem
    {
        internal S047System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1.2f); // 狼群在四周游走合围
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 狼随从围拢
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage); // 血性被狼群点燃
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 渐染狼性，难再与人亲近
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f); // 撕咬留下的创口
        }
    }

    /// <summary>048 蝉鸣：高频声只在目标耳中响起，先乱平衡再削韧性。</summary>
    internal sealed class S048System : AbilitySystem
    {
        internal S048System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f); // 听觉被夺
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage); // 失衡跌倒
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 共振伤及内耳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 鼓膜被震穿，世界从此嗡鸣
        }
    }

    /// <summary>049 变色：皮色随环境消隐，代价是自我认知一并淡去。</summary>
    internal sealed class S049System : AbilitySystem
    {
        internal S049System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage); // 融入背景
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 形随景易，体表硬化
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 渐忘己形，认知消融
        }
    }

    /// <summary>050 野猪冲撞：低头猛冲不可转向，撞开一条血路后自己也停不下。</summary>
    internal sealed class S050System : AbilitySystem
    {
        internal S050System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage); // 冲势发起便难转向
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 只能撞到力尽为止
        }
    }

    /// <summary>051 猿臂：手臂伸长攫取远处目标，再一把拽回身前。</summary>
    internal sealed class S051System : AbilitySystem
    {
        internal S051System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool caught = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            if (!caught)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先够到，再收手
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.17f + pCtx.Stage * 0.03f)); // 拽回时的撞击
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 被缠住拖慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f); // 双臂过长，日常反成累赘
        }
    }

    /// <summary>053 蝙蝠回声：超声波扫过黑暗，靠回声勾出每个藏身者的轮廓。</summary>
    internal sealed class S053System : AbilitySystem
    {
        internal S053System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f); // 回声在区域内反复折返
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 彻底失明，只余回声可依
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (pCtx.Stage >= 2 ? 0.04f : 0.02f)); // 高频震荡
        }
    }

    /// <summary>054 蚕茧：吐丝裹身硬抗刀剑，茧内缓缓回血却动弹不得。</summary>
    internal sealed class S054System : AbilitySystem
    {
        internal S054System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f); // 金茧固若金汤
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.02f));
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1.2f); // 茧居领域
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 3f); // 破茧前需长眠，全无防备
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f); // 茧内持续修复
        }
    }

    /// <summary>055 螳螂刃：小臂化镰，角度刁钻地挑开护甲。</summary>
    internal sealed class S055System : AbilitySystem
    {
        internal S055System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.21f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f); // 镰刃割裂，持续渗血
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 双臂化刃后再难复原
        }
    }

    /// <summary>056 蛛网陷阱：地面暗铺黏网，踏入者越挣越紧。</summary>
    internal sealed class S056System : AbilitySystem
    {
        internal S056System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f + pCtx.Stage); // 一踏入就先粘住
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f); // 网留在地上
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 9f); // 天地皆网，自己也在网中央
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 越挣越紧
        }
    }

    /// <summary>057 蜕皮：褪去旧皮，连伤带咒一并甩在地上。</summary>
    internal sealed class S057System : AbilitySystem
    {
        internal S057System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + pCtx.Stage * 0.02f)); // 旧躯尽褪
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 旧壳留在原地迷惑对手
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 新皮更韧
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每蜕一次皮，记忆薄一层
        }
    }

    /// <summary>058 鲸息：一口气沉入体内，护体厚重如深水，离水则窒息。</summary>
    internal sealed class S058System : AbilitySystem
    {
        internal S058System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 2f); // 护体如深水
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f),
                    "slowness", 3f); // 深水重压，周围动作迟滞
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 离水太久便窒息
        }
    }

    /// <summary>059 豹速度：一瞬间拉出一串残影，事后肌肉负荷如山。</summary>
    internal sealed class S059System : AbilitySystem
    {
        internal S059System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 掠过之处只剩风压
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 残影扰敌
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 事后瘫软如泥
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
            }
        }
    }

    /// <summary>060 象踏：一跺之下地面荡开涟漪，站立者尽数翻倒。</summary>
    internal sealed class S060System : AbilitySystem
    {
        internal S060System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 余震再掀一次
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每一步都踏在自己震裂的伤口上
        }
    }

    /// <summary>061 枭首：脚步彻底无声，贴背而行，标记之后一刀抹喉。</summary>
    internal sealed class S061System : AbilitySystem
    {
        internal S061System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先贴近、再落印
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.5f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 存在感被抹薄
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.06f)); // 匕首抵喉方觉
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 白日里他也如影，存在感尽失
        }
    }

    /// <summary>062 公牛怒：伤得越重怒意越盛，怒极时敌我难辨。</summary>
    internal sealed class S062System : AbilitySystem
    {
        internal S062System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + missing * 5f + pCtx.Stage); // 痛感退去只剩凶性
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + missing * 0.12f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 冲势压人
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 怒极失控
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 不辨敌我
            }
        }
    }

    /// <summary>063 海豚音：声波精准击碎目标内部的脆弱结构，听者先失衡。</summary>
    internal sealed class S063System : AbilitySystem
    {
        internal S063System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.4f); // 先夺听觉与平衡
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f)); // 击碎内部结构
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 二次共振
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自身失去听觉，世界归于静默
        }
    }

    /// <summary>064 虎跃合击：与影合一扑向要害，残血之敌一击制敌。</summary>
    internal sealed class S064System : AbilitySystem
    {
        internal S064System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.45f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.24f + pCtx.Stage * 0.08f)); // 直取要害
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * 0.1f);
                AbilityKit.Mark(pCtx, pCtx.Target); // 真假难辨，留印待下一扑
            }
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f); // 兽势压身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自我被兽性淹没，渐失人形
        }
    }

    /// <summary>065 百兽衣衣：披起百兽之影，血性、护体与威压同时上身。</summary>
    internal sealed class S065System : AbilitySystem
    {
        internal S065System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage); // 血性上身
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 兽甲护体
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 百兽威压
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 兽性催生自愈
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 人形渐失，彻底兽化
        }
    }

    /// <summary>066 兽王降临：一声长啸兽群列阵，领域之内尽受王威压制。</summary>
    internal sealed class S066System : AbilitySystem
    {
        internal S066System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage, 1.4f); // 兽群列阵
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 兽随从列阵
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f); // 王威震慑
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage); // 万兽听令，自身血性大涨
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 10f); // 被兽性反噬，人性寸寸消退
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 兽群冲击
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
        }
    }
}
