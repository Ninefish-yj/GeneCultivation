#if UNIT_TESTS
namespace UnityEngine
{
    /// <summary>测试专用 Mathf 桩：只实现纯数值逻辑用到的方法。</summary>
    public static class Mathf
    {
        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static float Clamp01(float value) => Clamp(value, 0f, 1f);

        public static float Max(float a, float b) => a > b ? a : b;
        public static float Min(float a, float b) => a < b ? a : b;
        public static int RoundToInt(float value) => (int)System.Math.Round(value, System.MidpointRounding.ToEven);
    }
}
#endif
