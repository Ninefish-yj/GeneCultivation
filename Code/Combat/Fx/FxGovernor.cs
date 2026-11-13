// ============================================================
// 特效分级降级（FxGovernor）
// 设计来源：
//   · 天人武道 MartialCombatVfxGovernor：战斗特效治理
//   · 蛊真人 GzVfxGuard：特效守卫
//
// 核心设计：
//   · S级（关键）：登神三阶光环、领域展开——永远显示
//   · A级（重要）：战斗命中特效、技能特效——帧健康时显示
//   · B级（次要）：常驻光环、环绕光点——帧紧张时降低更新频率
//   · C级（可选）：地面裂纹、粒子拖尾——帧紧张时关闭
// ============================================================

using UnityEngine;

namespace Code.Combat.Fx
{
    public static class FxGovernor
    {
        // ====== 特效分级枚举 ======
        public enum Tier { S, A, B, C }

        // ====== 更新频率参数（秒）======
        private const float UpdateInterval_S = 0f;      // S级：每帧更新
        private const float UpdateInterval_A = 0.1f;   // A级：每0.1秒更新
        private const float UpdateInterval_B = 0.5f;  // B级：每0.5秒更新
        private const float UpdateInterval_C = 1.0f;  // C级：每1秒更新

        // ====== 内部计时器 ======
        private static float _timerS = 0f;
        private static float _timerA = 0f;
        private static float _timerB = 0f;
        private static float _timerC = 0f;

        // ====== 对外接口 ======

        /// <summary>是否应该更新S级特效（关键，永远显示）</summary>
        public static bool ShouldUpdateS => true;  // S级永远每帧更新

        /// <summary>是否应该更新A级特效（重要，帧健康时显示）</summary>
        public static bool ShouldUpdateA
        {
            get
            {
                // UltraLow档位下A级特效也降频
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.UltraLow)
                    return _timerA >= UpdateInterval_A * 2f;
                return _timerA >= UpdateInterval_A;
            }
        }

        /// <summary>是否应该更新B级特效（次要，帧紧张时降频）</summary>
        public static bool ShouldUpdateB
        {
            get
            {
                // Minimal/UltraLow档位下B级特效进一步降频
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.UltraLow)
                    return _timerB >= UpdateInterval_B * 4f;
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.Minimal)
                    return _timerB >= UpdateInterval_B * 2f;
                return _timerB >= UpdateInterval_B;
            }
        }

        /// <summary>是否应该更新C级特效（可选，帧紧张时关闭）</summary>
        public static bool ShouldUpdateC
        {
            get
            {
                // Minimal/UltraLow档位下C级特效关闭
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.UltraLow)
                    return false;
                if (Code.Core.PerfGovernor.Current == Code.Core.PerfGovernor.Tier.Minimal)
                    return _timerC >= UpdateInterval_C * 4f;
                return _timerC >= UpdateInterval_C;
            }
        }

        /// <summary>是否应该生成新的命中特效（A级）</summary>
        public static bool ShouldSpawnHitFx => Code.Core.PerfGovernor.SpawnHitVfx;

        /// <summary>是否应该生成新的范围特效（A级）</summary>
        public static bool ShouldSpawnAreaFx => Code.Core.PerfGovernor.SpawnAreaVfx;

        /// <summary>是否显示常驻光环（B级）</summary>
        public static bool ShowUnitAura => Code.Core.PerfGovernor.ShowUnitAura;

        // ====== 每帧调用 ======

        /// <summary>每帧调用一次（CombatFxFramePatch里挂）</summary>
        public static void Tick(float dt)
        {
            try
            {
                _timerS += dt;
                _timerA += dt;
                _timerB += dt;
                _timerC += dt;

                // 计时器到点后重置（保持下次判断准确）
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
