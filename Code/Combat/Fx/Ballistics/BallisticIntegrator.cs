// ============================================================
// 文件: Code/Combat/Fx/Ballistics/BallisticIntegrator.cs
// 职责: 弹道积分。在 CombatFxCore.Update 的物理积分后、跟随/定位前调用。
// 说明: 只调整 Fx 粒子自身的速度方向与高度通道，不改伤害结算、不做全图扫描。
//       帧率无关（步长 step）；非有限值拦截回退直线，避免 NaN/Infinity 拖垮渲染。
// ============================================================
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>弹道积分器：Straight 不改；Homing 转向追踪；Arc 抛物线高度；Curve 法线正弦偏移由定位段 Curve 通道承担。</summary>
    internal static class BallisticIntegrator
    {
        /// <summary>
        /// 推进弹道一帧。
        /// </summary>
        /// <param name="p">粒子（字段含 Ballistic/HomingTarget/TurnRate/ArcHeight/BallisticDuration）。</param>
        /// <param name="step">本帧步长（秒，帧率无关）。</param>
        /// <param name="k">生命进度 0..1（Duration 缺失时的相位兜底）。</param>
        public static void Step(CombatFxParticle p, float step, float k)
        {
            // 跟随挂身体的位置由 FollowActor 段接管，弹道不覆盖其平面位置。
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
                    // 法线正弦偏移已由定位段的 p.Curve 通道承担，这里无需额外处理。
                    break;
                default:
                    break;
            }
        }

        /// <summary>Homing：速度方向按 TurnRate·step 逼近目标，速度大小保持初速；目标丢失保持当前方向。</summary>
        private static void StepHoming(CombatFxParticle p, float step)
        {
            Actor target = p.HomingTarget;
            if (target == null || !target.isAlive()) return; // 丢失目标：保持当前方向飞完剩余寿命

            Vector2 to = FxAnchors.Of(target, target.current_position) - p.Pos;
            float sqr = to.sqrMagnitude;
            if (sqr <= 1e-6f) return;

            float speed = p.Vel.magnitude;
            if (speed <= 1e-6f) return;

            Vector2 desired = to / Mathf.Sqrt(sqr);
            Vector2 current = p.Vel / speed;

            float curAng = Mathf.Atan2(current.y, current.x);
            float dstAng = Mathf.Atan2(desired.y, desired.x);
            // DeltaAngle 走角度差，正确处理 ±π 环绕；转向幅度受 TurnRate·step 限制。
            float delta = Mathf.DeltaAngle(curAng * Mathf.Rad2Deg, dstAng * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            float maxTurn = p.TurnRate * step;
            delta = Mathf.Clamp(delta, -maxTurn, maxTurn);

            float newAng = curAng + delta;
            Vector2 newVel = new Vector2(Mathf.Cos(newAng), Mathf.Sin(newAng)) * speed;
            if (!IsFinite(newVel)) return; // 异常则保留上一帧速度方向
            p.Vel = newVel;
        }

        /// <summary>Arc：高度通道按抛物线先升后落，Z = ArcHeight·4·t·(1-t)，两端 0、顶点 ArcHeight。</summary>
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
