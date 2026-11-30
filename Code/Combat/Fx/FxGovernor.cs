
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxGovernor
    {
        public enum Tier { S, A, B, C }

        private const float UpdateInterval_S = 0f;
        private const float UpdateInterval_A = 0.1f;
        private const float UpdateInterval_B = 0.5f;
        private const float UpdateInterval_C = 1.0f;

        private static float _timerS = 0f;
        private static float _timerA = 0f;
        private static float _timerB = 0f;
        private static float _timerC = 0f;


        public static bool ShouldUpdateS => true;

        public static bool ShouldUpdateA
        {
            get
            {
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.UltraLow)
                    return _timerA >= UpdateInterval_A * 2f;
                return _timerA >= UpdateInterval_A;
            }
        }

        public static bool ShouldUpdateB
        {
            get
            {
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.UltraLow)
                    return _timerB >= UpdateInterval_B * 4f;
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.Minimal)
                    return _timerB >= UpdateInterval_B * 2f;
                return _timerB >= UpdateInterval_B;
            }
        }

        public static bool ShouldUpdateC
        {
            get
            {
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.UltraLow)
                    return false;
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.Minimal)
                    return _timerC >= UpdateInterval_C * 4f;
                return _timerC >= UpdateInterval_C;
            }
        }

        public static bool ShouldSpawnHitFx => Code.Core.PerfGovernor.SpawnHitVfx;

        public static bool ShouldSpawnAreaFx => Code.Core.PerfGovernor.SpawnAreaVfx;

        public static bool ShowUnitAura => Code.Core.PerfGovernor.ShowUnitAura;


        public static void Tick(float dt)
        {
            try
            {
                _timerS += dt;
                _timerA += dt;
                _timerB += dt;
                _timerC += dt;

                if (_timerA >= UpdateInterval_A * 4f) _timerA = 0f;
                if (_timerB >= UpdateInterval_B * 4f) _timerB = 0f;
                if (_timerC >= UpdateInterval_C * 4f) _timerC = 0f;
            }
            catch (System.Exception e)
            {
                Code.Core.DSDebug.Verbose("[异常] FxGovernor.Tick: " + e.Message);
            }
        }
    }
}
