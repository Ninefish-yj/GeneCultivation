using System;

namespace Code.Combat.Fx
{
    internal static class CosmicDomainLayout
    {
        internal const float Tau = (float)(Math.PI * 2.0);

        internal const int MinTier = 12;

        internal const int MeteorCount = 3;

        internal const float MeteorDuration = 1.05f;

        internal static bool AnyForTier(int pTier)
        {
            return pTier >= MinTier;
        }

        internal static float RadiusForTier(int pTier)
        {
            if (pTier >= 14) return 34f;
            if (pTier >= 13) return 30f;
            if (pTier >= 12) return 22f;
            return 0f;
        }

        internal static float DiskDiameter(int pTier)
        {
            return RadiusForTier(pTier) * 2.16f;
        }

        internal static float BandDiameter(int pTier)
        {
            return RadiusForTier(pTier) * 1.46f;
        }

        internal static void StarOffset(float pTime, float pPhase, float pRadius, out float pX, out float pY)
        {
            pX = (float)Math.Sin(pTime * 0.13f + pPhase) * pRadius * 0.17f;
            pY = pRadius * 0.44f + (float)Math.Cos(pTime * 0.091f + pPhase) * pRadius * 0.09f;
        }

        internal static void VortexOffset(float pTime, float pPhase, float pRadius, out float pX, out float pY)
        {
            pX = -pRadius * 0.40f + (float)Math.Sin(pTime * 0.052f + pPhase) * pRadius * 0.07f;
            pY = -pRadius * 0.30f + (float)Math.Cos(pTime * 0.043f + pPhase) * pRadius * 0.06f;
        }

        internal static float BandSpin(int pIndex)
        {
            return pIndex == 0 ? 0.016f : -0.011f;
        }

        internal static float MeteorPeriod(int pSeed)
        {
            return 7f + 6f * Hash01(pSeed * 31 + 7);
        }

        internal static bool MeteorAt(float pTime, int pSeed, out float pK,
            out float pX0, out float pY0, out float pDx, out float pDy)
        {
            float period = MeteorPeriod(pSeed);
            float shifted = pTime + Hash01(pSeed * 17 + 3) * period;
            float cycle = (float)Math.Floor(shifted / period);
            float local = shifted - cycle * period;
            pK = local / MeteorDuration;
            if (pK >= 1f)
            {
                pX0 = pY0 = pDx = pDy = 0f;
                return false;
            }
            float a = Hash01(pSeed * 101 + (int)cycle * 13) * Tau;
            pX0 = (float)Math.Cos(a) * 0.92f;
            pY0 = (float)Math.Sin(a) * 0.92f * 0.62f;
            pDx = -(float)Math.Cos(a) * 1.70f;
            pDy = -(float)Math.Sin(a) * 1.70f * 0.62f;
            return true;
        }

        internal static float EnterEase(float pAge, float pEnterSeconds)
        {
            if (pAge <= 0f) return 0f;
            if (pEnterSeconds <= 0f) return 1f;
            float k = pAge / pEnterSeconds;
            if (k >= 1f) return 1f;
            return k * k * (3f - 2f * k);
        }

        internal static float Breath(float pTime, float pPhase)
        {
            return 0.90f + 0.10f * (float)Math.Sin(pTime * 1.3f + pPhase);
        }

        internal static float StarPulse(float pTime, float pPhase)
        {
            return 0.86f + 0.14f * (float)Math.Sin(pTime * 1.05f + pPhase);
        }

        internal static float Hash01(int pV)
        {
            unchecked
            {
                uint x = (uint)pV * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (x & 0xFFFFFF) / 16777216f;
            }
        }
    }
}
