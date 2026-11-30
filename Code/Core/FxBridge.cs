using System;
using UnityEngine;

namespace Code.Core
{
    public interface IFxHandle
    {
        void Kill();
    }

    public struct RiftLook
    {
        public float X;
        public float Y;
        public float Scale;

        public RiftLook(float pX, float pY, float pScale)
        {
            X = pX;
            Y = pY;
            Scale = pScale;
        }
    }

    public static class FxBridge
    {
        public static Func<RiftLook, IFxHandle> RiftOpening;

        public static Action<RiftLook> RiftClosing;

        public static Action<Vector2, float> VoidBurst;

        public static Action<Vector2, Color, int> SpaceTear;

        public static Func<bool> ShakeAllowed;

        public static Func<bool> InputLocked;

        public static bool Wired => RiftOpening != null || RiftClosing != null || VoidBurst != null;

        public static bool ShakeOn => ShakeAllowed == null || ShakeAllowed();

        public static bool CameraFree => InputLocked == null || !InputLocked();

        public static void Unwire()
        {
            RiftOpening = null;
            RiftClosing = null;
            VoidBurst = null;
            SpaceTear = null;
            ShakeAllowed = null;
            InputLocked = null;
        }
    }
}
