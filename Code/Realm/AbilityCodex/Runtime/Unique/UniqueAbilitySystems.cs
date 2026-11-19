// ============================================================
// 文件: UniqueAbilitySystems.cs
// 职责: 独特超能子系统首批实现（P4 渐进批次）。
// 说明: 只覆写与旧行为不同的部分，通用结算仍由 AbilityKit 完成。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueAbilitySystems
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_001", pEntry => new EmberKindleSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_034", pEntry => new TigerRoarSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_067", pEntry => new IronShirtSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_199", pEntry => new SlowFieldSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_232", pEntry => new HealingTouchSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_298", pEntry => new FortuneWheelSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_036", pEntry => new GeckoTailSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_069", pEntry => new GiantStrengthSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_134", pEntry => new DistractionSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_200", pEntry => new HasteSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_201", pEntry => new BreathReturnSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_233", pEntry => new GrowthSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_299", pEntry => new MisfortuneSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_003", pEntry => new LightningRodSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_004", pEntry => new FrostfallSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_070", pEntry => new SelfMendSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_110", pEntry => new ResonanceSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_166", pEntry => new BlinkSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_234", pEntry => new StaunchSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_267", pEntry => new CorruptionSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_300", pEntry => new ProphecySystem(pEntry));
            AbilitySystemRegistry.Override("sprite_052", pEntry => new CatNineLivesSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_068", pEntry => new LightBodySystem(pEntry));
            AbilitySystemRegistry.Override("sprite_118", pEntry => new IntimidateSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_135", pEntry => new ImmobilizeSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_173", pEntry => new CageSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_205", pEntry => new TimeStopSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_269", pEntry => new SoulDrainSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_319", pEntry => new DeathWardSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_013", pEntry => new LavaFieldSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_044", pEntry => new SwarmSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_091", pEntry => new EarthSplitSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_176", pEntry => new ProjectionSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_248", pEntry => new GroupHealSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_285", pEntry => new UndeadLegionSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_336", pEntry => new EmpSystem(pEntry));
            AbilitySystemRegistry.Override("sprite_394", pEntry => new CausalitySystem(pEntry));

            // 其余条目按系列生成，保证 396 条全部拥有独立子系统实例。
            UniqueSystemsElement.Register();
            UniqueSystemsBeast.Register();
            UniqueSystemsBody.Register();
            UniqueSystemsPerception.Register();
            UniqueSystemsMind.Register();
            UniqueSystemsSpace.Register();
            UniqueSystemsTime.Register();
            UniqueSystemsLife.Register();
            UniqueSystemsDeath.Register();
            UniqueSystemsFate.Register();
            UniqueSystemsMachine.Register();
            UniqueSystemsConcept.Register();
        }
    }

    /// <summary>001 余烬复燃：主爆之后留下余烬场，持续复燃。</summary>
    internal sealed class EmberKindleSystem : AbilitySystem
    {
        internal EmberKindleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Max(1.8f, pCtx.Entry.Radius * 0.8f), 3f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Max(1.5f, pCtx.Entry.Radius * 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f);
        }
    }

    /// <summary>034 虎啸：已受震慑的目标再次被吼中时，追加破胆伤害。</summary>
    internal sealed class TigerRoarSystem : AbilitySystem
    {
        internal TigerRoarSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
        }
    }

    /// <summary>067 铁布衫：护体同时关节锁死，自身短暂迟缓。</summary>
    internal sealed class IronShirtSystem : AbilitySystem
    {
        internal IronShirtSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2.5f);
        }
    }

    /// <summary>199 缓速：留下一片持续拖慢的力场。</summary>
    internal sealed class SlowFieldSystem : AbilitySystem
    {
        internal SlowFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1.2f);
        }
    }

    /// <summary>232 愈伤：伤势越重，愈合量越高。</summary>
    internal sealed class HealingTouchSystem : AbilitySystem
    {
        internal HealingTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.35f + missing * 0.65f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), amount);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(2f, pCtx.Entry.Duration));
        }
    }

    /// <summary>298 幸运转轮：每次施放随机获得一种增益。</summary>
    internal sealed class FortuneWheelSystem : AbilitySystem
    {
        internal FortuneWheelSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            int roll = Random.Range(0, 3);
            string status = roll == 0 ? "rage" : (roll == 1 ? "shield" : "dodge");
            AbilityKit.SelfStatus(pCtx.Caster, status, 4f);
        }
    }

    /// <summary>036 壁虎断尾：召出替身牵制，自身获得短暂闪避。</summary>
    internal sealed class GeckoTailSystem : AbilitySystem
    {
        internal GeckoTailSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", Mathf.Max(3f, pCtx.Entry.Duration));
        }
    }

    /// <summary>069 巨力：以蛮力扩大冲击范围并进入狂暴。</summary>
    internal sealed class GiantStrengthSystem : AbilitySystem
    {
        internal GiantStrengthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
        }
    }

    /// <summary>134 分神：杂念拖长目标迟滞，自身获得短暂闪避。</summary>
    internal sealed class DistractionSystem : AbilitySystem
    {
        internal DistractionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, 2.5f, pCtx.Entry.StatusId, 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>200 加速：主观时间加快，闪避与狂暴同时拉长。</summary>
    internal sealed class HasteSystem : AbilitySystem
    {
        internal HasteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
        }
    }

    /// <summary>201 回息：倒回几息之前，按最大生命回复并短暂闪避。</summary>
    internal sealed class BreathReturnSystem : AbilitySystem
    {
        internal BreathReturnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }

    /// <summary>233 生长：留下催生力场，持续愈合范围内的单位。</summary>
    internal sealed class GrowthSystem : AbilitySystem
    {
        internal GrowthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
        }
    }

    /// <summary>299 厄运：标记目标；再次命中时霉运爆发并加重虚弱。</summary>
    internal sealed class MisfortuneSystem : AbilitySystem
    {
        internal MisfortuneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                pCtx.Entry.StatusId, 4f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, 2.5f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
        }
    }

    /// <summary>003 引雷针：连锁引雷，命中已标记目标时扩散雷击。</summary>
    internal sealed class LightningRodSystem : AbilitySystem
    {
        internal LightningRodSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
        }
    }

    /// <summary>004 霜降：降下寒霜领域，持续冻结范围内目标。</summary>
    internal sealed class FrostfallSystem : AbilitySystem
    {
        internal FrostfallSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>070 自愈：伤口自行收口，回复少量生命并留下护体。</summary>
    internal sealed class SelfMendSystem : AbilitySystem
    {
        internal SelfMendSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
        }
    }

    /// <summary>110 共鸣：布下共鸣场，周期震荡震慑场中目标。</summary>
    internal sealed class ResonanceSystem : AbilitySystem
    {
        internal ResonanceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
        }
    }

    /// <summary>166 短距闪现：瞬移脱离，落点余波伤敌并短暂闪避。</summary>
    internal sealed class BlinkSystem : AbilitySystem
    {
        internal BlinkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
        }
    }

    /// <summary>234 止血：按缺失生命封住伤口，凝血时自身动作迟缓。</summary>
    internal sealed class StaunchSystem : AbilitySystem
    {
        internal StaunchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.15f + missing * 0.2f));
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
        }
    }

    /// <summary>267 腐化：腐毒附着；命中已标记目标时向四周扩散。</summary>
    internal sealed class CorruptionSystem : AbilitySystem
    {
        internal CorruptionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 5f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.4f, "poisoned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.4f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
        }
    }

    /// <summary>300 预言：先立预言，应验时以未来之力重创并脱身。</summary>
    internal sealed class ProphecySystem : AbilitySystem
    {
        internal ProphecySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.35f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
        }
    }

    /// <summary>052 猫九命：九命护体，回血、护盾与闪避同时生效。</summary>
    internal sealed class CatNineLivesSystem : AbilitySystem
    {
        internal CatNineLivesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.25f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
        }
    }

    /// <summary>068 轻身：身体失重踏风而行，自身闪避并拖慢周围。</summary>
    internal sealed class LightBodySystem : AbilitySystem
    {
        internal LightBodySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2.5f);
        }
    }

    /// <summary>118 威压：气机外放，范围震慑并削韧。</summary>
    internal sealed class IntimidateSystem : AbilitySystem
    {
        internal IntimidateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.25f, 1.5f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
        }
    }

    /// <summary>135 定身：意志按住目标，冻结更久且自身也被反困。</summary>
    internal sealed class ImmobilizeSystem : AbilitySystem
    {
        internal ImmobilizeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "frozen", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
        }
    }

    /// <summary>173 囚笼：空间闭合为牢，周期震慑笼中目标。</summary>
    internal sealed class CageSystem : AbilitySystem
    {
        internal CageSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), "stunned", 1f);
        }
    }

    /// <summary>205 停秒：冻结一瞬，领域内时间停滞、自身脱身。</summary>
    internal sealed class TimeStopSystem : AbilitySystem
    {
        internal TimeStopSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            AbilityKit.SpawnField(pCtx,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f), "frozen", 1.2f);
        }
    }

    /// <summary>269 摄魄：吸取目标魂魄，伤敌同时回复自身。</summary>
    internal sealed class SoulDrainSystem : AbilitySystem
    {
        internal SoulDrainSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
        }
    }

    /// <summary>319 替死符：以符代死，按缺失生命回复并留下护盾。</summary>
    internal sealed class DeathWardSystem : AbilitySystem
    {
        internal DeathWardSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster,
                pCtx.Caster.getMaxHealth() * Mathf.Max(0.15f, missing * 0.5f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>013 熔岩：留下熔岩领域，持续灼烧并追加伤害。</summary>
    internal sealed class LavaFieldSystem : AbilitySystem
    {
        internal LavaFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>044 蜂群：蜂群盘踞不去，持续施毒并蜇咬。</summary>
    internal sealed class SwarmSystem : AbilitySystem
    {
        internal SwarmSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>091 裂地击：大地裂开，近处重击震慑、外围震荡拖慢。</summary>
    internal sealed class EarthSplitSystem : AbilitySystem
    {
        internal EarthSplitSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.4f, "slowness", 2.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.4f,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>176 投影：投出替身吸引攻击，自身借机闪避。</summary>
    internal sealed class ProjectionSystem : AbilitySystem
    {
        internal ProjectionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
        }
    }

    /// <summary>248 群体治愈：展开治愈领域，持续回复友方并附护盾。</summary>
    internal sealed class GroupHealSystem : AbilitySystem
    {
        internal GroupHealSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>285 亡者军团：召唤亡者列阵，持续削弱并侵蚀领域内目标。</summary>
    internal sealed class UndeadLegionSystem : AbilitySystem
    {
        internal UndeadLegionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>336 电磁脉冲：脉冲过载，范围瘫痪并拖慢，自身短暂护体。</summary>
    internal sealed class EmpSystem : AbilitySystem
    {
        internal EmpSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 1.5f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);
        }
    }

    /// <summary>394 因果律：先种因果，业报应验时定身并重创。</summary>
    internal sealed class CausalitySystem : AbilitySystem
    {
        internal CausalitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }
}
