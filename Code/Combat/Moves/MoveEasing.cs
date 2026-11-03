// ============================================================
// 招式缓动（GeneCultivation）
// 实现方式：预先烘焙采样表 + 线性插值采样，而不是每次调用都算多项式。
// 好处：曲线可整体替换/热调，调用点开销恒定；与外部任何缓动库无共享实现。
// ============================================================
using UnityEngine;

namespace Code.Combat.Moves
{
    public static class MoveEasing
    {
        private const int Samples = 33;          // 采样点（含首尾）
        private const int CurveOut = 0;          // 先快后慢
        private const int CurveIn = 1;           // 先慢后快
        private const int CurveInOut = 2;        // 两端慢中间快
        private const int CurveSine = 3;         // 正弦

        private static readonly float[] _tables;

        static MoveEasing()
        {
            _tables = new float[Samples * 4];
            for (int i = 0; i < Samples; i++)
            {
                float k = i / (float)(Samples - 1);

                float inv = 1f - k;
                _tables[CurveOut * Samples + i] = 1f - inv * inv * inv;          // 三次缓出
                _tables[CurveIn * Samples + i] = k * k * k;                       // 三次缓入
                _tables[CurveInOut * Samples + i] = k < 0.5f
                    ? 4f * k * k * k
                    : 1f - Mathf.Pow(-2f * k + 2f, 3f) * 0.5f;                    // 三次缓入缓出
                _tables[CurveSine * Samples + i] = Mathf.Sin(k * Mathf.PI * 0.5f); // 正弦缓出
            }
        }

        /// <summary>查表 + 线性插值（k 自动夹到 0..1）</summary>
        private static float Sample(int pCurve, float pK)
        {
            float k = pK <= 0f ? 0f : (pK >= 1f ? 1f : pK);
            float pos = k * (Samples - 1);
            int i0 = (int)pos;
            if (i0 >= Samples - 1) return _tables[pCurve * Samples + Samples - 1];
            float frac = pos - i0;
            int baseIdx = pCurve * Samples + i0;
            float a = _tables[baseIdx];
            float b = _tables[baseIdx + 1];
            return a + (b - a) * frac;
        }

        /// <summary>蓄势出手：起步猛、收尾稳</summary>
        public static float OutQuad(float k) => Sample(CurveOut, k);

        /// <summary>突进逼近：由慢到快</summary>
        public static float InQuad(float k) => Sample(CurveIn, k);

        /// <summary>两端缓、中间快</summary>
        public static float InOutCubic(float k) => Sample(CurveInOut, k);

        /// <summary>柔和起伏（呼吸/漂浮类）</summary>
        public static float InOutSine(float k) => Sample(CurveSine, k);

        /// <summary>保持旧名兼容：本身即三次缓出</summary>
        public static float OutCubic(float k) => Sample(CurveOut, k);
    }
}