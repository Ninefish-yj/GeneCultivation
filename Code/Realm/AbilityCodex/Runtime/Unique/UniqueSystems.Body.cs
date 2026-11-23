// ============================================================
// 文件: UniqueSystems.Body.cs
// 职责: Body 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       段位改变结算方式与反噬，不只改数值。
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

    /// <summary>071 神经加速：反应快到看清来箭，二段在闪避中反过来记住对手，三段脑过载。</summary>
    internal sealed class S071System : AbilitySystem
    {
        internal S071System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2 && pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target); // 看清出招，反向记下这个人
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), "slowness", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 念头太快，思维混乱难收
        }
    }

    /// <summary>072 骨刺：骨刃从皮下爆出，既作武器也当甲，三段骨刺离体后关节渐僵。</summary>
    internal sealed class S072System : AbilitySystem
    {
        internal S072System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f + (pCtx.Stage >= 2 ? 0.6f : 0f), 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 骨甲即时包裹全身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 骨骼异化，关节渐僵
        }
    }

    /// <summary>073 灵敏：能把身体扭到常人做不到的角度，二段借扭转之力反击，三段始终紧绷。</summary>
    internal sealed class S073System : AbilitySystem
    {
        internal S073System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f + pCtx.Stage * 0.7f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.5f); // 扭转的余力顺势出手
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 身体绷到极限，无法放松
        }
    }

    /// <summary>074 铁胃：吞下腐蚀之物反而汲取养分，按缺失气血回补，三段营养透支。</summary>
    internal sealed class S074System : AbilitySystem
    {
        internal S074System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.10f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 胃壁将吞下的杂质炼成护膜
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), "poisoned", 2f + pCtx.Stage); // 反刍的腐蚀物外溢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 营养透支，愈后极度虚弱
        }
    }

    /// <summary>075 兽皮：皮如粗革刀剑难伤，长时护体并缓慢自愈，三段皮肤失去知觉。</summary>
    internal sealed class S075System : AbilitySystem
    {
        internal S075System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f)); // 皮革般愈合
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 冷热不辨，身体迟钝
        }
    }

    /// <summary>076 裂骨：骨骼局部错位，以不可能的角度出招，二段定身，三段重组时剧痛。</summary>
    internal sealed class S076System : AbilitySystem
    {
        internal S076System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 错位让身形难以捕捉
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 骨骼重组剧痛，几欲昏厥
        }
    }

    /// <summary>077 血怒：伤越重怒越盛，狂暴时长按缺失气血延伸，二段怒意外溢，三段战后伤发。</summary>
    internal sealed class S077System : AbilitySystem
    {
        internal S077System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3f + missing * 4f + pCtx.Stage * 0.5f, 3f, 9f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f * pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 痛觉钝化，旧伤战后一并爆发
        }
    }

    /// <summary>078 钢牙：牙爪硬化如钢，贴脸撕咬，二段吞咽回血，三段牙齿过硬合不拢口。</summary>
    internal sealed class S078System : AbilitySystem
    {
        internal S078System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f * pCtx.Stage); // 咬碎吞下，化为气血
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 齿列异化，连自己都难以合口
        }
    }

    /// <summary>079 缩骨：骨骼压缩钻入极窄缝隙，二段缩小受击面，三段缩至极小难以复原。</summary>
    internal sealed class S079System : AbilitySystem
    {
        internal S079System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage); // 体量变小，正面更难被击中
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 缩骨过度，恢复极慢
        }
    }

    /// <summary>080 巨盾：角质层在正面隆起成墙，二段压住来敌，三段背后全无防备。</summary>
    internal sealed class S080System : AbilitySystem
    {
        internal S080System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f + pCtx.Stage * 0.5f); // 肉墙顶住攻势
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 转身极难，背后空虚
        }
    }

    /// <summary>081 寸劲：全身之力聚于一点，对已落印的目标隔山打牛，三段蓄力后脱力。</summary>
    internal sealed class S081System : AbilitySystem
    {
        internal S081System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.45f, 1.2f, 3f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked) AbilityKit.Mark(pCtx, pCtx.Target); // 暗劲先落在一点
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.34f + pCtx.Stage * 0.08f) * (marked ? 1.8f : 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 蓄力极久，一击之后再无余力
        }
    }

    /// <summary>082 铁血：血稠速凝，按缺失气血封口，二段血雾裹住同伴，三段循环渐滞。</summary>
    internal sealed class S082System : AbilitySystem
    {
        internal S082System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.15f + pCtx.Stage * 0.02f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 血雾凝住周围创口
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 血液日益浓稠，循环渐滞
        }
    }

    /// <summary>083 千钧力：力能举鼎，一击荡平近前，二段震倒，三段自身筋骨不堪重负。</summary>
    internal sealed class S083System : AbilitySystem
    {
        internal S083System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.07f));
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.3f, 1.5f, 8f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 荡平后余力外扩
            }
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);   // 骨骼肌肉不堪重负
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);   // 时有断裂，力不能续
            }
        }
    }

    /// <summary>084 影缚：自己的影子缠住敌人的影子，长时拖慢，二段定身，三段自己也难脱影。</summary>
    internal sealed class S084System : AbilitySystem
    {
        internal S084System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 影与影先系在一起
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f); // 影被钉住，人也不能动
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 他同样脱不开自己的影子
        }
    }

    /// <summary>085 换血：强行把自己的血与敌交换，稀释对方体力，二段血差反噬，三段染上敌性。</summary>
    internal sealed class S085System : AbilitySystem
    {
        internal S085System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 对方的血被稀释
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.025f)); // 换回的血补进自身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f); // 血型相冲
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 染上敌人的血性与执念
        }
    }

    /// <summary>086 通背：力从背部反向发出，角度无从预判，二段回震催身，三段常误伤自己。</summary>
    internal sealed class S086System : AbilitySystem
    {
        internal S086System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.06f));
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.4f);
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage * 0.5f); // 背力回震，反倒催动自身
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 力向难控，时时误伤自己
        }
    }

    /// <summary>087 沸血护体：血液沸腾成高温护膜，近身者被灼，二段血炎持续外放，三段体温失衡。</summary>
    internal sealed class S087System : AbilitySystem
    {
        internal S087System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2.5f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage, 1f); // 血炎在身周烧成一片
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f); // 血液持续沸腾，体温异于常人
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage >= 2)
            {
                float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.02f + pCtx.Stage * 0.01f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f);
            }
        }
    }

    /// <summary>088 铜筋铁骨：筋骨全面强化，护体与狂暴并行，二段气血充盈，三段沉重失捷。</summary>
    internal sealed class S088System : AbilitySystem
    {
        internal S088System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 身形沉重，敏捷尽失
        }
    }

    /// <summary>089 百会：全身每一处都能发力，内圈重、外圈扫，二段意气催身，三段无一处安宁。</summary>
    internal sealed class S089System : AbilitySystem
    {
        internal S089System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 8f);
            float inner = Mathf.Clamp(radius * 0.65f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.05f));
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage * 0.5f); // 意到力至，越打越顺
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 周身无一处可歇，时时紧绷
        }
    }

    /// <summary>090 换心：把心脏与致命伤对换，按缺失气血回天，二段趁空窗脱身，三段情感遗失。</summary>
    internal sealed class S090System : AbilitySystem
    {
        internal S090System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.22f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f); // 换心后的短暂空窗
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每换一次心，便少一段情感
        }
    }

    /// <summary>092 无相：身体可随意改形伪装，二段放出残影化身迷惑来敌，三段真身难辨。</summary>
    internal sealed class S092System : AbilitySystem
    {
        internal S092System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f), 2.5f + pCtx.Stage, 1f); // 化身瞬时散开
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), "weakened", 2f + pCtx.Stage * 0.5f); // 真假难辨，出手迟疑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 形态过杂，自己也难认本相
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f), "weakened", 0.8f); // 残影不断变换
        }
    }

    /// <summary>093 血影分身：以血凝出分身协同围攻，本体借势狂战，三段分身耗血致虚。</summary>
    internal sealed class S093System : AbilitySystem
    {
        internal S093System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f + pCtx.Stage * 0.8f); // 血影联动，本体出手更凶
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f + pCtx.Stage, 1f);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center, "ghost"); // 血影分身落地围敌
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 分身皆由本体精血所化
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.04f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f); // 血影缠身
        }
    }

    /// <summary>094 撑天柱：身躯无限伸长撑起一方，领域内持续加固护体并压住来敌，三段难以收回。</summary>
    internal sealed class S094System : AbilitySystem
    {
        internal S094System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 拉伸过度，再难收回原形
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f); // 撑住的每一刻都在加固护体
        }
    }

    /// <summary>095 不灭躯：伤口瞬间闭合，按缺失气血大幅回补，二段滋养同伴，三段神魂渐疲。</summary>
    internal sealed class S095System : AbilitySystem
    {
        internal S095System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.15f + missing * 0.25f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 不灭之力外溢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 肉身不朽，神魂渐疲记忆斑驳
        }
    }

    /// <summary>096 大地震：全身力量灌入大地，广域震荡，二段余波持续，三段自身也站不稳。</summary>
    internal sealed class S096System : AbilitySystem
    {
        internal S096System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.10f); // 首轮塌陷
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 随地震颠簸，难以站稳
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.02f + pCtx.Stage * 0.008f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
        }
    }

    /// <summary>097 万钧：一身重若山岳，内圈碎骨、外圈塌陷，二段扩及外围，三段行动维艰。</summary>
    internal sealed class S097System : AbilitySystem
    {
        internal S097System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float inner = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            float outer = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, inner, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, inner, "stunned", 1.5f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, outer, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 落足处地面塌陷
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, outer, "weakened", 3f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 体重过大，寸步维艰
        }
    }

    /// <summary>098 轮回身：濒死之际重塑回壮年巅峰，越接近死亡回得越多，三段前尘尽忘。</summary>
    internal sealed class S098System : AbilitySystem
    {
        internal S098System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float heal = pCtx.Caster.getMaxHealth() * (0.18f + missing * 0.30f + pCtx.Stage * 0.03f);
            if (pCtx.Stage >= 2 && missing > 0.5f) heal *= 1.3f; // 濒死时重塑更彻底
            AbilityKit.SelfHeal(pCtx.Caster, heal);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f); // 新躯未稳，借势脱身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 记忆与积累一并遗忘
        }
    }

    /// <summary>099 肉身成圣：凡躯升华，攻防同臻极致，二段圣躯震荡，三段尘埃未尽留一线瑕疵。</summary>
    internal sealed class S099System : AbilitySystem
    {
        internal S099System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + pCtx.Stage * 0.02f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 圣躯震荡，万法归身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 尘埃未尽，圣躯仍有一线瑕疵
        }
    }
}
