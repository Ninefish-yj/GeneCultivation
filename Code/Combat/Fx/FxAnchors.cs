
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxAnchors
    {
        public const float BodyCenterOffset = 0.17f;

        public const float DefaultPx = 1f / 32f;

        public const float MaxFlightLift = 6.5f;

        public static Vector2 Of(Actor pActor, Vector2 pFallback)
        {
            if (pActor == null) return pFallback;
            try
            {
                Vector2 p = pActor.current_position + pActor.move_jump_offset;
                if (pActor.isFlying())
                {
                    float h = pActor.position_height;
                    if (h > MaxFlightLift) h = MaxFlightLift;
                    else if (h < -0.5f) h = -0.5f;
                    p.y += h;
                }
                return p;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("FxAnchors", __safeEx); return pFallback; }
        }
    }
}
