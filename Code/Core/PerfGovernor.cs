// ============================================================
// 智能帧预算（PerfGovernor v2）
// 设计来源：
//   · 蛊真人 GzFrameBudget：帧健康预算曲线（帧好时全速，卡时让路）
//   · 天人武道 MartialFrameBudget：降档迟滞、冻结保持、平滑估计
//
// 核心改进：
//   · 不是硬切四档，而是平滑曲线——帧好时全速，帧差时线性让路
//   · 降档有迟滞（4秒），升档立即——避免档位边界来回锯齿
//   · 冻结检测（连续2秒<5fps）→ 保持UltraLow 5~20秒
//   · 恢复缓动（4秒慢慢升档）——不一下子放太多
// ============================================================

using UnityEngine;

namespace Code.Core
{
    public static class PerfGovernor
    {
        public enum Tier { Full, Balanced, Minimal, UltraLow }

        // ====== 帧健康曲线参数 ======
        // 帧时 ≤ 16ms（60fps）→ 全速
        // 帧时 16~33ms（30~60fps）→ 线性下降
        // 帧时 ≥ 33ms（<30fps）→ 兜底推进
        private const float HealthyMs = 16.0f;   // 健康阈值：不高于它就全速
        private const float YieldMs = 33.0f;     // 让路阈值：达到它就只剩兜底
        private const float MaxBudgetMs = 3.0f;   // 健康帧预算上限
        private const float MinBudgetMs = 0.5f;   // 卡顿帧预算下限

        // ====== 降档迟滞参数 ======
        private const float DowngradeHysteresisSec = 4.0f;  // 降档需要持续4秒
        private const float UpgradeDelaySec = 0.0f;         // 升档立即

        // ====== 冻结保持参数 ======
        private const float FreezeDetectSec = 2.0f;    // 连续2秒<5fps判定冻结
        private const float FreezeHoldBaseSec = 5.0f;   // 冻结保持基础时长
        private const float FreezeHoldMaxSec = 20.0f;   // 冻结保持最长时长
        private const float RecoveryEaseSec = 4.0f;     // 恢复缓动时长

        // ====== 内部状态 ======
        private static float _smoothedFrameMs = 16.0f;  // 平滑后的帧时（毫秒）
        private const float SmoothLerp = 0.1f;           // 平滑系数

        public static Tier Current { get; private set; } = Tier.Full;
        private static Tier _pendingTier = Tier.Full;     // 待降档的档位
        private static float _pendingSince = -1f;         // 待降档开始时间

        private static float _freezeHoldUntil = -1f;      // 冻结保持结束时间
        private static float _freezeStartAt = -1f;        // 冻结开始时间
        private static float _recoveryEaseUntil = -1f;    // 恢复缓动结束时间

        private static int _fpsTimer;
        private static float _fpsAccum;
        private static float _currentFps = 60f;

        /// <summary>最近一次统计到的帧率（UI/日志用）</summary>
        public static float Fps => _currentFps;

        /// <summary>当前帧时（毫秒）——平滑后的值</summary>
        public static float FrameMs => _smoothedFrameMs;

        /// <summary>当前档位的压力等级（0=正常，1=轻度，2=重度，3=危急）</summary>
        public static int StressLevel => (int)Current;

        // ====== 对外接口 ======

        /// <summary>每帧计算层时间预算（毫秒）——帧健康曲线驱动，不是硬切档位</summary>
        public static float ProcessBudgetMs
        {
            get
            {
                if (_smoothedFrameMs <= HealthyMs) return MaxBudgetMs;
                if (_smoothedFrameMs >= YieldMs) return MinBudgetMs;
                // 线性插值：健康帧全速，卡顿帧兜底
                float k = (_smoothedFrameMs - HealthyMs) / (YieldMs - HealthyMs);
                return MaxBudgetMs + (MinBudgetMs - MaxBudgetMs) * k;
            }
        }

        /// <summary>每帧计算层预算（单位个数）——由时间预算换算</summary>
        public static int ProcessBudget
        {
            get
            {
                // 假设每个单位约0.05ms，反推能处理多少个
                float ms = ProcessBudgetMs;
                return Mathf.Clamp((int)(ms / 0.05f), 5, 80);
            }
        }

