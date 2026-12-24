using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>纯逻辑二维点（避免 PixelFx 纯逻辑层依赖 UnityEngine）。</summary>
    public struct PxFootPoint
    {
        public float X;
        public float Y;
        public PxFootPoint(float pX, float pY) { X = pX; Y = pY; }
    }

    /// <summary>
    /// 领域场锚点规则（预览/实机共用的纯逻辑口径）：
    ///   领域中心一律落在施法者脚底地面点 —— 取 Actor.current_position（地面投影），
    ///   不取胸腹中心（不 +0.35）、不叠加 jump 位移、不随飞行高度上浮，也不挂到目标/落点；
    ///   每帧跟随施法者当前脚底移动。
    /// </summary>
    public static class PxDomainAnchor
    {
        /// <summary>
        /// 解析施法者脚底地面点：只返回 current_position；jump 位移 / 飞行高度 / 飞行标志全部忽略。
        /// </summary>
        public static PxFootPoint GroundFoot(float pCurrentX, float pCurrentY,
            float pJumpOffsetX, float pJumpOffsetY, float pPositionHeight, bool pFlying)
        {
            return new PxFootPoint(pCurrentX, pCurrentY);
        }

        /// <summary>
        /// 逐帧跟随：新中心 = 起始偏移 + 当前脚底地面点。领域场自脚底起播（起始偏移为 0），故恒等于当前脚底。
        /// </summary>
        public static PxFootPoint FollowFoot(PxFootPoint pSpawnPos, PxFootPoint pSpawnFoot, PxFootPoint pCurrentFoot)
        {
            return new PxFootPoint(pCurrentFoot.X + (pSpawnPos.X - pSpawnFoot.X),
                pCurrentFoot.Y + (pSpawnPos.Y - pSpawnFoot.Y));
        }
    }
}