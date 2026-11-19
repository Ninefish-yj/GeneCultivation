// ============================================================
// 文件: UniqueSystems.Time.cs
// 职责: Time 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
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

    /// <summary>202 迟滞：感官与动作错位，先慢人半拍，自己也被余波拖住。</summary>
    internal sealed class S202System : AbilitySystem
    {
        internal S202System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.15f, "slowness", 4.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

    /// <summary>203 衰老：抽走对方气力化作自身养分，持久削弱为主。</summary>
    internal sealed class S203System : AbilitySystem
    {
        internal S203System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>204 瞬间移动：跳过过程直达落点，落点余波拖慢追兵。</summary>
    internal sealed class S204System : AbilitySystem
    {
        internal S204System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.75f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.75f, "slowness", 2.5f);
        }
    }

    /// <summary>206 岁月痕：在目标身上留下旧伤印记，再次触碰时旧伤尽发。</summary>
    internal sealed class S206System : AbilitySystem
    {
        internal S206System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.1f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
        }
    }

    /// <summary>207 前瞻：先看几息之后的画面，立住预判；预言应验时全身而退。</summary>
    internal sealed class S207System : AbilitySystem
    {
        internal S207System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
                return;
            }
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.28f);
        }
    }

    /// <summary>208 计时：种下倒计时，归零前持续灼烧，归零时一次时间冲击。</summary>
    internal sealed class S208System : AbilitySystem
    {
        internal S208System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
        }
    }

    /// <summary>209 回光：越接近倒下，定格越久；护盾与回复同时护住残躯。</summary>
    internal sealed class S209System : AbilitySystem
    {
        internal S209System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Clamp(4f + missing * 3f, 4f, 9f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
        }
    }

    /// <summary>210 错时：动作与当下错开，攻击穿过残影；错位只维持数息。</summary>
    internal sealed class S210System : AbilitySystem
    {
        internal S210System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>211 光阴刃：把时间压成窄刃，斩中者瞬间衰老，刃上残岁反哺自身。</summary>
    internal sealed class S211System : AbilitySystem
    {
        internal S211System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.65f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.28f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>212 时光牢：把目标关进一息的循环，牢内反复受击、难以脱身。</summary>
    internal sealed class S212System : AbilitySystem
    {
        internal S212System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 0.6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>213 瞬老：强行催熟对方数十年，衰老更重、范围更紧，血气反哺自身。</summary>
    internal sealed class S213System : AbilitySystem
    {
        internal S213System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.85f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
        }
    }

    /// <summary>214 预见未来：先行标出未来线，收束之刻在更远处引爆伤害。</summary>
    internal sealed class S214System : AbilitySystem
    {
        internal S214System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4.5f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.25f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.32f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.25f, "stunned", 2f);
        }
    }

    /// <summary>215 时光回溯：倒回数息前的伤势，回溯场内行动被拖慢。</summary>
    internal sealed class S215System : AbilitySystem
    {
        internal S215System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.85f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.015f);
        }
    }

    /// <summary>216 生命倒计时：寿命之钟飞速转动，毒素与虚弱一同侵蚀目标。</summary>
    internal sealed class S216System : AbilitySystem
    {
        internal S216System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>217 静止领域：展开时间近乎静止的场域，场内万物凝滞、持续受冻。</summary>
    internal sealed class S217System : AbilitySystem
    {
        internal S217System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);
            AbilityKit.SpawnField(pCtx, radius, 4.2f, 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 0.75f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>218 昨日重现：让场域回到昨日模样，场中同袍伤势随之回退。</summary>
    internal sealed class S218System : AbilitySystem
    {
        internal S218System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>219 岁月杀：一生压缩于一瞬，窄域重创并令其长久虚弱。</summary>
    internal sealed class S219System : AbilitySystem
    {
        internal S219System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.6f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.32f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.07f);
        }
    }

    /// <summary>220 时空断裂：撕开裂缝把目标卷入时间长河，眩晕时间格外长。</summary>
    internal sealed class S220System : AbilitySystem
    {
        internal S220System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4.5f);
        }
    }

    /// <summary>221 时光倒流：逆转已经发生的创伤，按缺失生命大幅回复并留下护盾。</summary>
    internal sealed class S221System : AbilitySystem
    {
        internal S221System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + missing * 0.25f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
        }
    }

    /// <summary>222 命数加速：催快目标的命运进程，灼烧与虚弱提前到来，自身也被命运催动。</summary>
    internal sealed class S222System : AbilitySystem
    {
        internal S222System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f);
        }
    }

    /// <summary>223 永恒一瞬：把一瞬拉成主观永恒，其中完成百次动作，攻守同时拉满。</summary>
    internal sealed class S223System : AbilitySystem
    {
        internal S223System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
        }
    }

    /// <summary>224 岁月无声：场域内岁月悄然流逝多年，万物蒙尘、体力持续衰退。</summary>
    internal sealed class S224System : AbilitySystem
    {
        internal S224System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.SpawnField(pCtx, radius, 6.5f, 1.15f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>225 时光倒错：制造时间悖论令目标存在崩解，自身也被悖论拖慢一瞬。</summary>
    internal sealed class S225System : AbilitySystem
    {
        internal S225System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.24f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1f);
        }
    }

    /// <summary>226 逆流：场域内万物逆行，攻势被推回，倒流之力持续磨伤追兵。</summary>
    internal sealed class S226System : AbilitySystem
    {
        internal S226System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>227 时间之眼：一眼看穿过去未来，标记命门；再望时弱点尽现。</summary>
    internal sealed class S227System : AbilitySystem
    {
        internal S227System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.26f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
        }
    }

    /// <summary>228 岁月之刃：凝万古之重于刃，窄域斩落令万物衰败，岁月反哺持刃者。</summary>
    internal sealed class S228System : AbilitySystem
    {
        internal S228System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.65f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>229 轮回眼：看穿前世今生的命门，窄点重击并震住轮回中的目标。</summary>
    internal sealed class S229System : AbilitySystem
    {
        internal S229System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.6f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.26f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
        }
    }

    /// <summary>230 时光尽头：让目标望见万物终结，意志崩溃、长久虚弱难以再战。</summary>
    internal sealed class S230System : AbilitySystem
    {
        internal S230System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>231 岁月永恒：把自身锚定在不变的一刻，护盾长驻，代价是行动凝滞。</summary>
    internal sealed class S231System : AbilitySystem
    {
        internal S231System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 8f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.2f);
        }
    }

}
