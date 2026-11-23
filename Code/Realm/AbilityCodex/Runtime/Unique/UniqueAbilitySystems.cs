// ============================================================
// 文件: UniqueAbilitySystems.cs
// 职责: 首批 37 条高辨识度超能子系统及其注册入口。
// 说明: 与按系维护的 359 条同一标准：段位参与结算分支，三段带代价。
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

    /// <summary>001 余烬复燃：起手爆燃，余烬成场；三段自身也成火种。</summary>
    internal sealed class EmberKindleSystem : AbilitySystem
    {
        internal EmberKindleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.4f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f);
            AbilityKit.SpawnField(pCtx, Mathf.Max(1.8f, pCtx.Entry.Radius * 0.8f), 3f + pCtx.Stage * 0.5f, 0.9f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Max(1.5f, pCtx.Entry.Radius * 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.04f + pCtx.Stage * 0.02f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f);
        }
    }

    /// <summary>034 虎啸：一吼立威，再吼破胆；三段吼伤自身咽喉。</summary>
    internal sealed class TigerRoarSystem : AbilitySystem
    {
        internal TigerRoarSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f + pCtx.Stage * 0.3f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); return; }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }

    /// <summary>067 铁布衫：护体越硬关节越死，三段几乎挪不动。</summary>
    internal sealed class IronShirtSystem : AbilitySystem
    {
        internal IronShirtSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float duration = Mathf.Max(2f, pCtx.Entry.Duration) + pCtx.Stage;
            AbilityKit.SelfStatus(pCtx.Caster, "shield", duration);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f), "weakened", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f);
        }
    }

    /// <summary>199 缓速：拖慢的力场，三段连自己也陷在里面。</summary>
    internal sealed class SlowFieldSystem : AbilitySystem
    {
        internal SlowFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f + pCtx.Stage * 0.2f);
        }
    }

    /// <summary>232 愈伤：伤越重愈合越多，三段以自身虚弱换治疗。</summary>
    internal sealed class HealingTouchSystem : AbilitySystem
    {
        internal HealingTouchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.35f + missing * 0.65f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), amount * (0.8f + pCtx.Stage * 0.15f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(2f, pCtx.Entry.Duration));
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }

    /// <summary>298 幸运转轮：一次随机增益，三段赌运反噬。</summary>
    internal sealed class FortuneWheelSystem : AbilitySystem
    {
        internal FortuneWheelSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            int roll = Random.Range(0, 3);
            string status = roll == 0 ? "rage" : (roll == 1 ? "shield" : "dodge");
            AbilityKit.SelfStatus(pCtx.Caster, status, 3f + pCtx.Stage);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }

    /// <summary>036 壁虎断尾：断尾求生，三段连本体也虚弱。</summary>
    internal sealed class GeckoTailSystem : AbilitySystem
    {
        internal GeckoTailSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            if (pCtx.Stage >= 2) AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), 2.5f, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>069 巨力：范围随蛮力扩大，三段关节承受不住。</summary>
    internal sealed class GiantStrengthSystem : AbilitySystem
    {
        internal GiantStrengthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.3f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }

    /// <summary>134 分神：杂念迟滞目标，三段自身也被杂念拖住。</summary>
    internal sealed class DistractionSystem : AbilitySystem
    {
        internal DistractionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, 2.5f + pCtx.Stage * 0.5f, "slowness", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, 2.5f, "stunned", 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }

    /// <summary>200 加速：主观时间加快，三段透支后加倍迟钝。</summary>
    internal sealed class HasteSystem : AbilitySystem
    {
        internal HasteSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f);
        }
    }

    /// <summary>201 回息：倒回几息，三段回息后身体僵冷。</summary>
    internal sealed class BreathReturnSystem : AbilitySystem
    {
        internal BreathReturnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }

    /// <summary>233 生长：催生力场持续愈合，三段催生透支自身。</summary>
    internal sealed class GrowthSystem : AbilitySystem
    {
        internal GrowthSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.06f + pCtx.Stage * 0.02f));
        }
    }

    /// <summary>299 厄运：先标后爆，三段霉运也缠上自己。</summary>
    internal sealed class MisfortuneSystem : AbilitySystem
    {
        internal MisfortuneSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); return; }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.25f + pCtx.Stage * 0.08f));
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }

    /// <summary>003 引雷针：标记引雷，三段自身也被雷击。</summary>
    internal sealed class LightningRodSystem : AbilitySystem
    {
        internal LightningRodSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 8f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); return; }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }
    }

    /// <summary>004 霜降：寒霜领域持续冻结，三段自身也结霜。</summary>
    internal sealed class FrostfallSystem : AbilitySystem
    {
        internal FrostfallSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 3.5f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>070 自愈：伤口收口并护体，三段自愈耗尽气力。</summary>
    internal sealed class SelfMendSystem : AbilitySystem
    {
        internal SelfMendSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.1f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }

    /// <summary>110 共鸣：共鸣场周期震慑，三段震荡伤及自身。</summary>
    internal sealed class ResonanceSystem : AbilitySystem
    {
        internal ResonanceSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 3f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }

    /// <summary>166 短距闪现：瞬移脱离，三段落点余波震伤自身。</summary>
    internal sealed class BlinkSystem : AbilitySystem
    {
        internal BlinkSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 2) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }

    /// <summary>234 止血：按缺失生命凝血，三段凝血后行动迟缓。</summary>
    internal sealed class StaunchSystem : AbilitySystem
    {
        internal StaunchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.2f) * (1f + pCtx.Stage * 0.1f));
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f);
        }
    }

    /// <summary>267 腐化：腐毒附着，再命中则扩散；三段自身染毒。</summary>
    internal sealed class CorruptionSystem : AbilitySystem
    {
        internal CorruptionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 5f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); return; }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.4f, "poisoned", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.4f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }

    /// <summary>300 预言：先立预言，应验时重创脱身；三段预言反噬。</summary>
    internal sealed class ProphecySystem : AbilitySystem
    {
        internal ProphecySystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f); return; }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.3f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }

    /// <summary>052 猫九命：回血、护盾、闪避齐上；三段九命将尽。</summary>
    internal sealed class CatNineLivesSystem : AbilitySystem
    {
        internal CatNineLivesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.18f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }

    /// <summary>068 轻身：失重踏风，自身闪避并拖慢周围；三段难落回地面。</summary>
    internal sealed class LightBodySystem : AbilitySystem
    {
        internal LightBodySystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f);
            if (pCtx.Stage >= 2) AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), 2.5f, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f);
        }
    }

    /// <summary>118 威压：气机外放震慑削韧，三段气势反伤自身。</summary>
    internal sealed class IntimidateSystem : AbilitySystem
    {
        internal IntimidateSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.1f), 1.5f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }

    /// <summary>135 定身：意志按住目标，自身也被反困，三段反困更久。</summary>
    internal sealed class ImmobilizeSystem : AbilitySystem
    {
        internal ImmobilizeSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "frozen", 3f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
            if (pCtx.Stage >= 2) AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f), "stunned", 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
    }

    /// <summary>173 囚笼：空间闭合成牢，三段施法者也被关在外面。</summary>
    internal sealed class CageSystem : AbilitySystem
    {
        internal CageSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), "stunned", 1.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.025f);
        }
    }

    /// <summary>205 停秒：冻结一瞬脱身，领域内时间停滞；三段自身也失时。</summary>
    internal sealed class TimeStopSystem : AbilitySystem
    {
        internal TimeStopSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.4f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.02f);
        }
    }

    /// <summary>269 摄魄：伤敌回己，三段阴气入体。</summary>
    internal sealed class SoulDrainSystem : AbilitySystem
    {
        internal SoulDrainSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.04f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + pCtx.Stage * 0.02f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f);
        }
    }

    /// <summary>319 替死符：以符代死，三段符纸烧尽反噬。</summary>
    internal sealed class DeathWardSystem : AbilitySystem
    {
        internal DeathWardSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * Mathf.Max(0.12f, missing * 0.45f) * (1f + pCtx.Stage * 0.1f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }
    }

    /// <summary>013 熔岩：熔岩领域持续灼烧，三段自身也站在岩浆里。</summary>
    internal sealed class LavaFieldSystem : AbilitySystem
    {
        internal LavaFieldSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), "burning", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "burning", 6f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.2f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>044 蜂群：蜂群盘踞施毒，三段蜂毒也进了自己血里。</summary>
    internal sealed class SwarmSystem : AbilitySystem
    {
        internal SwarmSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), "poisoned", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.2f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>091 裂地击：近处重击、外围震荡，三段裂缝反噬施法者。</summary>
    internal sealed class EarthSplitSystem : AbilitySystem
    {
        internal EarthSplitSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 1.4f, "slowness", 2.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
    }

    /// <summary>176 投影：替身吸引攻击，三段本体也因分神而虚。</summary>
    internal sealed class ProjectionSystem : AbilitySystem
    {
        internal ProjectionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (pCtx.Stage >= 2) AbilityKit.SpawnField(pCtx, radius, 2.5f, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }

    /// <summary>248 群体治愈：治愈领域持续回血，三段以自身虚弱供养。</summary>
    internal sealed class GroupHealSystem : AbilitySystem
    {
        internal GroupHealSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.05f + pCtx.Stage * 0.02f));
        }
    }

    /// <summary>285 亡者军团：亡者列阵持续侵蚀，三段自身也被死气拖住。</summary>
    internal sealed class UndeadLegionSystem : AbilitySystem
    {
        internal UndeadLegionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f), 4f + pCtx.Stage, 1f);
            Code.Realm.Prototype.SummonEngine.TrySummon(pCtx.Caster, pCtx.Target, pCtx.Entry, pCtx.Stage, pCtx.Center); // 骨兵随从列阵
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }
        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            if (pCtx.Stage >= 2) AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>336 电磁脉冲：范围瘫痪并拖慢，三段自身线路也烧了。</summary>
    internal sealed class EmpSystem : AbilitySystem
    {
        internal EmpSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.25f + pCtx.Stage * 0.08f), 1.5f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
    }

    /// <summary>394 因果律：先种因果，业报应验时定身重创；三段业力反噬。</summary>
    internal sealed class CausalitySystem : AbilitySystem
    {
        internal CausalitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            if (!marked) { AbilityKit.Mark(pCtx, pCtx.Target); AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); return; }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.06f));
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
