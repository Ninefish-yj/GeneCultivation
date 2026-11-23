// ============================================================
// 文件: UniqueSystems.Death.cs
// 职责: Death 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       段位改变结算方式，不只改数值。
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

    /// <summary>265 凋零：只对活物生效的枯萎，生机被抽走反哺自身。</summary>
    internal sealed class S265System : AbilitySystem
    {
        internal S265System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (pCtx.Stage >= 2) radius = Mathf.Clamp(radius * 1.45f, 1.2f, 9f); // 二段：枯萎蔓延更快
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.12f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.015f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f); // 三段：死气侵染自身
        }
    }

    /// <summary>266 阴影：入影则难以察觉，三段索性舍弃实体换取极致隐匿。</summary>
    internal sealed class S266System : AbilitySystem
    {
        internal S266System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(2.5f, pCtx.Entry.Duration);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", duration + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f), 3f, 1f); // 影间瞬移的落点
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 失去实体，攻击随之虚弱
        }
    }

    /// <summary>268 亡者之眼：先看见死期，再在死期到来时补上一击。</summary>
    internal sealed class S268System : AbilitySystem
    {
        internal S268System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            if (pCtx.Stage >= 2 && pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.4f)
            {
                // 二段：死期已至的目标被直接看穿
                float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 8f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.35f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
                return;
            }
            AbilityKit.Mark(pCtx, pCtx.Target); // 一段：只留下死兆
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f); // 看见自己的死期，只能偷生
        }
    }

    /// <summary>270 鬼火：幽蓝火焰追魂，烧的是魂不是肉。</summary>
    internal sealed class S270System : AbilitySystem
    {
        internal S270System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f);
            if (pCtx.Stage >= 2) // 直烧魂魄：火不灭，越烧越旺
                AbilityKit.SpawnField(pCtx, radius, 3f, 0.9f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f); // 鬼火反噬神魂
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1f);
        }
    }

    /// <summary>271 安魂：让亡灵与生者一同安静下来，三段连自己也昏沉。</summary>
    internal sealed class S271System : AbilitySystem
    {
        internal S271System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }

    /// <summary>272 枯骨：骨骼由外向内变脆，越碰越碎。</summary>
    internal sealed class S272System : AbilitySystem
    {
        internal S272System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2) // 一触即碎：已脆弱者额外受伤
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自身骨骼钙化
        }
    }

    /// <summary>273 幽步：踏水无痕，三段时连存在感都被抹薄。</summary>
    internal sealed class S273System : AbilitySystem
    {
        internal S273System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage;
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", duration);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Max(2f, duration * 0.6f)); // 身法带来出手节奏
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 5f), "slowness", 2f);
            }
        }
    }

    /// <summary>274 丧钟：钟声所及，生命力随声波流失。</summary>
    internal sealed class S274System : AbilitySystem
    {
        internal S274System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.6f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            float leeched = pCtx.Caster.getMaxHealth() * (0.02f + pCtx.Stage * 0.012f);
            AbilityKit.SelfHeal(pCtx.Caster, leeched);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 听见自己的丧钟
        }
    }

    /// <summary>275 尸变：刚死者被强行拉起，围着施法者撕咬。</summary>
    internal sealed class S275System : AbilitySystem
    {
        internal S275System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 8f); // 自身也被尸气侵染
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>276 冥火：来自冥界的黑火，一次爆开，烧穿生命本源。</summary>
    internal sealed class S276System : AbilitySystem
    {
        internal S276System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.08f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 4f);
        }
    }

    /// <summary>277 听魂：向死者问路，情报到手便抽身。</summary>
    internal sealed class S277System : AbilitySystem
    {
        internal S277System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f); // 听完便隐入暗处
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 阴阳难辨，心神受损
        }
    }

    /// <summary>278 抽魂：从活体直接抽走本源，抽得越狠自身越虚。</summary>
    internal sealed class S278System : AbilitySystem
    {
        internal S278System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.07f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f * pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }

    /// <summary>279 冥界之门：地面裂开，靠近者被拖向另一侧。</summary>
    internal sealed class S279System : AbilitySystem
    {
        internal S279System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 自身也可能被拖入
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
        }
    }

    /// <summary>280 死寂：一片区域彻底失去生机，连施法者也在其中。</summary>
    internal sealed class S280System : AbilitySystem
    {
        internal S280System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.35f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 10f); // 置生死于度外
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }

    /// <summary>281 还魂：让刚死之人短暂清醒，替自己挡下一劫。</summary>
    internal sealed class S281System : AbilitySystem
    {
        internal S281System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + pCtx.Stage * 0.02f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 借躯重生，半死不活
        }
    }

    /// <summary>282 怨灵：死者怨念成形，扑向生前所恨之人。</summary>
    internal sealed class S282System : AbilitySystem
    {
        internal S282System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 0.9f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage); // 怨念催动自身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f); // 怨念反噬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.035f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }

    /// <summary>283 死亡标记：先落印，再在印上收命。</summary>
    internal sealed class S283System : AbilitySystem
    {
        internal S283System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 4f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 印记反噬
        }
    }

    /// <summary>284 枯荣：半边枯萎半边疯长，生死在同一个人身上拉扯。</summary>
    internal sealed class S284System : AbilitySystem
    {
        internal S284System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 增生的一半反哺
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }

    /// <summary>286 灵魂收割：像割麦一样横扫濒死者，收割越多回复越多。</summary>
    internal sealed class S286System : AbilitySystem
    {
        internal S286System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.6f, 9f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f);
            if (pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.35f)
                damage *= 2f; // 对濒死者加倍
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f * pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 死神镰刀的标记
        }
    }

    /// <summary>287 冥镜：映出一次攻击原样打回去。</summary>
    internal sealed class S287System : AbilitySystem
    {
        internal S287System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + pCtx.Stage * 0.04f)); // 反打
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f); // 镜中亡魂代为出手
        }
    }

    /// <summary>288 招魂：借亡者经验与力量附身，三段时自我被众魂挤占。</summary>
    internal sealed class S288System : AbilitySystem
    {
        internal S288System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage * 1.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), "weakened", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 自我消隐
        }
    }

    /// <summary>289 死亡领域：生者踏入即被抽走寿命，领域越大越难维持。</summary>
    internal sealed class S289System : AbilitySystem
    {
        internal S289System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 死国反噬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }

    /// <summary>290 黄泉引：把魂魄强行牵向黄泉，牵引越深越难回头。</summary>
    internal sealed class S290System : AbilitySystem
    {
        internal S290System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 听见黄泉召唤
        }
    }

    /// <summary>291 万物凋敝：区域内一切加速衰亡，连施法者的生机也在流失。</summary>
    internal sealed class S291System : AbilitySystem
    {
        internal S291System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1.1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }

    /// <summary>292 灵魂炼狱：把灵魂拖进幻境反复受刑，刑期随段位延长。</summary>
    internal sealed class S292System : AbilitySystem
    {
        internal S292System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 以刑养己
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 灵魂沾满血腥
        }
    }

    /// <summary>293 死神之触：一触断魂，代价是自身生命随每次接触流逝。</summary>
    internal sealed class S293System : AbilitySystem
    {
        internal S293System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 4f);
            bool nearDeath = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.3f;
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (nearDeath ? 0.55f : 0.18f) * pCtx.Stage;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage);
            if (nearDeath) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage); // 生命流逝
        }
    }

    /// <summary>294 亡灵天灾：无边亡者化作浪潮，越晚越难收场。</summary>
    internal sealed class S294System : AbilitySystem
    {
        internal S294System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.5f, 2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 亡灵随从自战场爬出
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 10f); // 被亡灵大潮吞没
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.8f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>295 轮回之门：强行送目标重入六道，抹去当前身份。</summary>
    internal sealed class S295System : AbilitySystem
    {
        internal S295System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 六道缠身
        }
    }

    /// <summary>296 寂灭：让目标的存在逐渐归于虚无，抹除比伤害更致命。</summary>
    internal sealed class S296System : AbilitySystem
    {
        internal S296System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f + pCtx.Stage);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 自身也在虚无化
        }
    }

    /// <summary>297 万物终结：把一整片区域推向终结，代价是施法者也归于沉寂。</summary>
    internal sealed class S297System : AbilitySystem
    {
        internal S297System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.6f, 2.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 触及终结，渐归沉寂
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.4f, 2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
        }
    }
}
