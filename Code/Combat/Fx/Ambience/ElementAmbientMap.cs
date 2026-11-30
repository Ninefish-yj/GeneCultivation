namespace Code.Combat.Fx
{
    public static class ElementAmbientMap
    {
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
