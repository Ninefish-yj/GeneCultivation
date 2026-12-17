using UnityEngine;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 单位本体动作的纯数学曲线（不依赖 Actor / World，方便单测）。
    /// 所有数值都是「位移倍率」：乘上该动作的 Peak 位移后，叠加到 move_jump_offset。
    /// </summary>
    public static class MotionCurve
    {
        /// <summary>蓄力回拉比例：先向反方向缩一点，再打出去。</summary>
        public const float WindPull = -0.18f;

        /// <summary>
        /// 近战出手：回拉蓄力(wind) → 弹射前探(hit) → 顿在顶点(hold) → 收步归位(back)。
        /// 返回出手方向的位移倍率；t 超出总时长后为 0。
        /// </summary>
        public static float Strike(float pT, float pWind, float pHit, float pHold, float pBack)
        {
            if (pT <= 0f) return 0f;
            float t = pT;

            if (t < pWind)
            {
                float u = t / Mathf.Max(0.0001f, pWind);
                // 蓄力：缓出，0 → WindPull
                float e = 1f - (1f - u) * (1f - u);
                return WindPull * e;
            }
            t -= pWind;

            if (t < pHit)
            {
                float u = t / Mathf.Max(0.0001f, pHit);
                // 前探：三阶缓出，起步最快
                float e = 1f - (1f - u) * (1f - u) * (1f - u);
                return WindPull + (1f - WindPull) * e;
            }
            t -= pHit;

            if (t < pHold) return 1f;
            t -= pHold;

            if (t < pBack)
            {
                float u = t / Mathf.Max(0.0001f, pBack);
                // 收步：平滑 S 曲线，1 → 0
                float e = u * u * (3f - 2f * u);
                return 1f - e;
            }
            return 0f;
        }

        public static float StrikeTotal(float pWind, float pHit, float pHold, float pBack)
        {
            return Mathf.Max(0.0001f, pWind) + Mathf.Max(0.0001f, pHit) + Mathf.Max(0.0001f, pHold) + Mathf.Max(0.0001f, pBack);
        }

        /// <summary>
        /// 位移类闪身：窜出(out) → 略停(hold) → 回位(back)。返回位移倍率 0 → 1 → 0。
        /// </summary>
        public static float Juke(float pT, float pOut, float pHold, float pBack)
        {
            if (pT <= 0f) return 0f;
            float t = pT;

            if (t < pOut)
            {
                float u = t / Mathf.Max(0.0001f, pOut);
                float e = 1f - (1f - u) * (1f - u);
                return e;
            }
            t -= pOut;

            if (t < pHold) return 1f;
            t -= pHold;

            if (t < pBack)
            {
                float u = t / Mathf.Max(0.0001f, pBack);
                float e = u * u * (3f - 2f * u);
                return 1f - e;
            }
            return 0f;
        }

        public static float JukeTotal(float pOut, float pHold, float pBack)
        {
            return Mathf.Max(0.0001f, pOut) + Mathf.Max(0.0001f, pHold) + Mathf.Max(0.0001f, pBack);
        }
    }
}