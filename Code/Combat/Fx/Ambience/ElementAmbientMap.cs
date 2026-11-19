// ============================================================
// 文件: Code/Combat/Fx/Ambience/ElementAmbientMap.cs
// 归属: CombatFx（元素环境反馈链）
// 职责: 元素 id → 粒子场形态 / 残留类型 / 氛围色调 的默认映射。
//       纯查表，便于后续按元素细调；元素 id 取值对齐 ElementTraceFx 的归一结果。
// ============================================================
namespace Code.Combat.Fx
{
    public static class ElementAmbientMap
    {
        /// <summary>元素对应的常驻 / 环境粒子场形态。</summary>
        public static ParticleFieldKind FieldForElement(string element)
        {
            switch (element)
            {
                case "fire": return ParticleFieldKind.RisingSpark;
                case "ice": return ParticleFieldKind.RiseMote;
                case "thunder": return ParticleFieldKind.DriftWisp;
                case "wind": case "water": return ParticleFieldKind.FlowMist;
                case "dark": case "void": return ParticleFieldKind.FlowMist;
                case "light": return ParticleFieldKind.RiseMote;
                case "earth": case "metal": case "wood": case "poison": case "blood":
                    return ParticleFieldKind.FallingAsh;
                default: return ParticleFieldKind.RiseMote;
            }
        }

        /// <summary>元素对应的大招残留类型。</summary>
        public static ResidueKind ResidueForElement(string element)
        {
            switch (element)
            {
                case "fire": return ResidueKind.ScorchedEarth;
                case "ice": case "water": return ResidueKind.FrostField;
                case "light": case "dark": case "space": case "time":
                    return ResidueKind.SigilEcho;
                default: return ResidueKind.EmbersFalling;
            }
        }

        /// <summary>元素对应的全局氛围色调倾向。</summary>
        public static AmbientTint TintForElement(string element)
        {
            switch (element)
            {
                case "fire": case "blood": return AmbientTint.Redden;
                case "ice": case "water": case "thunder": return AmbientTint.Chill;
                case "light": return AmbientTint.Golden;
                case "dark": case "void": return AmbientTint.Darken;
                default: return AmbientTint.None;
            }
        }
    }
}
