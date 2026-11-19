// ============================================================
// 文件: UniqueSystems.Life.cs
// 职责: Life 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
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

    /// <summary>235 共生：与友方共享恢复，自身越虚弱共享量越高，并结出护盾。</summary>
    internal sealed class S235System : AbilitySystem
    {
        internal S235System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + missing * 0.12f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>236 净化：以光洗去污秽，宽阔治愈并只给自己留下一层薄护。</summary>
    internal sealed class S236System : AbilitySystem
    {
        internal S236System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>237 回春：按最大生命比例催动生机，附带短暂的亢奋。</summary>
    internal sealed class S237System : AbilitySystem
    {
        internal S237System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, pCtx.Caster.getMaxHealth() * 0.10f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3.5f);
        }
    }

    /// <summary>238 藤缚：藤蔓贴地缠足，领域略窄但拖慢更久。</summary>
    internal sealed class S238System : AbilitySystem
    {
        internal S238System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>239 孢子：孢子云落地即染，持续施毒并削去护甲与韧性。</summary>
    internal sealed class S239System : AbilitySystem
    {
        internal S239System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>240 愈合之光：温暖光域持续疗伤，施法瞬间光晕护体。</summary>
    internal sealed class S240System : AbilitySystem
    {
        internal S240System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 0.8f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
        }
    }

    /// <summary>241 种子库：催生种子爆开成蔓，牵制近处目标并以种壳护身。</summary>
    internal sealed class S241System : AbilitySystem
    {
        internal S241System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.6f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>242 脉搏共振：心跳被强行同频，目标迟滞，自身借律动闪避。</summary>
    internal sealed class S242System : AbilitySystem
    {
        internal S242System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
        }
    }

    /// <summary>243 抗菌：封闭创口阻断感染，护盾厚重并缓慢回补。</summary>
    internal sealed class S243System : AbilitySystem
    {
        internal S243System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 8f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>244 繁茂：生态瞬间铺满，领域更广，域中护体并缓慢回血。</summary>
    internal sealed class S244System : AbilitySystem
    {
        internal S244System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 0.9f);
        }
    }

    /// <summary>245 生命汲取：从目标身上抽血，抽取量按伤害折算为自身回复。</summary>
    internal sealed class S245System : AbilitySystem
    {
        internal S245System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.SelfHeal(pCtx.Caster, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
        }
    }

    /// <summary>246 护花：食人花破土咬住近敌，花身同时挡在施法者身前。</summary>
    internal sealed class S246System : AbilitySystem
    {
        internal S246System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.4f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>247 回魂草：吊命灵草按缺失生命补足，命悬一线时回复最猛。</summary>
    internal sealed class S247System : AbilitySystem
    {
        internal S247System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.22f + missing * 0.18f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
        }
    }

    /// <summary>249 荆棘甲：藤甲披身，近身者被尖刺割伤并缠住脚步。</summary>
    internal sealed class S249System : AbilitySystem
    {
        internal S249System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
        }
    }

    /// <summary>250 种子爆裂：先埋种作记，再引爆时种蔓撕裂并重创四周。</summary>
    internal sealed class S250System : AbilitySystem
    {
        internal S250System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.45f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.2f, "weakened", 5f);
        }
    }

    /// <summary>251 万藤：藤海笼盖大地，域内持续缠足并间歇钉住目标。</summary>
    internal sealed class S251System : AbilitySystem
    {
        internal S251System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.7f, "stunned", 0.55f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>252 生命循环：在伤与愈之间往复，域内与自己同时被缓缓拉回。</summary>
    internal sealed class S252System : AbilitySystem
    {
        internal S252System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 6f, 1f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), pCtx.Caster.getMaxHealth() * 0.025f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.012f);
        }
    }

    /// <summary>253 菌毯：菌丝铺网感知并束缚，域内迟缓且被持续削弱。</summary>
    internal sealed class S253System : AbilitySystem
    {
        internal S253System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>254 盛宴：令目标体内储备狂耗，长时间虚弱并反哺施法者。</summary>
    internal sealed class S254System : AbilitySystem
    {
        internal S254System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
        }
    }

    /// <summary>255 同生共死：敌我性命相牵，伤敌之力有部分回流自身。</summary>
    internal sealed class S255System : AbilitySystem
    {
        internal S255System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.SelfHeal(pCtx.Caster, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);
        }
    }

    /// <summary>256 绿意：伤口如植物抽芽般自行长合，以自身回复为主。</summary>
    internal sealed class S256System : AbilitySystem
    {
        internal S256System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.18f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>257 花海：花香乱神，域中敌迟滞，施法者借花色持续闪避。</summary>
    internal sealed class S257System : AbilitySystem
    {
        internal S257System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f), "slowness", 1.5f);
        }
    }

    /// <summary>258 血肉重生：濒死时以血肉重塑身躯，缺失生命越多回复越猛。</summary>
    internal sealed class S258System : AbilitySystem
    {
        internal S258System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.45f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
        }
    }

    /// <summary>259 生生不息：大地自我繁衍，宽域内持续回血并维持护体。</summary>
    internal sealed class S259System : AbilitySystem
    {
        internal S259System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 6f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
        }
    }

    /// <summary>260 世界树：通天巨树撑开最大庇护域，域中众生持续回血。</summary>
    internal sealed class S260System : AbilitySystem
    {
        internal S260System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 7f, 1f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f);
        }
    }

    /// <summary>261 生命之泉：泉眼高频喷涌，域内单位快速回血。</summary>
    internal sealed class S261System : AbilitySystem
    {
        internal S261System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5.5f, 0.7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.13f);
        }
    }

    /// <summary>262 万物复苏：先以复苏浪潮拉起濒死者，再留短域续愈。</summary>
    internal sealed class S262System : AbilitySystem
    {
        internal S262System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(radius * 1.05f, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>263 永生：将自身生命锚定于不老，长护盾、厚回复并短暂脱身。</summary>
    internal sealed class S263System : AbilitySystem
    {
        internal S263System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.2f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 9f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }

    /// <summary>264 造物：泥塑木偶受命苏醒，域中造物撕咬并以狂热驱动自身。</summary>
    internal sealed class S264System : AbilitySystem
    {
        internal S264System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1.2f);
        }
    }
}
