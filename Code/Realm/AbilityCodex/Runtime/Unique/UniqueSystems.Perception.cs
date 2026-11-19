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

    /// <summary>100 明察：一眼锁定最不对劲者，二次凝视洞破其破绽。</summary>
    internal sealed class S100System : AbilitySystem
    {
        internal S100System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.85f, "weakened", 3.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.85f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
        }
    }

    /// <summary>101 听微：放大听觉锁住心跳，心悸令目标骤然失神。</summary>
    internal sealed class S101System : AbilitySystem
    {
        internal S101System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.6f, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.6f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>102 闻香：从气味读出恐惧与谎言，方圆之内脚步自滞。</summary>
    internal sealed class S102System : AbilitySystem
    {
        internal S102System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 1.15f, "slow", 3.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 2.2f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>103 触知：触碰即读出往事，记忆涌入使目标神智翻涌。</summary>
    internal sealed class S103System : AbilitySystem
    {
        internal S103System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.8f, "stunned", 2.4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
                return;
            }
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.7f, "stunned", 1.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.7f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>104 观微：视野收束至极细，尘埃般的破绽被无限放大。</summary>
    internal sealed class S104System : AbilitySystem
    {
        internal S104System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.55f, "weakened", 4.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.55f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.4f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>105 透壁：视线穿墙看清伏击，隔墙先手且自身从容。</summary>
    internal sealed class S105System : AbilitySystem
    {
        internal S105System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 1.2f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.11f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>106 测谎：听出气息“失拍”，一语道破令其心气溃散。</summary>
    internal sealed class S106System : AbilitySystem
    {
        internal S106System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 3.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.8f, "stunned", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.8f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>107 预感：危险未至身先动，濒危时预感化为回护。</summary>
    internal sealed class S107System : AbilitySystem
    {
        internal S107System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4.5f);
            if (pCtx.Caster.getHealthRatio() < 0.4f)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.09f);
        }
    }

    /// <summary>108 幻听：植入不存在的声响，判断被杂音搅乱。</summary>
    internal sealed class S108System : AbilitySystem
    {
        internal S108System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "stunned", 2.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
            if (marked)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 4.5f);
            else
                AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>109 追踪：锁定方位如影随形，再度咬住时收网重击。</summary>
    internal sealed class S109System : AbilitySystem
    {
        internal S109System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 1.1f, "slowness", 5f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "stunned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.26f);
        }
    }

    /// <summary>111 遥视：意识远游探得虚实，本体暂离战场中心。</summary>
    internal sealed class S111System : AbilitySystem
    {
        internal S111System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 1.25f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>112 破绽：看穿护甲与招式之隙，命中要害伤害陡增。</summary>
    internal sealed class S112System : AbilitySystem
    {
        internal S112System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f);
        }
    }

    /// <summary>113 镜像记忆：复制目击画面反灌脑海，信息过载。</summary>
    internal sealed class S113System : AbilitySystem
    {
        internal S113System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.9f, "stunned", 2.4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
                return;
            }
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "slowness", 3f);
        }
    }

    /// <summary>114 无声步：抹去脚步与气息，来去无痕难以被锁定。</summary>
    internal sealed class S114System : AbilitySystem
    {
        internal S114System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.4f);
        }
    }

    /// <summary>115 读心：读到此刻念头即可预判其下一步，念尽则心神失守。</summary>
    internal sealed class S115System : AbilitySystem
    {
        internal S115System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.85f, "stunned", 2.6f);
            if (marked)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.85f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            else
                AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>116 千里眼：目极地平线，远距锁定后一击贯穿。</summary>
    internal sealed class S116System : AbilitySystem
    {
        internal S116System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.8f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 1.25f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.34f);
        }
    }

    /// <summary>117 因果视：看见动作的直接后果，先于发生而反制。</summary>
    internal sealed class S117System : AbilitySystem
    {
        internal S117System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.9f, "stunned", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
        }
    }

    /// <summary>119 感官剥夺：切断视觉与听觉，黑暗寂静中寸步难行。</summary>
    internal sealed class S119System : AbilitySystem
    {
        internal S119System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            string status = AbilityKit.SafeStatus(pCtx.Entry.StatusId) ?? "stunned";
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, status, 3.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>120 听雨：从雨声里分辨极远处动静，先觉者先行。</summary>
    internal sealed class S120System : AbilitySystem
    {
        internal S120System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 1.15f, "slow", 4.2f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
        }
    }

    /// <summary>121 洞悉：看破运行规则，以最省力的方式瓦解目标。</summary>
    internal sealed class S121System : AbilitySystem
    {
        internal S121System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (marked ? 0.38f : 0.18f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (!marked) AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>122 群盲：一域尽墨，区域内的视觉被短暂抹去。</summary>
    internal sealed class S122System : AbilitySystem
    {
        internal S122System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4.5f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "stunned", 0.85f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>123 心镜：把所见画面投进敌脑，幻象反噬神智。</summary>
    internal sealed class S123System : AbilitySystem
    {
        internal S123System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "stunned", 3.2f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.4f);
                return;
            }
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.9f, "stunned", 2.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
        }
    }

    /// <summary>124 全知一瞬：一刹那尽览周遭，位置与意图同时涌入。</summary>
    internal sealed class S124System : AbilitySystem
    {
        internal S124System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.2f, 2.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.2f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 0.9f);
        }
    }

    /// <summary>125 摄魂瞳：对视即扰动心神，目光所及短暂失神。</summary>
    internal sealed class S125System : AbilitySystem
    {
        internal S125System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.9f, "stunned", 4.5f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r * 0.9f, "stunned", 3.5f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 4.5f);
        }
    }

    /// <summary>126 天地耳目：感知借草木延伸，万物皆为耳目。</summary>
    internal sealed class S126System : AbilitySystem
    {
        internal S126System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.6f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>127 绝对洞察：穿透一切表象直达本质，伪装尽破。</summary>
    internal sealed class S127System : AbilitySystem
    {
        internal S127System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.85f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (marked ? 0.45f : 0.22f));
            if (!marked) AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>128 命轨视：看见行动轨迹，提前站上必经之路。</summary>
    internal sealed class S128System : AbilitySystem
    {
        internal S128System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
        }
    }

    /// <summary>129 万籁俱寂：声音的传播被抹去，死寂中连呼吸都成噪音。</summary>
    internal sealed class S129System : AbilitySystem
    {
        internal S129System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5.5f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "stunned", 1.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>130 灵魂透视：视线穿透肉体直视灵魂，伤敌亦反哺自身。</summary>
    internal sealed class S130System : AbilitySystem
    {
        internal S130System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 6.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            if (marked)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.34f);
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r * 0.9f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.Mark(pCtx, pCtx.Target);
        }
    }

    /// <summary>131 全知之眼：一区域内过去、现在与可能未来同时铺开。</summary>
    internal sealed class S131System : AbilitySystem
    {
        internal S131System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.8f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.1f, 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>132 世界之眼：感知与天地短暂合一，无处不在无时不察。</summary>
    internal sealed class S132System : AbilitySystem
    {
        internal S132System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.3f, 6f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float r = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.3f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, r, "weakened", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, r,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

}
