using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static partial class CombatFxDirector
    {
        private const float MaxFullZoom = 85f;
        internal const float MaxCoreZoom = 260f;

        private static int _wideGate;
        internal static bool WideGateActive { get { return _wideGate > 0; } }
        public static void BeginWideGate() { _wideGate++; }
        public static void EndWideGate() { if (_wideGate > 0) _wideGate--; }

        private static readonly List<Action> _scheduled = new List<Action>();
        private static readonly List<float> _scheduledAt = new List<float>();
        private static readonly List<Action> _dueBuf = new List<Action>(16);

        public static void Schedule(float delay, Action fn)
        {
            TrySchedule(delay, fn);
        }

        /// <summary>同 Schedule，但返回是否真的排进了队列（暂停/高速/队满返回 false，调用方据此回退即时结算）。</summary>
        public static bool TrySchedule(float delay, Action fn)
        {
            if (fn == null) return false;
            if (World.world == null || World.world.isPaused()) return false;
            if (Code.Core.AnnualTickManager.IsHighSpeed) return false;
            if (_scheduled.Count >= MaxScheduled) return false;
            _scheduled.Add(fn);
            _scheduledAt.Add(Time.unscaledTime + Mathf.Max(0.05f, delay));
            return true;
        }

        private const int MaxScheduled = 256;

        internal static bool CanFull(Vector2 at)
        {
            if (World.world == null || World.world.isPaused()) return false;
            Camera cam = Camera.main;
            if (cam == null) return false;
            float limit = _wideGate > 0 ? MaxCoreZoom : MaxFullZoom;
            if (cam.orthographicSize > limit)
            {
                LogGateReject(cam.orthographicSize, limit);
                return false;
            }
            return CombatFxCore.OnScreen(at, 0.1f);
        }

        private static float _lastGateLog;
        private static void LogGateReject(float zoom, float limit)
        {
            if (!Code.Core.GeneCultivationConfig.EnableVerboseLog) return;
            float now = Time.unscaledTime;
            if (now - _lastGateLog < 5f) return;
            _lastGateLog = now;
            Code.Core.DSDebug.Verbose("[FxGate] 相机缩放 " + zoom.ToString("F1") + " > 上限 "
                + limit.ToString("F1") + "，主动特效被跳过（受击/光环不受此限）");
        }

        private static Color TierColor(int tier)
        {
            if (tier >= 13) return new Color(1f, 0.85f, 0.25f);
            if (tier >= 11) return new Color(0.75f, 0.9f, 1f);
            if (tier >= 6) return new Color(0.55f, 0.8f, 1f);
            return new Color(1f, 1f, 1f);
        }


        private static Vector2 AnchorOf(Actor a, Vector2 fallback)
        {
            return FxAnchors.Of(a, fallback);
        }

        private static int _suppressSpellBurst;
        public static void BeginSuppressSpellBurst() { _suppressSpellBurst++; }
        public static void EndSuppressSpellBurst() { if (_suppressSpellBurst > 0) _suppressSpellBurst--; }


    }
}
