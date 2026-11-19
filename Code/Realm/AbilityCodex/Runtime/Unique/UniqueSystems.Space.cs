// ============================================================
// 文件: UniqueSystems.Space.cs
// 职责: Space 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 逐条手写机制，位移/护盾/牢笼/刃击/领域各有独立参数与节奏。
// ============================================================

using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal static class UniqueSystemsSpace
    {
        internal static void Register()
        {
            AbilitySystemRegistry.Override("sprite_167", pEntry => new S167System(pEntry));
            AbilitySystemRegistry.Override("sprite_168", pEntry => new S168System(pEntry));
            AbilitySystemRegistry.Override("sprite_169", pEntry => new S169System(pEntry));
            AbilitySystemRegistry.Override("sprite_170", pEntry => new S170System(pEntry));
            AbilitySystemRegistry.Override("sprite_171", pEntry => new S171System(pEntry));
            AbilitySystemRegistry.Override("sprite_172", pEntry => new S172System(pEntry));
            AbilitySystemRegistry.Override("sprite_174", pEntry => new S174System(pEntry));
            AbilitySystemRegistry.Override("sprite_175", pEntry => new S175System(pEntry));
            AbilitySystemRegistry.Override("sprite_177", pEntry => new S177System(pEntry));
            AbilitySystemRegistry.Override("sprite_178", pEntry => new S178System(pEntry));
            AbilitySystemRegistry.Override("sprite_179", pEntry => new S179System(pEntry));
            AbilitySystemRegistry.Override("sprite_180", pEntry => new S180System(pEntry));
            AbilitySystemRegistry.Override("sprite_181", pEntry => new S181System(pEntry));
            AbilitySystemRegistry.Override("sprite_182", pEntry => new S182System(pEntry));
            AbilitySystemRegistry.Override("sprite_183", pEntry => new S183System(pEntry));
            AbilitySystemRegistry.Override("sprite_184", pEntry => new S184System(pEntry));
            AbilitySystemRegistry.Override("sprite_185", pEntry => new S185System(pEntry));
            AbilitySystemRegistry.Override("sprite_186", pEntry => new S186System(pEntry));
            AbilitySystemRegistry.Override("sprite_187", pEntry => new S187System(pEntry));
            AbilitySystemRegistry.Override("sprite_188", pEntry => new S188System(pEntry));
            AbilitySystemRegistry.Override("sprite_189", pEntry => new S189System(pEntry));
            AbilitySystemRegistry.Override("sprite_190", pEntry => new S190System(pEntry));
            AbilitySystemRegistry.Override("sprite_191", pEntry => new S191System(pEntry));
            AbilitySystemRegistry.Override("sprite_192", pEntry => new S192System(pEntry));
            AbilitySystemRegistry.Override("sprite_193", pEntry => new S193System(pEntry));
            AbilitySystemRegistry.Override("sprite_194", pEntry => new S194System(pEntry));
            AbilitySystemRegistry.Override("sprite_195", pEntry => new S195System(pEntry));
            AbilitySystemRegistry.Override("sprite_196", pEntry => new S196System(pEntry));
            AbilitySystemRegistry.Override("sprite_197", pEntry => new S197System(pEntry));
            AbilitySystemRegistry.Override("sprite_198", pEntry => new S198System(pEntry));
        }
    }

    /// <summary>167 缩地：一步缩地，踏痕处空间未复，余波拖滞追兵。</summary>
    internal sealed class S167System : AbilitySystem
    {
        internal S167System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f), 2.5f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>168 隔空取物：先隔空锁定，再度摄拿时重物砸落并拖慢。</summary>
    internal sealed class S168System : AbilitySystem
    {
        internal S168System(AbilityCodexEntry pEntry) : base(pEntry) { }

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
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
        }
    }

    /// <summary>169 穿墙：化实体为虚影，穿行处墙隙余震拖慢并蹭伤。</summary>
    internal sealed class S169System : AbilitySystem
    {
        internal S169System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f), 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>170 障壁：立起无形力场，护体不散，近身者被壁压滞。</summary>
    internal sealed class S170System : AbilitySystem
    {
        internal S170System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }

    /// <summary>171 空间折叠：把一小片空间折起，落入者被困其中。</summary>
    internal sealed class S171System : AbilitySystem
    {
        internal S171System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>172 瞬步：一步踏空，掠过之处只留一线刀风。</summary>
    internal sealed class S172System : AbilitySystem
    {
        internal S172System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1f, 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
        }
    }

    /// <summary>174 位置交换：先与目标换位，二次换位时错乱敌方阵脚。</summary>
    internal sealed class S174System : AbilitySystem
    {
        internal S174System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.6f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
        }
    }

    /// <summary>175 夹层：藏身空间夹层，外界难触及，出层时蓄势爆发。</summary>
    internal sealed class S175System : AbilitySystem
    {
        internal S175System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f);
        }
    }

    /// <summary>177 空间刃：薄刃切空，斩击收束于窄域但破甲极重。</summary>
    internal sealed class S177System : AbilitySystem
    {
        internal S177System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1f, 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.45f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
        }
    }

    /// <summary>178 质点：压缩成一个点，极难被击中，代价是行动凝滞。</summary>
    internal sealed class S178System : AbilitySystem
    {
        internal S178System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f);
        }
    }

    /// <summary>179 定向门：两点间开门，友军穿行得愈，敌军被门压拖。</summary>
    internal sealed class S179System : AbilitySystem
    {
        internal S179System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>180 错位：先留错位印记，再引爆时令肢体扭曲、虚弱难支。</summary>
    internal sealed class S180System : AbilitySystem
    {
        internal S180System(AbilityCodexEntry pEntry) : base(pEntry) { }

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
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.25f);
        }
    }

    /// <summary>181 领域展开：展开专属空间，域内占尽优势，气势不落。</summary>
    internal sealed class S181System : AbilitySystem
    {
        internal S181System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f), 6f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>182 次元壁：隔绝次元的屏障，持久护体并把来敌压在外侧。</summary>
    internal sealed class S182System : AbilitySystem
    {
        internal S182System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), 5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1.2f);
        }
    }

    /// <summary>183 空间跃迁：跨空直达，落点撕开一圈冲击，令近敌眩晕。</summary>
    internal sealed class S183System : AbilitySystem
    {
        internal S183System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
        }
    }

    /// <summary>184 放逐：先在目标身上落印，再见印时将其逐入虚空。</summary>
    internal sealed class S184System : AbilitySystem
    {
        internal S184System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
        }
    }

    /// <summary>185 镜面空间：镜界翻转，内中敌我错位，判断随之崩坏。</summary>
    internal sealed class S185System : AbilitySystem
    {
        internal S185System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4.5f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>186 重力井：空间凹陷成井，万物被拽向井心，步履沉重。</summary>
    internal sealed class S186System : AbilitySystem
    {
        internal S186System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 5f, 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
        }
    }

    /// <summary>187 狭间：空间压至极窄，夹在其中者动弹不得、骨裂作响。</summary>
    internal sealed class S187System : AbilitySystem
    {
        internal S187System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 5.5f), 4f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 5.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }

    /// <summary>188 双身：分出一个实体分身合击，本体借势狂化并滑身避让。</summary>
    internal sealed class S188System : AbilitySystem
    {
        internal S188System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
        }
    }

    /// <summary>189 空间切割：撕开一道裂缝，窄域吞噬一切，并留下余裂。</summary>
    internal sealed class S189System : AbilitySystem
    {
        internal S189System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1f, 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.5f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 0.9f, 3.5f), 2.5f, 0.7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 0.9f, 3.5f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>190 坐标钉：钉下坐标先做定位，回钉时锁死目标并回补自身。</summary>
    internal sealed class S190System : AbilitySystem
    {
        internal S190System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            base.OnCast(pCtx);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.06f);
        }
    }

    /// <summary>191 归位：折返旧标记，归途中身形虚化并稳住伤势。</summary>
    internal sealed class S191System : AbilitySystem
    {
        internal S191System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f), "slowness", 2.6f);
        }
    }

    /// <summary>192 空间囚徒：封进不断收紧的空间盒，久困难脱。</summary>
    internal sealed class S192System : AbilitySystem
    {
        internal S192System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f), 6f, 0.9f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
        }
    }

    /// <summary>193 大挪移：整片战场乾坤挪移，敌阵错乱、立足不稳。</summary>
    internal sealed class S193System : AbilitySystem
    {
        internal S193System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f);
            AbilityKit.SpawnField(pCtx, radius, 3f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>194 绝对防御：身周结成绝对封闭的空间球，万法难侵。</summary>
    internal sealed class S194System : AbilitySystem
    {
        internal S194System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 9f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 6f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }

    /// <summary>195 虚位：令来击尽数落空，代价是自身出手也常打偏。</summary>
    internal sealed class S195System : AbilitySystem
    {
        internal S195System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 8f);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
        }
    }

    /// <summary>196 界门：两处之间界门洞开，可反复穿行，友军借门疗息。</summary>
    internal sealed class S196System : AbilitySystem
    {
        internal S196System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 7f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
        }
    }

    /// <summary>197 宇宙泡：自成微型世界，把敌人隔绝其中，泡壁护住自身。</summary>
    internal sealed class S197System : AbilitySystem
    {
        internal S197System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f), 5f, 0.8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
        }
    }

    /// <summary>198 天地逆转：乾坤倒转，天地一反，域中之敌眩晕失据。</summary>
    internal sealed class S198System : AbilitySystem
    {
        internal S198System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 0.8f, 1f, 6f), "stunned", 2.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }
}
