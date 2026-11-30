using UnityEngine;

namespace Code.Combat.Fx
{
    public enum ForceFieldKind
    {
        Attract,
        Repel,
        GravityWell
    }

    internal sealed class ForceField
    {
        public int Id;
        public ForceFieldKind Kind;
        public Actor AnchorActor;
        public Vector2 AnchorPoint;
        public float Radius;
        public float Strength;
        public float Falloff;
        public float Life;
        public bool Active = true;

        public Vector2 Center => AnchorActor != null
            ? FxAnchors.Of(AnchorActor, AnchorActor.current_position)
            : AnchorPoint;
    }
}
