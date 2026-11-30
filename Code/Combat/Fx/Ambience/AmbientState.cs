using UnityEngine;

namespace Code.Combat.Fx
{
    public enum AmbientTint
    {
        None,
        Darken,
        Redden,
        Chill,
        Golden,
    }

    public sealed class AmbientPreset
    {
        public AmbientTint Tint = AmbientTint.None;

        public float SkyAlpha;

        public float TintStrength;

        public float CloudAmount;

        public bool Rain;

        public float FogDensity;

        public float Radius = 6f;

        public float Duration = -1f;

        public Color TintColor = Color.white;

        public static AmbientPreset Create(AmbientTint tint)
        {
            return new AmbientPreset { Tint = tint };
        }

        public AmbientPreset WithSkyAlpha(float v) { SkyAlpha = v; return this; }
        public AmbientPreset WithTint(float strength, Color color) { TintStrength = strength; TintColor = color; return this; }
        public AmbientPreset WithCloud(float v) { CloudAmount = v; return this; }
        public AmbientPreset WithRain(bool v) { Rain = v; return this; }
        public AmbientPreset WithFog(float v) { FogDensity = v; return this; }
        public AmbientPreset WithRadius(float r) { Radius = r; return this; }
        public AmbientPreset WithDuration(float seconds) { Duration = seconds; return this; }
    }
}
