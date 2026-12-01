using UnityEngine;

namespace Code.Combat.Fx
{
    internal static class BallisticIntegrator
    {
        // 每单位 CurveBend 对应的侧向角速度（弧度/秒）；包络见 StepCurve。
        private const float CurveTurnRate = 2.2f;
        // 单步转角门禁（弧度），口径同 StepHoming 的 maxTurn 限幅，挡高倍速/暂停恢复的步长尖峰。
        private const float MaxCurveTurnStep = 1.0f;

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
                    StepCurve(p, step, k);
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

        /// <summary>
        /// Curve 水平弯刀轨迹：纯本地 Vector2 积分，按 CurveBend 给速度方向一个随龄期变化的侧向曲率。
        /// 只旋转 p.Vel 方向、保持速率不变；不调用原版 Actor 移动/位移接口。
        /// 符号约定：正 bend 朝速度左法向 (-dir.y, dir.x) 偏转，与 Tick 既有 p.Curve 侧向偏移同向。
        /// 职责拆分：本方法只管水平路径弯曲；Tick 渲染层的 p.Curve 正弦起伏不参与本路径积分
        /// （Curve 形态的 p.Curve 在挂载侧已置零，避免两套侧向偏移叠加打架）。
        /// </summary>
        private static void StepCurve(CombatFxParticle p, float step, float k)
        {
            float speed = p.Vel.magnitude;
            if (speed <= 1e-6f) return;

            float bend = p.CurveBend;
            if (!IsFinite(bend) || Mathf.Abs(bend) <= 1e-6f) return;

            // 龄期包络 sin(πt)：首尾收直、中段给曲率，节奏与 Tick 既有正弦起伏一致。
            float t = p.BallisticDuration > 0f ? Mathf.Clamp01(p.Age / p.BallisticDuration) : k;
            float envelope = Mathf.Sin(Mathf.PI * t);

            float omega = bend * CurveTurnRate * envelope;
            if (!IsFinite(omega)) return;

            float curAng = Mathf.Atan2(p.Vel.y, p.Vel.x);
            float turn = Mathf.Clamp(omega * step, -MaxCurveTurnStep, MaxCurveTurnStep);

            float newAng = curAng + turn;
            Vector2 newVel = new Vector2(Mathf.Cos(newAng), Mathf.Sin(newAng)) * speed;
            if (!IsFinite(newVel)) return;
            p.Vel = newVel;
        }

        private static bool IsFinite(Vector2 v)
        {
            return !float.IsNaN(v.x) && !float.IsInfinity(v.x)
                && !float.IsNaN(v.y) && !float.IsInfinity(v.y);
        }

        private static bool IsFinite(float v) { return !float.IsNaN(v) && !float.IsInfinity(v); }
    }
}
