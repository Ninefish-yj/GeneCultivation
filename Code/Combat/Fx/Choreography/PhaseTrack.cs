// ============================================================
// 文件: Code/Combat/Fx/Choreography/PhaseTrack.cs
// 归属: CombatFx（大招相位时间轴）
// 职责: 单个相位的描述——持续时间、进入时执行的演出回调，以及该相位挂载的
//       电影化指令（冻结 / 慢动作 / 暗幕）。回调只声明挂载点，具体图元后续填充。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>单个大招相位轨道。</summary>
    public sealed class PhaseTrack
    {
        public UltimatePhase Phase;

        /// <summary>相位持续时间（秒，真实时间 unscaled）。</summary>
        public float Duration;

        /// <summary>进入该相位时执行的演出回调（锚点位置 / 配色 / 境界）。可为空。</summary>
        public Action<Vector2, Color, int> OnEnter;

        // ---- 电影化指令（0 / 负值表示该相位不触发，复用 CombatFxCinema 既有原子件）----

        /// <summary>冻结世界时长（秒）；0 = 不冻结。</summary>
        public float FreezeSeconds;

        /// <summary>慢动作倍率（0.05..1）；配合 SlowMoSeconds，0 = 不开慢镜。</summary>
        public float SlowMoRate;

        /// <summary>慢动作持续（秒）。</summary>
        public float SlowMoSeconds;

        /// <summary>压暗幕 alpha（0..1）；0 = 不压暗。</summary>
        public float DimAlpha;

        /// <summary>暗幕渐变时间（秒）。</summary>
        public float DimFade = 0.25f;

        public PhaseTrack(UltimatePhase phase, float duration)
        {
            Phase = phase;
            Duration = Mathf.Max(0f, duration);
        }

        public PhaseTrack WithEnter(Action<Vector2, Color, int> onEnter) { OnEnter = onEnter; return this; }
        public PhaseTrack WithFreeze(float seconds) { FreezeSeconds = seconds; return this; }
        public PhaseTrack WithSlowMo(float rate, float seconds) { SlowMoRate = rate; SlowMoSeconds = seconds; return this; }
        public PhaseTrack WithDim(float alpha, float fade) { DimAlpha = alpha; DimFade = fade; return this; }
    }
}
