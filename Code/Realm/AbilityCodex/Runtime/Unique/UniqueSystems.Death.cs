// ============================================================
// 文件: UniqueSystems.Death.cs
// 职责: Death 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsDeath
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_265", pEntry => new S265System(pEntry));
            AbilitySystemRegistry.Override("sprite_266", pEntry => new S266System(pEntry));
            AbilitySystemRegistry.Override("sprite_268", pEntry => new S268System(pEntry));
            AbilitySystemRegistry.Override("sprite_270", pEntry => new S270System(pEntry));
            AbilitySystemRegistry.Override("sprite_271", pEntry => new S271System(pEntry));
            AbilitySystemRegistry.Override("sprite_272", pEntry => new S272System(pEntry));
            AbilitySystemRegistry.Override("sprite_273", pEntry => new S273System(pEntry));
            AbilitySystemRegistry.Override("sprite_274", pEntry => new S274System(pEntry));
            AbilitySystemRegistry.Override("sprite_275", pEntry => new S275System(pEntry));
            AbilitySystemRegistry.Override("sprite_276", pEntry => new S276System(pEntry));
            AbilitySystemRegistry.Override("sprite_277", pEntry => new S277System(pEntry));
            AbilitySystemRegistry.Override("sprite_278", pEntry => new S278System(pEntry));
            AbilitySystemRegistry.Override("sprite_279", pEntry => new S279System(pEntry));
            AbilitySystemRegistry.Override("sprite_280", pEntry => new S280System(pEntry));
            AbilitySystemRegistry.Override("sprite_281", pEntry => new S281System(pEntry));
            AbilitySystemRegistry.Override("sprite_282", pEntry => new S282System(pEntry));
            AbilitySystemRegistry.Override("sprite_283", pEntry => new S283System(pEntry));
            AbilitySystemRegistry.Override("sprite_284", pEntry => new S284System(pEntry));
            AbilitySystemRegistry.Override("sprite_286", pEntry => new S286System(pEntry));
            AbilitySystemRegistry.Override("sprite_287", pEntry => new S287System(pEntry));
            AbilitySystemRegistry.Override("sprite_288", pEntry => new S288System(pEntry));
            AbilitySystemRegistry.Override("sprite_289", pEntry => new S289System(pEntry));
            AbilitySystemRegistry.Override("sprite_290", pEntry => new S290System(pEntry));
            AbilitySystemRegistry.Override("sprite_291", pEntry => new S291System(pEntry));
            AbilitySystemRegistry.Override("sprite_292", pEntry => new S292System(pEntry));
            AbilitySystemRegistry.Override("sprite_293", pEntry => new S293System(pEntry));
            AbilitySystemRegistry.Override("sprite_294", pEntry => new S294System(pEntry));
            AbilitySystemRegistry.Override("sprite_295", pEntry => new S295System(pEntry));
            AbilitySystemRegistry.Override("sprite_296", pEntry => new S296System(pEntry));
            AbilitySystemRegistry.Override("sprite_297", pEntry => new S297System(pEntry));
        }
    }

    /// <summary>265 凋零：触碰之处生机断绝，腐毒与虚弱同时侵蚀。</summary>
    internal sealed class S265System : AbilitySystem
    {
        internal S265System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>266 阴影：融入暗处，身形难辨，近身者被阴冷拖住。</summary>
    internal sealed class S266System : AbilitySystem
    {
        internal S266System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "slowness", 2.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
        }
    }

    /// <summary>268 亡者之眼：窥见死期并留下死兆，再看得手时以寿命反哺。</summary>
    internal sealed class S268System : AbilitySystem
    {
        internal S268System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f;
            if (!marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 5.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
        }
    }

    /// <summary>270 鬼火：幽蓝鬼火扑向目标，灼烧灵魂。</summary>
    internal sealed class S270System : AbilitySystem
    {
        internal S270System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.65f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.035f);
        }
    }

    /// <summary>271 安魂：万魂皆静，范围陷入安眠并卸力。</summary>
    internal sealed class S271System : AbilitySystem
    {
        internal S271System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>272 枯骨：骨骼脆化，护甲崩解、受创更重。</summary>
    internal sealed class S272System : AbilitySystem
    {
        internal S272System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>273 幽步：脚步无声，自身飘忽难中，寒意拖慢近敌。</summary>
    internal sealed class S273System : AbilitySystem
    {
        internal S273System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.85f, "slowness", 2.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
        }
    }

    /// <summary>274 丧钟：钟声扩散，范围生者生命力被抽走。</summary>
    internal sealed class S274System : AbilitySystem
    {
        internal S274System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.25f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>275 尸变：尸身立起听令，落点被僵直压制。</summary>
    internal sealed class S275System : AbilitySystem
    {
        internal S275System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.95f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>276 冥火：冥界黑火炸开，余焰灼烧生命本源。</summary>
    internal sealed class S276System : AbilitySystem
    {
        internal S276System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.85f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>277 听魂：聆听亡语，迟滞游魂并自其残念中汲取生机。</summary>
    internal sealed class S277System : AbilitySystem
    {
        internal S277System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
        }
    }

    /// <summary>278 抽魂：先以魂印锁定，再抽取其生命本源。</summary>
    internal sealed class S278System : AbilitySystem
    {
        internal S278System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f);
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.12f);
        }
    }

    /// <summary>279 冥界之门：裂隙张开，靠近者被拖入并持续受创。</summary>
    internal sealed class S279System : AbilitySystem
    {
        internal S279System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>280 死寂：区域内生气尽失，万物停止生长。</summary>
    internal sealed class S280System : AbilitySystem
    {
        internal S280System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4.5f, 1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.045f);
        }
    }

    /// <summary>281 还魂：先留下魂引，魂归时借死者余力爆发。</summary>
    internal sealed class S281System : AbilitySystem
    {
        internal S281System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
        }
    }

    /// <summary>282 怨灵：怨念化灵扑向生者，施法者被怨气激怒。</summary>
    internal sealed class S282System : AbilitySystem
    {
        internal S282System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
        }
    }

    /// <summary>283 死亡标记：烙下死印，应验时造成致命重创。</summary>
    internal sealed class S283System : AbilitySystem
    {
        internal S283System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
        }
    }

    /// <summary>284 枯荣：半身枯萎半身狂生，生死失衡撕扯目标。</summary>
    internal sealed class S284System : AbilitySystem
    {
        internal S284System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>286 灵魂收割：濒死者收割更狠，弱者可被一击夺魂。</summary>
    internal sealed class S286System : AbilitySystem
    {
        internal S286System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.15f;
            float missing = pCtx.Target != null && pCtx.Target.isAlive() ? 1f - pCtx.Target.getHealthRatio() : 0f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + Mathf.Clamp(missing, 0f, 1f) * 0.14f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>287 冥镜：镜面映照攻势，护体并把部分伤害反打回去。</summary>
    internal sealed class S287System : AbilitySystem
    {
        internal S287System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
        }
    }

    /// <summary>288 招魂：亡者残魂附身，力量暴涨并吸取战场余息。</summary>
    internal sealed class S288System : AbilitySystem
    {
        internal S288System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 7f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>289 死亡领域：领域内生命力飞速流失，持续削弱。</summary>
    internal sealed class S289System : AbilitySystem
    {
        internal S289System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.05f, 5f, 1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.05f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.055f);
        }
    }

    /// <summary>290 黄泉引：强行牵引魂魄赴黄泉，长时间昏迷。</summary>
    internal sealed class S290System : AbilitySystem
    {
        internal S290System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.9f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }

    /// <summary>291 万物凋敝：区域内生机加速衰亡，持续枯朽。</summary>
    internal sealed class S291System : AbilitySystem
    {
        internal S291System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5.5f, 1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>292 灵魂炼狱：魂魄被拖入炼狱，火焚与震慑反复受刑。</summary>
    internal sealed class S292System : AbilitySystem
    {
        internal S292System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.95f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.07f);
        }
    }

    /// <summary>293 死神之触：一触断魂，但以自身生命流逝为代价。</summary>
    internal sealed class S293System : AbilitySystem
    {
        internal S293System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.28f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>294 亡灵天灾：无边亡者成潮，持续冲击并僵直战场。</summary>
    internal sealed class S294System : AbilitySystem
    {
        internal S294System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.1f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            AbilityKit.SpawnField(pCtx, radius, 5.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>295 轮回之门：先落轮回印，门开时抹去其身份与力量。</summary>
    internal sealed class S295System : AbilitySystem
    {
        internal S295System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
        }
    }

    /// <summary>296 寂灭：存在被缓缓抹去，伤敌同时汲取其残存之力。</summary>
    internal sealed class S296System : AbilitySystem
    {
        internal S296System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
        }
    }

    /// <summary>297 万物终结：区域归于虚无，持续崩解其中一切。</summary>
    internal sealed class S297System : AbilitySystem
    {
        internal S297System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.15f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SpawnField(pCtx, radius, 6f, 1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 1.15f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

}
