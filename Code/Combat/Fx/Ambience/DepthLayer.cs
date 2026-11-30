using UnityEngine;

namespace Code.Combat.Fx
{
    public enum DepthPlane
    {
        Foreground,

        Midground,

        Background,
    }

    public static class DepthLayer
    {
        public static float SizeScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 1.15f;
                case DepthPlane.Background: return 1.3f;
                default: return 1f;
            }
        }

        public static float AlphaScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 0.9f;
                case DepthPlane.Background: return 0.45f;
                default: return 1f;
            }
        }

        public static float SpeedScale(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return 1.25f;
                case DepthPlane.Background: return 0.6f;
                default: return 1f;
            }
        }

        public static FxLayer ToLayer(DepthPlane plane)
        {
            switch (plane)
            {
                case DepthPlane.Foreground: return FxLayer.Top;
                case DepthPlane.Background: return FxLayer.Behind;
                default: return FxLayer.Over;
            }
        }
    }
}
