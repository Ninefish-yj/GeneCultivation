// ============================================================
// 文件: UniqueSystems.Space.cs
// 职责: Space 系逐条子系统（一超能一实例，独占钩子）。
// 说明: 机制 = effect × pattern + 本系特性；参数取自 AbilityCodexEntry。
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

    /// <summary>167 缩地：取风之性，移动与闪避增强。</summary>
    internal sealed class S167System : AbilitySystem
    {
        internal S167System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.1f);
        }
    }

    /// <summary>168 隔空取物：以空为本源，移动与闪避增强。</summary>
    internal sealed class S168System : AbilitySystem
    {
        internal S168System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>169 穿墙：精作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S169System : AbilitySystem
    {
        internal S169System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
        }
    }

    /// <summary>170 障壁：取神之性，护甲增强。</summary>
    internal sealed class S170System : AbilitySystem
    {
        internal S170System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
        }
    }

    /// <summary>171 空间折叠：以风为本源，领域范围增强。</summary>
    internal sealed class S171System : AbilitySystem
    {
        internal S171System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>172 瞬步：星作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S172System : AbilitySystem
    {
        internal S172System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "slowness", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>174 位置交换：以风为本源，移动与闪避增强。</summary>
    internal sealed class S174System : AbilitySystem
    {
        internal S174System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>175 夹层：精作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S175System : AbilitySystem
    {
        internal S175System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>177 空间刃：以风为本源，攻击力增强。</summary>
    internal sealed class S177System : AbilitySystem
    {
        internal S177System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.19f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 3f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>178 质点：星作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S178System : AbilitySystem
    {
        internal S178System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>179 定向门：取风之性，移动与闪避增强。</summary>
    internal sealed class S179System : AbilitySystem
    {
        internal S179System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.1f);
        }
    }

    /// <summary>180 错位：以风为本源，攻击力增强。</summary>
    internal sealed class S180System : AbilitySystem
    {
        internal S180System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "weakened", 3.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.04f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>181 领域展开：风作根基，领域范围增强为其骨。</summary>
    internal sealed class S181System : AbilitySystem
    {
        internal S181System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 0.9f);
        }
    }

    /// <summary>182 次元壁：取神之性，护甲增强。</summary>
    internal sealed class S182System : AbilitySystem
    {
        internal S182System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
        }
    }

    /// <summary>183 空间跃迁：以空为本源，移动与闪避增强。</summary>
    internal sealed class S183System : AbilitySystem
    {
        internal S183System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "slowness", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>184 放逐：精作根基，控制时长增强为其骨。</summary>
    internal sealed class S184System : AbilitySystem
    {
        internal S184System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "stunned", 6f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>185 镜面空间：取星之性，移动与闪避增强。</summary>
    internal sealed class S185System : AbilitySystem
    {
        internal S185System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.9f);
        }
    }

    /// <summary>186 重力井：以风为本源，领域范围增强。</summary>
    internal sealed class S186System : AbilitySystem
    {
        internal S186System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>187 狭间：神作根基，领域范围增强为其骨。</summary>
    internal sealed class S187System : AbilitySystem
    {
        internal S187System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>188 双身：取空之性，召唤数量与强度增强。</summary>
    internal sealed class S188System : AbilitySystem
    {
        internal S188System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>189 空间切割：以精为本源，攻击力增强。</summary>
    internal sealed class S189System : AbilitySystem
    {
        internal S189System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.19f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.8f, "stunned", 4f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>190 坐标钉：风作根基，领域范围增强为其骨。</summary>
    internal sealed class S190System : AbilitySystem
    {
        internal S190System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), "slowness", 3.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>191 归位：取精之性，移动与闪避增强。</summary>
    internal sealed class S191System : AbilitySystem
    {
        internal S191System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f) * 0.7f, "slowness", 2.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>192 空间囚徒：以神为本源，领域范围增强。</summary>
    internal sealed class S192System : AbilitySystem
    {
        internal S192System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>193 大挪移：空作根基，移动与闪避增强为其骨。</summary>
    internal sealed class S193System : AbilitySystem
    {
        internal S193System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
        }
    }

    /// <summary>194 绝对防御：取神之性，护甲增强。</summary>
    internal sealed class S194System : AbilitySystem
    {
        internal S194System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 1f);
        }
    }

    /// <summary>195 虚位：以星为本源，移动与闪避增强。</summary>
    internal sealed class S195System : AbilitySystem
    {
        internal S195System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }
    }

    /// <summary>196 界门：风作根基，溅射伤害增强为其骨。</summary>
    internal sealed class S196System : AbilitySystem
    {
        internal S196System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 0.8f);
        }
    }

    /// <summary>197 宇宙泡：取星之性，领域范围增强。</summary>
    internal sealed class S197System : AbilitySystem
    {
        internal S197System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 4f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

    /// <summary>198 天地逆转：以空为本源，领域范围增强。</summary>
    internal sealed class S198System : AbilitySystem
    {
        internal S198System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            base.OnCast(pCtx);
            AbilityKit.SpawnField(pCtx, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f), 3f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
        }
    }

}