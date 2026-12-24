
using UnityEngine;
using Code.Combat.Fx.PixelFx;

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

        /// <summary>
        /// 施法者脚底地面点（领域场专用口径）：取 current_position 的地面投影，
        /// 不叠加 move_jump_offset、不按飞行 position_height 上浮、不取胸腹 +0.35；逐帧跟随脚底。
        /// </summary>
        public static Vector2 GroundFootOf(Actor pActor, Vector2 pFallback)
        {
            if (pActor == null) return pFallback;
            try
            {
                Vector2 p = pActor.current_position;
                PxFootPoint f = PxDomainAnchor.GroundFoot(p.x, p.y,
                    pActor.move_jump_offset.x, pActor.move_jump_offset.y,
                    pActor.position_height, pActor.isFlying());
                return new Vector2(f.X, f.Y);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("FxAnchors", __safeEx); return pFallback; }
        }
    }
}
