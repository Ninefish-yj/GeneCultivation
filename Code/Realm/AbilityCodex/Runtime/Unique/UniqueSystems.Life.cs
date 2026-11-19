// ============================================================
// 文件: UniqueSystems.Life.cs
// 职责: Life 系 P4 独特子系统（自动生成，一超能一实例）。
// 说明: 机制按 effect/pattern 组合生成；参数仍取自 AbilityCodexEntry。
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
            AbilitySystemRegistry.Override("sprite_248", pEntry => new S248System(pEntry));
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

    /// <summary>235 共生：按 attach 形态承载即时机制。</summary>
    internal sealed class S235System : AbilitySystem
    {
        internal S235System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f);
        }
    }

    /// <summary>236 净化：按 attach 形态承载即时机制。</summary>
    internal sealed class S236System : AbilitySystem
    {
        internal S236System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>237 回春：按 buff 形态承载即时机制。</summary>
    internal sealed class S237System : AbilitySystem
    {
        internal S237System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>238 藤缚：按 field 形态承载持续机制。</summary>
    internal sealed class S238System : AbilitySystem
    {
        internal S238System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>239 孢子：按 field 形态承载持续机制。</summary>
    internal sealed class S239System : AbilitySystem
    {
        internal S239System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>240 愈合之光：按 field 形态承载持续机制。</summary>
    internal sealed class S240System : AbilitySystem
    {
        internal S240System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>241 种子库：按 summon 形态承载即时机制。</summary>
    internal sealed class S241System : AbilitySystem
    {
        internal S241System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f);
        }
    }

    /// <summary>242 脉搏共振：按 attach 形态承载即时机制。</summary>
    internal sealed class S242System : AbilitySystem
    {
        internal S242System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>243 抗菌：按 buff 形态承载即时机制。</summary>
    internal sealed class S243System : AbilitySystem
    {
        internal S243System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
        }
    }

    /// <summary>244 繁茂：按 field 形态承载持续机制。</summary>
    internal sealed class S244System : AbilitySystem
    {
        internal S244System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 0.8f);
        }
    }

    /// <summary>245 生命汲取：按 attach 形态承载即时机制。</summary>
    internal sealed class S245System : AbilitySystem
    {
        internal S245System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
        }
    }

    /// <summary>246 护花：按 summon 形态承载即时机制。</summary>
    internal sealed class S246System : AbilitySystem
    {
        internal S246System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 2.5f);
        }
    }

    /// <summary>247 回魂草：按 buff 形态承载即时机制。</summary>
    internal sealed class S247System : AbilitySystem
    {
        internal S247System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>248 群体治愈：按 field 形态承载持续机制。</summary>
    internal sealed class S248System : AbilitySystem
    {
        internal S248System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>249 荆棘甲：按 buff 形态承载即时机制。</summary>
    internal sealed class S249System : AbilitySystem
    {
        internal S249System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
        }
    }

    /// <summary>250 种子爆裂：按 burst 形态承载即时机制。</summary>
    internal sealed class S250System : AbilitySystem
    {
        internal S250System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 2f);
        }
    }

    /// <summary>251 万藤：按 field 形态承载持续机制。</summary>
    internal sealed class S251System : AbilitySystem
    {
        internal S251System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>252 生命循环：按 buff 形态承载即时机制。</summary>
    internal sealed class S252System : AbilitySystem
    {
        internal S252System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }

    /// <summary>253 菌毯：按 field 形态承载持续机制。</summary>
    internal sealed class S253System : AbilitySystem
    {
        internal S253System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>254 盛宴：按 attach 形态承载即时机制。</summary>
    internal sealed class S254System : AbilitySystem
    {
        internal S254System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>255 同生共死：按 attach 形态承载即时机制。</summary>
    internal sealed class S255System : AbilitySystem
    {
        internal S255System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>256 绿意：按 buff 形态承载即时机制。</summary>
    internal sealed class S256System : AbilitySystem
    {
        internal S256System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f);
        }
    }

    /// <summary>257 花海：按 field 形态承载持续机制。</summary>
    internal sealed class S257System : AbilitySystem
    {
        internal S257System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
        }
    }

    /// <summary>258 血肉重生：按 buff 形态承载即时机制。</summary>
    internal sealed class S258System : AbilitySystem
    {
        internal S258System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3.5f);
        }
    }

    /// <summary>259 生生不息：按 field 形态承载持续机制。</summary>
    internal sealed class S259System : AbilitySystem
    {
        internal S259System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.1f);
        }
    }

    /// <summary>260 世界树：按 field 形态承载持续机制。</summary>
    internal sealed class S260System : AbilitySystem
    {
        internal S260System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 0.8f);
        }
    }

    /// <summary>261 生命之泉：按 field 形态承载持续机制。</summary>
    internal sealed class S261System : AbilitySystem
    {
        internal S261System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>262 万物复苏：按 field 形态承载持续机制。</summary>
    internal sealed class S262System : AbilitySystem
    {
        internal S262System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>263 永生：按 buff 形态承载即时机制。</summary>
    internal sealed class S263System : AbilitySystem
    {
        internal S263System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5.5f);
        }
    }

    /// <summary>264 造物：按 field 形态承载持续机制。</summary>
    internal sealed class S264System : AbilitySystem
    {
        internal S264System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 0.8f);
        }
    }

}