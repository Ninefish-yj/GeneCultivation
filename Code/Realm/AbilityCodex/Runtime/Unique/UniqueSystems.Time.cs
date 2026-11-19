// ============================================================
// 文件: UniqueSystems.Time.cs
// 职责: Time 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       段位改变结算方式，不只改数值。
//       加速/预判给自身 dodge、rage；迟滞给 slowness；
//       冻结/停滞给 frozen、stunned；衰老/腐朽给 weakened、poisoned。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsTime
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_202", pEntry => new S202System(pEntry));
            AbilitySystemRegistry.Override("sprite_203", pEntry => new S203System(pEntry));
            AbilitySystemRegistry.Override("sprite_204", pEntry => new S204System(pEntry));
            AbilitySystemRegistry.Override("sprite_206", pEntry => new S206System(pEntry));
            AbilitySystemRegistry.Override("sprite_207", pEntry => new S207System(pEntry));
            AbilitySystemRegistry.Override("sprite_208", pEntry => new S208System(pEntry));
            AbilitySystemRegistry.Override("sprite_209", pEntry => new S209System(pEntry));
            AbilitySystemRegistry.Override("sprite_210", pEntry => new S210System(pEntry));
            AbilitySystemRegistry.Override("sprite_211", pEntry => new S211System(pEntry));
            AbilitySystemRegistry.Override("sprite_212", pEntry => new S212System(pEntry));
            AbilitySystemRegistry.Override("sprite_213", pEntry => new S213System(pEntry));
            AbilitySystemRegistry.Override("sprite_214", pEntry => new S214System(pEntry));
            AbilitySystemRegistry.Override("sprite_215", pEntry => new S215System(pEntry));
            AbilitySystemRegistry.Override("sprite_216", pEntry => new S216System(pEntry));
            AbilitySystemRegistry.Override("sprite_217", pEntry => new S217System(pEntry));
            AbilitySystemRegistry.Override("sprite_218", pEntry => new S218System(pEntry));
            AbilitySystemRegistry.Override("sprite_219", pEntry => new S219System(pEntry));
            AbilitySystemRegistry.Override("sprite_220", pEntry => new S220System(pEntry));
            AbilitySystemRegistry.Override("sprite_221", pEntry => new S221System(pEntry));
            AbilitySystemRegistry.Override("sprite_222", pEntry => new S222System(pEntry));
            AbilitySystemRegistry.Override("sprite_223", pEntry => new S223System(pEntry));
            AbilitySystemRegistry.Override("sprite_224", pEntry => new S224System(pEntry));
            AbilitySystemRegistry.Override("sprite_225", pEntry => new S225System(pEntry));
            AbilitySystemRegistry.Override("sprite_226", pEntry => new S226System(pEntry));
            AbilitySystemRegistry.Override("sprite_227", pEntry => new S227System(pEntry));
            AbilitySystemRegistry.Override("sprite_228", pEntry => new S228System(pEntry));
            AbilitySystemRegistry.Override("sprite_229", pEntry => new S229System(pEntry));
            AbilitySystemRegistry.Override("sprite_230", pEntry => new S230System(pEntry));
            AbilitySystemRegistry.Override("sprite_231", pEntry => new S231System(pEntry));
        }
    }

    /// <summary>202 迟滞：感觉与动作错位，外圈慢半拍，内圈连动作本身都被拖住。</summary>
    internal sealed class S202System : AbilitySystem
    {
        internal S202System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f + pCtx.Stage * 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.55f, "slow", 2.2f); // 内圈身心脱节
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 错位余痕留在目标身上
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 意动而身不至
        }
    }

    /// <summary>203 衰老：抽走目标气力，枯竭化作自身养分，越抽越难自持。</summary>
    internal sealed class S203System : AbilitySystem
    {
        internal S203System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.05f + pCtx.Stage * 0.02f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.012f)); // 抽来的气力入己身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3.5f); // 枯竭到坏死的程度
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 衰老之力也波及自身
        }
    }

    /// <summary>204 瞬间移动：中间过程被省略，落点只留下仍在移动的残影。</summary>
    internal sealed class S204System : AbilitySystem
    {
        internal S204System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.7f); // 身位先于动作抵达
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius * 0.6f, 2.5f, 0.7f); // 落点残影持续牵制追兵
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 迷失于时间长河
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f + pCtx.Stage * 0.2f); // 追兵扑向残影
        }
    }

    /// <summary>206 岁月痕：先在目标身上刻下旧伤，再次触碰时旧伤尽发。</summary>
    internal sealed class S206System : AbilitySystem
    {
        internal S206System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool reopened = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (reopened)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.07f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f); // 裂开的旧伤溃烂
            }
            else
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一层岁月的刻痕
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 皱纹也爬上自己的脸
        }
    }

    /// <summary>207 前瞻：先立下预判，预言应验时抢先出手，未来却反过来束住自己。</summary>
    internal sealed class S207System : AbilitySystem
    {
        internal S207System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool foreseen = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!foreseen)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 标出数息后的自己
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f + pCtx.Stage); // 提前让开
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 对手仍停在原处
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f)); // 应验一击
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            }
            if (pCtx.Stage >= 2 && foreseen)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 预见越远，越能掐住对方气力
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 被未来束缚，失去当下
        }
    }

    /// <summary>208 计时：种下倒计时，归零前灼烧，归零时一次时间冲击。</summary>
    internal sealed class S208System : AbilitySystem
    {
        internal S208System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool detonated = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!detonated)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 沙漏开始漏
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
                if (pCtx.Stage >= 2)
                    AbilityKit.SpawnField(pCtx, radius * 0.85f, 2.5f, 0.9f); // 倒计时在区域里滴答
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.08f)); // 归零冲击
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.4f + pCtx.Stage * 0.4f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自己也活在倒计时阴影下
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f); // 归零前持续灼烧
        }
    }

    /// <summary>209 回光：越接近倒下，定格越久，把残躯钉在倒下前一刻。</summary>
    internal sealed class S209System : AbilitySystem
    {
        internal S209System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Clamp(3.5f + missing * 4f + pCtx.Stage * 0.6f, 3.5f, 9f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.015f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f); // 周身在定格余波里
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 困在那一刻，难以前进
        }
    }

    /// <summary>210 错时：动作与当下错开，攻击只能穿过残影，错位只维持数息。</summary>
    internal sealed class S210System : AbilitySystem
    {
        internal S210System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f); // 敌人抓的是残影
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 错位锚点
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3.5f); // 难以回到当下
        }
    }

    /// <summary>211 光阴刃：把时间压成窄刃，斩中者瞬间衰老，刃上残岁反哺自身。</summary>
    internal sealed class S211System : AbilitySystem
    {
        internal S211System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.09f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.2f); // 一斩白发
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f)); // 刃上残岁入己身
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "poisoned", 2.5f); // 断口被岁月腐蚀
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己的岁月也被刃削短
        }
    }

    /// <summary>212 时光牢：把目标困进一段不断循环的时光，反复经历同一击。</summary>
    internal sealed class S212System : AbilitySystem
    {
        internal S212System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool again = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.8f); // 循环本身留在场中
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.5f);
            if (again)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.04f)); // 第二圈再挨同一击
            else
                AbilityKit.Mark(pCtx, pCtx.Target); // 第一圈刻下循环印记
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也难脱轮回印记
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 每一圈都从同一刻开始
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>213 瞬老：强行催熟目标数十年，血气反哺施法者，反噬也随之而来。</summary>
    internal sealed class S213System : AbilitySystem
    {
        internal S213System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage * 1.5f); // 瞬间垂暮
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 老化的关节抬不起来
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.012f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己也有衰老反噬
        }
    }

    /// <summary>214 预见未来：先标出未来线，收束之刻在更远处引爆。</summary>
    internal sealed class S214System : AbilitySystem
    {
        internal S214System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool confirmed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f); // 看到攻击线先让开
            if (!confirmed)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage); // 未来线尚未收束
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.2f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.06f));
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.2f, "stunned", 1.5f);
            }
            if (pCtx.Stage >= 2 && confirmed)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 被改写未来后的虚脱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 知见未来，当下失去期待
        }
    }

    /// <summary>215 时光回溯：让一片区域的时间倒回数息之前，伤者随之回退。</summary>
    internal sealed class S215System : AbilitySystem
    {
        internal S215System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage * 0.5f, 0.9f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.02f)); // 倒回受伤之前
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 回溯范围扩大到同袍
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 记忆被倒卷，前尘尽失
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.03f + pCtx.Stage * 0.01f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f); // 回溯中的动作被拖慢
        }
    }

    /// <summary>216 生命倒计时：寿元飞速流逝，衰弱与毒素提前到来。</summary>
    internal sealed class S216System : AbilitySystem
    {
        internal S216System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage * 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3.5f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 生命沙漏倾泻
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 4f); // 自己的寿元也在倒计时
        }
    }

    /// <summary>217 静止领域：时间近乎静止的场域，场内万物凝滞，解冻者也快不起来。</summary>
    internal sealed class S217System : AbilitySystem
    {
        internal S217System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.75f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 1.5f); // 一同坠入无时之境
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 0.9f); // 领域内时间不存在
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f); // 凝滞中的细小崩裂
        }
    }

    /// <summary>218 昨日重现：让区域回到昨天的状态，同袍的伤势随之回退。</summary>
    internal sealed class S218System : AbilitySystem
    {
        internal S218System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 昨日残像的坐标
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.3f); // 站回昨天的位置
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f); // 敌人还停在昨天
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 昨日未受之伤先回落
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 记忆错乱
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.03f + pCtx.Stage * 0.005f));
        }
    }

    /// <summary>219 岁月杀：把一生压缩进一瞬，让目标在一息内衰老至死。</summary>
    internal sealed class S219System : AbilitySystem
    {
        internal S219System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.3f + pCtx.Stage * 0.08f)); // 一生压成一瞬
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 同时看完一生，动弹不得
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + pCtx.Stage * 0.015f)); // 弹去的岁月入己身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自己的百年也被弹去
        }
    }

    /// <summary>220 时空断裂：撕开时间裂缝，目标被卷入并迷失于长河。</summary>
    internal sealed class S220System : AbilitySystem
    {
        internal S220System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage * 0.7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 裂缝边沿仍在拖拽
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius, 3f, 0.8f); // 裂缝持续存在
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 自身也常感时间错乱
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 0.8f); // 卷入者在裂缝里定格
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>221 时光倒流：逆转已经发生的创伤，按缺失生命大幅回复。</summary>
    internal sealed class S221System : AbilitySystem
    {
        internal S221System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + missing * 0.25f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 同袍也回到未伤之时
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 恍惚于虚实之间
        }
    }

    /// <summary>222 命数加速：催快目标的命运进程，注定的结局提前到来。</summary>
    internal sealed class S222System : AbilitySystem
    {
        internal S222System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 5f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius, 3.5f, 1f); // 命数洪流仍在向前推
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f); // 自己的结局也在加速
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f); // 终局越来越近
        }
    }

    /// <summary>223 永恒一瞬：把一瞬拉成主观永恒，在其中完成无数次动作。</summary>
    internal sealed class S223System : AbilitySystem
    {
        internal S223System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage); // 百次出手
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.4f); // 百次闪身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 外界只过了一瞬
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 永恒里也要喘口气
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 困于永恒，难尝变化
        }
    }

    /// <summary>224 岁月无声：区域内的岁月悄然流逝多年，万物蒙尘、遗迹丛生。</summary>
    internal sealed class S224System : AbilitySystem
    {
        internal S224System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自己也在蒙尘
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f + pCtx.Stage * 0.1f); // 岁月一刻不停地流
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 0.8f); // 遗迹下的腐朽
        }
    }

    /// <summary>225 时光倒错：制造时间悖论，让目标的存在因自相矛盾而崩解。</summary>
    internal sealed class S225System : AbilitySystem
    {
        internal S225System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage * 0.5f); // 存在开始矛盾
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f); // 自身存在动摇
        }
    }

    /// <summary>226 逆流：区域时间整体倒流，攻势被推回，万物逆行。</summary>
    internal sealed class S226System : AbilitySystem
    {
        internal S226System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.9f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 顺势退回
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 攻势被推回
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 自己也归初，记忆清零
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 倒流之力磨伤追兵
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f + pCtx.Stage * 0.1f);
        }
    }

    /// <summary>227 时间之眼：一眼看穿过去未来，先标出命门，再在命门上收束。</summary>
    internal sealed class S227System : AbilitySystem
    {
        internal S227System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool exposed = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!exposed)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 命门被标出
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 一眼看到生路
                if (pCtx.Stage >= 2)
                    AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f); // 先避开未来的反击
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.4f + pCtx.Stage * 0.5f); // 命门被点
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 看破时间的虚无
        }
    }

    /// <summary>228 岁月之刃：凝万古之重于刃，一斩令万物衰败，已衰老者被斩断余生。</summary>
    internal sealed class S228System : AbilitySystem
    {
        internal S228System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            bool decaying = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.4f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.06f)); // 主体一斩
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            if (decaying)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f); // 已衰老者被斩断残余岁月
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 被岁月压过的关节抬不起来
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.01f)); // 斩落的岁月反哺持刃者
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 自己的岁月也被斩去
        }
    }

    /// <summary>229 轮回眼：看穿前世今生的弱点，一击震住仍在轮回中的目标。</summary>
    internal sealed class S229System : AbilitySystem
    {
        internal S229System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.25f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 记下轮回坐标
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 忆起前世种种，心绪难平
        }
    }

    /// <summary>230 时光尽头：让目标触及万物终结，意志随之崩溃。</summary>
    internal sealed class S230System : AbilitySystem
    {
        internal S230System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f); // 终结带来的腐朽
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也感受终结的虚无
        }
    }

    /// <summary>231 岁月永恒：把自身锚定在不变的一刻，不老不死，代价是永不变化。</summary>
    internal sealed class S231System : AbilitySystem
    {
        internal S231System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f); // 锚定外溢，身边时间被钉住
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 如化石般静止，难以前进
        }
    }
}
