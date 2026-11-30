
using UnityEngine;

namespace Code.Core
{
    public static class PerfGovernor
    {
        public enum Tier { Full, Balanced, Minimal, UltraLow }

        private const float HealthyMs = 16.0f;
        private const float YieldMs = 33.0f;
        private const float MaxBudgetMs = 3.0f;
        private const float MinBudgetMs = 0.5f;

        private const float DowngradeHysteresisSec = 4.0f;
        private const float UpgradeDelaySec = 0.0f;

        private const float FreezeDetectSec = 2.0f;
        private const float FreezeHoldBaseSec = 5.0f;
        private const float FreezeHoldMaxSec = 20.0f;
        private const float RecoveryEaseSec = 4.0f;

        private static float _smoothedFrameMs = 16.0f;
        private const float SmoothLerp = 0.1f;

        public static Tier Current { get; private set; } = Tier.Full;
        private static Tier _pendingTier = Tier.Full;
        private static float _pendingSince = -1f;

        private static float _freezeHoldUntil = -1f;
        private static float _freezeStartAt = -1f;
        private static float _recoveryEaseUntil = -1f;

        private static int _fpsTimer;
        private static float _fpsAccum;
        private static float _currentFps = 60f;

        public static float Fps => _currentFps;

        public static float FrameMs => _smoothedFrameMs;

        public static int StressLevel => (int)Current;


        public static float ProcessBudgetMs
        {
            get
            {
                if (_smoothedFrameMs <= HealthyMs) return MaxBudgetMs;
                if (_smoothedFrameMs >= YieldMs) return MinBudgetMs;
                float k = (_smoothedFrameMs - HealthyMs) / (YieldMs - HealthyMs);
                return MaxBudgetMs + (MinBudgetMs - MaxBudgetMs) * k;
            }
        }

        public static int ProcessBudget
        {
            get
            {
                float ms = ProcessBudgetMs;
                return Mathf.Clamp((int)(ms / 0.05f), 5, 80);
            }
        }

        public static bool ShowUnitAura => Current == Tier.Full || Current == Tier.Balanced;

        public static bool SpawnHitVfx
        {
            get
            {
                if (Current == Tier.Full) return true;
                if (Current == Tier.Balanced) return UnityEngine.Random.value < 0.5f;
                if (Current == Tier.Minimal) return UnityEngine.Random.value < 0.2f;
                return false;
            }
        }

        public static bool SpawnAreaVfx => Current == Tier.Full || Current == Tier.Balanced;

        public static bool FxAllowed => Current != Tier.UltraLow;

        public static bool IsInFreezeHold => Time.unscaledTime < _freezeHoldUntil;


        public static void Tick()
        {
            try
            {
                float rawFrameMs = Time.unscaledDeltaTime * 1000f;
                _smoothedFrameMs = Mathf.Lerp(_smoothedFrameMs, rawFrameMs, SmoothLerp);

                _fpsTimer++;
                _fpsAccum += Time.unscaledDeltaTime;
                if (_fpsAccum >= 1f)
                {
                    _currentFps = _fpsTimer / _fpsAccum;
                    _fpsTimer = 0;
                    _fpsAccum = 0;
                }

                if (_currentFps < 5f && Time.unscaledDeltaTime > 0.1f)
                {
                    if (_freezeStartAt < 0f) _freezeStartAt = Time.unscaledTime;
                    else if (Time.unscaledTime - _freezeStartAt > FreezeDetectSec)
                    {
                        _freezeHoldUntil = Time.unscaledTime + FreezeHoldBaseSec;
                        _freezeStartAt = -1f;
                        SetTier(Tier.UltraLow);
                    }
                }
                else
                {
                    _freezeStartAt = -1f;
                }

                if (IsInFreezeHold) return;

                if (Time.unscaledTime < _recoveryEaseUntil)
                {
                    return;
                }

                UpdateTierWithHysteresis();
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[异常] PerfGovernor.Tick: " + e.Message);
            }
        }


        private static void UpdateTierWithHysteresis()
        {
            Tier target = Current;

            if (_smoothedFrameMs < 16f) target = Tier.Full;
            else if (_smoothedFrameMs < 25f) target = Tier.Balanced;
            else if (_smoothedFrameMs < 50f) target = Tier.Minimal;
            else target = Tier.UltraLow;

            if (target == Current)
            {
                _pendingTier = Current;
                _pendingSince = -1f;
                return;
            }

            if (target < Current)
            {
                if (_pendingTier != target)
                {
                    _pendingTier = target;
                    _pendingSince = Time.unscaledTime;
                }
                else if (Time.unscaledTime - _pendingSince >= DowngradeHysteresisSec)
                {
                    SetTier(target);
                    _pendingSince = -1f;
                }
            }
            else if (target > Current)
            {
                SetTier(target);
                _pendingSince = -1f;
                _recoveryEaseUntil = Time.unscaledTime + RecoveryEaseSec;
            }
        }

        private static void SetTier(Tier newTier)
        {
            if (Current == newTier) return;
            Tier before = Current;
            Current = newTier;
            DSDebug.Verbose($"[性能] 帧时 {_smoothedFrameMs:F1}ms → 档位 {before} → {newTier}");
        }

        public static void ForceTier(Tier? pTier)
        {
            if (pTier.HasValue)
            {
                Current = pTier.Value;
                _pendingTier = pTier.Value;
                _pendingSince = -1f;
            }
        }
    }
}
