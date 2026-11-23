// ============================================================
// 文件: UniqueSystems.Life.cs
// 职责: Life 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       段位改变结算方式（追加层 / 终极效果 / 自身反噬），不只改数值。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsLife
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_235", pEntry => new S235System(pEntry));
            AbilitySystemRegistry.Override("sprite_236", pEntry => new S236System(pEntry));
            AbilitySystemRegistry.Override("sprite_237", pEntry => new S237System(pEntry));
            AbilitySystemRegistry.Override("sprite_238", pEntry => new S238System(pEntry));
            AbilitySystemRegistry.Override("sprite_239", pEntry => new S239System(pEntry));
            AbilitySystemRegistry.Override("sprite_240", pEntry => new S240System(pEntry));
            AbilitySystemRegistry.Override("sprite_241", pEntry => new S241System(pEntry));
            AbilitySystemRegistry.Override("sprite_242", pEntry => new S242System(pEntry));
            AbilitySystemRegistry.Override("sprite_243", pEntry => new S243System(pEntry));
            AbilitySystemRegistry.Override("sprite_244", pEntry => new S244System(pEntry));
            AbilitySystemRegistry.Override("sprite_245", pEntry => new S245System(pEntry));
            AbilitySystemRegistry.Override("sprite_246", pEntry => new S246System(pEntry));
            AbilitySystemRegistry.Override("sprite_247", pEntry => new S247System(pEntry));
            AbilitySystemRegistry.Override("sprite_249", pEntry => new S249System(pEntry));
            AbilitySystemRegistry.Override("sprite_250", pEntry => new S250System(pEntry));
            AbilitySystemRegistry.Override("sprite_251", pEntry => new S251System(pEntry));
            AbilitySystemRegistry.Override("sprite_252", pEntry => new S252System(pEntry));
            AbilitySystemRegistry.Override("sprite_253", pEntry => new S253System(pEntry));
            AbilitySystemRegistry.Override("sprite_254", pEntry => new S254System(pEntry));
            AbilitySystemRegistry.Override("sprite_255", pEntry => new S255System(pEntry));
            AbilitySystemRegistry.Override("sprite_256", pEntry => new S256System(pEntry));
            AbilitySystemRegistry.Override("sprite_257", pEntry => new S257System(pEntry));
            AbilitySystemRegistry.Override("sprite_258", pEntry => new S258System(pEntry));
            AbilitySystemRegistry.Override("sprite_259", pEntry => new S259System(pEntry));
            AbilitySystemRegistry.Override("sprite_260", pEntry => new S260System(pEntry));
            AbilitySystemRegistry.Override("sprite_261", pEntry => new S261System(pEntry));
            AbilitySystemRegistry.Override("sprite_262", pEntry => new S262System(pEntry));
            AbilitySystemRegistry.Override("sprite_263", pEntry => new S263System(pEntry));
            AbilitySystemRegistry.Override("sprite_264", pEntry => new S264System(pEntry));
        }
    }

    /// <summary>235 共生：与他人共享恢复；自身缺口越大分出去的生机越多，三段把性命绑在一起。</summary>
    internal sealed class S235System : AbilitySystem
    {
        internal S235System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.08f), 1.2f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.16f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.07f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 二段：链接成形，护住双方
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 三段：与万物同命，再分一次生机
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 命绑在一起，一损俱损
            }
        }
    }

    /// <summary>236 净化：以光洗去污秽；净化越广越费神，三段自身容不得半点瑕疵。</summary>
    internal sealed class S236System : AbilitySystem
    {
        internal S236System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f + pCtx.Stage * 0.2f, 1.6f, 8.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.12f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 二段：净化再波及外一圈
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage); // 一切污浊不侵
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 过于纯粹，反被洁净反噬
            }
        }
    }

    /// <summary>237 回春：先补齐自身亏空，再把余力散给周围；三段停在青春，不再随岁月流转。</summary>
    internal sealed class S237System : AbilitySystem
    {
        internal S237System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.22f));
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage); // 二段：枯骨生肉，生机亢奋
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f); // 永停青春，动作不再利落
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 难历沧桑，身心一同停滞
            }
        }
    }

    /// <summary>238 藤缚：藤蔓贴地缠足，越挣越紧；三段连施法者一起被反缠。</summary>
    internal sealed class S238System : AbilitySystem
    {
        internal S238System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.95f + pCtx.Stage * 0.1f), 1.2f, 7.5f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2 && pCtx.Target != null && pCtx.Target.isAlive())
                AbilityKit.Mark(pCtx, pCtx.Target); // 二段：缠住的猎物留下藤印
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 万藤反缠，自身动弹不得
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2) // 越挣扎缠得越紧
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }

    /// <summary>239 孢子：孢子云落地生根，菌丝抽走养分；三段施法者自己也长满菌丝。</summary>
    internal sealed class S239System : AbilitySystem
    {
        internal S239System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.12f), 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 7f); // 身体被菌丝寄生
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            if (pCtx.Stage >= 2) // 菌丝把榨来的养分送回本体
            {
                float missing = 1f - pCtx.Caster.getHealthRatio();
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.01f * (0.5f + missing));
            }
        }
    }

    /// <summary>240 愈合之光：温暖光域持续疗伤；三段照亮别人时也在烧自己的生机。</summary>
    internal sealed class S240System : AbilitySystem
    {
        internal S240System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 0.8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 二段：光也照到自己
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 普照万物，自身被光耗空
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>241 种子库：先埋种作记，再催生时种子反哺；三段种子在体内生根。</summary>
    internal sealed class S241System : AbilitySystem
    {
        internal S241System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：先把种子埋进目标体内
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 种壳护身
                if (pCtx.Stage >= 2)
                    AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                        AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 二段：种子萌发反哺
                if (pCtx.Stage >= 3)
                    AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f); // 种子在体内生根
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f + pCtx.Stage * 0.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.02f + missing * 0.05f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }

    /// <summary>242 脉搏共振：强行同频削弱目标行动，施法者借律动闪身；三段自己心律被带乱。</summary>
    internal sealed class S242System : AbilitySystem
    {
        internal S242System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.9f + pCtx.Stage * 0.1f), 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.6f); // 心跳同步带来的预判
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 二段：心跳被带乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f); // 自己的心律也不齐
        }
    }

    /// <summary>243 抗菌：封闭创口加厚护盾，再把免疫分给周围；三段失去免疫弹性。</summary>
    internal sealed class S243System : AbilitySystem
    {
        internal S243System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.05f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 二段：免疫外溢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 失去弹性，对新病格外脆弱
        }
    }

    /// <summary>244 繁茂：生态瞬间铺满，域内护体回血；三段繁茂耗尽地力反噬自身。</summary>
    internal sealed class S244System : AbilitySystem
    {
        internal S244System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f + pCtx.Stage * 0.15f, 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + missing * 0.06f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 草木为甲
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.8f); // 藤蔓花香缠足
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 生机爆炸后地力枯竭
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.4f, 8f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
        }
    }

    /// <summary>245 生命汲取：从活体抽血，抽取量按伤害折算为自身回复；三段怨念缠身。</summary>
    internal sealed class S245System : AbilitySystem
    {
        internal S245System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.9f + pCtx.Stage * 0.05f), 1.2f, 6.5f);
            float drain = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.05f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, drain);
            AbilityKit.SelfHeal(pCtx.Caster, drain * 0.6f); // 抽来的血直接补自身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 二段：生机化作亢奋
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f); // 被吸取者的怨念缠身
        }
    }

    /// <summary>246 护花：食人花破土咬住近敌，花身挡在施法者身前；三段认主不明反噬。</summary>
    internal sealed class S246System : AbilitySystem
    {
        internal S246System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.6f + pCtx.Stage * 0.3f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage); // 二段：花身挡在身前
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 花海认主不明，险被吞噬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.5f); // 咬住不放
        }
    }

    /// <summary>247 回魂草：吊命灵草按缺失生命补足，命悬一线时最猛；三段每次还魂都烧寿元。</summary>
    internal sealed class S247System : AbilitySystem
    {
        internal S247System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.4f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f
                        + pCtx.Caster.getMaxHealth() * 0.02f); // 二段：药气外散
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每转还魂都以自身生命为引
        }
    }

    /// <summary>249 荆棘甲：藤甲披身反弹近身者，三段连自己也被尖刺缚住。</summary>
    internal sealed class S249System : AbilitySystem
    {
        internal S249System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + pCtx.Stage * 0.03f)); // 尖刺反伤
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 二段：万刺森然
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 此身即荆棘堡，寸步难行
        }
    }

    /// <summary>250 种子爆裂：先埋种作记，再引爆时藤蔓撕裂；三段体内也埋下爆裂隐患。</summary>
    internal sealed class S250System : AbilitySystem
    {
        internal S250System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 8f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：种子先留在体内
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 落种时先撕开一道口
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
                if (pCtx.Stage >= 3)
                    AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 自己体内也种下隐患
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 二段：藤蔓撕裂后缠住
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 7f); // 体内万种时有爆裂
        }
    }

    /// <summary>251 万藤：漫天藤蔓化作荆棘牢笼，层层收紧；三段万藤反困自身。</summary>
    internal sealed class S251System : AbilitySystem
    {
        internal S251System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.12f), 1.4f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 二段：藤牢收紧
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f); // 天地皆藤，无物可逃，自身亦困
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.5f);
        }
    }

    /// <summary>252 生命循环：伤与愈在身上往复，缺口越大补得越快；三段困在循环里难以前进。</summary>
    internal sealed class S252System : AbilitySystem
    {
        internal S252System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + missing * 0.1f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + missing * 0.16f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage); // 二段：循环补上一层壳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 循环难破，难以真正前进
        }
    }

    /// <summary>253 菌毯：菌丝铺网先削弱再束缚；三段施法者被菌毯同化。</summary>
    internal sealed class S253System : AbilitySystem
    {
        internal S253System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.1f), 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 二段：感知到就束缚
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 8f); // 被菌毯同化，渐失人形
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 2f); // 菌毯持续同化施法者
        }
    }

    /// <summary>254 盛宴：令目标储备狂耗、迅速消瘦，消耗的养分反哺施法者；三段饕餮之欲难填。</summary>
    internal sealed class S254System : AbilitySystem
    {
        internal S254System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + pCtx.Stage * 0.05f));
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + missing * 0.06f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f); // 二段：消耗过狠，体虚成疾
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 被饕餮之欲吞掉自己
        }
    }

    /// <summary>255 同生共死：先结命契再伤敌，伤敌之力回流自身；三段一死俱死。</summary>
    internal sealed class S255System : AbilitySystem
    {
        internal S255System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target); // 先与目标结下命契
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.SelfHeal(pCtx.Caster, damage * 0.35f); // 伤敌一分，回流半点
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 二段：命线牵得更紧
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 荣辱与共，命悬一线
        }
    }

    /// <summary>256 绿意：伤口如植物抽芽般自行长合；三段如植物需光，亏损则衰。</summary>
    internal sealed class S256System : AbilitySystem
    {
        internal S256System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.3f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 0.8f); // 新生的组织更韧
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f); // 二段：绿意向外蔓延
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 离了阳光便衰败
        }
    }

    /// <summary>257 花海：花海迷敌藏身，施法者借花色持续闪避；三段沉醉花海迷失方向。</summary>
    internal sealed class S257System : AbilitySystem
    {
        internal S257System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.1f), 1.4f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.8f); // 二段：香色乱神
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f); // 自己也沉醉其中，迷失方向
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f), "slowness", 1.2f);
        }
    }

    /// <summary>258 血肉重生：濒死时以血肉重塑身躯，缺口越大恢复越猛；三段血肉日渐枯槁。</summary>
    internal sealed class S258System : AbilitySystem
    {
        internal S258System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.45f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage); // 二段：脱胎换骨，皮肉更厚
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f); // 万死不灭的余勇
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 每次重塑都耗去大量血肉
            }
        }
    }

    /// <summary>259 生生不息：大地自我繁衍，域内持续回血与护体；三段被生命长河裹挟。</summary>
    internal sealed class S259System : AbilitySystem
    {
        internal S259System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.1f), 1.5f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.07f + missing * 0.05f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 二段：繁衍更快，再生一波
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f); // 被生命长河裹挟，身不由己
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 9f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.008f); // 长河也流经自身
        }
    }

    /// <summary>260 世界树：通天巨树撑开最大庇护域，域中众生持续回血；三段被树根缠住。</summary>
    internal sealed class S260System : AbilitySystem
    {
        internal S260System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.35f + pCtx.Stage * 0.12f), 2f, 9.5f);
            AbilityKit.SpawnField(pCtx, radius, 7f, 1f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.08f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 二段：树冠再扩一圈
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f); // 被树根缠住，难以移动
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 2f, 9.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f); // 树荫层层覆盖
        }
    }

    /// <summary>261 生命之泉：泉眼高频喷涌，域内快速回血；三段泉眼反吸施法者生机。</summary>
    internal sealed class S261System : AbilitySystem
    {
        internal S261System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.95f + pCtx.Stage * 0.05f), 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5.5f, 0.7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 二段：泉眼也滋养自己
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 泉眼反吸，生机外泄
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1.2f); // 泉涌催动自身
        }
    }

    /// <summary>262 万物复苏：先落复苏浪潮再留续愈领域；三段耗尽生机，瞬息衰老。</summary>
    internal sealed class S262System : AbilitySystem
    {
        internal S262System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.1f), 1.4f, 8f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + missing * 0.12f));
            AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f); // 二段：自己也被浪潮拉起
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 复苏他人，自身瞬息衰老
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>263 永生：把生命锚定于不老，厚盾厚回复；三段永失变化，如化石般静止。</summary>
    internal sealed class S263System : AbilitySystem
    {
        internal S263System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f + pCtx.Stage * 1.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage); // 二段：寿元无限，行踪难测
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 8f); // 永失变化，如化石般静止
        }
    }

    /// <summary>264 造物：泥塑木偶受命苏醒，围域撕咬并以狂热驱动自身；三段造物反噬。</summary>
    internal sealed class S264System : AbilitySystem
    {
        internal S264System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.1f), 1.2f, 7.5f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 1f);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 造物仆从活化
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 造物受命，施法者随之亢奋
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 二段：造物越多，压制越强
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 造物反噬，须时时看管
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
        }
    }
}
