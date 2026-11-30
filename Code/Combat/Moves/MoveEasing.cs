using UnityEngine;

namespace Code.Combat.Moves
{
    public static class MoveEasing
    {
        private const int Samples = 33;
        private const int CurveOut = 0;
        private const int CurveIn = 1;
        private const int CurveInOut = 2;
        private const int CurveSine = 3;

        private static readonly float[] _tables;

        static MoveEasing()
        {
            _tables = new float[Samples * 4];
            for (int i = 0; i < Samples; i++)
            {
                float k = i / (float)(Samples - 1);

                float inv = 1f - k;
                _tables[CurveOut * Samples + i] = 1f - inv * inv * inv;
                _tables[CurveIn * Samples + i] = k * k * k;
                _tables[CurveInOut * Samples + i] = k < 0.5f
                    ? 4f * k * k * k
                    : 1f - Mathf.Pow(-2f * k + 2f, 3f) * 0.5f;
                _tables[CurveSine * Samples + i] = Mathf.Sin(k * Mathf.PI * 0.5f);
            }
        }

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

        public static float OutQuad(float k) => Sample(CurveOut, k);

        public static float InQuad(float k) => Sample(CurveIn, k);

        public static float InOutCubic(float k) => Sample(CurveInOut, k);

        public static float InOutSine(float k) => Sample(CurveSine, k);

        public static float OutCubic(float k) => Sample(CurveOut, k);
    }
}