// ============================================================
// 文件: UniqueSystems.Element.cs
// 职责: Element 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       元素语义（火/毒/冰/雷/土/风）决定状态与结算形态。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsElement
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_002", pEntry => new S002System(pEntry));
            AbilitySystemRegistry.Override("sprite_005", pEntry => new S005System(pEntry));
            AbilitySystemRegistry.Override("sprite_006", pEntry => new S006System(pEntry));
            AbilitySystemRegistry.Override("sprite_007", pEntry => new S007System(pEntry));
            AbilitySystemRegistry.Override("sprite_008", pEntry => new S008System(pEntry));
            AbilitySystemRegistry.Override("sprite_009", pEntry => new S009System(pEntry));
            AbilitySystemRegistry.Override("sprite_010", pEntry => new S010System(pEntry));
            AbilitySystemRegistry.Override("sprite_011", pEntry => new S011System(pEntry));
            AbilitySystemRegistry.Override("sprite_012", pEntry => new S012System(pEntry));
            AbilitySystemRegistry.Override("sprite_014", pEntry => new S014System(pEntry));
            AbilitySystemRegistry.Override("sprite_015", pEntry => new S015System(pEntry));
            AbilitySystemRegistry.Override("sprite_016", pEntry => new S016System(pEntry));
            AbilitySystemRegistry.Override("sprite_017", pEntry => new S017System(pEntry));
            AbilitySystemRegistry.Override("sprite_018", pEntry => new S018System(pEntry));
            AbilitySystemRegistry.Override("sprite_019", pEntry => new S019System(pEntry));
            AbilitySystemRegistry.Override("sprite_020", pEntry => new S020System(pEntry));
            AbilitySystemRegistry.Override("sprite_021", pEntry => new S021System(pEntry));
            AbilitySystemRegistry.Override("sprite_022", pEntry => new S022System(pEntry));
            AbilitySystemRegistry.Override("sprite_023", pEntry => new S023System(pEntry));
            AbilitySystemRegistry.Override("sprite_024", pEntry => new S024System(pEntry));
            AbilitySystemRegistry.Override("sprite_025", pEntry => new S025System(pEntry));
            AbilitySystemRegistry.Override("sprite_026", pEntry => new S026System(pEntry));
            AbilitySystemRegistry.Override("sprite_027", pEntry => new S027System(pEntry));
            AbilitySystemRegistry.Override("sprite_028", pEntry => new S028System(pEntry));
            AbilitySystemRegistry.Override("sprite_029", pEntry => new S029System(pEntry));
            AbilitySystemRegistry.Override("sprite_030", pEntry => new S030System(pEntry));
            AbilitySystemRegistry.Override("sprite_031", pEntry => new S031System(pEntry));
            AbilitySystemRegistry.Override("sprite_032", pEntry => new S032System(pEntry));
            AbilitySystemRegistry.Override("sprite_033", pEntry => new S033System(pEntry));
        }
    }

    /// <summary>002 潮汐牵引：牵引视线内的液体改向，水位守恒——一处涨起必有一处落下。</summary>
    internal sealed class S002System : AbilitySystem
    {
        internal S002System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 0.9f); // 潮位立起，回拉才见效
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.6f + pCtx.Stage * 0.5f); // 借潮势滑步
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 体液随潮枯涨，满月浮肿
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.05f), 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f); // 回拉的水势
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.6f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>005 静水镜：水面静如镜，镜中映出的不是现在而是此地的过去。</summary>
    internal sealed class S005System : AbilitySystem
    {
        internal S005System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            AbilityKit.Mark(pCtx, pCtx.Target); // 镜面记下这一刻，留待回溯
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 映出旧影，稳住心神
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 6f), "slowness", 3f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 今生与前世难辨
            }
        }
    }

    /// <summary>006 风化：把岁月压缩进一片区域，钢铁生锈、岩石粉化。</summary>
    internal sealed class S006System : AbilitySystem
    {
        internal S006System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 数十年朽坏压于一瞬
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 岁月反噬，皮肉悄悄衰老
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.04f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 风化剥蚀
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.4f);
        }
    }

    /// <summary>007 磁极：操控铁磁之物朝一个点汇聚，自身同步带上同极磁性。</summary>
    internal sealed class S007System : AbilitySystem
    {
        internal S007System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float tight = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, tight, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.05f)); // 铁流朝宗
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f), "stunned", 1.4f + pCtx.Stage * 0.6f);
            if (pCtx.Stage >= 2)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 目标被磁化
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, tight * 1.4f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            }
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身磁性紊乱，铁质流失
        }
    }

    /// <summary>008 熔炉之心：温度与情绪挂钩，越愤怒炉温越高，直至双掌化炉。</summary>
    internal sealed class S008System : AbilitySystem
    {
        internal S008System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3f + missing * 3f + pCtx.Stage, 2f, 9f));
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.3f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 心火外溢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 4f); // 理智被怒火烧尽
        }
    }

    /// <summary>009 风之回廊：制造固定路径的定向风道，风一旦成型必须走完全程。</summary>
    internal sealed class S009System : AbilitySystem
    {
        internal S009System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f + pCtx.Stage * 0.5f); // 行于风道身轻
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 风也剪削他的生机
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 逆行被割
        }
    }

    /// <summary>010 地脉：唤醒脚下的地脉隆起成墙，站在脉上者得大地庇护。</summary>
    internal sealed class S010System : AbilitySystem
    {
        internal S010System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f); // 与地脉共振过深，如石般僵硬
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f); // 站在脉上，大地持续供护
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f); // 沟壑交错困敌
        }
    }

    /// <summary>011 沸点：液体一触即沸，蒸发的热量再爆开一圈。</summary>
    internal sealed class S011System : AbilitySystem
    {
        internal S011System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.26f + pCtx.Stage * 0.04f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.5f, 1.2f, 9f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f); // 蒸汽外爆
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 3f); // 体内之水也欲沸腾
        }
    }

    /// <summary>012 流沙：地面暂时失去支撑力，像流体般吞噬陷入者，越挣越沉。</summary>
    internal sealed class S012System : AbilitySystem
    {
        internal S012System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 陷得越深力气流失越快
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f); // 脚下再无实地
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 越挣越沉
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 1.2f); // 沙海没顶
        }
    }

    /// <summary>014 冰凌：从空气中凝出冰锥射出，凝得越锋利越耗施法者体温。</summary>
    internal sealed class S014System : AbilitySystem
    {
        internal S014System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 1.2f, 5f);
            AbilityKit.Mark(pCtx, pCtx.Target); // 冰锥只认准一点
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.3f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.5f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f); // 碎冰四溅
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 2f); // 体温逼近冰点
        }
    }

    /// <summary>015 瘴气：从自身呼出缓慢扩散的毒雾，吸入者逐渐虚弱，雾随呼吸扩张。</summary>
    internal sealed class S015System : AbilitySystem
    {
        internal S015System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1.1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 7f); // 自身的肺先被蚀坏
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.08f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 毒雾蚀身
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 1.6f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.4f); // 成片虚弱
        }
    }

    /// <summary>016 盐蚀：析出空气中的盐分结晶，令金属脆化、伤口剧痛，蚀下的生机反哺自身。</summary>
    internal sealed class S016System : AbilitySystem
    {
        internal S016System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.13f + pCtx.Stage * 0.03f));
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 盐晶附着，持续崩解
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身组织也被盐蚀，伤口难愈
        }
    }

    /// <summary>017 霜花：在目标脚下绽放一朵冰花，花盛开时冻结其下的一切。</summary>
    internal sealed class S017System : AbilitySystem
    {
        internal S017System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 热情随霜花凋零，喜恶渐失
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 9f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 冰瓣割裂
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.2f); // 花开花谢间冻结
        }
    }

    /// <summary>018 硫焰：点燃带硫的黄焰，灼烧同时令伤口久久不能收口。</summary>
    internal sealed class S018System : AbilitySystem
    {
        internal S018System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.4f, 1.2f, 9f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f); // 焦土外扩
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f); // 血肉被自身火毒侵蚀
        }
    }

    /// <summary>019 虹吸：在两点之间架起压力差，把一侧的生命抽向另一侧。</summary>
    internal sealed class S019System : AbilitySystem
    {
        internal S019System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.12f + pCtx.Stage * 0.03f));
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f); // 抽到另一侧
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f * pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 压力差两端被连起
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 心神被逆流冲刷
        }
    }

    /// <summary>020 静爆：先埋下一声无声之爆，应验时把一圈人掀翻。</summary>
    internal sealed class S020System : AbilitySystem
    {
        internal S020System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 无声的引信
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius * 0.8f, "slowness", 2f);
                return;
            }
            float wide = Mathf.Clamp(radius * (1.1f + pCtx.Stage * 0.1f), 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, wide, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "stunned", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, wide, "weakened", 2.5f); // 冲击震散气力
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1f); // 听觉被夺，世界归于静默
        }
    }

    /// <summary>021 沸血：让血液短暂沸腾换取速度与力，伤得越重烧得越旺；三段肉身化作人形烈焰，临时变身原版火元素。</summary>
    internal sealed class S021System : AbilitySystem
    {
        // 三段变身借用的原版火元素单位
        private const string MorphAssetFireElemental = "fire_elemental";

        internal S021System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3.5f + missing * 2.5f + pCtx.Stage, 2f, 9f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 血气外溢
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f); // 生命随燃烧流逝
                // 肉身化作人形烈焰：临时变身火元素，持续场到期后还原原种族
                float morphDuration = Mathf.Max(pCtx.Entry.Duration, 3f) + pCtx.Stage;
                if (Code.Realm.Prototype.TemporaryMorph.Morph(pCtx.Caster, MorphAssetFireElemental))
                    AbilityKit.SpawnField(pCtx, pCtx.Entry.Radius, morphDuration, 1f);
            }
        }

        internal override void OnExpire(AbilityCastContext pCtx)
        {
            Code.Realm.Prototype.TemporaryMorph.Revert(pCtx.Caster);
        }
    }

    /// <summary>022 雾隐：融入一层随呼吸起伏的薄雾，可从雾隙中窥敌。</summary>
    internal sealed class S022System : AbilitySystem
    {
        internal S022System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", Mathf.Max(3f, pCtx.Entry.Duration) + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.95f, 1.2f, 8f), "slowness", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 从雾隙里看清敌人
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 形体涣散，难以聚回人形
        }
    }

    /// <summary>023 霜噬：以自身血液为引，在敌人身上结出不断蔓延的冻伤。</summary>
    internal sealed class S023System : AbilitySystem
    {
        internal S023System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 2.5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 冻伤顺着血脉蔓延
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f); // 自身血液也带寒，畏冷如畏死
        }
    }

    /// <summary>024 风刃：把气流压成薄刃斩出，越锋利需要的空气越洁净。</summary>
    internal sealed class S024System : AbilitySystem
    {
        internal S024System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float blade = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, blade, "stunned", 1.2f + pCtx.Stage * 0.4f); // 刃过而人未觉
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, blade, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f), "slowness", 2.5f); // 刃后稀薄真空
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 空气被抽干，几近窒息
        }
    }

    /// <summary>025 浊流：搅浑水流与视野，令依赖视线与净水的敌人陷入混乱。</summary>
    internal sealed class S025System : AbilitySystem
    {
        internal S025System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.06f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 0.9f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 眼中再无清浊
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 浊浪拍打
        }
    }

    /// <summary>026 引燃：隔空点燃目标身上已有的火种，以彼之火还施彼身。</summary>
    internal sealed class S026System : AbilitySystem
    {
        internal S026System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool kindled = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 7f);
            if (!kindled)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 先找到可点的火种
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 2f + pCtx.Stage);
                return;
            }
            if (pCtx.Stage >= 2) // 火势借风蔓延，先把邻火点亮
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.6f, 1.2f, 9f), "burning", 2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 5f); // 自身沦为火的宿主
        }
    }

    /// <summary>027 雷狱：在指定区域布下雷网，入内者被反复电击，网眼随时间收紧。</summary>
    internal sealed class S027System : AbilitySystem
    {
        internal S027System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f + pCtx.Stage, 0.8f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 神经被雷烙印，时常痉挛
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.2f); // 网眼收紧
        }
    }

    /// <summary>028 焚风：引出一股高温干风，风过之处水分被抽干、万物焦枯。</summary>
    internal sealed class S028System : AbilitySystem
    {
        internal S028System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 4f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.11f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 水分被抽干，行动滞涩
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.3f, 1.2f, 9f), "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身水分被蒸干，形同枯槁
        }
    }

    /// <summary>029 玄冰：铺开一层温度极低、近乎透明的薄冰，血脉在无形中冻结。</summary>
    internal sealed class S029System : AbilitySystem
    {
        internal S029System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.05f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.5f); // 外表无伤而内里已僵
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 6f); // 血液凝滞，心跳渐缓
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>030 熔天：把高空云层化作坠落的火雨，铺天盖地覆盖大片战场。</summary>
    internal sealed class S030System : AbilitySystem
    {
        internal S030System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 首轮火雨坠地
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 遍地焦土，步履维艰
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 天火灼伤双眼，从此畏光
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 1.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>031 寂灭寒潮：让一片区域的温度逼近绝对零度，分子与行动一并停滞。</summary>
    internal sealed class S031System : AbilitySystem
    {
        internal S031System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "frozen", 3f); // 代谢几近停止，形如假死
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f); // 万物冻止
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "frozen", 1.1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>032 雷劫：引天雷连续轰击一处，雷数与施法者的决绝程度成正比。</summary>
    internal sealed class S032System : AbilitySystem
    {
        internal S032System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 6f);
            for (int i = 0; i < pCtx.Stage; i++) // 一劫强过一劫
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + i * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.8f, 1.2f, 9f), "weakened", 3f); // 余波震散
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 雷停人忘
        }
    }

    /// <summary>033 万象归尘：让区域内所有物质加速崩解为尘，结构越复杂崩得越快。</summary>
    internal sealed class S033System : AbilitySystem
    {
        internal S033System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.1f + pCtx.Stage * 0.05f), 1.2f, 9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slow", 3f); // 结构崩解，举步维艰
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 崩散之力反哺
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自身存在开始松散，指尖化灰
        }
    }
}
