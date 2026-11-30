using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    public sealed class PhaseTrack
    {
        public UltimatePhase Phase;

        public float Duration;

        public Action<Vector2, Color, int> OnEnter;


        public float FreezeSeconds;

        public float SlowMoRate;

        public float SlowMoSeconds;

        public float DimAlpha;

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
