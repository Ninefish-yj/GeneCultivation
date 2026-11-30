using System;

namespace Code.Combat.Fx
{
    internal enum CelestialPalette
    {
        Gold,
        Ivory,
        Violet
    }

    internal struct CelestialOrbitSpec
    {
        public float RadiusMul;
        public float Squash;
        public float Tilt;
        public float Speed;
        public float Phase;
        public int Dashes;
        public int Seed;
        public bool RingedPlanet;
        public CelestialPalette Palette;
    }

    internal static class CelestialOrbits
    {
        internal const float Tau = (float)(Math.PI * 2.0);

        internal const int MaxOrbits = 3;

        internal static int CountForTier(int pTier)
        {
            if (pTier >= 13) return 3;
            if (pTier >= 12) return 2;
            return 0;
        }

        internal static CelestialOrbitSpec Spec(int pTier, int pIndex)
        {
            bool top = pTier >= 13;
            switch (pIndex)
            {
                case 1:
                    return new CelestialOrbitSpec
                    {
                        RadiusMul = top ? 2.35f : 2.05f,
                        Squash = 0.30f,
                        Tilt = 0.54f,
                        Speed = -0.30f,
                        Phase = 2.35f,
                        Dashes = 38,
                        Seed = 2207,
                        RingedPlanet = top,
                        Palette = CelestialPalette.Ivory
                    };
                case 2:
                    return new CelestialOrbitSpec
                    {
                        RadiusMul = top ? 2.85f : 2.45f,
                        Squash = 0.16f,
                        Tilt = -0.38f,
                        Speed = 0.22f,
                        Phase = 4.45f,
                        Dashes = 30,
                        Seed = 3301,
                        RingedPlanet = false,
                        Palette = CelestialPalette.Violet
                    };
                default:
                    return new CelestialOrbitSpec
                    {
                        RadiusMul = top ? 1.85f : 1.55f,
                        Squash = 0.22f,
                        Tilt = 0.04f,
                        Speed = 0.42f,
                        Phase = 0.55f,
                        Dashes = 34,
                        Seed = 1101,
                        RingedPlanet = false,
                        Palette = CelestialPalette.Gold
                    };
            }
        }

        internal static void Evaluate(CelestialOrbitSpec pSpec, float pAngle, float pUnitH,
            out float pX, out float pY)
        {
            float r = pSpec.RadiusMul * pUnitH;
            if (r < 0.01f) r = 0.01f;
            float x = (float)Math.Cos(pAngle) * r;
            float y = (float)Math.Sin(pAngle) * r * pSpec.Squash;
            float ct = (float)Math.Cos(pSpec.Tilt);
            float st = (float)Math.Sin(pSpec.Tilt);
            pX = x * ct - y * st;
            pY = x * st + y * ct;
        }

        internal static float TangentDegrees(CelestialOrbitSpec pSpec, float pAngle)
        {
            float dx = -(float)Math.Sin(pAngle);
            float dy = (float)Math.Cos(pAngle) * pSpec.Squash;
            return (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI) + pSpec.Tilt * (float)(180.0 / Math.PI);
        }

        internal static bool IsNearSide(CelestialOrbitSpec pSpec, float pAngle)
        {
            float x, y;
            Evaluate(pSpec, pAngle, 1f, out x, out y);
            float limit = Math.Abs(pSpec.Squash) * 0.10f;
            return y > -limit;
        }
    }
}
