// ============================================================
// 文件: UniqueSystems.Space.cs
// 职责: Space 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 每条按名称、被动、机制基因与三段描述单独设计；
//       位移走闪避，牢笼走禁锢，裂隙走切割，代价回落到自身。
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

    /// <summary>167 缩地：被动步履轻快、衣角无风；以风为源缩短两点距离，踏痕自成一域拖滞追兵。</summary>
    internal sealed class S167System : AbilitySystem
    {
        internal S167System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            AbilityKit.SpawnField(pCtx, radius, 2.5f + pCtx.Stage * 0.5f, 1f); // 未复原的空间褶皱
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 丈地缩为寸，追兵先陷褶皱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 空间压缩反噬骨缝
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1f, 4.5f), "slowness", 1f);
        }
    }

    /// <summary>168 隔空取物：被动周身寸许错位；先落坐标印，再摄拿时以附着之势砸落重物并压住脚程。</summary>
    internal sealed class S168System : AbilitySystem
    {
        internal S168System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：只完成隔空定位
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 重物亦可攫取，砸得更沉
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 精神力透支，目眩神迷
        }
    }

    /// <summary>169 穿墙：被动直觉灵敏；化实体为虚影穿过固体，墙隙余震磨伤贴身之敌。</summary>
    internal sealed class S169System : AbilitySystem
    {
        internal S169System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            AbilityKit.SpawnField(pCtx, radius, 3f, 1f); // 墙体内残留的虚化夹层
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.8f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 无物可阻，墙体崩口
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 实体难固，形同虚影
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 墙隙碎屑磨伤
        }
    }

    /// <summary>170 障壁：被动诸邪近身稍缓；立起无形力场壁护体，壁面把来敌压滞在外。</summary>
    internal sealed class S170System : AbilitySystem
    {
        internal S170System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage * 0.5f, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 壁愈厚，气机回流
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 困在壁内，难以出击
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f); // 壁体自持
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }

    /// <summary>171 空间折叠：被动步履轻快；把一小片空间折起成域，落入者被困其中，越收越紧。</summary>
    internal sealed class S171System : AbilitySystem
    {
        internal S171System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f + pCtx.Stage, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 折叠层彼此错位
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f); // 自己也险些被折入
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f);
        }
    }

    /// <summary>172 瞬步：被动似被星光映过；每一步跨过一小段空间，掠过处只留一线刀风。</summary>
    internal sealed class S172System : AbilitySystem
    {
        internal S172System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1f, 4.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.4f + pCtx.Stage * 0.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f); // 被跳过的空间滞后
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 百步一瞬，第二段踏空再斩
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f); // 脚下再无实地，平衡全失
        }
    }

    /// <summary>174 位置交换：被动步履轻快；先与目标互印，二次换位时错开敌阵并借势滑身。</summary>
    internal sealed class S174System : AbilitySystem
    {
        internal S174System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：只留下换位坐标
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            // v0.59.41：二段才真正换位——此前只挂了减速，"交换"从来没有发生过。
            // 换位失败（目标死亡/落点全是水）时保持原样，不影响下面的余波结算。
            try { AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry)); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S174] swap " + ex.Message); }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 可换多人，阵脚大乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 常被换到险境
        }
    }

    /// <summary>175 夹层：被动直觉灵敏；藏身空间夹层，外界碰不到，出层时蓄势而发。</summary>
    internal sealed class S175System : AbilitySystem
    {
        internal S175System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f); // 出层前的一次蓄势
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 在夹层中喘息
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 独立于世，难以重回现实
        }
    }

    /// <summary>177 空间刃：被动步履轻快；把空间切成薄刃，窄域内无视护甲地斩落。</summary>
    internal sealed class S177System : AbilitySystem
    {
        internal S177System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1f, 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.42f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f); // 一刀裂空，护甲形同虚设
            if (pCtx.Stage >= 3)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 斩开天地，断其动作
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 刃也割伤自身神魂
            }
        }
    }

    /// <summary>178 质点：被动似被星光映过；把自身压缩成一点，极难被命中，代价是行动凝滞。</summary>
    internal sealed class S178System : AbilitySystem
    {
        internal S178System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 6f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f); // 点外裹一层压缩壳
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 3f); // 藏于无形，但起身极慢
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 压缩过度，难以复原
        }
    }

    /// <summary>179 定向门：被动步履轻快；两点之间开一扇稳定门，己方穿行，敌方在门口拥堵。</summary>
    internal sealed class S179System : AbilitySystem
    {
        internal S179System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f); // 门体与门前空间
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 敌方挤在门口，脚步发滞
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 门后空间不稳，自身也受影响
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f); // 借门疗息
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
        }
    }

    /// <summary>180 错位：被动步履轻快；先落错位印，再引爆时把肢体错开，动作随之扭曲失效。</summary>
    internal sealed class S180System : AbilitySystem
    {
        internal S180System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：落印定位
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                return;
            }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.22f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 四肢错位，步幅散乱
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身形骸也在错位
        }
    }

    /// <summary>181 领域展开：被动步履轻快；展开专属空间，域内我为主，领域收缩时元气反噬。</summary>
    internal sealed class S181System : AbilitySystem
    {
        internal S181System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SpawnField(pCtx, radius, 6f, 1f, true); // 领域展开：存活期内挂领域视觉盘面
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 域内一切被己方节奏拖住
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 域内为王，收缩时元气大伤
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 1f); // 域内气势持续
        }
    }

    /// <summary>182 次元壁：被动诸邪近身稍缓；立起次元屏障，持久护体，把来敌压在外侧。</summary>
    internal sealed class S182System : AbilitySystem
    {
        internal S182System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 壁内气机自洽
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 与世隔绝，听不见外界
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 7f), "slowness", 1.2f); // 贴在壁外的来敌寸步难行
        }
    }

    /// <summary>183 空间跃迁：被动周身错位；瞬间传送到远处，落点撕开一圈冲击并甩开追兵。</summary>
    internal sealed class S183System : AbilitySystem
    {
        internal S183System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 落点冲击震住近敌
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 转瞬即至，原地空间滞后
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 跃迁迷失方向，易错投险地
        }
    }

    /// <summary>184 放逐：被动直觉灵敏；先落印，再见印时把目标逐入虚空夹层。</summary>
    internal sealed class S184System : AbilitySystem
    {
        internal S184System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：只留下放逐坐标
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 6f + pCtx.Stage); // 逐入虚空，短暂消失
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 被逐出时的空间拖拽
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 放逐之力反噬，流落虚空
        }
    }

    /// <summary>185 镜面空间：被动似被星光映过；镜界展开，镜中敌我位置对称翻转，判断随之崩坏。</summary>
    internal sealed class S185System : AbilitySystem
    {
        internal S185System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            AbilityKit.SpawnField(pCtx, radius, 4.5f, 1f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f); // 虚实翻转，判断失准
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 难辨镜里镜外
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 1f);
        }
    }

    /// <summary>186 重力井：被动步履轻快；空间凹陷成井，万物被拽向井心，步履沉重。</summary>
    internal sealed class S186System : AbilitySystem
    {
        internal S186System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 万物坠入，砸在井心
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f); // 自身也被引力拉扯
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.3f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.03f); // 引力撕扯
        }
    }

    /// <summary>187 狭间：被动诸邪稍缓；把一片空间压至极窄，夹在其中者动弹不得、骨裂作响。</summary>
    internal sealed class S187System : AbilitySystem
    {
        internal S187System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 5.5f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f); // 缝隙挤压，骨裂
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身也几被压扁
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1f, 5.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
        }
    }

    /// <summary>188 双身：被动周身错位；在近处投出一具实体分身，二身合击，本体借势狂化。</summary>
    internal sealed class S188System : AbilitySystem
    {
        internal S188System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f + pCtx.Stage, 1f); // 分身驻留的错位域
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f); // 两面夹击，敌手顾此失彼
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f); // 意识分裂，难辨主次
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 二身轮番出手
        }
    }

    /// <summary>189 空间切割：被动直觉灵敏；撕开一道裂缝，窄域吞噬一切，并留下余裂。</summary>
    internal sealed class S189System : AbilitySystem
    {
        internal S189System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1f, 4.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.45f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 0.9f, 3.5f), 2.5f + pCtx.Stage, 0.8f); // 未闭合的余裂
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f); // 裂痕蔓延，伤口难合
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 自身跌在裂缝边缘
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.5f, 0.9f, 3.5f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>190 坐标钉：被动步履轻快；先钉下空间坐标，回钉时锁死方位并回补自身。</summary>
    internal sealed class S190System : AbilitySystem
    {
        internal S190System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            bool marked = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!marked)
            {
                AbilityKit.Mark(pCtx, pCtx.Target); // 一段：钉下坐标
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
                return;
            }
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 4f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f); // 坐标回补
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 天涯可锁，方位被钉死
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f); // 自身也被坐标束缚
        }
    }

    /// <summary>191 归位：被动直觉灵敏；把旧标记变成归处，折返途中身形虚化并稳住伤势。</summary>
    internal sealed class S191System : AbilitySystem
    {
        internal S191System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.08f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1f, 5f), "slowness", 2.5f); // 折返撕开的空痕
            if (pCtx.Stage >= 2)
                AbilityKit.Mark(pCtx, pCtx.Target); // 沿途留下新的归位点
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 总被拉回原点，难以远离
        }
    }

    /// <summary>192 空间囚徒：被动诸邪稍缓；把敌人封进不断收紧的空间盒，久困难脱。</summary>
    internal sealed class S192System : AbilitySystem
    {
        internal S192System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage, 0.9f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f); // 层层收紧，挤压
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也嗅到囚笼的窒息
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f); // 盒壁已收到极致
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>193 大挪移：被动周身错位；一次性把大片范围内的敌我整体换位，打乱战局。</summary>
    internal sealed class S193System : AbilitySystem
    {
        internal S193System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 3f + pCtx.Stage, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            // v0.59.41："整体换位"以前只挂状态，谁都没动。这里真的把整片站位重排。
            try { AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius); }
            catch (System.Exception ex) { Code.Core.DSDebug.Verbose("[S193] scramble " + ex.Message); }
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f); // 换位瞬间失据
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3f); // 天地易位，立足不稳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f); // 自己也常被挪到错乱之地
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 1f);
        }
    }

    /// <summary>194 绝对防御：被动诸邪稍缓；身周结成绝对封闭的空间球，万法难侵。</summary>
    internal sealed class S194System : AbilitySystem
    {
        internal S194System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 8f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 2f); // 球壁压滞贴壁之敌
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f); // 球内气息自足
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f); // 困死球内，无法主动出击
            }
        }
    }

    /// <summary>195 虚位：被动似被星光映过；把来袭落点移到别处，代价是自身出手也常打偏。</summary>
    internal sealed class S195System : AbilitySystem
    {
        internal S195System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 7f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f); // 万击皆虚，伤势自稳
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 一切落点偏移，自身攻击也常落空
        }
    }

    /// <summary>196 界门：被动步履轻快；两处之间打开稳定通道，可反复穿行，友军借门疗息。</summary>
    internal sealed class S196System : AbilitySystem
    {
        internal S196System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 7f + pCtx.Stage, 1f); // 常开的界门
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f); // 门内气息温养
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f); // 门后世界难测，心神不安
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
        }
    }

    /// <summary>197 宇宙泡：被动似被星光映过；造出微型空间泡，把自己与敌人隔离其中。</summary>
    internal sealed class S197System : AbilitySystem
    {
        internal S197System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f); // 自成一体，敌人被隔在泡中
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f); // 泡壁护身
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f); // 界中我为尊，却困于泡泡
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6.5f), "stunned", 0.9f);
        }
    }

    /// <summary>198 天地逆转：被动周身错位；翻转整片区域的上下左右，域中一切颠倒失据。</summary>
    internal sealed class S198System : AbilitySystem
    {
        internal S198System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SpawnField(pCtx, radius, 4f, 1f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2.2f); // 上下易位，失据
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 3.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f); // 颠倒落地，摔伤
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 2f); // 自己也晕头转向
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
        }
    }
}
