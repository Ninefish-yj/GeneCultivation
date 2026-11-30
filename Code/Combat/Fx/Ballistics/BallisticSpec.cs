using UnityEngine;

namespace Code.Combat.Fx
{
    public enum BallisticKind
    {
        Straight,
        Homing,
        Arc,
        Curve
    }

    public sealed class BallisticSpec
    {
        public readonly BallisticKind Kind;
        public readonly Actor Target;
        public readonly float TurnRate;
        public readonly float ArcHeight;
        public readonly float CurveBend;
        public readonly float Duration;

        public BallisticSpec(BallisticKind pKind, Actor pTarget = null,
            float pTurnRate = 0f, float pArcHeight = 0f, float pCurveBend = 0f, float pDuration = 0f)
        {
            Kind = pKind;
            Target = pTarget;
            TurnRate = pTurnRate;
            ArcHeight = pArcHeight;
            CurveBend = pCurveBend;
            Duration = pDuration;
        }

        public static BallisticSpec StraightSpec => new BallisticSpec(BallisticKind.Straight);
    }
}
