using UnityEngine;

namespace Code.Combat.Fx
{
    public sealed class ParticleFieldProfile
    {
        public ParticleFieldKind Kind;

        public float Interval = 0.4f;

        public float Life = 0.8f;

        public float Size0 = 0.15f, Size1 = 0.15f;

        public float Speed = 1.2f;

        public FxLayer Layer = FxLayer.Ground;

        public int Order;

        public int MaxParticles = 12;

        public float AnchorRadius = 1.5f;

        public float FieldLife = -1f;

        public float FadeIn = 0.3f, FadeOut = 0.5f;

        private ParticleFieldProfile() { }

        public static ParticleFieldProfile For(ParticleFieldKind kind)
        {
            var p = new ParticleFieldProfile { Kind = kind };
            switch (kind)
            {
                case ParticleFieldKind.RiseMote:
                    p.Interval = 0.4f; p.Life = 0.9f;
                    p.Size0 = 0.12f; p.Size1 = 0.1f; p.Speed = 1.1f;
                    p.Layer = FxLayer.Ground; p.MaxParticles = 10; p.AnchorRadius = 1.5f;
                    break;
                case ParticleFieldKind.FallingAsh:
                    p.Interval = 0.35f; p.Life = 1.4f;
                    p.Size0 = 0.12f; p.Size1 = 0.08f; p.Speed = 0.8f;
                    p.Layer = FxLayer.Over; p.MaxParticles = 12; p.AnchorRadius = 2.5f;
                    break;
                case ParticleFieldKind.RisingSpark:
                    p.Interval = 0.18f; p.Life = 0.55f;
                    p.Size0 = 0.1f; p.Size1 = 0.06f; p.Speed = 2.4f;
                    p.Layer = FxLayer.Top; p.MaxParticles = 14; p.AnchorRadius = 1.2f;
                    break;
                case ParticleFieldKind.OrbitRune:
                    p.Interval = 0.5f; p.Life = 1.6f;
                    p.Size0 = 0.16f; p.Size1 = 0.16f; p.Speed = 1.0f;
                    p.Layer = FxLayer.Over; p.MaxParticles = 8; p.AnchorRadius = 1.8f;
                    break;
                case ParticleFieldKind.DriftWisp:
                    p.Interval = 0.6f; p.Life = 1.6f;
                    p.Size0 = 0.14f; p.Size1 = 0.1f; p.Speed = 0.5f;
                    p.Layer = FxLayer.Over; p.MaxParticles = 8; p.AnchorRadius = 2.5f;
                    break;
                case ParticleFieldKind.FlowMist:
                    p.Interval = 0.8f; p.Life = 2.6f;
                    p.Size0 = 1.6f; p.Size1 = 2.2f; p.Speed = 0.4f;
                    p.Layer = FxLayer.Behind; p.MaxParticles = 6; p.AnchorRadius = 3f;
                    break;
            }
            return p;
        }

        public ParticleFieldProfile WithInterval(float v) { Interval = v; return this; }
        public ParticleFieldProfile WithLife(float v) { Life = v; return this; }
        public ParticleFieldProfile WithSize(float from, float to) { Size0 = from; Size1 = to; return this; }
        public ParticleFieldProfile WithSpeed(float v) { Speed = v; return this; }
        public ParticleFieldProfile WithLayer(FxLayer layer, int order = 0) { Layer = layer; Order = order; return this; }
        public ParticleFieldProfile WithMax(int n) { MaxParticles = n; return this; }
        public ParticleFieldProfile WithRadius(float r) { AnchorRadius = r; return this; }
        public ParticleFieldProfile WithFieldLife(float seconds) { FieldLife = seconds; return this; }
        public ParticleFieldProfile WithFade(float fadeIn, float fadeOut) { FadeIn = fadeIn; FadeOut = fadeOut; return this; }
    }
}
