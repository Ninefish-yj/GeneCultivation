// ============================================================
// 文件: UniqueSystems.Mind.cs
// 职责: Mind 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsMind
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_133", pEntry => new S133System(pEntry));
            AbilitySystemRegistry.Override("sprite_136", pEntry => new S136System(pEntry));
            AbilitySystemRegistry.Override("sprite_137", pEntry => new S137System(pEntry));
            AbilitySystemRegistry.Override("sprite_138", pEntry => new S138System(pEntry));
            AbilitySystemRegistry.Override("sprite_139", pEntry => new S139System(pEntry));
            AbilitySystemRegistry.Override("sprite_140", pEntry => new S140System(pEntry));
            AbilitySystemRegistry.Override("sprite_141", pEntry => new S141System(pEntry));
            AbilitySystemRegistry.Override("sprite_142", pEntry => new S142System(pEntry));
            AbilitySystemRegistry.Override("sprite_143", pEntry => new S143System(pEntry));
            AbilitySystemRegistry.Override("sprite_144", pEntry => new S144System(pEntry));
            AbilitySystemRegistry.Override("sprite_145", pEntry => new S145System(pEntry));
            AbilitySystemRegistry.Override("sprite_146", pEntry => new S146System(pEntry));
            AbilitySystemRegistry.Override("sprite_147", pEntry => new S147System(pEntry));
            AbilitySystemRegistry.Override("sprite_148", pEntry => new S148System(pEntry));
            AbilitySystemRegistry.Override("sprite_149", pEntry => new S149System(pEntry));
            AbilitySystemRegistry.Override("sprite_150", pEntry => new S150System(pEntry));
            AbilitySystemRegistry.Override("sprite_151", pEntry => new S151System(pEntry));
            AbilitySystemRegistry.Override("sprite_152", pEntry => new S152System(pEntry));
            AbilitySystemRegistry.Override("sprite_153", pEntry => new S153System(pEntry));
            AbilitySystemRegistry.Override("sprite_154", pEntry => new S154System(pEntry));
            AbilitySystemRegistry.Override("sprite_155", pEntry => new S155System(pEntry));
            AbilitySystemRegistry.Override("sprite_156", pEntry => new S156System(pEntry));
            AbilitySystemRegistry.Override("sprite_157", pEntry => new S157System(pEntry));
            AbilitySystemRegistry.Override("sprite_158", pEntry => new S158System(pEntry));
            AbilitySystemRegistry.Override("sprite_159", pEntry => new S159System(pEntry));
            AbilitySystemRegistry.Override("sprite_160", pEntry => new S160System(pEntry));
            AbilitySystemRegistry.Override("sprite_161", pEntry => new S161System(pEntry));
            AbilitySystemRegistry.Override("sprite_162", pEntry => new S162System(pEntry));
            AbilitySystemRegistry.Override("sprite_163", pEntry => new S163System(pEntry));
            AbilitySystemRegistry.Override("sprite_164", pEntry => new S164System(pEntry));
            AbilitySystemRegistry.Override("sprite_165", pEntry => new S165System(pEntry));
        }
    }

    /// <summary>133 安心：抚平敌意让怒气消退，自身得血色温养。</summary>
    internal sealed class S133System : AbilitySystem
    {
        internal S133System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
        }
    }

    /// <summary>136 怯意：种下"你不行"的念头，敌人未战先怯，自身隐入暗影。</summary>
    internal sealed class S136System : AbilitySystem
    {
        internal S136System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>137 怒火：一句刻薄话点着对方，敌失理智露出破绽，自身亦被怒火催动。</summary>
    internal sealed class S137System : AbilitySystem
    {
        internal S137System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>138 镜像：令目标错认己身，动作迟疑，身形短暂错位。</summary>
    internal sealed class S138System : AbilitySystem
    {
        internal S138System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
        }
    }

    /// <summary>139 暗示：植入一条简单指令，目标僵立听命。</summary>
    internal sealed class S139System : AbilitySystem
    {
        internal S139System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
        }
    }

    /// <summary>140 共鸣痛：放大目标痛觉，自身也分走一份痛楚。</summary>
    internal sealed class S140System : AbilitySystem
    {
        internal S140System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
        }
    }

    /// <summary>141 失忆：抹掉最近一段记忆，目标茫然忘了自己要做什么。</summary>
    internal sealed class S141System : AbilitySystem
    {
        internal S141System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>142 镇定：心如止水，精神干扰如水过鸭背，护体并回复。</summary>
    internal sealed class S142System : AbilitySystem
    {
        internal S142System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f);
        }
    }

    /// <summary>143 恐惧：心底最深的恐惧化为幻象，目标崩溃后退。</summary>
    internal sealed class S143System : AbilitySystem
    {
        internal S143System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>144 亢奋：令敌虚妄狂喜、高估自己，自身亦随之亢奋。</summary>
    internal sealed class S144System : AbilitySystem
    {
        internal S144System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>145 心智护壁：脑中筑墙，护体持久，代价是念头变慢。</summary>
    internal sealed class S145System : AbilitySystem
    {
        internal S145System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
        }
    }

    /// <summary>146 定身术：以意志压住目标，连呼吸都凝滞，自身也近乎僵住。</summary>
    internal sealed class S146System : AbilitySystem
    {
        internal S146System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>147 忿怒引：扬声挑衅把敌意全揽上身，替队友扛下火力。</summary>
    internal sealed class S147System : AbilitySystem
    {
        internal S147System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>148 催眠：单调节奏引人浅眠，目标失去行动力，自身也昏昏欲睡。</summary>
    internal sealed class S148System : AbilitySystem
    {
        internal S148System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>149 逆反：让攻击意图调头反噬，恶念回旋伤及自身。</summary>
    internal sealed class S149System : AbilitySystem
    {
        internal S149System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>150 狂热：灌输狂热信念，目标向死而战，自身也被狂热吞噬。</summary>
    internal sealed class S150System : AbilitySystem
    {
        internal S150System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }
    }

    /// <summary>151 心灵链接：先结链接，再现共感——痛楚传导为伤，意念回流为愈。</summary>
    internal sealed class S151System : AbilitySystem
    {
        internal S151System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool linked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (!linked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
        }
    }

    /// <summary>152 失忆术：连身份一并抹去，认知缺口令目标久难回神。</summary>
    internal sealed class S152System : AbilitySystem
    {
        internal S152System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>153 意志锁：封死施术意志，目标久不能施展，自身能力也被反锁。</summary>
    internal sealed class S153System : AbilitySystem
    {
        internal S153System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2.5f);
        }
    }

    /// <summary>154 群体暗示：对整片区域植入同一条指令，众人齐齐听命。</summary>
    internal sealed class S154System : AbilitySystem
    {
        internal S154System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
        }
    }

    /// <summary>155 梦魇：侵入梦境编织恐怖，目标惊叫挣扎却醒不过来。</summary>
    internal sealed class S155System : AbilitySystem
    {
        internal S155System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>156 幻觉：铺开一片虚景，目标对空挥刀、疲于应付。</summary>
    internal sealed class S156System : AbilitySystem
    {
        internal S156System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>157 夺舍：短暂占据目标身躯，从其眼中看世界，自己身体无人照看。</summary>
    internal sealed class S157System : AbilitySystem
    {
        internal S157System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
        }
    }

    /// <summary>158 心弦：先拨一下探心，再拨到底——心事尽露者当场崩溃。</summary>
    internal sealed class S158System : AbilitySystem
    {
        internal S158System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool plucked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (!plucked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
        }
    }

    /// <summary>159 思维风暴：脑中掀起高速思绪风暴，目标抱头蹲地无法思考。</summary>
    internal sealed class S159System : AbilitySystem
    {
        internal S159System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

    /// <summary>160 集体潜意识的低语：借众人本能入己身，低语同时搅乱敌心。</summary>
    internal sealed class S160System : AbilitySystem
    {
        internal S160System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>161 真言：封住谎言，句句成真；自身也不得妄言，出言即受缚。</summary>
    internal sealed class S161System : AbilitySystem
    {
        internal S161System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1f);
        }
    }

    /// <summary>162 心狱：把目标关进其自造的恐惧幻境，反复经历最怕的一幕。</summary>
    internal sealed class S162System : AbilitySystem
    {
        internal S162System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
        }
    }

    /// <summary>163 人格分裂：分裂出另一个自己并肩作战，双身错位难辨。</summary>
    internal sealed class S163System : AbilitySystem
    {
        internal S163System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
        }
    }

    /// <summary>164 世界遗忘：一挥手抹去一片记忆，众人忘了刚发生的一切。</summary>
    internal sealed class S164System : AbilitySystem
    {
        internal S164System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>165 万物归心：令一片意识短暂合一，万念归一后各自失神。</summary>
    internal sealed class S165System : AbilitySystem
    {
        internal S165System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

}
