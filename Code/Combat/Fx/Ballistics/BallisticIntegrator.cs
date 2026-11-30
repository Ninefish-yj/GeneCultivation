using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class BallisticIntegrator
    {
        public static void Step(CombatFxParticle p, float step, float k)
        {
            if (p.FollowActor != null) return;

            switch (p.Ballistic)
            {
                case BallisticKind.Homing:
                    StepHoming(p, step);
                    break;
                case BallisticKind.Arc:
                    StepArc(p, k);
                    break;
                case BallisticKind.Curve:
                    break;
                default:
                    break;
            }
        }

        private static void StepHoming(CombatFxParticle p, float step)
        {
            Actor target = p.HomingTarget;
            if (target == null || !target.isAlive()) return;

            Vector2 to = FxAnchors.Of(target, target.current_position) - p.Pos;
            float sqr = to.sqrMagnitude;
            if (sqr <= 1e-6f) return;

            float speed = p.Vel.magnitude;
            if (speed <= 1e-6f) return;

            Vector2 desired = to / Mathf.Sqrt(sqr);
            Vector2 current = p.Vel / speed;

            float curAng = Mathf.Atan2(current.y, current.x);
            float dstAng = Mathf.Atan2(desired.y, desired.x);
            float delta = Mathf.DeltaAngle(curAng * Mathf.Rad2Deg, dstAng * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            float maxTurn = p.TurnRate * step;
            delta = Mathf.Clamp(delta, -maxTurn, maxTurn);

            float newAng = curAng + delta;
            Vector2 newVel = new Vector2(Mathf.Cos(newAng), Mathf.Sin(newAng)) * speed;
            if (!IsFinite(newVel)) return;
            p.Vel = newVel;
        }

        private static void StepArc(CombatFxParticle p, float k)
        {
            float t = p.BallisticDuration > 0f ? Mathf.Clamp01(p.Age / p.BallisticDuration) : k;
            float z = p.ArcHeight * 4f * t * (1f - t);
            p.Z = IsFinite(z) ? z : 0f;
        }

        private static bool IsFinite(Vector2 v)
        {
            return !float.IsNaN(v.x) && !float.IsInfinity(v.x)
                && !float.IsNaN(v.y) && !float.IsInfinity(v.y);
        }

        private static bool IsFinite(float v) { return !float.IsNaN(v) && !float.IsInfinity(v); }
    }
}
