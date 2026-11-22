// ============================================================
// 文件: Code/Combat/Fx/FxAnchors.cs
// 职责: 特效锚点/像素尺度的共享常量（消灭散落的 0.17f、1f/32f 魔法数字）
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxAnchors
    {
        /// <summary>脚底坐标 → 身体中心的抬高量（原 0.17f，散落 41 处）</summary>
        public const float BodyCenterOffset = 0.17f;

        /// <summary>落位时的像素→世界单位换算基准（原 1f/32f）</summary>
        public const float DefaultPx = 1f / 32f;

        /// <summary>飞行抬升上限（格）：position_height 异常大时会把特效甩到天上。
        /// v0.59.11：飞行高度提到 6.0，上限同步放宽到 6.5（原 1.2 会把飞行单位特效截断到 1.2 格高，与实体分离）。</summary>
        public const float MaxFlightLift = 6.5f;

        /// <summary>
        /// 单位演出锚点 = 原版渲染位置（current_position + move_jump_offset）。
        /// 只有单位真的处于飞行状态才叠加 position_height，并限幅——
        /// 落地单位残留的 position_height 不会再把攻击特效顶到天上
        /// （修复"单位在地上、攻击从天上来"）。
        /// </summary>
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
            catch (System.Exception) { return pFallback; }
        }
    }
}
