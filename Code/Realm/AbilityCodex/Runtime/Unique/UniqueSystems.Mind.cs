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

    /// <summary>133 安心：血作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S133System : AbilitySystem
    {
        internal S133System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>136 怯意：暗作根基，减甲/削韧增强为其骨。</summary>
    internal sealed class S136System : AbilitySystem
    {
        internal S136System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>137 怒火：取命之性，攻击力增强。</summary>
    internal sealed class S137System : AbilitySystem
    {
        internal S137System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>138 镜像：以空为本源，攻击力增强。</summary>
    internal sealed class S138System : AbilitySystem
    {
        internal S138System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>139 暗示：暗作根基，控制时长增强为其骨。</summary>
    internal sealed class S139System : AbilitySystem
    {
        internal S139System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>140 共鸣痛：取血之性，攻击力增强。</summary>
    internal sealed class S140System : AbilitySystem
    {
        internal S140System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>141 失忆：以命为本源，减甲/削韧增强。</summary>
    internal sealed class S141System : AbilitySystem
    {
        internal S141System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>142 镇定：光作根基，护甲增强为其骨。</summary>
    internal sealed class S142System : AbilitySystem
    {
        internal S142System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>143 恐惧：取星之性，减甲/削韧增强。</summary>
    internal sealed class S143System : AbilitySystem
    {
        internal S143System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>144 亢奋：以精为本源，攻击力增强。</summary>
    internal sealed class S144System : AbilitySystem
    {
        internal S144System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 7.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>145 心智护壁：光作根基，护甲增强为其骨。</summary>
    internal sealed class S145System : AbilitySystem
    {
        internal S145System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>146 定身术：取冰之性，控制时长增强。</summary>
    internal sealed class S146System : AbilitySystem
    {
        internal S146System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "frozen", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>147 忿怒引：以精为本源，攻击力增强。</summary>
    internal sealed class S147System : AbilitySystem
    {
        internal S147System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>148 催眠：暗作根基，控制时长增强为其骨。</summary>
    internal sealed class S148System : AbilitySystem
    {
        internal S148System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>149 逆反：取空之性，控制时长增强。</summary>
    internal sealed class S149System : AbilitySystem
    {
        internal S149System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>150 狂热：以星为本源，攻击力增强。</summary>
    internal sealed class S150System : AbilitySystem
    {
        internal S150System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>151 心灵链接：血作根基，领域范围增强为其骨。</summary>
    internal sealed class S151System : AbilitySystem
    {
        internal S151System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>152 失忆术：取命之性，减甲/削韧增强。</summary>
    internal sealed class S152System : AbilitySystem
    {
        internal S152System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>153 意志锁：以神为本源，攻击力增强。</summary>
    internal sealed class S153System : AbilitySystem
    {
        internal S153System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>154 群体暗示：暗作根基，领域范围增强为其骨。</summary>
    internal sealed class S154System : AbilitySystem
    {
        internal S154System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>155 梦魇：取空之性，减甲/削韧增强。</summary>
    internal sealed class S155System : AbilitySystem
    {
        internal S155System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>156 幻觉：以精为本源，领域范围增强。</summary>
    internal sealed class S156System : AbilitySystem
    {
        internal S156System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>157 夺舍：命作根基，控制时长增强为其骨。</summary>
    internal sealed class S157System : AbilitySystem
    {
        internal S157System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>158 心弦：取星之性，减甲/削韧增强。</summary>
    internal sealed class S158System : AbilitySystem
    {
        internal S158System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>159 思维风暴：以精为本源，攻击力增强。</summary>
    internal sealed class S159System : AbilitySystem
    {
        internal S159System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>160 集体潜意识的低语：血作根基，领域范围增强为其骨。</summary>
    internal sealed class S160System : AbilitySystem
    {
        internal S160System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 0.8f);
        }
    }

    /// <summary>161 真言：取光之性，控制时长增强。</summary>
    internal sealed class S161System : AbilitySystem
    {
        internal S161System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>162 心狱：以空为本源，攻击力增强。</summary>
    internal sealed class S162System : AbilitySystem
    {
        internal S162System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>163 人格分裂：暗作根基，召唤数量与强度增强为其骨。</summary>
    internal sealed class S163System : AbilitySystem
    {
        internal S163System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }
    }

    /// <summary>164 世界遗忘：取命之性，领域范围增强。</summary>
    internal sealed class S164System : AbilitySystem
    {
        internal S164System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>165 万物归心：以血为本源，领域范围增强。</summary>
    internal sealed class S165System : AbilitySystem
    {
        internal S165System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

}