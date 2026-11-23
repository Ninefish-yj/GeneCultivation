// ============================================================
// 文件: UniqueSystems.Mind.cs
// 职责: Mind 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       暗示/催眠/失忆 → stunned，恐惧/威压 → weakened，
//       读心/共情 → Mark 后 ConsumeMark，精神反噬一律落在自身。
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

    /// <summary>133 安心：抚平暴怒与恐惧，敌意散尽则战力自溃；自身以血色温养，越伤越补。</summary>
    internal sealed class S133System : AbilitySystem
    {
        internal S133System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 情绪被抚平，攻击意志随之瓦解
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + missing * 0.06f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 心绪平和，护体自生
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 再无喜怒哀乐，反应迟钝
        }
    }

    /// <summary>136 怯意：种下"你不行"的念头，敌人未战先怯；施法者借影子隐入暗处，自己也渐失勇气。</summary>
    internal sealed class S136System : AbilitySystem
    {
        internal S136System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 0.6f); // 念头扎根，信心先塌
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage); // 影子比常人浓，顺势隐去
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 未战先怯，脚步发沉
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自己也常怀怯意
        }
    }

    /// <summary>137 怒火：先埋火种，再点燃引爆；理智尽失者露出破绽，点着的怒火也烧向自己。</summary>
    internal sealed class S137System : AbilitySystem
    {
        internal S137System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            bool lit = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!lit)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先在目标心里埋下火种，尚不发作
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 火种闷烧，心神不宁
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.5f); // 点着别人，自己也热血上涌
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f); // 理智尽失，防守全空
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 火种爆开，烧穿理智
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 被怒火吞噬，难返人性
        }
    }

    /// <summary>138 镜像：错位镜像留在原地，目标对自己的影子出手；三段时施法者也难辨己身。</summary>
    internal sealed class S138System : AbilitySystem
    {
        internal S138System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f); // 镜像分身钉在原地
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 对镜像出手，动作迟疑
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 周身错位，攻击自然落偏
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 真假难辨，索性放慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 自己也难认哪个是己身
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 镜像不断重排，目标持续错认
        }
    }

    /// <summary>139 暗示：先植入一条念头，待印记成熟再下令；二段可下复杂指令，三段施法者自身也活在暗示里。</summary>
    internal sealed class S139System : AbilitySystem
    {
        internal S139System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool seeded = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!seeded)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 只植入念头，指令尚未生效
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f + pCtx.Stage); // 指令落下，身体照做
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 指令越复杂，神志越乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自身身不由己
        }
    }

    /// <summary>140 共鸣痛：只与活着的伤者共鸣，痛觉放大同时分一份到自己身上。</summary>
    internal sealed class S140System : AbilitySystem
    {
        internal S140System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool shared = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.6f;
            float pain = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (shared ? 0.28f : 0.16f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, pain); // 痛觉被成倍放大
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.8f); // 分走的那一份痛
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 痛感持续放大
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 痛到失神
        }
    }

    /// <summary>141 失忆：抹去最近一段记忆，目标忘了要做什么；三段施法者自己的记忆也斑驳。</summary>
    internal sealed class S141System : AbilitySystem
    {
        internal S141System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f); // 翻找记忆时自己也短暂失神
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f + pCtx.Stage * 0.6f); // 忘了自己要做什么
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 动作接不上前一段
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 往事成空，斗志塌陷
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己的记忆也随之斑驳
        }
    }

    /// <summary>142 镇定：心如止水，精神干扰被挡在体外并以气血温养；三段后情感尽失，形如木石。</summary>
    internal sealed class S142System : AbilitySystem
    {
        internal S142System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 1.5f); // 情绪不起，精神入侵被挡
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.02f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f); // 万念不侵，攻击自然落空
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 失去一切情感波动
        }
    }

    /// <summary>143 恐惧：心底最深的恐惧化为幻象，目标崩溃后退；对重伤者恐惧更深。</summary>
    internal sealed class S143System : AbilitySystem
    {
        internal S143System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            float dread = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.45f ? 1.35f : 1f;
            AbilityKit.Mark(pCtx, pCtx.Target); // 恐惧先刻进心底
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", (5f + pCtx.Stage) * dread); // 恐惧令战力溃散
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 幻象直击心神
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.3f); // 幻象化为现实
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也直面内心最深的恐惧
        }
    }

    /// <summary>144 亢奋：让目标陷入虚妄狂喜、高估自己；喜悦回流施法者，三段连他也被冲昏头。</summary>
    internal sealed class S144System : AbilitySystem
    {
        internal S144System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 高估自己，破绽全露
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.5f); // 虚妄的喜悦反哺自身
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 直觉过载，回避更快
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 被虚妄喜悦冲昏头
        }
    }

    /// <summary>145 心智护壁：脑中筑墙抵御精神入侵，侵入者被记印后原路弹回；三段与外界情感隔绝。</summary>
    internal sealed class S145System : AbilitySystem
    {
        internal S145System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 2f); // 护壁越段位越厚
            AbilityKit.Mark(pCtx, pCtx.Target); // 记下侵入者
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), "stunned", 1.2f); // 精神攻击原路弹回
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 与外界情感隔绝
        }
    }

    /// <summary>146 定身术：以纯粹意志按住身体，连呼吸心跳都变慢；三段施法者也近乎凝固。</summary>
    internal sealed class S146System : AbilitySystem
    {
        internal S146System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 3f + pCtx.Stage); // 意志压住身体
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.4f); // 连时间感都凝固
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 一方时空为之停滞
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2.5f); // 自己也近乎凝固
            }
        }
    }

    /// <summary>147 忿怒引：扬声挑衅把敌意全揽上身，替队友挡火力；三段时伤遍体。</summary>
    internal sealed class S147System : AbilitySystem
    {
        internal S147System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage); // 挑衅激起自身战意
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage); // 绷紧身心准备挨打
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 敌人气势被压住
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 万矢归身，敌人被牵住脚步
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 承受所有攻击
        }
    }

    /// <summary>148 催眠：单调节奏引人浅眠，二段沉入深梦，三段施法者自己也常在半梦半醒之间。</summary>
    internal sealed class S148System : AbilitySystem
    {
        internal S148System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.5f + pCtx.Stage * 1.2f); // 浅眠，失去行动力
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f); // 深梦中连挣扎都迟缓
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 自己也醒不透
        }
    }

    /// <summary>149 逆反：让伤人之意折回自身，恶念越重回旋越狠；施法者须时时自省，出手反而变慢。</summary>
    internal sealed class S149System : AbilitySystem
    {
        internal S149System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            float backlash = pCtx.Target != null ? 1f - pCtx.Target.getHealthRatio() : 0.5f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + backlash * 0.18f)); // 恶念回旋，伤及自身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f); // 意图被硬生生打断
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 出手前先自省，锐气尽失
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 慎之又慎，动作迟滞
        }
    }

    /// <summary>150 狂热：灌输向死而战的信念，敌人不顾防御；施法者被狂热催动，三段不见退路。</summary>
    internal sealed class S150System : AbilitySystem
    {
        internal S150System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage * 1.5f); // 信念烧旺自身
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f); // 百折不回，身法更飘
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 被灌输者只顾猛攻
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 向死而战
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 被狂热吞噬，不见退路
        }
    }

    /// <summary>151 心灵链接：先结链共享感知，再让共感的痛楚与念头双向传导；三段自我被群心淹没。</summary>
    internal sealed class S151System : AbilitySystem
    {
        internal S151System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            bool linked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!linked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先建立链接
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 共享的念头回流
                if (pCtx.Stage >= 2)
                    AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 链接成形，心防加厚
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f)); // 共感的痛楚反向传导
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.015f)); // 意念回流为愈
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 感知被占满，反应变慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 心被群心淹没
        }
    }

    /// <summary>152 失忆术：抹去一整段重要记忆造成认知缺口；三段施法者的身份也随之淡化。</summary>
    internal sealed class S152System : AbilitySystem
    {
        internal S152System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 1.2f); // 认知缺口令战力流失
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 记忆被撕开的刺痛
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f); // 连身份一并抹去
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自己的身份也淡了
        }
    }

    /// <summary>153 意志锁：封死目标施展超能的意志，反锁之力同时落在施法者身上。</summary>
    internal sealed class S153System : AbilitySystem
    {
        internal S153System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage); // 锁先扣在自己手上
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4f + pCtx.Stage * 1.5f); // 施术意志被封死
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 能力尽封，底气全失
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 能力时灵时不灵
        }
    }

    /// <summary>154 群体暗示：对一片区域植入同一条指令，领域内反复重申；三段自身沦为群体意志的一部分。</summary>
    internal sealed class S154System : AbilitySystem
    {
        internal S154System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 同一道指令铺满区域
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f); // 众人齐齐听命
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 指令叠写，人心涣散
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自己也听命于群体
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f); // 指令反复重申
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.1f);
        }
    }

    /// <summary>155 梦魇：侵入梦境制造无法醒来的恐怖，目标伤得越重陷得越深；三段施法者夜夜难眠。</summary>
    internal sealed class S155System : AbilitySystem
    {
        internal S155System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float depth = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f ? 1.4f : 1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", (2.5f + pCtx.Stage) * depth); // 梦中挣扎，醒不过来
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 恐惧持续侵蚀
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 梦中受刑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自己也难脱梦魇
        }
    }

    /// <summary>156 幻觉：铺开一片虚景，目标对空挥刀；二段幻景可交互，三段施法者也难分虚实。</summary>
    internal sealed class S156System : AbilitySystem
    {
        internal S156System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 0.9f); // 虚景落地
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage); // 疲于应付不存在的敌人
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 幻景可交互，越陷越深
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 所见皆可疑
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 0.9f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 幻象反击
        }
    }

    /// <summary>157 夺舍：短暂占据目标身体，原身僵立；三段自身躯体无人照看而衰败。</summary>
    internal sealed class S157System : AbilitySystem
    {
        internal S157System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float hold = 3f + pCtx.Stage + (pCtx.Target != null ? (1f - pCtx.Target.getHealthRatio()) * 2f : 0f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 灵魂落印
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", hold); // 占据期间身体僵立
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 借躯养己
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自己的身体日渐衰败
        }
    }

    /// <summary>158 心弦：先拨一下探心，再拨到底——心事尽露者当场崩溃；三段施法者的心事也被人窥见。</summary>
    internal sealed class S158System : AbilitySystem
    {
        internal S158System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool opened = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!opened)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先拨一下探心
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 心弦被拨，动作发涩
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 心事尽露，斗志瓦解
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.05f)); // 崩溃痛哭
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 窥心后得到满足
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己的心事也藏不住
        }
    }

    /// <summary>159 思维风暴：在所目标脑中掀起高速思绪风暴，思绪过载者无法思考；三段余波扫及施法者。</summary>
    internal sealed class S159System : AbilitySystem
    {
        internal S159System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage); // 思绪翻涌，出手更快
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.8f); // 脑中翻江倒海
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pCtx.Stage * 0.05f)); // 思维核心被冲击
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f); // 无法思考，战力下滑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 风暴余波反噬自身
        }
    }

    /// <summary>160 集体潜意识的低语：借用区域众人的念头与技巧，低语同时搅乱敌心；三段众声扰心。</summary>
    internal sealed class S160System : AbilitySystem
    {
        internal S160System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 低语铺开成域
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 群智汇流
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 杂念灌入，敌人迟疑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自我思绪被淹没
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f); // 低语持续供给
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
        }
    }

    /// <summary>161 真言：封住谎言，言灵落印后每句话都成束缚；三段施法者自己也不得妄言。</summary>
    internal sealed class S161System : AbilitySystem
    {
        internal S161System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f + pCtx.Stage * 0.8f); // 谎言被封在喉间
            AbilityKit.Mark(pCtx, pCtx.Target); // 言灵落印
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 妄言之痛
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 句句负责，心神被缚
        }
    }

    /// <summary>162 心狱：把目标困进其自造的恐惧幻境反复受刑，三段施法者也难走出心之牢笼。</summary>
    internal sealed class S162System : AbilitySystem
    {
        internal S162System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 幻境锁死，无法脱身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f); // 反复经历最怕的一幕
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 从他人恐惧中汲取
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自己也难走出
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 刑期反复重演
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
        }
    }

    /// <summary>163 人格分裂：分裂出另一个自己协同作战，双身错位难辨；三段再无统一的自我。</summary>
    internal sealed class S163System : AbilitySystem
    {
        internal S163System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f); // 分裂出的"我"留在战场
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center, "ghost"); // 虚影分身协同作战；人形替身待自定义单位骨架落地后替换
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.2f); // 双身并肩，出手更狠
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 双身错位，敌人难以锁定
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自我分裂，难以为继
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 另一个我持续出手
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f); // 身影交替，难以命中
        }
    }

    /// <summary>164 世界遗忘：让一整片区域暂时忘记某件事的存在；三段施法者自己也被世人遗忘。</summary>
    internal sealed class S164System : AbilitySystem
    {
        internal S164System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 遗忘之域铺开
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage); // 忘了自己在做什么
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 连敌我都忘，动作迟疑
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自己被世界遗忘
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.6f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f); // 记忆持续被抹
        }
    }

    /// <summary>165 万物归心：让一片意识短暂合一共享感知，二段众心合流彼此回气；三段自我融于万物。</summary>
    internal sealed class S165System : AbilitySystem
    {
        internal S165System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 众心合一之域
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f); // 万念归一后各自失神
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 众心合流，彼此回气
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f); // 自己的心融入万物，寻不回
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.7f); // 意识持续共振
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
        }
    }
}
