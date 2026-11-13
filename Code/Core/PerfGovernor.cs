// ============================================================
// 性能自适应档位（PerfGovernor）
// 参考用户提供的《性能优化架构_可复用模板》：
//   · 不写死"多少人砍什么"，而是"帧率好就不砍，帧率差自动砍"
//   · 三档 Full / Balanced / Minimal
//   · 表现层开关全部读这里，计算层预算也读这里
// 数据来源：每秒统计一次 unscaledTime 帧率（高倍速/暂停都不影响测量）
// ============================================================

using UnityEngine;

namespace Code.Core
{
    public static class PerfGovernor
    {
        public enum Tier { Full, Balanced, Minimal, UltraLow }

        /// <summary>当前档位（帧率驱动，自动升降）</summary>
        public static Tier Current { get; private set; } = Tier.Full;

        private static float _fpsTimer;
        private static int _frameCount;
        private static float _currentFps = 60f;

        /// <summary>最近一次统计到的帧率（UI/日志用）</summary>
        public static float Fps => _currentFps;

        /// <summary>每帧计算层预算（单位个数）</summary>
        public static int ProcessBudget =>
            Current == Tier.Full ? 80 : Current == Tier.Balanced ? 40 : Current == Tier.Minimal ? 15 : 5;

        /// <summary>每帧计算层时间预算（毫秒）——比"固定个数"更稳：单位越贵处理越少</summary>
        public static float ProcessBudgetMs =>
            Current == Tier.Full ? 2.0f : Current == Tier.Balanced ? 1.0f : Current == Tier.Minimal ? 0.5f : 0.2f;

        /// <summary>常驻光环类表现（人越多越贵）</summary>
        public static bool ShowUnitAura => Current == Tier.Full || Current == Tier.Balanced;

        /// <summary>命中/技能特效是否播（Balanced 下概率降采样）</summary>
        public static bool SpawnHitVfx =>
            Current == Tier.Full || (Current == Tier.Balanced && UnityEngine.Random.value < 0.5f) || (Current == Tier.Minimal && UnityEngine.Random.value < 0.2f);

        /// <summary>范围圈/领域法阵等大面积演出</summary>
        public static bool SpawnAreaVfx => Current == Tier.Full || Current == Tier.Balanced;

        /// <summary>每帧调用一次（AnnualTickDriver.Update 里已挂）</summary>
        public static void Tick()
        {
            try
            {
                _frameCount++;
                _fpsTimer += Time.unscaledDeltaTime;
                if (_fpsTimer < 1f) return;

                _currentFps = _frameCount / _fpsTimer;
                _frameCount = 0;
                _fpsTimer = 0f;

                Tier before = Current;
                // v0.45.47：更激进的升降档阈值，提前预留性能余量，万人规模保底30帧
                if (_currentFps < 15f && Current == Tier.Minimal) Current = Tier.UltraLow;
                else if (_currentFps < 25f && Current == Tier.Balanced) Current = Tier.Minimal;
                else if (_currentFps < 35f && Current == Tier.Full) Current = Tier.Balanced;
                else if (_currentFps > 45f && Current == Tier.UltraLow) Current = Tier.Minimal;
                else if (_currentFps > 55f && Current == Tier.Minimal) Current = Tier.Balanced;
                else if (_currentFps > 60f && Current == Tier.Balanced) Current = Tier.Full;

                if (before != Current)
                {
                    DSDebug.Verbose($"[性能] 帧率 {_currentFps:F0} → 档位切换到 {Current}");
                }
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }

        /// <summary>手动覆盖（调试/设置界面用；null = 自动）</summary>
        public static void ForceTier(Tier? pTier)
        {
            if (pTier.HasValue) Current = pTier.Value;
        }
    }
}
