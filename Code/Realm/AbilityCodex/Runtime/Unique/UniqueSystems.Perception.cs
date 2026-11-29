// ============================================================
// 文件: UniqueSystems.Perception.cs
// 职责: Perception 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       段位改变观测方式与结算顺序，不只改数值。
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

    /// <summary>100 明察：先给异类落记号，二次凝视时连其护身巧合一起看破。</summary>
    internal sealed class S100System : AbilitySystem
    {
        internal S100System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：先记下最不对劲的那个
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 所见皆异常，眼中再无平静
        }
    }

    /// <summary>101 听微：放大听觉捕捉心跳，声息入耳即令对方失神，三段时众声反灌自身。</summary>
    internal sealed class S101System : AbilitySystem
    {
        internal S101System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 心跳就是坐标
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f); // 听见杀意先动
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 众声嘈杂，日夜不宁
        }
    }

    /// <summary>102 闻香：以气味读情绪，恐惧与谎言拖慢脚步；三段时自身气味也暴露。</summary>
    internal sealed class S102System : AbilitySystem
    {
        internal S102System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage * 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 恐惧是有气味的，循味锁定
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 浑身是味，无处遁形
        }
    }

    /// <summary>103 触知：触碰读取往事，二次接触时记忆洪流冲垮神智。</summary>
    internal sealed class S103System : AbilitySystem
    {
        internal S103System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 一次触碰只读到片段
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 万千记忆涌入，神智混淆
        }
    }

    /// <summary>104 观微：把视野压到尘埃尺度，破绽被放大成弱点。</summary>
    internal sealed class S104System : AbilitySystem
    {
        internal S104System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 眼中只有细节，看不到全局
        }
    }

    /// <summary>105 透壁：视线穿墙预判伏击，隔墙先手并留下记号。</summary>
    internal sealed class S105System : AbilitySystem
    {
        internal S105System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.8f + pCtx.Stage * 0.5f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 隔墙先看见，先落记号
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 天下无墙，自身也无遮拦
        }
    }

    /// <summary>106 测谎：听出心跳失拍，谎言被揭穿者持续虚弱，领域内无处遁形。</summary>
    internal sealed class S106System : AbilitySystem
    {
        internal S106System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 气息失拍，动作慢半拍
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius, 3f, 1.2f); // 谎言被戳破后整片区域都在失拍
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自身句句真心，无法自欺
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f); // 失拍持续削势
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>107 预感：危险未至身先避，濒危时预感转为回护。</summary>
    internal sealed class S107System : AbilitySystem
    {
        internal S107System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 提前半息避开致命处
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 预感越多，对当下越麻木
        }
    }

    /// <summary>108 幻听：植入不存在的声音，被标记者听到的杂音更重。</summary>
    internal sealed class S108System : AbilitySystem
    {
        internal S108System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f); // 一段：只是杂音
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 幻声夺魂，乱其判断
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自己也常闻幻声，真伪难辨
        }
    }

    /// <summary>109 追踪：先锁定方位再收网，被追踪者越逃越慢。</summary>
    internal sealed class S109System : AbilitySystem
    {
        internal S109System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 锁定方位，如影随形
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 自身也如被追踪，无所遁形
        }
    }

    /// <summary>111 遥视：意识远游设下观测点，归体前本体暂离战场中心。</summary>
    internal sealed class S111System : AbilitySystem
    {
        internal S111System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.SpawnField(pCtx, radius, 2.5f, 1f); // 远端意识驻留的观测点
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 神游过远，归体时神智恍惚
        }
    }

    /// <summary>112 破绽：看穿护甲与招式之隙，削弱后一击命中要害。</summary>
    internal sealed class S112System : AbilitySystem
    {
        internal S112System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.5f); // 看破要害，出手更狠
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 看谁都觉脆弱，气势反而虚了
        }
    }

    /// <summary>113 镜像记忆：把目击画面复制进敌脑，被标记者会陷入画面回放。</summary>
    internal sealed class S113System : AbilitySystem
    {
        internal S113System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 画面反复回放，动作被拖住
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 记忆太多，新旧混杂难辨
        }
    }

    /// <summary>114 无声步：抹去脚步与气息，来去无踪；三段时连存在感一并抹去。</summary>
    internal sealed class S114System : AbilitySystem
    {
        internal S114System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f + pCtx.Stage * 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 脚步声被抹去，旁人反而迟疑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 存在感全失，难被人记住
        }
    }

    /// <summary>115 读心：读到此刻念头即可预判下一步，念尽则心神失守。</summary>
    internal sealed class S115System : AbilitySystem
    {
        internal S115System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 读到念头，先记下
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 他人杂念涌入，脑中永无宁静
        }
    }

    /// <summary>116 千里眼：目极地平线，在视野尽头布下监视场，锁定后一击贯穿。</summary>
    internal sealed class S116System : AbilitySystem
    {
        internal S116System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 1.6f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f); // 视野尽头的监视场
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 远距锁定
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 信息过载，视野反成负担
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f);
        }
    }

    /// <summary>117 因果视：看见动作的直接后果，先于发生而反制。</summary>
    internal sealed class S117System : AbilitySystem
    {
        internal S117System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.5f); // 后果已见，先避开
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身也困在因果里，动辄得咎
        }
    }

    /// <summary>119 感官剥夺：切断一种感官，黑暗与寂静中寸步难行；三段时自身也疏离。</summary>
    internal sealed class S119System : AbilitySystem
    {
        internal S119System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            string status = AbilityKit.SafeStatus(pCtx.Entry.StatusId);
            if (status == "shield" || status == "rage" || status == "dodge") status = null; // 增益不可施加于敌
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, status ?? "stunned", 2f + pCtx.Stage * 0.7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 自身也渐渐与世疏离，感受淡薄
        }
    }

    /// <summary>120 听雨：从雨声里分辨极远动静，被察觉者脚步迟滞。</summary>
    internal sealed class S120System : AbilitySystem
    {
        internal S120System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f); // 雨声先至，身先避
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.06f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 雨声不止，身心俱疲
        }
    }

    /// <summary>121 洞悉：看破运行规则，找到最省力的瓦解点；看透之后万物无趣。</summary>
    internal sealed class S121System : AbilitySystem
    {
        internal S121System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 看透一切后反觉万物无趣
        }
    }

    /// <summary>122 群盲：抹去一域视觉，黑暗中集体失神；三段时自身也目不能视。</summary>
    internal sealed class S122System : AbilitySystem
    {
        internal S122System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 施术者熟悉黑暗
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也目不能视
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f);
        }
    }

    /// <summary>123 心镜：把所见画面投进敌脑，画面反照自身时难安。</summary>
    internal sealed class S123System : AbilitySystem
    {
        internal S123System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 幻象反哺心神
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 也照见自己内心，难以安定
        }
    }

    /// <summary>124 全知一瞬：一刹那尽览周遭，位置与意图同时涌入；三段时信息过载。</summary>
    internal sealed class S124System : AbilitySystem
    {
        internal S124System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.SpawnField(pCtx, radius, 2f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 0.8f); // 信息过载，几近昏厥
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }

    /// <summary>125 摄魂瞳：对视即扰动心神，留下魂印；三段时魂也被反摄。</summary>
    internal sealed class S125System : AbilitySystem
    {
        internal S125System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 目光留下魂印
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自身魂也被反摄，心神不稳
        }
    }

    /// <summary>126 天地耳目：感知借草木延伸成场，万物皆为耳目。</summary>
    internal sealed class S126System : AbilitySystem
    {
        internal S126System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.6f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 天地嘈杂，心神难宁
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>127 绝对洞察：穿透表象直达本质，被看破者再无藏身之处。</summary>
    internal sealed class S127System : AbilitySystem
    {
        internal S127System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            if (!AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自身再无秘密，无处藏身
        }
    }

    /// <summary>128 命轨视：看见行动轨迹，提前站上必经之路；自身也被轨迹束缚。</summary>
    internal sealed class S128System : AbilitySystem
    {
        internal S128System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage * 0.5f); // 站上必经之路，出手更准
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 来路去路皆明
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自身也被命运之轨束缚，难脱
        }
    }

    /// <summary>129 万籁俱寂：抹去一域声之传播，死寂中连呼吸都是噪音。</summary>
    internal sealed class S129System : AbilitySystem
    {
        internal S129System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f); // 声音先被抽走
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自身也失声，世界静默
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>130 灵魂透视：视线穿透肉体直视灵魂，伤其本源而反哺自身。</summary>
    internal sealed class S130System : AbilitySystem
    {
        internal S130System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            if (AbilityKit.ConsumeMark(pCtx, pCtx.Target))
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.3f + pCtx.Stage * 0.05f));
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f); // 直视灵魂，反哺自身
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 也照见自己灵魂的阴暗
        }
    }

    /// <summary>131 全知之眼：过去、现在与可能未来在域内同时铺开，知见太多反失实感。</summary>
    internal sealed class S131System : AbilitySystem
    {
        internal S131System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 知见太多，反失却生活的实感
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.8f);
        }
    }

    /// <summary>132 世界之眼：感知与天地短暂合一，无处不在；三段时消散于世界。</summary>
    internal sealed class S132System : AbilitySystem
    {
        internal S132System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 万物皆在注视之下，举步维艰
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 消散于世界，寻不回自我
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }
}