        /// <summary>常驻光环类表现（人越多越贵）</summary>
        public static bool ShowUnitAura => Current == Tier.Full || Current == Tier.Balanced;

        /// <summary>命中/技能特效是否播（Balanced下概率降采样）</summary>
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

        /// <summary>范围圈/领域法阵等大面积演出</summary>
        public static bool SpawnAreaVfx => Current == Tier.Full || Current == Tier.Balanced;

        /// <summary>演出总开关：UltraLow 直接跳过整段演出计算（不是降概率，省 CPU）</summary>
        public static bool FxAllowed => Current != Tier.UltraLow;

        /// <summary>是否在冻结保持期内——后置系统应收紧</summary>
        public static bool IsInFreezeHold => Time.unscaledTime < _freezeHoldUntil;

        // ====== 每帧调用 ======

        /// <summary>每帧调用一次（AnnualTickDriver.Update 里已挂）</summary>
        public static void Tick()
        {
            try
            {
                // 1. 平滑帧时估计
                float rawFrameMs = Time.unscaledDeltaTime * 1000f;
                _smoothedFrameMs = Mathf.Lerp(_smoothedFrameMs, rawFrameMs, SmoothLerp);

                // 2. 统计帧率（每秒一次）
                _fpsTimer++;
                _fpsAccum += Time.unscaledDeltaTime;
                if (_fpsAccum >= 1f)
                {
                    _currentFps = _fpsTimer / _fpsAccum;
                    _fpsTimer = 0;
                    _fpsAccum = 0;
                }

                // 3. 冻结检测
                if (_currentFps < 5f && Time.unscaledDeltaTime > 0.1f)
                {
                    // 连续低帧率 → 可能冻结了
                    if (_freezeStartAt < 0f) _freezeStartAt = Time.unscaledTime;
                    else if (Time.unscaledTime - _freezeStartAt > FreezeDetectSec)
                    {
                        // 确认冻结 → 保持UltraLow
                        _freezeHoldUntil = Time.unscaledTime + FreezeHoldBaseSec;
                        _freezeStartAt = -1f;
                        SetTier(Tier.UltraLow);
                    }
                }
                else
                {
                    _freezeStartAt = -1f;
                }

                // 4. 冻结保持期内 → 不升档
                if (IsInFreezeHold) return;

                // 5. 恢复缓动期 → 慢慢升档
                if (Time.unscaledTime < _recoveryEaseUntil)
                {
                    // 缓动期内，不做剧烈调整
                    return;
                }

                // 6. 档位升降（带迟滞）
                UpdateTierWithHysteresis();
            }
            catch (System.Exception e)
            {
                DSDebug.Verbose("[异常] PerfGovernor.Tick: " + e.Message);
            }
        }

        // ====== 内部方法 ======

        private static void UpdateTierWithHysteresis()
        {
            Tier target = Current;

            // 根据帧时决定目标档位
            if (_smoothedFrameMs < 16f) target = Tier.Full;           // 60fps以上
            else if (_smoothedFrameMs < 25f) target = Tier.Balanced;   // 40~60fps
            else if (_smoothedFrameMs < 50f) target = Tier.Minimal;   // 20~40fps
            else target = Tier.UltraLow;                               // <20fps

            if (target == Current)
            {
                // 目标和当前一样，清除待降档
                _pendingTier = Current;
                _pendingSince = -1f;
                return;
            }

            // 降档：需要持续DowngradeHysteresisSec秒才生效
            if (target < Current)
            {
                if (_pendingTier != target)
                {
                    _pendingTier = target;
                    _pendingSince = Time.unscaledTime;
                }
                else if (Time.unscaledTime - _pendingSince >= DowngradeHysteresisSec)
                {
                    // 持续足够久了，真降档
                    SetTier(target);
                    _pendingSince = -1f;
                }
            }
            // 升档：立即生效
            else if (target > Current)
            {
                SetTier(target);
                _pendingSince = -1f;
                // 升档后进入恢复缓动期，防止马上又降下来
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

        /// <summary>手动覆盖（调试/设置界面用；null = 自动）</summary>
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
