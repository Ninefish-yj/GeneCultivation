// ============================================================
// 文件: UniqueSystems.Perception.cs
// 职责: Perception 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsPerception
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_100", pEntry => new S100System(pEntry));
            AbilitySystemRegistry.Override("sprite_101", pEntry => new S101System(pEntry));
            AbilitySystemRegistry.Override("sprite_102", pEntry => new S102System(pEntry));
            AbilitySystemRegistry.Override("sprite_103", pEntry => new S103System(pEntry));
            AbilitySystemRegistry.Override("sprite_104", pEntry => new S104System(pEntry));
            AbilitySystemRegistry.Override("sprite_105", pEntry => new S105System(pEntry));
            AbilitySystemRegistry.Override("sprite_106", pEntry => new S106System(pEntry));
            AbilitySystemRegistry.Override("sprite_107", pEntry => new S107System(pEntry));
            AbilitySystemRegistry.Override("sprite_108", pEntry => new S108System(pEntry));
            AbilitySystemRegistry.Override("sprite_109", pEntry => new S109System(pEntry));
            AbilitySystemRegistry.Override("sprite_111", pEntry => new S111System(pEntry));
            AbilitySystemRegistry.Override("sprite_112", pEntry => new S112System(pEntry));
            AbilitySystemRegistry.Override("sprite_113", pEntry => new S113System(pEntry));
            AbilitySystemRegistry.Override("sprite_114", pEntry => new S114System(pEntry));
            AbilitySystemRegistry.Override("sprite_115", pEntry => new S115System(pEntry));
            AbilitySystemRegistry.Override("sprite_116", pEntry => new S116System(pEntry));
            AbilitySystemRegistry.Override("sprite_117", pEntry => new S117System(pEntry));
            AbilitySystemRegistry.Override("sprite_119", pEntry => new S119System(pEntry));
            AbilitySystemRegistry.Override("sprite_120", pEntry => new S120System(pEntry));
            AbilitySystemRegistry.Override("sprite_121", pEntry => new S121System(pEntry));
            AbilitySystemRegistry.Override("sprite_122", pEntry => new S122System(pEntry));
            AbilitySystemRegistry.Override("sprite_123", pEntry => new S123System(pEntry));
            AbilitySystemRegistry.Override("sprite_124", pEntry => new S124System(pEntry));
            AbilitySystemRegistry.Override("sprite_125", pEntry => new S125System(pEntry));
            AbilitySystemRegistry.Override("sprite_126", pEntry => new S126System(pEntry));
            AbilitySystemRegistry.Override("sprite_127", pEntry => new S127System(pEntry));
            AbilitySystemRegistry.Override("sprite_128", pEntry => new S128System(pEntry));
            AbilitySystemRegistry.Override("sprite_129", pEntry => new S129System(pEntry));
            AbilitySystemRegistry.Override("sprite_130", pEntry => new S130System(pEntry));
            AbilitySystemRegistry.Override("sprite_131", pEntry => new S131System(pEntry));
            AbilitySystemRegistry.Override("sprite_132", pEntry => new S132System(pEntry));
        }
    }

    /// <summary>100 明察：命作根基，攻击力增强为其骨。</summary>
    internal sealed class S100System : AbilitySystem
    {
        internal S100System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>101 听微：取星之性，攻击力增强。</summary>
    internal sealed class S101System : AbilitySystem
    {
        internal S101System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>102 闻香：以风为本源，攻击力增强。</summary>
    internal sealed class S102System : AbilitySystem
    {
        internal S102System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slow", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>103 触知：神作根基，攻击力增强为其骨。</summary>
    internal sealed class S103System : AbilitySystem
    {
        internal S103System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>104 观微：取空之性，攻击力增强。</summary>
    internal sealed class S104System : AbilitySystem
    {
        internal S104System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slow", 5.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>105 透壁：以光为本源，攻击力增强。</summary>
    internal sealed class S105System : AbilitySystem
    {
        internal S105System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>106 测谎：神作根基，领域范围增强为其骨。</summary>
    internal sealed class S106System : AbilitySystem
    {
        internal S106System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>107 预感：取命之性，移动与闪避增强。</summary>
    internal sealed class S107System : AbilitySystem
    {
        internal S107System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>108 幻听：以星为本源，攻击力增强。</summary>
    internal sealed class S108System : AbilitySystem
    {
        internal S108System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>109 追踪：命作根基，领域范围增强为其骨。</summary>
    internal sealed class S109System : AbilitySystem
    {
        internal S109System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>111 遥视：以命为本源，领域范围增强。</summary>
    internal sealed class S111System : AbilitySystem
    {
        internal S111System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>112 破绽：神作根基，减甲/削韧增强为其骨。</summary>
    internal sealed class S112System : AbilitySystem
    {
        internal S112System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 6.5f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>113 镜像记忆：取暗之性，攻击力增强。</summary>
    internal sealed class S113System : AbilitySystem
    {
        internal S113System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>114 无声步：以星为本源，领域范围增强。</summary>
    internal sealed class S114System : AbilitySystem
    {
        internal S114System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>115 读心：精作根基，领域范围增强为其骨。</summary>
    internal sealed class S115System : AbilitySystem
    {
        internal S115System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>116 千里眼：取命之性，攻击力增强。</summary>
    internal sealed class S116System : AbilitySystem
    {
        internal S116System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>117 因果视：以星为本源，领域范围增强。</summary>
    internal sealed class S117System : AbilitySystem
    {
        internal S117System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>119 感官剥夺：取命之性，减甲/削韧增强。</summary>
    internal sealed class S119System : AbilitySystem
    {
        internal S119System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>120 听雨：以水为本源，攻击力增强。</summary>
    internal sealed class S120System : AbilitySystem
    {
        internal S120System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slow", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>121 洞悉：神作根基，领域范围增强为其骨。</summary>
    internal sealed class S121System : AbilitySystem
    {
        internal S121System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>122 群盲：取星之性，领域范围增强。</summary>
    internal sealed class S122System : AbilitySystem
    {
        internal S122System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>123 心镜：以精为本源，减甲/削韧增强。</summary>
    internal sealed class S123System : AbilitySystem
    {
        internal S123System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>124 全知一瞬：命作根基，溅射伤害增强为其骨。</summary>
    internal sealed class S124System : AbilitySystem
    {
        internal S124System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.8f);
        }
    }

    /// <summary>125 摄魂瞳：取暗之性，控制时长增强。</summary>
    internal sealed class S125System : AbilitySystem
    {
        internal S125System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>126 天地耳目：以然为本源，溅射伤害增强。</summary>
    internal sealed class S126System : AbilitySystem
    {
        internal S126System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
        }
    }

    /// <summary>127 绝对洞察：光作根基，领域范围增强为其骨。</summary>
    internal sealed class S127System : AbilitySystem
    {
        internal S127System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>128 命轨视：取星之性，移动与闪避增强。</summary>
    internal sealed class S128System : AbilitySystem
    {
        internal S128System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 7f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>129 万籁俱寂：以空为本源，领域范围增强。</summary>
    internal sealed class S129System : AbilitySystem
    {
        internal S129System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>130 灵魂透视：暗作根基，吸血效果增强为其骨。</summary>
    internal sealed class S130System : AbilitySystem
    {
        internal S130System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>131 全知之眼：取精之性，溅射伤害增强。</summary>
    internal sealed class S131System : AbilitySystem
    {
        internal S131System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
        }
    }

    /// <summary>132 世界之眼：以星为本源，溅射伤害增强。</summary>
    internal sealed class S132System : AbilitySystem
    {
        internal S132System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.8f);
        }
    }

}